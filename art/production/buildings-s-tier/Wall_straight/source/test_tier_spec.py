"""Wall_straight tier-spec tests.

Mirrors family_contract.tier_spec_case 1:1, except the T10 occupancy bound:
the shared contract demands occupiedFootprintFraction > 0.85, which assumes
full-tile buildings.  Wall_straight is a strip module by joint convention
(3.0 x 0.6 wall on a 3x3 tile, never full coverage), specified 0.30 -> 0.70,
so the T10 bound is replaced by a wall-appropriate (0.60, 0.80) window.
All other contract checks (schema, footprint, camera, PPU, pivot, power
curve, strict monotony, HQ headroom, silhouette keywords, row completeness)
are identical to the shared contract.
"""
import json
import unittest
from pathlib import Path

SRC = Path(__file__).resolve().parent


def load(path: Path) -> dict:
    return json.loads(path.read_text(encoding="utf-8"))


class TestWallStraightTierSpec(unittest.TestCase):
    def test_Wall_straight_tier_spec_complete_power_curve(self):
        spec = load(SRC / "tier-spec-v1.json")
        self.assertEqual(spec["building"], "Wall_straight")
        self.assertEqual(spec["schemaVersion"], 1)
        self.assertEqual(spec["footprintWorld"], [3, 3])
        self.assertEqual(spec["cameraProfile"], "unity-ortho-30-minus45-v1")
        self.assertEqual(spec["pixelsPerWorldUnit"], 112)
        self.assertEqual(list(spec["pivot"]), [.5, .25])
        rows = spec["tiers"]
        self.assertEqual([r["tier"] for r in rows], list(range(1, 11)))
        self.assertEqual([r["geometryStage"] for r in rows], list(range(1, 11)))
        self.assertEqual([r["power"] for r in rows], list(range(1, 11)))
        self.assertLess(rows[0]["occupiedFootprintFraction"], .45)
        # Wall strip exception (see module docstring): T10 ~= 0.70.
        self.assertGreater(rows[-1]["occupiedFootprintFraction"], .60)
        self.assertLess(rows[-1]["occupiedFootprintFraction"], .80)
        for a, b in zip(rows, rows[1:]):
            self.assertGreater(b["occupiedFootprintFraction"],
                               a["occupiedFootprintFraction"])
            self.assertGreaterEqual(b["heightWorld"], a["heightWorld"])
            self.assertGreater(b["largeSystems"], a["largeSystems"])
        self.assertLess(rows[-1]["heightWorld"], 4.0)
        self.assertLess(rows[0]["heightWorld"], rows[-1]["heightWorld"])
        self.assertLess(rows[-1]["occupiedFootprintFraction"], 1.0)
        for kw in ("wall",):
            self.assertIn(kw, spec["silhouetteRule"].lower())
        for kw in ("never",):
            self.assertIn(kw, spec["silhouetteRule"].lower())
        for row in rows:
            self.assertIn("phase", row)
            self.assertTrue(row.get("visibleChange"))
            self.assertTrue(row.get("completeState"))
            self.assertTrue(row.get("mustNotContain"))


if __name__ == "__main__":
    unittest.main()
