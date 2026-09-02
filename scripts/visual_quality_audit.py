"""Human-facing quality audit for the Apocalypse art pass.

The existing visual-gap audit answers "does a file exist?".  This audit answers
"does the asset read as final game art?" using repeatable image statistics plus
explicit art-direction findings.  It intentionally keeps quality separate from
file completeness and runtime verification.
"""
from __future__ import annotations

import json
from pathlib import Path
import struct

ROOT = Path(__file__).resolve().parents[1]
PROD = ROOT / "art" / "production"
OUT_JSON = PROD / "visual-quality-audit.json"
OUT_MD = ROOT / "docs" / "art" / "VISUAL_QUALITY_AUDIT.md"


def image_stats(path: Path) -> dict:
    # Keep the audit runnable in the bundled Blender Python, which does not
    # necessarily ship Pillow.  IHDR is enough to verify dimensions and the
    # explicit art review below carries the qualitative judgement.
    raw = path.read_bytes()
    if raw[:8] != b"\x89PNG\r\n\x1a\n":
        return {"error": "not-png"}
    width, height, depth, color_type = struct.unpack(">IIBB", raw[16:26])
    return {"size": [width, height], "bitDepth": depth,
            "colorType": color_type, "alphaPresent": color_type in (4, 6)}


def samples(pattern: str, folder: Path, count: int = 3) -> list[Path]:
    return sorted(folder.glob(pattern))[:count]


def category(name: str, score: str, status: str, samples_: list[Path], findings: list[str], action: str) -> dict:
    stats = [image_stats(p) for p in samples_ if p.exists()]
    return {"category": name, "grade": score, "status": status,
            "sampleFiles": [str(p.relative_to(ROOT)).replace("\\", "/") for p in samples_],
            "sampleStats": stats, "findings": findings, "requiredAction": action}


def main() -> None:
    rows = [
        category("Base-Außenansichten", "B-", "needs-premium-pass",
                  [PROD / "s-pass/native/BaseExterior_front_gate_t1.png",
                   PROD / "s-pass/native/BaseExterior_front_gate_t5.png",
                   PROD / "s-pass/native/BaseExterior_front_gate_t10.png"],
                  ["The native S-pass row is installed as an intermediate 2K set with distinct T2–T10 silhouettes, a clear HQ focal point, gatehouse, watchtowers and tier-dependent defenses.",
                   "It still reads as a low-poly diorama at close inspection: wall faces are broad and the perimeter lacks authored damage, decals and faction marks.",
                   "T10 is materially stronger than T1, but its detail density is still below the champion/zombie reference quality.",
                   "At map zoom, small support structures and props disappear; the silhouette carries the scene and needs stronger large-scale landmarks."],
                  "Add authored damage, decals and two or three unmistakable faction landmarks per tier, then run the Unity import and world-map acceptance pass."),
        category("Gebäude T1-T10", "C", "needs-style-pass",
                  [PROD / "tier01-v1/output/sprites/Headquarters_t1.png",
                   PROD / "buildings-v2/tier05/Headquarters_t5.png",
                   PROD / "buildings-v2/tier10/Headquarters_t10.png"],
                  ["Tier progression is structurally present and HQ is the largest building.",
                   "HQ still reads as a pale office tower with repeated windows instead of a brutal endgame command fortress.",
                   "Most rows use box-heavy silhouettes and rely on small windows for detail; damage, cables, signage and asymmetry are sparse.",
                   "The building family is more coherent than the base exterior, but it does not yet match the painterly quality of the character art."],
                  "Give each family a material and silhouette pass; rebuild HQ T8-T10 around stepped armored masses, a dominant command bridge and readable dark/rust contrast."),
        category("Units", "D", "replacement-required",
                  [PROD / "units-v2/sprites/unit_Shooter_t01.png",
                   PROD / "units-v2/sprites/unit_Infantry_t02.png",
                   PROD / "units-v2/sprites/unit_Infantry_t10.png",
                   PROD / "units-v2/sprites/unit_Vehicle_t10.png"],
                  ["Generated T1/T2 units have a strong isolated-painting finish.",
                   "T3-T10 are native fallback renders: tiny block primitives with limited anatomy, armor breakup and vehicle identity.",
                   "The same category therefore changes style abruptly after T2; this is visible in a single roster screen.",
                   "Tank and vehicle silhouettes are not yet distinctive enough for ten readable tiers."],
                  "Replace native-fallback rows with authored high-detail sprites or a substantially richer 3D render pass before calling the unit set final."),
        category("Zombies", "A-", "art-direction-pass",
                  [PROD / "zombies-v2/sprites/zombie_t01.png",
                   PROD / "zombies-v2/sprites/zombie_t05.png",
                   PROD / "zombies-v2/sprites/zombie_t10.png"],
                  ["Strong silhouettes, readable escalation and transparent cutouts.",
                   "Painterly detail is visibly ahead of buildings and native units, creating a style mismatch.",
                   "A final pass should unify outline/lighting language with the rest of the roster."],
                  "Keep the silhouettes, then harmonize palette, rim light and shadow treatment after the building/unit replacement pass."),
        category("Champions", "A-", "art-direction-pass",
                  [PROD / "champions-v2/portraits/Champion_bastion_portrait.png",
                   PROD / "champions-v2/portraits/Champion_vega_portrait.png",
                   PROD / "champions-v2/portraits/Champion_schnitter_portrait.png"],
                  ["Portraits are the strongest finished-looking assets and have clear role silhouettes.",
                   "Their painterly portrait treatment is not yet shared by the low-poly building/unit rows."],
                  "Use these portraits as the visual quality bar and derive a shared palette, edge and lighting guide."),
        category("Terrain", "B+", "usable-with-props",
                  [PROD / "environment-v2/textures/BaseConcrete.png",
                   PROD / "environment-v2/textures/AshEarth.png",
                   PROD / "environment-v2/textures/BrokenAsphalt.png"],
                  ["Material values and texture contrast read well at ground scale.",
                   "The world still lacks enough debris, decals, vegetation and landmark props to ground the simple base geometry."],
                  "Keep the textures; add a small reusable prop/decal library and scatter it around bases and roads."),
    ]
    result = {"schema": 1, "status": "quality-review-complete", "runtimeVerified": False,
              "qualityGate": "blocked-by-units-buildings", "categories": rows,
              "rule": "file completeness is not a quality pass"}
    OUT_JSON.write_text(json.dumps(result, indent=2, ensure_ascii=False), encoding="utf-8")
    lines = ["# Visual Quality Audit", "", "Dieser Bericht trennt Dateivollständigkeit von sichtbarer Produktionsqualität.",
             "Die Bilder wurden als Reihen und in der Weltansicht beurteilt; `runtimeVerified` bleibt false, weil kein Unity-Editor verfügbar ist.", ""]
    for row in rows:
        lines += [f"## {row['category']} — {row['grade']}", "", f"Status: **{row['status']}**", "", "Befunde:"]
        lines += [f"- {x}" for x in row["findings"]]
        lines += ["", f"Erforderlich: {row['requiredAction']}", ""]
    lines += ["## Reihenfolge der Überarbeitung", "", "1. Base-Außenansichten als eigenständige Festungsarchitektur neu komponieren.",
              "2. Native Unit-Fallbacks ersetzen; T1/T2 als Qualitätsreferenz verwenden.",
              "3. HQ T8-T10 und danach die übrigen Gebäudefamilien mit Material- und Silhouettenpass überarbeiten.",
             "4. Props/Decals ergänzen und anschließend Unity-Weltansicht mit festem Kamera-Setup prüfen.",
             "5. Die 170 Einzelwerte und die Kontaktübersicht in `art/production/building-quality-audit.json` und `building-quality-contact-sheet.png` vor jeder S-Freigabe prüfen.", ""]
    OUT_MD.parent.mkdir(parents=True, exist_ok=True)
    OUT_MD.write_text("\n".join(lines), encoding="utf-8")
    print(json.dumps({"status": result["status"], "categories": len(rows), "qualityGate": result["qualityGate"]}, ensure_ascii=False))


if __name__ == "__main__":
    main()
