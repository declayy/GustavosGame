param(
    [string]$ToolRoot = "F:\GustavosTools",
    [int]$Port = 8188
)

$ErrorActionPreference = "Stop"
$comfy = Join-Path $ToolRoot "ComfyUI"
$python = Join-Path $comfy ".venv\Scripts\python.exe"
$output = Join-Path $ToolRoot "GustavosArt\generated"
$models = Join-Path $ToolRoot "GustavosArt\models"
$modelConfig = Join-Path $PSScriptRoot "extra_model_paths.yaml"

if (-not (Test-Path (Join-Path $comfy "main.py"))) { throw "ComfyUI is not installed: $comfy" }
if (-not (Test-Path $python)) { throw "ComfyUI virtual environment is missing. Run setup-free-pipeline.ps1 -InstallComfyUI first." }
New-Item -ItemType Directory -Force $output, $models | Out-Null

Write-Host "Starting local ComfyUI on http://127.0.0.1:$Port"
Write-Host "Output directory: $output"
Write-Host "Model directory: $models"
& $python (Join-Path $comfy "main.py") --listen 127.0.0.1 --port $Port --output-directory $output --base-directory $comfy --extra-model-paths-config $modelConfig
