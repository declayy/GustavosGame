"""Check real saved tier collections, including after an HQ-only export."""
import json
from pathlib import Path
import bpy

HERE=Path(__file__).resolve().parent
baseline=json.loads((HERE.parent/'tier04-v1/output/geometry-report.json').read_text())
baseline_counts={a['type']:a['objects'] for a in baseline['assets']}

for tier in (8,9,10):
    folder=HERE/f'tier{tier:02}'
    report=json.loads((folder/'geometry-report.json').read_text())
    bpy.ops.wm.open_mainfile(filepath=str(folder/'source'/f'tier{tier:02}.blend'))
    assert len(report['assets'])==17
    for asset in report['assets']:
        collection=bpy.data.collections[asset['type']]
        count=len(collection.objects)
        assert asset['file'].endswith(f'_t{tier}.png'), (tier,asset['type'],'mixed tier')
        assert count==asset['objects'], (tier,asset['type'],'source/report mismatch')
        assert count>baseline_counts[asset['type']], (tier,asset['type'],'T4 regression')
    print(f'SOURCE_VERIFIED T{tier} 17/17 collections match upgraded report',flush=True)
