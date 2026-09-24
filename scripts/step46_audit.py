"""Schritt 46: Konsistenz-Audit ueber alle 17 Familien (Stand 23.09.2026)."""
from __future__ import annotations

import json
from pathlib import Path

REPO = Path(r"F:\GitHub\GustavosGame")
S_TIER = REPO / "art/production/buildings-s-tier"

# Familie -> aktive Revision (installiert vs Kandidat)
REVS = {
    "Headquarters": "r004", "Barracks": "r002", "VehicleDepot": "r001",
    "ShootingRange": "r001", "Hospital": "r001", "ResearchLab": "r001",
    "Embassy": "r001", "Warehouse": "r001", "SteelMill": "r001",
    "Refinery": "r001", "Sawmill": "r001", "Farm": "r001", "House": "r001",
    "Wall_straight": "r001", "Wall_corner": "r001", "Wall_gate": "r001",
    "Wall_tower": "r001",
}

REQUIRED = ["brief.md", "source", "revisions",
            "revisions/{rev}/verification.json",
            "revisions/{rev}/review.md",
            "revisions/{rev}/native/manifest.json",
            "revisions/{rev}/runtime-candidate/manifest.json"]

issues: list[str] = []
rows: list[str] = []

for fam, rev in REVS.items():
    base = S_TIER / fam
    missing = [r.format(rev=rev) for r in REQUIRED if not (base / r.format(rev=rev)).exists()]
    anchors = list((base / f"revisions/{rev}/anchors").glob("*_native.png")) if (base / f"revisions/{rev}/anchors").exists() else []
    contact = list((base / f"revisions/{rev}").glob("*contact-sheet.png"))
    if missing:
        issues.append(f"{fam}: fehlt {missing}")
    if len(anchors) < 2:
        issues.append(f"{fam}: nur {len(anchors)} Anker-Renders")
    if not contact:
        issues.append(f"{fam}: kein Contact-Sheet")

    ver = json.loads((base / f"revisions/{rev}/verification.json").read_text(encoding="utf-8-sig"))
    man = json.loads((base / f"revisions/{rev}/native/manifest.json").read_text(encoding="utf-8-sig"))
    tiers = man["tiers"]
    n = len(tiers)
    min_rms = ver["minimumAdjacentRgbRms"]
    lh = ver.get("lowerThanSameTierHeadquarters")
    if isinstance(lh, list):
        lower = all(r["lower"] for r in lh)
    elif isinstance(lh, bool):
        lower = lh
    else:
        lower = "REF"
    alpha = ver.get("alphaExtremaAllTiers", ver.get("alphaExtremaOk", "n/a"))
    no_sha = [t["tier"] for t in tiers if not t.get("imageSha256")]
    if no_sha:
        issues.append(f"{fam}: {len(no_sha)} Tiers ohne sha256")
    if n != 10:
        issues.append(f"{fam}: nur {n} Tiers im Manifest")
    cam = man.get("camera", {})
    rows.append(f"{fam:15} {rev} T={n} minRMS={min_rms:.5f} lowerHQ={lower} "
                f"alpha={alpha} projErr={man.get('maxProjectionErrorPixels')}")

print("\n".join(rows))
print("---")
if issues:
    print("ISSUES:")
    print("\n".join(issues))
else:
    print("KEINE ISSUES: 17/17 vollständig, alle Manifeste mit sha256.")
