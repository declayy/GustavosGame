"""Inspect S-pass candidates without editing any image or deploying them.

Technical gates are reproducible; visual acceptance is explicitly separate.
The HTML offers native, 256px and 128px viewing on light/dark/checker backdrops.
"""
from pathlib import Path
import hashlib
import html
import json

from visual_art import expected_assets, inspect_png, protected_changes

ROOT=Path(__file__).resolve().parents[1]
ART=ROOT/'art/production/s-pass'


def inspect_candidate(entry, path, blend, recipe):
    info=inspect_png(path,True)
    row={**entry,**info,'pivot':entry['pivot']}
    for field,file,error in (
        ('sourceBlendSha256',blend,'stale-native-source'),
        ('recipeSha256',recipe,'stale-render-recipe'),
        ('pngSha256',path,'changed-render-file')):
        expected=entry.get(field)
        if not expected:
            if 'missing-render-provenance' not in row['errors']:
                row['errors'].append('missing-render-provenance')
        elif not file.exists() or hashlib.sha256(file.read_bytes()).hexdigest()!=expected:
            row['errors'].append(error)
    if abs(entry['pixelsPerUnit']-112*info['width']/1024)>.00001:
        row['errors'].append('world-scale-mismatch')
    return row


def main():
    native_report=ART/'native/report.json'
    source=json.loads(native_report.read_text(encoding='utf-8')) if native_report.exists() else {'assets':[]}
    rows=[]
    for entry in sorted(source['assets'],key=lambda e:(e['tier'],e['geometryYaw'])):
        path=ART/'native'/(entry['id']+'.png')
        info=inspect_candidate(entry,path,ART/'native'/f"base_t{entry['tier']:02}.blend",ART/'fortress.py')
        row={**info,'path':path.relative_to(ROOT).as_posix(),
             'artApproval':'pending','deployment':'staged-only'}
        installed=ROOT/'Codebereich/Client/Assets/Resources/Apocalypse/Bases'/(entry['id']+'.png')
        if installed.exists() and hashlib.sha256(installed.read_bytes()).hexdigest()==row['sha256']:
            row['deployment']='installed-intermediate'
        # A portrait's grounding logic must not silently replace the baked
        # world-base pivot from the immutable orthographic rig.
        row['pivot']=entry['pivot']
        rows.append(row)
    rejected=[]
    for path in sorted(ART.glob('*concept*.png')):
        info=inspect_png(path,True)
        rejected.append({'path':path.relative_to(ROOT).as_posix(),**info,'use':'style-reference-only'})
    protected=protected_changes()
    provenance=[]
    for filename,prompt,origin in (
        ('materials/WeatheredGraphiteSteel.png','steel.prompt.txt','exec-adacb5da-2cda-4158-8ae0-bfa1e77aaec8.png'),
        ('materials/AgedBunkerConcrete.png','concrete.prompt.txt','exec-8ba50ae3-b215-4201-90e4-2df61a6f1da7.png'),
        ('base-t01-concept-r1.png','base-t01.prompt.txt','exec-d9f7cb78-df1c-4489-8de4-be14701d7933.png'),
        ('base-t01-concept-r2-rejected-alpha.png','base-t01-alpha.prompt.txt','exec-da101ed1-a86d-49c4-89b1-efaf19a8d372.png'),
        ('terrain/BaseConcrete.png','terrain/BaseConcrete.prompt.txt','exec-1d43a8b5-233f-450f-94ae-759328469dd5.png')):
        path=ART/filename
        provenance.append({'file':filename,'prompt':prompt,'generator':'built-in-imagegen',
                           'originalFilename':origin,'sha256':hashlib.sha256(path.read_bytes()).hexdigest()})
    terrain=[]
    terrain_path=ART/'terrain/BaseConcrete.png'
    if terrain_path.exists():
        terrain.append({'id':'BaseConcrete','path':terrain_path.relative_to(ROOT).as_posix(),
                        **inspect_png(terrain_path,False),'artApproval':'pending'})
    report={'schema':1,'targetQuality':'S','qualityApproved':0,
            'runtimeVerified':False,'protectedChanges':protected,'candidates':rows,
            'styleReferences':rejected,'allRequestedWorkComplete':False,
            'terrainCandidates':terrain,
            'provenance':provenance,'recipeSha256':hashlib.sha256((ART/'fortress.py').read_bytes()).hexdigest()}
    (ART/'review.json').write_text(json.dumps(report,indent=2,ensure_ascii=False),encoding='utf-8')
    by_id={row['id']:row for row in rows+terrain}
    work=[]
    for path,group,name,tier in expected_assets():
        candidate=by_id.get(name)
        work.append({'id':name,'group':group,'tier':tier,
                     'status':('installed-intermediate' if candidate.get('deployment')=='installed-intermediate' else 'candidate-in-review') if candidate else 'pending',
                     'sApproved':False,'currentSource':path.relative_to(ROOT).as_posix(),
                     'candidate':candidate['path'] if candidate else None})
    for path in sorted((ROOT/'Codebereich/Client/Assets/Resources/Apocalypse/Buildings').glob('*.png')):
        work.append({'id':path.stem,'group':'Buildings','tier':int(path.stem.rsplit('_t',1)[1]),
                     'status':'pending','sApproved':False,'currentSource':path.relative_to(ROOT).as_posix()})
    for path in sorted((ROOT/'art/production/payshop-cosmetics-v1/output').glob('Cosmetic_*.png')):
        work.append({'id':path.stem,'group':'Cosmetics','tier':0,'status':'replacement-required',
                     'sApproved':False,'currentSource':path.relative_to(ROOT).as_posix()})
    for name in ('Champion full-body variants','UI icons and panels','World props and effects'):
        work.append({'id':name,'group':'AdditionalVisuals','status':'inventory-and-upgrade-pending','sApproved':False})
    (ART/'work-items.json').write_text(json.dumps({'targetQuality':'S','allRequestedWorkComplete':False,
        'items':work},indent=2,ensure_ascii=False),encoding='utf-8')
    cards=[]
    for row in rows:
        name=html.escape(row['id'])
        img='native/'+name+'.png'
        old='../base-exterior-v2/sprites/'+name+'.png'
        state='Installierter Zwischenstand' if row['deployment']=='installed-intermediate' else 'Kandidat'
        cards.append(f'<section><header><h2>{name}</h2><span>{state} · nicht als S freigegeben</span></header>'
                     f'<div class="pair"><figure><img src="{old}"><figcaption>Bisheriger v2-Stand</figcaption></figure>'
                     f'<figure><img src="{img}"><figcaption>Neuer nativer Entwurf · {row["width"]} px</figcaption></figure></div>'
                     f'<p>Alpha: {"bestanden" if not row["errors"] else html.escape(str(row["errors"]))} · '
                     f'Projektionsfehler bei Referenzauflösung: {row["maxProjectionErrorPixels"]:.6f} px · '
                     f'PPU: {row["pixelsPerUnit"]:.0f} · Pivot: {row["pivot"]}</p></section>')
    context=''
    if (ART/'world-context-preview.png').exists():
        context='<section><h2>Prüfung auf Weltboden</h2><p>Blender-Vorschau, kein Unity-Screenshot. T1 links, T10 rechts.</p><figure><img style="width:100%" src="world-context-preview.png"></figure></section>'
    if (ART/'terrain/context-preview.png').exists():
        context+='<section><h2>Materialstudie: zurückeroberter Industriehof</h2><p>Neue BaseConcrete-Textur auf einer nativen Bodenfläche. Blender-Vorschau, kein Unity-Screenshot; kein Beleg für nahtlose Kachelung.</p><figure><img style="width:min(100%,900px)" src="terrain/context-preview.png"></figure></section>'
    progression='<section id="progression"><h2>Alle Bauphasen im selben Maßstab</h2><p>Die Größe der Bilder wird gemeinsam umgeschaltet; kein Tier wird einzeln eingepasst.</p><div class="progression">'
    for row in rows:
        if row['variant']!='front_gate':continue
        progression+=f'<figure><img src="native/{html.escape(row["id"])}.png"><figcaption>T{row["tier"]} · {html.escape(row.get("milestone", "Kandidat"))}</figcaption></figure>'
    progression+='</div></section>'
    page='''<!doctype html><html lang="de"><meta charset="utf-8"><meta name="viewport" content="width=device-width">
<title>Untergang · Qualitätsprüfung</title><style>
:root{color-scheme:dark;font-family:system-ui;background:#111717;color:#e8e5dc}body{margin:0;padding:32px}
h1{margin:0;font-size:32px;letter-spacing:-1px}p{color:#a6b0aa;max-width:940px;line-height:1.6}
.tools{position:sticky;top:0;background:#111717ee;padding:18px 0;display:flex;gap:12px;z-index:3}
button{padding:10px 16px;border:1px solid #586252;background:#212d29;color:#ece7dc;border-radius:5px;cursor:pointer}
section{border:1px solid #34413b;margin:24px 0;padding:20px;background:#18221e}header{display:flex;gap:24px;align-items:center;justify-content:space-between}
h2{font-size:17px}header span{color:#d6ad62;font-size:12px}.pair{display:grid;grid-template-columns:1fr 1fr;gap:12px}
figure{margin:0;overflow:auto;background:var(--back,#303c35);text-align:center}img{width:var(--width,100%);max-width:none;display:block;margin:auto}
figcaption{padding:12px;font-size:12px;background:#19221f}body.light{--back:#b4b2a9}body.checker figure{background-color:#424d47;background-image:conic-gradient(#748177 25%,transparent 0 50%,#748177 0 75%,transparent 0);background-size:32px 32px}
.progression{display:flex;flex-wrap:wrap;gap:12px}.progression figure{width:var(--width,256px)}.progression img{width:100%}.tools{flex-wrap:wrap}
@media(max-width:760px){.pair{grid-template-columns:1fr}body{padding:16px}header{display:block}}
</style><h1>Untergang / S-Qualitätsdurchlauf</h1>
<p>Direkter Vergleich der unveränderten PNG-Dateien. Installierte Zwischenstände sind an den Einzelkarten gekennzeichnet.
Keine technische Prüfung ersetzt die Stilabnahme oder den Unity-Laufzeittest.</p>
<div class="tools"><button onclick="document.body.style.setProperty('--width','100%')">Groß</button>
<button onclick="document.body.style.setProperty('--width','256px')">256 px</button>
<button onclick="document.body.style.setProperty('--width','128px')">128 px</button>
<button onclick="document.body.className=''">Dunkel</button><button onclick="document.body.className='light'">Hell</button>
<button onclick="document.body.className='checker'">Alpha</button></div>'''+progression+context+''.join(cards)
    page+='''<script>
const query=new URLSearchParams(location.search);
if(['128','256'].includes(query.get('size')))document.body.style.setProperty('--width',query.get('size')+'px');
if(query.get('gallery')==='1')document.querySelectorAll('section:not(#progression)').forEach(section=>section.hidden=true);
</script></html>'''
    (ART/'review.html').write_text(page,encoding='utf-8')
    print(json.dumps({'candidates':len(rows),'technicalRejected':[r['id'] for r in rows if r['errors']],
                      'qualityApproved':0,'protectedChanges':protected,'runtimeVerified':False}))
    return 1 if protected or any(r['errors'] for r in rows) else 0


if __name__=='__main__': raise SystemExit(main())
