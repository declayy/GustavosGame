"""Generate non gameplay cosmetic preview cards.

All records are visual only.  The manifest explicitly carries gameplayNeutral
so store integration cannot accidentally be used as a stat source.
"""
from __future__ import annotations

import json
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent
OUT = ROOT / "output"
TARGETS = ("building", "unit", "base", "champion")
CATEGORIES = [
    ("elite", "Elite", (220, 178, 66), (40, 51, 69)),
    ("mythic", "Mythic", (177, 88, 224), (40, 29, 57)),
    ("neon", "Neon", (40, 226, 190), (15, 47, 55)),
    ("industrial", "Industrial", (196, 104, 58), (56, 43, 35)),
    ("seasonal", "Seasonal", (84, 154, 235), (29, 48, 75)),
    ("event", "Event", (229, 81, 112), (62, 27, 47)),
]


def font(size):
    for path in ("C:/Windows/Fonts/seguisb.ttf", "C:/Windows/Fonts/arialbd.ttf"):
        if Path(path).exists():
            return ImageFont.truetype(path, size)
    return ImageFont.load_default()


def card(category, label, target):
    cid, _, accent, dark = category
    img = Image.new("RGBA", (768, 768), dark + (255,))
    d = ImageDraw.Draw(img)
    d.rounded_rectangle((24, 24, 744, 744), radius=48, outline=accent + (255,), width=12)
    d.ellipse((154, 135, 614, 595), outline=accent + (160,), width=8)
    # Target glyphs remain intentionally generic so the previews do not imply
    # a specific gameplay stat or tier.
    if target == "building":
        d.polygon([(220, 500), (548, 500), (548, 315), (384, 220), (220, 315)], fill=accent + (220,), outline=(12, 18, 25), width=12)
        d.rectangle((350, 400, 418, 500), fill=dark + (255,), outline=(12, 18, 25), width=8)
    elif target == "unit":
        d.ellipse((300, 235, 468, 405), fill=accent + (230,), outline=(12, 18, 25), width=10)
        d.polygon([(260, 590), (508, 590), (470, 390), (298, 390)], fill=accent + (220,), outline=(12, 18, 25), width=12)
    elif target == "base":
        d.polygon([(190, 520), (384, 250), (578, 520)], fill=accent + (200,), outline=(12, 18, 25), width=12)
        d.rectangle((298, 420, 470, 520), fill=dark + (255,), outline=(12, 18, 25), width=8)
        d.line((384, 250, 384, 150), fill=accent + (255,), width=14)
    else:
        d.ellipse((288, 215, 480, 407), fill=accent + (220,), outline=(12, 18, 25), width=10)
        d.polygon([(246, 592), (522, 592), (480, 392), (288, 392)], fill=accent + (220,), outline=(12, 18, 25), width=12)
        d.line((384, 415, 384, 565), fill=(245, 215, 106, 255), width=10)
    d.text((60, 622), label.upper(), font=font(42), fill=(246, 248, 250, 255))
    d.text((60, 677), target.upper(), font=font(24), fill=(195, 205, 216, 255))
    d.text((60, 710), "GAMEPLAY NEUTRAL", font=font(18), fill=accent + (255,))
    return img


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    records = []
    for category in CATEGORIES:
        cid, label, _, _ = category
        for target in TARGETS:
            content_id = f"cosmetic_{cid}_{target}_v1"
            filename = f"Cosmetic_{cid}_{target}_v1.png"
            card(category, label, target).save(OUT / filename)
            records.append({"contentId": content_id, "category": cid, "target": target, "file": filename, "gameplayNeutral": True})
    overview = Image.new("RGBA", (4 * 768, 6 * 768), (8, 13, 20, 255))
    for i, record in enumerate(records):
        category = next(c for c in CATEGORIES if c[0] == record["category"])
        x, y = (i % 4) * 768, (i // 4) * 768
        overview.alpha_composite(card(category, category[1], record["target"]), (x, y))
    overview.save(OUT / "overview.png")
    manifest = {"schema": 1, "runtimeReady": False, "artApproved": False, "gameplayNeutral": True, "items": records}
    (OUT / "manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    (OUT / "report.json").write_text(json.dumps({"status": "generated", "files": len(records), "runtimeReady": False, "artApproved": False, "gameplayNeutral": True}, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({"status": "generated", "files": len(records), "categories": len(CATEGORIES), "output": str(OUT)}, ensure_ascii=False))


if __name__ == "__main__":
    main()
