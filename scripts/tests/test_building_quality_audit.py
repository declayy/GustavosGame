import json
import subprocess
import sys
from pathlib import Path
import unittest


ROOT = Path(__file__).resolve().parents[2]
SCRIPT = ROOT / "scripts" / "building_quality_audit.py"
REPORT = ROOT / "art" / "production" / "building-quality-audit.json"
CONTACT = ROOT / "art" / "production" / "building-quality-contact-sheet.html"


class BuildingQualityAuditTests(unittest.TestCase):
    def test_audit_emits_all_active_building_assets_and_flags_non_s_rows(self):
        result = subprocess.run([sys.executable, str(SCRIPT)], cwd=ROOT, capture_output=True, text=True)
        self.assertEqual(result.returncode, 0, result.stderr)
        report = json.loads(REPORT.read_text(encoding="utf-8"))
        self.assertEqual(report["assetCount"], 170)
        self.assertEqual(len(report["assets"]), 170)
        self.assertTrue(any(row["grade"] != "S" for row in report["assets"]))
        self.assertEqual(len(report["families"]), 17)
        self.assertIn("Headquarters", report["families"])
        self.assertTrue(CONTACT.exists())


if __name__ == "__main__":
    unittest.main()
