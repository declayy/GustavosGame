$ErrorActionPreference = 'Stop'

$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$template = Join-Path $repo 'Codebereich\Client\Assets\WebGLTemplates\ApocalypsePWA'

function Assert-File([string]$path) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Expected file is missing: $path"
    }
}

Assert-File (Join-Path $template 'index.html')
Assert-File (Join-Path $template 'manifest.webmanifest')
Assert-File (Join-Path $template 'service-worker.js')
Assert-File (Join-Path $template 'TemplateData\style.css')
Assert-File (Join-Path $template 'TemplateData\pwa.js')
Assert-File (Join-Path $template 'TemplateData\icons\icon-192.png')
Assert-File (Join-Path $template 'TemplateData\icons\icon-512.png')
Assert-File (Join-Path $repo 'scripts\prepare_web_release.ps1')

$index = Get-Content -LiteralPath (Join-Path $template 'index.html') -Raw
if ($index -notmatch 'rel="manifest"') { throw 'index.html must link the PWA manifest.' }
if ($index -notmatch '\{\{\{ LOADER_FILENAME \}\}\}') { throw 'Unity loader placeholder is missing.' }
if ($index -notmatch 'TemplateData/pwa\.js') { throw 'PWA bootstrap script is missing.' }

$manifest = Get-Content -LiteralPath (Join-Path $template 'manifest.webmanifest') -Raw | ConvertFrom-Json
if ($manifest.display -ne 'standalone') { throw 'PWA manifest must use standalone display mode.' }
if ($manifest.orientation -ne 'landscape') { throw 'Game PWA must request landscape orientation.' }
if ($manifest.icons.Count -lt 2) { throw 'PWA manifest needs 192px and 512px icons.' }

$pwa = Get-Content -LiteralPath (Join-Path $template 'TemplateData\pwa.js') -Raw
if ($pwa -notmatch 'beforeinstallprompt') { throw 'Install prompt handling is missing.' }
if ($pwa -notmatch 'serviceWorker\.register') { throw 'Service worker registration is missing.' }

$worker = Get-Content -LiteralPath (Join-Path $template 'service-worker.js') -Raw
if ($worker -notmatch 'CacheFirst|NetworkFirst|cache') { throw 'Service worker caching strategy is missing.' }

$releaseScript = Get-Content -LiteralPath (Join-Path $repo 'scripts\prepare_web_release.ps1') -Raw
if ($releaseScript -notmatch 'manifest\.webmanifest') { throw 'Release script must validate the PWA manifest.' }
if ($releaseScript -notmatch 'Get-FileHash') { throw 'Release script must emit file hashes.' }

$projectSettings = Get-Content -LiteralPath (Join-Path $repo 'Codebereich\Client\ProjectSettings\ProjectSettings.asset') -Raw
if ($projectSettings -notmatch 'webGLTemplate: APPLICATION:ApocalypsePWA') { throw 'Unity WebGL must use the ApocalypsePWA template.' }
if ($projectSettings -notmatch 'webGLNameFilesAsHashes: 1') { throw 'Unity WebGL build files must use content hashes.' }

$caddy = Get-Content -LiteralPath (Join-Path $repo 'Codebereich\GustavosGame.Nakama\deploy\Caddyfile.example') -Raw
if ($caddy -notmatch 'Content-Encoding br') { throw 'Caddy must serve Brotli-compressed Unity assets with the correct encoding.' }
if ($caddy -notmatch 'Content-Type application/wasm') { throw 'Caddy must serve compressed WebAssembly with application/wasm.' }

Write-Output 'Web/PWA template checks passed.'
