"""Render immutable native composition guides for the approved r002 HQ curve."""
from __future__ import annotations

import hashlib
import importlib.util
import json
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[4]
LEGACY = ROOT / 'art/production/tier04-v1'
R001_SOURCE = HERE / 'build_guides.py'
OUT = HERE.parent / 'revisions/r002/guides'
sys.path.insert(0, str(LEGACY))

import bpy
import bmesh
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view
import kit
from rig import make_camera, lighting
from render import camera_error, bounds

module_spec = importlib.util.spec_from_file_location('hq_r001_helpers', R001_SOURCE)
helper = importlib.util.module_from_spec(module_spec)
module_spec.loader.exec_module(helper)


def sha(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def block(name, x, z, w, d, bottom, height, mat='body', cut=.12):
    return helper.block(name, x, z, w, d, bottom, height, mat, min(cut, w/3, d/3))


def front_glass(name, x, z, w, d, bottom, height):
    helper.glazing(name, x, z, w, d, bottom, height)


def stairs_and_door(z_front: float, airlock: bool, tier: int):
    depth = .72 if airlock else .42
    shoulder_x = .60 if airlock else .50
    roof_w = 1.48 if airlock else 1.14
    roof_z = z_front + depth*.28
    roof_y = 1.33 if tier >= 3 else 1.02
    block('Entrance recess', 0, z_front, 1.03 if airlock else .88, depth, .07, roof_y-.10, 'dark', .07)
    kit.box('Human scale double door',(0,.54,z_front-depth/2-.035),(.78,.90,.055),'steel',.018)
    kit.box('Door center seam',(0,.54,z_front-depth/2-.068),(.018,.86,.012),'dark',.001)
    # The first tread must remain inside the shared 4x4 footprint even when
    # the permanent airlock becomes deeper from T2 onward.
    for i in range(3):
        kit.box('Entrance stair',(0,.025+i*.03,z_front-depth/2-.20+i*.10),(.98,.05+i*.06,.24),'body',.006)
    for x in (-shoulder_x, shoulder_x):
        block('Entrance brace',x,roof_z,.25,.58,.07,roof_y-.03,'armor',.055)
        kit.box('Warm entrance lamp',(x,.77,z_front-depth/2-.06),(.075,.115,.045),'light',.006)
    block('Entrance canopy',0,roof_z,roof_w,depth+.18,roof_y,.16,'armor',.09)
    kit.box('Single identity stripe',(-shoulder_x-.01,.66,z_front-depth/2-.09),(.12,.49,.025),'red',.003)


def core_beginner(tier: int):
    block('Improvised concrete cell',0,.10,1.72,1.47,.07,.83,'worn',.08)
    kit.box('Salvaged side repair',(.76,.52,.10),(.16,.62,1.03),'repair',.018)
    kit.box('Corrugated entrance plate',(-.52,.59,-.62),(.40,.55,.035),'repair',.006)
    block('Patched shelter roof',0,.10,1.88,1.61,.90,.12,'armor',.08)
    block('Small radio cabin',0,.19,1.10,.72,1.02,.27,'worn',.055)
    front_glass('Early observation slit',0,.19,1.11,.73,1.11,.10)
    block('Radio cabin cap',0,.19,1.24,.84,1.29,.10,'armor',.07)
    kit.cyl('Simple radio mast',(.24,1.48,.30),.018,.36,'steel',10)
    kit.box('External emergency power box',(.91,.38,.26),(.18,.48,.36),'repair',.012)
    kit.box('Future connection points',(-.91,.44,.24),(.035,.28,.52),'dark',.004)
    stairs_and_door(-.72, tier >= 2, tier)
    if tier >= 2:
        for x,z,w,d in ((0,-1.18,2.55,.10),(0,1.25,2.55,.10),(-1.23,.03,.10,2.35),(1.23,.03,.10,2.35)):
            kit.box('Planned foundation rail',(x,.075,z),(w,.10,d),'body',.01)
        block('Enclosed power niche',.89,.12,.30,.58,.07,.72,'armor',.05)


def permanent_core(tier: int):
    block('Permanent bunker core',0,.12,2.78,2.45,.07,1.30,'body',.13)
    kit.box('Visible early-shell repair',(0,.65,-1.118),(.76,.54,.035),'repair',.006)
    for x in (-1.37,1.37):
        for z in (-.87,1.04):
            block('Permanent structural buttress',x,z,.35,.39,.07,1.39,'armor',.065)
    block('Core roof',0,.12,2.94,2.61,1.37,.14,'armor',.13)
    block('Integrated radio cabin',0,.24,1.56,1.18,1.51,.43,'worn',.08)
    front_glass('Integrated observation slit',0,.24,1.57,1.19,1.68,.13)
    block('Radio cabin cap',0,.24,1.72,1.33,1.94,.13,'armor',.09)
    kit.cyl('Retained radio mast',(.38,2.19,.53),.018,.38,'steel',10)
    stairs_and_door(-1.26, True, tier)


def right_service_wing(height=1.12):
    block('Right service wing',1.48,.18,.74,2.02,.07,height,'body',.09)
    block('Right wing roof',1.48,.18,.82,2.12,.07+height,.12,'armor',.08)
    for z in (-.46,.08,.62):
        kit.box('Grouped air intake',(1.862,.65,z),(.035,.32,.32),'dark',.006)
        for y in (.55,.65,.75):
            kit.box('Intake blade',(1.89,y,z),(.025,.035,.25),'steel',.002)
    kit.box('Protected generator link',(1.60,.37,-.88),(.34,.50,.18),'repair',.012)


def left_comms_wing(height=1.23):
    block('Left communications wing',-1.48,.25,.74,1.82,.07,height,'worn',.09)
    block('Left wing roof',-1.48,.25,.82,1.92,.07+height,.12,'armor',.08)
    kit.cyl('Directional aerial base',(-1.49,.07+height+.18,.53),.14,.12,'armor',14)
    kit.beam('Short aerial support',(-1.49,.07+height+.24,.53),(-1.49,.07+height+.51,.53),.018,'steel')
    kit.box('Protected cable transition',(-1.12,.43,-.43),(.22,.34,.22),'dark',.009)


def operations_floor():
    block('Full operations floor',0,.28,2.48,2.02,1.51,.61,'body',.14)
    front_glass('Operations observation band',0,.28,2.50,2.04,1.72,.18)
    block('Operations armored roof',0,.28,2.66,2.19,2.12,.15,'armor',.15)
    for x in (-.82,.82):
        kit.box('Operations protected vent',(x,2.30,.66),(.28,.08,.32),'dark',.008)


def tall_bastions():
    for x,name in ((-1.51,'Communications bastion'),(1.51,'Service bastion')):
        block(name,x,.22,.78,2.66,.07,2.55,'armor',.15)
        block(name+' cap',x,.22,.86,2.76,2.62,.17,'body',.13)
        for z in (-.70,.78):
            block(name+' pier',x,z,.87,.38,.07,2.12,'body',.065)
    for z in (-.55,.06,.67):
        kit.box('Bastion air intake',(1.912,1.12,z),(.035,.52,.34),'dark',.006)
    kit.box('Armored comms cabinet',(-1.91,1.19,.12),(.035,.69,.56),'dark',.006)


def command_bridge():
    block('Transverse command bridge',0,.36,3.30,1.76,2.79,.49,'armor',.22)
    front_glass('Bridge observation band',0,.36,3.32,1.78,2.94,.17)
    block('Bridge armored roof',0,.36,3.43,1.90,3.28,.16,'armor',.22)
    for x in (-1.05,1.05):
        block('Bridge load transfer',x,.31,.28,1.82,2.42,.45,'body',.055)


def strategic_room():
    block('Strategic situation room',0,.43,2.05,1.42,3.44,.67,'body',.14)
    front_glass('Strategic observation slit',0,.43,2.07,1.44,3.68,.17)
    block('Strategic roof',0,.43,2.20,1.57,4.11,.16,'armor',.15)
    for x in (-1.73,1.73):
        block('Partial outer mantle',x,.43,.28,2.35,2.68,.68,'armor',.08)


def legendary_crown():
    for x in (-1.15,1.15):
        block('Massive crown cheek',x,.46,.45,1.77,3.54,1.27,'armor',.16)
        block('Deep endgame mantle',x*1.45,.46,.30,2.76,2.52,.98,'body',.08)
    block('Final situation heart',0,.43,1.78,1.30,3.96,.75,'worn',.13)
    front_glass('Final command slit',0,.43,1.80,1.32,4.22,.18)
    block('Final crown roof',0,.43,1.94,1.46,4.71,.15,'armor',.14)
    kit.cyl('Endgame communications base',(-.38,4.94,.74),.19,.14,'armor',16)
    kit.cyl('Endgame communications mast',(-.38,5.07,.74),.022,.30,'steel',10)
    kit.box('Directional communications head',(-.38,5.09,.74),(.31,.12,.10),'repair',.009)


def build(tier: int):
    collection = kit.begin(f'Headquarters_T{tier}')
    block('Shared footprint datum',0,0,3.88,3.88,0,.055,'foundation',.10)
    if tier <= 2:
        core_beginner(tier)
    else:
        permanent_core(tier)
        if tier >= 4:
            right_service_wing(1.12 if tier < 7 else 2.52)
        if tier >= 5:
            left_comms_wing(1.23 if tier < 7 else 2.52)
        if tier >= 6:
            operations_floor()
        if tier >= 7:
            tall_bastions()
        if tier >= 8:
            command_bridge()
        if tier >= 9:
            strategic_room()
        if tier >= 10:
            legendary_crown()
    for obj in collection.objects:
        if obj.type == 'MESH':
            bm = bmesh.new()
            bm.from_mesh(obj.data)
            bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
            bm.to_mesh(obj.data)
            bm.free()
    return collection


def main():
    if (OUT/'manifest.json').exists():
        raise FileExistsError('Completed r002 guide revision is immutable: '+str(OUT))
    # A render may stop on a geometric assertion. Without a final manifest
    # the same deterministic revision is safe to resume and overwrite.
    OUT.mkdir(parents=True,exist_ok=True)
    tier_spec = json.loads((HERE/'tier-spec-r002.json').read_text(encoding='utf-8'))
    active = ROOT/'Codebereich/Client/Assets/Resources/Apocalypse/Buildings'
    baseline = {p.name:sha(p) for p in sorted(active.glob('Headquarters_t*.png*'))}
    baseline_path = OUT.parent/'active-baseline.json'
    if baseline_path.exists():
        assert json.loads(baseline_path.read_text(encoding='utf-8')) == baseline
    else:
        baseline_path.write_text(json.dumps(baseline,indent=2),encoding='utf-8')
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete(use_global=False)
    for name,color in {'body':(.39,.42,.41),'worn':(.32,.34,.32),'armor':(.12,.17,.19),
                       'repair':(.25,.20,.15),'steel':(.23,.27,.28),'dark':(.025,.038,.043),
                       'glass':(.10,.23,.27),'light':(.95,.52,.16),'red':(.30,.055,.036),
                       'foundation':(.10,.13,.14)}.items():
        kit.material(name,color,noise=False,metal=.28 if name in ('armor','repair','steel') else 0)
    cfg = json.loads((LEGACY/'projection.json').read_text(encoding='utf-8'))
    scene = bpy.context.scene
    camera = make_camera(scene,cfg)
    lighting(scene)
    scene.render.use_freestyle = False
    scene.cycles.samples = 24
    collections = {tier:build(tier) for tier in range(1,11)}
    bpy.context.view_layer.update()
    error = camera_error(scene,camera)
    dependencies = [Path(__file__),HERE/'tier-spec-r002.json',R001_SOURCE,
                    LEGACY/'kit.py',LEGACY/'rig.py',LEGACY/'render.py',LEGACY/'projection.json']
    manifest = {'status':'native-r002-composition-guides-not-final-art','runtimeInstalled':False,
                'artApproved':False,'camera':cfg,'maxProjectionErrorPixels':error,
                'blender':bpy.app.version_string,
                'dependencies':{str(p.relative_to(ROOT)):sha(p) for p in dependencies},'tiers':[]}
    for tier,collection in collections.items():
        for other,other_collection in collections.items():
            other_collection.hide_render = other_collection.hide_viewport = other != tier
        bpy.context.view_layer.update()
        b = bounds(collection)
        assert all(b['min'][axis]>=-2 and b['max'][axis]<=2 for axis in (0,2)), (tier,b)
        assert b['min'][1]>=-.001, (tier,b)
        for obj in collection.objects:
            if obj.type != 'MESH':
                continue
            for corner in obj.bound_box:
                q = world_to_camera_view(scene,camera,obj.matrix_world @ Vector(corner))
                assert .015<q.x<.985 and .015<q.y<.985, (tier,obj.name,tuple(q))
        png = OUT/f'Headquarters_t{tier}_guide.png'
        scene.render.filepath = str(png)
        bpy.ops.render.render(write_still=True)
        spec_row = tier_spec['tiers'][tier-1]
        manifest['tiers'].append({'tier':tier,'phase':spec_row['phase'],'boundsUnity':b,
                                  'image':png.name,'imageSha256':sha(png)})
        print('R002_GUIDE '+str(tier),flush=True)
    for collection in collections.values():
        collection.hide_viewport = collection.hide_render = collection.name != 'Headquarters_T1'
    blend = OUT/'Headquarters_progression_r002.blend'
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))
    manifest['source'] = blend.name
    manifest['sourceSha256'] = sha(blend)
    (OUT/'manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
    print('HQ_R002_GUIDES_PASS '+json.dumps({'tiers':10,'maxProjectionErrorPixels':error}),flush=True)


if __name__ == '__main__':
    main()
