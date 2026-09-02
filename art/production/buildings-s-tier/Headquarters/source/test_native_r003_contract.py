import json
import unittest
from pathlib import Path


HERE = Path(__file__).resolve().parent


class HeadquartersNativeR003ContractTests(unittest.TestCase):
    def test_runtime_render_contract_is_strict(self):
        spec = json.loads((HERE / 'native-r003-spec.json').read_text(encoding='utf-8'))
        self.assertEqual(spec['tiers'], list(range(1, 11)))
        self.assertEqual(spec['resolution'], [1024, 1024])
        self.assertEqual(spec['colorMode'], 'RGBA')
        self.assertTrue(spec['transparentFilm'])
        self.assertEqual(spec['pixelsPerWorldUnit'], 112)
        self.assertEqual(spec['pivot'], [.5, .25])
        self.assertEqual(spec['cameraProfile'], 'unity-ortho-30-minus45-v1')
        self.assertFalse(spec['autoFit'])
        self.assertGreaterEqual(spec['samples'], 64)
        self.assertFalse(spec['runtimeInstalled'])


if __name__ == '__main__':
    unittest.main()
