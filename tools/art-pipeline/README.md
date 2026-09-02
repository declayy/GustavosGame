# GustavosGame free art pipeline

The pipeline is local and reproducible. It keeps source geometry, AI outputs and
approved runtime assets separate so an experiment cannot silently replace a game
asset.

## Install and run

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\art-pipeline\setup-free-pipeline.ps1 -InstallComfyUI
powershell -ExecutionPolicy Bypass -File .\tools\art-pipeline\start-comfyui.ps1
```

ComfyUI is installed under `F:\GustavosTools\ComfyUI` with its own virtual
environment. Generated files go to `F:\GustavosTools\GustavosArt\generated`.
Models belong in `F:\GustavosTools\GustavosArt\models`; they are not downloaded
automatically because each model has its own terms and a recorded manifest is
required before approval.

The first SDXL candidate can be queued without touching the UI:

```powershell
& F:\GustavosTools\ComfyUI\.venv\Scripts\python.exe `
  .\tools\art-pipeline\generate_sdxl_candidate.py `
  --server http://127.0.0.1:8188 --prefix base_t01_candidate_v001
```

The generator writes a seed/prompt manifest into the generated workspace.
Candidates remain `runtime_ready: false` until they pass the art review.

## Asset gate

Use the validator before an art review:

```powershell
python .\tools\art-pipeline\validate_asset.py F:\GustavosTools\GustavosArt\generated\asset.png
python .\tools\art-pipeline\validate_asset.py --allow-opaque background.png
```

The validator checks decoding, minimum resolution, alpha presence, empty alpha
and likely edge clipping. Passing it does not mean the image is S-tier; the art
review still checks silhouette, camera, lighting, theme, tier readability and
Unity import settings.

## Production rule

Every series is made from one locked control pass and one locked camera. For a
building series, keep the same footprint and view and change only the planned
tier deltas. Approve T1 first, then T2, and so on. Do not use text-to-image as a
replacement for the Blender master geometry: it is the detail and material pass.
