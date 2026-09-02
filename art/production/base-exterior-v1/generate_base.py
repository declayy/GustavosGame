"""Generate fixed-angle exterior base references for T1-T10.

Variants are intentionally explicit: front gate, left flank and rear service
view.  The base is a settlement-level asset, separate from individual building
sprites, and remains outside active Unity Resources until the loader contract is
approved.
"""
from __future__ import annotations

import hashlib
import json
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

HERE = Path(__file__).resolve().parent
OUT = HERE / "output"
SIZE = 1024

def c(base, factor=1.0):
    return tuple(max(0, min(255, int(v * factor))) for v in base) + (255,)

def poly(d, pts, fill, outline=(16, 22, 28, 255), width=8):
    p = [(int(x), int(y)) for x, y in pts]
    d.polygon(p, fill=fill)
    if outline: d.line(p + [p[0]], fill=outline, width=width, joint="curve")

def rect(d, box, fill, outline=(16, 22, 28, 255), width=8):
    d.rounded_rectangle(tuple(int(v) for v in box), radius=10, fill=fill, outline=outline, width=width)

def ellipse(d, box, fill, outline=(16, 22, 28, 255), width=8):
    d.ellipse(tuple(int(v) for v in box), fill=fill, outline=outline, width=width)

def line(d, pts, fill, width=8):
    d.line([(int(x), int(y)) for x, y in pts], fill=fill, width=width, joint="curve")

def draw_base(tier, variant):
    palette = [(86, 98, 103), (116, 129, 130), (145, 145, 128), (175, 155, 99), (92, 131, 141)]
    base = palette[(tier - 1) % len(palette)]
    accent = (200, 56 + tier * 7, 55 + tier * 4)
    metal = (47 + tier * 5, 60 + tier * 4, 68 + tier * 3)
    glow = (246, 180 + min(50, tier * 3), 64)
    im = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    sh = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    sd = ImageDraw.Draw(sh)
    sd.ellipse((146, 752, 884, 932), fill=(0, 0, 0, 150))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(26)))
    d = ImageDraw.Draw(im)

    # Fixed isometric settlement footprint.
    poly(d, [(160, 640), (506, 498), (868, 642), (508, 812)], c(base, .58), (15, 21, 27, 255), 10)
    wall_h = 34 + tier * 5
    tower_h = 76 + tier * 7
    # Wall runs and corner towers establish the base silhouette.
    wall = c(metal, .95)
    poly(d, [(176, 610), (506, 476), (838, 612), (838, 612 + wall_h), (506, 754), (176, 648)], wall)
    for x, y in [(188, 586), (506, 454), (824, 590)]:
        ellipse(d, (x - 42, y - tower_h, x + 42, y + 18), c(metal, .72), (14, 20, 26, 255), 10)
        rect(d, (x - 30, y - tower_h + 28, x + 30, y - tower_h + 52), glow, (14, 20, 26, 255), 5)
        line(d, [(x, y - tower_h + 6), (x, y - tower_h - 24)], glow, 8)
    # Main command core grows every tier but remains inside the wall ring.
    core_w = 226 + tier * 7
    core_h = 152 + tier * 9
    poly(d, [(506 - core_w, 542), (506, 482 - tier * 4), (506 + core_w, 542),
             (506 + core_w - 16, 542 + core_h), (506, 646 + core_h), (506 - core_w + 16, 542 + core_h)], c(base, 1.03))
    poly(d, [(506 - core_w + 16, 542 + core_h), (506, 646 + core_h), (506, 646 + core_h + 26),
             (506 - core_w + 16, 542 + core_h + 26)], c(base, .68), (14, 20, 26, 255), 7)
    # Command crown and antenna.
    rect(d, (438, 446 - tier * 4, 574, 496 - tier * 4), c(metal, 1.12), (14, 20, 26, 255), 7)
    ellipse(d, (480, 420 - tier * 4, 532, 472 - tier * 4), accent, (14, 20, 26, 255), 6)
    line(d, [(506, 420 - tier * 4), (506, 330 - tier * 5)], glow, 9)
    ellipse(d, (488, 310 - tier * 5, 524, 346 - tier * 5), glow, (14, 20, 26, 255), 5)
    # Tier marker bands and windows.
    for i in range(min(8, 2 + tier // 2)):
        x = 418 + i * 30
        rect(d, (x, 550 + tier * 2, x + 18, 574 + tier * 2), glow if i % 2 else accent, (14, 20, 26, 255), 4)
    for i in range(3 + tier // 3):
        x = 358 + i * 74
        rect(d, (x, 670 + tier * 4, x + 36, 716 + tier * 4), (24, 31, 37, 255), glow, 5)

    if variant == "front_gate":
        gate_y = 764
        rect(d, (394, gate_y - 74, 618, gate_y + 8), accent, (14, 20, 26, 255), 9)
        line(d, [(506, gate_y - 66), (506, gate_y - 4)], glow, 8)
        for x in [356, 656]: line(d, [(x, 648), (x, gate_y - 22)], metal, 11)
    elif variant == "left_flank":
        for i in range(3 + tier // 3):
            x = 270 + i * 82
            rect(d, (x, 624 - i * 11, x + 46, 672 - i * 11), accent, (14, 20, 26, 255), 6)
        line(d, [(246, 590), (196, 510 - tier * 3)], glow, 8)
    elif variant == "rear_service":
        rect(d, (426, 596, 586, 716), metal, (14, 20, 26, 255), 9)
        for i in range(3): rect(d, (448 + i * 42, 620, 476 + i * 42, 684), glow if i == 1 else accent, (14, 20, 26, 255), 5)
        for x in [250, 760]: line(d, [(x, 626), (x, 512 - tier * 3)], metal, 9)
    # Explicit T badge.
    rect(d, (812, 856, 938, 908), (15, 21, 27, 230), glow, 5)
    try:
        from PIL import ImageFont
        font = ImageFont.truetype("arial.ttf", 29)
    except Exception:
        font = None
    d.text((844, 866), f"T{tier}", fill=(248, 238, 211, 255), font=font)
    return im

def main():
    OUT.mkdir(parents=True, exist_ok=True)
    assets = []
    variants = ["front_gate", "left_flank", "rear_service"]
    for tier in range(1, 11):
        for variant in variants:
            path = OUT / f"BaseExterior_{variant}_t{tier:02d}.png"
            draw_base(tier, variant).save(path)
            assets.append({"variant": variant, "tier": tier, "file": path.name, "sha256": hashlib.sha256(path.read_bytes()).hexdigest()})
    sheet = Image.new("RGBA", (2048, 4096), (9, 13, 18, 255))
    d = ImageDraw.Draw(sheet)
    for index, asset in enumerate(assets):
        row, col = divmod(index, 3)
        im = Image.open(OUT / asset["file"]).resize((600, 600), Image.Resampling.LANCZOS)
        x, y = 34 + col * 670, 28 + row * 410
        sheet.alpha_composite(im, (x, y))
        d.text((x + 16, y + 603), f"{asset['variant']} · T{asset['tier']}", fill=(232, 225, 208, 255))
    sheet.save(OUT / "overview.png")
    report = {"schemaVersion": 1, "framePixels": [SIZE, SIZE], "format": "RGBA PNG", "variants": variants,
              "tiers": list(range(1, 11)), "assets": assets, "runtimeReady": False, "artApproved": False,
              "notes": ["Base exterior is separate from building sprites.", "No active Unity Resources or runtime code changed."]}
    (OUT / "report.json").write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
    print(json.dumps({"status": "generated", "files": len(assets), "output": str(OUT)}, ensure_ascii=False))

if __name__ == "__main__": main()
