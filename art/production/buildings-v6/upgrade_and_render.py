"""Structural T5-T10 pass from the reviewed T4 native geometry.

No raster editing, per-building autofit, or cumulative import of T5 recipes.
Unity coordinates are passed through the original kit; the exact camera stays.
"""
import argparse
import json
import math
import sys
from pathlib import Path
import bpy
import bmesh
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view

HERE = Path(__file__).resolve().parent
BASE = HERE.parent/'tier04-v1'
sys.path.insert(0, str(BASE))
import kit as k
from render import bounds, camera_error


def fast_box(name,pos,size,mat='concrete',b=.02):
    vertices=[(sx*size[0]/2,sy*size[1]/2,sz*size[2]/2)
              for sx,sy,sz in ((-1,-1,-1),(-1,-1,1),(-1,1,-1),(-1,1,1),
                              (1,-1,-1),(1,-1,1),(1,1,-1),(1,1,1))]
    ob=k.mesh(name,vertices,[(0,4,6,2),(1,3,7,5),(0,1,5,4),(2,6,7,3),(0,2,3,1),(4,5,7,6)],mat)
    ob.location=k.xyz(pos)
    return k.bevel(ob,min(b,min(size)/4))


def fast_cone(name,pos,radius,depth,mat='steel',vertices=16,tip=0):
    points=[(r*math.cos(i*2*math.pi/vertices),y,r*math.sin(i*2*math.pi/vertices))
            for y,r in ((-depth/2,radius),(depth/2,tip)) for i in range(vertices)]
    faces=[tuple(range(vertices-1,-1,-1)),tuple(range(vertices,2*vertices))]
    faces += [(i,(i+1)%vertices,(i+1)%vertices+vertices,i+vertices) for i in range(vertices)]
    ob=k.mesh(name,points,faces,mat);ob.location=k.xyz(pos)
    return k.bevel(ob,.008)


def fast_cyl(name,pos,radius,depth,mat='steel',vertices=20):
    return fast_cone(name,pos,radius,depth,mat,vertices,radius)


def fast_plant(x,z,y=.13,s=.08):
    data=bpy.data.meshes.new('Crop cluster')
    bm=bmesh.new();bmesh.ops.create_icosphere(bm,subdivisions=1,radius=1);bm.to_mesh(data);bm.free()
    for a in (0,1.8,3.7):
        ob=bpy.data.objects.new('Crop leaf',data);k.COLLECTION.objects.link(ob)
        ob.location=k.xyz((x+math.cos(a)*s*.25,y+s*.4,z+math.sin(a)*s*.25))
        ob.scale=(s*.65,s*.3,s);ob.rotation_euler=(.2,math.sin(a)*.5,a)
    data.materials.append(k.M['leaf'])


# Direct mesh construction avoids thousands of bpy.ops dependency-graph rebuilds.
k.box=fast_box;k.cyl=fast_cyl;k.cone=fast_cone;k.plant=fast_plant


def floors(name, start, count, width, depth, step, mat='concrete', x=0, z=.2):
    for index in range(count):
        y = start + index*step
        k.box(name+' structure', (x,y+step/2,z), (width,step,depth),mat)
        k.box(name+' rim', (x,y+step,z), (width+.08,.055,depth+.08),'steel')
        for dx in (-.3,0,.3):
            k.window(x+dx*width,y+step*.53,z-depth/2-.03,w=width*.18,h=step*.46,mat='coolwindow')
    return start+count*step


def add_upgrade(name, tier):
    n=tier-4
    k.COLLECTION=bpy.data.collections[name]
    if name=='Headquarters':
        top=floors('Command citadel',3.0,n,2.08,1.48,.30,'steel',z=.2)
        # Armoured side bastions and a broad command crown prevent an office-block silhouette.
        for x in (-1.55,1.55):
            h=2.35+n*.13
            k.box('Citadel side bastion',(x,h/2,.25),(.68,h,1.54),'concrete')
            k.box('Bastion armor cap',(x,h+.08,.25),(.81,.22,1.68),'steel')
            k.window(x,h-.25,-.55,w=.46,h=.12)
            k.box('Citadel red standard',(x,h-.86,-.55),(.28,.86,.035),'red')
            for y in (.7,1.3,1.9): k.box('Bastion armor course',(x,y,-.57),(.54,.13,.10),'steel')
        for x in (-1.10,1.10):
            k.box('Command buttress',(x,(top+2.2)/2,.26),(.27,top-2.2,1.62),'concrete')
            for i in range(n):
                k.box('Flank armor course',(x*1.1,3.12+i*.3,.26),(.08,.16,1.4),'steel')
        k.box('Crown lower rim',(0,top+.08,.2),(2.65,.18,1.95),'concrete')
        k.box('Armored command bridge',(0,top+.30,.2),(2.36,.34,1.73),'steel')
        for x in (-.72,-.24,.24,.72): k.window(x,top+.3,-.69,w=.32,h=.13,mat='window')
        k.box('Crown parapet',(0,top+.52,.2),(2.76,.16,2.03),'concrete')
        for x in (-1.16,1.16):
            k.box('Command crown corner',(x,top+.69,.82),(.34,.32,.45),'steel')
        k.beam('Command aerial',(.58,top+.6,.54),(.58,top+1.05,.54),.032,'silver')
        k.cyl('Command beacon',(.58,top+1.07,.54),.085,.08,'window')
        dish=k.cone('Command relay dish',(-.61,top+.79,.37),.32,.12,'silver',24,.07)
        dish.rotation_euler=(.45,.32,0)
        if tier>=8:
            # Endgame HQ must read as a hardened command citadel at a glance,
            # rather than a taller office block.  These large front plates,
            # asymmetric power stacks and the command crest survive map-scale
            # rendering where small windows do not.
            k.box('Citadel front shield',(0,2.35+n*.30,-.93),(1.82,.78,.10),'steel')
            k.box('Citadel shield inset',(0,2.38+n*.30,-.995),(1.18,.34,.025),'rust')
            for x in (-.72,.72):
                k.box('Citadel shield rib',(x,2.38+n*.30,-1.02),(.08,.55,.035),'silver')
            k.box('Command crest',(0,top+.82,-1.03),(.62,.34,.035),'red')
            k.box('Command crest bar',(0,top+.82,-1.055),(.38,.07,.018),'window')
            for x,hx in ((-1.78,top+.45),(1.78,top+.72)):
                k.box('Power stack',(x,hx/2,.63),(.28,hx,.34),'steel')
                for yy in (.48,1.08,1.68,2.28):
                    if yy<hx-.1: k.cyl('Power stack band',(x,yy,.63),.18,.055,'rust',16)
                k.cyl('Power stack light',(x,hx+.07,.63),.07,.08,'window',12)
    elif name=='Farm':
        # Agricultural profile: vertical crop beds, not generic office storeys.
        for x in (-.68,.68):
            height=1.3+n*.13
            k.box('Growhouse pillar',(x,height/2,.1),(.09,height,.12),'steel')
            for i in range(n+1):
                y=1.02+i*.13
                k.box('Hydroponic tray',(x,y,.1),(.42,.055,.8),'pale')
                for z in (-.12,.12,.36): k.plant(x,z,y+.04,.07)
        k.box('Nutrient roof',(0,1.39+n*.13,.1),(1.75,.08,1.08),'glass')
        if tier >= 7:
            k.box('Greenhouse service spine',(0,1.02+n*.13,-.47),(.32,.72,.16),'steel')
            for yy in (1.05,1.30,1.55):
                k.cyl('Irrigation manifold',(0,yy,-.59),.075,.30,'teal',12).rotation_euler[0]=math.pi/2
            k.cyl('Farm water tower',(.72,1.55+n*.12,.35),.16,.70+n*.10,'steel',16)
            k.cyl('Water tower cap',(.72,1.92+n*.12,.35),.19,.08,'silver',16)
            k.beam('Water pipe',(.58,1.45+n*.12,.35),(.20,1.45+n*.12,.35),.025,'rust')
    elif name=='Sawmill':
        h=1.97+n*.16
        for x in (-.83,.83): k.box('Kiln gantry',(x,h/2,.61),(.11,h,.11),'rust')
        k.beam('Log crane bridge',(-.83,h,.61),(.83,h,.61),.075,'steel',True)
        k.beam('Log crane hook',(.3,h,.61),(.3,h-.38,.61),.023,'silver')
        for i in range(n):
            for z in (.35,.6):
                obj=k.cyl('Seasoned timber',(-.52,.25+i*.16,z),.08,.62,'lightwood',12)
                obj.rotation_euler[1]=1.5707963
        if tier >= 7:
            k.cyl('Primary saw wheel',(0,1.05,-.66),.34,.06,'silver',24).rotation_euler[0]=math.pi/2
            k.cyl('Saw wheel hub',(0,1.05,-.70),.09,.08,'rust',16).rotation_euler[0]=math.pi/2
            for angle in range(0,360,45):
                a=math.radians(angle)
                k.beam('Saw tooth',(math.cos(a)*.12,1.05+math.sin(a)*.12,-.73),(math.cos(a)*.30,1.05+math.sin(a)*.30,-.73),.018,'steel')
            k.box('Mill feed table',(-.35,.42,-.60),(.82,.10,.40),'steel')
    elif name=='Warehouse':
        for i in range(n):
            x=-.63 if i%2==0 else .63
            y=1.73+(i//2)*.37
            k.box('Stacked cargo module',(x,y,.3),(.9,.34,.94),'rust' if i%2==0 else 'steel')
            for dx in (-.3,0,.3): k.box('Cargo corrugation',(x+dx,y,-.18),(.035,.3,.025),'silver')
        k.beam('Loading crane',(-1.12,1.85,-.82),(-1.12,2.05+n*.15,-.82),.06,'steel',True)
        k.beam('Loading jib',(-1.12,2.05+n*.15,-.82),(.3,2.05+n*.15,-.82),.06,'steel',True)
        if tier >= 7:
            k.box('Warehouse loading dock',(0,.50,-.72),(1.52,.16,.22),'steel')
            for x in (-.58,-.19,.19,.58): k.box('Dock bay light',(x,.63,-.85),(.18,.06,.025),'window')
        if tier >= 9:
            k.box('Warehouse beacon mast',(1.02,2.16+n*.15,.24),(.09,.52,.09),'silver')
            k.cyl('Warehouse beacon',(1.02,2.46+n*.15,.24),.065,.08,'window',12)
    elif name=='SteelMill':
        h=2.22+n*.2
        for x,r in ((-.4,.22),(.4,.15)):
            k.cyl('Blast furnace riser',(x,1.35+(h-1.35)/2,.35),r,h-1.35,'steel')
            for i in range(n+2): k.cyl('Furnace band',(x,1.44+i*.2,.35),r+.035,.06,'rust')
            k.cone('Hot chimney rim',(x,h+.06,.35),r+.04,.12,'silver',20,r*.8)
        k.box('Casting furnace glow',(0,.55,-.74),(.66,.2,.025),'window')
        if tier >= 7:
            k.box('Casting control bay',(0,1.05,-.73),(.84,.56,.12),'black')
            for x in (-.28,0,.28): k.box('Casting heat slot',(x,1.10,-.81),(.18,.09,.025),'window')
            k.beam('Molten feed rail',(-.85,.68,-.73),(.85,.68,-.73),.028,'rust',True)
        if tier >= 9:
            k.cone('Mill exhaust crown',(0,h+.20,.35),.32,.28,'rust',20,.20)
            k.cyl('Exhaust warning beacon',(0,h+.37,.35),.07,.08,'window',12)
    elif name=='Refinery':
        h=2.1+n*.2
        for x,z in ((-.58,.6),(.58,.6)):
            k.cyl('Fractionating column',(x,1.1+(h-1.1)/2,z),.18,h-1.1,'silver')
            for i in range(n+2): k.cyl('Refinery service ring',(x,1.25+i*.18,z),.24,.045,'rust')
        k.beam('Refinery bridge',(-.58,h-.15,.6),(.58,h-.15,.6),.065,'steel',True)
        if tier >= 7:
            for x in (-.68,.68):
                k.cyl('Refinery storage tank',(x,.66,.48),.20,.72,'steel',20)
                k.cyl('Storage tank lid',(x,1.05,.48),.23,.06,'silver',20)
            k.beam('Refinery transfer pipe',(-.68,.96,.48),(.68,.96,.48),.035,'rust')
            for x in (-.68,.68): k.cyl('Tank pressure lamp',(x,1.10,.48),.045,.05,'window',12)
        if tier >= 9:
            k.beam('Refinery flare mast',(0,h+.05,.48),(0,h+.65,.48),.025,'silver')
            k.cone('Refinery flare crown',(0,h+.72,.48),.14,.20,'rust',16,.04)
    elif name=='Barracks':
        top=floors('Garrison block',1.45,n,1.05,.84,.23,'steel',x=-.1,z=.5)
        k.box('Parade parapet',(-.1,top+.09,.04),(1.2,.18,.1),'concrete')
        k.banner(-.1,-.63,1.35,.64,.32)
        if tier >= 7:
            k.box('Barracks watch balcony',(.46,top-.30,-.50),(.48,.24,.12),'steel')
            k.beam('Barracks balcony rail',(.22,top-.14,-.58),(.70,top-.14,-.58),.014,'silver')
            for x in (.28,.46,.64): k.cyl('Barracks window light',(x,top-.05,-.62),.028,.025,'window',12).rotation_euler[0]=math.pi/2
        if tier >= 9:
            k.box('Barracks command block',(.38,top+.28,.12),(.48,.42,.55),'steel')
            k.box('Barracks command slit',(.38,top+.31,-.18),(.30,.10,.025),'window')
    elif name=='ShootingRange':
        top=floors('Ballistics control',1.72,n,.65,.65,.18,'steel',x=-.65,z=.65)
        k.box('Range targeting visor',(-.65,top+.09,.23),(.9,.16,.14),'teal')
        for i in range(min(n,4)):
            k.box('Ballistic lane plate',(-.2+i*.3,.47,.97),(.21,.56,.1),'concrete')
            target=k.cyl('Target disc',(-.2+i*.3,.59,.90),.085,.024,'red',20)
            target.rotation_euler[0]=1.5707963
        if tier >= 7:
            k.beam('Range target gantry',(-.12,1.10,.95),(.76,1.10,.95),.025,'steel',True)
            for x in (.02,.32,.62): k.cyl('Range target lamp',(x,1.18,.95),.035,.035,'window',12).rotation_euler[0]=math.pi/2
        if tier >= 9:
            k.box('Range command canopy',(-.65,top+.18,.23),(.88,.10,.76),'steel')
    elif name=='VehicleDepot':
        h=1.92+n*.15
        for x in (-1.06,1.06): k.box('Heavy repair crane',(x,h/2,-.74),(.14,h,.17),'rust')
        k.beam('Gantry crane',(-1.06,h,-.74),(1.06,h,-.74),.105,'steel',True)
        k.box('Hoist trolley',(0,h-.17,-.74),(.42,.25,.3),'teal')
        k.beam('Lift chain',(0,h-.3,-.74),(0,1.25,-.74),.024,'silver')
        floors('Workshop service tower',1.4,n,.62,.66,.17,'steel',x=.57,z=.65)
        if tier >= 7:
            k.box('Depot armored bay',(0,.72,-.87),(1.20,.48,.10),'black')
            for x in (-.40,0,.40): k.box('Depot bay light',(x,.86,-.94),(.22,.06,.025),'window')
        if tier >= 9:
            k.cyl('Depot fuel drum',(-.76,.55,.34),.19,.48,'rust',16)
            k.cyl('Depot drum lid',(-.76,.80,.34),.21,.05,'silver',16)
    elif name=='Hospital':
        top=floors('Medical wing',1.76,n,1.12,.88,.22,'pale',z=.2)
        k.box('Medical sign board',(0,top-.13,-.27),(.52,.38,.04),'teal')
        k.box('Medical cross vertical',(0,top-.13,-.3),(.075,.24,.025),'pale')
        k.box('Medical cross horizontal',(0,top-.13,-.3),(.24,.075,.025),'pale')
        if tier >= 7:
            k.box('Emergency awning',(0,.66,-.68),(1.32,.10,.34),'teal')
            for x in (-.42,0,.42): k.box('Emergency bay light',(x,.79,-.87),(.20,.07,.025),'window')
        if tier >= 9:
            k.box('Hospital rooftop helipad',(0,top+.18,.18),(1.05,.035,.70),'teal')
            k.box('Helipad cross',(0,top+.21,.18),(.11,.02,.46),'pale')
            k.box('Helipad cross bar',(0,top+.21,.18),(.46,.02,.11),'pale')
    elif name=='ResearchLab':
        h=2.08+n*.2
        k.cyl('Analysis chamber',(.15,(h+1.65)/2,.36),.43,h-1.65,'glass',24)
        for i in range(n+1): k.cyl('Reactor shield',(.15,1.8+i*.2,.36),.47,.07,'steel',24)
        k.cone('Observation dome',(.15,h+.16,.36),.5,.32,'glass',24,.06)
        k.beam('Sensor mast',(-.78,1.3,.65),(-.78,h+.2,.65),.035,'silver')
        if tier >= 7:
            k.box('Lab observation deck',(.15,1.72,-.40),(.98,.10,.72),'steel')
            for x in (-.18,.15,.48): k.cyl('Lab deck light',(x,1.80,-.78),.03,.03,'window',12).rotation_euler[0]=math.pi/2
        if tier >= 9:
            k.cyl('Lab signal dish',(-.78,h+.35,.65),.18,.06,'silver',20)
            k.beam('Lab signal arm',(-.78,h+.35,.65),(-.78,h+.68,.65),.018,'silver')
    elif name=='Embassy':
        top=floors('Council hall',1.98,n,1.13,.82,.18,'pale',z=.3)
        k.box('Council cornice',(0,top+.07,.3),(1.4,.14,1.03),'concrete')
        for x in (-.84,.84):
            k.beam('Alliance mast',(x,1.2,-.66),(x,top+.4,-.66),.025,'silver')
            k.banner(x,-.66,top+.12,.4,.25)
        if tier >= 7:
            k.box('Embassy portico',(0,.52,-.60),(1.20,.20,.34),'pale')
            for x in (-.42,0,.42): k.box('Portico column',(x,.72,-.74),(.09,.50,.09),'concrete')
        if tier >= 9:
            k.box('Embassy council crest',(0,top+.25,-.70),(.46,.20,.025),'red')
    elif name=='House':
        top=floors('Habitation',1.54,n,.77,.7,.145,'pale',x=-.1,z=.15)
        k.roof('Habitation roof',-.1,.15,.94,.85,top+.04,.21,'rust')
        k.box('Solar array',(.49,1.27,.55),(.48,.035,.58),'teal')
        if tier >= 7:
            k.box('House balcony',(-.10,top-.20,-.46),(.62,.12,.12),'wood')
            k.beam('House balcony rail',(-.42,top-.10,-.54),(.22,top-.10,-.54),.012,'silver')
        if tier >= 9:
            k.cyl('House rain tank',(.38,top+.28,.28),.16,.42,'steel',16)
            k.cyl('House tank cap',(.38,top+.50,.28),.18,.05,'silver',16)
    elif name=='Wall_straight':
        h=1.3+n*.1
        k.box('Wall armored course',(0,h/2,0),(1.94,h,.28),'concrete')
        # S-tier wall language: a readable defensive silhouette at map scale,
        # with alternating merlons, recessed armor plates and warm service
        # lights. The structural module stays within the original footprint.
        for index,x in enumerate((-.75,0,.75)):
            k.box('Wall steel buttress',(x,h*.45,-.2),(.16,h*.9,.18),'steel')
            k.box('Buttress cap',(x,h*.93,-.22),(.22,.16,.22),'silver')
            if index != 1 or tier >= 8:
                k.box('Wall recessed armor',(x,h*.58,-.305),(.30,.34,.035),'rust' if index==1 else 'steel')
                k.cyl('Wall service lamp',(x,h*.72,-.34),.035,.028,'window',12).rotation_euler[0]=math.pi/2
        k.box('Wall parapet',(0,h,0),(1.98,.16,.48),'steel')
        for index,x in enumerate((-.86,-.43,0,.43,.86)):
            top=h+.11+(0.035 if index%2 else 0)
            k.box('Wall merlon',(x,top,0),(.25,.22,.44),'concrete')
            if tier >= 7 and index in (1,3):
                k.box('Merlon armor face',(x,top,-.235),(.17,.12,.025),'silver')
        if tier >= 9:
            k.beam('Wall signal cable',(-.84,h+.27,-.34),(.84,h+.27,-.34),.012,'black')
            for x in (-.65,-.22,.22,.65):
                k.cyl('Wall cable insulator',(x,h+.27,-.34),.025,.035,'rust',10).rotation_euler[0]=math.pi/2
    elif name=='Wall_corner':
        h=1.3+n*.1
        for x,z,w,d in ((0,.72,1.94,.26),(.72,0,.26,1.94)):
            k.box('Corner armored course',(x,h/2,z),(w,h,d),'concrete')
            k.box('Corner parapet',(x,h,z),(w+.16 if w<d else w,.16,d+.16 if d<w else d),'steel')
        for x,z in ((-.72,.72),(.72,-.72)):
            k.box('Corner hinge bastion',(x,h*.52,z),(.28,h*.9,.28),'steel')
            k.box('Corner cap',(x,h+.12,z),(.42,.22,.42),'silver')
        for x,z in ((-.42,.72),(.72,-.42)):
            k.box('Corner armor plate',(x,h*.58,z),(.22,.34,.035),'rust')
        if tier >= 8:
            k.cyl('Corner beacon',(.72,h+.34,.72),.07,.12,'window',12)
    elif name=='Wall_gate':
        h=1.9+n*.14
        for x in (-2.15,2.15):
            k.box('Gate bastion',(x,h/2,0),(.67,h,.82),'concrete')
            k.window(x,h-.35,-.43,w=.38,h=.18)
        k.box('Gate command bridge',(0,h-.15,0),(4.25,.32,.55),'steel')
        for x in (-.8,0,.8): k.box('Gate identification light',(x,h-.16,-.3),(.31,.08,.04),'window')
        for x in (-2.15,2.15):
            for yy in (.48,1.0,1.52):
                if yy < h-.1: k.box('Gate armor course',(x,yy,-.47),(.52,.10,.06),'silver')
            k.box('Gate crown merlon',(x,h+.15,0),(.78,.26,.86),'steel')
        if tier >= 8:
            k.beam('Gate warning cable',(-2.25,h+.36,-.48),(2.25,h+.36,-.48),.014,'black')
            k.cyl('Gate beacon',(0,h+.42,-.48),.08,.10,'window',12).rotation_euler[0]=math.pi/2
    elif name=='Wall_tower':
        h=2.26+n*.16
        k.box('Watchtower riser',(0,(h+1.4)/2,0),(.6,h-1.4,.6),'concrete')
        k.box('Tower observation deck',(0,h,0),(1.15,.16,1.15),'steel')
        k.box('Watch cabin',(0,h+.2,0),(.9,.28,.9),'steel')
        k.window(0,h+.23,-.47,w=.58,h=.12)
        k.box('Tower canopy',(0,h+.4,0),(1.2,.1,1.2),'roof')
        for angle in (0,math.pi/2,math.pi,3*math.pi/2):
            x,z=math.cos(angle)*.40,math.sin(angle)*.40
            k.box('Tower corner armor',(x,(h+1.42)/2,z),(.12,h-1.35,.12),'silver')
        for angle in (0,math.pi/2,math.pi,3*math.pi/2):
            x,z=math.cos(angle)*.45,math.sin(angle)*.45
            k.cyl('Tower signal lamp',(x,h+.25,z),.035,.035,'window',12).rotation_euler[0]=math.pi/2
        if tier >= 8:
            k.beam('Tower antenna',(-.18,h+.42,.18),(-.18,h+.95,.18),.018,'silver')
            k.cyl('Tower antenna beacon',(-.18,h+.98,.18),.055,.08,'window',12)


def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--tiers',nargs='+',type=int,default=list(range(5,11)))
    parser.add_argument('--only',nargs='*')
    parser.add_argument('--samples',type=int,default=24)
    args=parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
    for tier in args.tiers:
        assert 5<=tier<=10
        bpy.ops.wm.open_mainfile(filepath=str(BASE/'output/source/tier04.blend'))
        k.M={name:mat for name,mat in bpy.data.materials.items()}
        scene=bpy.context.scene
        scene.cycles.samples=args.samples
        scene.render.use_freestyle=False
        report=json.loads((BASE/'output/geometry-report.json').read_text(encoding='utf-8'))
        assets=report['assets']
        # Blender transform operators cannot act reliably on a newly linked
        # object in a hidden collection. The saved source opens HQ-only.
        for asset in assets:
            collection=bpy.data.collections[asset['type']]
            collection.hide_render=collection.hide_viewport=False
        bpy.context.view_layer.update()
        for asset in assets:
            name=asset['type']
            # --only restricts image exports, never the saved tier source.
            # Otherwise an HQ-only touch-up silently replaces every other
            # collection with T4 geometry in the T8/T9/T10 .blend file.
            add_upgrade(name,tier)
            bpy.context.view_layer.update()
            b=bounds(bpy.data.collections[name])
            for axis,extent in ((0,asset['footprint'][0]),(2,asset['footprint'][1])):
                assert b['min'][axis]>=-extent/2-.035 and b['max'][axis]<=extent/2+.035,(name,b)
            asset.update(file=f'{name}_t{tier}.png',boundsUnity=b,objects=len(bpy.data.collections[name].objects))
            # Validate the full projected source, not merely nonempty exported files.
            for obj in bpy.data.collections[name].objects:
                if obj.type!='MESH':continue
                for p in obj.bound_box:
                    q=world_to_camera_view(scene,scene.camera,obj.matrix_world@Vector(p))
                    assert .003<q.x<.997 and .003<q.y<.997,(name,'clipping',q[:])
            print('UPGRADE_GEOMETRY',tier,name,flush=True)
        hq=next(a for a in assets if a['type']=='Headquarters')
        assert all(a['file'].endswith(f'_t{tier}.png') for a in assets), 'partial export left mixed-tier source geometry'
        assert all(hq['boundsUnity']['max'][1]>a['boundsUnity']['max'][1] for a in assets if a!=hq)
        error=camera_error(scene,scene.camera)
        out=HERE/f'tier{tier:02}'
        (out/'source').mkdir(parents=True,exist_ok=True)
        report.update(tier=tier,gameLevels=[(tier-1)*3+1,tier*3],status='structural-upgrade-candidate',runtimeReady=False,artApproved=False)
        report['camera']['maxProjectionErrorPixels']=error
        (out/'geometry-report.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
        for asset in assets:
            c=bpy.data.collections[asset['type']]
            c.hide_render=c.hide_viewport=asset['type']!='Headquarters'
        bpy.ops.wm.save_as_mainfile(filepath=str(out/'source'/f'tier{tier:02}.blend'),compress=True)
        for asset in assets:
            if args.only and asset['type'] not in args.only:continue
            for other in assets:
                c=bpy.data.collections[other['type']]
                c.hide_render=c.hide_viewport=other['type']!=asset['type']
            scene.render.filepath=str(out/asset['file'])
            bpy.ops.render.render(write_still=True)
            print('UPGRADE_READY',tier,asset['type'],flush=True)
        (out/('partial-report.json' if args.only else 'report.json')).write_text(json.dumps(report,indent=2),encoding='utf-8')
    print('UPGRADE_PASS_COMPLETE',flush=True)


if __name__=='__main__':main()
