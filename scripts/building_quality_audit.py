"""Per-asset visual audit for the active 17 x 10 building roster.

It measures
alpha coverage, silhouette occupancy, palette breadth, edge/detail density,
material contrast, and tier-to-tier silhouette change.
"""
from __future__ import annotations

import html
import json
import re
import struct
import zlib
from collections import defaultdict
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
ASSET_DIR = ROOT / "Codebereich" / "Client" / "Assets" / "Resources" / "Apocalypse" / "Buildings"
OUT_JSON = ROOT / "art" / "production" / "building-quality-audit.json"
OUT_MD = ROOT / "docs" / "art" / "BUILDING_QUALITY_AUDIT.md"
OUT_CONTACT = ROOT / "art" / "production" / "building-quality-contact-sheet.html"
NAME_RE = re.compile(r"^(?P<family>.+)_t(?P<tier>\d+)$")


def paeth(a: int, b: int, c: int) -> int:
    p = a + b - c
    pa, pb, pc = abs(p - a), abs(p - b), abs(p - c)
    return a if pa <= pb and pa <= pc else b if pb <= pc else c


def read_png(path: Path) -> tuple[int, int, list[tuple[int, int, int, int]]]:
    raw = path.read_bytes()
    if raw[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError(f"not a PNG: {path}")
    position = 8
    idat = bytearray()
    width = height = color_type = None
    while position < len(raw):
        length = struct.unpack(">I", raw[position:position + 4])[0]
        kind = raw[position + 4:position + 8]
        data = raw[position + 8:position + 8 + length]
        position += 12 + length
        if kind == b"IHDR":
            width, height, depth, color_type, compression, filtering, interlace = struct.unpack(">IIBBBBB", data)
            if compression != 0 or filtering != 0 or interlace != 0 or depth != 8:
                raise ValueError(f"unsupported PNG encoding in {path}")
        elif kind == b"IDAT":
            idat.extend(data)
        elif kind == b"IEND":
            break
    channels = {0: 1, 2: 3, 4: 2, 6: 4}.get(color_type)
    if width is None or height is None or channels is None:
        raise ValueError(f"unsupported PNG color type in {path}")
    scanlines = zlib.decompress(bytes(idat))
    stride = width * channels
    rows: list[bytes] = []
    cursor = 0
    previous = bytes(stride)
    for _ in range(height):
        filter_type = scanlines[cursor]
        encoded = scanlines[cursor + 1:cursor + 1 + stride]
        cursor += stride + 1
        decoded = bytearray(stride)
        for index, value in enumerate(encoded):
            left = decoded[index - channels] if index >= channels else 0
            up = previous[index]
            upper_left = previous[index - channels] if index >= channels else 0
            if filter_type == 0:
                decoded[index] = value
            elif filter_type == 1:
                decoded[index] = (value + left) & 255
            elif filter_type == 2:
                decoded[index] = (value + up) & 255
            elif filter_type == 3:
                decoded[index] = (value + ((left + up) // 2)) & 255
            elif filter_type == 4:
                decoded[index] = (value + paeth(left, up, upper_left)) & 255
            else:
                raise ValueError(f"unsupported PNG filter {filter_type} in {path}")
        rows.append(bytes(decoded))
        previous = bytes(decoded)
    pixels: list[tuple[int, int, int, int]] = []
    for row in rows:
        for x in range(width):
            values = row[x * channels:(x + 1) * channels]
            if color_type == 0:
                pixels.append((values[0], values[0], values[0], 255))
            elif color_type == 2:
                pixels.append((*values, 255))
            elif color_type == 4:
                pixels.append((values[0], values[0], values[0], values[1]))
            else:
                pixels.append(tuple(values))
    return width, height, pixels


def alpha_metrics(width: int, height: int, pixels: list[tuple[int, int, int, int]]) -> tuple[float, float, tuple[int, int, int, int] | None]:
    visible = [(index % width, index // width) for index, pixel in enumerate(pixels) if pixel[3] > 8]
    coverage = len(visible) / max(1, width * height)
    if not visible:
        return coverage, 0.0, None
    xs, ys = zip(*visible)
    bbox = (min(xs), min(ys), max(xs) + 1, max(ys) + 1)
    bbox_coverage = ((bbox[2] - bbox[0]) * (bbox[3] - bbox[1])) / (width * height)
    return coverage, bbox_coverage, bbox


def visual_metrics(width: int, height: int, pixels: list[tuple[int, int, int, int]]) -> tuple[int, float, float]:
    stride = max(1, len(pixels) // 10000)
    sampled = pixels[::stride]
    palette = {(r // 16, g // 16, b // 16) for r, g, b, _ in sampled}
    luma = [0.2126 * r + 0.7152 * g + 0.0722 * b for r, g, b, _ in sampled]
    spread = max(luma) - min(luma) if luma else 0.0

    def thumb_luma(x: int, y: int) -> float:
        source_x = min(width - 1, x * width // 64)
        source_y = min(height - 1, y * height // 64)
        r, g, b, _ = pixels[source_y * width + source_x]
        return 0.2126 * r + 0.7152 * g + 0.0722 * b

    edge_hits = comparisons = 0
    for y in range(64):
        for x in range(64):
            current = thumb_luma(x, y)
            if x:
                edge_hits += abs(current - thumb_luma(x - 1, y)) > 10
                comparisons += 1
            if y:
                edge_hits += abs(current - thumb_luma(x, y - 1)) > 10
                comparisons += 1
    return len(palette), edge_hits / max(1, comparisons), spread


def silhouette(width: int, height: int, pixels: list[tuple[int, int, int, int]]) -> list[bool]:
    return [pixels[min(height - 1, y * height // 64) * width + min(width - 1, x * width // 64)][3] > 8 for y in range(64) for x in range(64)]


def iou(left: list[bool], right: list[bool]) -> float:
    intersection = sum(a and b for a, b in zip(left, right))
    union = sum(a or b for a, b in zip(left, right))
    return intersection / union if union else 1.0


def grade(score: float) -> str:
    if score >= 0.78:
        return "S"
    if score >= 0.64:
        return "A"
    if score >= 0.50:
        return "B"
    if score >= 0.36:
        return "C"
    return "D"


def concerns(metrics: dict) -> list[str]:
    findings: list[str] = []
    if metrics["alphaCoverage"] < 0.045:
        findings.append("tiny-readable-silhouette")
    if metrics["bboxCoverage"] < 0.25:
        findings.append("excess-transparent-canvas")
    if metrics["paletteColors16"] < 80:
        findings.append("low-material-variety")
    if metrics["edgeDensity"] < 0.075:
        findings.append("low-detail-density")
    if metrics["lumaSpread"] < 62:
        findings.append("weak-value-contrast")
    if metrics.get("previousTierIoU") is not None and metrics["previousTierIoU"] > 0.965:
        findings.append("tier-silhouette-stagnation")
    return findings


def inspect(path: Path, previous: dict | None) -> dict:
    match = NAME_RE.match(path.stem)
    if not match:
        raise ValueError(f"Unexpected building filename: {path.name}")
    family, tier = match.group("family"), int(match.group("tier"))
    with Image.open(path) as opened:
        image = opened.convert("RGBA")
        width, height = image.size
        pixels = list(image.get_flattened_data())
    alpha_coverage, bbox_coverage, bbox = alpha_metrics(width, height, pixels)
    palette, edge_density, luma_spread = visual_metrics(width, height, pixels)
    current_silhouette = silhouette(width, height, pixels)
    previous_iou = None if previous is None else iou(previous["silhouette"], current_silhouette)
    score = (0.35 * min(palette / 1200.0, 1.0) + 0.30 * min(edge_density / 0.28, 1.0)
             + 0.20 * min(luma_spread / 160.0, 1.0) + 0.15 * min(bbox_coverage / 0.70, 1.0))
    metrics = {"id": path.stem, "family": family, "tier": tier,
               "path": str(path.relative_to(ROOT)).replace("\\", "/"), "size": [width, height],
               "alphaCoverage": round(alpha_coverage, 5), "bboxCoverage": round(bbox_coverage, 5),
               "bbox": list(bbox) if bbox else None, "paletteColors16": palette,
               "edgeDensity": round(edge_density, 5), "lumaSpread": round(luma_spread, 2),
               "previousTierIoU": None if previous_iou is None else round(previous_iou, 5),
               "detailScore": round(score, 5)}
    metrics["grade"] = grade(score)
    metrics["concerns"] = concerns(metrics)
    metrics["silhouette"] = current_silhouette
    return metrics


def write_contact_sheet(by_family: dict[str, list[Path]], grades: dict[str, str]) -> None:
    cells = []
    for family in sorted(by_family):
        cells.append(f'<h2>{html.escape(family)}</h2><div class="row">')
        for path in sorted(by_family[family], key=lambda item: int(NAME_RE.match(item.stem).group("tier"))):
            rel = Path("../../Codebereich/Client/Assets/Resources/Apocalypse/Buildings") / path.name
            cells.append(f'<figure><img src="{html.escape(rel.as_posix())}" loading="lazy"><figcaption>{html.escape(path.stem)} <b>{grades[path.stem]}</b></figcaption></figure>')
        cells.append("</div>")
    document = "<!doctype html><meta charset=\"utf-8\"><title>Building quality contact sheet</title><style>body{margin:24px;background:#0e1217;color:#e7ebef;font:14px system-ui,sans-serif}h2{margin:22px 0 8px;color:#e4a25b}.row{display:grid;grid-template-columns:repeat(10,minmax(100px,1fr));gap:6px}figure{margin:0;padding:6px;background:#171e26;border:1px solid #303b46}img{display:block;width:100%;aspect-ratio:1;object-fit:contain;background:#0b0e12}figcaption{font-size:11px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;margin-top:5px}b{float:right;color:#f0b15f}</style>" + "".join(cells)
    OUT_CONTACT.write_text(document, encoding="utf-8")


def main() -> None:
    paths = sorted(ASSET_DIR.glob("*.png"))
    if len(paths) != 170:
        raise SystemExit(f"Expected 170 active building assets, found {len(paths)}")
    by_family: dict[str, list[Path]] = defaultdict(list)
    for path in paths:
        match = NAME_RE.match(path.stem)
        if not match:
            raise SystemExit(f"Unexpected active building asset: {path.name}")
        by_family[match.group("family")].append(path)
    if len(by_family) != 17 or any(len(rows) != 10 for rows in by_family.values()):
        raise SystemExit("Active building roster must contain 17 families with T1-T10 each")
    assets: list[dict] = []
    families: dict[str, dict] = {}
    for family in sorted(by_family):
        rows: list[dict] = []
        previous = None
        for path in sorted(by_family[family], key=lambda item: int(NAME_RE.match(item.stem).group("tier"))):
            row = inspect(path, previous)
            previous = row
            rows.append(row)
            assets.append(row)
        scores = [row["detailScore"] for row in rows]
        families[family] = {"grade": grade(sum(scores) / len(scores)), "averageDetailScore": round(sum(scores) / len(scores), 5),
                            "weakestTier": min(rows, key=lambda row: row["detailScore"])["tier"],
                            "nonS": [row["id"] for row in rows if row["grade"] != "S"],
                            "stagnantTransitions": [rows[index]["id"] for index in range(1, len(rows)) if "tier-silhouette-stagnation" in rows[index]["concerns"]]}
    write_contact_sheet(by_family, {row["id"]: row["grade"] for row in assets})
    for row in assets:
        row.pop("silhouette", None)
    flagged = [row for row in assets if row["grade"] != "S" or row["concerns"]]
    result = {"schema": 1, "status": "deep-building-quality-audit-complete", "runtimeVerified": False,
              "assetCount": len(assets), "familyCount": len(families), "qualityGate": "blocked-by-non-s-buildings" if flagged else "ready-for-runtime-review",
              "gradeCounts": {letter: sum(row["grade"] == letter for row in assets) for letter in ("S", "A", "B", "C", "D")},
              "families": families, "flaggedCount": len(flagged), "contactSheet": str(OUT_CONTACT.relative_to(ROOT)).replace("\\", "/"), "assets": assets,
              "method": {"palette": "16-bin RGB palette breadth", "edge": "64x64 luminance edge density", "silhouette": "64x64 alpha IoU against previous tier", "rule": "S requires detailScore >= 0.78; any explicit concern keeps the asset flagged"}}
    OUT_JSON.write_text(json.dumps(result, indent=2, ensure_ascii=False), encoding="utf-8")
    lines = ["# Tiefen-Audit Gebäude T1–T10", "", "Dieser Bericht prüft die 170 aktiven Gebäudesprites einzeln. Dateivollständigkeit ist kein S-Rating; `runtimeVerified` bleibt bis zum Unity-Gerätepass false.", "", f"**Ergebnis:** {result['gradeCounts']} · **markiert:** {len(flagged)}/170 · **Quality Gate:** `{result['qualityGate']}`", "", "Kontaktübersicht: `art/production/building-quality-contact-sheet.html`", "", "Isolierte Kandidatenpässe liegen unter `art/production/buildings-v4`, `buildings-v5` und `buildings-v6`; sie sind nicht installiert und benötigen eine erneute Gesamtprüfung.", "", "## Familienübersicht", "", "| Familie | Ø DetailScore | Grade | schwächstes Tier | Nicht-S | Stagnierende Übergänge |", "| --- | ---: | :---: | ---: | ---: | --- |"]
    for family, summary in families.items():
        lines.append(f"| {family} | {summary['averageDetailScore']:.3f} | {summary['grade']} | T{summary['weakestTier']} | {len(summary['nonS'])} | {', '.join(summary['stagnantTransitions']) or '–'} |")
    lines += ["", "## Markierte Einzelassets", "", "| Asset | Grade | Score | Alpha | Palette | Kanten | Bedenken |", "| --- | :---: | ---: | ---: | ---: | ---: | --- |"]
    for row in flagged:
        lines.append(f"| `{row['id']}` | {row['grade']} | {row['detailScore']:.3f} | {row['alphaCoverage']:.3f} | {row['paletteColors16']} | {row['edgeDensity']:.3f} | {', '.join(row['concerns']) or '–'} |")
    lines += ["", "## Überarbeitungsreihenfolge", "", "1. Alle markierten Nicht-S-Assets nach Familie bündeln; pro Familie zuerst Silhouette und Materialkontrast korrigieren.", "2. T8–T10 nicht nur höher machen: neue Primärform, ein großes thematisches Landmark und asymmetrische Sekundärdetails.", "3. T1–T3 auf klare, reduzierte Formen trimmen, damit der Fortschritt als Material-/Funktionssprung lesbar bleibt.", "4. Nach jedem Familienpass die Reihe erneut auditieren und danach in Unity mit festem Iso-Winkel prüfen.", ""]
    OUT_MD.parent.mkdir(parents=True, exist_ok=True)
    OUT_MD.write_text("\n".join(lines), encoding="utf-8")
    print(json.dumps({"status": result["status"], "assetCount": len(assets), "flaggedCount": len(flagged), "gradeCounts": result["gradeCounts"]}, ensure_ascii=False))


if __name__ == "__main__":
    main()
