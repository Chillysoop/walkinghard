param([Parameter(Mandatory=$true)][string]$Before,[Parameter(Mandatory=$true)][string]$After,[Parameter(Mandatory=$true)][string]$Output)
$ErrorActionPreference='Stop'
Add-Type -Path 'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Data\il2cpp\build\deploy\Mono.Cecil.dll'
function Read-Methods([string]$Path) {
    $module=[Mono.Cecil.ModuleDefinition]::ReadModule((Resolve-Path -LiteralPath $Path).Path)
    try {
        $methods=@{}
        $queue=[Collections.Generic.Queue[Mono.Cecil.TypeDefinition]]::new()
        foreach($type in $module.Types){$queue.Enqueue($type)}
        while($queue.Count -gt 0){
            $type=$queue.Dequeue()
            foreach($nested in $type.NestedTypes){$queue.Enqueue($nested)}
            foreach($method in $type.Methods){
                $parts=[Collections.Generic.List[string]]::new()
                $parts.Add($method.Attributes.ToString())
                if($method.HasBody){
                    $parts.Add('locals: '+(($method.Body.Variables | ForEach-Object {$_.VariableType.FullName}) -join ','))
                    $parts.Add('init: '+$method.Body.InitLocals)
                    foreach($instruction in $method.Body.Instructions){
                        $operand=$instruction.Operand
                        if($operand -is [Mono.Cecil.Cil.Instruction]){$operand='branch '+$method.Body.Instructions.IndexOf($operand)}
                        elseif($operand -is [Mono.Cecil.Cil.Instruction[]]){$operand='switch '+(($operand | ForEach-Object {$method.Body.Instructions.IndexOf($_)}) -join ',')}
                        $parts.Add($instruction.OpCode.Name+' '+[string]$operand)
                    }
                    foreach($handler in $method.Body.ExceptionHandlers){$parts.Add($handler.HandlerType.ToString()+' '+$handler.CatchType+' '+$handler.TryStart+' '+$handler.TryEnd+' '+$handler.HandlerStart+' '+$handler.HandlerEnd+' '+$handler.FilterStart)}
                }
                $methods[$method.FullName]=$parts -join "`n"
            }
        }
        return ,$methods
    } finally {$module.Dispose()}
}
$left=Read-Methods $Before
$right=Read-Methods $After
$changed=@($left.Keys | Where-Object {$right.ContainsKey($_) -and $left[$_] -cne $right[$_]} | Sort-Object)
$added=@($right.Keys | Where-Object {-not $left.ContainsKey($_)} | Sort-Object)
$removed=@($left.Keys | Where-Object {-not $right.ContainsKey($_)} | Sort-Object)
@{beforeSha256=(Get-FileHash -LiteralPath $Before -Algorithm SHA256).Hash;afterSha256=(Get-FileHash -LiteralPath $After -Algorithm SHA256).Hash;methodCount=$right.Count;changedMethods=$changed;addedMethods=$added;removedMethods=$removed} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $Output -Encoding utf8
Write-Output "Compared $($right.Count) methods: $($changed.Count) changed, $($added.Count) added, $($removed.Count) removed."
