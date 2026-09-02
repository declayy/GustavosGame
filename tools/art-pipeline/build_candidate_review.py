"""Compose local detail candidates over the authored base background for review."""

from __future__ import annotations

import hashlib
import json
from pathlib import Path

from PIL import Image, ImageDraw, ImageEnhance, ImageFilter


ROOT = Path(__file__).resolve().parents[2]
TOOLS = Path("F:/GustavosTools/GustavosArt")
OUT = TOOLS / "generated"
BACKGROUND = ROOT / "Codebereich/base_scene.png"
ASSETS = [
    ("HQ T5 detail candidate", OUT / "headquarters_t05_detail_candidate_v002.png", (836, 210), 280),
    ("Barracks T5 detail candidate", OUT / "barracks_t05_detail_candidate_v001.png", (1205, 470), 280),
]


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def trim(path: Path, width: int) -> Image.Image:
    image = Image.open(path).convert("RGBA")
    bbox = image.getchannel("A").getbbox()
    if bbox is None:
        raise ValueError(f"empty alpha: {path}")
    image = image.crop(bbox)
    image = image.crop((0, 0, image.width, max(1, round(image.height * 0.72))))
    scale = width / image.width
    image = image.resize((width, round(image.height * scale)), Image.Resampling.LANCZOS)
    alpha = image.getchannel("A")
    rgb = ImageEnhance.Brightness(image.convert("RGB")).enhance(0.78)
    rgb = ImageEnhance.Color(rgb).enhance(0.72)
    rgb = ImageEnhance.Contrast(rgb).enhance(1.12)
    rgb = Image.blend(rgb, Image.new("RGB", rgb.size, (71, 88, 99)), 0.10)
    rgb.putalpha(alpha)
    return rgb


def add_ground_shadow(canvas: Image.Image, sprite: Image.Image, x: int, y: int) -> None:
    alpha = sprite.getchannel("A").filter(ImageFilter.GaussianBlur(12))
    shadow = Image.new("RGBA", sprite.size, (0, 0, 0, 0))
    shadow.putalpha(alpha.point(lambda value: int(value * 0.36)))
    canvas.alpha_composite(shadow, (x + 9, y + 12))


def main() -> int:
    OUT.mkdir(parents=True, exist_ok=True)
    canvas = ImageEnhance.Contrast(Image.open(BACKGROUND).convert("RGBA")).enhance(1.08)
    canvas = ImageEnhance.Color(canvas).enhance(0.94)
    draw = ImageDraw.Draw(canvas, "RGBA")
    placements = []
    for label, path, center, width in ASSETS:
        sprite = trim(path, width)
        x, y = round(center[0] - sprite.width / 2), round(center[1] - sprite.height / 2)
        add_ground_shadow(canvas, sprite, x, y)
        canvas.alpha_composite(sprite, (x, y))
        label_y = max(6, min(canvas.height - 30, y - 28))
        draw.rounded_rectangle((x, label_y, x + min(sprite.width, 270), label_y + 24), radius=5, fill=(3, 12, 18, 210), outline=(90, 235, 220, 220), width=2)
        draw.text((x + 10, label_y + 6), label, fill=(210, 255, 245, 245))
        placements.append({"label": label, "source": str(path), "sha256": sha256(path), "center": list(center), "width": width, "rect": [x, y, sprite.width, sprite.height]})
    output = OUT / "base_t01_candidate_review.png"
    canvas.save(output)
    manifest = {"artifact": "T1 candidate integration review", "background": str(BACKGROUND), "placements": placements, "review_only": True, "runtime_ready": False}
    (TOOLS / "manifests").mkdir(parents=True, exist_ok=True)
    (TOOLS / "manifests/base_t01_candidate_review.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")
    print(output)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
