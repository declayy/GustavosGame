"""Inspect and package generated art; never alters raster pixels.

PNG copies are byte-for-byte. Alpha masks are inspected only to calculate
ground pivots and reject fake transparency/clipping. Unity performs rendering.
"""
import argparse
import hashlib
import html
import json
import shutil
import uuid
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
PRODUCTION = ROOT / 'art/production'
RESOURCES = ROOT / 'Codebereich/Client/Assets/Resources'
TERRAINS = ('BaseConcrete', 'AshEarth', 'BrokenAsphalt', 'ContaminatedSoil')
CHAMPIONS = ('bastion', 'vega', 'diesel', 'falke', 'wall', 'kolben', 'schnitter')
UNIT_CLASSES = ('Infantry', 'Shooter', 'Vehicle')
BASE_VARIANTS = ('front_gate', 'left_flank', 'rear_service')


def inspect_png(path, require_alpha):
    path = Path(path)
    errors = []
    with Image.open(path) as image:
        width, height = image.size
        result = {'width': width, 'height': height, 'mode': image.mode,
                  'sha256': hashlib.sha256(path.read_bytes()).hexdigest(),
                  'bytes': path.stat().st_size, 'errors': errors}
        if require_alpha:
            if image.mode != 'RGBA':
                errors.append('missing-alpha')
                return result
            alpha = image.getchannel('A')
            lo, hi = alpha.getextrema()
            if lo != 0:
                errors.append('no-transparent-background')
            if hi < 250:
                errors.append('no-solid-character-core')
            bounds = alpha.point(lambda x: 255 if x > 16 else 0).getbbox()
            if bounds is None:
                errors.append('empty-silhouette')
                return result
            x0, y0, x1, y1 = bounds
            if min(x0, y0, width-x1, height-y1) < 2:
                errors.append('clipped-silhouette')
            result['bounds'] = list(bounds)
            result['pivot'] = [(x0+x1)/(2*width), 1-y1/height]
            result['contentHeight'] = y1-y0
            result['transparentPixels'] = alpha.histogram()[0]
        else:
            # Measure edge discontinuity rather than asserting seamlessness.
            rgb = image.convert('RGB')
            lr = sum(abs(a-b) for y in range(height) for a,b in zip(rgb.getpixel((0,y)),rgb.getpixel((width-1,y))))/(height*3)
            tb = sum(abs(a-b) for x in range(width) for a,b in zip(rgb.getpixel((x,0)),rgb.getpixel((x,height-1))))/(width*3)
            result['oppositeEdgeMeanDifference'] = [round(lr,3),round(tb,3)]
            result['addressMode'] = 'Mirror (continuous boundary; original image not certified seamless)'
    return result


def active_base_source():
    path=PRODUCTION/'active-art-sources.json'
    source=json.loads(path.read_text()).get('bases','v2') if path.exists() else 'v2'
    if source not in ('v2','s-pass'):
        raise ValueError('unknown base art source: '+source)
    return source


def expected_assets(base_source=None):
    base_source=base_source or active_base_source()
    if base_source not in ('v2','s-pass'):
        raise ValueError('unknown base art source: '+base_source)
    for name in TERRAINS:
        yield PRODUCTION/'environment-v2/textures'/f'{name}.png', 'Terrain', name, 0
    for tier in range(1,11):
        yield PRODUCTION/'zombies-v2/sprites'/f'zombie_t{tier:02}.png', 'Zombies', f'zombie_t{tier:02}', tier
    for champion in CHAMPIONS:
        name=f'Champion_{champion}_portrait'
        yield PRODUCTION/'champions-v2/portraits'/f'{name}.png', 'Champions', name, 0
    for cls in UNIT_CLASSES:
        for tier in range(1,11):
            name=f'unit_{cls}_t{tier:02}'
            yield PRODUCTION/'units-v2/sprites'/f'{name}.png', 'Units', name, tier
    for tier in range(1,11):
        for variant in BASE_VARIANTS:
            name=f'BaseExterior_{variant}_t{tier}'
            folder='s-pass/native' if base_source=='s-pass' else 'base-exterior-v2/sprites'
            yield PRODUCTION/folder/f'{name}.png', 'Bases', name, tier


def write_meta(path, terrain):
    meta = Path(str(path)+'.meta')
    if meta.exists():
        return
    guid = uuid.uuid5(uuid.NAMESPACE_URL, 'gustavosgame:'+path.relative_to(ROOT).as_posix()).hex
    meta.write_text(f'''fileFormatVersion: 2
guid: {guid}
TextureImporter:
  serializedVersion: 13
  mipmaps:
    enableMipMap: {1 if terrain else 0}
    sRGBTexture: 1
  isReadable: 0
  textureSettings:
    serializedVersion: 2
    filterMode: {2 if terrain else 1}
    aniso: {4 if terrain else 1}
    wrapU: {2 if terrain else 1}
    wrapV: {2 if terrain else 1}
    wrapW: {2 if terrain else 1}
  nPOTScale: 0
  maxTextureSize: 2048
  alphaIsTransparency: {0 if terrain else 1}
  textureType: 0
  textureShape: 1
  spriteMode: 0
  platformSettings: []
''', encoding='utf-8')

def write_folder_meta(path):
    path=Path(path); meta=Path(str(path)+'.meta')
    if meta.exists(): return
    guid=uuid.uuid5(uuid.NAMESPACE_URL,'gustavosgame:'+path.relative_to(ROOT).as_posix()).hex
    meta.write_text(f'''fileFormatVersion: 2\nguid: {guid}\nfolderAsset: 1\nDefaultImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n''',encoding='utf-8')

def write_json_meta(path):
    path=Path(path); meta=Path(str(path)+'.meta')
    if meta.exists(): return
    guid=uuid.uuid5(uuid.NAMESPACE_URL,'gustavosgame:'+path.relative_to(ROOT).as_posix()).hex
    meta.write_text(f'''fileFormatVersion: 2\nguid: {guid}\nTextScriptImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n''',encoding='utf-8')


def protected_changes():
    path = PRODUCTION/'protected-files-baseline.json'
    if not path.exists():
        return ['baseline-missing']
    return [name for name,digest in json.loads(path.read_text()).items()
            if not (ROOT/name).is_file() or hashlib.sha256((ROOT/name).read_bytes()).hexdigest()!=digest]


def deploy_assets(records, missing, changed, base_source):
    # Validate the complete batch before replacing any installed asset. This
    # is a validation barrier, not a claim of multi-file filesystem atomicity.
    if missing or changed or any(record['errors'] for record in records):
        raise ValueError('art-validation-failed; no assets deployed')
    for record in records:
        source=ROOT/record['source']
        if hashlib.sha256(source.read_bytes()).hexdigest()!=record['sha256']:
            raise ValueError('source-changed-after-inspection: '+record['source'])
    for record in records:
        dest=RESOURCES/f'{record["resource"]}.png'
        dest.parent.mkdir(parents=True,exist_ok=True)
        shutil.copy2(ROOT/record['source'],dest)
        write_meta(dest,record['group']=='Terrain')
        assert hashlib.sha256(dest.read_bytes()).hexdigest()==record['sha256']
    for folder in ('Apocalypse','Apocalypse/Terrain','Apocalypse/Zombies','Apocalypse/Units','Apocalypse/Champions','Apocalypse/Bases','Apocalypse/Buildings'):
        (RESOURCES/folder).mkdir(parents=True,exist_ok=True)
        write_folder_meta(RESOURCES/folder)
    entries=[dict(resource=r['resource'],pivotX=r.get('pivot',[.5,0])[0],pivotY=r.get('pivot',[.5,0])[1],
                  pixelsPerUnit=r.get('pixelsPerUnit',112),tier=r['tier']) for r in records]
    catalog=RESOURCES/'Apocalypse/catalog.json'
    catalog.write_text(json.dumps({'entries':entries},indent=2),encoding='utf-8')
    write_json_meta(catalog)
    # Persist the selection so a later normal --deploy cannot silently restore
    # the old row or reset the high-resolution sprites to 112 PPU.
    (PRODUCTION/'active-art-sources.json').write_text(json.dumps({'bases':base_source},indent=2),encoding='utf-8')


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--deploy', action='store_true')
    parser.add_argument('--base-source',choices=('v2','s-pass'))
    args = parser.parse_args()
    base_source=args.base_source or active_base_source()
    native={}
    if base_source=='s-pass':
        from s_pass_review import inspect_candidate
        report_path=PRODUCTION/'s-pass/native/report.json'
        if report_path.exists():
            native={entry['id']:entry for entry in json.loads(report_path.read_text())['assets']}
    records, missing, rejected = [], [], []
    for path, group, name, tier in expected_assets(base_source):
        if not path.exists():
            missing.append(name)
            continue
        record = inspect_png(path, group in ('Zombies', 'Units', 'Bases', 'Buildings'))
        record.update({'id': name, 'group': group, 'tier': tier,
                       'resource': f'Apocalypse/{group}/{name}',
                       'source': path.relative_to(ROOT).as_posix(),
                       'runtimeVerified': False})
        if group == 'Zombies':
            record['worldHeight'] = round(1.85+.14*(tier-1),2)
            record['pixelsPerUnit'] = record.get('contentHeight',record['height'])/record['worldHeight']
        elif group == 'Units':
            record['worldHeight'] = (1.7+.05*tier if 'Shooter' in name else
                                     2.0+.07*tier if 'Infantry' in name else 1.55+.12*tier)
            record['pixelsPerUnit'] = record.get('contentHeight',record['height'])/record['worldHeight']
        elif group == 'Bases':
            record['pixelsPerUnit'] = 112*record['width']/1024
            record['pivot'] = [.5,.25]
            if base_source=='s-pass':
                if name not in native:
                    record['errors'].append('native-render-evidence-missing')
                else:
                    check=inspect_candidate(native[name],path,path.parent/f'base_t{tier:02}.blend',PRODUCTION/'s-pass/fortress.py')
                    record['errors']=list(dict.fromkeys(record['errors']+check['errors']))
                    record['qualityStatus']='candidate-not-S-approved'
        records.append(record)
        if record['errors']:
            rejected.append(name)
    changed = protected_changes()
    report = {'schema': 1, 'status': 'file-checks-passed' if not missing and not rejected and not changed else 'incomplete',
              'expected': len(list(expected_assets(base_source))), 'present': len(records), 'missing': missing, 'rejected': rejected,
              'baseSource':base_source,
              'protectedChanges': changed, 'runtimeVerified': False, 'assets': records}
    out = PRODUCTION/'visual-v2-report.json'
    out.write_text(json.dumps(report,indent=2),encoding='utf-8')
    if args.deploy and not missing and not rejected and not changed:
        deploy_assets(records,missing,changed,base_source)
    cards = ''.join(f'<article><img src="{html.escape(r["source"].removeprefix("art/production/"))}"><h2>{html.escape(r["id"])}</h2><p>{r["width"]} × {r["height"]} · {r["mode"]}</p><p>{html.escape(", ".join(r["errors"]) or "Dateicheck bestanden; Laufzeitprüfung offen")}</p></article>' for r in records)
    (PRODUCTION/'visual-v2-gallery.html').write_text('<!doctype html><html lang="de"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>GustavosGame · Visual v2</title><style>body{margin:0;padding:32px;background:#10171b;color:#e8e3d8;font:16px system-ui}h1{font-size:30px}main{display:grid;grid-template-columns:repeat(auto-fit,minmax(240px,1fr));gap:20px}article{background:#1c262b;border:1px solid #45504e;border-radius:12px;overflow:hidden;padding:16px}img{width:100%;height:340px;object-fit:contain;background:#313b3c}h2{font-size:17px}p{font-size:12px;color:#b5c0bd}</style><h1>Untergang · neue Material- und Gegnerreihe</h1><p>Produktionsansicht, kein Unity-Screenshot. Alpha, Größen und reale Bodenkontakt-Pivots werden separat geprüft.</p><main>'+cards+'</main></html>',encoding='utf-8')
    print(json.dumps({k:v for k,v in report.items() if k!='assets'}))
    return 1 if missing or rejected or changed else 0


if __name__ == '__main__':
    raise SystemExit(main())
