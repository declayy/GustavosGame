"""Render native Wall_gate composition anchors (T1, T10) and later tiers.

The family grows from a narrow walled passage into a monumental gatehouse:
flanking cheeks with joint faces at x=+-1.50 on the tier walkway height
(0.80+0.22*(T-1), shared with Wall_straight), open gate leaves, a raised
portcullis, a control chamber above the drive-through, a rear sluice gate,
battlements, murder holes, flank towers and a gatehouse crown with a banner
and a warning beacon.  The 0.9 wide, 0.7 high drive-through (X +-0.45,
Y 0.07-0.77) stays walkably open at every tier and is never built shut.
It stays clearly below the HQ, never reads as a house, a barracks, a naked
factory or an HQ bunker.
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

# Joint convention (compatible with Wall_straight).
OPEN_HALF_X = 0.45   # drive-through half width -> 0.9 open
OPEN_BOTTOM = 0.07   # passage floor
OPEN_TOP = 0.77      # 0.7 above the floor, never built shut


def walkway(tier):
    """Walkway top for a tier; joint faces at x=+-1.50 hold this height."""
    return 0.80 + 0.22 * (tier - 1)


def foundation():
    block("3x3 gate datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    box("Passage paving", (0, .056, 0), (.96, .024, 2.90), "worn", .008)
    for sx in (-1, 1):
        box("Gate yard earth", (sx * 1.05, .06, .90), (.70, .02, .90), "worn", .008)
        box("Gate yard earth", (sx * 1.05, .06, -.90), (.70, .02, .90), "worn", .008)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)
    for z in (-1.44, 1.44):
        box("Passage warning stripe", (0, .075, z), (.96, .02, .06), "warning", .004)
    for sx in (-.60, .60):
        for z in (-1.40, 1.40):
            box("Entry marker post", (sx, .30, z), (.06, .50, .06), "steel", .006)
            box("Entry marker cap", (sx, .56, z), (.09, .05, .09), "warning", .004)


def work_light(x, y, z):
    kit.cyl("Gate work light", (x, y, z), .022, .07, "light", 10)


def cheeks(tier):
    """Gatehouse cheeks (X +-0.45..+-0.80) plus joint walls out to x=+-1.50.

    Both hold exactly the tier walkway height; only the central crown
    (width <= 1.6) may rise above it.
    """
    w = walkway(tier)
    h = w - .06
    for sx in (-1, 1):
        block("Gate cheek", sx * .625, 0, .35, 1.0, .06, h, "palestone", .06)
        block("Joint wall", sx * 1.15, 0, .70, .60, .06, h, "body", .05)
        box("Walkway deck seam", (sx * 1.15, w - .02, 0), (.66, .03, .56),
            "worn", .004)


def base_lintel():
    # Lintel bottom (0.77) clears the drive-through; faces stay proud of
    # the cheeks so no plane is coplanar.
    box("Gate lintel", (0, .865, 0), (1.66, .19, 1.06), "armor", .01)
    box("Lintel chevron", (0, .865, -.535), (.50, .08, .02), "warning", .003)
    work_light(-.70, .90, -.40)
    work_light(.70, .90, -.40)


def t1_crest():
    box("T1 gate crest", (0, 1.01, 0), (1.20, .09, .60), "palestone", .01)
    for sx in (-.625, .625):
        box("T1 warning stud", (sx, .60, -.51), (.12, .12, .03), "warning", .003)
    kit.cyl("T1 gate lamp", (0, 1.10, 0), .022, .07, "light", 10)


def t2_frame():
    for sx in (-.55, .55):
        box("Frame post", (sx, .635, 0), (.12, 1.13, 1.10), "gatewood", .01)
        box("Frame post strap", (sx, .90, -.56), (.14, .10, .03), "steel", .003)
    box("Frame top beam", (0, 1.255, 0), (1.34, .10, 1.10), "gatewood", .01)
    box("Frame light strip", (0, 1.255, -.56), (.60, .05, .02), "light", .002)
    box("Frame warning cap", (0, 1.32, -.40), (.20, .06, .20), "warning", .004)


def t3_arch():
    for sx in (-.66, .66):
        box("Arch pilaster", (sx, .80, -.56), (.20, 1.46, .14), "palestone", .01)
    box("Arch band", (0, 1.58, -.56), (1.52, .14, .14), "armor", .01)
    box("Arch keystone", (0, 1.62, -.60), (.18, .22, .10), "warning", .005)
    box("Arch slit glass", (0, 1.30, -.575), (.16, .20, .03), "glass", .003)


def t4_gates():
    for sx in (-.70, .70):
        box("Open gate leaf", (sx, .415, -.645), (.40, .69, .05), "gatewood", .008)
        box("Leaf steel band", (sx, .55, -.675), (.40, .06, .02), "steel", .002)
        box("Leaf hinge", (sx * .74, .50, -.64), (.06, .30, .06), "steel", .006)
    box("Portcullis housing", (0, 1.30, -.58), (1.10, .30, .12), "armor", .01)
    for x in (-.36, -.18, 0, .18, .36):
        box("Raised portcullis bar", (x, .99, -.60), (.05, .38, .06), "steel", .004)
    for y in (.90, 1.08):
        box("Portcullis rail", (0, y, -.60), (.85, .05, .07), "steel", .003)
    box("Housing chevron", (0, 1.30, -.645), (.50, .08, .02), "warning", .003)
    work_light(0, 1.50, -.58)


def t5_posts():
    for sx in (-.78, .78):
        box("Corner post", (sx, .975, -.45), (.16, 1.81, .16), "armor", .01)
        box("Post warning cap", (sx, 1.80, -.45), (.18, .08, .18), "warning", .004)
        box("Deck edge light", (sx * 1.47, 1.55, -.31), (.30, .06, .03),
            "light", .002)
    cable("Gate service trunk", (-.78, .60, -.30), (-.30, 1.20, -.50), .016, "dark")


def t6_watchroom():
    box("Control room floor", (0, 1.35, 0), (1.66, .10, 1.06), "body", .01)
    box("Control front wall", (0, 1.67, -.40), (1.66, .55, .16), "palestone", .01)
    box("Control back wall", (0, 1.67, .40), (1.66, .55, .16), "palestone", .01)
    for x in (-.50, 0, .50):
        box("Control slit front", (x, 1.70, -.49), (.18, .12, .03), "glass", .003)
        box("Control slit back", (x, 1.70, .49), (.18, .12, .03), "glass", .003)
    for sx in (-.70, .70):
        box("Control side wall", (sx, 1.67, 0), (.26, .55, .80), "palestone", .01)
    box("Control roof", (0, 2.00, 0), (1.76, .10, 1.12), "armor", .01)
    for sx in (-.50, .50):
        kit.cyl("Control vent", (sx, 2.09, .20), .060, .08, "steel", 12)
    box("Control beacon base", (0, 2.075, -.40), (.16, .05, .16), "warning", .004)
    box("Control beacon", (0, 2.10, -.40), (.12, .10, .12), "light", .004)
    for sx in (-1.15, 1.15):
        box("Control cab", (sx, 1.25, -.37), (.30, .50, .16), "gatewood", .008)
        box("Cab slit", (sx, 1.35, -.46), (.16, .10, .03), "glass", .003)
        box("Cab warning dot", (sx, 1.10, -.46), (.08, .08, .03), "warning", .003)


def t7_band():
    box("Upper front panel", (0, 2.20, -.35), (1.50, .44, .30), "body", .01)
    box("Upper warning trim", (0, 2.36, -.51), (.90, .08, .03), "warning", .003)
    box("Upper light row", (0, 2.10, -.51), (.70, .06, .03), "light", .002)
    for sx in (-1.15, 1.15):
        box("Joint steel strip", (sx, 1.60, -.33), (.50, .90, .08), "armor", .006)
        work_light(sx, 1.30, -.38)


def t8_sluice():
    for sx in (-.55, .55):
        box("Sluice post", (sx, 1.10, .58), (.12, 2.06, .14), "gatewood", .01)
    box("Sluice top beam", (0, 2.18, .58), (1.34, .10, .14), "gatewood", .01)
    for sx in (-.70, .70):
        box("Sluice open leaf", (sx, .415, .72), (.40, .69, .05), "gatewood", .008)
        box("Sluice leaf band", (sx, .55, .75), (.40, .06, .02), "steel", .002)
    box("Sluice chevron", (0, 2.18, .66), (.50, .07, .02), "warning", .003)
    for sx in (-.70, .70):
        box("Merlon support", (sx, 2.26, -.42), (.14, .42, .14), "palestone", .008)
    box("Merlon rail", (0, 2.50, -.42), (1.50, .12, .16), "palestone", .008)
    for x in (-.64, -.32, 0, .32, .64):
        box("Merlon", (x, 2.70, -.42), (.16, .30, .16), "palestone", .008)
    box("Merlon light strip", (0, 2.50, -.51), (.90, .05, .02), "light", .002)
    for x in (-.50, 0, .50):
        box("Murder hole", (x, 2.02, -.62), (.20, .18, .32), "armor", .008)
        box("Pour slit", (x, 1.92, -.70), (.12, .04, .10), "dark", .002)
        box("Murder hole cap", (x, 2.12, -.62), (.22, .04, .34), "warning", .003)


def t9_towers():
    for sx in (-.625, .625):
        box("Flank tower", (sx, 2.65, 0), (.45, 1.30, 1.10), "palestone", .02)
        box("Tower cap", (sx, 3.35, 0), (.53, .12, 1.18), "armor", .01)
        box("Tower warning band", (sx, 3.10, 0), (.55, .08, 1.20), "warning", .004)
        box("Tower slit", (sx, 2.90, -.56), (.14, .30, .03), "glass", .003)
        box("Tower steel corner", (sx, 2.40, -.56), (.47, .50, .04), "steel", .004)
        work_light(sx, 3.48, 0)


def t10_crown():
    box("Crown base", (0, 2.90, 0), (1.20, .80, .95), "body", .02)
    box("Crown mid tier", (0, 3.50, 0), (.95, .50, .80), "palestone", .02)
    box("Crown top tier", (0, 3.86, 0), (.70, .32, .65), "armor", .015)
    box("Crown cap", (0, 4.05, 0), (.78, .08, .73), "steel", .008)
    box("Crown light row", (0, 3.86, -.34), (.50, .07, .03), "light", .002)
    for sx in (-.40, .40):
        box("Crown warning stud", (sx, 3.30, -.49), (.10, .10, .03), "warning", .003)
    kit.cyl("Banner pole", (0, 3.75, -.45), .020, .60, "steel", 10)
    kit.banner(.14, -.45, 3.80, .40, .20)
    box("Beacon base", (-.25, 4.095, 0), (.14, .03, .14), "warning", .004)
    box("Crown warning beacon", (-.25, 4.115, 0), (.10, .05, .10), "light", .004)


def build(tier):
    collection = kit.begin(f"Wall_gate_T{tier}")
    foundation()
    cheeks(tier)
    base_lintel()
    t1_crest()
    if tier >= 2:
        t2_frame()
    if tier >= 3:
        t3_arch()
    if tier >= 4:
        t4_gates()
    if tier >= 5:
        t5_posts()
    if tier >= 6:
        t6_watchroom()
    if tier >= 7:
        t7_band()
    if tier >= 8:
        t8_sluice()
    if tier >= 9:
        t9_towers()
    if tier >= 10:
        t10_crown()
    return collection


def main():
    extra_materials = [
        ("gatewood", (.070, .037, .018), (.30, .15, .055), .82, 0, .22),
        ("palestone", (.10, .105, .098), (.30, .295, .27), .85, 0, .22),
    ]
    render_family(
        "Wall_gate", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-wall_gate-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
