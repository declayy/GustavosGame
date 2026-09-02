"""Generate the first complete unit reference row without touching Unity runtime files.

The sprites use one fixed three-quarter presentation, transparent RGBA output and
the same 1024px frame contract as the building references.  The art is deliberately
clean and readable at game scale: Shooter is narrow and ranged, Vehicle is heavy
and mechanical, Infantry is broad and armored as the requested tank silhouette.
"""
from __future__ import annotations

import json
import math
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

HERE = Path(__file__).resolve().parent
OUT = HERE / "output"
SIZE = 1024
SCALE = 4

PALETTES = {
    "Shooter": ((183, 39, 43, 255), (221, 82, 63, 255), (57, 66, 76, 255), (244, 181, 72, 255)),
    "Vehicle": ((39, 112, 150, 255), (78, 168, 202, 255), (42, 50, 59, 255), (242, 177, 64, 255)),
    "Infantry": ((152, 108, 46, 255), (214, 169, 78, 255), (57, 62, 70, 255), (238, 194, 89, 255)),
}

def sc(v: float) -> int:
    return int(round(v * SIZE / 1024))

def poly(draw: ImageDraw.ImageDraw, pts, fill, outline=(20, 24, 31, 255), width=8):
    p = [(sc(x), sc(y)) for x, y in pts]
    draw.polygon(p, fill=fill)
    if outline:
        draw.line(p + [p[0]], fill=outline, width=max(2, sc(width)), joint="curve")

def ellipse(draw, box, fill, outline=(20, 24, 31, 255), width=8):
    b = tuple(sc(v) for v in box)
    draw.ellipse(b, fill=fill, outline=outline, width=max(2, sc(width)))

def rect(draw, box, fill, outline=(20, 24, 31, 255), width=8):
    b = tuple(sc(v) for v in box)
    draw.rounded_rectangle(b, radius=sc(10), fill=fill, outline=outline, width=max(2, sc(width)))

def line(draw, pts, fill, width=8):
    draw.line([(sc(x), sc(y)) for x, y in pts], fill=fill, width=max(2, sc(width)), joint="curve")

def tint(c, factor):
    return tuple(max(0, min(255, int(v * factor))) for v in c[:3]) + (255,)

def add_glow(im, center, color, radius):
    glow = Image.new("RGBA", im.size, (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    x, y = sc(center[0]), sc(center[1])
    gd.ellipse((x - sc(radius), y - sc(radius), x + sc(radius), y + sc(radius)), fill=(*color[:3], 110))
    glow = glow.filter(ImageFilter.GaussianBlur(sc(radius * 0.7)))
    im.alpha_composite(glow)

def badge(draw, cls, tier, accent):
    # Small tier marker remains readable in the roster and makes progression explicit.
    x, y = 820, 860
    rect(draw, (x, y, x + 116, y + 54), (17, 22, 29, 235), accent, 5)
    label = f"T{tier}"
    try:
        from PIL import ImageFont
        font = ImageFont.truetype("arial.ttf", sc(28))
    except Exception:
        font = None
    draw.text((sc(x + 26), sc(y + 8)), label, fill=(248, 240, 218, 255), font=font)

def base_canvas():
    im = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    shadow = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow)
    sd.ellipse((sc(228), sc(804), sc(806), sc(918)), fill=(0, 0, 0, 135))
    shadow = shadow.filter(ImageFilter.GaussianBlur(sc(24)))
    im.alpha_composite(shadow)
    return im

def draw_shooter(im, tier):
    base, hi, dark, glow = PALETTES["Shooter"]
    d = ImageDraw.Draw(im)
    growth = (tier - 1) * 5
    # Compact three-quarter stance: rear shoulder sits higher and the rifle points down-right.
    poly(d, [(402, 414), (560, 382 - growth), (672, 458), (638, 692), (416, 720), (346, 560)], base)
    poly(d, [(560, 382 - growth), (672, 458), (638, 692), (548, 640), (548, 420)], tint(base, .72), None)
    ellipse(d, (430, 264 - growth, 602, 432 - growth), (207, 165, 126, 255))
    poly(d, [(420, 287 - growth), (600, 272 - growth), (616, 338 - growth), (434, 350 - growth)], dark)
    rect(d, (424, 348 - growth, 608, 390 - growth), hi, dark, 6)
    # Eyes/visor and scarf.
    rect(d, (472, 346 - growth, 570, 372 - growth), (19, 27, 35, 255), (19, 24, 31, 255), 4)
    rect(d, (488, 351 - growth, 548, 361 - growth), glow, None, 1)
    # Chest harness and pouches.
    line(d, [(418, 438), (636, 640)], hi, 12)
    for i in range(3): rect(d, (392 + i * 54, 602, 438 + i * 54, 658), dark, (19, 24, 31, 255), 5)
    # Rifle with stock, barrel and scope.
    line(d, [(474, 492), (706, 738)], dark, 38)
    line(d, [(474, 492), (706, 738)], hi, 15)
    line(d, [(690, 722), (762, 796)], dark, 18)
    line(d, [(548, 548), (618, 468)], dark, 18)
    ellipse(d, (600, 452, 636, 488), glow, dark, 5)
    # Boots and tier progression plates.
    poly(d, [(410, 704), (492, 708), (470, 836), (364, 836)], dark)
    poly(d, [(540, 692), (624, 686), (694, 824), (592, 842)], dark)
    for i in range(min(5, 1 + tier // 2)):
        rect(d, (382 + i * 38, 502, 412 + i * 38, 542), glow, dark, 4)
    if tier >= 6:
        line(d, [(410, 414), (368, 346 - growth)], hi, 12)
        line(d, [(368, 346 - growth), (336, 318 - growth)], dark, 10)
    if tier >= 9:
        add_glow(im, (488, 352 - growth), glow, 34)
    badge(d, "Shooter", tier, glow)

def draw_infantry(im, tier):
    base, hi, dark, glow = PALETTES["Infantry"]
    d = ImageDraw.Draw(im)
    growth = (tier - 1) * 6
    # Broad, low center of gravity: silhouette reads as a calm front-line tank.
    poly(d, [(316, 456), (452, 386 - growth), (654, 410 - growth), (748, 548), (706, 734), (368, 742), (282, 584)], base)
    poly(d, [(654, 410 - growth), (748, 548), (706, 734), (574, 686), (574, 432 - growth)], tint(base, .68), None)
    # Massive helmet and visor.
    ellipse(d, (372, 230 - growth, 654, 452 - growth), dark)
    poly(d, [(372, 294 - growth), (640, 276 - growth), (672, 346 - growth), (392, 370 - growth)], hi)
    rect(d, (414, 350 - growth, 626, 410 - growth), (13, 20, 26, 255), dark, 7)
    rect(d, (458, 366 - growth, 578, 382 - growth), glow, None, 1)
    # Shoulder armor exaggerates the requested broad tank build.
    ellipse(d, (228, 444, 418, 650), hi, dark, 10)
    ellipse(d, (632, 432, 820, 634), hi, dark, 10)
    poly(d, [(390, 456), (620, 440), (682, 668), (326, 674)], dark)
    poly(d, [(430, 468), (584, 456), (620, 634), (378, 640)], base)
    rect(d, (432, 506, 588, 600), hi, dark, 7)
    line(d, [(510, 520), (510, 590)], dark, 8)
    # Shield and heavy gauntlets.
    ellipse(d, (252, 574, 410, 760), hi, dark, 10)
    poly(d, [(330, 608), (364, 648), (340, 704), (300, 668)], glow, dark, 5)
    ellipse(d, (640, 596, 780, 748), dark, dark, 8)
    # Thick legs.
    poly(d, [(370, 700), (526, 700), (516, 844), (326, 844)], dark)
    poly(d, [(548, 692), (688, 688), (770, 834), (580, 844)], dark)
    for i in range(min(5, 1 + tier // 2)):
        rect(d, (402 + i * 38, 534, 432 + i * 38, 570), glow, dark, 4)
    if tier >= 5:
        for x in [296, 724]:
            line(d, [(x, 470), (x + (-42 if x < 500 else 42), 400)], hi, 14)
    if tier >= 8:
        add_glow(im, (510, 374 - growth), glow, 44)
    badge(d, "Infantry", tier, glow)

def draw_vehicle(im, tier):
    base, hi, dark, glow = PALETTES["Vehicle"]
    d = ImageDraw.Draw(im)
    grow = (tier - 1) * 4
    # Three-quarter armored chassis with readable front and right side planes.
    poly(d, [(238, 554), (612, 458 - grow), (804, 548), (744, 720), (342, 764), (202, 664)], dark)
    poly(d, [(238, 554), (612, 458 - grow), (620, 624), (306, 674), (202, 664)], base)
    poly(d, [(612, 458 - grow), (804, 548), (744, 720), (620, 624)], tint(base, .68), None)
    # Wheels / tracks.
    for x, y, r in [(276, 696, 76), (430, 720, 82), (652, 694, 82), (746, 648, 66)]:
        ellipse(d, (x-r, y-r, x+r, y+r), (16, 22, 28, 255), dark, 8)
        ellipse(d, (x-r*.55, y-r*.55, x+r*.55, y+r*.55), hi, dark, 6)
        ellipse(d, (x-r*.18, y-r*.18, x+r*.18, y+r*.18), glow, dark, 4)
    # Cabin and turret.
    poly(d, [(364, 474), (522, 394 - grow), (672, 442), (626, 566), (382, 596)], hi)
    poly(d, [(522, 394 - grow), (672, 442), (626, 566), (548, 526)], tint(hi, .66), None)
    poly(d, [(426, 472), (526, 426 - grow), (608, 450), (586, 506), (446, 530)], (180, 221, 230, 255), dark, 6)
    ellipse(d, (468, 320 - grow, 652, 470 - grow), base, dark, 10)
    poly(d, [(536, 352 - grow), (736, 268 - grow), (762, 304 - grow), (584, 404 - grow)], dark)
    line(d, [(580, 372 - grow), (754, 286 - grow)], hi, 12)
    ellipse(d, (716, 270 - grow, 770, 324 - grow), glow, dark, 5)
    # Extra armor bands scale with tier.
    for i in range(min(6, 1 + tier // 2)):
        x = 278 + i * 66
        line(d, [(x, 584), (x + 20, 690)], glow if i % 2 else hi, 10)
    if tier >= 6:
        rect(d, (280, 520, 360, 566), glow, dark, 5)
        rect(d, (660, 536, 740, 582), glow, dark, 5)
    if tier >= 9:
        add_glow(im, (744, 296 - grow), glow, 42)
    badge(d, "Vehicle", tier, glow)

def build(cls, tier):
    im = base_canvas()
    if cls == "Shooter": draw_shooter(im, tier)
    elif cls == "Infantry": draw_infantry(im, tier)
    elif cls == "Vehicle": draw_vehicle(im, tier)
    else: raise ValueError(cls)
    return im

def overview(files):
    sheet = Image.new("RGBA", (2048, 4096), (10, 14, 20, 255))
    d = ImageDraw.Draw(sheet)
    for index, (cls, tier, path) in enumerate(files):
        row, col = divmod(index, 5)
        im = Image.open(path).convert("RGBA").resize((384, 384), Image.Resampling.LANCZOS)
        x, y = 44 + col * 400, 42 + row * 650
        sheet.alpha_composite(im, (x, y))
        d.text((x + 18, y + 402), f"{cls} · T{tier}", fill=(231, 225, 208, 255))
    sheet.save(OUT / "overview.png")

def main():
    OUT.mkdir(parents=True, exist_ok=True)
    files = []
    for cls in ["Shooter", "Vehicle", "Infantry"]:
        for tier in range(1, 11):
            path = OUT / f"unit_{cls}_t{tier:02d}.png"
            build(cls, tier).save(path)
            files.append((cls, tier, path))
    overview(files)
    report = {
        "schemaVersion": 1,
        "camera": "fixed-three-quarter-reference",
        "framePixels": [SIZE, SIZE],
        "format": "RGBA PNG",
        "classes": ["Shooter", "Vehicle", "Infantry"],
        "tiers": list(range(1, 11)),
        "assets": [{"class": cls, "tier": tier, "file": path.name} for cls, tier, path in files],
        "runtimeReady": False,
        "artApproved": False,
        "notes": [
            "Reference sprites are kept outside active Unity Resources.",
            "Infantry deliberately uses a broad, heavy tank silhouette.",
            "No gameplay, login, license or database files were changed.",
        ],
    }
    (OUT / "report.json").write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
    print(json.dumps({"status": "generated", "files": len(files), "output": str(OUT)}, ensure_ascii=False))

if __name__ == "__main__":
    main()
