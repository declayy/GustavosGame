"""Reversibly install the reviewed v4-v6 building family candidates."""
from __future__ import annotations

import hashlib
import json
import shutil
from pathlib import Path

from PIL import Image


ROOT = Path(__file__).resolve().parents[1]
ACTIVE = ROOT / "Codebereich/Client/Assets/Resources/Apocalypse/Buildings"
BACKUP = ROOT / "art/production/buildings-v7/baseline"
PASSES = {
    "v4": (ROOT / "art/production/buildings-v4", ("Wall_straight", "Wall_corner", "Wall_gate", "Wall_tower")),
    "v5": (ROOT / "art/production/buildings-v5", ("Farm", "Sawmill", "Warehouse", "SteelMill", "Refinery", "Hospital")),
    "v6": (ROOT / "art/production/buildings-v6", ("Barracks", "ShootingRange", "VehicleDepot", "ResearchLab", "Embassy", "House")),
}


def sha(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def candidates() -> list[tuple[Path, Path]]:
    found: list[tuple[Path, Path]] = []
    for _, (folder, families) in PASSES.items():
        for tier in range(5, 11):
            for family in families:
                source = folder / f"tier{tier:02}" / f"{family}_t{tier}.png"
                destination = ACTIVE / source.name
                found.append((source, destination))
    return found


def deploy() -> dict:
    pairs = candidates()
    if len(pairs) != 96:
        raise ValueError(f"expected 96 family candidates, found {len(pairs)}")
    records = []
    for source, destination in pairs:
        if not source.exists():
            raise FileNotFoundError(source)
        with Image.open(source) as image:
            if image.mode != "RGBA" or image.size != (1024, 1024) or image.getchannel("A").getextrema()[0] != 0:
                raise ValueError(f"invalid candidate contract: {source}")
    BACKUP.mkdir(parents=True, exist_ok=True)
    for source, destination in pairs:
        backup = BACKUP / destination.name
        shutil.copy2(destination, backup)
        before = sha(destination)
        shutil.copy2(source, destination)
        records.append({"id": destination.stem, "source": str(source.relative_to(ROOT)).replace("\\", "/"),
                        "destination": str(destination.relative_to(ROOT)).replace("\\", "/"),
                        "beforeSha256": before, "afterSha256": sha(destination)})
    report = {"schema": 1, "status": "family-pass-installed-reversible", "candidateCount": len(records),
              "runtimeVerified": False, "backup": str(BACKUP.relative_to(ROOT)).replace("\\", "/"), "assets": records}
    (ROOT / "art/production/buildings-v7/deploy-report.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    return report


if __name__ == "__main__":
    print(json.dumps(deploy(), ensure_ascii=False))
