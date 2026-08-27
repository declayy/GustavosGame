[CmdletBinding()]
param(
    [ValidateSet('Test', 'Build')][string]$Mode = 'Test',
    [ValidateSet('StandaloneWindows64', 'Android', 'iOS')][string]$Target = 'StandaloneWindows64',
    [string]$UnityEditor = $env:UNITY_EDITOR
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
if (-not $UnityEditor -or -not (Test-Path -LiteralPath $UnityEditor -PathType Leaf)) {
    throw 'Unity editor not found. Set UNITY_EDITOR to Unity 6000.5.0f1 executable; install/activate it separately with the required target module.'
}
$project = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../Codebereich/Client'))
$logs = Join-Path $project 'Logs'
New-Item -ItemType Directory -Path $logs -Force | Out-Null
$log = Join-Path $logs ("batch-{0}-{1}-{2}.log" -f $Mode, $Target, [guid]::NewGuid().ToString('N'))
$arguments = @('-batchmode', '-nographics', '-projectPath', $project, '-logFile', $log)
if ($Mode -eq 'Test') {
    $results = Join-Path $logs ("tests-{0}.xml" -f [guid]::NewGuid().ToString('N'))
    # Unity's test runner exits itself; -quit can terminate before tests execute.
    $arguments += @('-runTests', '-testPlatform', 'EditMode', '-testResults', $results)
} else {
    $arguments += @('-quit', '-buildTarget', $Target, '-executeMethod', 'Gustavos.Build.GameBatchBuild.Build')
}
$start = [Diagnostics.ProcessStartInfo]::new()
$start.FileName = [IO.Path]::GetFullPath($UnityEditor)
$start.UseShellExecute = $false
$start.CreateNoWindow = $true
foreach ($argument in $arguments) { $start.ArgumentList.Add($argument) }
$process = [Diagnostics.Process]::Start($start)
try {
    $process.WaitForExit()
    if ($process.ExitCode -ne 0) { throw "Unity exited with $($process.ExitCode). Log: $log" }
} finally { $process.Dispose() }
if ($Mode -eq 'Test') {
    if (-not (Test-Path -LiteralPath $results)) { throw "Unity returned without test results. Log: $log" }
    [xml]$report = Get-Content -LiteralPath $results -Raw
    if ([int]$report.'test-run'.total -lt 1 -or [int]$report.'test-run'.failed -gt 0 -or $report.'test-run'.result -ne 'Passed') {
        throw "Unity tests did not all pass. Results: $results; log: $log"
    }
    Write-Output "Unity tests passed. Results: $results"
}
Write-Output "Unity $Mode finished. Log: $log"
