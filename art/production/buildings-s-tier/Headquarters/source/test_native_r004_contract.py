import json
import unittest
from pathlib import Path


HERE = Path(__file__).resolve().parent


class HeadquartersNativeR004ContractTests(unittest.TestCase):
    def test_r004_preserves_runtime_contract_and_adds_t5_landmark(self):
        spec = json.loads((HERE / 'native-r004-spec.json').read_text(encoding='utf-8'))
        self.assertEqual(spec['tiers'], list(range(1, 11)))
        self.assertEqual(spec['resolution'], [1024, 1024])
        self.assertEqual(spec['colorMode'], 'RGBA')
        self.assertEqual(spec['cameraProfile'], 'unity-ortho-30-minus45-v1')
        self.assertFalse(spec['autoFit'])
        self.assertFalse(spec['runtimeInstalled'])
        landmark = spec['tier5VisibleLandmark']
        self.assertEqual(landmark['type'], 'communications-array')
        self.assertGreaterEqual(landmark['mastHeightAboveWingWorld'], 0.45)
        self.assertTrue(landmark['persistsThroughTier10'])


if __name__ == '__main__':
    unittest.main()
