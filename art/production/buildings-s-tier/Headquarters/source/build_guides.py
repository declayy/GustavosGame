"""Native T1/T10 composition guides, not final art or deployable sprites."""
import hashlib
import json
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[4]
LEGACY = ROOT / 'art/production/tier04-v1'
sys.path.insert(0, str(LEGACY))
import bpy
import bmesh
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view
import kit
from rig import make_camera, lighting
from render import camera_error, bounds

OUT = HERE.parent / 'revisions/r001/guides'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def block(name, x, z, w, d, bottom, height, mat='body', cut=.14):
    ring = [(-w/2+cut,-d/2),(w/2-cut,-d/2),(w/2,-d/2+cut),
            (w/2,d/2-cut),(w/2-cut,d/2),(-w/2+cut,d/2),
            (-w/2,d/2-cut),(-w/2,-d/2+cut)]
    vertices = [(x+xx,y,z+zz) for y in (bottom,bottom+height) for xx,zz in ring]
    faces = [tuple(range(7,-1,-1)),tuple(range(8,16))]
    faces += [(i,(i+1)%8,(i+1)%8+8,i+8) for i in range(8)]
    return kit.mesh(name,vertices,faces,mat,.025)


def entrance(tier):
    # Same door width, height, position and stair pitch across both tiers.
    kit.box('Entrance recess',(0,.67,-1.39),(1.18,1.16,.20),'dark',.035)
    kit.box('Door',(0,.59,-1.51),(.82,.98,.06),'steel',.025)
    kit.box('Door seam',(0,.59,-1.55),(.018,.94,.015),'dark',.001)
    for i in range(3):
        kit.box('Stair step',(0,.035+i*.035,-1.83+i*.14),(1.12,.07+i*.07,.27),'body',.008)
    for x in (-.65,.65):
        block('Entrance shoulder',x,-1.45,.27,.68,.10,1.20 if tier==1 else 1.50,'armor',.06)
        kit.box('Entrance worklight',(x,.97,-1.80),(.09,.13,.055),'light',.009)
    block('Entrance roof',0,-1.37,1.58,.84,1.29 if tier==1 else 1.58,.19,'armor',.11)
    kit.box('Identity stripe',(-.83,.88,-1.45),(.16,.68,.035),'red',.005)


def glazing(name,x,z,w,d,bottom,height):
    block(name,x,z,w,d,bottom,height,'glass',.16)
    for xx in (-w*.30,0,w*.30):
        kit.box('Front mullion',(x+xx,bottom+height/2,z-d/2-.015),(.055,height+.04,.075),'armor',.008)


def build(tier):
    col = kit.begin('Headquarters_T'+str(tier))
    block('Footprint datum',0,0,3.88,3.88,0,.07,'foundation',.12)
    if tier == 1:
        block('Broad bunker core',0,.12,2.90,2.62,.07,1.33)
        for x in (-1.42,1.42):
            for z in (-.98,1.19):
                block('Structural buttress',x,z,.40,.42,.07,1.47,'armor',.08)
        block('Core roof',0,.12,3.08,2.80,1.40,.16,'armor',.16)
        block('Low command cabin',0,.27,1.95,1.73,1.56,.47)
        glazing('Recessed observation band',0,.27,1.97,1.75,1.74,.16)
        block('Command canopy',0,.27,2.13,1.91,2.03,.16,'armor',.16)
        kit.box('Protected vent group',(1.467,.92,.22),(.06,.30,.62),'dark',.01)
    else:
        block('Original core',0,.12,2.90,2.62,.07,2.11)
        for x in (-1.48,1.48):
            block('Side bastion',x,.16,.82,3.05,.07,2.90,'armor',.17)
            block('Bastion shoulder',x,.30,.88,2.67,2.97,.22,'body',.15)
            for z in (-.87,.90):
                block('Bastion reinforced pier',x,z,.94,.40,.07,2.45,'body',.07)
        block('Operations floor',0,.24,2.71,2.44,2.18,.69)
        glazing('Operations observation band',0,.24,2.73,2.46,2.45,.21)
        block('Operations eave',0,.24,2.95,2.65,2.87,.15,'armor')
        block('Armored bridge',0,.39,3.36,2.06,3.02,.60,'armor',.25)
        glazing('Bridge observation band',0,.39,3.38,2.08,3.24,.16)
        block('Bridge roof',0,.39,3.45,2.15,3.62,.16,'armor',.25)
        block('Upper situation room',0,.46,2.22,1.67,3.78,.82)
        glazing('Crown observation band',0,.46,2.24,1.69,4.12,.20)
        block('Situation room canopy',0,.46,2.34,1.80,4.60,.17,'armor',.17)
        for x in (-1.25,1.25):
            block('Heavy crown cheek',x,.48,.48,1.94,3.73,1.19,'armor',.17)
            block('Continuous outer mantle',x,.61,.49,2.02,2.73,.67,'body',.12)
        kit.box('Vent machinery',(1.91,1.36,.24),(.055,.58,1.02),'dark',.005)
        for z in (-.10,.24,.58):
            kit.box('Vent blade',(1.95,1.36,z),(.045,.49,.07),'steel',.006)
        kit.cyl('Communications base',(-.48,4.85,1.00),.22,.14,'armor')
        kit.cyl('Short communications mast',(-.48,5.00,1.00),.025,.30,'steel')
        kit.box('Directional communications',(-.48,5.02,1.00),(.36,.14,.12),'body',.012)
    entrance(tier)
    for obj in col.objects:
        if obj.type == 'MESH':
            bm = bmesh.new()
            bm.from_mesh(obj.data)
            bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
            bm.to_mesh(obj.data)
            bm.free()
    return col


def main():
    if OUT.exists():
        raise FileExistsError('Existing guide revision is immutable: '+str(OUT))
    OUT.mkdir(parents=True)
    active = ROOT / 'Codebereich/Client/Assets/Resources/Apocalypse/Buildings'
    baseline = {p.name:sha(p) for p in sorted(active.glob('Headquarters_t*.png*'))}
    (OUT.parent/'active-baseline.json').write_text(json.dumps(baseline,indent=2),encoding='utf-8')
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete(use_global=False)
    for name,color in {'body':(.40,.43,.43),'armor':(.16,.21,.23),'steel':(.25,.29,.30),
                       'dark':(.03,.045,.05),'glass':(.15,.26,.28),'light':(.95,.56,.20),
                       'red':(.28,.065,.045),'foundation':(.12,.15,.16)}.items():
        kit.material(name,color,noise=False,metal=.25 if name in ('armor','steel') else 0)
    cfg = json.loads((LEGACY/'projection.json').read_text(encoding='utf-8'))
    scene = bpy.context.scene
    camera = make_camera(scene,cfg)
    lighting(scene)
    scene.render.use_freestyle = False
    scene.cycles.samples = 32
    collections = {tier:build(tier) for tier in (1,10)}
    bpy.context.view_layer.update()
    error = camera_error(scene,camera)
    dependencies = [Path(__file__),LEGACY/'kit.py',LEGACY/'rig.py',LEGACY/'render.py',LEGACY/'projection.json']
    manifest = {'status':'native-composition-guides-not-final-art','runtimeInstalled':False,
                'camera':cfg,'maxProjectionErrorPixels':error,'blender':bpy.app.version_string,
                'dependencies':{str(p.relative_to(ROOT)):sha(p) for p in dependencies},'tiers':[]}
    for tier,col in collections.items():
        for other,collection in collections.items():
            collection.hide_render = collection.hide_viewport = other != tier
        bpy.context.view_layer.update()
        b = bounds(col)
        assert all(b['min'][axis]>=-2 and b['max'][axis]<=2 for axis in (0,2)), b
        assert b['min'][1]>=-.001, b
        for obj in col.objects:
            if obj.type != 'MESH':
                continue
            for corner in obj.bound_box:
                q = world_to_camera_view(scene,camera,obj.matrix_world @ Vector(corner))
                assert .02<q.x<.98 and .02<q.y<.98, (obj.name,tuple(q))
        blend = OUT/f'Headquarters_t{tier}_guide.blend'
        bpy.ops.wm.save_as_mainfile(filepath=str(blend))
        source_hash = sha(blend)
        png = OUT/f'Headquarters_t{tier}_guide.png'
        scene.render.filepath = str(png)
        bpy.ops.render.render(write_still=True)
        manifest['tiers'].append({'tier':tier,'boundsUnity':b,'source':blend.name,
                                  'sourceSha256':source_hash,'image':png.name,'imageSha256':sha(png)})
    (OUT/'manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
    print('HQ_GUIDES_PASS '+json.dumps({'tiers':[1,10],'maxProjectionErrorPixels':error}),flush=True)


if __name__ == '__main__':
    main()
