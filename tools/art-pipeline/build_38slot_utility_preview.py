"""Compose a review-only utility-district preview on the locked 38-slot base."""
from __future__ import annotations

import hashlib
import json
from pathlib import Path

from PIL import Image, ImageFilter


ROOT = Path(__file__).resolve().parents[2]
BACKGROUND = ROOT / "art/production/base-underlay-v3/base_underlay_38slot_rectangular_elevated_candidate_v007.png"
OUTPUT = ROOT / "art/production/base-underlay-v3/base_underlay_38slot_utility_preview_v001.png"


def place(canvas: Image.Image, path: Path, center: tuple[int, int], target_width: int) -> None:
    sprite = Image.open(path).convert("RGBA")
    bbox = sprite.getchannel("A").getbbox()
    if bbox is None:
        raise ValueError(f"Sprite has no alpha: {path}")
    sprite = sprite.crop(bbox)
    scale = target_width / sprite.width
    sprite = sprite.resize((target_width, round(sprite.height * scale)), Image.Resampling.LANCZOS)
    x = round(center[0] - sprite.width / 2)
    y = round(center[1] - sprite.height * 0.68)
    shadow = Image.new("RGBA", sprite.size, (0, 0, 0, 0))
    shadow.putalpha(sprite.getchannel("A").filter(ImageFilter.GaussianBlur(max(2, target_width // 28))).point(lambda v: round(v * 0.35)))
    canvas.alpha_composite(shadow, (x + max(2, target_width // 30), y + max(3, target_width // 22)))
    canvas.alpha_composite(sprite, (x, y))


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main() -> None:
    canvas = Image.open(BACKGROUND).convert("RGBA")
    tier = ROOT / "art/production/buildings-v5/tier05"
    # One canonical T5 representative per utility family. Coordinates are the
    # centers of the corresponding small lots in the 1240px review render.
    placements = [
        ("Farm", tier / "Farm_t5.png", (676, 303), 82),
        ("Sawmill", tier / "Sawmill_t5.png", (827, 365), 82),
        ("SteelMill", tier / "SteelMill_t5.png", (978, 427), 84),
        ("Refinery", tier / "Refinery_t5.png", (1124, 489), 84),
        ("House", ROOT / "art/production/buildings-v6/tier05/House_t5.png", (738, 548), 74),
        ("Warehouse", tier / "Warehouse_t5.png", (1008, 646), 112),
    ]
    for _, path, center, width in placements:
        place(canvas, path, center, width)
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    canvas.save(OUTPUT)
    report = {
        "schemaVersion": 1,
        "status": "review-only-utility-family-integration",
        "background": str(BACKGROUND.relative_to(ROOT)).replace("\\", "/"),
        "cameraLock": "art/production/base-underlay-v3/camera-lock.json",
        "runtimeReady": False,
        "placements": [
            {"family": family, "source": str(path.relative_to(ROOT)).replace("\\", "/"), "centerPx": list(center), "targetWidthPx": width}
            for family, path, center, width in placements
        ],
        "output": str(OUTPUT.relative_to(ROOT)).replace("\\", "/"),
        "sha256": sha256(OUTPUT),
    }
    (OUTPUT.with_suffix(".json")).write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
    print(OUTPUT)


if __name__ == "__main__":
    main()
