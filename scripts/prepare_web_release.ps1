[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$BuildPath,
    [string]$OutputPath = (Join-Path $PSScriptRoot '..\deploy\web')
)

$ErrorActionPreference = 'Stop'
$required = @('index.html', 'manifest.webmanifest', 'service-worker.js', 'TemplateData', 'Build')
$resolvedBuild = (Resolve-Path -LiteralPath $BuildPath -ErrorAction Stop).Path
$resolvedOutput = if ([IO.Path]::IsPathRooted($OutputPath)) {
    [IO.Path]::GetFullPath($OutputPath)
} else {
    [IO.Path]::GetFullPath((Join-Path (Get-Location) $OutputPath))
}

if (-not (Test-Path -LiteralPath $resolvedBuild -PathType Container)) {
    throw "Unity WebGL build directory not found: $resolvedBuild"
}

foreach ($entry in $required) {
    if (-not (Test-Path -LiteralPath (Join-Path $resolvedBuild $entry))) {
        throw "Unity WebGL build is incomplete; missing $entry"
    }
}

$forbidden = Get-ChildItem -LiteralPath $resolvedBuild -Recurse -File -Force |
    Where-Object { $_.Name -match '^(\.env|compose.*\.ya?ml|.*(secret|credential|private).*\.(json|txt|key|pem))$' }
if ($forbidden) {
    throw "Refusing to publish possible secret files: $($forbidden.FullName -join ', ')"
}

if (-not (Test-Path -LiteralPath $resolvedOutput)) {
    New-Item -ItemType Directory -Path $resolvedOutput -Force | Out-Null
} elseif ((Get-ChildItem -LiteralPath $resolvedOutput -Force | Measure-Object).Count -gt 0) {
    throw "Output directory must be empty for an atomic release: $resolvedOutput"
}

Copy-Item -Path (Join-Path $resolvedBuild '*') -Destination $resolvedOutput -Recurse -Force
$files = Get-ChildItem -LiteralPath $resolvedOutput -Recurse -File -Force | Sort-Object FullName
$fileEntries = foreach ($file in $files) {
    [ordered]@{
        path = $file.FullName.Substring($resolvedOutput.Length).TrimStart('\', '/')
        bytes = $file.Length
        sha256 = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
    }
}

$release = [ordered]@{
    generatedUtc = [DateTime]::UtcNow.ToString('o')
    template = 'ApocalypsePWA'
    fileCount = @($fileEntries).Count
    files = @($fileEntries)
}
$release | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $resolvedOutput 'release-manifest.json') -Encoding UTF8
Write-Output "Prepared $(@($fileEntries).Count) web files in $resolvedOutput"
