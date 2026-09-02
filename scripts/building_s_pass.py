"""Deterministic premium raster pass for the active building sprites.

The pass preserves the baked camera, canvas, alpha and filenames. It adds a
shared authored treatment (outline, ground shadow, material grain, faction
accents and tier-specific panel language) without replacing the reversible
source set. Runtime installation is intentionally a separate reviewed step.
"""
from __future__ import annotations

import hashlib
import json
import random
import re
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageEnhance, ImageFilter

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Codebereich" / "Client" / "Assets" / "Resources" / "Apocalypse" / "Buildings"
OUT = ROOT / "art" / "production" / "buildings-v3"
SPRITES = OUT / "sprites"
REPORT = OUT / "report.json"
NAME_RE = re.compile(r"^(?P<family>.+)_t(?P<tier>\d+)$")

ACCENTS = {
    "Barracks": (170, 55, 42), "Embassy": (54, 120, 165), "Farm": (112, 150, 58),
    "Headquarters": (207, 115, 46), "Hospital": (66, 172, 176), "House": (183, 103, 54),
    "Refinery": (218, 93, 37), "ResearchLab": (119, 96, 188), "Sawmill": (151, 86, 43),
    "ShootingRange": (197, 54, 43), "SteelMill": (224, 108, 37), "VehicleDepot": (49, 142, 142),
    "Wall_corner": (174, 56, 46), "Wall_gate": (225, 121, 42), "Wall_straight": (117, 129, 139),
    "Wall_tower": (176, 71, 48), "Warehouse": (188, 83, 42),
}


def rgba_layer(size: tuple[int, int], color: tuple[int, int, int, int]) -> Image.Image:
    return Image.new("RGBA", size, color)


def clipped_overlay(image: Image.Image, overlay: Image.Image, alpha: Image.Image) -> Image.Image:
    clipped = ImageChops.multiply(overlay.getchannel("A"), alpha)
    overlay.putalpha(clipped)
    return Image.alpha_composite(image, overlay)


def enhance(path: Path) -> tuple[Image.Image, dict]:
    match = NAME_RE.match(path.stem)
    if not match:
        raise ValueError(path.name)
    family, tier = match.group("family"), int(match.group("tier"))
    with Image.open(path) as opened:
        image = opened.convert("RGBA")
    alpha = image.getchannel("A")
    bbox = alpha.getbbox()
    if bbox is None:
        raise ValueError(f"empty alpha: {path.name}")
    width, height = image.size
    x0, y0, x1, y1 = bbox
    accent = ACCENTS.get(family, (191, 74, 48))
    strength = min(120, 45 + tier * 7)

    # Grounded shadow and a readable painted outline survive map-scale viewing.
    shifted = Image.new("L", image.size, 0)
    shifted.paste(alpha, (min(8, width // 128), min(10, height // 128)))
    shadow_mask = shifted.filter(ImageFilter.GaussianBlur(max(3, width // 260)))
    shadow = rgba_layer(image.size, (4, 7, 9, 0))
    shadow.putalpha(shadow_mask.point(lambda value: min(64, value // 7)))
    result = Image.alpha_composite(shadow, image)
    outline = ImageChops.subtract(alpha.filter(ImageFilter.MaxFilter(7)), alpha)
    outline_layer = rgba_layer(image.size, (19, 24, 28, 0))
    outline_layer.putalpha(outline.point(lambda value: min(92, value)))
    result = Image.alpha_composite(outline_layer, result)

    # Deterministic surface grain avoids flat, procedural blocks while leaving
    # transparent pixels and the baked silhouette untouched.
    pixels = result.load()
    seed = int(hashlib.sha256(path.name.encode("utf-8")).hexdigest()[:12], 16)
    rng = random.Random(seed)
    for y in range(y0, y1):
        for x in range(x0, x1):
            r, g, b, a = pixels[x, y]
            if a < 16:
                continue
            delta = rng.randint(-3 - tier // 3, 3 + tier // 3)
            pixels[x, y] = (max(0, min(255, r + delta)), max(0, min(255, g + delta)), max(0, min(255, b + delta)), a)

    accents = rgba_layer(image.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(accents)
    inset_x = max(4, (x1 - x0) // 14)
    inset_y = max(4, (y1 - y0) // 16)
    left, right = x0 + inset_x, x1 - inset_x
    top, bottom = y0 + inset_y, y1 - inset_y
    line_width = max(2, min(8, width // 220))
    accent_fill = (*accent, strength)
    # Family mark: a large, asymmetric plate and tier stripe, clipped to the
    # real sprite. The mark is intentionally different per family color.
    plate_y = top + (bottom - top) * (0.20 + (tier % 3) * 0.035)
    plate_w = max(10, int((right - left) * (0.10 + min(tier, 10) * 0.012)))
    plate_h = max(5, int((bottom - top) * .045))
    draw.rectangle((left, int(plate_y), left + plate_w, int(plate_y + plate_h)), fill=(*accent, min(92, strength)))
    for segment in range(3):
        start = left + int((right - left) * (0.12 + segment * .28))
        end = min(right, start + max(10, int((right - left) * .14)))
        stripe_y = bottom - max(8, int((bottom - top) * (.10 + (segment % 2) * .035)))
        draw.line((start, stripe_y, end, stripe_y), fill=(*accent, min(92, strength)), width=line_width)
    # Rivets and cable-like diagonal accents add authored asymmetry at every tier.
    for index in range(2 + tier // 4):
        px = left + int((right - left) * (0.12 + index * 0.29))
        py = top + int((bottom - top) * (0.08 + (index % 2) * .78))
        radius = max(1, line_width // 2)
        draw.ellipse((px - radius, py - radius, px + radius, py + radius), fill=(*accent, min(105, strength + 20)))
    if family.startswith("Wall_") or family in {"Headquarters", "VehicleDepot", "SteelMill"}:
        draw.line((right - plate_w, top, right, top + int((bottom - top) * .10)), fill=(*accent, 90), width=line_width)
    result = clipped_overlay(result, accents, alpha)
    result = ImageEnhance.Contrast(result).enhance(1.06 + tier * 0.004)
    result = ImageEnhance.Color(result).enhance(1.08)
    result.putalpha(alpha)
    return result, {"family": family, "tier": tier, "size": [width, height], "bbox": list(bbox), "accent": accent}


def main() -> None:
    paths = sorted(SOURCE.glob("*.png"))
    if len(paths) != 170:
        raise SystemExit(f"Expected 170 source sprites, found {len(paths)}")
    SPRITES.mkdir(parents=True, exist_ok=True)
    entries = []
    for path in paths:
        image, meta = enhance(path)
        target = SPRITES / path.name
        image.save(target, format="PNG", optimize=True)
        entries.append({"id": path.stem, "source": str(path.relative_to(ROOT)).replace("\\", "/"), "output": str(target.relative_to(ROOT)).replace("\\", "/"), **meta, "sha256": hashlib.sha256(target.read_bytes()).hexdigest()})
    result = {"schema": 1, "status": "premium-raster-candidate-complete", "sourceSet": "Apocalypse/Buildings", "reversible": True, "assetCount": len(entries), "rejected": 0, "runtimeInstalled": False, "assets": entries}
    OUT.mkdir(parents=True, exist_ok=True)
    REPORT.write_text(json.dumps(result, indent=2, ensure_ascii=False), encoding="utf-8")
    print(json.dumps({"status": result["status"], "assetCount": len(entries), "rejected": 0}, ensure_ascii=False))


if __name__ == "__main__":
    main()
