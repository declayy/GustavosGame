import json
import unittest
from pathlib import Path

from PIL import Image


ROOT = Path(__file__).resolve().parents[2]
PASS = ROOT / "art" / "production" / "buildings-v6"
FAMILIES = ("Barracks", "ShootingRange", "VehicleDepot", "ResearchLab", "Embassy", "House")


class BuildingV6Tests(unittest.TestCase):
    def test_defensive_science_and_civic_candidate_is_complete(self):
        files = sorted(PASS.glob("tier*/[A-Za-z]*_t*.png"))
        files = [p for p in files if p.stem.rsplit("_t", 1)[0] in FAMILIES]
        self.assertEqual(len(files), 36)
        for path in files:
            with Image.open(path) as image:
                self.assertEqual(image.mode, "RGBA")
                self.assertEqual(image.size, (1024, 1024))
                self.assertEqual(image.getchannel("A").getextrema()[0], 0)
        report = json.loads((PASS / "report.json").read_text(encoding="utf-8"))
        self.assertEqual(report["candidateCount"], 36)
        self.assertFalse(report["runtimeInstalled"])


if __name__ == "__main__":
    unittest.main()
