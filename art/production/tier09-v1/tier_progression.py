"""Shared deterministic upgrades for visual tiers 5 through 10.

The helper never changes gameplay values.  It adds small, role-specific
readability details inside the established footprint and uses the tier number
to make every later row visibly stronger than the previous row.
"""
import math
import kit as k

def _add(name, step):
    y = 0.04 * (step - 4)
    if name == 'Headquarters':
        k.beam(f'Tier{step} command perimeter',(-1.45,1.45,-1.18),(1.45,1.45,-1.18),.012,'silver',True)
        k.cone(f'Tier{step} crown light',(0,3.02+y,.20),.045,.08,'window',16,.01)
    elif name == 'Farm':
        x = -.70 + (step-5)*.28
        k.box(f'Tier{step} grow rack',(x,.48,.62),(.14,.68,.14),'steel')
        k.box(f'Tier{step} grow lamp',(x,.84,.62),(.18,.035,.18),'window',.003)
    elif name == 'Sawmill':
        x = -.78 + (step-5)*.30
        k.box(f'Tier{step} log cradle',(x,.24,.78),(.20,.08,.24),'wood')
        k.beam(f'Tier{step} log brace',(x-.08,.25,.68),(x+.08,.25,.88),.012,'steel')
    elif name == 'Warehouse':
        x = -.82 + (step-5)*.32
        k.box(f'Tier{step} cargo crate',(x,.22,-1.16),(.22,.22,.22),'rust')
        k.box(f'Tier{step} crate marker',(x,.34,-1.28),(.10,.06,.018),'red',.002)
    elif name == 'SteelMill':
        k.cyl(f'Tier{step} furnace collar',(-.25,2.12+y,.17),.23,.035,'red',20)
        k.cone(f'Tier{step} heat marker',(.56,2.02+y,.33),.04,.08,'window',16,.008)
    elif name == 'Refinery':
        x = -.70 + (step-5)*.25
        k.beam(f'Tier{step} refinery pipe',(x,.92,.26),(x,1.52,.26),.012,'red')
        k.cyl(f'Tier{step} pipe valve',(x,1.52,.26),.04,.025,'silver',16)
    elif name == 'Barracks':
        x = -.98 + (step-5)*.38
        k.beam(f'Tier{step} parade pennant',(x,.98,-.92),(x,1.30,-.92),.011,'steel')
        k.banner(x,-.93,1.23,.14,.10)
    elif name == 'ShootingRange':
        x = -.90 + (step-5)*.36
        k.box(f'Tier{step} range sensor',(x,1.18,.98),(.12,.12,.06),'teal',.004)
    elif name == 'VehicleDepot':
        x = -.72 + (step-5)*.28
        k.cyl(f'Tier{step} service lamp',(x,1.54,-.20),.04,.10,'window',12)
        k.beam(f'Tier{step} service wire',(x,1.45,-.20),(x,1.20,-.20),.008,'silver')
    elif name == 'Hospital':
        x = -.46 + (step-5)*.28
        k.box(f'Tier{step} ward light',(x,1.76,-.33),(.08,.08,.025),'window',.003)
    elif name == 'ResearchLab':
        k.beam(f'Tier{step} lab mast section',(.98,2.26+y,.52),(.98,2.52+y,.52),.011,'silver')
        k.cone(f'Tier{step} lab signal',(.98,2.56+y,.52),.035,.07,'teal',16,.008)
    elif name == 'Embassy':
        x = -.54 + (step-5)*.22
        k.box(f'Tier{step} council light',(x,1.88,-.06),(.08,.08,.025),'window',.003)
    elif name == 'House':
        x = -.62 + (step-5)*.22
        k.box(f'Tier{step} home light',(x,.74,-.61),(.08,.08,.025),'window',.003)
    elif name == 'Wall_straight':
        x = -.70 + (step-5)*.28
        k.cone(f'Tier{step} wall cap',(x,1.30,0),.035,.14,'window',12,.008)
    elif name == 'Wall_corner':
        k.cone(f'Tier{step} corner cap',(.72,1.30,.72),.04,.14,'window',12,.008)
    elif name == 'Wall_gate':
        k.cone(f'Tier{step} gate signal',(0,1.86,0),.045,.08,'window',16,.008)
    elif name == 'Wall_tower':
        k.cone(f'Tier{step} tower signal',(0,2.34+y,.02),.045,.08,'window',16,.008)

def make_recipes(base, tier):
    def recipe(name):
        def build():
            base.RECIPES[name]()
            for step in range(5, tier + 1):
                _add(name, step)
        return build
    return {name: recipe(name) for name in base.RECIPES}
