import json
import subprocess
import sys
from pathlib import Path
import unittest


ROOT = Path(__file__).resolve().parents[2]
SCRIPT = ROOT / "scripts" / "building_s_pass.py"
REPORT = ROOT / "art" / "production" / "buildings-v3" / "report.json"
OUT = ROOT / "art" / "production" / "buildings-v3" / "sprites"


class BuildingSPassTests(unittest.TestCase):
    def test_s_pass_produces_a_complete_reversible_candidate_set(self):
        result = subprocess.run([sys.executable, str(SCRIPT)], cwd=ROOT, capture_output=True, text=True)
        self.assertEqual(result.returncode, 0, result.stderr)
        report = json.loads(REPORT.read_text(encoding="utf-8"))
        self.assertEqual(report["assetCount"], 170)
        self.assertEqual(report["sourceSet"], "Apocalypse/Buildings")
        self.assertEqual(len(list(OUT.glob("*.png"))), 170)
        self.assertEqual(report["rejected"], 0)


if __name__ == "__main__":
    unittest.main()
