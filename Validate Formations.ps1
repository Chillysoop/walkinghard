param(
    [string]$Player=(Join-Path $PSScriptRoot 'Build\Windows\WalkingHard.exe'),
    [ValidateSet('Mechanics','Rendered','Balance')][string]$Mode='Mechanics',
    [ValidateSet('candidate','baseline')][string]$Variant='candidate',
    [int]$Seed=1741,
    [string]$Builds='greatsword,hammer,rifle,pistols,storm,sustain',
    [string]$OutputDirectory=(Join-Path $PSScriptRoot ('QA\formations-'+(Get-Date -Format 'yyyyMMdd-HHmmss')))
)
$ErrorActionPreference='Stop'
$Player=(Resolve-Path -LiteralPath $Player).Path
$OutputDirectory=[IO.Path]::GetFullPath($OutputDirectory)
if(Test-Path -LiteralPath $OutputDirectory){throw 'Use a fresh directory; preserve earlier results.'}
New-Item -ItemType Directory -Path $OutputDirectory | Out-Null
$taskAssembly=Join-Path (Split-Path -Parent $Player) 'WalkingHard_Data\Managed\Assembly-CSharp.dll'
@{assemblySha256=(Get-FileHash -LiteralPath $taskAssembly -Algorithm SHA256).Hash;mode=$Mode;variant=$Variant;seed=$Seed;builds=$Builds} | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $OutputDirectory 'manifest.json')
$taskArguments='-formationReview -seed '+$Seed+' -saveDirectory "'+$OutputDirectory+'\profile" -reviewOutput "'+$OutputDirectory+'" -logFile "'+$OutputDirectory+'\player.log"'
if($Mode -eq 'Balance'){$taskArguments+=' -formationBalance -formationVariant '+$Variant+' -formationBuilds '+$Builds}
if($Mode -eq 'Rendered'){
    $taskArguments+=' -force-d3d11 -screen-fullscreen 0'
    $taskRun=Start-Process -FilePath $Player -ArgumentList $taskArguments -PassThru
}else{
    $taskArguments+=' -batchmode -nographics'
    $taskRun=Start-Process -FilePath $Player -ArgumentList $taskArguments -WindowStyle Hidden -PassThru
}
if(-not $taskRun.WaitForExit(1200000)){$taskRun.Kill();throw 'Formation review timed out; logs retained.'}
if($taskRun.ExitCode -ne 0){throw "Formation review failed: $($taskRun.ExitCode). See $OutputDirectory\player.log"}
$taskReport=Get-Content -LiteralPath (Join-Path $OutputDirectory 'report.json') -Raw | ConvertFrom-Json
if(-not $taskReport.passed){throw 'Formation review did not pass.'}
Write-Output "$Mode / $Variant passed: $($taskReport.assertions) assertions; $($taskReport.cases.Count) fixed-kit encounters."
