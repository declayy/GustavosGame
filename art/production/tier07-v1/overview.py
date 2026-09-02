"""Common 3D lineup scene. Wider framing than individual sprite exports."""
import json
import math
from pathlib import Path
import bpy
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view

OUT=Path(__file__).resolve().parent/'output'
report=json.loads((OUT/'report.json').read_text(encoding='utf-8'))
bpy.ops.wm.open_mainfile(filepath=str(OUT/'source'/'tier07.blend'))
scene=bpy.context.scene
camera=scene.camera
right=Vector((1/math.sqrt(2),1/math.sqrt(2),0))
ground_up=Vector((-1/math.sqrt(2),1/math.sqrt(2),0))
up=camera.matrix_world.to_3x3() @ Vector((0,1,0))
forward=camera.matrix_world.to_3x3() @ Vector((0,0,-1))
camera.location=up*.3-forward*45
camera.data.ortho_scale=26
scene.render.resolution_x=scene.render.resolution_y=2048
scene.cycles.samples=32
scene.render.film_transparent=True
# One directional light makes the illumination independent of lineup position.
for obj in list(bpy.data.objects):
    if obj.type=='LIGHT': bpy.data.objects.remove(obj,do_unlink=True)
data=bpy.data.lights.new('Uniform daylight','SUN'); data.energy=2.0; data.angle=.28
light=bpy.data.objects.new(data.name,data); scene.collection.objects.link(light)
light.rotation_euler=(.40,-.55,-.40)
label_material=bpy.data.materials.new('Lineup labels'); label_material.use_nodes=True
p=label_material.node_tree.nodes.get('Principled BSDF')
p.inputs['Base Color'].default_value=(.60,.69,.70,1)
p.inputs['Emission Color'].default_value=(.60,.69,.70,1)
p.inputs['Emission Strength'].default_value=.7
placements=[]
for i,asset in enumerate(report['assets']):
    row,col=divmod(i,4) if i<13 else (4,i-13)
    offset=right*((col-1.5)*5.8)+ground_up*((2-row)*8)
    collection=bpy.data.collections[asset['type']]
    collection.hide_viewport=collection.hide_render=False
    for obj in collection.objects: obj.location+=offset
    data=bpy.data.curves.new(asset['name'],'FONT')
    data.body=asset['name']; data.align_x='CENTER'; data.size=.23
    obj=bpy.data.objects.new(asset['type']+'_label',data)
    scene.collection.objects.link(obj); obj.location=offset-up*1.85
    obj.rotation_euler=camera.rotation_euler
    data.materials.append(label_material)
    placements.append({'type':asset['type'],'offsetBlender':list(offset)})
bpy.context.view_layer.update()
# Check evaluated corners of every model in the actual overview camera.
depsgraph=bpy.context.evaluated_depsgraph_get()
for asset in report['assets']:
    for obj in bpy.data.collections[asset['type']].objects:
        if obj.type!='MESH': continue
        evaluated=obj.evaluated_get(depsgraph)
        for corner in evaluated.bound_box:
            q=world_to_camera_view(scene,camera,evaluated.matrix_world @ Vector(corner))
            assert .015<q.x<.985 and .015<q.y<.985, (asset['type'],obj.name,list(q))
scene.render.filepath=str(OUT/'overview.png')
bpy.ops.wm.save_as_mainfile(filepath=str(OUT/'source'/'tier07-lineup.blend'))
bpy.ops.render.render(write_still=True)
(OUT/'overview-layout.json').write_text(json.dumps({'orthoScale':26,'framePixels':[2048,2048],
 'sameOrientationAsSprites':True,'sameScaleBetweenAllModels':True,
 'differentFramingFromSpriteExports':True,'lighting':'uniform directional daylight',
 'placements':placements},indent=2,ensure_ascii=False),encoding='utf-8')
print('OVERVIEW_PASS 17 models, all evaluated bounds inside frame',flush=True)
