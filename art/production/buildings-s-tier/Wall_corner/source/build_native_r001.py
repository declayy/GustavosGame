"""Render native Wall_corner composition anchors (T1, T10) and later tiers.

The family is the L-shaped corner node of the wall, coordinate-compatible
with Wall_straight: two 0.6 thick wall arms (X arm x -1.50..0 at z=0,
Z arm z 0..+1.50 at x=0) plus a 0.9x0.9 corner pillar at the origin.
It grows from a braced timber corner into a heavy armored corner node
with a tower approach and hood; it never reads as a gatehouse, a
freestanding tower or an HQ.

Joint convention (compatible with Wall_straight):
  walkway(tier) = 0.80 + 0.22 * (tier - 1)  (walkway surface = joint top)
  crown target  = walkway + 0.35 (capped by tier heightWorld at low tiers)
  joint faces at x=-1.50 (X arm) and z=+1.50 (Z arm), tile edge.
  Joint profile, 0.60 wide: wall body y 0.07..walkway, outer parapet
  (0.15 wide) walkway..crown, inner curb (0.15 wide) walkway..walkway+0.10,
  deck flush with walkway.

Per-tier numbers (walkway / crown built / max height):
  T1 0.80 / 1.00 / 1.00   T2 1.02 / 1.20 / 1.20   T3 1.24 / 1.59 / 1.60
  T4 1.46 / 1.70 / 1.70   T5 1.68 / 1.85 / 1.85   T6 1.90 / 2.10 / 2.10
  T7 2.12 / 2.47 / 2.50   T8 2.34 / 2.69 / 2.90   T9 2.56 / 2.91 / 3.40
  T10 2.78 / 3.13 / 3.90 (tower hood)
Bounds: everything inside +/-1.47 and y >= 0 with max <= heightWorld + .07;
only the two joint end faces reach exactly +/-1.50 (render assert: 1.501).
"""
from __future__ import annotations

import importlib.util
import json
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
FAMILIES = HERE.parents[1]
sys.path.insert(0, str(FAMILIES))
from native_builder import (block, box, cable, recalc_normals, render_family,
                            sha, shared)  # noqa: E402
import kit  # noqa: E402

REVISION = HERE.parent / "revisions/r001"

TIER_HEIGHTS = {
    1: 1.00, 2: 1.20, 3: 1.60, 4: 1.70, 5: 1.85,
    6: 2.10, 7: 2.50, 8: 2.90, 9: 3.40, 10: 3.90,
}
WALL_BOTTOM = 0.07
ARM = 1.50
THICK = 0.60
PILLAR = 0.90


def walkway(tier):
    return 0.80 + 0.22 * (tier - 1)


def parapet_h(tier):
    return min(0.35, TIER_HEIGHTS[tier] - walkway(tier))


def crown_top(tier):
    return walkway(tier) + parapet_h(tier)


def arm_material(tier):
    return "wood" if tier <= 2 else "body"


def pillar_material(tier):
    if tier <= 2:
        return "wood"
    if tier <= 5:
        return "concrete" if tier >= 4 else "body"
    return "body"


def foundation():
    block("Corner datum X", -0.735, 0, 1.47, 0.72, 0, .055, "foundation", .09)
    block("Corner datum Z", 0, 0.735, 0.72, 1.47, 0, .055, "foundation", .09)
    block("Corner datum pad", 0, 0, 1.02, 1.02, 0, .055, "foundation", .09)
    box("Corner yard wear", (0, .062, .30), (1.10, .02, 1.10), "worn", .008)
    for x in (-1.30, 1.30):
        for z in (-1.30, 1.30):
            if abs(x) + abs(z) > 2.0:
                continue
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)
    box("Corner hazard stripe", (-.70, .066, -1.40), (.90, .02, .06), "warning", .004)


def work_light(x, y, z):
    kit.cyl("Walkway work light", (x, y, z), .022, .06, "light", 10)


def wall_arms(tier):
    w = walkway(tier)
    ph = parapet_h(tier)
    ch = min(0.10, TIER_HEIGHTS[tier] - w)
    mat = arm_material(tier)
    deck = "wood" if tier <= 2 else "steel"
    # Wall bodies: tops flush with the walkway (joint faces at tile edge).
    block("Wall arm X", -0.75, 0, ARM, THICK, WALL_BOTTOM, w - WALL_BOTTOM, mat, .10)
    block("Wall arm Z", 0, 0.75, THICK, ARM, WALL_BOTTOM, w - WALL_BOTTOM, mat, .10)
    # Outer parapets (south of X arm, east of Z arm) up to the crown.
    block("Parapet X outer", -0.75, -0.225, ARM, 0.15, w, ph, mat, .05)
    block("Parapet Z outer", 0.225, 0.75, 0.15, ARM, w, ph, mat, .05)
    # Inner curbs (low, part of the joint profile).
    block("Curb X inner", -0.75, 0.225, ARM, 0.15, w, ch, mat, .04)
    block("Curb Z inner", -0.225, 0.75, 0.15, ARM, w, ch, mat, .04)
    # Decks flush with the walkway between parapet and curb.
    block("Deck X", -0.75, 0, ARM, 0.30, w - .03, .03, deck, .02)
    block("Deck Z", 0, 0.75, 0.30, ARM, w - .03, .03, deck, .02)


def corner_pillar(tier):
    h = TIER_HEIGHTS[tier]
    block("Corner pillar", 0, 0, PILLAR, PILLAR,
          WALL_BOTTOM, h - WALL_BOTTOM, pillar_material(tier), .10)


def t1_timber_stakes():
    h = TIER_HEIGHTS[1]
    for x in (-.33, .33):
        for z in (-.33, .33):
            box("Corner stake", (x, WALL_BOTTOM + (h - WALL_BOTTOM) / 2, z),
                (.09, h - WALL_BOTTOM, .09), "wood", .008)
    box("Pillar warning band", (0, .70, 0), (.94, .10, .94), "warning", .008)
    cable("Brace X south", (-1.20, .50, -.20), (-.20, .90, -.20), .030, "wood")
    cable("Brace Z west", (-.20, .50, 1.20), (-.20, .90, .20), .030, "wood")
    box("Torch post", (.55, .495, .55), (.05, .85, .05), "wood", .006)
    work_light(.55, .945, .55)


def t2_corner_bond():
    cable("Diagonal bond south", (-1.30, .60, -.20), (-.10, 1.05, -.20), .032, "wood")
    cable("Diagonal bond west", (-.20, .60, 1.30), (-.20, 1.05, .10), .032, "wood")
    for i, (x, z) in enumerate(((-1.05, -.22), (-.60, -.22), (-.22, .60), (-.22, 1.05))):
        box(f"Bond stake {i+1}", (x, .42, z), (.08, .70, .08), "wood", .006)
    box("Bond warning band", (0, .95, 0), (.94, .08, .94), "warning", .006)
    box("Bond beacon plate", (-.75, 1.10, -.335), (.30, .10, .03), "warning", .004)


def t3_stone_courses():
    box("Stone cladding X", (-.75, .45, -.335), (1.44, .70, .07), "body", .008)
    box("Stone cladding Z", (.335, .45, .75), (.07, .70, 1.44), "body", .008)
    for x, z in ((-.40, -.40), (.40, -.40), (-.40, .40), (.40, .40)):
        box("Pillar steel shoe", (x, .28, z), (.14, .42, .14), "steel", .006)
    box("Pillar cap band T3", (0, 1.50, 0), (.94, .08, .94), "steel", .006)
    box("Walkway lamp south", (0, 1.40, -.48), (.10, .10, .06), "light", .004)
    box("Walkway lamp east", (.48, 1.40, 0), (.06, .10, .10), "light", .004)


def t4_concrete_core():
    box("Concrete cap slab", (0, 1.66, 0), (1.00, .08, 1.00), "concrete", .008)
    for x, z in ((-.45, 0), (.45, 0), (0, -.45), (0, .45)):
        box("Core warning strip", (x, 1.25, z), (.07, .50, .07), "warning", .004)
    box("Core lamp south", (0, 1.50, -.48), (.12, .08, .05), "light", .004)
    box("Core lamp east", (.48, 1.50, .30), (.05, .08, .12), "light", .004)


def t5_ring_beam():
    box("Iron ring beam", (0, 1.65, 0), (1.00, .10, 1.00), "steel", .008)
    cable("Tie rod X", (-1.35, 1.50, .10), (-.10, 1.50, .10), .020, "steel")
    cable("Tie rod Z", (-.10, 1.50, 1.35), (-.10, 1.50, .10), .020, "steel")
    box("Tie plate X", (-1.30, 1.50, .10), (.06, .12, .12), "warning", .004)
    box("Tie plate Z", (-.10, 1.50, 1.30), (.12, .12, .06), "warning", .004)
    box("Ring lamp", (-.55, 1.76, .30), (.10, .06, .10), "light", .004)


def t6_walkway_ring():
    w = walkway(6)
    block("Corner platform", -.60, .60, .60, .60, w - .03, .03, "steel", .02)
    block("Platform edge curb", -.60, .975, .60, .15, w, .15, "body", .03)
    block("Platform side curb", -.975, .60, .15, .60, w, .15, "body", .03)
    for x, z in ((-.85, .85), (-.35, .85), (-.85, .35)):
        box("Platform rail post", (x, w + .075, z), (.05, .15, .05), "steel", .004)
    box("Ring light bar", (-.60, w + .10, .60), (.40, .05, .08), "light", .004)
    box("Ring warning edge", (-.60, w + .015, .30), (.60, .03, .04), "warning", .003)


def t7_buttress():
    for x, z, sx, sz in ((0, -.60, .30, .30), (.60, 0, .30, .30)):
        block("Buttress lower", x, z, sx, sz, WALL_BOTTOM, 1.80, "body", .08)
        block("Buttress upper", x, z, sx - .10, sz - .10, WALL_BOTTOM, 2.23, "body", .06)
    box("Steel corner cap", (0, 2.46, 0), (.96, .08, .96), "steel", .008)
    box("Cap hazard edge", (0, 2.30, -.47), (.90, .08, .04), "warning", .004)
    box("Cap lamp east", (.47, 2.30, .40), (.04, .08, .12), "light", .004)


def t8_armor_corner():
    box("Armor plate south", (0, 1.80, -.47), (.94, 1.60, .06), "armor", .008)
    box("Armor plate east", (.47, 1.80, 0), (.06, 1.60, .94), "armor", .008)
    box("Crown band X", (-.75, 2.72, -.225), (1.50, .06, .17), "steel", .006)
    box("Crown band Z", (.225, 2.72, .75), (.17, .06, 1.50), "steel", .006)
    box("Corner beacon south", (0, 2.70, -.50), (.12, .10, .06), "warning", .004)
    box("Corner beacon east", (.50, 2.70, 0), (.06, .10, .12), "light", .004)


def t9_stone_crown():
    box("Coping X", (-.75, 2.95, -.225), (1.50, .08, .19), "concrete", .008)
    box("Coping Z", (.225, 2.95, .75), (.19, .08, 1.50), "concrete", .008)
    box("Crown collar", (0, 3.225, 0), (1.00, .25, 1.00), "body", .010)
    box("Collar hazard band", (0, 3.10, 0), (1.02, .07, 1.02), "warning", .005)
    box("Crown light row", (-.60, 3.00, -.225), (.80, .06, .08), "light", .004)
    box("Postament lamp", (.30, 3.20, -.51), (.10, .08, .05), "light", .004)


def t10_tower_hood():
    box("Tower collar", (0, 3.375, 0), (1.00, .15, 1.00), "armor", .010)
    block("Tower shaft", 0, 0, .70, .70, 3.45, .30, "body", .06)
    block("Tower hood", 0, 0, 1.00, 1.00, 3.75, .13, "armor", .02)
    box("Hood drip edge", (0, 3.76, 0), (1.04, .04, 1.04), "dark", .005)
    box("Tower beacon south", (0, 3.60, -.38), (.12, .10, .06), "warning", .004)
    box("Tower beacon east", (.38, 3.60, 0), (.06, .10, .12), "light", .004)
    box("Hood lamp row", (0, 3.70, -.36), (.50, .06, .06), "light", .004)


def build(tier):
    collection = kit.begin(f"Wall_corner_T{tier}")
    foundation()
    wall_arms(tier)
    corner_pillar(tier)
    if tier >= 1:
        t1_timber_stakes()
    if tier >= 2:
        t2_corner_bond()
    if tier >= 3:
        t3_stone_courses()
    if tier >= 4:
        t4_concrete_core()
    if tier >= 5:
        t5_ring_beam()
    if tier >= 6:
        t6_walkway_ring()
    if tier >= 7:
        t7_buttress()
    if tier >= 8:
        t8_armor_corner()
    if tier >= 9:
        t9_stone_crown()
    if tier >= 10:
        t10_tower_hood()
    return collection


def main():
    extra_materials = [
        ("wood", (.070, .037, .018), (.30, .15, .055), .82, 0, .22),
        ("concrete", (.10, .10, .10), (.36, .36, .345), .85, 0, .20),
    ]
    render_family(
        "Wall_corner", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-wall-corner-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
