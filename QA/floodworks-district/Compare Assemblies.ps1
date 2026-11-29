param([string]$Before,[string]$After,[string]$Output)
$ErrorActionPreference='Stop'
Add-Type -Path 'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Data\Managed\Unity.Cecil.dll'
function Get-AllTypes($types) { foreach($type in $types) { $type; Get-AllTypes $type.NestedTypes } }
function Get-MethodMap([string]$path) {
    $module=[Mono.Cecil.ModuleDefinition]::ReadModule([IO.Path]::GetFullPath($path))
    $map=@{}
    foreach($type in (Get-AllTypes $module.Types)) { foreach($method in $type.Methods) {
        $text=[Text.StringBuilder]::new()
        [void]$text.AppendLine($method.Attributes.ToString())
        if($method.HasBody) {
            [void]$text.AppendLine('init='+$method.Body.InitLocals+' stack='+$method.Body.MaxStackSize)
            foreach($v in $method.Body.Variables) { [void]$text.AppendLine('local='+$v.VariableType.FullName) }
            foreach($i in $method.Body.Instructions) {
                $operand=$i.Operand
                if($operand -is [Mono.Cecil.Cil.Instruction]) { $value='target='+$operand.Offset }
                elseif($operand -is [Mono.Cecil.Cil.Instruction[]]) { $value='targets='+(($operand | ForEach-Object {$_.Offset}) -join ',') }
                elseif($null -eq $operand) { $value='' }
                elseif($operand -is [Mono.Cecil.MemberReference]) { $value=$operand.FullName }
                else { $value=$operand.ToString() }
                [void]$text.AppendLine($i.OpCode.Name+' '+$value)
            }
            foreach($h in $method.Body.ExceptionHandlers) { [void]$text.AppendLine('handler='+$h.HandlerType+' '+$h.TryStart.Offset+' '+$h.TryEnd.Offset+' '+$h.HandlerStart.Offset+' '+$h.HandlerEnd.Offset+' '+$h.CatchType) }
        }
        $map[$method.FullName]=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($text.ToString())))
    } }
    $module.Dispose()
    return $map
}
$a=Get-MethodMap $Before
$b=Get-MethodMap $After
$changed=@($a.Keys | Where-Object {$b.ContainsKey($_) -and $a[$_] -ne $b[$_]} | Sort-Object)
$removed=@($a.Keys | Where-Object {-not $b.ContainsKey($_)} | Sort-Object)
$added=@($b.Keys | Where-Object {-not $a.ContainsKey($_)} | Sort-Object)
$runtime=@('ResetExpeditionAppearance','ResumeExpedition')
$ui=@('CombatHeader','MiddleDistrictScreen','EventItemCard','DistrictEventScreen','DistrictEventTextFits')
function Allowed([string]$method){
    if($method -eq 'System.Void VectorGame.VectorEncounter/<>c__DisplayClass744_3::.ctor()'){return $true}
    if($method.Contains('ReviewFloodDistrict') -or $method.Contains('VectorGame.VectorEncounter/RiverReview::')){return $true}
    foreach($name in $runtime){if($method -match ('VectorGame.VectorEncounter::'+$name+'\(')){return $true}}
    foreach($name in $ui){if($method -match ('VectorGame.PrototypeHUD::'+$name+'\(')){return $true}}
    return $false
}
$unexpected=@(($changed+$removed+$added) | Where-Object {-not (Allowed $_)})
$allowed=$unexpected.Count -eq 0
$result=[ordered]@{beforeSha256=(Get-FileHash -LiteralPath $Before).Hash;afterSha256=(Get-FileHash -LiteralPath $After).Hash;methodCount=$a.Count;changedMethods=$changed;removedMethods=$removed;addedMethods=$added;onlyReviewedChanges=$allowed;unexpectedMethods=$unexpected;scope='Normalized method bodies, locals, exception regions and method attributes. Permitted differences: corrected risk/native review harness; event cards and text-fit checks; district text contrast; clearing cosmetic references between runs; restoring cosmetic Sluicekeeper valve pose. Combat, spawning, rewards, event resolution and actor physics must be identical.'}
$result | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $Output -Encoding utf8
$result | ConvertTo-Json -Depth 5
if(-not $allowed){throw 'Unexpected semantic difference; comparison evidence needs review'}
