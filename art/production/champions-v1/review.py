from __future__ import annotations
import json
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent
OUT = ROOT / "output"
EXPECTED = {f"Champion_{cid}_{mode}.png" for cid in ("bastion", "vega", "diesel", "falke", "wall", "kolben", "schnitter") for mode in ("portrait", "idle")}
errors = []
files = sorted(p.name for p in OUT.glob("Champion_*.png"))
if set(files) != EXPECTED:
    errors.append(f"expected {len(EXPECTED)} champion files, got {len(files)}")
for name in files:
    try:
        with Image.open(OUT / name) as im:
            if im.size != (1024, 1024) or im.mode != "RGBA":
                errors.append(f"{name}: expected 1024x1024 RGBA, got {im.size} {im.mode}")
            if im.getbbox() is None:
                errors.append(f"{name}: empty image")
    except Exception as exc:
        errors.append(f"{name}: {exc}")
report = {"status": "checks-passed" if not errors else "checks-failed", "filesChecked": len(files), "errors": errors}
(OUT / "verification.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
print(json.dumps(report))
raise SystemExit(0 if not errors else 1)
