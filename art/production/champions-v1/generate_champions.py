"""Generate deterministic champion reference art outside Unity Resources.

The existing Nakama roster is the source of truth for ids and classes.  This
script intentionally creates presentation assets only; it does not alter
gameplay stats, login, licensing, or runtime loaders.
"""
from __future__ import annotations

import json
import math
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent
OUT = ROOT / "output"
SIZE = 1024
BG = (8, 13, 20, 0)

CHAMPIONS = [
    ("bastion", "Bastion", ["Miliz"], (191, 76, 70), "shield"),
    ("vega", "Vega", ["Schützen"], (70, 137, 205), "scope"),
    ("diesel", "Diesel", ["Fahrzeuge"], (212, 139, 55), "engine"),
    ("falke", "Falke", ["Schützen", "Fahrzeuge"], (103, 91, 191), "wing"),
    ("wall", "Wall", ["Miliz", "Schützen"], (61, 164, 139), "formation"),
    ("kolben", "Kolben", ["Miliz", "Fahrzeuge"], (164, 91, 62), "ram"),
    ("schnitter", "Schnitter", ["Zombie-Jäger"], (169, 74, 139), "scythe"),
]

FONT_PATHS = [
    Path("C:/Windows/Fonts/seguisb.ttf"),
    Path("C:/Windows/Fonts/arialbd.ttf"),
]


def font(size: int):
    for path in FONT_PATHS:
        if path.exists():
            return ImageFont.truetype(str(path), size)
    return ImageFont.load_default()


def poly(draw, pts, fill, outline=(22, 28, 38, 255), width=10):
    draw.polygon(pts, fill=fill)
    draw.line(pts + [pts[0]], fill=outline, width=width, joint="curve")


def icon(draw, kind: str, color):
    cx, cy = 512, 140
    if kind == "shield":
        poly(draw, [(cx-52, cy-38), (cx+52, cy-38), (cx+44, cy+34), (cx, cy+70), (cx-44, cy+34)], color, width=8)
        draw.line((cx, cy-20, cx, cy+36), fill=(245, 205, 94), width=8)
        draw.line((cx-20, cy+6, cx+20, cy+6), fill=(245, 205, 94), width=8)
    elif kind == "scope":
        draw.ellipse((cx-48, cy-48, cx+48, cy+48), outline=color, width=12)
        draw.line((cx-72, cy, cx+72, cy), fill=(245, 205, 94), width=8)
        draw.line((cx, cy-72, cx, cy+72), fill=(245, 205, 94), width=8)
    elif kind == "engine":
        draw.rounded_rectangle((cx-58, cy-44, cx+58, cy+44), radius=12, fill=color, outline=(22, 28, 38), width=9)
        for x in (-28, 0, 28):
            draw.line((cx+x, cy-28, cx+x, cy+28), fill=(245, 205, 94), width=7)
        draw.line((cx-86, cy, cx-58, cy), fill=(245, 205, 94), width=9)
        draw.line((cx+58, cy, cx+86, cy), fill=(245, 205, 94), width=9)
    elif kind == "wing":
        poly(draw, [(cx, cy+12), (cx-84, cy-44), (cx-50, cy+38), (cx, cy+66)], color, width=8)
        poly(draw, [(cx, cy+12), (cx+84, cy-44), (cx+50, cy+38), (cx, cy+66)], color, width=8)
    elif kind == "formation":
        for x in (-48, 0, 48):
            draw.rounded_rectangle((cx+x-22, cy-28, cx+x+22, cy+32), radius=8, fill=color, outline=(22, 28, 38), width=7)
    elif kind == "ram":
        poly(draw, [(cx-60, cy-42), (cx+30, cy-42), (cx+65, cy), (cx+30, cy+42), (cx-60, cy+42)], color, width=8)
        draw.line((cx-8, cy-28, cx-8, cy+28), fill=(245, 205, 94), width=8)
    else:  # scythe
        draw.line((cx-22, cy+58, cx+26, cy-54), fill=(245, 205, 94), width=12)
        draw.arc((cx-86, cy-76, cx+68, cy+48), 205, 315, fill=color, width=18)


def draw_portrait(champ, mode: str) -> Image.Image:
    cid, name, classes, color, kind = champ
    img = Image.new("RGBA", (SIZE, SIZE), BG)
    d = ImageDraw.Draw(img)
    # soft card halo, then a clean circular portrait plate
    d.rounded_rectangle((45, 45, 979, 979), radius=54, fill=(15, 24, 36, 235), outline=(43, 57, 75, 255), width=10)
    d.ellipse((130, 110, 894, 874), fill=(19, 31, 47, 255), outline=color + (255,), width=14)
    icon(d, kind, color + (255,))
    if mode == "portrait":
        # Head and shoulders, with role readable at thumbnail size.
        d.ellipse((365, 280, 659, 574), fill=(194, 140, 102, 255), outline=(22, 28, 38), width=12)
        d.polygon([(350, 340), (405, 232), (590, 224), (685, 344), (625, 320), (580, 282), (415, 300)], fill=color + (255,))
        d.ellipse((438, 398, 465, 428), fill=(20, 25, 32, 255))
        d.ellipse((559, 398, 586, 428), fill=(20, 25, 32, 255))
        d.line((488, 484, 540, 484), fill=(75, 36, 34, 255), width=12)
        poly(d, [(280, 830), (335, 585), (689, 585), (744, 830)], color + (255,), width=12)
        d.line((512, 610, 512, 810), fill=(245, 205, 94, 255), width=10)
    else:
        # Full-body idle silhouette.  Each class gets a different stance.
        wide = cid in {"bastion", "wall", "kolben"}
        torso = 150 if wide else 112
        d.ellipse((512-82, 230, 512+82, 394), fill=(194, 140, 102, 255), outline=(22, 28, 38), width=10)
        d.polygon([(512-torso, 380), (512+torso, 380), (512+torso+35, 655), (512+55, 745), (512-55, 745), (512-torso-35, 655)], fill=color + (255,))
        d.line((512, 404, 512, 700), fill=(245, 205, 94, 255), width=10)
        # shoulder armor / class prop
        d.ellipse((512-torso-48, 405, 512-torso+22, 520), fill=(35, 48, 63, 255), outline=(22, 28, 38), width=9)
        d.ellipse((512+torso-22, 405, 512+torso+48, 520), fill=(35, 48, 63, 255), outline=(22, 28, 38), width=9)
        if "Schützen" in classes:
            d.line((640, 490, 820, 345), fill=(30, 35, 45, 255), width=28)
            d.line((634, 490, 820, 345), fill=(245, 205, 94, 255), width=6)
        elif "Fahrzeuge" in classes:
            d.rounded_rectangle((638, 448, 812, 570), radius=18, fill=(43, 57, 69, 255), outline=(22, 28, 38), width=10)
            d.ellipse((660, 530, 722, 592), fill=(22, 28, 38, 255))
            d.ellipse((734, 530, 796, 592), fill=(22, 28, 38, 255))
        else:
            d.line((690, 430, 800, 680), fill=(245, 205, 94, 255), width=18)
            d.line((640, 550, 770, 550), fill=(245, 205, 94, 255), width=12)
        d.rectangle((430, 725, 488, 900), fill=(35, 48, 63, 255), outline=(22, 28, 38), width=8)
        d.rectangle((536, 725, 594, 900), fill=(35, 48, 63, 255), outline=(22, 28, 38), width=8)
    d.text((78, 910), name.upper(), font=font(42), fill=(240, 244, 249, 255))
    d.text((78, 955), "  ·  ".join(classes), font=font(22), fill=(170, 185, 201, 255))
    return img


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    records = []
    for champ in CHAMPIONS:
        cid, name, classes, color, kind = champ
        for mode in ("portrait", "idle"):
            filename = f"Champion_{cid}_{mode}.png"
            draw_portrait(champ, mode).save(OUT / filename)
            records.append({"id": cid, "name": name, "classes": classes, "mode": mode, "file": filename})
    cols, cell_w, cell_h = 2, 1024, 720
    overview = Image.new("RGBA", (cols * cell_w, math.ceil(len(CHAMPIONS) / cols) * cell_h), (8, 13, 20, 255))
    for i, champ in enumerate(CHAMPIONS):
        x, y = (i % cols) * cell_w, (i // cols) * cell_h
        card = draw_portrait(champ, "portrait").resize((460, 460), Image.Resampling.LANCZOS)
        overview.alpha_composite(card, (x + 24, y + 80))
        idle = draw_portrait(champ, "idle").resize((230, 230), Image.Resampling.LANCZOS)
        overview.alpha_composite(idle, (x + 540, y + 190))
    overview.save(OUT / "overview.png")
    report = {"status": "generated", "champions": CHAMPIONS, "files": records, "runtimeReady": False, "artApproved": False}
    (OUT / "report.json").write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({"status": "generated", "files": len(records), "champions": len(CHAMPIONS), "output": str(OUT)}, ensure_ascii=False))


if __name__ == "__main__":
    main()
