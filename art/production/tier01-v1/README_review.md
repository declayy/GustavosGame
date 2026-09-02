# Tier 1 review gallery

Run from the repository root after Blender has rendered the Tier 1 row:

```powershell
python art/production/tier01-v1/review.py
```

The command reads `output/report.json` and the listed PNGs, validates the fixed 1024 px camera contract, RGBA alpha bounds, unique image bytes, expected normal building types from `Codebereich/GustavosGame.Nakama/config.ts`, and the three required wall modules. It writes `output/verification.json` and `output/comparison.html`. A nonzero exit code means a check failed.

It also checks that every normal building is strictly shorter than the Headquarters and has a smaller footprint area. Wall modules are excluded from this HQ hierarchy comparison because they are perimeter pieces.

The gallery keeps every asset at a shared 288 px display width, uses German labels for normal building types, and marks the page as a first 3D draft review. `overview.png`, when present, is shown separately as a reference scene and is not claimed to use the same PPU.

The verification report intentionally records `artApproval: false` and `runtimeApproved: false`; this script checks files and camera metadata only.

Run the data-only regression tests with:

```powershell
python -m unittest art/production/tier01-v1/test_review.py -v
```
