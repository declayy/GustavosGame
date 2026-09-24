"""Wall_tower tier-spec tests (ResearchLab-stil, Turm-Adaptierung).

Portiert aus ResearchLab/source/test_tier_spec.py. Abweichung mit Grund:
Der Turm bleibt bewusst schlank (occupied 0.25 -> 0.60); die harte
>0.85-Schwelle des Standard-Family-Contracts gilt fuer Wandtuerme nicht.
Geprueft werden: Schema, Footprint, Kamera, PPU, Pivot, Power-Kurve,
strikte Occupancy-Monotonie im Turm-Korridor, Hoehenliste, Meilensteine.
"""
import json
import unittest
from pathlib import Path

SOURCE = Path(__file__).resolve().parent
EXPECTED_HEIGHTS = [1.20, 1.40, 1.80, 1.90, 2.05, 2.30, 2.70, 3.10, 3.60, 4.00]
EXPECTED_OCCUPANCY = [0.25, 0.28, 0.32, 0.36, 0.40, 0.44, 0.48, 0.53, 0.57, 0.60]


class TestWallTowerTierSpec(unittest.TestCase):
    def test_wall_tower_tier_spec_complete_power_curve(self):
        spec = json.loads((SOURCE / "tier-spec-v1.json").read_text(encoding="utf-8"))
        self.assertEqual(spec["building"], "Wall_tower")
        self.assertEqual(spec["schemaVersion"], 1)
        self.assertEqual(spec["footprintWorld"], [3, 3])
        self.assertEqual(spec["cameraProfile"], "unity-ortho-30-minus45-v1")
        self.assertEqual(spec["pixelsPerWorldUnit"], 112)
        self.assertEqual(list(spec["pivot"]), [0.5, 0.25])
        rows = spec["tiers"]
        self.assertEqual([r["tier"] for r in rows], list(range(1, 11)))
        self.assertEqual([r["geometryStage"] for r in rows], list(range(1, 11)))
        self.assertEqual([r["power"] for r in rows], list(range(1, 11)))
        # Turm-Korridor: schlank, aber streng monoton wachsend.
        self.assertLess(rows[0]["occupiedFootprintFraction"], 0.45)
        self.assertGreaterEqual(rows[0]["occupiedFootprintFraction"], 0.20)
        self.assertGreater(rows[-1]["occupiedFootprintFraction"], 0.55)
        self.assertLess(rows[-1]["occupiedFootprintFraction"], 0.70)
        self.assertLess(rows[-1]["occupiedFootprintFraction"], 1.0)
        for got, exp in zip([r["occupiedFootprintFraction"] for r in rows], EXPECTED_OCCUPANCY):
            self.assertAlmostEqual(got, exp, places=6)
        for a, b in zip(rows, rows[1:]):
            self.assertGreater(b["occupiedFootprintFraction"], a["occupiedFootprintFraction"])
            self.assertGreaterEqual(b["heightWorld"], a["heightWorld"])
            self.assertGreater(b["largeSystems"], a["largeSystems"])
        for got, exp in zip([r["heightWorld"] for r in rows], EXPECTED_HEIGHTS):
            self.assertAlmostEqual(got, exp, places=6)
        self.assertLess(rows[-1]["heightWorld"], 5.0)
        self.assertLess(rows[0]["heightWorld"], rows[-1]["heightWorld"])
        for kw in ("wall", "tower"):
            self.assertIn(kw, spec["silhouetteRule"].lower())
        self.assertIn("never", spec["silhouetteRule"].lower())
        for row in rows:
            self.assertIn("phase", row)
            self.assertTrue(row.get("visibleChange"))
            self.assertTrue(row.get("completeState"))
            self.assertTrue(row.get("mustNotContain"))
        blob = " ".join(r["visibleChange"] + " " + r["completeState"] for r in rows).lower()
        for kw in ("strut", "cabin", "sheltered", "slit", "crown"):
            self.assertIn(kw, blob)


if __name__ == "__main__":
    unittest.main()
