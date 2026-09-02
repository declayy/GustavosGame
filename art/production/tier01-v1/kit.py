"""Shared modeled details and materials. Input coordinates use Unity x,y-up,z."""
import bpy, math, random
from mathutils import Vector
COLLECTION=None
M={}
def xyz(p): return (p[0],p[2],p[1])
def begin(name):
    global COLLECTION
    COLLECTION=bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(COLLECTION)
    return COLLECTION
def link(obj,name,mat):
    obj.name=name
    for c in list(obj.users_collection): c.objects.unlink(obj)
    COLLECTION.objects.link(obj)
    if mat: obj.data.materials.append(M[mat])
    return obj
def material(name,color,rough=.8,metal=0,noise=True,emission=0):
    m=bpy.data.materials.new(name); m.use_nodes=True
    n=m.node_tree.nodes; l=m.node_tree.links; p=n.get('Principled BSDF')
    p.inputs['Base Color'].default_value=(*color,1)
    p.inputs['Roughness'].default_value=rough; p.inputs['Metallic'].default_value=metal
    if emission:
        p.inputs['Emission Color'].default_value=(*color,1)
        p.inputs['Emission Strength'].default_value=emission
    if noise:
        tex=n.new('ShaderNodeTexNoise'); tex.inputs['Scale'].default_value=14
        tex.inputs['Detail'].default_value=3.5; tex.inputs['Roughness'].default_value=.72
        coord=n.new('ShaderNodeTexCoord'); l.new(coord.outputs['Object'],tex.inputs['Vector'])
        ramp=n.new('ShaderNodeValToRGB')
        ramp.color_ramp.elements[0].position=.17; ramp.color_ramp.elements[1].position=.82
        ramp.color_ramp.elements[0].color=(*(c*.55 for c in color),1)
        ramp.color_ramp.elements[1].color=(*(min(c*1.22,1) for c in color),1)
        l.new(tex.outputs['Fac'],ramp.inputs[0]); l.new(ramp.outputs['Color'],p.inputs['Base Color'])
        bump=n.new('ShaderNodeBump'); bump.inputs['Strength'].default_value=.24
        bump.inputs['Distance'].default_value=.025
        l.new(tex.outputs['Fac'],bump.inputs['Height']); l.new(bump.outputs['Normal'],p.inputs['Normal'])
        # A second, broad noise layer gives painted metal and concrete a
        # readable, irregular value break at sprite scale.
        wear=n.new('ShaderNodeTexNoise'); wear.inputs['Scale'].default_value=3.2
        wear.inputs['Detail'].default_value=2.1; wear.inputs['Roughness'].default_value=.65
        wear_ramp=n.new('ShaderNodeValToRGB')
        wear_ramp.color_ramp.elements[0].position=.28; wear_ramp.color_ramp.elements[1].position=.74
        wear_ramp.color_ramp.elements[0].color=(*(c*.72 for c in color),1)
        wear_ramp.color_ramp.elements[1].color=(*(min(c*1.08,1) for c in color),1)
        mix=n.new('ShaderNodeMixRGB'); mix.blend_type='MULTIPLY'; mix.inputs[0].default_value=.18
        l.new(coord.outputs['Object'],wear.inputs['Vector']); l.new(wear.outputs['Fac'],wear_ramp.inputs[0])
        l.new(ramp.outputs['Color'],mix.inputs[1]); l.new(wear_ramp.outputs['Color'],mix.inputs[2])
        l.new(mix.outputs['Color'],p.inputs['Base Color'])
    M[name]=m; return m
def materials():
    specs={'concrete':(.26,.29,.30),'pale':(.57,.57,.49),'steel':(.16,.20,.21),'roof':(.24,.29,.28),
           'rust':(.32,.17,.095),'wood':(.24,.16,.085),'lightwood':(.38,.27,.15),
           'dirt':(.12,.095,.055),'asphalt':(.14,.16,.155),'canvas':(.44,.39,.27),
           'red':(.32,.075,.052),'green':(.13,.26,.075),'leaf':(.22,.34,.10),
           'teal':(.06,.27,.27),'black':(.025,.03,.027),'silver':(.46,.49,.47)}
    for name,c in specs.items(): material(name,c,metal=.45 if name in ['steel','silver','rust','roof'] else 0)
    material('window',(.96,.5,.12),rough=.3,noise=False,emission=.65)
    material('coolwindow',(.12,.31,.38),rough=.25,noise=False,emission=.3)
    m=material('glass',(.44,.58,.49),rough=.35,noise=False)
    m.node_tree.nodes.get('Principled BSDF').inputs['Transmission Weight'].default_value=.3
def bevel(obj,amount=.02):
    if amount:
        mod=obj.modifiers.new('Soft worn edges','BEVEL'); mod.width=amount; mod.segments=2
        mod=obj.modifiers.new('Weighted corners','WEIGHTED_NORMAL')
    return obj
def box(name,pos,size,mat='concrete',b=.02):
    bpy.ops.mesh.primitive_cube_add(size=1,location=xyz(pos))
    obj=link(bpy.context.object,name,mat); obj.dimensions=xyz(size)
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    return bevel(obj,min(b,min(size)/4))
def cyl(name,pos,radius,depth,mat='steel',vertices=20):
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices,radius=radius,depth=depth,location=xyz(pos))
    obj=link(bpy.context.object,name,mat); bevel(obj,.008)
    return obj
def cone(name,pos,radius,depth,mat='steel',vertices=16,tip=0):
    bpy.ops.mesh.primitive_cone_add(vertices=vertices,radius1=radius,radius2=tip,depth=depth,location=xyz(pos))
    obj=link(bpy.context.object,name,mat); return bevel(obj,.008)
def beam(name,a,b,radius=.025,mat='steel',square=False):
    aa=Vector(xyz(a)); bb=Vector(xyz(b)); delta=bb-aa
    if square:
        obj=box(name,((a[0]+b[0])/2,(a[1]+b[1])/2,(a[2]+b[2])/2),(radius*2,delta.length,radius*2),mat,.007)
    else: obj=cyl(name,((a[0]+b[0])/2,(a[1]+b[1])/2,(a[2]+b[2])/2),radius,delta.length,mat,12)
    obj.rotation_euler=delta.to_track_quat('Z','Y').to_euler()
    return obj
def mesh(name,verts,faces,mat,b=0):
    data=bpy.data.meshes.new(name); data.from_pydata([xyz(p) for p in verts],[],faces); data.update()
    obj=bpy.data.objects.new(name,data); COLLECTION.objects.link(obj); obj.data.materials.append(M[mat])
    if b: bevel(obj,b)
    return obj
def roof(name,x,z,w,d,eave,rise,mat='roof',axis='z'):
    # Closed pitched roof volume with a thin lower slab.
    vs=[(-w/2,eave,-d/2),(w/2,eave,-d/2),(0,eave+rise,-d/2),
        (-w/2,eave,d/2),(w/2,eave,d/2),(0,eave+rise,d/2)]
    if axis=='x': vs=[(p[2],p[1],p[0]) for p in vs]
    vs=[(p[0]+x,p[1],p[2]+z) for p in vs]
    obj=mesh(name,vs,[(0,2,1),(3,4,5),(0,3,5,2),(2,5,4,1),(0,1,4,3)],mat,.012)
    # Roof standing seams follow the slopes.
    for i in range(11):
        zz=-d/2+d*i/10
        for side in [-1,1]:
            a=(side*w/2,eave+.016,zz); c=(0,eave+rise+.016,zz)
            if axis=='x': a=(a[2],a[1],a[0]); c=(c[2],c[1],c[0])
            beam('Roof seam',(a[0]+x,a[1],a[2]+z),(c[0]+x,c[1],c[2]+z),.007,'steel')
    return obj
def window(x,y,z,w=.26,h=.24,side=False,mat='window'):
    size=(.035,h+.06,w+.06) if side else (w+.06,h+.06,.035)
    box('Window frame',(x,y,z),size,'steel',.008)
    box('Warm glazing',(x+.02 if side else x,y,z if side else z-.02),(.018,h,w) if side else (w,h,.018),mat,.003)
    beam('Window mullion',(x+.035 if side else x,y-h/2,z),(x+.035 if side else x,y+h/2,z),.009,'steel')
def door(x,z,w=.4,h=.65,y=.07,mat='steel'):
    box('Door jamb',(x,y+h/2,z),(w+.12,h+.10,.09),'concrete')
    box('Door',(x,y+h/2,z-.052),(w,h,.025),mat,.005)
    beam('Door diagonal',(x-w*.43,y+.04,z-.071),(x+w*.43,y+h-.04,z-.071),.014,'rust')
    cyl('Door light',(x+w*.68,y+h*.8,z-.04),.038,.09,'window',12)
def plinth(w,d,mat='asphalt'):
    box('Foundation',(0,.03,0),(w-.06,.06,d-.06),mat,.025)
    for x in [-w/2+.05,w/2-.05]:
        box('Foundation edging',(x,.065,0),(.035,.06,d-.08),'concrete',.005)
def crate(x,z,y=.07,s=.22):
    box('Supply crate',(x,y+s/2,z),(s,s,s),'wood')
    for dx in [-s*.36,s*.36]:
        box('Crate iron strap',(x+dx,y+s/2,z-s/2-.004),(.024,s,.013),'steel',.003)
def barrel(x,z,y=.07,r=.12,h=.30,mat='rust'):
    cyl('Drum',(x,y+h/2,z),r,h,mat)
    for yy in [y+.035,y+h-.035]: cyl('Drum band',(x,yy,z),r+.008,.025,'steel')
def fence(x1,z1,x2,z2,h=.27):
    length=math.hypot(x2-x1,z2-z1); count=max(1,math.ceil(length/.4))
    for i in range(count+1):
        t=i/count; box('Fence post',(x1+(x2-x1)*t,.07+h/2,z1+(z2-z1)*t),(.035,h,.035),'wood',.006)
    for y in [.07+h*.4,.07+h*.82]: beam('Fence rail',(x1,y,z1),(x2,y,z2),.012,'steel')
def flat_hall(w,d,h,mat='concrete',x=0,z=0):
    box('Main hall',(x,.07+h/2,z),(w,h,d),mat)
    box('Roof slab',(x,.09+h,z),(w+.10,.08,d+.10),'roof')
    for xx in [-w*.38,0,w*.38]: window(x+xx,.07+h*.56,z-d/2-.025,w=min(.28,w*.22),h=h*.32)
    for zz in [-d*.25,d*.25]: window(x+w/2+.025,.07+h*.56,z+zz,w=min(.27,d*.3),h=h*.32,side=True)
def tunnel(name,x,z,w,d,h,mat='glass',solid_ends=False):
    base=.09; r=w/2; steps=20
    verts=[]
    for zz in [-d/2,d/2]:
        for i in range(steps+1):
            a=math.pi*i/steps
            verts.append((x+r*math.cos(a),base+h*math.sin(a),z+zz))
    faces=[(i,i+1,steps+2+i,steps+1+i) for i in range(steps)]
    if solid_ends: faces += [tuple(range(steps,-1,-1)),tuple(range(steps+1,2*(steps+1)))]
    obj=mesh(name,verts,faces,mat)
    sol=obj.modifiers.new('Roof shell','SOLIDIFY'); sol.thickness=.015
    for j in range(7):
        zz=z-d/2+d*j/6
        for i in range(steps):
            a=math.pi*i/steps;b=math.pi*(i+1)/steps
            beam('Arch rib',(x+r*math.cos(a),base+h*math.sin(a)+.012,zz),(x+r*math.cos(b),base+h*math.sin(b)+.012,zz),.012,'steel')
    return obj
def plant(x,z,y=.13,s=.08):
    for a in [0,1.8,3.7]:
        bpy.ops.mesh.primitive_uv_sphere_add(segments=8,ring_count=4,radius=1,location=xyz((x+math.cos(a)*s*.25,y+s*.4,z+math.sin(a)*s*.25)))
        ob=link(bpy.context.object,'Crop leaves','leaf'); ob.scale=(s*.65,s*.3,s)
        ob.rotation_euler=(.2,math.sin(a)*.5,a)
def banner(x,z,y,h=.45,w=.18):
    box('Worn red banner',(x,y,z),(w,h,.014),'red',.004)
    beam('Banner rail',(x-w*.7,y+h/2,z),(x+w*.7,y+h/2,z),.015,'steel')
