import json
import unittest
from pathlib import Path

from PIL import Image


ROOT = Path(__file__).resolve().parents[2]
PASS = ROOT / "art" / "production" / "buildings-v4"
REPORT = PASS / "report.json"
FAMILIES = ("Wall_straight", "Wall_corner", "Wall_gate", "Wall_tower")


class BuildingV4Tests(unittest.TestCase):
    def test_wall_candidate_is_complete_and_keeps_native_sprite_contract(self):
        files = sorted(PASS.glob("tier*/Wall_*_t*.png"))
        self.assertEqual(len(files), 24)
        for path in files:
            family = path.stem.rsplit("_t", 1)[0]
            self.assertIn(family, FAMILIES)
            with Image.open(path) as image:
                self.assertEqual(image.mode, "RGBA")
                self.assertEqual(image.size, (1024, 1024))
                self.assertEqual(image.getchannel("A").getextrema()[0], 0)
        self.assertTrue(REPORT.exists())
        report = json.loads(REPORT.read_text(encoding="utf-8"))
        self.assertEqual(report["candidateCount"], 24)
        self.assertFalse(report["runtimeInstalled"])


if __name__ == "__main__":
    unittest.main()
