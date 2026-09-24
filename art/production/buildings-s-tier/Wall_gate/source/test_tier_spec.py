import json, unittest
from pathlib import Path

HERE = Path(__file__).resolve().parent
SPEC = HERE / "tier-spec-v1.json"

# Wall_gate progression (S-tier contract, wall-adapted occupancy 0.30 -> 0.75).
HEIGHTS = [1.10, 1.30, 1.70, 1.80, 1.95, 2.20, 2.60, 3.00, 3.50, 4.10]
OCCUPANCY = [0.30, 0.35, 0.40, 0.45, 0.50, 0.55, 0.60, 0.65, 0.70, 0.75]
# Per-tier milestone keywords (T2 Rahmen, T4 Doppeltor, T6 Turmkontrollen,
# T8 Schleuse, T10 Torhaus-Krone).
MILESTONES = {2: "frame", 4: "double", 6: "control", 8: "sluice", 10: "crown"}


def walkway_top(tier: int) -> float:
    return 0.80 + 0.22 * (tier - 1)


class TestWall_gateTierSpec(unittest.TestCase):
    def test_wall_gate_tier_spec_complete_power_curve(self):
        spec = json.loads(SPEC.read_text(encoding="utf-8"))
        self.assertEqual(spec["building"], "Wall_gate")
        self.assertEqual(spec["schemaVersion"], 1)
        self.assertEqual(spec["footprintWorld"], [3, 3])
        self.assertEqual(spec["cameraProfile"], "unity-ortho-30-minus45-v1")
        self.assertEqual(spec["pixelsPerWorldUnit"], 112)
        self.assertEqual(list(spec["pivot"]), [.5, .25])
        rows = spec["tiers"]
        self.assertEqual([r["tier"] for r in rows], list(range(1, 11)))
        self.assertEqual([r["geometryStage"] for r in rows], list(range(1, 11)))
        self.assertEqual([r["power"] for r in rows], list(range(1, 11)))
        # Wall-adapted occupancy: narrow wall body, 0.30 -> 0.75.
        self.assertEqual([r["heightWorld"] for r in rows], HEIGHTS)
        self.assertEqual([r["occupiedFootprintFraction"] for r in rows], OCCUPANCY)
        self.assertLess(rows[0]["occupiedFootprintFraction"], .45)
        self.assertLess(rows[-1]["occupiedFootprintFraction"], 1.0)
        # Strict monotony: a tier never shrinks power/height/occupancy.
        for a, b in zip(rows, rows[1:]):
            self.assertGreater(b["occupiedFootprintFraction"],
                               a["occupiedFootprintFraction"])
            self.assertGreaterEqual(b["heightWorld"], a["heightWorld"])
            self.assertGreater(b["largeSystems"], a["largeSystems"])
        self.assertLess(rows[-1]["heightWorld"], 5.0)
        self.assertLess(rows[0]["heightWorld"], rows[-1]["heightWorld"])
        for kw in ("gate", "wall"):
            self.assertIn(kw, spec["silhouetteRule"].lower())
        self.assertIn("never", spec["silhouetteRule"].lower())
        for row in rows:
            self.assertIn("phase", row)
            self.assertTrue(row.get("visibleChange"))
            self.assertTrue(row.get("completeState"))
            self.assertTrue(row.get("mustNotContain"))

    def test_wall_gate_tier_milestones(self):
        spec = json.loads(SPEC.read_text(encoding="utf-8"))
        rows = {r["tier"]: r for r in spec["tiers"]}
        for tier, keyword in MILESTONES.items():
            text = (rows[tier]["visibleChange"] + " " +
                    rows[tier]["completeState"]).lower()
            self.assertIn(keyword, text, f"T{tier} milestone '{keyword}'")

    def test_wall_gate_joint_convention(self):
        # Walkway tops compatible with Wall_straight; crown capped at 4.10.
        self.assertAlmostEqual(walkway_top(1), 0.80)
        self.assertAlmostEqual(walkway_top(10), 2.78)
        for tier in range(1, 11):
            self.assertLess(walkway_top(tier), HEIGHTS[tier - 1])
        self.assertEqual(HEIGHTS[-1], 4.10)


if __name__ == "__main__":
    unittest.main()
