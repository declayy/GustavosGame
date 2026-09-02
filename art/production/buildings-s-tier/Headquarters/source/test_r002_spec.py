import json
import unittest
from pathlib import Path


HERE = Path(__file__).resolve().parent


class HeadquartersR002SpecTests(unittest.TestCase):
    def test_complete_beginner_to_endgame_curve(self):
        spec = json.loads((HERE / 'tier-spec-r002.json').read_text(encoding='utf-8'))
        tiers = spec['tiers']
        self.assertEqual([row['tier'] for row in tiers], list(range(1, 11)))
        self.assertEqual([row['power'] for row in tiers], list(range(1, 11)))
        self.assertEqual(tiers[0]['phase'], 'beginner-survival')
        self.assertEqual(tiers[-1]['phase'], 'legendary-endgame')
        self.assertLess(tiers[0]['occupiedFootprintFraction'], .40)
        self.assertGreater(tiers[-1]['occupiedFootprintFraction'], .85)
        self.assertGreater(tiers[-1]['heightWorld'], tiers[0]['heightWorld'] * 2.8)
        self.assertEqual(tiers[0]['largeSystems'], 1)
        self.assertGreaterEqual(tiers[-1]['largeSystems'], 7)
        self.assertTrue(all(tiers[i]['heightWorld'] <= tiers[i + 1]['heightWorld'] for i in range(9)))
        self.assertEqual(len({row['visibleChange'] for row in tiers}), 10)

    def test_every_tier_has_generation_contract(self):
        spec = json.loads((HERE / 'tier-spec-r002.json').read_text(encoding='utf-8'))
        for row in spec['tiers']:
            self.assertTrue(row['completeState'])
            self.assertTrue(row['visibleChange'])
            self.assertTrue(row['mustNotContain'])
            self.assertIn(row['geometryStage'], range(1, 11))
        self.assertEqual(spec['cameraProfile'], 'unity-ortho-30-minus45-v1')
        self.assertEqual(spec['footprintWorld'], [4, 4])
        self.assertEqual(spec['pixelsPerWorldUnit'], 112)


if __name__ == '__main__':
    unittest.main()
