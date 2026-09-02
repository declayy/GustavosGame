"""Offline Blender context preview, explicitly not a Unity screenshot."""
import argparse
import hashlib
import json
import sys
from pathlib import Path
import bpy
from mathutils import Matrix, Vector

HERE=Path(__file__).resolve().parent
sys.path.insert(0,str(HERE))
from fortress import lighting


def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--tiers',type=int,nargs='+',default=[1,10])
    parser.add_argument('--ground',type=Path,default=HERE.parent/'environment-v2/textures/AshEarth.png')
    parser.add_argument('--output',type=Path,default=HERE/'world-context-preview.png')
    args=parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    assert 1<=len(args.tiers)<=3
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene=bpy.context.scene
    lighting(scene)
    cfg=json.loads((HERE.parent/'tier04-v1/projection.json').read_text())
    r=Vector((cfg['cameraRight'][0],cfg['cameraRight'][2],cfg['cameraRight'][1]))
    u=Vector((cfg['cameraUp'][0],cfg['cameraUp'][2],cfg['cameraUp'][1]))
    f=Vector((cfg['cameraForward'][0],cfg['cameraForward'][2],cfg['cameraForward'][1]))
    for index,tier in enumerate(args.tiers):
        offset=(index-(len(args.tiers)-1)/2)*8.6
        with bpy.data.libraries.load(str(HERE/'native'/f'base_t{tier:02}.blend'),link=False) as (src,dst):
            dst.objects=list(src.objects)
        collection=bpy.data.collections.new(f'Base T{tier}')
        scene.collection.children.link(collection)
        for ob in dst.objects:
            if ob.type!='MESH':continue
            collection.objects.link(ob)
            ob.location+=r*offset
    bpy.ops.mesh.primitive_plane_add(size=60)
    floor=bpy.context.object
    floor.name='Ash world surface'
    floor.location.z=-.04
    material=bpy.data.materials.new('World ash material')
    material.use_nodes=True
    nodes=material.node_tree.nodes;links=material.node_tree.links
    image=nodes.new('ShaderNodeTexImage')
    image.image=bpy.data.images.load(str(args.ground))
    image.extension='MIRROR'
    coords=nodes.new('ShaderNodeTexCoord')
    scale=nodes.new('ShaderNodeVectorMath');scale.operation='SCALE';scale.inputs[3].default_value=.12
    links.new(coords.outputs['Object'],scale.inputs[0]);links.new(scale.outputs[0],image.inputs['Vector'])
    p=nodes.get('Principled BSDF');p.inputs['Roughness'].default_value=.98
    links.new(image.outputs['Color'],p.inputs['Base Color'])
    floor.data.materials.append(material)
    camera_data=bpy.data.cameras.new('Fixed angle world context')
    camera=bpy.data.objects.new(camera_data.name,camera_data)
    scene.collection.objects.link(camera)
    mat=Matrix((r,u,-f)).transposed().to_4x4()
    mat.translation=u*1.6-f*40
    camera.matrix_world=mat;camera_data.type='ORTHO';camera_data.ortho_scale=8.6*len(args.tiers)+2
    scene.camera=camera
    scene.render.resolution_x=max(1000,800*len(args.tiers));scene.render.resolution_y=1000
    scene.render.resolution_percentage=100;scene.cycles.samples=48
    scene.render.film_transparent=False
    scene.render.filepath=str(args.output)
    bpy.ops.render.render(write_still=True)
    args.output.with_suffix('.json').write_text(json.dumps({
        'renderer':'Blender Cycles','unityScreenshot':False,
        'tiers':args.tiers,'sameCameraBasisAsRuntime':True,
        'ground':str(args.ground),'groundSha256':hashlib.sha256(args.ground.read_bytes()).hexdigest(),
        'sourceBlends':{str(t):hashlib.sha256((HERE/'native'/f'base_t{t:02}.blend').read_bytes()).hexdigest() for t in args.tiers},
        'purpose':'ground contact, palette and world-context readability review',
        'runtimeVerified':False},indent=2))


if __name__=='__main__':main()
