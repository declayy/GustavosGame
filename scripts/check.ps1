[CmdletBinding()]
param([string]$Npm = 'npm', [string]$Node = 'node', [string]$Python = 'python')
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$repo = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
Push-Location $repo
try {
    & dotnet restore 'tests/Legacy/Legacy.Tests.csproj' --locked-mode
    if ($LASTEXITCODE -ne 0) { throw 'Locked .NET restore failed.' }
    & dotnet build 'Codebereich/GustavosGame.slnx' --no-restore --configuration Release --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Legacy .NET build failed.' }
    & dotnet test 'tests/Legacy/Legacy.Tests.csproj' --no-restore --configuration Release --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Legacy .NET tests failed.' }
    & (Join-Path $repo 'scripts/tests/test_web_pwa.ps1')
    if ($LASTEXITCODE -ne 0) { throw 'Web/PWA template checks failed.' }
    & $Python (Join-Path $repo 'scripts/building_quality_audit.py')
    if ($LASTEXITCODE -ne 0) { throw 'Building quality audit failed.' }
    & dotnet run --project 'Codebereich/Client/Assets/Tests/Core/ClientCoreTests.csproj' --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Client helper tests failed.' }
    & $Python -m unittest discover -s scripts/tests -v
    if ($LASTEXITCODE -ne 0) { throw 'Backup tests failed.' }
    Push-Location 'Codebereich/GustavosGame.Nakama'
    try {
        $npmArgs = @('ci', '--ignore-scripts', '--no-audit', '--no-fund')
        if ([IO.Path]::GetExtension($Npm) -eq '.js') { & $Node $Npm @npmArgs }
        else { & $Npm @npmArgs }
        if ($LASTEXITCODE -ne 0) { throw 'Nakama locked dependency install failed.' }
        if ([IO.Path]::GetExtension($Npm) -eq '.js') { & $Node $Npm 'test' }
        else { & $Npm test }
        if ($LASTEXITCODE -ne 0) { throw 'Nakama tests failed.' }
    } finally { Pop-Location }
} finally { Pop-Location }
Write-Output 'Available backend, client-helper and backup checks passed. Unity/Docker integration must be run separately.'
