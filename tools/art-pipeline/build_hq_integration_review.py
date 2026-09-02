"""Place the new HQ master into the empty base scene without review overlays."""

from __future__ import annotations

from pathlib import Path

from PIL import Image, ImageFilter


ROOT = Path(__file__).resolve().parents[2]
BACKGROUND = ROOT / "Codebereich/base_scene.png"
ASSETS = [
    (ROOT / "art/production/art-direction/buildings/headquarters_t01_master_v002.png", (836, 205), 350),
    (ROOT / "art/production/art-direction/buildings/barracks_t01_master_v001.png", (1210, 485), 310),
]
OUTPUT = ROOT / "art/production/art-direction/base/base_hq_barracks_integration_v001.png"


def main() -> int:
    canvas = Image.open(BACKGROUND).convert("RGBA")
    for path, center, target_width in ASSETS:
        sprite = Image.open(path).convert("RGBA")
        bbox = sprite.getchannel("A").getbbox()
        if bbox is None:
            raise ValueError(f"empty alpha channel: {path}")
        sprite = sprite.crop(bbox)
        ratio = target_width / sprite.width
        sprite = sprite.resize((target_width, round(sprite.height * ratio)), Image.Resampling.LANCZOS)
        x = round(center[0] - sprite.width / 2)
        y = round(center[1] - sprite.height / 2)
        shadow = Image.new("RGBA", sprite.size, (0, 0, 0, 0))
        shadow.putalpha(sprite.getchannel("A").filter(ImageFilter.GaussianBlur(9)).point(lambda value: round(value * 0.28)))
        canvas.alpha_composite(shadow, (x + 6, y + 10))
        canvas.alpha_composite(sprite, (x, y))
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    canvas.save(OUTPUT)
    print(OUTPUT)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
