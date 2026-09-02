import importlib.util
import tempfile
import unittest
import hashlib
from pathlib import Path
from PIL import Image

SCRIPT = Path(__file__).resolve().parents[1] / 'visual_art.py'


class VisualArtTests(unittest.TestCase):
    def setUp(self):
        self.assertTrue(SCRIPT.exists(), 'visual asset validator is missing')
        spec = importlib.util.spec_from_file_location('visual_art', SCRIPT)
        self.module = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(self.module)
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.path = Path(self.temp.name) / 'fixture.png'

    def test_rgb_cannot_pass_as_cutout(self):
        Image.new('RGB', (64, 64), 'white').save(self.path)
        self.assertIn('missing-alpha', self.module.inspect_png(self.path, True)['errors'])

    def test_opaque_rgba_cannot_pass_as_cutout(self):
        Image.new('RGBA', (64, 64), (50, 50, 50, 255)).save(self.path)
        self.assertIn('no-transparent-background', self.module.inspect_png(self.path, True)['errors'])

    def test_real_alpha_and_ground_pivot(self):
        image = Image.new('RGBA', (64, 64))
        image.paste((120, 140, 130, 255), (16, 8, 48, 56))
        image.save(self.path)
        data = self.module.inspect_png(self.path, True)
        self.assertEqual(data['errors'], [])
        self.assertEqual(data['bounds'], [16, 8, 48, 56])
        self.assertEqual(data['pivot'], [.5, .125])

    def test_clipped_sprite_is_rejected(self):
        image = Image.new('RGBA', (64, 64))
        image.paste((120, 140, 130, 255), (16, 0, 48, 56))
        image.save(self.path)
        self.assertIn('clipped-silhouette', self.module.inspect_png(self.path, True)['errors'])

    def test_opaque_terrain_is_valid(self):
        Image.new('RGB', (64, 64), (90, 85, 80)).save(self.path)
        self.assertEqual(self.module.inspect_png(self.path, False)['errors'], [])

    def test_catalog_includes_real_roster_and_all_unit_tiers(self):
        assets = list(self.module.expected_assets())
        champions = {name for _,group,name,_ in assets if group == 'Champions'}
        self.assertEqual(champions, {f'Champion_{id}_portrait' for id in
                         ('bastion','vega','diesel','falke','wall','kolben','schnitter')})
        units = {(name,tier) for _,group,name,tier in assets if group == 'Units'}
        self.assertEqual(len(units), 30)
        for cls in ('Infantry','Shooter','Vehicle'):
            for tier in range(1,11):
                self.assertIn((f'unit_{cls}_t{tier:02}',tier),units)

    def test_invalid_deployment_does_not_partially_replace_existing_art(self):
        self.assertTrue(hasattr(self.module, 'deploy_assets'), 'validated deployment barrier missing')
        root = Path(self.temp.name)
        self.module.ROOT = root
        self.module.PRODUCTION = root / 'production'
        self.module.RESOURCES = root / 'Resources'
        self.module.PRODUCTION.mkdir()
        destination = self.module.RESOURCES / 'Apocalypse/Bases/example.png'
        destination.parent.mkdir(parents=True)
        destination.write_bytes(b'existing installed art')
        records = [{'source':'fixture.png','resource':'Apocalypse/Bases/example','errors':[]},
                   {'source':'invalid.png','resource':'Apocalypse/Bases/invalid','errors':['missing-alpha']}]
        with self.assertRaises(ValueError):
            self.module.deploy_assets(records, [], [], 's-pass')
        self.assertEqual(destination.read_bytes(), b'existing installed art')
        self.assertFalse((self.module.PRODUCTION / 'active-art-sources.json').exists())

    def test_source_selection_remains_s_pass_on_later_normal_deployments(self):
        self.assertTrue(hasattr(self.module, 'active_base_source'), 'persistent source selection missing')
        import json
        self.module.PRODUCTION = Path(self.temp.name)
        self.assertEqual(self.module.active_base_source(), 'v2')
        (self.module.PRODUCTION / 'active-art-sources.json').write_text(json.dumps({'bases':'s-pass'}))
        bases = [path for path,group,_,_ in self.module.expected_assets() if group=='Bases']
        self.assertEqual(len(bases), 30)
        self.assertTrue(all(path.parent == self.module.PRODUCTION / 's-pass/native' for path in bases))

    def test_deployment_preserves_pixels_world_scale_and_existing_unity_guid(self):
        self.assertTrue(hasattr(self.module, 'deploy_assets'), 'validated deployment barrier missing')
        import json
        root = Path(self.temp.name)
        self.module.ROOT = root
        self.module.PRODUCTION = root / 'production'
        self.module.RESOURCES = root / 'Resources'
        self.module.PRODUCTION.mkdir()
        Image.new('RGBA', (64, 64), (70,80,90,255)).save(self.path)
        destination = self.module.RESOURCES / 'Apocalypse/Bases/example.png'
        destination.parent.mkdir(parents=True)
        meta = Path(str(destination) + '.meta')
        meta.write_text('existing-guid-and-import-settings')
        record = {'source':'fixture.png','resource':'Apocalypse/Bases/example','group':'Bases',
                  'tier':1,'errors':[],'sha256':hashlib.sha256(self.path.read_bytes()).hexdigest(),
                  'pixelsPerUnit':7,'pivot':[.5,.25]}
        self.module.deploy_assets([record], [], [], 's-pass')
        self.assertEqual(destination.read_bytes(), self.path.read_bytes())
        self.assertEqual(meta.read_text(), 'existing-guid-and-import-settings')
        catalog = json.loads((self.module.RESOURCES / 'Apocalypse/catalog.json').read_text())
        self.assertEqual(catalog['entries'][0]['pixelsPerUnit'], 7)
        self.assertEqual(catalog['entries'][0]['pivotY'], .25)


class FortressCandidateTests(unittest.TestCase):
    def setUp(self):
        import sys
        sys.path.insert(0, str(SCRIPT.parent))
        self.addCleanup(sys.path.pop, 0)
        import s_pass_review
        self.review = s_pass_review
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.png = self.root / 'BaseExterior_front_gate_t1.png'
        image = Image.new('RGBA', (64, 64))
        image.paste((120, 140, 130, 255), (16, 8, 48, 56))
        image.save(self.png)
        self.blend = self.root / 'base_t01.blend'
        self.blend.write_bytes(b'original native source')
        self.recipe = self.root / 'fortress.py'
        self.recipe.write_text('original recipe')
        digest = lambda path: hashlib.sha256(path.read_bytes()).hexdigest()
        self.entry = {'id':self.png.stem,'tier':1,'pivot':[.5,.25],
                      'pixelsPerUnit':7,'sourceBlendSha256':digest(self.blend),
                      'recipeSha256':digest(self.recipe),'pngSha256':digest(self.png)}

    def test_replaced_native_source_rejects_old_render(self):
        self.assertTrue(hasattr(self.review, 'inspect_candidate'), 'render provenance validator missing')
        self.blend.write_bytes(b'new geometry without re-render')
        result = self.review.inspect_candidate(self.entry, self.png, self.blend, self.recipe)
        self.assertIn('stale-native-source', result['errors'])

    def test_fixed_world_scale_and_pivot_survive_inspection(self):
        self.assertTrue(hasattr(self.review, 'inspect_candidate'), 'render provenance validator missing')
        result = self.review.inspect_candidate(self.entry, self.png, self.blend, self.recipe)
        self.assertEqual(result['errors'], [])
        self.assertEqual(result['pivot'], [.5,.25])
        self.entry['pixelsPerUnit'] = 14
        result = self.review.inspect_candidate(self.entry, self.png, self.blend, self.recipe)
        self.assertIn('world-scale-mismatch', result['errors'])

    def test_missing_or_changed_render_provenance_is_rejected(self):
        self.assertTrue(hasattr(self.review, 'inspect_candidate'), 'render provenance validator missing')
        self.entry.pop('pngSha256')
        self.recipe.write_text('changed rendering recipe')
        result = self.review.inspect_candidate(self.entry, self.png, self.blend, self.recipe)
        self.assertIn('missing-render-provenance', result['errors'])
        self.assertIn('stale-render-recipe', result['errors'])


if __name__ == '__main__':
    unittest.main()
