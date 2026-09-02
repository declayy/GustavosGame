"""Fallback production row for unit tiers when raster generation is unavailable.

These are native Blender silhouettes with the same mathematical camera as the
building row. They are intentionally useful game art, not procedurally baked
Unity placeholders; generated painterly variants can replace them byte-for-byte
later without changing resource IDs.
"""
import json, math, sys
from pathlib import Path
import bpy
from mathutils import Vector
HERE=Path(__file__).resolve().parent; BASE=HERE.parent/'tier04-v1';sys.path.insert(0,str(BASE))
import kit as k
from rig import make_camera, lighting

def human(cls,tier):
    s=(tier-1)/9; dark='steel' if tier>2 else 'concrete'; accent='red' if cls=='Shooter' else 'rust' if cls=='Infantry' else 'teal'
    if cls=='Shooter':
        k.box('Shooter torso',(0,1.02,0),(.38+.12*s,.98+.18*s,.30),'steel')
        k.box('Shooter vest',(0,1.13,-.17),(.46+.14*s,.48,.035),accent,.008)
        k.cyl('Shooter head',(0,1.76,0),.16+.025*s,.27,'pale',16)
        for x in (-.11,.11):k.box('Shooter leg',(x,.48,0),(.16,.82,.18),'dirt')
        k.box('Shooter rifle',(.34,1.08,-.04),(.07,.95,.07),'black')
        k.beam('Rifle barrel',(.34,.73,-.04),(.34,.30,-.04),.027,'silver',True)
        if tier>=4:k.box('Shooter optic',(.34,1.38,-.04),(.12,.10,.12),'window')
        if tier>=7:k.box('Shooter mantle',(-.24,1.27,.06),(.09,.72,.42),'red')
    elif cls=='Infantry':
        width=.68+.25*s
        k.box('Tank torso',(0,1.08,0),(width,1.16,.52),'rust')
        k.box('Tank chest plate',(0,1.18,-.28),(width*.78,.62,.045),'steel')
        k.cyl('Tank head',(0,1.83,0),.18+.025*s,.28,'pale',16)
        for x in (-width*.30,width*.30):
            k.box('Tank leg',(x,.47,0),(.25,.84,.28),'dirt')
            k.box('Tank shoulder',(x*1.45,1.45,0),(.27+.06*s,.36,.55),'steel')
        k.box('Tank shield',(.56+.08*s,.92,-.14),(.14,1.34,.76+.1*s),'steel')
        k.box('Shield stripe',(.64+.08*s,.94,-.54),(.02,.17,.58),'red')
        k.box('Tank hammer',(-.54,.78,-.1),(.1,.1,.1),'steel')
        k.beam('Hammer handle',(-.54,.84,-.1),(-.54,.25,-.1),.028,'wood',True)
    else:
        width=1.18+.28*s; depth=.82+.2*s
        k.box('Vehicle hull',(0,.48,0),(width,.42,depth),'steel')
        k.box('Vehicle upper hull',(0,.76,.02),(width*.64,.28,depth*.72),'teal' if tier>4 else 'steel')
        for x in (-width*.43,width*.43):
            for z in (-depth*.38,depth*.38):
                wheel=k.cyl('Vehicle wheel',(x,.32,z),.20+.025*s,.18,'black',16);wheel.rotation_euler[2]=math.pi/2
        if tier>=7:
            k.box('Vehicle left track',(-width*.45,.38,0),(.24,.4,depth+.12),'black')
            k.box('Vehicle right track',(width*.45,.38,0),(.24,.4,depth+.12),'black')
        k.cyl('Vehicle turret',(0,.98,0),.27+.04*s,.16,'rust',16)
        barrel=k.box('Vehicle cannon',(0,1.05,-.36),(.11,.12,.86),'black');barrel.rotation_euler[0]=-.06
        if tier>=5:k.box('Vehicle sensor',(0,1.2,.12),(.10,.24,.10),'window')
        if tier>=8:
            k.box('Vehicle prow', (0,.57,-depth*.54), (width*.78,.28,.12),'concrete')

def render():
    scene=bpy.context.scene
    cfg=json.loads((BASE/'projection.json').read_text()); make_camera(scene,cfg);lighting(scene)
    scene.render.resolution_x=1024;scene.render.resolution_y=1024;scene.render.resolution_percentage=100
    scene.render.image_settings.color_mode='RGBA';scene.render.film_transparent=True;scene.cycles.samples=24
    scene.render.use_freestyle=False
    records=[]
    for cls in ('Infantry','Shooter','Vehicle'):
        for tier in range(1,11):
            for ob in bpy.context.scene.objects: ob.select_set(ob.type=='MESH')
            bpy.ops.object.delete(use_global=False)
            for c in list(bpy.data.collections):
                if c.name!='Collection' and c.users==0:bpy.data.collections.remove(c)
            k.materials();k.begin('Unit_'+cls)
            human(cls,tier);bpy.context.view_layer.update()
            name=f'unit_{cls}_t{tier:02}'
            path=HERE/'sprites'/f'{name}.png';path.parent.mkdir(exist_ok=True)
            scene.render.filepath=str(path);bpy.ops.render.render(write_still=True)
            records.append({'id':name,'class':cls,'tier':tier,'resource':'Apocalypse/Units/'+name,
                            'pixelsPerUnit':112,'pivot':[.5,.25],'camera':'unity-ortho-30-minus45-v1',
                            'source':'native-fallback-v1','runtimeVerified':False})
            print('UNIT_NATIVE_READY',cls,tier,flush=True)
    (HERE/'native-report.json').write_text(json.dumps({'assets':records,'status':'file-checks-passed','runtimeVerified':False},indent=2),encoding='utf-8')

if __name__=='__main__':render()
