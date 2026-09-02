import json
import unittest
from pathlib import Path


HERE = Path(__file__).resolve().parent


class BarracksNativeR002ContractTests(unittest.TestCase):
    def test_horizontal_endgame_correction(self):
        spec = json.loads((HERE / 'native-r002-spec.json').read_text(encoding='utf-8'))
        self.assertEqual(spec['correctsRevision'], 'r001')
        self.assertLessEqual(spec['tier10']['maximumHeightWorld'], 3.35)
        self.assertGreaterEqual(spec['tier10']['finalHallWidthWorld'], 2.30)
        self.assertGreaterEqual(spec['tier10']['visibleSideBunkBays'], 3)
        self.assertTrue(spec['tier10']['horizontalSilhouetteRequired'])
        self.assertFalse(spec['runtimeInstalled'])
        self.assertFalse(spec['artApproved'])


if __name__ == '__main__':
    unittest.main()
