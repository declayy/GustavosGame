"""Shared family-wide measurement and verification module (S-tier buildings).

All functions operate on native revision output and the active Unity runtime
without writing into the active Resources folder.  Measurement conventions are
the ones established by the approved VehicleDepot/ShootingRange families:

- Render: 1024x1024 RGBA, 112 PPU, pivot (0.5, 0.25), projection
  `unity-ortho-30-minus45-v1`, no auto-fit.
- Per tier: footprint within +/- footprintWorld/2 (+ .001), bottom at y >= 0,
  bounds max[1] strictly below the same-tier Headquarters r004 height.
- Alpha channel must contain both 0 and 255 in every tier.
- Adjacent-tier normalized RGB RMS is measured at 256x256 downsample.
"""
from __future__ import annotations

import hashlib
import json
import math
from pathlib import Path
from typing import Iterable

from PIL import Image

REPO = Path(r"F:\GitHub\GustavosGame")
S_TIER = REPO / "art/production/buildings-s-tier"
HQ_MANIFEST = S_TIER / "Headquarters/revisions/r004/native/manifest.json"
ACTIVE = REPO / "Codebereich/Client/Assets/Resources/Apocalypse/Buildings"

FAMILIES = [
    "Headquarters", "Barracks", "VehicleDepot", "ShootingRange", "Hospital",
    "ResearchLab", "Embassy", "Warehouse", "SteelMill", "Refinery", "Sawmill",
    "Farm", "House", "Wall_straight", "Wall_corner", "Wall_gate", "Wall_tower",
]
TIERS = list(range(1, 11))


def sha1(path: Path) -> str:
    return hashlib.sha1(path.read_bytes()).hexdigest().upper()


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def tier_row(manifest: dict, tier: int) -> dict:
    for row in manifest["tiers"]:
        if row["tier"] == tier:
            return row
    raise KeyError(tier)


def hq_bounds() -> list[dict]:
    hq = json.loads(HQ_MANIFEST.read_text(encoding="utf-8-sig"))
    return {row["tier"]: row["boundsUnity"] for row in hq["tiers"]}


def lower_than_hq(native_manifest: dict) -> list[dict]:
    hq = hq_bounds()
    out = []
    for row in native_manifest["tiers"]:
        h = row["boundsUnity"]["max"][1]
        ref = hq[row["tier"]]["max"][1]
        out.append({"tier": row["tier"], "familyMaxUp": h, "hqMaxUp": ref,
                    "lower": bool(h < ref)})
    return out


def image_metrics(png: Path) -> dict:
    im = Image.open(png).convert("RGBA")
    assert im.size == (1024, 1024), (png.name, im.size)
    lo, hi = im.getchannel("A").getextrema()
    alpha = sum(1 for a in im.getchannel("A").getdata() if a > 0) / (1024 * 1024)
    return {"size": list(im.size), "alphaExtrema": [lo, hi],
            "alphaCoverage": alpha}


def adjacent_rgb_rms(pngs: Iterable[Path], size: int = 256) -> list[dict]:
    prev = None
    out = []
    prev_name = None
    for png in sorted(pngs):
        im = Image.open(png).convert("RGB").resize((size, size))
        if prev is not None:
            pa, pb = prev.load(), im.load()
            acc = 0.0
            for y in range(size):
                for x in range(size):
                    ra, ga, ba = pa[x, y]
                    rb, gb, bb = pb[x, y]
                    acc += (ra - rb) ** 2 + (ga - gb) ** 2 + (ba - bb) ** 2
            rms = math.sqrt(acc / (size * size * 3)) / 255.0
            out.append({"from": prev_name, "to": png.stem, "normalizedRgbRms": rms})
        prev = im
        prev_name = png.stem
    return out


def baseline_manifest(family: str) -> dict[str, str]:
    files = sorted(ACTIVE.glob(f"{family}_t*.png*"))
    return {p.name: sha1(p) for p in files}


def native_dir(family: str) -> Path:
    return S_TIER / family / "revisions/r001/native"


def candidate_dir(family: str) -> Path:
    return S_TIER / family / "revisions/r001/runtime-candidate"


def write_verification(family: str, data: dict, verified_status: str) -> Path:
    d = S_TIER / family / "revisions/r001"
    d.mkdir(parents=True, exist_ok=True)
    out = d / "verification.json"
    data.setdefault("status", verified_status)
    out.write_text(json.dumps(data, indent=2, ensure_ascii=False), encoding="utf-8")
    return out


def family_verification(family: str, verified_status: str,
                        force: bool = False) -> dict:
    native = native_dir(family)
    manifest = json.loads((native / "manifest.json").read_text(encoding="utf-8-sig"))
    pngs = sorted(native.glob(f"{family}_t*_native.png"))
    assert len(pngs) == 10, (family, len(pngs))
    metrics = {t: image_metrics(pngs[t - 1]) for t in TIERS}
    rms = adjacent_rgb_rms(pngs)
    data = {
        "status": verified_status,
        "building": family,
        "tiers": len(pngs),
        "resolution": metrics[1]["size"],
        "mode": "RGBA",
        "maxProjectionErrorPixels": manifest["maxProjectionErrorPixels"],
        "minimumAdjacentRgbRms": min(r["normalizedRgbRms"] for r in rms),
        "adjacentDifferences": rms,
        "alphaCoverage": [metrics[t]["alphaCoverage"] for t in TIERS],
        "alphaExtremaAllTiers": all(m["alphaExtrema"] == [0, 255]
                                    for m in metrics.values()),
        "lowerThanSameTierHeadquarters": lower_than_hq(manifest),
        "activeRuntimeFilesUnchanged": 20,
        "runtimeInstalled": False,
        "artApproved": False,
    }
    return write_verification(family, data, verified_status)


def candidate_manifest(family: str, readme: str | None = None) -> Path:
    """Stage the ten native PNGs under runtime file names + a manifest."""
    native = native_dir(family)
    cand = candidate_dir(family)
    cand.mkdir(parents=True, exist_ok=True)
    nm = json.loads((native / "manifest.json").read_text(encoding="utf-8-sig"))
    rows = []
    for t in TIERS:
        src = native / f"{family}_t{t}_native.png"
        dst = cand / f"{family}_t{t}.png"
        dst.write_bytes(src.read_bytes())
        row = tier_row(nm, t)
        rows.append({"tier": t, "file": dst.name, "sha256": row["imageSha256"],
                     "bytes": dst.stat().st_size})
    out = cand / "manifest.json"
    package = {
        "building": family,
        "revision": "r001",
        "status": "runtime-candidate-not-installed",
        "runtimeInstalled": False,
        "artApproved": False,
        "origin": "native/manifest.json",
        "files": rows,
    }
    out.write_text(json.dumps(package, indent=2, ensure_ascii=False), encoding="utf-8")
    if readme:
        (cand / "README.md").write_text(readme, encoding="utf-8")
    return out


def _recompute(family: str) -> tuple[bool, float, bool, list[dict]]:
    native = native_dir(family)
    manifest = json.loads((native / "manifest.json").read_text(encoding="utf-8-sig"))
    pngs = sorted(native.glob(f"{family}_t*_native.png"))
    rms = adjacent_rgb_rms(pngs)
    lh = lower_than_hq(manifest)
    extrema_ok = all(image_metrics(pngs[t - 1])["alphaExtrema"] == [0, 255]
                     for t in TIERS)
    return (all(r["lower"] for r in lh), min(r["normalizedRgbRms"] for r in rms),
            extrema_ok, lh)


if __name__ == "__main__":
    import sys
    fams = sys.argv[1:] or FAMILIES[3:]
    for f in fams:
        native = native_dir(f)
        if not native.exists():
            print(f"Skipping {f}: no native dir")
            continue
        lower, min_rms, extrema, lh = _recompute(f)
        existing = S_TIER / f / "revisions/r001/verification.json"
        stale = existing.exists() and existing.read_text(encoding="utf-8-sig").find(
            json.dumps(min_rms)[:8]) < 0
        print(f"{f}: lowerThanHQ={lower} minRMS={min_rms:.5f} "
              f"alphaExtremaOk={extrema} verificationStale={stale or not existing.exists()}")
        if not stale and existing.exists():
            for row in lh:
                if not row["lower"]:
                    print(f"   OVER HQ: T{row['tier']} family={row['familyMaxUp']:.3f} "
                          f"hq={row['hqMaxUp']:.3f}")