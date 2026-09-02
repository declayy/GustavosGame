from __future__ import annotations
import json
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent
OUT = ROOT / "output"
manifest = json.loads((OUT / "manifest.json").read_text(encoding="utf-8"))
errors = []
if len(manifest.get("items", [])) != 24:
    errors.append("expected 24 cosmetic preview records")
if manifest.get("gameplayNeutral") is not True:
    errors.append("manifest must remain gameplayNeutral")
for item in manifest.get("items", []):
    path = OUT / item["file"]
    if not path.exists():
        errors.append(f"missing {item['file']}")
        continue
    with Image.open(path) as image:
        if image.size != (768, 768) or image.mode != "RGBA":
            errors.append(f"{item['file']}: expected 768x768 RGBA")
    if item.get("gameplayNeutral") is not True:
        errors.append(f"{item['contentId']}: gameplayNeutral false")
report = {"status": "checks-passed" if not errors else "checks-failed", "filesChecked": len(manifest.get("items", [])), "errors": errors}
(OUT / "verification.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
print(json.dumps(report))
raise SystemExit(0 if not errors else 1)
