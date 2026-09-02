"""Native Blender material integration preview, NOT a Unity runtime screenshot."""
import json
from pathlib import Path
import bpy
from mathutils import Vector

HERE = Path(__file__).resolve().parent
PROD = HERE.parent
bpy.ops.wm.open_mainfile(filepath=str(PROD/'tier01-v1/output/source/tier01.blend'))
scene=bpy.context.scene
placements={'Headquarters':(0,0), 'Farm':(-4,2), 'Barracks':(3.8,2.6), 'Warehouse':(3.5,-2.3)}
for collection in bpy.data.collections:
    if collection.name in placements:
        collection.hide_render=collection.hide_viewport=False
        x,y=placements[collection.name]
        for obj in collection.objects: obj.location+=Vector((x,y,0))
    elif any(obj.type=='MESH' for obj in collection.objects):
        collection.hide_render=True

def floor(name, center, size, texture, tiles):
    bpy.ops.mesh.primitive_plane_add(size=2,location=center)
    plane=bpy.context.object;plane.name=name;plane.scale=(size[0]/2,size[1]/2,1)
    # Link directly to scene so no hidden building collection can mask terrain.
    for c in list(plane.users_collection): c.objects.unlink(plane)
    scene.collection.objects.link(plane)
    mat=bpy.data.materials.new(name);mat.use_nodes=True
    nodes=mat.node_tree.nodes;links=mat.node_tree.links
    uv=nodes.new('ShaderNodeTexCoord');mult=nodes.new('ShaderNodeVectorMath');mult.operation='MULTIPLY'
    mult.inputs[1].default_value=(tiles,tiles,1);links.new(uv.outputs['UV'],mult.inputs[0])
    split=nodes.new('ShaderNodeSeparateXYZ');links.new(mult.outputs['Vector'],split.inputs[0])
    combine=nodes.new('ShaderNodeCombineXYZ')
    for axis in ('X','Y'):
        mirror=nodes.new('ShaderNodeMath');mirror.operation='PINGPONG';mirror.inputs[1].default_value=1
        links.new(split.outputs[axis],mirror.inputs[0]);links.new(mirror.outputs[0],combine.inputs[axis])
    tex=nodes.new('ShaderNodeTexImage');tex.image=bpy.data.images.load(str(HERE/'textures'/texture))
    links.new(combine.outputs[0],tex.inputs['Vector'])
    shader=nodes.get('Principled BSDF');links.new(tex.outputs['Color'],shader.inputs['Base Color'])
    shader.inputs['Roughness'].default_value=.91
    plane.data.materials.append(mat)
    return plane

floor('Ash wasteland',(0,0,-.08),(80,80),'AshEarth.png',8)
floor('Recovered concrete courtyard',(0,0,-.03),(16,12),'BaseConcrete.png',1.4)
floor('Service access',(0,-6.3,-.015),(3,10),'BrokenAsphalt.png',1.2)
camera=scene.camera
up=camera.matrix_world.to_3x3()@Vector((0,1,0))
forward=camera.matrix_world.to_3x3()@Vector((0,0,-1))
camera.location=up*.75-forward*38
camera.data.ortho_scale=19
scene.render.resolution_x=1536;scene.render.resolution_y=1152
scene.render.resolution_percentage=100
scene.cycles.samples=24
scene.render.use_freestyle=False
scene.render.film_transparent=False
scene.render.filepath=str(HERE/'environment-preview.png')
bpy.ops.wm.save_as_mainfile(filepath=str(HERE/'environment-preview.blend'))
bpy.ops.render.render(write_still=True)
(HERE/'preview-report.json').write_text(json.dumps({'renderer':'Blender native scene','unityRuntimeVerified':False,'sameCameraOrientationAsBuildings':True,'textureAddressing':'mirrored','buildings':list(placements)},indent=2),encoding='utf-8')
print('ENVIRONMENT_PREVIEW_RENDERED',flush=True)
