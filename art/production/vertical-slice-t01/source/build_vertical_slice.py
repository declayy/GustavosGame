"""Build the first T1 base context review from the authored 3D renders.

This is a review artifact, not a runtime deployment. The base image is kept as
an independent background and every building is placed from its transparent
render at an explicit canvas anchor. That makes scale and composition changes
repeatable without changing the game's auth or client code.
"""
from __future__ import annotations

import hashlib
import json
from pathlib import Path

from PIL import Image, ImageDraw, ImageEnhance, ImageFilter


ROOT = Path(__file__).resolve().parents[4]
OUT = ROOT / "art" / "production" / "vertical-slice-t01" / "output"
BG = ROOT / "Codebereich" / "base_scene.png"


ASSETS = [
    {
        "id": "Headquarters_t1",
        "source": ROOT / "art/production/buildings-s-tier/Headquarters/revisions/r004/native/Headquarters_t1_native.png",
        "center": (836, 190),
        "width": 430,
        "cropBottom": 0.70,
        "role": "anchor_hq",
    },
    {
        "id": "Hospital_t1",
        "source": ROOT / "art/production/tier01-v1/output/Hospital_t1.png",
        "center": (455, 465),
        "width": 285,
        "cropBottom": 0.72,
        "role": "anchor_support",
    },
    {
        "id": "Barracks_t1",
        "source": ROOT / "art/production/buildings-s-tier/Barracks/revisions/r002/native/Barracks_t1_native.png",
        "center": (1210, 465),
        "width": 300,
        "cropBottom": 0.72,
        "role": "anchor_military",
    },
    {
        "id": "Warehouse_t1",
        "source": ROOT / "art/production/tier01-v1/output/Warehouse_t1.png",
        "center": (465, 700),
        "width": 285,
        "cropBottom": 0.72,
        "role": "anchor_economy",
    },
]


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def grade_background(image: Image.Image) -> Image.Image:
    """Make the supplied context darker at the edge and slightly clearer inside."""
    image = ImageEnhance.Contrast(image).enhance(1.08)
    image = ImageEnhance.Color(image).enhance(0.92)
    overlay = Image.new("RGBA", image.size, (3, 8, 12, 0))
    px = overlay.load()
    cx, cy = image.width / 2, image.height / 2
    for y in range(image.height):
        for x in range(image.width):
            dx = (x - cx) / (image.width * 0.62)
            dy = (y - cy) / (image.height * 0.72)
            edge = max(0.0, min(1.0, (dx * dx + dy * dy - 0.22) / 0.78))
            px[x, y] = (3, 8, 12, int(100 * edge))
    return Image.alpha_composite(image.convert("RGBA"), overlay)


def trimmed(path: Path, target_width: int, crop_bottom: float) -> Image.Image:
    image = Image.open(path).convert("RGBA")
    bbox = image.getbbox()
    if bbox is None:
        raise ValueError(f"empty alpha image: {path}")
    image = image.crop(bbox)
    # Native review renders include a detachable presentation plinth. The
    # context pass keeps the authored building but lets it touch the base scene.
    image = image.crop((0, 0, image.width, max(1, round(image.height * crop_bottom))))
    ratio = target_width / image.width
    return image.resize((target_width, round(image.height * ratio)), Image.Resampling.LANCZOS)


def shadow_for(sprite: Image.Image) -> Image.Image:
    alpha = sprite.getchannel("A")
    shadow = Image.new("RGBA", sprite.size, (0, 0, 0, 0))
    shadow.putalpha(alpha.filter(ImageFilter.GaussianBlur(9)).point(lambda v: int(v * 0.34)))
    shadow = shadow.transform(shadow.size, Image.AFFINE, (1, 0, -4, 0, 1, -7))
    return shadow


def paste_asset(canvas: Image.Image, item: dict) -> dict:
    sprite = trimmed(item["source"], item["width"], item.get("cropBottom", 0.72))
    x = round(item["center"][0] - sprite.width / 2)
    y = round(item["center"][1] - sprite.height / 2)
    shadow = shadow_for(sprite)
    canvas.alpha_composite(shadow, (x + 6, y + 10))
    canvas.alpha_composite(sprite, (x, y))
    return {
        "id": item["id"],
        "role": item["role"],
        "source": str(item["source"].relative_to(ROOT)).replace("\\", "/"),
        "sourceSha256": sha256(item["source"]),
        "center": list(item["center"]),
        "targetWidth": item["width"],
        "cropBottom": item.get("cropBottom", 0.72),
        "renderedSize": [sprite.width, sprite.height],
        "canvasRect": [x, y, sprite.width, sprite.height],
    }


def draw_slot_review(background: Image.Image) -> Image.Image:
    image = background.copy()
    draw = ImageDraw.Draw(image, "RGBA")
    slots = [
        ((520, 58), (1150, 315), "HQ PAD / T1 ANCHOR"),
        ((250, 360), (710, 660), "SUPPORT PAD"),
        ((1000, 360), (1455, 660), "MILITARY PAD"),
        ((260, 665), (710, 865), "ECONOMY PAD"),
    ]
    for (x1, y1), (x2, y2), label in slots:
        draw.rounded_rectangle((x1, y1, x2, y2), radius=10, outline=(66, 218, 205, 210), width=3)
        draw.rectangle((x1 + 8, y1 + 8, x1 + 170, y1 + 34), fill=(4, 18, 24, 195))
        draw.text((x1 + 16, y1 + 13), label, fill=(175, 255, 239, 235))
    draw.line((836, 90, 836, 830), fill=(255, 191, 85, 95), width=2)
    draw.line((170, 470, 1500, 470), fill=(255, 191, 85, 95), width=2)
    return image


def main() -> None:
    OUT.mkdir(parents=True, exist_ok=True)
    bg = grade_background(Image.open(BG))
    bg.save(OUT / "base_t01_background.png")
    draw_slot_review(bg).save(OUT / "base_t01_slot-review.png")

    final = bg.copy()
    placements = [paste_asset(final, item) for item in ASSETS]
    final.save(OUT / "base_t01_vertical-slice.png")
    manifest = {
        "artifact": "GustavosGame T1 base vertical slice",
        "runtimeReady": False,
        "reviewOnly": True,
        "background": {"path": str(BG.relative_to(ROOT)).replace("\\", "/"), "sha256": sha256(BG)},
        "canvas": list(final.size),
        "camera": {"projection": "orthographic", "pitchDegrees": 30, "yawDegrees": -45},
        "placements": placements,
        "next": [
            "replace current Hospital/Warehouse v1 anchors with S-pass authored sources",
            "add modular props and ambient figures as separate layers",
            "integrate the reviewed layout through the Unity sprite composition path",
            "add HUD and building radial selection only after composition review",
        ],
    }
    (OUT / "manifest.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")


if __name__ == "__main__":
    main()
