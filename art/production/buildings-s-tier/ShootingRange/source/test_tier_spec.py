import json
import unittest
from pathlib import Path


HERE = Path(__file__).resolve().parent


class ShootingRangeTierSpecTests(unittest.TestCase):
    def test_complete_power_curve_and_hierarchy(self):
        spec = json.loads((HERE / 'tier-spec-v1.json').read_text(encoding='utf-8'))
        self.assertEqual(spec['building'], 'ShootingRange')
        self.assertEqual(spec['footprintWorld'], [3, 3])
        self.assertEqual(spec['cameraProfile'], 'unity-ortho-30-minus45-v1')
        self.assertEqual([row['tier'] for row in spec['tiers']], list(range(1, 11)))
        self.assertEqual([row['geometryStage'] for row in spec['tiers']], list(range(1, 11)))
        self.assertLess(spec['tiers'][0]['occupiedFootprintFraction'], .45)
        self.assertGreater(spec['tiers'][-1]['occupiedFootprintFraction'], .85)
        self.assertLess(spec['tiers'][-1]['heightWorld'], 5.0)
        self.assertIn('firing', spec['silhouetteRule'].lower())
        self.assertIn('range', spec['silhouetteRule'].lower())
        self.assertIn('never', spec['silhouetteRule'].lower())
        for row in spec['tiers']:
            self.assertTrue(row['visibleChange'])
            self.assertTrue(row['completeState'])
            self.assertTrue(row['mustNotContain'])

    def test_native_output_contract(self):
        spec = json.loads((HERE / 'native-r001-spec.json').read_text(encoding='utf-8'))
        self.assertEqual(spec['resolution'], [1024, 1024])
        self.assertEqual(spec['colorMode'], 'RGBA')
        self.assertTrue(spec['transparentFilm'])
        self.assertEqual(spec['pixelsPerWorldUnit'], 112)
        self.assertEqual(spec['pivot'], [.5, .25])
        self.assertEqual(spec['cameraProfile'], 'unity-ortho-30-minus45-v1')
        self.assertFalse(spec['autoFit'])
        self.assertFalse(spec['runtimeInstalled'])
        self.assertFalse(spec['artApproved'])


if __name__ == '__main__':
    unittest.main()