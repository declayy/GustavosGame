"""Validate all base exterior variants."""
import json
from pathlib import Path
from PIL import Image

HERE = Path(__file__).resolve().parent
OUT = HERE / "output"
VARIANTS = ("front_gate", "left_flank", "rear_service")

def validate():
    errors = []
    count = 0
    for variant in VARIANTS:
        for tier in range(1, 11):
            path = OUT / f"BaseExterior_{variant}_t{tier:02d}.png"
            if not path.exists(): errors.append(f"missing {path.name}"); continue
            count += 1
            with Image.open(path) as image:
                if image.size != (1024, 1024): errors.append(f"{path.name}: wrong size")
                if image.mode != "RGBA": errors.append(f"{path.name}: wrong mode")
                bbox = image.getchannel("A").getbbox()
                if not bbox or bbox[0] <= 0 or bbox[1] <= 0 or bbox[2] >= 1024 or bbox[3] >= 1024:
                    errors.append(f"{path.name}: alpha touches border")
    result = {"status": "checks-passed" if not errors else "checks-failed", "filesChecked": count, "errors": errors}
    (OUT / "verification.json").write_text(json.dumps(result, indent=2), encoding="utf-8")
    print(json.dumps(result))
    return 0 if not errors else 1

if __name__ == "__main__": raise SystemExit(validate())
