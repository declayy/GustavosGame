"""Validate the generated unit reference sprites."""
from __future__ import annotations

import hashlib
import json
from pathlib import Path

from PIL import Image

HERE = Path(__file__).resolve().parent
OUT = HERE / "output"
CLASSES = ("Shooter", "Vehicle", "Infantry")

def validate():
    errors = []
    images = []
    hashes = set()
    for cls in CLASSES:
        for tier in range(1, 11):
            path = OUT / f"unit_{cls}_t{tier:02d}.png"
            if not path.exists():
                errors.append(f"missing {path.name}")
                continue
            digest = hashlib.sha256(path.read_bytes()).hexdigest()
            if digest in hashes:
                errors.append(f"duplicate image bytes {path.name}")
            hashes.add(digest)
            with Image.open(path) as image:
                if image.size != (1024, 1024): errors.append(f"{path.name}: wrong size")
                if image.mode != "RGBA": errors.append(f"{path.name}: wrong mode")
                alpha = image.getchannel("A")
                bbox = alpha.getbbox()
                if not bbox or bbox[0] <= 0 or bbox[1] <= 0 or bbox[2] >= 1024 or bbox[3] >= 1024:
                    errors.append(f"{path.name}: alpha touches canvas border")
            images.append(path.name)
    report = {"status": "checks-passed" if not errors else "checks-failed", "filesChecked": len(images), "errors": errors}
    (OUT / "verification.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(json.dumps(report))
    return 0 if not errors else 1

if __name__ == "__main__":
    raise SystemExit(validate())
