"""Strict non-installing verification for the Barracks r002 render row."""
import hashlib
import json
import math
from pathlib import Path

from PIL import Image, ImageChops, ImageStat


HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[4]
REV = HERE.parent / 'revisions/r002'
NATIVE = REV / 'native'
ACTIVE = ROOT / 'Codebereich/Client/Assets/Resources/Apocalypse/Buildings'
HQ_MANIFEST = ROOT / 'art/production/buildings-s-tier/Headquarters/revisions/r004/native/manifest.json'


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def main():
    manifest = json.loads((NATIVE / 'manifest.json').read_text(encoding='utf-8'))
    hq = json.loads(HQ_MANIFEST.read_text(encoding='utf-8'))
    assert manifest['renderedTiers'] == list(range(1, 11))
    assert manifest['runtimeInstalled'] is False and manifest['artApproved'] is False
    assert manifest['contract']['revision'] == 'r002'
    assert manifest['maxProjectionErrorPixels'] < .001
    current = {p.name: sha(p) for p in sorted(ACTIVE.glob('Barracks_t*.png*'))}
    assert current == manifest['activeRuntimeBaseline'] and len(current) == 20
    rows = {row['tier']: row for row in manifest['tiers']}
    hq_rows = {row['tier']: row for row in hq['tiers']}
    images = []
    coverage = []
    for tier in range(1, 11):
        path = NATIVE / f'Barracks_t{tier}_native.png'
        image = Image.open(path)
        assert image.size == (1024, 1024) and image.mode == 'RGBA'
        assert sha(path) == rows[tier]['imageSha256']
        alpha = image.getchannel('A')
        assert alpha.getextrema() == (0, 255)
        bbox = alpha.getbbox()
        assert bbox and bbox[0] >= 12 and bbox[1] >= 12 and bbox[2] <= 1012 and bbox[3] <= 1012
        coverage.append(sum(alpha.histogram()[1:]) / (1024*1024))
        assert rows[tier]['boundsUnity']['max'][1] < hq_rows[tier]['boundsUnity']['max'][1], tier
        images.append(image.copy())
    differences = []
    for tier, (left, right) in enumerate(zip(images, images[1:]), 1):
        stat = ImageStat.Stat(ImageChops.difference(left, right))
        rms = math.sqrt(sum(v*v for v in stat.rms[:3]) / 3) / 255
        assert rms >= .02, (tier, tier+1, rms)
        differences.append({'from': tier, 'to': tier+1, 'normalizedRgbRms': rms})
    for relative, expected in manifest['dependencies'].items():
        assert sha(ROOT / relative) == expected, 'stale dependency: ' + relative
    report = {
        'status': 'BARRACKS_R002_VERIFIED_NOT_INSTALLED',
        'tiers': 10,
        'resolution': [1024, 1024],
        'mode': 'RGBA',
        'maxProjectionErrorPixels': manifest['maxProjectionErrorPixels'],
        'minimumAdjacentRgbRms': min(x['normalizedRgbRms'] for x in differences),
        'adjacentDifferences': differences,
        'alphaCoverage': coverage,
        'lowerThanSameTierHeadquarters': True,
        'activeRuntimeFilesUnchanged': 20,
        'runtimeInstalled': False,
        'artApproved': False
    }
    (REV / 'verification.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
    print(json.dumps(report))


if __name__ == '__main__':
    main()
