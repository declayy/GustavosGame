"""Wall_tower native r001 contract tests (ResearchLab-stil).

Portiert aus ResearchLab/source/test_native_r001_contract.py, Namen und
Silhouetten auf Wall_tower angepasst (maximumTier10HeightWorld 4.00).
"""
import json
import unittest
from pathlib import Path

SOURCE = Path(__file__).resolve().parent


class TestWallTowerNativeContract(unittest.TestCase):
    def test_wall_tower_native_spec_native_output_contract(self):
        spec = json.loads((SOURCE / "native-r001-spec.json").read_text(encoding="utf-8"))
        self.assertEqual(spec["building"], "Wall_tower")
        self.assertEqual(spec["revision"], "r001")
        self.assertEqual(list(spec["resolution"]), [1024, 1024])
        self.assertEqual(spec["colorMode"], "RGBA")
        self.assertTrue(spec["transparentFilm"])
        self.assertEqual(spec["pixelsPerWorldUnit"], 112)
        self.assertEqual(list(spec["pivot"]), [0.5, 0.25])
        self.assertEqual(spec["cameraProfile"], "unity-ortho-30-minus45-v1")
        self.assertFalse(spec["autoFit"])
        self.assertEqual(list(spec["tiers"]), list(range(1, 11)))
        guards = spec["hierarchyGuards"]
        self.assertEqual(guards["footprintWorld"], [3, 3])
        self.assertLessEqual(guards["maximumTier10HeightWorld"], 4.00)
        self.assertAlmostEqual(guards["maximumTier10HeightWorld"], 4.00, places=6)
        for kw in ("wall", "tower"):
            self.assertIn(kw, guards["requiredSilhouette"].lower())
        for kw in ("hq",):
            self.assertIn(kw, guards["forbiddenSilhouette"].lower())
        self.assertTrue(spec["guardrails"])
        self.assertFalse(spec["runtimeInstalled"])
        self.assertFalse(spec["artApproved"])


if __name__ == "__main__":
    unittest.main()
