"""Tier-four upgrades built on the reviewed Tier 3 row.

The additions are deliberately small but functional so the silhouette remains
recognizable while the next three game levels read as a stronger settlement.
"""
import buildings_t3 as base
import kit as k

def _hq():
    base.RECIPES['Headquarters']()
    k.box('Tier4 command ring',(0,2.78,.20),(1.98,.16,1.58),'steel')
    k.box('Tier4 ring armor',(0,2.90,.20),(2.10,.07,1.68),'concrete')
    for x in [-.64,-.21,.21,.64]: k.window(x,2.80,-.66,w=.16,h=.09,mat='coolwindow')
    k.cone('Tier4 crown beacon',(0,3.02,.20),.085,.13,'red',20,.015)
    for x in [-1.76,1.76]: k.beam('Tier4 command cable',(x,1.26,-.72),(x*.75,2.16,-.72),.014,'silver')

def _farm():
    base.RECIPES['Farm']()
    k.tunnel('Tier4 seed vault',-.40,.36,.72,.70,.60,'glass')
    for x in [-.76,.76]:
        k.box('Tier4 vertical grow tower',(x,.62,.34),(.16,1.02,.16),'steel')
        for y in [.42,.68,.94,1.20]: k.box('Tier4 grow tray',(x,y,.34),(.24,.035,.24),'green',.003)
    k.beam('Tier4 nutrient manifold',(-.76,1.30,.34),(.76,1.30,.34),.012,'silver')

def _sawmill():
    base.RECIPES['Sawmill']()
    k.box('Tier4 kiln stack',(.58,1.65,.40),(.24,.52,.44),'rust')
    k.cyl('Tier4 kiln vent',(.58,1.98,.40),.09,.22,'silver',16)
    k.beam('Tier4 crane rail',(-.90,1.83,.62),(.76,1.83,.62),.018,'silver',True)
    for x in [-.62,.18,.62]: k.box('Tier4 log rack',(x,.30,.80),(.28,.10,.16),'wood')

def _warehouse():
    base.RECIPES['Warehouse']()
    for x in [-.86,.86]:
        k.box('Tier4 cargo pod',(x,1.45,.60),(.40,.34,.60),'rust')
        k.box('Tier4 pod label',(x,1.46,.28),(.22,.12,.025),'red',.004)
    k.beam('Tier4 dock canopy',(-1.04,1.72,-1.12),(1.04,1.72,-1.12),.024,'roof',True)

def _steelmill():
    base.RECIPES['SteelMill']()
    k.cyl('Tier4 furnace tower',(-.25,1.66,.17),.16,.90,'steel',20)
    k.cyl('Tier4 tower collar',(-.25,2.12,.17),.20,.07,'silver',20)
    k.box('Tier4 casting console',(.70,.72,-.35),(.18,.44,.30),'teal')
    k.beam('Tier4 cooling rail',(-.82,.75,-.55),(.82,.75,-.55),.018,'silver',True)

def _refinery():
    base.RECIPES['Refinery']()
    k.cyl('Tier4 distillation column',(.56,1.30,.56),.14,1.42,'steel',20)
    for y in [.70,1.00,1.30,1.60]: k.cyl('Tier4 column collar',(.56,y,.56),.17,.035,'silver',20)
    k.beam('Tier4 distillation pipe',(-.58,1.62,.30),(.72,1.62,.30),.020,'red',True)

def _barracks():
    base.RECIPES['Barracks']()
    k.box('Tier4 drill hall',(-.72,.86,.72),(.56,.38,.62),'steel')
    k.roof('Tier4 drill hall roof',-.72,.72,.64,.66,1.28,.12,'roof')
    k.window(-.72,1.00,.39,w=.16,h=.11,mat='coolwindow',side=True)
    for x in [-.98,.98]: k.cone('Tier4 parade beacon',(x,1.17,-.91),.055,.10,'red',12,.012)

def _range():
    base.RECIPES['ShootingRange']()
    k.box('Tier4 ballistic booth',(-.92,1.26,.76),(.38,.78,.38),'steel')
    k.window(-.92,1.40,.55,w=.15,h=.10,mat='coolwindow')
    k.beam('Tier4 lane signal',(-1.12,1.12,.98),(1.12,1.12,.98),.014,'red',True)

def _depot():
    base.RECIPES['VehicleDepot']()
    k.box('Tier4 repair mezzanine',(.58,.94,.78),(.46,.42,.74),'steel')
    k.window(.58,1.10,.55,w=.16,h=.11,mat='coolwindow',side=True)
    k.beam('Tier4 hoist rail',(-.80,1.73,-1.08),(.80,1.73,-1.08),.024,'silver',True)

def _hospital():
    base.RECIPES['Hospital']()
    k.box('Tier4 isolation ward',(-.12,1.40,.18),(.72,.44,.70),'pale')
    for x in [-.34,-.12,.10]: k.window(x,1.48,-.19,w=.13,h=.10,mat='coolwindow')
    k.roof('Tier4 ward roof',-.12,.18,.82,.86,1.64,.10,'roof')
    k.cyl('Tier4 ward beacon',(-.12,1.75,.18),.06,.12,'red',16)

def _lab():
    base.RECIPES['ResearchLab']()
    k.box('Tier4 analysis wing',(.36,1.58,.62),(.66,.42,.66),'glass')
    for x in [.18,.36,.54]: k.window(x,1.68,.28,w=.14,h=.10,mat='coolwindow')
    k.beam('Tier4 lab antenna',(.98,1.86,.52),(.98,2.22,.52),.014,'silver')
    k.cone('Tier4 lab beacon',(.98,2.26,.52),.055,.10,'teal',16,.012)

def _embassy():
    base.RECIPES['Embassy']()
    k.box('Tier4 council gallery',(0,1.54,.58),(.92,.42,.78),'pale')
    k.roof('Tier4 council gallery roof',0,.58,1.02,.88,1.83,.12,'roof')
    for x in [-.28,0,.28]: k.window(x,1.61,-.05,w=.14,h=.10,mat='coolwindow')
    k.box('Tier4 council seal',(0,1.66,-.07),(.34,.20,.03),'red',.006)

def _house():
    base.RECIPES['House']()
    k.box('Tier4 attic room',(-.26,1.12,.18),(.54,.28,.48),'pale')
    k.roof('Tier4 attic roof',-.26,.18,.62,.56,1.38,.16,'rust')
    k.window(-.26,1.24,-.11,w=.14,h=.09,mat='coolwindow')
    k.box('Tier4 solar controller',(.56,.62,.58),(.16,.28,.16),'teal')

def _wall_straight():
    base.RECIPES['Wall_straight']()
    for i in range(5): k.cone('Tier4 wall spear',(-.78+i*.39,1.13,0),.055,.28,'silver',8,.006)
    k.beam('Tier4 wall power cable',(-.92,1.15,-.05),(.92,1.34,-.05),.014,'teal',True)

def _wall_corner():
    base.RECIPES['Wall_corner']()
    for x,z in [(-.75,.75),(.75,.75),(.75,-.75),(-.75,-.75)]: k.cone('Tier4 corner spear',(x,1.12,z),.06,.27,'silver',8,.006)
    k.beam('Tier4 corner cable',(-.72,1.18,.72),(.72,1.37,.72),.014,'teal',True)

def _wall_gate():
    base.RECIPES['Wall_gate']()
    k.box('Tier4 gate command plate',(0,1.75,-.16),(1.20,.18,.05),'teal',.006)
    for x in [-2.45,2.45]: k.beam('Tier4 gate power line',(x,1.42,0),(x,1.80,0),.014,'silver')

def _wall_tower():
    base.RECIPES['Wall_tower']()
    k.box('Tier4 tower sensor',(0,1.74,.02),(.30,.16,.30),'steel')
    k.cone('Tier4 tower beacon',(0,2.18,.02),.075,.12,'teal',16,.012)

_EXTRA={'Headquarters':_hq,'Farm':_farm,'Sawmill':_sawmill,'Warehouse':_warehouse,
        'SteelMill':_steelmill,'Refinery':_refinery,'Barracks':_barracks,
        'ShootingRange':_range,'VehicleDepot':_depot,'Hospital':_hospital,
        'ResearchLab':_lab,'Embassy':_embassy,'House':_house,
        'Wall_straight':_wall_straight,'Wall_corner':_wall_corner,
        'Wall_gate':_wall_gate,'Wall_tower':_wall_tower}
RECIPES={name:fn for name,fn in _EXTRA.items()}
