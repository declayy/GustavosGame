import hashlib
import json
import unittest
from pathlib import Path


ROOT = Path(__file__).resolve().parents[2]
REPORT = ROOT / "art/production/buildings-v7/deploy-report.json"


class BuildingFamilyDeploymentTests(unittest.TestCase):
    def test_install_is_complete_and_reversible(self):
        report = json.loads(REPORT.read_text(encoding="utf-8"))
        self.assertEqual(report["status"], "family-pass-installed-reversible")
        self.assertEqual(report["candidateCount"], 96)
        self.assertFalse(report["runtimeVerified"])
        backup = ROOT / report["backup"]
        self.assertEqual(len(list(backup.glob("*.png"))), 96)
        for record in report["assets"]:
            self.assertEqual(hashlib.sha256((ROOT / record["destination"]).read_bytes()).hexdigest(), record["afterSha256"])
            self.assertEqual(hashlib.sha256((backup / Path(record["destination"]).name).read_bytes()).hexdigest(), record["beforeSha256"])


if __name__ == "__main__":
    unittest.main()
