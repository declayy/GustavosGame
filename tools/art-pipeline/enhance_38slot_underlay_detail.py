"""Deterministic material/detail pass for the 38-slot base review render.

This is intentionally an image-only pass. It does not move lots, walls or the
camera and never writes to Unity runtime resources.
"""
from __future__ import annotations

import hashlib
import random
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageEnhance


ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "art/production/base-underlay-v3/base_underlay_38slot_diagonal_candidate_v004.png"
OUTPUT = ROOT / "art/production/base-underlay-v3/base_underlay_38slot_diagonal_candidate_v005.png"


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main() -> None:
    rng = random.Random(29082638)
    base = Image.open(SOURCE).convert("RGBA")
    width, height = base.size

    # Fine material breakup: low amplitude, multi-scale noise keeps the
    # foundations readable while removing the sterile flat-grey appearance.
    noise = Image.effect_noise((width, height), 18).convert("L")
    noise = ImageEnhance.Contrast(noise).enhance(1.35)
    tint = Image.new("RGBA", (width, height), (108, 94, 82, 0))
    tint.putalpha(noise.point(lambda value: max(0, min(34, int((value - 128) * 0.24 + 16)))))
    base = Image.alpha_composite(base, tint)

    detail = Image.new("RGBA", (width, height), (0, 0, 0, 0))
    draw = ImageDraw.Draw(detail)

    # Hairline cracks follow the broad diagonal reading of the fixed camera.
    for _ in range(115):
        x = rng.randint(30, width - 30)
        y = rng.randint(30, height - 30)
        if rng.random() < 0.52:
            dx, dy = rng.randint(8, 32), rng.randint(4, 17)
        else:
            dx, dy = rng.randint(-32, -8), rng.randint(4, 17)
        points = [(x, y)]
        for _ in range(rng.randint(2, 4)):
            x += dx // 3 + rng.randint(-3, 3)
            y += dy // 3 + rng.randint(-2, 2)
            points.append((x, y))
        color = rng.choice([(32, 35, 36, 75), (72, 50, 42, 58), (18, 26, 28, 68)])
        draw.line(points, fill=color, width=rng.choice([1, 1, 2]))

    # Rust and oil stains are sparse and kept away from the bright foundation
    # faces by using soft, low-opacity ellipses.
    for _ in range(38):
        x = rng.randint(70, width - 70)
        y = rng.randint(80, height - 65)
        rx, ry = rng.randint(5, 22), rng.randint(2, 9)
        color = rng.choice([(102, 53, 31, 28), (42, 30, 25, 34), (133, 74, 38, 24)])
        draw.ellipse((x - rx, y - ry, x + rx, y + ry), fill=color)

    # Small weed tufts make open edges feel abandoned without becoming props.
    for _ in range(75):
        x = rng.choice([rng.randint(24, 205), rng.randint(width - 205, width - 24), rng.randint(80, width - 80)])
        y = rng.choice([rng.randint(height - 90, height - 22), rng.randint(100, height - 100)])
        if rng.random() < 0.45 and not (y > height - 105):
            continue
        color = rng.choice([(45, 68, 53, 120), (63, 83, 56, 100), (32, 56, 52, 110)])
        draw.line((x, y, x + rng.randint(-4, 4), y - rng.randint(4, 12)), fill=color, width=1)
        draw.line((x + 1, y, x + rng.randint(3, 8), y - rng.randint(3, 9)), fill=color, width=1)

    # Puddles at the exposed perimeter; blurred rims preserve the isometric
    # floor while providing the wet, post-collapse material cue.
    puddles = Image.new("RGBA", (width, height), (0, 0, 0, 0))
    puddle_draw = ImageDraw.Draw(puddles)
    for x, y, rx, ry in [(110, 724, 42, 9), (270, 760, 28, 7), (1100, 742, 45, 10), (1160, 280, 26, 7), (934, 164, 32, 7)]:
        puddle_draw.ellipse((x - rx, y - ry, x + rx, y + ry), fill=(14, 52, 62, 76), outline=(95, 142, 149, 70), width=1)
    puddles = puddles.filter(ImageFilter.GaussianBlur(1.2))
    base = Image.alpha_composite(base, puddles)

    # Retain the warm/cold lighting language already present in v004 and add
    # restrained marker glows around the existing corner lights.
    glow = Image.new("RGBA", (width, height), (0, 0, 0, 0))
    glow_draw = ImageDraw.Draw(glow)
    for x, y, color in [(992, 758, (255, 164, 62, 90)), (246, 46, (74, 205, 216, 80)), (1150, 760, (76, 190, 208, 80))]:
        glow_draw.ellipse((x - 12, y - 12, x + 12, y + 12), fill=color)
    glow = glow.filter(ImageFilter.GaussianBlur(9))

    detail = detail.filter(ImageFilter.GaussianBlur(0.15))
    base = Image.alpha_composite(base, detail)
    base = Image.alpha_composite(base, glow)

    # Subtle cinematic grade, with the center kept open for readable lots.
    vignette = Image.new("L", (width, height), 0)
    vd = ImageDraw.Draw(vignette)
    vd.ellipse((-width * 0.12, -height * 0.12, width * 1.12, height * 1.12), fill=150)
    vignette = vignette.filter(ImageFilter.GaussianBlur(90))
    edge = Image.new("RGBA", (width, height), (7, 12, 18, 0))
    edge.putalpha(vignette.point(lambda value: max(0, 92 - value)))
    base = Image.alpha_composite(base, edge)

    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    base.save(OUTPUT)
    print(OUTPUT)
    print("sha256", sha256(OUTPUT))


if __name__ == "__main__":
    main()
