"""Tier-three upgrades.

Tier 3 keeps the Tier 2 silhouettes and adds a clear second functional layer:
reinforced command hardware, service platforms, stronger roofs and readable
role markers.  All additions stay inside the existing logical footprints.
"""
import math
import buildings_t2 as base
import kit as k

def _hq():
    base.RECIPES['Headquarters']()
    k.box('Tier3 command crown',(0,2.45,.20),(1.62,.24,1.34),'steel')
    k.box('Tier3 crown armor',(0,2.62,.20),(1.78,.08,1.46),'concrete')
    for x in [-.52,0,.52]: k.window(x,2.46,-.49,w=.20,h=.10,mat='coolwindow')
    k.beam('Tier3 long mast',(.0,2.66,.20),(0,2.92,.20),.016,'silver')
    k.beam('Tier3 mast crossbar',(-.18,2.82,.20),(.18,2.82,.20),.012,'silver')
    k.cone('Tier3 command beacon',(0,2.96,.20),.075,.12,'red',20,.018)
    for x in [-1.72,1.72]:
        k.box('Tier3 command bastion',(x,.69,-.73),(.26,1.10,.44),'steel')
        k.box('Tier3 bastion cap',(x,1.27,-.73),(.34,.08,.52),'concrete')
        k.window(x,1.02,-.965,w=.13,h=.12,mat='coolwindow')
    k.beam('Tier3 entrance armor',(-.72,1.35,-1.34),(.72,1.35,-1.34),.028,'steel',True)

def _farm():
    base.RECIPES['Farm']()
    k.tunnel('Tier3 hydroponic wing',.22,.02,.82,.92,.68,'glass')
    k.box('Tier3 nutrient tower',(.69,.76,.50),(.22,1.02,.22),'steel')
    for y in [.40,.65,.90,1.15]: k.box('Tier3 nutrient ring',(.69,y,.50),(.28,.035,.28),'silver',.004)
    k.beam('Tier3 irrigation boom',(.69,1.25,.50),(-.48,1.25,.50),.014,'silver')
    for x in [-.48,-.08,.32]: k.cyl('Tier3 grow lamp',(x,.95,.50),.035,.12,'window',12)

def _sawmill():
    base.RECIPES['Sawmill']()
    k.beam('Tier3 timber crane mast',(-.70,.92,.62),(-.70,1.75,.62),.032,'steel',True)
    k.beam('Tier3 crane boom',(-.70,1.72,.62),(.52,1.72,.62),.030,'steel',True)
    k.beam('Tier3 crane cable',(.38,1.70,.62),(.38,.68,.62),.014,'steel')
    k.box('Tier3 kiln wall',(.58,.68,.40),(.17,1.12,.95),'wood')
    k.box('Tier3 kiln door',(.58,.66,-.085),(.30,.28,.03),'black')
    k.cyl('Tier3 kiln chimney',(.58,1.37,.40),.08,.28,'rust',16)

def _warehouse():
    base.RECIPES['Warehouse']()
    k.box('Tier3 stacked container',(-.86,1.18,.57),(.54,.50,.82),'rust')
    for z in [.96,1.18,1.40]: k.box('Tier3 container rib',(-.86,.99,z),(.48,.02,.025),'silver',.001)
    k.beam('Tier3 cargo gantry',(-1.04,1.55,-1.12),(1.04,1.55,-1.12),.026,'steel',True)
    for x in [-.93,.93]: k.beam('Tier3 gantry tower',(x,.18,-1.12),(x,1.55,-1.12),.022,'steel',True)
    k.box('Tier3 dock scanner',(0,1.00,-1.16),(.20,.30,.08),'teal',.008)

def _steelmill():
    base.RECIPES['SteelMill']()
    k.cyl('Tier3 secondary furnace',(.56,1.16,.33),.13,.86,'rust',20)
    k.cyl('Tier3 furnace collar',(.56,1.59,.33),.17,.06,'silver',20)
    k.box('Tier3 casting shield',(.08,.82,-.52),(.82,.10,.30),'steel')
    k.beam('Tier3 pour arm',(.06,1.10,-.25),(.66,1.10,-.55),.030,'rust')
    k.cone('Tier3 heat beacon',(.58,1.73,.33),.06,.13,'window',16,.012)

def _refinery():
    base.RECIPES['Refinery']()
    k.cyl('Tier3 pressure vessel',(-.68,.78,.60),.19,1.18,'rust',20)
    for y in [.28,1.34]: k.cyl('Tier3 vessel rim',(-.68,y,.60),.215,.045,'silver',20)
    k.beam('Tier3 pipe bridge',(-.68,1.42,.24),(.72,1.42,.24),.026,'steel',True)
    k.beam('Tier3 pipe handrail',(-.68,1.59,.24),(.72,1.59,.24),.014,'red',True)
    k.box('Tier3 control cabinet',(.79,.55,-.10),(.16,.55,.28),'pale')

def _barracks():
    base.RECIPES['Barracks']()
    k.box('Tier3 command loft',(-.12,1.11,.46),(1.08,.32,.82),'wood')
    k.roof('Tier3 command loft roof',-.12,.46,1.20,1.00,1.29,.17,'roof')
    for x in [-.42,.18,.60]: k.window(x,1.17,-.06,w=.18,h=.10,mat='window')
    k.beam('Tier3 training gantry',(-1.18,.98,-.91),(1.18,.98,-.91),.022,'steel',True)
    for x in [-1.05,.98]: k.box('Tier3 gantry leg',(x,.50,-.91),(.05,.92,.05),'steel')
    k.box('Tier3 barracks crest',(.30,.85,-.16),(.30,.19,.03),'red',.006)

def _range():
    base.RECIPES['ShootingRange']()
    k.box('Tier3 spotter tower',(.92,1.13,.76),(.40,.76,.40),'steel')
    k.roof('Tier3 spotter roof',.92,.76,.52,.52,1.54,.12,'roof')
    k.window(.92,1.23,.53,w=.16,h=.11,mat='coolwindow')
    k.beam('Tier3 target rail',(-1.12,.88,1.00),(1.12,.88,1.00),.018,'steel',True)
    for x in [-.81,0,.81]: k.cone('Tier3 target marker',(x,.96,.97),.06,.08,'red',16,.012)

def _depot():
    base.RECIPES['VehicleDepot']()
    k.beam('Tier3 roof truss',(-.88,1.62,-.20),(.58,1.62,-.20),.032,'steel',True)
    for x in [-.78,.48]: k.beam('Tier3 truss leg',(x,.53,-.20),(x,1.62,-.20),.024,'steel',True)
    k.box('Tier3 command booth',(-.80,.74,.82),(.48,.72,.44),'steel')
    k.window(-.80,1.02,.58,w=.18,h=.12,side=True,mat='coolwindow')
    k.cyl('Tier3 depot beacon',(.52,1.62,.38),.07,.14,'window',14)

def _hospital():
    base.RECIPES['Hospital']()
    k.box('Tier3 ward block',(.40,1.10,.14),(.88,.42,.86),'pale')
    for x in [.10,.40,.70]: k.window(x,1.18,-.31,w=.16,h=.11,mat='coolwindow')
    k.roof('Tier3 ward canopy',.40,.14,1.00,1.12,1.35,.10,'roof')
    k.box('Tier3 rooftop cross',(.40,1.47,-.44),(.10,.30,.025),'pale',.004)
    k.box('Tier3 rooftop crossbar',(.40,1.50,-.44),(.30,.10,.025),'pale',.004)
    k.cyl('Tier3 emergency beacon',(.98,1.38,.54),.06,.12,'red',16)

def _lab():
    base.RECIPES['ResearchLab']()
    k.box('Tier3 clean room',(-.52,1.16,.62),(.92,.42,.72),'glass')
    for x in [-.80,-.52,-.24]: k.window(x,1.28,.24,w=.16,h=.12,mat='coolwindow')
    k.roof('Tier3 clean room roof',-.52,.62,1.04,.88,1.38,.12,'steel')
    k.beam('Tier3 sensor mast',(.98,1.32,.52),(.98,1.88,.52),.016,'silver')
    k.cone('Tier3 sensor dish',(.98,1.90,.52),.10,.07,'teal',20,.02)

def _embassy():
    base.RECIPES['Embassy']()
    k.box('Tier3 council upper floor',(0,1.17,.56),(1.10,.40,.90),'pale')
    k.roof('Tier3 council crown',0,.56,1.24,1.04,1.47,.14,'roof')
    for x in [-.38,0,.38]: k.window(x,1.24,-.05,w=.18,h=.11,mat='coolwindow')
    k.beam('Tier3 portico beam',(-.76,1.20,-.77),(.76,1.20,-.77),.024,'steel',True)
    k.box('Tier3 council seal',(0,1.38,-.07),(.28,.18,.03),'red',.006)

def _house():
    base.RECIPES['House']()
    k.roof('Tier3 solar dormer',.20,.16,.68,.64,1.28,.20,'rust')
    k.box('Tier3 dormer glazing',(.20,1.30,-.14),(.34,.22,.035),'coolwindow',.004)
    k.beam('Tier3 roof brace',(-.62,1.08,.55),(.58,1.34,.55),.014,'steel')
    k.box('Tier3 rain collector',(-.70,.84,.55),(.18,.52,.18),'steel')
    k.beam('Tier3 rain pipe',(-.70,.82,.55),(-.70,.22,.55),.012,'silver')

def _wall_straight():
    base.RECIPES['Wall_straight']()
    for i in range(6): k.cone('Tier3 wall spear',(-.78+i*.312,.99,0),.05,.25,'silver',8,.008)
    k.beam('Tier3 wall upper brace',(-.92,1.00,-.05),(.92,1.20,-.05),.020,'red',True)

def _wall_corner():
    base.RECIPES['Wall_corner']()
    for x,z in [(-.75,.75),(.75,.75),(.75,-.75),(-.75,-.75)]: k.cone('Tier3 corner spear',(x,.99,z),.055,.24,'silver',8,.008)
    k.beam('Tier3 corner brace',(-.72,1.00,.72),(.72,1.20,.72),.018,'red',True)

def _wall_gate():
    base.RECIPES['Wall_gate']()
    k.box('Tier3 gate crown',(0,1.52,-.16),(1.02,.26,.05),'red',.008)
    k.beam('Tier3 gate security rail',(-2.50,1.42,0),(2.50,1.42,0),.020,'silver',True)
    for x in [-2.45,2.45]: k.cone('Tier3 gate finial',(x,1.55,0),.08,.20,'silver',12,.016)

def _wall_tower():
    base.RECIPES['Wall_tower']()
    k.beam('Tier3 tower mast',(0,1.42,.02),(0,2.02,.02),.020,'steel')
    k.cone('Tier3 tower beacon',(0,2.10,.02),.07,.12,'red',16,.012)
    k.banner(0,.02,1.78,.34,.22)

_EXTRA={'Headquarters':_hq,'Farm':_farm,'Sawmill':_sawmill,'Warehouse':_warehouse,
        'SteelMill':_steelmill,'Refinery':_refinery,'Barracks':_barracks,
        'ShootingRange':_range,'VehicleDepot':_depot,'Hospital':_hospital,
        'ResearchLab':_lab,'Embassy':_embassy,'House':_house,
        'Wall_straight':_wall_straight,'Wall_corner':_wall_corner,
        'Wall_gate':_wall_gate,'Wall_tower':_wall_tower}

RECIPES={name:fn for name,fn in _EXTRA.items()}
