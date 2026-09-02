import json
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parent


class ChampionReviewTests(unittest.TestCase):
    def test_report_exists(self):
        data = json.loads((ROOT / "output" / "verification.json").read_text(encoding="utf-8"))
        self.assertEqual(data["status"], "checks-passed")
        self.assertEqual(data["filesChecked"], 14)
        self.assertEqual(data["errors"], [])

    def test_runtime_gate_is_explicit(self):
        data = json.loads((ROOT / "output" / "report.json").read_text(encoding="utf-8"))
        self.assertFalse(data["runtimeReady"])
        self.assertFalse(data["artApproved"])
        self.assertEqual(len(data["champions"]), 7)


if __name__ == "__main__":
    unittest.main()
