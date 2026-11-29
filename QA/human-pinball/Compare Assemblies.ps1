param([Parameter(Mandatory=$true)][string]$Before,[Parameter(Mandatory=$true)][string]$After,[Parameter(Mandatory=$true)][string]$Output)
$ErrorActionPreference='Stop'
Add-Type -LiteralPath 'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Data\Managed\Unity.Cecil.dll'
function Read-Methods([string]$Path){
    $module=[Mono.Cecil.ModuleDefinition]::ReadModule((Resolve-Path -LiteralPath $Path).Path)
    $methods=@{}
    function Visit($type){
        foreach($method in $type.Methods){
            $body=''
            if($method.HasBody){
                $body=($method.Body.Instructions | ForEach-Object {$_.ToString()}) -join "`n"
                $body+="`n"+(($method.Body.Variables | ForEach-Object {$_.VariableType.FullName}) -join ',')
                $body+="`n"+(($method.Body.ExceptionHandlers | ForEach-Object {"$($_.HandlerType)|$($_.CatchType)|$($_.TryStart)|$($_.TryEnd)|$($_.HandlerStart)|$($_.HandlerEnd)|$($_.FilterStart)"}) -join "`n")
            }
            $methods[$method.FullName]=$body
        }
        foreach($nested in $type.NestedTypes){Visit $nested}
    }
    foreach($type in $module.Types){Visit $type}
    $module.Dispose();return $methods
}
$old=Read-Methods $Before;$new=Read-Methods $After
$names=@(@($old.Keys)+@($new.Keys) | Sort-Object -Unique)
$changed=@($names | Where-Object {-not $old.ContainsKey($_) -or -not $new.ContainsKey($_) -or $old[$_] -cne $new[$_]})
$expected='System.Void VectorGame.VectorEncounter::QACheckWeapons()'
$result=@{beforeSha256=(Get-FileHash -LiteralPath $Before -Algorithm SHA256).Hash;afterSha256=(Get-FileHash -LiteralPath $After -Algorithm SHA256).Hash;methodCount=$names.Count;changedMethods=$changed;onlyQaAssertionChanged=($changed.Count -eq 1 -and $changed[0] -eq $expected)}
$result | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $Output
if(-not $result.onlyQaAssertionChanged){throw 'Unexpected compiled method change; review before reusing comparison evidence.'}
$result | ConvertTo-Json -Depth 5
