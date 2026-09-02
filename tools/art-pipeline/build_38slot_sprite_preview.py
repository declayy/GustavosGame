"""Compose a non-runtime integration preview on the 38-slot base candidate."""
from __future__ import annotations

from pathlib import Path
from PIL import Image, ImageFilter


ROOT = Path(__file__).resolve().parents[2]
BACKGROUND = ROOT / "art/production/base-underlay-v3/base_underlay_38slot_rectangular_elevated_candidate_v007.png"
SPRITE_ROOT = ROOT / "art/production/base-underlay-v3"
OUTPUT = ROOT / "art/production/base-underlay-v3/base_underlay_38slot_hq_barracks_preview_v001.png"


def place(canvas, path: Path, center, target_width):
    sprite = Image.open(path).convert("RGBA")
    bbox = sprite.getchannel("A").getbbox()
    if bbox is None:
        raise ValueError(f"Sprite has no alpha: {path}")
    sprite = sprite.crop(bbox)
    scale = target_width / sprite.width
    sprite = sprite.resize((target_width, round(sprite.height * scale)), Image.Resampling.LANCZOS)
    x = round(center[0] - sprite.width / 2)
    # Runtime sprites use the common ground pivot near the lower quarter;
    # place the visible contact edge just below the lot center.
    y = round(center[1] - sprite.height * 0.68)
    shadow = Image.new("RGBA", sprite.size, (0, 0, 0, 0))
    shadow.putalpha(sprite.getchannel("A").filter(ImageFilter.GaussianBlur(max(2, target_width // 28))).point(lambda v: round(v * 0.35)))
    canvas.alpha_composite(shadow, (x + max(2, target_width // 30), y + max(3, target_width // 22)))
    canvas.alpha_composite(sprite, (x, y))


def main():
    canvas = Image.open(BACKGROUND).convert("RGBA")
    # Preview coordinates are derived from the locked 30/-45 camera and the
    # 1240px guide scale (28 px per Unity world unit).
    place(canvas, SPRITE_ROOT / "headquarters_t01_alpha_candidate.png", (561, 266), 158)
    place(canvas, SPRITE_ROOT / "barracks_t01_alpha_candidate.png", (342, 266), 119)
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    canvas.save(OUTPUT)
    print(OUTPUT)


if __name__ == "__main__":
    main()
