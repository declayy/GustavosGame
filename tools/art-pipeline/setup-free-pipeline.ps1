param(
    [string]$ToolRoot = "F:\GustavosTools",
    [switch]$InstallComfyUI
)

$ErrorActionPreference = "Stop"
$python = "C:\Users\Gstv\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe"
$comfy = Join-Path $ToolRoot "ComfyUI"
$workspace = Join-Path $ToolRoot "GustavosArt"
$venv = Join-Path $comfy ".venv"

if (-not (Test-Path $python)) { throw "Bundled Python not found: $python" }
$git = Get-Command git -ErrorAction SilentlyContinue
if (-not $git) { throw "git is required to install ComfyUI" }

New-Item -ItemType Directory -Force $workspace | Out-Null
foreach ($name in @("models", "workflows", "control-passes", "generated", "approved", "manifests")) {
    New-Item -ItemType Directory -Force (Join-Path $workspace $name) | Out-Null
}

if ($InstallComfyUI) {
    if (-not (Test-Path (Join-Path $comfy ".git"))) {
        New-Item -ItemType Directory -Force $ToolRoot | Out-Null
        & $git.Source clone --depth 1 https://github.com/comfy-org/ComfyUI.git $comfy
    }
    if (-not (Test-Path (Join-Path $venv "Scripts\python.exe"))) {
        & $python -m venv $venv
    }
    $comfyPython = Join-Path $venv "Scripts\python.exe"
    & $comfyPython -m pip install --upgrade pip
    & $comfyPython -m pip install torch torchvision torchaudio --index-url https://download.pytorch.org/whl/cu126
    & $comfyPython -m pip install -r (Join-Path $comfy "requirements.txt")
}

$gpu = (nvidia-smi --query-gpu=name,memory.total --format=csv,noheader 2>$null)
if (-not $gpu) { $gpu = "GPU not detected by nvidia-smi" }
Write-Host "GustavosGame free art workspace: $workspace"
Write-Host "ComfyUI path: $comfy"
if (Test-Path (Join-Path $venv "Scripts\python.exe")) { Write-Host "ComfyUI Python: $(Join-Path $venv 'Scripts\python.exe')" }
Write-Host "Hardware: $gpu"
Write-Host "Models are intentionally not downloaded automatically; select a model and record its license in the manifest."
