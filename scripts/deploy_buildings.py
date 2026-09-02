"""Deploy exact-camera native building exports into isolated Resources."""
from pathlib import Path
import hashlib, json, shutil, uuid
from PIL import Image

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'Codebereich/Client/Assets/Resources/Apocalypse/Buildings'
SOURCES={1:ROOT/'art/production/tier01-v1/output',2:ROOT/'art/production/tier02-v1/output',3:ROOT/'art/production/tier03-v1/output',4:ROOT/'art/production/tier04-v1/output'}
for tier in range(5,11): SOURCES[tier]=ROOT/f'art/production/buildings-v2/tier{tier:02}'
records=[]
for tier,folder in SOURCES.items():
    files=sorted(folder.glob(f'*_t{tier}.png'))
    if len(files)!=17: raise SystemExit(f'tier {tier}: expected 17, found {len(files)} in {folder}')
    for src in files:
        with Image.open(src) as im:
            if im.mode!='RGBA' or im.getchannel('A').getextrema()[0]!=0: raise SystemExit(f'invalid alpha: {src}')
            dims=im.size
        dest=OUT/src.name; dest.parent.mkdir(parents=True,exist_ok=True); shutil.copy2(src,dest)
        guid=uuid.uuid5(uuid.NAMESPACE_URL,'gustavosgame:'+dest.relative_to(ROOT).as_posix()).hex
        Path(str(dest)+'.meta').write_text(f'''fileFormatVersion: 2\nguid: {guid}\nTextureImporter:\n  serializedVersion: 13\n  mipmaps:\n    enableMipMap: 0\n    sRGBTexture: 1\n  isReadable: 0\n  alphaIsTransparency: 1\n  textureType: 0\n  spriteMode: 0\n  pixelsPerUnit: 112\n  spritePivot: {{x: 0.5, y: 0.25}}\n  wrapMode: 1\n  filterMode: 1\n  npotScale: 0\n  maxTextureSize: 2048\n''',encoding='utf-8')
        records.append({'tier':tier,'id':src.stem,'resource':'Apocalypse/Buildings/'+src.stem,'sha256':hashlib.sha256(dest.read_bytes()).hexdigest(),'dimensions':dims,'runtimeVerified':False})
report={'schema':1,'expected':170,'present':len(records),'runtimeVerified':False,'status':'file-checks-passed','assets':records}
(ROOT/'art/production/buildings-v2/deploy-report.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k!='assets'}))
