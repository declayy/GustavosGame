"""Thirty exact-camera compound renders built from the real building geometry."""
import argparse
import json
import math
import sys
from pathlib import Path
import bpy
from mathutils import Matrix, Vector
from bpy_extras.object_utils import world_to_camera_view

HERE=Path(__file__).resolve().parent
PROD=HERE.parent
sys.path.insert(0,str(PROD/'buildings-v2'))
from upgrade_and_render import k, camera_error


def source(tier):
    legacy_name=1 if tier==2 else tier  # T2's legacy export kept the T1 filename.
    return (PROD/f'tier{tier:02}-v1/output/source'/f'tier{legacy_name:02}.blend' if tier<=4
            else PROD/f'buildings-v2/tier{tier:02}/source'/f'tier{tier:02}.blend')


def terrain_material():
    mat=bpy.data.materials.new('Recovered concrete');mat.use_nodes=True
    tex=mat.node_tree.nodes.new('ShaderNodeTexImage')
    tex.image=bpy.data.images.load(str(PROD/'environment-v2/textures/BaseConcrete.png'))
    coords=mat.node_tree.nodes.new('ShaderNodeTexCoord')
    mat.node_tree.links.new(coords.outputs['Generated'],tex.inputs['Vector'])
    bsdf=mat.node_tree.nodes.get('Principled BSDF')
    mat.node_tree.links.new(tex.outputs['Color'],bsdf.inputs['Base Color'])
    bsdf.inputs['Roughness'].default_value=.91
    k.M['base_ground']=mat


def build(tier):
    # The compound is authored as a readable fortress, not a collection of
    # five tiny thumbnails.  HQ owns the centre silhouette; support buildings
    # form an asymmetric service ring and grow into the perimeter at later
    # tiers.  Camera and sprite scale stay fixed for every tier.
    placements={'Headquarters':(0,.55,.72),'Farm':(-1.75,-1.02,.47),
                'Warehouse':(1.58,-.98,.46),'House':(1.56,.95,.43),
                'Barracks':(-1.62,.96,.44)}
    if tier>=2:placements['ResearchLab']=(-.92,1.78,.37)
    if tier>=3:placements['Refinery']=(.92,1.78,.37)
    if tier>=4:
        placements['VehicleDepot']=(-2.22,.04,.32)
        placements['Hospital']=(2.18,.04,.32)
    visible=[]
    # Resolve saved hidden collections BEFORE reading their evaluated matrices.
    for collection in bpy.data.collections:
        if collection.name in placements:
            collection.hide_render=collection.hide_viewport=False
        elif any(ob.type=='MESH' for ob in collection.objects):
            collection.hide_render=collection.hide_viewport=True
    bpy.context.view_layer.update()
    for collection in bpy.data.collections:
        if collection.name in placements:
            collection.hide_render=collection.hide_viewport=False
            x,y,s=placements[collection.name]
            for ob in collection.objects:
                ob.matrix_world=Matrix.Translation(Vector((x,y,.085))) @ Matrix.Diagonal(Vector((s,s,s,1))) @ ob.matrix_world
                if ob.type=='MESH':visible.append(ob)
    k.begin('Compound architecture')
    terrain_material()
    k.box('Courtyard',(0,.035,0),(5.95,.07,4.95),'base_ground')
    h=.40+tier*.065
    wall_mat='wood' if tier<=2 else 'concrete'
    for x in (-2.7,2.7):
        k.box('Perimeter side',(x,h/2,0),(.17,h,4.25),wall_mat)
        if tier>=4:k.box('Perimeter armor',(x,h,0),(.3,.08,4.3),'steel')
    k.box('Perimeter rear',(0,h/2,2.18),(5.55,h,.17),wall_mat)
    for x in (-1.76,1.76):k.box('Perimeter front',(x,h/2,-2.18),(1.96,h,.17),wall_mat)
    for x in (-2.66,2.66):
        for z in (-2.12,2.12):
            th=h+.4+tier*.025
            # Tapered watchtowers and cap plates break up the old square-wall
            # silhouette and remain legible at world-map scale.
            k.cone('Guard tower',(x,th/2,z),.30+.018*tier,th,wall_mat,8,.23+.012*tier)
            k.box('Tower roof',(x,th+.10,z),(.70,.14,.70),'steel')
            k.cyl('Tower beacon',(x,th+.20,z),.065,.08,'window',12)
            k.window(x,th-.13,z-.25,w=.21,h=.1)
    # Deep gatehouse with a visible opening, ribs and hazard lights.
    k.box('Gatehouse lintel',(0,h+.20,-2.20),(2.18,.40,.48),'concrete')
    k.box('Security gate',(0,h*.5,-2.28),(1.55,h,.12),'steel')
    for x in (-.82,.82):
        k.box('Gate pier',(x,(h+.28)/2,-2.18),(.24,h+.28,.4),wall_mat)
        k.cyl('Gate lamp',(x,h+.32,-2.18),.07,.08,'window',12)
    for x in (-.47,0,.47):k.box('Gate armor rib',(x,h*.5,-2.27),(.06,h*.88,.025),'rust')
    if tier>=5:
        for x in (-2.7,2.7):
            for z in (-1.4,-.6,.2,1.0):k.box('Perimeter buttress',(x,h*.45,z),(.32,h*.9,.16),'steel')
        # Layered inner barricades and a command approach make high tiers read
        # as a fortified headquarters before the individual sprites are seen.
        k.box('HQ approach',(0,.075,-1.15),(1.05,.045,2.10),'asphalt')
        k.box('Inner wall left',(-2.18,(h+.18)/2,.88),(.13,h+.18,1.55),'steel')
        k.box('Inner wall right',(2.18,(h+.18)/2,.88),(.13,h+.18,1.55),'steel')
        for x in (-1.98,-1.32,1.32,1.98):
            k.box('Wall hazard plate',(x,h+.24,-2.32),(.34,.12,.035),'red')
            k.cyl('Wall lamp',(x,h+.37,-2.33),.045,.06,'window',12)
    # Small props provide scale, function and material rhythm around the
    # otherwise clean source buildings.
    for x,z in ((-2.15,-1.52),(2.12,-1.44),(-2.08,1.48),(2.05,1.46)):
        k.box('Supply pallet',(x,.11,z),(.34,.10,.24),'wood')
        k.box('Supply crate',(x,.23,z),(.22,.20,.18),'rust')
    for x,z in ((-1.02,-1.67),(1.02,-1.66)):
        k.cyl('Fuel drum',(x,.19,z),.10,.27,'rust',16)
        k.cyl('Fuel drum band',(x,.22,z),.108,.025,'steel',16)
    visible+=list(k.COLLECTION.objects)
    bpy.context.view_layer.update()
    return visible,placements


def main():
    parser=argparse.ArgumentParser();parser.add_argument('--tiers',nargs='+',type=int,default=list(range(1,11)))
    args=parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    (HERE/'sprites').mkdir(parents=True,exist_ok=True)
    (HERE/'source').mkdir(exist_ok=True)
    report_path=HERE/'report.json'
    records=json.loads(report_path.read_text(encoding='utf-8'))['assets'] if report_path.exists() else []
    records=[r for r in records if r['tier'] not in args.tiers]
    for tier in args.tiers:
        bpy.ops.wm.open_mainfile(filepath=str(source(tier)))
        k.M={name:mat for name,mat in bpy.data.materials.items()}
        scene=bpy.context.scene;scene.cycles.samples=24;scene.render.use_freestyle=False
        scene.render.film_transparent=True
        objects,placements=build(tier)
        original={ob.name:ob.matrix_world.copy() for ob in objects}
        for variant,degrees in (('front_gate',0),('left_flank',90),('rear_service',180)):
            rotation=Matrix.Rotation(math.radians(degrees),4,'Z')
            for ob in objects:ob.matrix_world=rotation@original[ob.name]
            bpy.context.view_layer.update()
            for ob in objects:
                if ob.type!='MESH':continue
                for p in ob.bound_box:
                    q=world_to_camera_view(scene,scene.camera,ob.matrix_world@Vector(p))
                    assert .002<q.x<.998 and .002<q.y<.998,(tier,variant,ob.name,q[:])
            error=camera_error(scene,scene.camera)
            name=f'BaseExterior_{variant}_t{tier}'
            scene.render.filepath=str(HERE/'sprites'/f'{name}.png')
            if degrees==0:bpy.ops.wm.save_as_mainfile(filepath=str(HERE/'source'/f'base_t{tier:02}.blend'),compress=True)
            bpy.ops.render.render(write_still=True)
            records.append(dict(id=name,tier=tier,variant=variant,geometryYaw=degrees,cameraUnchanged=True,
                                maxProjectionErrorPixels=error,pixelsPerUnit=112,pivot=[.5,.25],
                                buildings=list(placements),runtimeVerified=False))
            (HERE/'report.json').write_text(json.dumps({'assets':records,'runtimeVerified':False},indent=2),encoding='utf-8')
            print('BASE_READY',tier,variant,flush=True)
    print('BASE_SERIES_COMPLETE',flush=True)


if __name__=='__main__':main()
