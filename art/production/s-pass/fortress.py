"""Editable fortress art: authored native geometry, shared camera, actual alpha.

Generated images are used as material color maps, never as a fake cutout.
No legacy tier source is overwritten and no candidate deploys itself.
"""
from __future__ import annotations
import argparse
import hashlib
import json
import math
import random
import sys
from pathlib import Path

import bpy
import bmesh
from mathutils import Matrix, Vector
from bpy_extras.object_utils import world_to_camera_view

HERE = Path(__file__).resolve().parent
PROD = HERE.parent
sys.path.insert(0, str(PROD / 'buildings-v2'))
from upgrade_and_render import k, camera_error
from rig import make_camera

RNG = random.Random(901)
MILESTONES = {
    1:'Kommandobunker', 2:'Gepanzerter Zugang', 3:'Einsatzzentrale',
    4:'Torhaus und Turmkabinen', 5:'Verstärkte Außenlinie',
    6:'HQ-Seitenbastionen', 7:'Energie- und Sensoranlage',
    8:'Schwere Kommandoschultern', 9:'Zitadellenkrone', 10:'Befehlsfestung',
}


def material(name, color, metal=0, rough=.8, texture=None):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    n, l = m.node_tree.nodes, m.node_tree.links
    p = n.get('Principled BSDF')
    p.inputs['Base Color'].default_value = (*color, 1)
    p.inputs['Metallic'].default_value = metal
    p.inputs['Roughness'].default_value = rough
    coords = n.new('ShaderNodeTexCoord')
    noise = n.new('ShaderNodeTexNoise')
    noise.inputs['Scale'].default_value = 8
    noise.inputs['Detail'].default_value = 5
    l.new(coords.outputs['Object'], noise.inputs['Vector'])
    bump = n.new('ShaderNodeBump')
    bump.inputs['Strength'].default_value = .26
    bump.inputs['Distance'].default_value = .018
    l.new(noise.outputs['Fac'], bump.inputs['Height'])
    l.new(bump.outputs['Normal'], p.inputs['Normal'])
    if texture:
        tex = n.new('ShaderNodeTexImage')
        tex.image = bpy.data.images.load(str(texture), check_existing=True)
        tex.projection = 'BOX'
        tex.projection_blend = .18
        tex.extension = 'MIRROR'
        l.new(coords.outputs['Generated'], tex.inputs['Vector'])
        # Long gravity streaks and contact dirt are material shading on native
        # geometry, so views remain coherent instead of baking a camera image.
        stretched=n.new('ShaderNodeVectorMath');stretched.operation='MULTIPLY'
        stretched.inputs[1].default_value=(5,5,.45)
        streak=n.new('ShaderNodeTexNoise');streak.inputs['Scale'].default_value=4
        streak.inputs['Detail'].default_value=3
        l.new(coords.outputs['Generated'],stretched.inputs[0])
        l.new(stretched.outputs[0],streak.inputs['Vector'])
        grime=n.new('ShaderNodeValToRGB')
        grime.color_ramp.elements[0].position=.25
        grime.color_ramp.elements[0].color=(.23,.21,.18,1)
        grime.color_ramp.elements[1].position=.73
        grime.color_ramp.elements[1].color=(1,1,1,1)
        l.new(streak.outputs['Fac'],grime.inputs[0])
        mix=n.new('ShaderNodeMixRGB');mix.blend_type='MULTIPLY';mix.inputs[0].default_value=.32
        l.new(tex.outputs['Color'],mix.inputs[1]);l.new(grime.outputs[0],mix.inputs[2])
        l.new(mix.outputs[0],p.inputs['Base Color'])
        l.new(tex.outputs['Color'], bump.inputs['Height'])
    else:
        ramp = n.new('ShaderNodeValToRGB')
        ramp.color_ramp.elements[0].color = (*(v*.6 for v in color), 1)
        ramp.color_ramp.elements[1].color = (*(v*1.25 for v in color), 1)
        l.new(noise.outputs['Fac'], ramp.inputs[0])
        l.new(ramp.outputs['Color'], p.inputs['Base Color'])
    k.M[name] = m
    return m


def materials():
    material('steel', (.035,.04,.039), .65, .68, HERE/'materials/WeatheredGraphiteSteel.png')
    material('concrete', (.21,.22,.20), 0, .92, HERE/'materials/AgedBunkerConcrete.png')
    material('ground', (.10,.095,.08), 0, .97, PROD/'environment-v2/textures/BrokenAsphalt.png')
    material('rust', (.14,.063,.024), .4, .9)
    material('edge', (.19,.20,.17), .62, .56)
    material('black', (.006,.010,.010), .5, .36)
    material('wood', (.11,.065,.025), 0, .86)
    material('canvas', (.18,.15,.087), 0, .92)
    material('red', (.17,.024,.010), 0, .88)
    material('mark', (.38,.32,.18), 0, .86)
    material('dirt', (.075,.060,.035), 0, .96)
    material('leaf', (.045,.070,.017), 0, .95)
    material('glass', (.027,.068,.067), .1, .19)
    p = k.M['glass'].node_tree.nodes.get('Principled BSDF')
    p.inputs['Transmission Weight'].default_value = .33
    m = material('lamp', (.62,.27,.06), 0, .35)
    p = m.node_tree.nodes.get('Principled BSDF')
    p.inputs['Emission Color'].default_value = (1,.43,.1,1)
    p.inputs['Emission Strength'].default_value = 2


def box(name, pos, size, mat='steel', bevel=.015):
    ob=k.box(name, pos, size, mat, bevel)
    if mat=='steel' and min(size)>.025:
        ob.data.materials.append(k.M['edge'])
        for modifier in ob.modifiers:
            if modifier.type=='BEVEL':
                modifier.material=1
                modifier.segments=3
    return ob


def frustum(name, x, z, y, width, depth, height, inset=.10, mat='concrete'):
    vertices = []
    for yy, w, d in ((y,width,depth),(y+height,width-2*inset,depth-2*inset)):
        vertices += [(x-w/2,yy,z-d/2),(x+w/2,yy,z-d/2),
                     (x+w/2,yy,z+d/2),(x-w/2,yy,z+d/2)]
    return k.mesh(name, vertices, [(0,3,2,1),(4,5,6,7),(0,1,5,4),
                                   (1,2,6,5),(2,3,7,6),(3,0,4,7)], mat, .012)


def sphere(name, pos, scale, mat='canvas'):
    data = bpy.data.meshes.new(name)
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=8, radius=1)
    bm.to_mesh(data)
    bm.free()
    ob = bpy.data.objects.new(name, data)
    k.COLLECTION.objects.link(ob)
    ob.location = k.xyz(pos)
    ob.scale = k.xyz(scale)
    data.materials.append(k.M[mat])
    for face in data.polygons:
        face.use_smooth = True
    return ob


def bolts(x, y, z, width, height):
    for dx in (-width/2,width/2):
        for dy in (-height/2,height/2):
            ob = k.cyl('Hex bolt',(x+dx,y+dy,z),.018,.012,'edge',6)
            ob.rotation_euler[0] = math.pi/2


def plate(x,y,z,width,height,mat='steel'):
    box('Inset backing',(x,y,z),(width+.04,height+.04,.028),'black',.003)
    box('Bolted armor',(x,y,z-.027),(width,height,.035),mat,.008)
    bolts(x,y,z-.052,width-.07,height-.07)


def side_plate(x,y,z,width,height,mat='steel',side=1):
    start=len(k.COLLECTION.objects)
    plate(0,y,0,width,height,mat)
    bpy.context.view_layer.update()
    transform=Matrix.Translation(Vector((x,z,0)))@Matrix.Rotation(side*math.pi/2,4,'Z')
    for ob in list(k.COLLECTION.objects)[start:]:ob.matrix_world=transform@ob.matrix_world


def lamp(x,y,z,w=.12):
    box('Lamp cage',(x,y,z),(w+.045,.075,.08),'black',.008)
    box('Amber worklight',(x,y,z-.05),(w,.03,.012),'lamp',.003)
    for dx in (-w*.3,w*.3):
        box('Lamp guard',(x+dx,y,z-.065),(.007,.052,.018),'steel',.001)


def banner(x,y,z,h=.55,w=.20):
    k.mesh('Torn oxblood standard',[(x-w/2,y+h/2,z),(x+w/2,y+h/2,z),
            (x+w/2,y-h/2+.05,z-.013),(x+w*.10,y-h/2+.10,z-.04),
            (x-w*.16,y-h/2-.06,z-.012),(x-w/2,y-h/2,z)],[(0,1,2,3,4,5)],'red')
    k.beam('Banner mounting rail',(x-w*.62,y+h/2,z),(x+w*.62,y+h/2,z),.016,'edge')
    # Simple faction mark made from native geometry, no illegible pseudo-text.
    k.beam('Signal mark left',(x-w*.23,y+.03,z-.015),(x,y+.16,z-.015),.014,'mark',True)
    k.beam('Signal mark right',(x,y+.16,z-.015),(x+w*.23,y+.03,z-.015),.014,'mark',True)
    k.beam('Signal mark stem',(x,y+.12,z-.015),(x,y-.12,z-.015),.014,'mark',True)


def rail(a,b,y):
    length=math.dist(a,b)
    n=max(1,math.ceil(length/.27))
    for i in range(n+1):
        x=a[0]+(b[0]-a[0])*i/n
        z=a[1]+(b[1]-a[1])*i/n
        k.beam('Safety rail upright',(x,y,z),(x,y+.20,z),.012,'edge')
    for yy in (y+.075,y+.20):
        k.beam('Safety rail',(a[0],yy,a[1]),(b[0],yy,b[1]),.011,'steel')


def sandbags(x,z,y,count=4):
    for row in range(2):
        for i in range(count):
            xx=x+(i-(count-1)/2)*.14+(row*.035)
            sphere('Stitched sandbag',(xx,y+row*.07,z),(.09,.048,.065),'canvas')


def rooftop_unit(x,z,y,w=.3):
    box('Vent enclosure',(x,y+.09,z),(w,.18,w),'steel')
    k.cyl('Vent rim',(x,y+.19,z),w*.37,.035,'edge',24)
    k.cyl('Vent dark well',(x,y+.213,z),w*.32,.025,'black',24)
    for i in range(6):
        a=i*math.tau/6
        k.beam('Fan blade',(x,y+.23,z),(x+math.cos(a)*w*.25,y+.23,z+math.sin(a)*w*.25),.018,'edge',True)
    k.cyl('Fan hub',(x,y+.235,z),.033,.02,'rust',12)


def cable(a,b,sag=.15):
    for i in range(8):
        pts=[]
        for t in (i/8,(i+1)/8):
            pts.append((a[0]+(b[0]-a[0])*t,
                        a[1]+(b[1]-a[1])*t-sag*4*t*(1-t),
                        a[2]+(b[2]-a[2])*t))
        k.beam('Suspended service cable',*pts,.008,'black')


def headquarters(tier):
    k.begin('HQ')
    n=tier-1
    x,z=0,.12
    # Broad sloping bunker body. There are no repeated office floors.
    frustum('Command foundations',x,z,.08,2.18,1.82,.72,.09)
    frustum('Command core',x,z,.72,2.00,1.60,1.15,.11,'steel')
    box('Ground floor belt',(x,.72,z),(2.20,.10,1.88),'edge')
    top=2.07+min(n,3)*.12
    base_top=top
    frustum('Armored operations bridge',x,z,1.82,2.08,1.74,top-1.82,.08,'concrete')
    box('Bridge armored overhang',(x,top,z),(2.23,.11,1.85),'steel')
    # The broad black viewport is a distinctive visual anchor at small sizes.
    box('Command visor',(0,1.67,-.697),(1.60,.28,.055),'black')
    for xx in (-.64,-.32,0,.32,.64):
        box('Visor glazing',(xx,1.68,-.733),(.25,.16,.016),'glass',.002)
        lamp(xx,1.52,-.74,.15)
    box('Visor armor brow',(0,1.84,-.73),(1.88,.10,.20),'steel')
    box('Visor lower drip rim',(0,1.47,-.72),(1.72,.075,.15),'edge')
    for xx in (-.96,.96):
        frustum('Slanted structural buttress',xx,-.38,.08,.34,1.50,1.95,.065,'concrete')
        plate(xx,.87,-1.15,.24,1.03)
        k.beam('Buttress edge rib',(xx-.10,.26,-1.15),(xx-.07,1.88,-1.01),.024,'edge',True)
        # Stacked heavy armor courses have shadows and real depth.
        for yy in (.42,.79,1.15,1.52):
            box('Buttress armor course',(xx,yy,-1.16),(.30,.09,.10),'steel')
    # Gate and steps, balanced beneath the main command visor.
    box('Recessed HQ entrance',(0,.43,-.87),(.71,.72,.07),'black')
    for xx in (-.20,.20):
        plate(xx,.44,-.925,.35,.62)
    for xx in (-.47,.47):
        frustum('Entry shoulder',xx,-.92,.08,.18,.32,.82,.025)
        lamp(xx,.78,-1.105,.10)
    for i in range(5):
        box('Worn stair tread',(0,.085+i*.046,-1.37+i*.087),(.88,.075,.25),'concrete',.012)
        box('Stair nose',(0,.129+i*.046,-1.49+i*.087),(.86,.012,.022),'edge',.002)
    for xx in (-.45,.45):
        k.beam('Entry handrail',(xx,.23,-1.52),(xx,.57,-.98),.014,'steel')
    box('Entry canopy',(0,.96,-1.02),(1.03,.10,.41),'steel')
    for xx in (-.35,0,.35):
        box('Entry canopy brace',(xx,.92,-1.13),(.05,.12,.25),'rust')
    if tier>=2:
        # A broad lower silhouette change, visible even before the upper room.
        frustum('Command entrance armored brow',0,-1.01,1.01,1.73,.65,.25,.08,'steel')
        for xx in (-.72,.72):
            frustum('Entry shield shoulder',xx,-1.04,.09,.24,.49,.97,.04,'concrete')
            plate(xx,.56,-1.30,.18,.59)
        for xx in (-.52,0,.52):lamp(xx,1.09,-1.35,.23)
    # Roof service access: concrete ribs, metal deck, panels and ladder.
    for i in range(7):
        box('Rooftop service tread',(-.73,base_top+.065,-.54+i*.18),(.29,.023,.15),'edge',.002)
    for yy in (.28,.44,.60,.76,.92,1.08,1.24,1.40,1.56,1.72,1.88):
        k.beam('Rear access ladder rung',(-.33,yy,1.02),(-.08,yy,1.02),.012,'rust')
    for xx in (-.35,-.06):
        k.beam('Rear access ladder rail',(xx,.16,1.02),(xx,base_top+.20,1.02),.014,'edge')
    for xx in (-.50,0,.50):
        box('Roof panel seam',(xx,base_top+.058,.10),(.012,.012,1.21),'rust',.001)
    for i in range(14):
        xx=-.82+i*.128
        box('Roof edge fastener',(xx,base_top+.073,-.74),(.025,.021,.028),'edge',.003)
    # Larger tiers change crown mass and side silhouette, not window count.
    if tier>=3:
        chamber_height=.34+max(0,tier-3)*.10
        frustum('Upper command chamber',0,.30,top+.05,1.50,1.02,chamber_height,.11,'steel')
        top+=chamber_height+.10
        frustum('Upper roof',0,.30,top-.015,1.64,1.18,.14,.065,'steel')
        box('Upper command blackout visor',(0,top-.23,-.25),(1.42,.28,.12),'black')
        for xx in (-.48,-.16,.16,.48):
            box('Upper command window',(xx,top-.22,-.324),(.25,.12,.018),'glass',.003)
            lamp(xx,top-.36,-.33,.13)
        for xx in (-.65,.65):
            box('Command level vertical frame',(xx,top-chamber_height*.47,-.30),(.09,chamber_height*.84,.14),'edge')
        for xx in (-.44,0,.44):
            plate(xx,base_top+.22,-.25,.34,.21,'rust' if xx==0 else 'steel')
        if tier>=5:
            for zz in (.0,.38,.75):
                side_plate(.72,top-.40,zz,.24,.49,'steel')
                side_plate(-.72,top-.40,zz,.24,.49,'steel',side=-1)
            for yy in (base_top+.17,base_top+.36):
                box('Command external armor belt',(0,yy,.30),(1.55,.08,1.08),'steel')
            banner(0,base_top+.48,-.40,.48,.29)
    if tier>=6:
        for xx in (-1.0,1.0):
            frustum('Command flank bastion',xx,.54,.08,.43,.64,top*.80,.06,'steel')
            for yy in (.80,1.45,2.10):
                plate(xx,yy,.18,.31,.44,'rust' if yy==1.45 else 'steel')
            box('Bastion cap',(xx,top*.80+.09,.54),(.58,.12,.79),'concrete')
            rooftop_unit(xx,.54,top*.80+.16,.27)
        # A wide projecting armored bridge supplies a strong endgame mass.
        box('Armored tactical bridge',(0,top-.50,-.42),(2.13,.26,.44),'steel')
        for xx in (-.84,-.42,0,.42,.84):
            lamp(xx,top-.48,-.66,.22)
    if tier>=8:
        for xx in (-1.02,1.02):
            frustum('Strategic command shoulder',xx,.32,base_top+.11,.63,1.32,.64,.08,'steel')
            box('Shoulder reinforced rim',(xx,base_top+.14,.32),(.72,.11,1.40),'edge')
            plate(xx,base_top+.43,-.40,.43,.32)
            lamp(xx,base_top+.42,-.46,.28)
            for zz in (-.03,.19,.41,.63):
                box('Shoulder cooling blade',(xx,base_top+.79,zz),(.42,.08,.09),'black')
    if tier>=9:
        frustum('Crown bridge',0,.28,top,1.29,.92,.48,.16,'steel')
        for xx in (-.42,-.14,.14,.42):
            box('Crown dark visor',(xx,top+.27,-.20),(.23,.18,.048),'black')
            box('Crown glazing',(xx,top+.28,-.231),(.19,.10,.012),'glass',.002)
        for zz in (.08,.36,.65):
            side_plate(.61,top+.27,zz,.22,.18)
            side_plate(-.61,top+.27,zz,.22,.18,side=-1)
        box('Crown rear thermal recess',(0,top+.26,.77),(1.04,.28,.06),'black')
        for xx in (-.42,-.21,0,.21,.42):
            box('Crown rear thermal fin',(xx,top+.27,.82),(.055,.25,.13),'edge')
        top+=.52
        frustum('Crown cap',0,.28,top-.02,1.54,1.16,.16,.09,'steel')
        banner(-.72,top-.16,-.30,.42,.20)
        banner(.72,top-.16,-.30,.42,.20)
    if tier>=10:
        # Twin vertical armored wings finish the silhouette without fantasy
        # spikes or repeating another office-like floor above the crown.
        for xx in (-.89,.89):
            frustum('Citadel crown wing',xx,.45,top-.33,.39,.91,.99,.095,'steel')
            box('Crown wing collar',(xx,top-.19,.45),(.46,.15,1.0),'edge')
            plate(xx,top+.17,-.045,.24,.43)
            lamp(xx,top+.48,-.035,.14)
            banner(xx,top-.58,-.08,.57,.22)
            for zz in (.29,.46,.63):
                box('Crown wing rear heat sink',(xx,top+.62,zz),(.19,.07,.055),'black')
    roof_z=.30 if tier>=3 else .12
    for xx in (-.48,.43): rooftop_unit(xx,roof_z+.05,top+.065,.27)
    for xx in (-.95,.95):
        box('Roof parapet',(xx,base_top+.17,0),(.075,.19,1.45),'steel')
    banner(.74,1.18,-1.20,1.00,.25)
    banner(-.74,.63,-1.17,.57,.20)
    for zz in (-.40,-.18,.04,.26,.48):
        box('Side ventilation inset',(1.151,1.30,zz),(.02,.32,.14),'black')
        for yy in (1.19,1.26,1.33,1.40):
            box('Side ventilation louvre',(1.18,yy,zz),(.07,.02,.14),'edge',.002)
    for zz in (-.50,.15,.66):
        side_plate(1.16,.76,zz,.33,.56,'steel' if zz!=.15 else 'rust')
    side_plate(1.08,1.70,.20,.62,.21)
    # The maintenance flank is intentionally different, but not a blank wall.
    for zz in (-.50,-.03,.45):
        side_plate(-1.15,.95,zz,.35,.66,'steel',side=-1)
    side_plate(-1.11,1.66,.02,.86,.26,'rust',side=-1)
    for zz in (-.53,.56):
        k.beam('Maintenance conduit',(-1.19,.28,zz),(-1.19,1.85,zz),.024,'edge')
        for yy in (.50,.95,1.40):
            box('Conduit saddle',(-1.20,yy,zz),(.05,.04,.08),'rust')
    for zz in (-.30,-.15,0,.15,.30):
        box('Maintenance cooling fin',(-1.20,1.24,zz),(.11,.24,.025),'edge',.002)
    # Rear transformer packs and a service canopy preserve utility identity
    # from the third view as well as the hero angle.
    for xx in (-.68,.61):
        box('Rear transformer cabinet',(xx,.61,1.03),(.30,.68,.20),'steel')
        for yy in (.42,.52,.62,.72,.82):
            box('Rear cabinet louvre',(xx,yy,1.14),(.24,.025,.04),'edge',.002)
    box('Rear service brow',(0,1.39,1.0),(1.58,.08,.34),'steel')
    if tier>=3:
        for xx in (-.48,0,.48):
            # Face outwards at the rear, not through the wall toward the front.
            start=len(k.COLLECTION.objects)
            plate(xx,base_top+.25,-.84,.34,.28)
            bpy.context.view_layer.update()
            rotation=Matrix.Rotation(math.pi,4,'Z')
            for ob in list(k.COLLECTION.objects)[start:]:ob.matrix_world=rotation@ob.matrix_world
    if tier>=2:
        frustum('Communications roof blister',.48,.59,top+.05,.44,.44,.25,.06,'steel')
        lamp(.48,top+.24,.35,.19)
    # Asymmetric radio equipment and exposed services.
    mast_y=top+.08
    for xx in (-.32,.32):
        k.beam('Radio mast foot',(xx,mast_y,roof_z+.40),(0,mast_y+.90,roof_z+.40),.018,'edge')
    k.beam('Radio mast centre',(0,mast_y,roof_z+.40),(0,mast_y+1.07,roof_z+.40),.02,'steel')
    for yy in (.2,.45,.7):
        k.beam('Radio mast rung',(-.22*(1-yy),mast_y+yy,roof_z+.4),(.22*(1-yy),mast_y+yy,roof_z+.4),.012,'edge')
    dish=k.cone('Communications dish',(.22,mast_y+.54,roof_z+.42),.18,.055,'edge',32,.04)
    dish.rotation_euler=(.85,.30,0)
    for zz in (-.40,.05,.50):
        box('Right wall duct',(1.13,.79,zz),(.075,.68,.17),'rust')
        for yy in (.5,.8,1.04): box('Duct clamp',(1.18,yy,zz),(.026,.027,.21),'edge')
    for xx in (-.4,0,.4): plate(xx,.98,.965,.28,.35)
    return top+1.16


def tower(x,z,tier):
    height=.99+(tier-1)*.027
    frustum('Tower plinth',x,z,.04,.53,.53,height,.065,'concrete')
    for xx in (-.19,.19):
        box('Tower metal brace',(x+xx,height*.55,z-.245),(.045,height*.91,.045),'steel')
    banner(x,height*.49,z-.278,.38,.16)
    box('Watch platform',(x,height+.07,z),(.67,.10,.67),'steel')
    if tier<4:
        for dx,dz in ((-.25,-.25),(.25,-.25),(-.25,.25),(.25,.25)):
            k.beam('Watch shelter post',(x+dx,height+.12,z+dz),(x+dx,height+.58,z+dz),.025,'wood',True)
        rail((x-.30,z-.30),(x+.30,z-.30),height+.14)
        rail((x+.30,z-.30),(x+.30,z+.30),height+.14)
        sandbags(x,z-.22,height+.21,3)
    else:
        frustum('Armored watch cabin',x,z,height+.12,.67,.67,.44,.045,'steel')
        for side in (-1,1):
            box('Watch cabin front visor',(x,height+.41,z+side*.32),(.48,.115,.025),'black')
            box('Watch cabin side visor',(x+side*.32,height+.41,z),(.025,.115,.48),'black')
        plate(x,height+.22,z-.36,.48,.13)
    if tier>=8:
        frustum('Heavy watchtower crown',x,z,height+.56,.82,.82,.23,.08,'steel')
        for side in (-1,1):
            frustum('Watchtower corner shield',x+side*.24,z-.31,.15,.17,.18,height+.13,.02,'steel')
        lamp(x,height+.68,z-.43,.31)
        rooftop_unit(x,z,height+.80,.22)
        return
    # Four sloped roof planes, with standing seams.
    k.mesh('Watch shelter hipped roof',[(x-.42,height+.58,z-.42),(x+.42,height+.58,z-.42),
           (x+.42,height+.58,z+.42),(x-.42,height+.58,z+.42),(x,height+.79,z)],
           [(0,1,4),(1,2,4),(2,3,4),(3,0,4)],'steel',.008)
    for d in (-1,1):
        k.beam('Roof hip seam',(x+d*.42,height+.59,z-.42),(x,height+.80,z),.008,'rust')
        k.beam('Roof hip seam',(x+d*.42,height+.59,z+.42),(x,height+.80,z),.008,'edge')
    for t in (-.28,-.14,0,.14,.28):
        yy=height+.79-abs(t)*.50
        k.beam('Watch roof standing seam',(x+t,height+.59,z-.41),(x+t,yy,z),.005,'rust')
        k.beam('Watch roof standing seam',(x+t,yy,z),(x+t,height+.59,z+.41),.005,'edge')
    lamp(x,height+.51,z-.29,.13)


def wall(a,b,tier):
    # Build in local coordinates then rotate the complete panel around vertical.
    start=len(k.COLLECTION.objects)
    length=math.dist(a,b)
    count=max(1,round(length/.55))
    h=.44+(tier-1)*.03
    width=length/count
    for i in range(count):
        x=-length/2+(i+.5)*width
        box('Perimeter concrete sill',(x,.15,0),(width+.02,.26,.18),'concrete')
        plate(x,.20+h/2,-.075,width-.026,h,'rust' if i%5==2 else 'steel')
        for xx in (-width*.40,width*.40):
            box('Perimeter panel reinforcement',(x+xx,.20+h/2,-.105),(.025,h+.045,.045),'edge',.003)
        k.beam('Perimeter cross brace',(x-width*.39,.24,-.13),(x+width*.39,h+.18,-.13),.012,'rust',True)
        for j in range(3):
            xx=x-width*.24+j*width*.24
            box('Wall corrugation',(xx,.20+h/2,-.102),(.008,h*.91,.008),'steel',.001)
    rail((-length/2,0),(length/2,0),h+.21)
    if tier>=5:
        for i in range(count):
            x=-length/2+(i+.5)*width
            frustum('Outer wall buttress',x,-.16,.03,.16,.30,h+.1,.02,'concrete')
    objects=list(k.COLLECTION.objects)[start:]
    angle=math.atan2(b[1]-a[1],b[0]-a[0])
    transform=Matrix.Translation(Vector(((a[0]+b[0])/2,(a[1]+b[1])/2,0)))@Matrix.Rotation(angle,4,'Z')
    bpy.context.view_layer.update()
    for ob in objects: ob.matrix_world=transform@ob.matrix_world


def gate(tier):
    z=-2.16
    h=.76+(tier-1)*.035
    for xx in (-.73,.73):
        frustum('Gate hydraulic housing',xx,z,.04,.24,.43,h+.20,.035,'concrete')
        banner(xx,h*.51,z-.24,.40,.16)
        lamp(xx,h+.17,z-.23,.16)
        k.cyl('Gate hydraulic ram',(xx+.09,h*.5,z-.24),.021,h*.68,'edge',12)
    box('Gate upper lintel',(0,h+.14,z),(1.74,.15,.38),'steel')
    for i in range(17):
        xx=(i-8)*.071
        box('Gate steel grille',(xx,h*.5,z-.075),(.021,h-.045,.05),'rust' if i%4==0 else 'edge',.003)
    for yy in (.15,h*.75): box('Gate crossmember',(0,yy,z-.12),(1.21,.06,.06),'steel')
    k.beam('Left gate diagonal',(-.58,.09,z-.16),(0,h-.02,z-.16),.024,'steel',True)
    k.beam('Right gate diagonal',(0,h-.02,z-.16),(.58,.09,z-.16),.024,'steel',True)
    # Painted industrial caution slashes modeled on a thin lintel panel.
    for i in range(10):
        xx=-.60+i*.135
        ob=box('Gate caution stripe',(xx,h+.16,z-.204),(.04,.075,.008),'mark',.001)
        ob.rotation_euler[1]=-.50
    box('Access control',(1.00,.50,z),(.14,.23,.19),'steel')
    lamp(1.0,.52,z-.11,.07)
    if tier>=4:
        frustum('Gatehouse command booth',0,z+.05,h+.23,1.24,.67,.40,.05,'steel')
        box('Gatehouse blackout visor',(0,h+.48,z-.30),(1.02,.14,.05),'black')
        for xx in (-.35,0,.35):
            box('Gatehouse window',(xx,h+.49,z-.334),(.25,.08,.012),'glass',.002)
        box('Gatehouse sloped roof',(0,h+.69,z+.04),(1.40,.11,.82),'steel')
        lamp(0,h+.32,z-.34,.32)
    if tier>=5:
        for xx in (-.77,.77):
            frustum('Gate angled armor cheek',xx,z-.13,.06,.42,.65,h+.25,.055,'steel')
            plate(xx,h*.55,z-.475,.26,h*.70)
            banner(xx,h*.58,z-.51,.45,.17)
        box('Gate solid lower shield',(0,.26,z-.20),(1.20,.38,.09),'steel')
    if tier>=8:
        for xx in (-.78,.78):
            frustum('Gatehouse shoulder tower',xx,z+.08,h+.26,.43,.64,.70,.05,'steel')
            lamp(xx,h+.75,z-.27,.21)


def greenhouse(x,z):
    box('Greenhouse concrete bed',(x,.10,z),(.77,.10,1.0),'concrete')
    steps=16
    verts=[]
    for zz in (-.47,.47):
        for i in range(steps+1):
            a=math.pi*i/steps
            verts.append((x+.35*math.cos(a),.16+.42*math.sin(a),z+zz))
    k.mesh('Greenhouse glazing',verts,[(i,i+1,steps+2+i,steps+1+i) for i in range(steps)],'glass')
    for zz in (-.47,-.24,0,.24,.47):
        for i in range(steps):
            a,b=math.pi*i/steps,math.pi*(i+1)/steps
            k.beam('Greenhouse arch',(x+.35*math.cos(a),.16+.425*math.sin(a),z+zz),
                   (x+.35*math.cos(b),.16+.425*math.sin(b),z+zz),.012,'edge')
    for zz in (-.3,0,.3):
        for xx in (-.16,.16):
            sphere('Hydroponic growth',(x+xx,.24,z+zz),(.11,.14,.13),'leaf')
    box('Irrigation trough',(x+.39,.18,z),(.07,.13,.93),'rust')


def shed(x,z,w=.86,d=.74,h=.52):
    box('Workshop wall',(x,.09+h/2,z),(w,h,d),'wood')
    for i in range(10):
        xx=x-w/2+(i+.5)*w/10
        box('Corrugated facade rib',(xx,.09+h/2,z-d/2-.014),(.020,h,.020),'rust',.003)
    box('Workshop door',(x-.15,.09+h*.40,z-d/2-.028),(.30,h*.77,.025),'black')
    lamp(x+w*.28,.09+h*.56,z-d/2-.039,.12)
    k.roof('Workshop roof',x,z,w+.18,d+.17,.09+h,.18,'steel')
    for xx in (-w*.46,w*.46):
        box('Workshop corner brace',(x+xx,.09+h/2,z-d/2-.024),(.043,h,.04),'edge')
    rooftop_unit(x+.17,z+.04,.09+h+.18,.17)


def supplies(x,z):
    box('Cargo pallet',(x,.10,z),(.34,.10,.26),'wood')
    for xx in (-.10,.10):
        plate(x+xx,.25,z-.15,.13,.17,'rust')
    box('Field supply box',(x,.25,z),(.33,.20,.26),'steel')
    for xx in (-.12,.12):box('Cargo strap',(x+xx,.25,z-.138),(.016,.21,.015),'edge')


def terrain():
    k.begin('Terrain and debris')
    # Irregular chipped border, no clean rectangular display plinth.
    points=[]
    for i in range(16):
        a=math.tau*i/16
        xx=math.copysign(abs(math.cos(a))**.5,math.cos(a))*2.98
        zz=math.copysign(abs(math.sin(a))**.5,math.sin(a))*2.44
        points.append((xx+RNG.uniform(-.04,.04),.025,zz+RNG.uniform(-.04,.04)))
    verts=[(0,.025,0)]+points
    k.mesh('Broken hardstanding',verts,[(0,i+1,(i+1)%16+1) for i in range(16)],'ground')
    for i in range(5):
        box('Entrance road slab',(0,.038,-1.25-i*.24),(1.05,.016,.23),'concrete',.005)
    for xx in (-1.05,1.05):
        for i in range(10):
            box('Drainage grate',(xx,.065,-1.40+i*.19),(.07,.015,.10),'black',.002)
    for i in range(78):
        side=i%4
        x=RNG.uniform(-2.9,2.9) if side<2 else (-2.9 if side==2 else 2.9)
        z=(-2.32 if side==0 else 2.32) if side<2 else RNG.uniform(-2.2,2.2)
        ob=box('Loose rubble',(x,.05,z),(RNG.uniform(.035,.11),RNG.uniform(.02,.065),RNG.uniform(.03,.10)),
               'concrete' if i%3 else 'rust',.006)
        ob.rotation_euler[2]=RNG.uniform(-1,1)
        if i%5==0:
            for j in range(3):
                k.beam('Dead weed',(x,.04,z),(x+RNG.uniform(-.06,.06),.13+RNG.random()*.10,z+RNG.uniform(-.05,.05)),.006,'wood')


def build(tier):
    RNG.seed(901)
    materials()
    terrain()
    highest=headquarters(tier)
    k.begin('Perimeter')
    for a,b in (((-2.66,-2.12),(-2.66,2.12)),((2.66,2.12),(2.66,-2.12)),
                ((-2.66,2.12),(2.66,2.12)),((-2.66,-2.12),(-.83,-2.12)),
                ((.83,-2.12),(2.66,-2.12))):
        wall(a,b,tier)
    for x in (-2.64,2.64):
        for z in (-2.1,2.1):tower(x,z,tier)
    gate(tier)
    k.begin('Support services')
    greenhouse(-1.69,-.31)
    shed(1.64,-.29)
    shed(-1.48,1.36,.77,.69,.42)
    shed(1.48,1.36,.76,.63,.48)
    for x,z in ((-2.00,-1.25),(2.0,-1.34),(-1.81,.76),(1.77,.69)):
        supplies(x,z)
    for x in (-1.40,1.42):
        sandbags(x,-1.80,.12,4)
    for x,z in ((-1.45,1.84),(1.44,1.84)):
        k.cyl('Utility fuel tank',(x,.42,z),.18,.66,'rust',24)
        for y in (.15,.68): k.cyl('Fuel tank hoop',(x,y,z),.19,.037,'edge',24)
        k.beam('Fuel outlet',(x,.2,z-.20),(x+.20,.2,z-.20),.024,'steel')
    cable((-2.60,1.4,2.05),(-.5,highest-.7,.7),.23)
    cable((.5,highest-.7,.7),(2.60,1.4,2.05),.23)
    if tier>=4:
        k.begin('Tier defense modules')
        for x in (-1.54,1.54):
            frustum('Defense annex',x,1.42,.1,.85,.72,.40+(tier-4)*.055,.06,'concrete')
            rooftop_unit(x,1.40,.58+(tier-4)*.055,.31)
    if tier>=7:
        k.begin('Energy and defense')
        for x in (-1.98,1.98):
            frustum('Shielded energy stack',x,1.36,.08,.41,.46,1.22,.035,'steel')
            for y in (.27,.51,.75,.99):
                box('Energy cooling collar',(x,y,1.36),(.49,.06,.53),'edge')
            k.cyl('Exhaust mouth',(x,1.35,1.36),.13,.09,'black',16)
            box('Energy service trunk',(x,.25,.99),(.24,.29,.41),'rust')
        for x in (-2.30,2.30):
            frustum('Perimeter armored pod',x,.90,.1,.50,.60,.63,.07,'steel')
            box('Sensor armored turntable',(x,.83,.90),(.55,.17,.60),'steel')
            k.beam('Sensor mast',(x,.90,.90),(x,1.33,.90),.04,'edge')
            box('Sector sensor panel',(x,1.28,.87),(.35,.19,.08),'black')
            lamp(x,1.28,.81,.25)
    bpy.context.view_layer.update()


def lighting(scene):
    world=bpy.data.worlds.new('Industrial overcast')
    world.use_nodes=True
    world.node_tree.nodes['Background'].inputs['Color'].default_value=(.31,.37,.44,1)
    world.node_tree.nodes['Background'].inputs['Strength'].default_value=.38
    scene.world=world
    for name,pos,power,color,size in (
        ('Soft northern key',(-4,-6,8),1100,(.83,.90,1),4.5),
        ('Warm return',(4,-2,4),230,(1,.77,.51),5),
        ('Steel rim',(1,5,6),700,(.76,.86,1),4)):
        d=bpy.data.lights.new(name,'AREA');d.energy=power;d.color=color;d.shape='DISK';d.size=size
        ob=bpy.data.objects.new(name,d);scene.collection.objects.link(ob);ob.location=pos
        ob.rotation_euler=(-ob.location).to_track_quat('-Z','Y').to_euler()
    scene.render.engine='CYCLES'
    scene.cycles.use_denoising=True
    scene.render.threads_mode='FIXED'
    scene.render.threads=8
    scene.render.film_transparent=True
    scene.render.image_settings.file_format='PNG'
    scene.render.image_settings.color_mode='RGBA'
    scene.view_settings.view_transform='AgX'
    scene.view_settings.look='AgX - Medium High Contrast'
    scene.view_settings.exposure=.30


def frame_bounds(scene):
    meshes=[o for o in scene.objects if o.type=='MESH']
    limits=[1,1,0,0]
    for ob in meshes:
        for p in ob.bound_box:
            q=world_to_camera_view(scene,scene.camera,ob.matrix_world@Vector(p))
            limits=[min(limits[0],q.x),min(limits[1],q.y),max(limits[2],q.x),max(limits[3],q.y)]
            if not (.002<q.x<.998 and .002<q.y<.998):
                raise AssertionError(('clipped',ob.name,tuple(q)))
    return limits


def validate(scene):
    limits=frame_bounds(scene)
    meshes=[o for o in scene.objects if o.type=='MESH']
    hq=set(bpy.data.collections['HQ'].objects)
    heights={group:max((ob.matrix_world@Vector(point)).z
                      for ob in meshes if (ob in hq)==is_hq
                      and not ob.name.startswith('Suspended service cable') for point in ob.bound_box)
             for group,is_hq in (('headquarters',True),('support',False))}
    assert heights['headquarters']>heights['support']*1.25,('HQ dominance lost',heights)
    # Projection helper reads the same immutable rig config as production.
    error=camera_error(scene,scene.camera)
    return {'meshObjects':len(meshes),'frameBounds':limits,'maxProjectionErrorPixels':error,
            'heightHierarchy':heights}


def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--tiers',type=int,nargs='+',default=[1])
    parser.add_argument('--variants',nargs='+',default=['front_gate'])
    parser.add_argument('--resolution',type=int,default=1024)
    parser.add_argument('--samples',type=int,default=48)
    args=parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    assert args.resolution in (1024,2048)
    assert all(v in ('front_gate','left_flank','rear_service') for v in args.variants)
    recipe_hash=hashlib.sha256(Path(__file__).read_bytes()).hexdigest()
    cfg=json.loads((PROD/'tier04-v1/projection.json').read_text())
    out=HERE/'native';out.mkdir(exist_ok=True)
    report_path=out/'report.json'
    records=json.loads(report_path.read_text())['assets'] if report_path.exists() else []
    for tier in args.tiers:
        assert 1<=tier<=10
        bpy.ops.wm.read_factory_settings(use_empty=True)
        scene=bpy.context.scene
        make_camera(scene,cfg)
        lighting(scene)
        scene.cycles.samples=args.samples
        build(tier)
        # Evaluate reference pixel-space before changing render resolution.
        evidence=validate(scene)
        scene.render.resolution_x=scene.render.resolution_y=args.resolution
        objects=[ob for ob in scene.objects if ob.type=='MESH']
        original={ob.name:ob.matrix_world.copy() for ob in objects}
        # Always save canonical geometry, also when exporting only side views.
        source=out/f'base_t{tier:02}.blend'
        bpy.ops.file.pack_all()
        bpy.ops.wm.save_as_mainfile(filepath=str(source),compress=True)
        source_hash=hashlib.sha256(source.read_bytes()).hexdigest()
        for variant in args.variants:
            degrees={'front_gate':0,'left_flank':90,'rear_service':180}[variant]
            rot=Matrix.Rotation(math.radians(degrees),4,'Z')
            for ob in objects:ob.matrix_world=rot@original[ob.name]
            bpy.context.view_layer.update()
            # Record this view's bounds, not the canonical view's bounds.
            bounds=frame_bounds(scene)
            asset=f'BaseExterior_{variant}_t{tier}'
            scene.render.filepath=str(out/(asset+'.png'))
            bpy.ops.render.render(write_still=True)
            records=[r for r in records if r['id']!=asset]
            records.append({'id':asset,'tier':tier,'variant':variant,'qualityStatus':'candidate-not-S-approved',
                            'pixelsPerUnit':112*args.resolution/1024,'pivot':[.5,.25],
                            'referenceCamera':'unity-ortho-30-minus45-v1','geometryYaw':degrees,
                            'runtimeVerified':False,**evidence,'frameBounds':bounds,
                            'sourceBlendSha256':source_hash,'recipeSha256':recipe_hash,
                            'pngSha256':hashlib.sha256(Path(scene.render.filepath).read_bytes()).hexdigest(),
                            'milestone':MILESTONES[tier]})
            report_path.write_text(json.dumps({'assets':records,'runtimeVerified':False},indent=2))
            print('FORTRESS_CANDIDATE_READY',asset,flush=True)


if __name__=='__main__': main()
