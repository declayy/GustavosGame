#!/usr/bin/env python3
"""Build a fixed-scale Tier 1 art review gallery and verification report."""

from __future__ import annotations

import argparse
import hashlib
import html
import json
import math
import re
import sys
from pathlib import Path
from typing import Any

from PIL import Image


EXPECTED_FRAME = [1024, 1024]
EXPECTED_PPU = 112
EXPECTED_ANCHOR = [512, 768]
NORMAL_LINE = re.compile(
    r"^\s{4}(?P<type>[A-Za-z][A-Za-z0-9_]*):\s*\{.*?footprint:\s*\[(?P<w>\d+),\s*(?P<d>\d+)\]",
    re.MULTILINE,
)
WALL_TYPES = {"Wall_straight", "Wall_corner", "Wall_gate", "Wall_tower"}
WALL_FOOTPRINTS = {
    "Wall_straight": [2.0, 0.7],
    "Wall_corner": [2.0, 2.0],
    "Wall_gate": [6.0, 1.1],
    "Wall_tower": [1.3, 1.3],
}
GERMAN_LABELS = {
    "Headquarters": "Kommandozentrale", "Farm": "Farm", "Sawmill": "Sägewerk", "Warehouse": "Lager",
    "SteelMill": "Stahlwerk", "Refinery": "Raffinerie", "Barracks": "Kaserne", "ShootingRange": "Schützenstand",
    "VehicleDepot": "Fahrzeughalle", "Hospital": "Lazarett", "ResearchLab": "Labor", "Embassy": "Botschaft",
    "House": "Wohnhaus", "Wall_straight": "Mauer gerade", "Wall_corner": "Mauerecke", "Wall_gate": "Mauertor",
    "Wall_tower": "Mauerturm",
}


def read_expected_types(config_path: Path) -> dict[str, dict[str, Any]]:
    text = config_path.read_text(encoding="utf-8")
    expected: dict[str, dict[str, Any]] = {}
    for match in NORMAL_LINE.finditer(text):
        type_id = match.group("type")
        if type_id == "Wall":
            continue
        expected[type_id] = {"footprint": [int(match.group("w")), int(match.group("d"))]}
    return expected


def load_json(path: Path) -> tuple[dict[str, Any] | None, list[str]]:
    try:
        return json.loads(path.read_text(encoding="utf-8")), []
    except Exception as exc:  # noqa: BLE001 - diagnostics should be reported in JSON
        return None, [f"Could not read {path}: {exc}"]


def check_camera(camera: Any) -> list[str]:
    errors: list[str] = []
    if not isinstance(camera, dict):
        return ["report.camera is missing or is not an object"]
    checks = {
        "framePixels": EXPECTED_FRAME,
        "pixelsPerWorldUnit": EXPECTED_PPU,
        "groundOriginPixelsFromTopLeft": EXPECTED_ANCHOR,
    }
    for key, expected in checks.items():
        if camera.get(key) != expected:
            errors.append(f"camera.{key} must equal {expected!r}, got {camera.get(key)!r}")
    error = camera.get("maxProjectionErrorPixels")
    if not isinstance(error, (int, float)) or not math.isfinite(error) or error < 0 or error >= 0.001:
        errors.append("camera.maxProjectionErrorPixels must be finite, >= 0, and < 0.001")
    return errors


def check_projection(report: dict[str, Any], projection_path: Path) -> list[str]:
    errors = check_camera(report.get("camera"))
    projection, projection_errors = load_json(projection_path)
    errors.extend(projection_errors)
    if projection:
        for key, expected in (("framePixels", EXPECTED_FRAME), ("pixelsPerWorldUnit", EXPECTED_PPU),
                              ("groundOriginPixelsFromTopLeft", EXPECTED_ANCHOR)):
            if projection.get(key) != expected:
                errors.append(f"projection.{key} does not match the fixed review camera")
    return errors


def check_hq_hierarchy(assets: list[dict[str, Any]]) -> list[str]:
    """Require HQ to be strictly tallest and to have the largest footprint area."""
    by_type = {a.get("type"): a for a in assets if isinstance(a, dict) and isinstance(a.get("type"), str)}
    hq = by_type.get("Headquarters")
    if not hq:
        return ["Missing Headquarters asset for hierarchy check"]
    hq_footprint = hq.get("footprint")
    hq_bounds = hq.get("boundsUnity", {})
    try:
        hq_area = float(hq_footprint[0]) * float(hq_footprint[1])
        hq_height = float(hq_bounds["max"][1]) - float(hq_bounds["min"][1])
    except (KeyError, TypeError, ValueError, IndexError):
        return ["Headquarters lacks valid footprint/bounds for hierarchy check"]
    errors: list[str] = []
    for type_id, asset in by_type.items():
        if type_id == "Headquarters" or type_id in WALL_TYPES:
            continue
        try:
            area = float(asset["footprint"][0]) * float(asset["footprint"][1])
            bounds = asset["boundsUnity"]
            height = float(bounds["max"][1]) - float(bounds["min"][1])
        except (KeyError, TypeError, ValueError, IndexError):
            continue
        if height >= hq_height:
            errors.append(f"{type_id}: height must be less than Headquarters height")
        if area >= hq_area:
            errors.append(f"{type_id}: footprint area must be less than Headquarters area")
    return errors


def inspect_png(path: Path) -> tuple[dict[str, Any], list[str]]:
    errors: list[str] = []
    digest = hashlib.sha256(path.read_bytes()).hexdigest()
    details: dict[str, Any] = {"file": path.name, "sha256": digest}
    try:
        with Image.open(path) as image:
            details["size"] = list(image.size)
            details["mode"] = image.mode
            if image.size != tuple(EXPECTED_FRAME):
                errors.append(f"{path.name}: image must be 1024x1024")
            if image.mode != "RGBA":
                errors.append(f"{path.name}: image must be RGBA")
            if image.mode == "RGBA":
                alpha = image.getchannel("A")
                extrema = alpha.getextrema()
                bbox = alpha.getbbox()
                details["alphaExtrema"] = list(extrema)
                details["opaqueBounds"] = list(bbox) if bbox else None
                if extrema[0] != 0:
                    errors.append(f"{path.name}: must contain transparent pixels")
                if extrema[1] != 255:
                    errors.append(f"{path.name}: must contain opaque pixels")
                if not bbox or bbox[0] <= 0 or bbox[1] <= 0 or bbox[2] >= 1024 or bbox[3] >= 1024:
                    errors.append(f"{path.name}: opaque bounds must not touch the canvas border")
    except Exception as exc:  # noqa: BLE001
        errors.append(f"{path.name}: unreadable PNG: {exc}")
    return details, errors


def check_bounds(asset: dict[str, Any], footprint: list[float], type_id: str) -> list[str]:
    bounds = asset.get("boundsUnity")
    if not isinstance(bounds, dict):
        return [f"{type_id}: boundsUnity is missing"]
    minimum, maximum = bounds.get("min"), bounds.get("max")
    errors: list[str] = []
    if not (isinstance(minimum, list) and len(minimum) == 3 and all(isinstance(v, (int, float)) and math.isfinite(v) for v in minimum)):
        errors.append(f"{type_id}: boundsUnity.min must contain 3 finite numbers")
    if not (isinstance(maximum, list) and len(maximum) == 3 and all(isinstance(v, (int, float)) and math.isfinite(v) for v in maximum)):
        errors.append(f"{type_id}: boundsUnity.max must contain 3 finite numbers")
    if errors:
        return errors
    if any(lo > hi for lo, hi in zip(minimum, maximum)):
        errors.append(f"{type_id}: boundsUnity.min must be <= boundsUnity.max")
    tolerance = 0.035
    for axis, index, extent in (("x", 0, footprint[0]), ("z", 2, footprint[1])):
        lower, upper = -extent / 2 - tolerance, extent / 2 + tolerance
        if minimum[index] < lower or maximum[index] > upper:
            errors.append(f"{type_id}: boundsUnity {axis} range must stay within footprint {extent:g} ± {tolerance:g}")
    return errors


def validate(output_dir: Path, config_path: Path, projection_path: Path) -> dict[str, Any]:
    errors: list[str] = []
    report, report_errors = load_json(output_dir / "report.json")
    errors.extend(report_errors)
    expected = read_expected_types(config_path) if config_path.exists() else {}
    if not expected:
        errors.append(f"No normal building types found in {config_path}")

    assets = report.get("assets") if isinstance(report, dict) else None
    if not isinstance(assets, list):
        errors.append("report.assets is missing or is not an array")
        assets = []
    asset_by_type: dict[str, dict[str, Any]] = {}
    seen_files: set[str] = set()
    hashes: set[str] = set()
    image_details: list[dict[str, Any]] = []
    for asset in assets:
        if not isinstance(asset, dict) or not isinstance(asset.get("type"), str):
            errors.append("Every report asset must have a string type")
            continue
        type_id = asset["type"]
        if type_id in asset_by_type:
            errors.append(f"Duplicate asset type: {type_id}")
        asset_by_type[type_id] = asset
        file_name = asset.get("file")
        if not isinstance(file_name, str):
            errors.append(f"{type_id}: file is missing")
            continue
        if file_name in seen_files:
            errors.append(f"Duplicate asset file: {file_name}")
        seen_files.add(file_name)
        file_path = (output_dir / file_name).resolve()
        try:
            file_path.relative_to(output_dir.resolve())
        except ValueError:
            errors.append(f"{type_id}: file path escapes output directory")
            continue
        if not file_path.exists() or file_path.suffix.lower() != ".png":
            errors.append(f"{type_id}: PNG file does not exist: {file_name}")
            continue
        details, png_errors = inspect_png(file_path)
        details["type"] = type_id
        image_details.append(details)
        errors.extend(png_errors)
        if details["sha256"] in hashes:
            errors.append(f"Duplicate image bytes: {file_name}")
        hashes.add(details["sha256"])
        footprint = asset.get("footprint")
        expected_footprint = expected.get(type_id, {}).get("footprint")
        if type_id in expected and footprint != expected_footprint:
            errors.append(f"{type_id}: footprint must be {expected_footprint!r}, got {footprint!r}")
        if type_id in WALL_TYPES and footprint != WALL_FOOTPRINTS[type_id]:
            errors.append(f"{type_id}: wall module footprint must be {WALL_FOOTPRINTS[type_id]!r}, got {footprint!r}")
        if type_id in expected:
            bound_footprint = [float(v) for v in expected[type_id]["footprint"]]
        elif type_id in WALL_TYPES:
            bound_footprint = WALL_FOOTPRINTS[type_id]
        else:
            bound_footprint = [0.0, 0.0]
        errors.extend(check_bounds(asset, bound_footprint, type_id))
        if not isinstance(asset.get("objects"), int) or asset.get("objects", 0) < 1:
            errors.append(f"{type_id}: objects must be a positive integer")

    missing_normal = sorted(set(expected) - set(asset_by_type))
    if missing_normal:
        errors.append("Missing normal assets: " + ", ".join(missing_normal))
    missing_walls = sorted({"Wall_straight", "Wall_corner", "Wall_gate"} - set(asset_by_type))
    if missing_walls:
        errors.append("Missing wall assets: " + ", ".join(missing_walls))
    unknown = sorted(set(asset_by_type) - set(expected) - WALL_TYPES)
    if unknown:
        errors.append("Unknown asset types: " + ", ".join(unknown))
    png_files = {p.name for p in output_dir.glob("*.png")}
    extra = sorted(png_files - seen_files - {"overview.png"})
    if extra:
        errors.append("PNG files not listed in report.assets: " + ", ".join(extra))
    if isinstance(report, dict):
        errors.extend(check_hq_hierarchy(assets))
        errors.extend(check_projection(report, projection_path))
        if report.get("runtimeReady") is not False:
            errors.append("report.runtimeReady must remain false for this review")

    return {
        "schemaVersion": 1,
        "status": "checks-failed" if errors else "checks-passed",
        "filesChecked": len(image_details),
        "errors": errors,
        "images": image_details,
        "artApproval": False,
        "runtimeApproved": False,
    }


def write_gallery(output_dir, report, verification):
    from gallery import write
    write(output_dir, report, verification)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, default=Path(__file__).parent / "output")
    parser.add_argument("--config", type=Path, default=Path(__file__).parents[3] / "Codebereich/GustavosGame.Nakama/config.ts")
    parser.add_argument("--projection", type=Path, default=Path(__file__).parent / "projection.json")
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    report, _ = load_json(args.output / "report.json")
    verification = validate(args.output, args.config, args.projection)
    (args.output / "verification.json").write_text(json.dumps(verification, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    write_gallery(args.output, report, verification)
    print(json.dumps({"status": verification["status"], "filesChecked": verification["filesChecked"], "errors": len(verification["errors"])}, ensure_ascii=False))
    return 0 if not verification["errors"] else 1


if __name__ == "__main__":
    sys.exit(main())
