import json
import unittest
from pathlib import Path


class CosmeticReviewTests(unittest.TestCase):
    def test_review_passes(self):
        data = json.loads((Path(__file__).resolve().parent / "output" / "verification.json").read_text(encoding="utf-8"))
        self.assertEqual(data["status"], "checks-passed")
        self.assertEqual(data["filesChecked"], 24)
        self.assertEqual(data["errors"], [])

    def test_no_gameplay_effects(self):
        data = json.loads((Path(__file__).resolve().parent / "output" / "manifest.json").read_text(encoding="utf-8"))
        self.assertTrue(data["gameplayNeutral"])
        self.assertTrue(all(item["gameplayNeutral"] for item in data["items"]))


if __name__ == "__main__":
    unittest.main()
