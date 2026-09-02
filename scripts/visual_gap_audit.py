"""Inventory the actual visual resource contract without touching gameplay/auth."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[1]
RES=ROOT/'Codebereich/Client/Assets/Resources'
expected={
 'terrain':4,'zombies':10,'champions':7,'buildings':170,'baseExterior':30,'units':30,
 'legacyResourceIcons':11,'legacyPlayerAvatarVariants':8
}
actual={
 'terrain':len(list((RES/'Apocalypse/Terrain').glob('*.png'))),
 'zombies':len(list((RES/'Apocalypse/Zombies').glob('*.png'))),
 'champions':len(list((RES/'Apocalypse/Champions').glob('*.png'))),
 'buildings':len(list((RES/'Apocalypse/Buildings').glob('*.png'))),
 'baseExterior':len(list((RES/'Apocalypse/Bases').glob('*.png'))),
 'units':len(list((RES/'Apocalypse/Units').glob('*.png'))),
 'legacyResourceIcons':len(list((RES/'Icons').glob('*.png'))),
 'legacyPlayerAvatarVariants':len(list((RES/'Avatars').glob('player_variant_*.png'))),
}
gaps=[
 {'id':'world-resource-fields','status':'integrated-pending-runtime','reason':'Resource field slabs now use the generated terrain materials; native props remain intentionally low-cost.'},
 {'id':'marching-unit-world-sprites','status':'integrated-pending-runtime','reason':'Marsch units now use the production Infantry sprite with fixed IsoFacing; class composition remains gameplay data.'},
 {'id':'ui-art-and-icons','status':'integrated-pending-runtime','reason':'ModernUI now uses the generated AshEarth material backdrop and an Apocalypse/UI icon override path while preserving all existing actions.'},
 {'id':'construction-selection-fx','status':'integrated-pending-runtime','reason':'Selection uses the Ember/teal grounded marker and build panel; Unity visual smoke test remains pending.'},
 {'id':'unity-runtime','status':'blocked-by-environment','reason':'Unity 6000.5 editor is not installed on this machine; file checks cannot prove import/render behavior.'},
]
quality_path=ROOT/'art/production/visual-quality-audit.json'
quality=json.loads(quality_path.read_text(encoding='utf-8')) if quality_path.exists() else {}
report={'schema':1,'expected':expected,'actual':actual,'missingByCount':{k:max(0,v-actual[k]) for k,v in expected.items()},'gaps':gaps,'authLicenseTouched':False,'runtimeVerified':False}
if quality:
    report['qualityGate']=quality.get('qualityGate','unknown')
    report['qualityGrades']={row['category']:row['grade'] for row in quality.get('categories',[])}
(ROOT/'art/production/visual-gap-audit.json').write_text(json.dumps(report,indent=2,ensure_ascii=False),encoding='utf-8')
print(json.dumps(report,ensure_ascii=False))
