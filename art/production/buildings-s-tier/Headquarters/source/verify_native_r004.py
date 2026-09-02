"""Strict non-installing verification for the Headquarters r004 render row."""
from __future__ import annotations

import hashlib
import json
import math
from pathlib import Path

from PIL import Image, ImageChops, ImageStat


HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[4]
REV = HERE.parent / "revisions/r004"
NATIVE = REV / "native"
ACTIVE = ROOT / "Codebereich/Client/Assets/Resources/Apocalypse/Buildings"


def sha(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    manifest = json.loads((NATIVE / "manifest.json").read_text(encoding="utf-8"))
    assert manifest["renderedTiers"] == list(range(1, 11))
    assert manifest["runtimeInstalled"] is False
    assert manifest["artApproved"] is False
    assert manifest["contract"]["revision"] == "r004"
    assert manifest["contract"]["resolution"] == [1024, 1024]
    assert manifest["contract"]["colorMode"] == "RGBA"
    assert manifest["contract"]["cameraProfile"] == "unity-ortho-30-minus45-v1"
    assert manifest["contract"]["autoFit"] is False
    assert manifest["maxProjectionErrorPixels"] < .001

    current_active = {p.name: sha(p) for p in sorted(ACTIVE.glob("Headquarters_t*.png*"))}
    assert current_active == manifest["activeRuntimeBaseline"], "active HQ runtime assets changed"
    assert len(current_active) == 20

    rows = {row["tier"]: row for row in manifest["tiers"]}
    assert set(rows) == set(range(1, 11))
    images = []
    alpha_coverage = []
    for tier in range(1, 11):
        path = NATIVE / f"Headquarters_t{tier}_native.png"
        image = Image.open(path)
        assert image.size == (1024, 1024), (tier, image.size)
        assert image.mode == "RGBA", (tier, image.mode)
        assert sha(path) == rows[tier]["imageSha256"]
        alpha = image.getchannel("A")
        assert alpha.getextrema() == (0, 255), (tier, alpha.getextrema())
        bbox = alpha.getbbox()
        assert bbox and bbox[0] >= 12 and bbox[1] >= 12 and bbox[2] <= 1012 and bbox[3] <= 1012, (tier, bbox)
        coverage = sum(alpha.histogram()[1:]) / (1024 * 1024)
        assert coverage > .08
        alpha_coverage.append(coverage)
        images.append(image.copy())

    adjacent_rms = []
    for tier, (left, right) in enumerate(zip(images, images[1:]), 1):
        stat = ImageStat.Stat(ImageChops.difference(left, right))
        rms = math.sqrt(sum(v*v for v in stat.rms[:3]) / 3) / 255
        assert rms >= .012, (tier, tier+1, rms)
        adjacent_rms.append({"from": tier, "to": tier+1, "normalizedRgbRms": rms})

    for relative, expected in manifest["dependencies"].items():
        assert sha(ROOT / relative) == expected, "stale dependency: " + relative

    report = {
        "status": "HQ_R004_VERIFIED_NOT_INSTALLED",
        "tiers": 10,
        "resolution": [1024, 1024],
        "mode": "RGBA",
        "maxProjectionErrorPixels": manifest["maxProjectionErrorPixels"],
        "minimumAdjacentRgbRms": min(row["normalizedRgbRms"] for row in adjacent_rms),
        "adjacentDifferences": adjacent_rms,
        "alphaCoverage": alpha_coverage,
        "activeRuntimeFilesUnchanged": 20,
        "runtimeInstalled": False,
        "artApproved": False,
    }
    (REV / "verification.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(json.dumps(report))


if __name__ == "__main__":
    main()
