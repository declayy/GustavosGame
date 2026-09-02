"""Tier-two upgrades. Every tier-one silhouette is retained and receives a
small, functional expansion inside the same lot and shared camera frame."""
import math
import buildings as base
import kit as k

def _hq():
    base.RECIPES['Headquarters']()
    k.box('Tier2 command tower',(0,2.00,.20),(1.34,.42,1.10),'steel')
    k.box('Tier2 tower cap',(0,2.23,.20),(1.48,.07,1.22),'concrete')
    for x in [-.43,0,.43]: k.window(x,2.04,-.356,w=.20,h=.11,mat='coolwindow')
    k.beam('Tier2 antenna',(.0,2.25,.2),(0,2.49,.2),.013,'silver')
    k.cone('Tier2 command beacon',(0,2.51,.2),.065,.10,'red',16,.02)

def _farm():
    base.RECIPES['Farm']()
    k.tunnel('Tier2 climate module',.30,.28,.52,.62,.38,'glass')
    k.box('Tier2 water tower',(.70,.75,.52),(.20,.72,.20),'steel')
    k.cyl('Tier2 water cap',(.70,1.14,.52),.14,.06,'silver',16)
    k.beam('Tier2 irrigation arm',(.70,.85,.52),(.28,.53,.52),.014,'silver')

def _sawmill():
    base.RECIPES['Sawmill']()
    k.beam('Tier2 timber crane',(-.70,.92,.62),(-.70,1.45,.62),.026,'steel',True)
    k.beam('Tier2 crane arm',(-.70,1.45,.62),(.22,1.45,.62),.026,'steel',True)
    k.beam('Tier2 crane cable',(.08,1.43,.62),(.08,.70,.62),.012,'steel')
    k.box('Tier2 mill wall',(.58,.57,.58),(.16,.94,.88),'wood')

def _warehouse():
    base.RECIPES['Warehouse']()
    k.box('Tier2 upper container',(.94,1.03,.55),(.48,.46,.82),'rust')
    for z in [.78,1.00,1.22]: k.box('Tier2 container strap',(1.19,.99,z),(.02,.43,.025),'silver',.001)
    k.beam('Tier2 loading gantry',(-.95,1.18,-1.12),(.95,1.18,-1.12),.024,'steel',True)
    k.beam('Tier2 gantry leg',(-.84,.15,-1.12),(-.84,1.18,-1.12),.020,'steel',True)

def _steelmill():
    base.RECIPES['SteelMill']()
    k.cyl('Tier2 furnace stack',(.48,1.56,.30),.11,.75,'rust',20)
    k.cyl('Tier2 stack collar',(.48,1.93,.30),.15,.06,'silver',20)
    k.beam('Tier2 casting pipe',(-.02,1.05,-.10),(.65,1.05,-.10),.026,'rust')
    k.box('Tier2 heat shield',(-.73,.62,-.12),(.14,.76,.65),'steel')

def _refinery():
    base.RECIPES['Refinery']()
    k.cyl('Tier2 reserve tank',(.02,.82,.64),.20,1.10,'steel',20)
    for yy in [.30,1.34]: k.cyl('Tier2 reserve rim',(.02,yy,.64),.225,.045,'rust',20)
    k.beam('Tier2 tank bridge',(-.68,1.15,.28),(.65,1.15,.28),.025,'steel',True)
    k.beam('Tier2 bridge rail',(-.68,1.34,.28),(.65,1.34,.28),.016,'red',True)

def _barracks():
    base.RECIPES['Barracks']()
    for x in [.78,1.10]: k.box('Tier2 lookout leg',(x,.91,.93),(.07,.82,.07),'steel')
    k.box('Tier2 lookout deck',(.94,1.35,.93),(.55,.09,.55),'wood')
    k.roof('Tier2 lookout roof',.94,.93,.64,.64,1.42,.16,'roof')
    k.box('Tier2 barracks sign',(-.20,.68,-.156),(.52,.24,.026),'red',.006)

def _range():
    base.RECIPES['ShootingRange']()
    k.box('Tier2 range control',(-1.00,1.04,-.38),(.52,.72,.46),'wood')
    k.roof('Tier2 control roof',-1.00,-.38,.64,.58,1.40,.14,'roof')
    k.window(-1.00,1.15,-.62,w=.20,h=.12,mat='window')
    for x in [-1.12,-.88]: k.barrel(x,-.98,r=.08,h=.20,mat='rust')

def _depot():
    base.RECIPES['VehicleDepot']()
    k.beam('Tier2 overhead truss',(-.82,1.42,-.20),(.58,1.42,-.20),.028,'steel',True)
    for x in [-.72,.48]: k.beam('Tier2 truss support',(x,.55,-.20),(x,1.42,-.20),.022,'steel',True)
    k.cyl('Tier2 service lamp',(-.22,1.39,-.20),.07,.12,'window',14)
    k.box('Tier2 side bay',(.76,.48,1.00),(.42,.76,.46),'steel')

def _hospital():
    base.RECIPES['Hospital']()
    k.box('Tier2 clinic upper wing',(-.66,1.08,.15),(.86,.34,1.02),'pale')
    for x in [-.91,-.66,-.41]: k.window(x,1.14,-.37,w=.16,h=.10,mat='coolwindow')
    k.roof('Tier2 clinic canopy',-.66,.15,.98,1.12,1.27,.12,'roof')
    k.box('Tier2 emergency beacon',(.64,1.02,-.58),(.10,.18,.10),'red',.015)

def _lab():
    base.RECIPES['ResearchLab']()
    k.box('Tier2 glass research wing',(.18,1.25,.58),(.96,.56,.78),'glass')
    for x in [-.15,.18,.51]: k.window(x,1.40,.18,w=.20,h=.14,mat='coolwindow')
    k.roof('Tier2 lab shield',.18,.58,1.08,.88,1.54,.12,'steel')
    k.beam('Tier2 lab mast',(.18,1.57,.58),(.18,1.88,.58),.014,'silver')

def _embassy():
    base.RECIPES['Embassy']()
    k.box('Tier2 council balcony',(0,1.02,.58),(1.05,.34,.92),'pale')
    k.roof('Tier2 council roof',0,.58,1.18,1.02,1.33,.13,'roof')
    k.box('Tier2 crest', (0,1.08,-.11),(.24,.18,.025),'red',.006)
    for x in [-.40,.40]: k.box('Tier2 balcony post',(x,.84,-.12),(.05,.66,.05),'wood')

def _house():
    base.RECIPES['House']()
    k.roof('Tier2 dormer',-.18,.05,.62,.60,1.19,.20,'rust')
    k.box('Tier2 dormer face',(-.18,1.23,-.27),(.38,.25,.04),'pale')
    k.window(-.18,1.27,-.30,w=.18,h=.10,mat='window')
    k.beam('Tier2 roof brace',(-.61,.92,.56),(.26,1.28,.56),.014,'steel')

def _wall_straight():
    base.RECIPES['Wall_straight']()
    for i in range(5): k.cone('Tier2 wall spike',(-.78+i*.39,.94,0),.045,.20,'steel',8,.008)
    k.beam('Tier2 wall upper brace',(-.92,.78,-.05),(.92,1.10,-.05),.018,'red',True)

def _wall_corner():
    base.RECIPES['Wall_corner']()
    for x,z in [(-.75,.75),(.75,.75),(.75,-.75)]: k.cone('Tier2 corner spike',(x,.94,z),.05,.20,'steel',8,.008)

def _wall_gate():
    base.RECIPES['Wall_gate']()
    k.box('Tier2 gate crest',(0,1.42,-.16),(.60,.28,.04),'red',.008)
    k.beam('Tier2 gate upper cable',(-2.5,1.30,0),(2.5,1.30,0),.018,'silver')

def _wall_tower():
    base.RECIPES['Wall_tower']()
    k.beam('Tier2 tower mast',(0,1.34,.02),(0,1.82,.02),.018,'steel')
    k.banner(0,.02,1.68,.30,.20)

_EXTRA={'Headquarters':_hq,'Farm':_farm,'Sawmill':_sawmill,'Warehouse':_warehouse,
        'SteelMill':_steelmill,'Refinery':_refinery,'Barracks':_barracks,
        'ShootingRange':_range,'VehicleDepot':_depot,'Hospital':_hospital,
        'ResearchLab':_lab,'Embassy':_embassy,'House':_house,
        'Wall_straight':_wall_straight,'Wall_corner':_wall_corner,
        'Wall_gate':_wall_gate,'Wall_tower':_wall_tower}

def _wrap(name):
    return _EXTRA[name]

RECIPES={name:_wrap(name) for name in _EXTRA}
