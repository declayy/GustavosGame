"""Headless, reproducible tier-six production. Run with Blender --background."""
import argparse
import json
import math
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import bpy
import bmesh
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view
import kit
from buildings_t10 import RECIPES
from rig import make_camera, lighting

def camera_error(scene, camera):
    errors=[]
    for x,y,z in [(0,0,0),(1,0,0),(0,1,0),(0,0,1),(-2,0,-2),(2,0,2),(1,3,-1)]:
        q=world_to_camera_view(scene,camera,Vector((x,z,y)))
        actual=(q.x*1024,(1-q.y)*1024)
        expected=(512+112*(x+z)/math.sqrt(2),768+112*((x-z)/(2*math.sqrt(2))-y*math.sqrt(3)/2))
        errors.append(max(abs(a-b) for a,b in zip(actual,expected)))
    assert max(errors)<.001, errors
    return max(errors)

def bounds(collection):
    depsgraph=bpy.context.evaluated_depsgraph_get()
    points=[]
    for obj in collection.objects:
        if obj.type!='MESH': continue
        evaluated=obj.evaluated_get(depsgraph)
        for corner in evaluated.bound_box:
            p=evaluated.matrix_world @ Vector(corner)
            points.append((p.x,p.z,p.y))
    return {'min':[min(p[i] for p in points) for i in range(3)],
            'max':[max(p[i] for p in points) for i in range(3)]}

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--only',choices=list(RECIPES))
    parser.add_argument('--geometry-only',action='store_true')
    parser.add_argument('--output',type=Path,default=HERE/'output')
    args=parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    args.output.mkdir(parents=True,exist_ok=True)
    cfg=json.loads((HERE/'projection.json').read_text(encoding='utf-8'))
    manifest=json.loads((HERE/'source-manifest.json').read_text(encoding='utf-8'))
    profiles={a['type']:a for a in manifest['buildings']}
    wall={'Wall_straight':([2,.7],'Mauer: gerades Element'),
          'Wall_corner':([2,2],'Mauer: Ecke'),
          'Wall_gate':([6,1.1],'Mauer: Tor'),
          'Wall_tower':([1.3,1.3],'Mauer: Wachturm')}
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete(use_global=False)
    kit.materials()
    scene=bpy.context.scene
    camera=make_camera(scene,cfg)
    lighting(scene)
    collections={}
    assets=[]
    for name,recipe in RECIPES.items():
        collection=kit.begin(name)
        recipe()
        collections[name]=collection
        for obj in collection.objects:
            if obj.type=='MESH':
                bm=bmesh.new(); bm.from_mesh(obj.data)
                bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
                bm.to_mesh(obj.data); bm.free()
        bpy.context.view_layer.update()
        footprint,label=wall[name] if name in wall else (profiles[name]['footprint'],profiles[name]['name'])
        bound=bounds(collection)
        for axis,extent in [(0,footprint[0]),(2,footprint[1])]:
            assert bound['min'][axis]>=-extent/2-.035 and bound['max'][axis]<=extent/2+.035, (name,'outside footprint',bound,footprint)
        assets.append({'type':name,'name':label,'file':name+'_t10.png','footprint':footprint,
                       'boundsUnity':bound,'objects':len(collection.objects)})
        print('GEOMETRY_READY '+name+' '+str(len(collection.objects)),flush=True)
    error=camera_error(scene,camera)
    normal=[a for a in assets if not a['type'].startswith('Wall_')]
    hq=next(a for a in normal if a['type']=='Headquarters')
    assert all(hq['boundsUnity']['max'][1]>a['boundsUnity']['max'][1] for a in normal if a!=hq)
    assert all(math.prod(hq['footprint'])>math.prod(a['footprint']) for a in normal if a!=hq)
    for name,col in collections.items():
        col.hide_render=col.hide_viewport=name!='Headquarters'
    source=args.output/'source'; source.mkdir(exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(source/'tier10.blend'))
    report={'schemaVersion':1,'tier':10,'gameLevels':[28,30],'renderer':bpy.app.version_string,
            'camera':{**cfg,'maxProjectionErrorPixels':error},'assets':assets,
            'runtimeReady':False,'artApproved':False,'status':'first-3d-draft',
            'notes':['Shared orthographic camera and fixed 112 pixels/world-unit; no per-asset fit.',
                     'Wall module dimensions differ from the logical 1x1 runtime wall anchor.',
                     'Source blend opens with Headquarters visible; enable one other collection at a time.']}
    (args.output/'geometry-report.json').write_text(json.dumps(report,indent=2,ensure_ascii=False),encoding='utf-8')
    if args.geometry_only: return
    selected=[a for a in assets if args.only is None or a['type']==args.only]
    for asset in selected:
        for name,col in collections.items():
            col.hide_render=col.hide_viewport=name!=asset['type']
        bpy.context.view_layer.update()
        camera_error(scene,camera)
        scene.render.filepath=str(args.output/asset['file'])
        bpy.ops.render.render(write_still=True)
        print('RENDER_READY '+asset['type'],flush=True)
    report['assets']=selected
    report_name='report.json' if args.only is None else 'partial-report.json'
    (args.output/report_name).write_text(json.dumps(report,indent=2,ensure_ascii=False),encoding='utf-8')
    print('PRODUCTION_PASS '+str(len(selected))+' assets; max camera error '+str(error),flush=True)

if __name__=='__main__': main()
