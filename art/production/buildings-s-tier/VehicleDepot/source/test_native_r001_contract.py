import json
import unittest
from pathlib import Path


HERE = Path(__file__).resolve().parent


class VehicleDepotNativeR001ContractTests(unittest.TestCase):
    def test_maintenance_hall_endgame(self):
        spec = json.loads((HERE / 'native-r001-spec.json').read_text(encoding='utf-8'))
        self.assertEqual(spec['building'], 'VehicleDepot')
        self.assertEqual(spec['revision'], 'r001')
        guards = spec['hierarchyGuards']
        self.assertEqual(guards['footprintWorld'], [3, 3])
        self.assertLessEqual(guards['maximumTier10HeightWorld'], 4.6)
        self.assertIn('maintenance hall', guards['requiredSilhouette'].lower())
        self.assertFalse(spec['runtimeInstalled'])
        self.assertFalse(spec['artApproved'])


if __name__ == '__main__':
    unittest.main()