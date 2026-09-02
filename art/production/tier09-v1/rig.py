import bpy
from mathutils import Vector, Matrix

def make_camera(scene, cfg):
    r=Vector((cfg['cameraRight'][0], cfg['cameraRight'][2], cfg['cameraRight'][1]))
    u=Vector((cfg['cameraUp'][0], cfg['cameraUp'][2], cfg['cameraUp'][1]))
    f=Vector((cfg['cameraForward'][0], cfg['cameraForward'][2], cfg['cameraForward'][1]))
    data=bpy.data.cameras.new('Shared_Ortho_30_minus45')
    camera=bpy.data.objects.new(data.name,data); scene.collection.objects.link(camera)
    rotation=Matrix((r,u,-f)).transposed().to_4x4()
    rotation.translation=u*cfg['cameraCenterOffsetAlongUp']-f*30
    camera.matrix_world=rotation
    data.type='ORTHO'; data.ortho_scale=2*cfg['orthographicSize']
    data.clip_start=.01; data.clip_end=200
    scene.camera=camera
    scene.render.resolution_x,scene.render.resolution_y=cfg['framePixels']
    scene.render.resolution_percentage=100
    scene.render.pixel_aspect_x=scene.render.pixel_aspect_y=1
    return camera

def lighting(scene):
    world=bpy.data.worlds.new('Overcast'); world.use_nodes=True
    world.node_tree.nodes['Background'].inputs['Color'].default_value=(.22,.28,.35,1)
    world.node_tree.nodes['Background'].inputs['Strength'].default_value=.5
    scene.world=world
    for name,loc,power,color,size in [
        ('Key',(-4,-6,8),1000,(.82,.9,1),7),
        ('WarmFill',(5,-2,4),550,(1,.81,.59),6),
        ('Rim',(2,5,6),800,(.67,.79,1),5)]:
        data=bpy.data.lights.new(name,'AREA'); data.energy=power; data.color=color; data.shape='DISK'; data.size=size
        obj=bpy.data.objects.new(name,data); scene.collection.objects.link(obj); obj.location=loc
        obj.rotation_euler=(-obj.location).to_track_quat('-Z','Y').to_euler()
    scene.render.engine='CYCLES'
    scene.cycles.samples=32; scene.cycles.use_denoising=True
    scene.render.threads_mode='FIXED'; scene.render.threads=6
    scene.render.film_transparent=True
    scene.render.image_settings.file_format='PNG'; scene.render.image_settings.color_mode='RGBA'
    scene.view_settings.view_transform='AgX'
    try:
        scene.view_settings.look='AgX - Medium High Contrast'
    except (TypeError, ValueError):
        pass
    # A restrained ink edge keeps the low-poly forms legible at the in-game
    # sprite size.  It is rendered by Blender from geometry, never painted
    # into the PNG, so the same source remains editable for later tiers.
    scene.render.use_freestyle=True
    fs=scene.view_layers[0].freestyle_settings
    lineset=fs.linesets[0]
    style=lineset.linestyle
    style.color=(.018,.028,.032)
    style.thickness=1.05
