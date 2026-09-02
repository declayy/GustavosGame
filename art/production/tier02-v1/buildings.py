"""Individually modeled tier-one building families, no imported game assets."""
import math
import bpy
import kit as k

def headquarters():
    k.plinth(4,4)
    k.box('Fortified command hall',(0,.68,.12),(3.12,1.22,2.58),'concrete')
    k.box('Heavy roof slab',(0,1.31,.12),(3.22,.08,2.68),'roof')
    for x in [-1.02,1.02]: k.window(x,.99,-1.195,w=.45,h=.16)
    for z in [-.70,.03,.76]: k.window(1.585,.94,z,w=.39,h=.20,side=True)
    # Armor pilasters slope outward towards the foundation.
    for x in [-1.47,1.47]:
        for z in [-1.08,1.31]:
            k.beam('Sloped structural pier',(x*1.08,.12,z),(x,1.30,z),.105,'concrete',True)
            k.box('Pier foot',(x*1.08,.13,z),(.31,.17,.34),'steel')
    # Low command clerestory remains well below the later stacked tower.
    k.box('Raised command room',(0,1.49,.2),(1.98,.30,1.48),'steel')
    k.box('Armored command cap',(0,1.69,.2),(2.10,.12,1.60),'concrete')
    for x in [-.75,-.38,0,.38,.75]: k.window(x,1.49,-.562,w=.29,h=.16)
    for z in [-.3,.2,.7]: k.window(1.008,1.49,z,w=.27,h=.16,side=True)
    k.door(0,-1.22,w=.84,h=.95,y=.13)
    k.box('Entrance lintel',(0,1.15,-1.31),(1.20,.16,.40),'concrete')
    for x in [-.59,.59]: k.box('Portal column',(x,.60,-1.33),(.18,1.10,.28),'concrete')
    for i in range(3): k.box('Entrance stair',(0,.075+.045*i,-1.80+.17*i),(1.25,.09+.09*i,.32),'concrete')
    for x in [-1.02,1.02]: k.banner(x,-1.206,.53,.54,.29)
    # Paired command chevrons remain readable without lettering.
    for x in [-1.02,1.02]:
        for side in [-1,1]: k.beam('Command insignia',(x,.60,-1.223),(x+side*.075,.53,-1.223),.014,'silver',True)
    k.beam('Short radio mast',(.55,1.76,.55),(.55,2.14,.55),.016,'steel')
    k.beam('Radio crossbar',(.36,2.03,.55),(.74,2.03,.55),.012,'steel')
    k.beam('Radar mast',(-.25,1.76,.45),(-.25,1.98,.45),.014,'steel')
    k.cone('Command radar dish',(-.25,1.98,.45),.14,.07,'silver',20,.025)
    for x in [-1.48,1.48]:
        k.cyl('Command floodlight',(x,.92,-1.22),.055,.13,'window',12)
        k.beam('Floodlight arm',(x,.92,-1.22),(x,.92,-1.38),.014,'steel')
    # Deliberately organized seams, vents and repair plates.
    for x in [-1.2,-.6,0,.6,1.2]:
        k.beam('Roof seam',(x,1.36,-1.12),(x,1.36,1.35),.008,'steel')
    for z in [-.4,.3,.95]: k.box('Wall reinforcement',(1.585,.51,z),(.035,.55,.055),'steel')
    for x in [-1.75,1.73]: k.crate(x,1.65,s=.22)

def farm():
    k.plinth(2,2,'dirt')
    k.tunnel('Polytunnel',-.32,-.02,.98,1.52,.68,'glass')
    for x in [-.55,-.14,.57]:
        k.box('Cultivated bed',(x,.092,-.12),(.29,.055,1.34),'dirt')
        for i in range(6): k.plant(x,-.67+i*.21,s=.063)
    k.barrel(.62,.66,r=.16,h=.42,mat='steel')
    k.beam('Water feed',(.62,.45,.66),(.62,.45,-.7),.012,'silver')
    for x in [-.77,.1]: k.box('Potting canopy post',(x,.44,.78),(.045,.76,.045),'wood')
    k.box('Potting lean-to',(-.33,.84,.74),(1.01,.055,.32),'wood')
    k.box('Greenhouse roof vent',(-.32,.79,.10),(.20,.035,.28),'coolwindow',.004)
    k.cyl('Irrigation header',(-.78,.21,.42),.035,.82,'silver',12).rotation_euler[0]=math.pi/2
    k.crate(.48,.26,s=.16)
    k.fence(-.88,-.9,.88,-.9,.17)

def sawmill():
    k.plinth(2,2,'dirt')
    for x in [-.65,.62]:
        for z in [-.50,.58]: k.box('Timber post',(x,.41,z),(.08,.70,.08),'wood')
    k.roof('Open mill roof',-.04,.04,1.50,1.35,.78,.27)
    k.box('Saw workbench',(-.18,.31,-.10),(.79,.11,.64),'wood')
    for x in [-.48,.10]:
        for z in [-.3,.1]: k.box('Workbench leg',(x,.18,z),(.04,.22,.04),'steel')
    blade=k.cyl('Circular saw',(-.48,.54,-.50),.24,.025,'silver',32)
    blade.rotation_euler[0]=math.pi/2
    for i in range(16):
        a=i*math.tau/16
        ob=k.box('Saw tooth',(-.48+.24*math.cos(a),.54+.24*math.sin(a),-.50),(.045,.06,.036),'silver',.002)
        ob.rotation_euler[1]=-a
    k.box('Saw motor',(.36,.25,.07),(.22,.20,.26),'steel')
    for i in range(4):
        ob=k.cyl('Timber stock',(.75,.15+(i//2)*.15,-.20+(i%2)*.19),.075,.88,'wood',12)
        ob.rotation_euler[0]=math.pi/2
    for i in range(4): k.box('Cut planks',(-.38,.09+i*.04,-.79),(.74,.035,.14),'lightwood',.003)
    k.barrel(-.79,.73,r=.09,h=.23)

def warehouse():
    k.plinth(3,3)
    k.box('Storage hall',(0,.5,.15),(2.34,.87,1.88),'steel')
    k.roof('Warehouse shallow gable',0,.15,2.5,2.04,.95,.24)
    k.box('Roller door',(0,.47,-.811),(1.10,.78,.035),'black')
    for y in [.15+i*.09 for i in range(8)]: k.box('Roller shutter',(0,y,-.835),(1.05,.065,.018),'silver',.003)
    k.box('Loading dock',(0,.12,-1.11),(2.2,.14,.52),'concrete')
    k.box('Side container',(1.2,.31,.57),(.43,.50,1.16),'rust')
    for z in [.12+i*.17 for i in range(6)]: k.box('Container rib',(1.43,.32,z),(.018,.48,.028),'steel',.001)
    for x,z in [(-1.13,-1.12),(-.8,-1.1),(.96,-1.18)]: k.crate(x,z,s=.24)
    k.box('Warehouse warning placard',(-.72,.74,-.848),(.42,.22,.025),'red',.006)
    k.box('Warehouse vent stack',(.73,1.12,.68),(.18,.24,.18),'silver',.02)

def steelmill():
    k.plinth(2,2)
    k.box('Refractory furnace',(-.25,.42,.17),(.88,.68,.78),'concrete')
    k.box('Furnace mouth',(-.25,.34,-.242),(.42,.28,.025),'black')
    k.box('Furnace glow',(-.25,.34,-.258),(.31,.18,.014),'window')
    k.box('Steel hood',(-.25,.82,.17),(1.02,.17,.92),'steel')
    k.cyl('Exhaust chimney',(-.48,1.11,.30),.13,.62,'rust')
    k.cyl('Chimney collar',(-.48,1.31,.30),.17,.06,'steel')
    k.box('Casting bench',(.43,.28,-.18),(.60,.17,.48),'steel')
    k.box('Molten catch tray',(.43,.20,-.57),(.54,.035,.20),'rust')
    for x in [.27,.43,.59]: k.box('Fresh ingot',(x,.27,-.57),(.10,.12,.12),'silver',.008)
    k.beam('Furnace feed pipe',(.25,.96,-.22),(.70,.96,-.57),.026,'rust')
    for i in range(3): k.box('Steel ingot',(.24+i*.18,.41,-.18),(.13,.08,.24),'silver')
    k.barrel(.59,.56,r=.17,h=.30,mat='steel')
    k.beam('Cooling pipe',(.14,.68,.4),(.58,.68,.4),.028,'silver')
    k.beam('Pipe down',(.58,.68,.4),(.58,.22,.4),.028,'silver')
    k.beam('Furnace gantry',(-.70,.93,.62),(.75,.93,.62),.025,'steel',True)
    for x in [-.63,.63]: k.beam('Gantry leg',(x,.15,.62),(x,.93,.62),.02,'steel',True)
    k.crate(-.60,-.68,s=.24)

def refinery():
    k.plinth(2,2)
    k.box('Containment tray',(0,.12,0),(1.76,.13,1.60),'concrete')
    for x,z,r,h in [(-.38,.23,.29,.83),(.39,.39,.23,.61)]:
        k.cyl('Fuel tank',(x,.22+h/2,z),r,h,'steel')
        for yy in [.27,.22+h-.07]: k.cyl('Tank rim',(x,yy,z),r+.018,.045,'rust')
        for yy in [.28+i*.10 for i in range(int(h/.1))]:
            k.beam('Tank ladder rung',(x-.08,yy,z-r-.07),(x+.08,yy,z-r-.07),.009,'silver')
        for xx in [x-.09,x+.09]: k.beam('Tank ladder',(xx,.20,z-r-.07),(xx,.22+h,z-r-.07),.01,'silver')
    k.box('Pump assembly',(.38,.32,-.52),(.43,.26,.37),'rust')
    for x in [-.38,.38]:
        k.beam('Fuel line',(x,.32,-.02),(x,.32,-.52),.035,'steel')
    k.beam('Manifold',(-.38,.32,-.52),(.38,.32,-.52),.035,'silver')
    wheel=k.cyl('Valve wheel',(-.12,.43,-.56),.075,.025,'red',16)
    k.box('Control box',(.76,.45,-.10),(.18,.46,.24),'pale')
    k.beam('Safety rail left',(-.86,.34,-.70),(-.86,.34,.72),.018,'red',True)
    k.beam('Safety rail top',(-.86,.34,.72),(-.25,.34,.72),.018,'red',True)

def barracks():
    k.plinth(3,3,'dirt')
    k.box('Dormitory',(-.14,.44,.46),(2.32,.73,1.14),'wood')
    k.roof('Dormitory roof',-.14,.46,1.30,2.5,.84,.27,axis='x')
    for x in [-.95,-.44,.08,.61]: k.window(x,.50,-.128,w=.27,h=.25)
    k.door(-.8,-.16,.30,.58)
    for x in [-1.21,1.02]:
        k.box('Dormitory corner',(x,.43,-.12),(.065,.73,.045),'steel')
    k.banner(.88,-.145,.46,.43,.17)
    k.box('Equipment awning',(.94,.65,-.48),(.69,.045,.70),'canvas')
    for z in [-.79,-.18]: k.box('Awning post',(1.24,.35,z),(.035,.58,.035),'wood')
    for x in [-.8,-.25,.34]:
        k.beam('Training dummy post',(x,.08,-.91),(x,.47,-.91),.018,'wood')
        k.box('Training dummy',(x,.4,-.91),(.15,.23,.05),'canvas')
    k.beam('Training balance beam',(-1.13,.19,-.50),(.17,.19,-.50),.045,'wood')
    k.fence(-1.42,-1.4,1.40,-1.4,.22)
    k.box('Barracks field sign',(.30,.55,-.145),(.35,.20,.025),'red',.006)

def shootingrange():
    k.plinth(3,3,'dirt')
    # Target wall far end, long open firing lanes toward foreground.
    k.box('Earth backstop',(0,.31,1.15),(2.66,.53,.38),'dirt',.07)
    for x in [-.81,0,.81]:
        k.box('Target board',(x,.67,1.005),(.43,.52,.045),'lightwood')
        target=k.cyl('Target circle',(x,.70,.973),.155,.013,'pale',32); target.rotation_euler[0]=math.pi/2
        bull=k.cyl('Target bullseye',(x,.70,.958),.055,.016,'red',24); bull.rotation_euler[0]=math.pi/2
    for x in [-1.22,-.405,.405,1.22]:
        k.box('Lane divider',(x,.21,.02),(.055,.30,1.93),'wood')
    k.box('Firing canopy',(0,.92,-.96),(2.71,.055,.58),'roof')
    for x in [-1.26,1.26]: k.box('Canopy upright',(x,.51,-1.09),(.06,.86,.06),'steel')
    k.box('Firing counter',(0,.42,-.93),(2.54,.06,.19),'wood')
    for x in [-1.0,-.76,.76,1.0]: k.barrel(x,-.70,r=.08,h=.18,mat='dirt')

def vehicledepot():
    k.plinth(3,3)
    k.tunnel('Workshop barrel roof',-.18,.37,2.04,1.83,1.12,'roof',solid_ends=False)
    k.box('Rear workshop wall',(-.18,.53,1.22),(1.94,.91,.05),'steel')
    for x in [-1.16,.80]: k.box('Garage door upright',(x,.51,-.57),(.08,.89,.12),'steel')
    k.box('Garage header',(-.18,1.03,-.57),(1.89,.13,.12),'steel')
    k.box('Inspection pit',(-.18,.071,-.21),(.46,.009,.93),'black',.003)
    for x in [-.57,.21]: k.box('Pit walkway',(x,.10,-.24),(.20,.08,1.03),'steel')
    for i in range(3): k.cyl('Spare tire',(1.12,.12+i*.12,.51),.19,.10,'black')
    k.box('Parts workbench',(-1.13,.32,-1.04),(.55,.06,.38),'wood')
    for x in [-1.3,-.96]: k.box('Bench leg',(x,.20,-1.04),(.04,.24,.04),'steel')
    k.beam('Service hoist',(.84,.12,-1.08),(.84,1.19,-1.08),.045,'rust')
    k.beam('Hoist arm',(.84,1.19,-1.08),(.12,1.19,-1.08),.045,'rust')
    k.beam('Hoist chain',(.17,1.17,-1.08),(.17,.65,-1.08),.008,'steel')
    k.barrel(1.11,-.11,r=.14,h=.36)
    k.cyl('Depot roof beacon',(.70,1.20,.60),.06,.16,'red',12)
    k.beam('Depot service cable',(.70,1.06,.60),(.26,.66,.60),.012,'silver')

def hospital():
    k.plinth(3,3)
    k.flat_hall(1.22,1.52,.76,'pale',x=-.66,z=.15)
    k.door(-.65,-.66,.36,.60)
    # Open-front triage tent.
    for x in [.13,1.15]:
        for z in [-.65,.86]: k.box('Triage tent post',(x,.42,z),(.035,.70,.035),'wood')
    k.roof('Canvas triage roof',.64,.10,1.18,1.66,.73,.28,'canvas')
    k.box('Tent side', (1.15,.40,.10),(.018,.65,1.46),'canvas',0)
    k.box('Tent rear',(.64,.40,.84),(1.03,.65,.018),'canvas',0)
    for x in [.36,.88]:
        k.box('Empty cot',(x,.24,.23),(.34,.10,.80),'canvas')
        for z in [-.08,.52]: k.beam('Cot feet',(x,.08,z),(x,.23,z),.022,'steel')
    k.box('Accessible entry path',(-.65,.075,-1.0),(.53,.06,.63),'concrete')
    for x in [-.95,-.36]: k.beam('Ramp handrail',(x,.38,-1.24),(x,.38,-.73),.014,'steel')
    k.box('Medical sign',(-.10,.60,-.646),(.24,.26,.03),'teal')
    k.box('Medical cross vertical',(-.10,.60,-.670),(.052,.18,.018),'pale',.004)
    k.box('Medical cross horizontal',(-.10,.60,-.670),(.18,.052,.018),'pale',.004)
    for angle in [-.7,.7]:
        o=k.box('Bandage symbol',(-.10,.60,-.669),(.20,.046,.017),'pale',.008); o.rotation_euler[1]=angle
    for x in [.20,.35,.50]: k.cyl('Oxygen cylinder',(x,.26,-.88),.047,.36,'steel',16)
    k.cyl('Clinic roof siren',(-.66,1.01,.15),.075,.13,'red',16)
    k.beam('Clinic antenna',(-.66,1.08,.15),(-.66,1.30,.15),.012,'silver')

def researchlab():
    k.plinth(3,3)
    k.flat_hall(1.87,1.53,.76,'pale',x=-.28,z=.17)
    k.box('Equipment annex',(1.01,.37,.52),(.55,.60,1.01),'steel')
    k.box('Lab flat cap',(-.28,.92,.17),(2.0,.11,1.66),'steel')
    k.door(-.50,-.64,.34,.63)
    for x in [.1,.55]: k.window(x,.50,-.644,w=.27,h=.25,mat='coolwindow')
    for z in [-.3,-.1,.1,.3,.5]: k.box('Cooling fins',(1.3,.4,z),(.08,.35,.035),'silver')
    panel=k.box('Solar panel',(-.56,1.06,.40),(.83,.04,.62),'coolwindow'); panel.rotation_euler[0]=.20
    for x in [-.88,-.64,-.40,-.19]:
        k.box('Panel division',(x,1.105,.40),(.012,.012,.55),'silver',0)
    k.box('Lab warning beacon',(.99,.97,.84),(.12,.14,.12),'red',.015)
    k.cyl('Lab roof sensor',(.07,1.02,-.25),.09,.10,'silver',16)
    k.barrel(.86,-.69,r=.13,h=.32,mat='steel')
    k.box('Sample locker',(-1.10,.26,-.98),(.43,.34,.33),'pale')
    k.beam('Lab antenna',(.98,1.02,.52),(.98,1.30,.52),.013,'silver')
    k.cone('Lab antenna cap',(.98,1.31,.52),.05,.08,'red',12,.015)

def embassy():
    k.plinth(2,3)
    k.box('Meeting pavilion',(0,.45,.58),(1.43,.75,1.33),'pale')
    k.roof('Pavilion low roof',0,.58,1.60,1.52,.87,.15)
    k.door(0,-.12,.42,.66,mat='wood')
    k.box('Reception portico',(0,.79,-.48),(1.72,.07,.70),'roof')
    for x in [-.72,.72]: k.box('Portico post',(x,.44,-.75),(.07,.69,.07),'wood')
    k.box('Negotiation table',(0,.30,-.53),(.57,.06,.37),'wood')
    for x in [-.39,.39]: k.box('Reception bench',(x,.21,-.66),(.15,.05,.41),'wood')
    for x in [-.83,.83]:
        k.beam('Diplomatic flagpole',(x,.08,-1.17),(x,1.31,-1.17),.014,'steel')
        k.banner(x-math.copysign(.11,x),-1.17,1.12,.23,.20)
        k.box('Flag finial',(x,1.35,-1.17),(.06,.08,.06),'silver',.01)
    k.window(.50,.48,-.11,w=.24,h=.24)
    k.box('Embassy crest',(0,.67,-.801),(.30,.28,.025),'red',.008)

def house():
    k.plinth(2,2,'dirt')
    k.box('Dwelling walls',(0,.40,.17),(1.23,.65,1.20),'pale')
    k.roof('Steep dwelling roof',0,.17,1.41,1.40,.77,.42,'rust')
    k.box('Chimney',(.39,1.09,.48),(.17,.50,.20),'concrete')
    k.door(-.22,-.47,.28,.52)
    k.window(.34,.44,-.454,w=.28,h=.26)
    k.window(.635,.44,.15,w=.25,h=.25,side=True)
    k.box('Porch canopy',(-.21,.65,-.66),(.63,.045,.45),'wood')
    for x in [-.47,.07]: k.box('Porch post',(x,.35,-.85),(.032,.54,.032),'wood')
    k.box('Flower planter',(.41,.17,-.73),(.43,.16,.22),'wood')
    for x in [.25,.41,.57]: k.plant(x,-.73,.26,s=.06)
    k.barrel(-.78,.58,r=.12,h=.3)
    k.fence(-.93,-.92,-.93,.92,.25)
    k.box('House solar tile',(-.20,1.00,.20),(.38,.025,.28),'coolwindow',.006)

def wall_straight():
    k.plinth(2,.70,'dirt')
    for i in range(10):
        x=-.88+i*.195
        k.box('Salvaged wall plank',(x,.43,0),(.16,.72,.11),'wood')
        k.beam('Palisade cap',(x,.75,0),(x,.87,0),.055,'wood')
    for y in [.24,.57]: k.box('Wall steel brace',(0,y,-.09),(1.93,.055,.035),'steel')
    for x in [-.75,.75]: k.beam('Wall buttress',(x,.08,-.27),(x,.62,-.05),.045,'steel',True)

def wall_corner():
    k.plinth(2,2,'dirt')
    for axis in [0,1]:
        for i in range(9):
            t=-.82+i*.20; x,z=(t,.75) if axis==0 else (.75,t)
            k.box('Corner palisade',(x,.43,z),(.16,.72,.16),'wood')
    for y in [.24,.57]:
        k.box('Corner brace x',(0,y,.64),(1.82,.045,.04),'steel')
        k.box('Corner brace z',(.64,y,0),(.04,.045,1.82),'steel')

def wall_gate():
    # Five world-unit opening between the inner faces of two posts.
    k.plinth(6,1.1,'dirt')
    for x in [-2.67,2.67]:
        k.box('Gate guard post',(x,.60,0),(.34,1.07,.46),'wood')
        for y in [.25,.85]: k.box('Post reinforcement',(x,y,-.25),(.38,.13,.035),'steel')
    k.box('Gate lintel',(0,1.17,0),(5.69,.16,.24),'steel')
    for x in [-1.25,1.25]:
        k.box('Salvaged gate leaf',(x,.50,0),(2.44,.81,.07),'wood')
        k.beam('Gate diagonal',(x-1.1,.17,-.06),(x+1.1,.83,-.06),.03,'steel',True)
    k.banner(0,-.15,1.03,.22,.34)

def wall_tower():
    k.plinth(1.3,1.3,'dirt')
    for x in [-.46,.46]:
        for z in [-.46,.46]: k.box('Watchpost leg',(x,.52,z),(.09,.90,.09),'wood')
    k.box('Watchpost deck',(0,.93,0),(1.14,.09,1.14),'wood')
    for z in [-.51,.51]: k.box('Watchpost barrier',(0,1.08,z),(1.14,.24,.08),'steel')
    k.roof('Watchpost canopy',0,0,1.18,1.18,1.30,.18,'canvas')
    for x in [-.51,.51]:
        for z in [-.51,.51]: k.box('Watchpost canopy support',(x,1.14,z),(.03,.36,.03),'steel')
    for i in range(6): k.beam('Access rung',(-.17,.15+i*.13,-.57),(.17,.15+i*.13,-.57),.013,'steel')

RECIPES={'Headquarters':headquarters,'Farm':farm,'Sawmill':sawmill,'Warehouse':warehouse,
'SteelMill':steelmill,'Refinery':refinery,'Barracks':barracks,'ShootingRange':shootingrange,
'VehicleDepot':vehicledepot,'Hospital':hospital,'ResearchLab':researchlab,'Embassy':embassy,'House':house,
'Wall_straight':wall_straight,'Wall_corner':wall_corner,'Wall_gate':wall_gate,'Wall_tower':wall_tower}
