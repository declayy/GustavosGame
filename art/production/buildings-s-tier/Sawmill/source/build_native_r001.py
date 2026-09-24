"""Render native Sawmill composition anchors (T1, T10) and later tiers.

The family grows from an open saw table with a circular blade into a
self-sufficient mechanized sawmill: saw table, frame saw (Gatter), log and
board stacks, cutting line, saw hall, sorting racks and a log infeed with a
travelling bridge.  Wood dominates, bright cut faces, warning bands and work
lights keep every tier distinguishable.  It stays clearly below the HQ, never
reads as a steel mill (no furnace, no molten glow, no slag), a residential
house, a barracks or an HQ tower.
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


def foundation():
    block("3x3 saw datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    block("Saw yard earth", 0, .05, 1.90, 1.10, .055, .02, "worn", .08)
    box("Sawdust paving", (0, .075, -.30), (2.30, .03, 1.55), "worn", .010)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)
    box("Yard stripe", (0, .082, -1.44), (2.0, .02, .06), "warning", .004)


def gate_marker(z=-1.44):
    box("Saw gate marker", (0, .60, z), (.22, .22, .035), "warning", .004)
    box("Marker post", (0, .42, z), (.05, .20, .05), "steel", .003)


def work_light(x, y, z):
    kit.cyl("Saw work light", (x, y, z), .022, .07, "light", 10)


def log_pile(x, z, layers=3, length=.90):
    for i in range(layers):
        y = .07 + .075 + i * .15
        box("Stacked beam", (x, y, z), (length, .14, .14), "wood", .004)
        box("Stacked beam", (x, y + .075, z + .02), (length * .92, .13, .13), "wood", .004)
    box("Cut face plate", (x + length / 2 + .005, .07 + layers * .15 / 2, z),
        (.02, layers * .15, .12), "cutwood", .002)


def loose_trunk(x1, x2, y, z):
    cable("Loose trunk", (x1, y, z), (x2, y, z), .11, "wood")
    cable("Loose trunk", (x1 + .05, y + .20, z + .12), (x2 - .05, y + .20, z + .12), .10, "wood")


def saw_table(x, z):
    block("Saw table", x, z, .60, .40, .07, .55, "wood", .06)
    box("Table top", (x, .65, z), (.66, .06, .46), "cutwood", .004)
    box("Blade arbor", (x, .74, z), (.08, .22, .08), "steel", .003)
    kit.cyl("Circular saw blade", (x, .88, z), .20, .03, "steel", 24)
    box("Blade guard stripe", (x, .92, z), (.30, .02, .06), "warning", .002)
    work_light(x + .30, .98, z)


def power_module(x, z, h, tier):
    box("Saw power unit", (x, .07 + h/2, z), (.34, h, .30), "repair", .012)
    kit.cyl("Dust vent", (x+.07, .12 + h, z-.02), .035, h*.35, "steel", 12)
    cable("Power feed", (x, .15, z), (x*.4, .20, -1.0), .016, "dark")
    if tier >= 7:
        box("Second power unit", (-x, .07 + h*.8, z*.5), (.24, h*.9, .22), "repair", .010)


def t1_open_saw():
    saw_table(-.30, -.30)
    log_pile(.70, .50)
    loose_trunk(-1.05, -.25, .18, .75)
    box("Gate tally board", (0, .55, -1.44), (.30, .20, .035), "warning", .004)
    box("Open drop void", (-0.30, .30, -0.90), (.50, .45, .04), "dark", .004)


def t2_frame_saw():
    for x in (-.85, .35):
        block("Gatter post", x, -.55, .14, .14, .07, 1.17, "wood", .04)
    box("Gatter top beam", (-.25, 1.30, -.55), (1.34, .10, .12), "wood", .005)
    box("Gatter blade frame", (-.25, .78, -.55), (.05, .95, .04), "steel", .003)
    box("Gatter hazard band", (-.25, 1.18, -.55), (1.20, .08, .10), "warning", .003)
    work_light(-.25, 1.10, -.30)
    log_pile(-.90, .60, layers=2)


def t3_saw_block():
    block("Saw block", .10, .05, 1.30, 1.20, .07, 1.55, "wood", .10)
    block("Block roof", .10, .05, 1.42, 1.30, 1.62, .10, "body", .08)
    box("Saw bay void", (.10, 1.00, .58), (1.06, .92, .05), "dark", .008)
    box("Block lintel", (.10, .98, .60), (1.18, .16, .07), "cutwood", .006)
    box("Block hatch", (.10, .68, .60), (.36, .90, .05), "steel", .004)
    for y in (.66, 1.06, 1.46):
        box("Block window slit", (1.46, y, .05), (.035, .20, .60), "glass", .003)
    work_light(.30, 1.50, .66)
    work_light(-.46, 1.50, .30)
    for x in (-.78, .98):
        block("Block bracing", x, -1.05, .14, .18, .07, 1.48, "steel", .04)


def t4_cutting_line():
    block("Outfeed bed", .10, -1.02, 1.50, .40, .07, .30, "worn", .07)
    for i in range(5):
        x = -.50 + i * .30
        cable("Line roller", (x, .42, -1.19), (x, .42, -.85), .05, "steel")
    box("Roller accent stripe", (.10, .40, -1.24), (1.40, .04, .04), "warning", .002)
    for x in (-.55, .75):
        block("Line gantry post", x, -1.02, .12, .12, .07, 1.43, "wood", .04)
    box("Line gantry beam", (.10, 1.55, -1.02), (1.42, .10, .10), "wood", .004)
    box("Gantry warning stripe", (.10, 1.55, -.965), (1.42, .05, .012), "warning", .002)
    box("Hanging saw blade", (.10, 1.15, -1.02), (.44, .44, .04), "steel", .004)
    box("Blade hub glow", (.10, 1.15, -.995), (.12, .12, .045), "warning", .003)
    cable("Blade hoist", (.10, 1.60, -1.02), (.10, 1.38, -1.02), .020, "dark")
    work_light(.10, 1.44, -.80)
    cable("Line feed", (.10, .30, -.82), (.10, .90, -.40), .016, "dark")


def t5_stack_wing():
    block("Stack wing", -1.02, .62, .80, .70, .07, 1.63, "wood", .08)
    block("Wing roof", -1.02, .62, .88, .78, 1.70, .08, "canvas", .06)
    log_pile(-1.02, .10, layers=2, length=.60)
    box("Tarp cover", (-1.02, 1.30, .80), (.70, .06, .50), "canvas", .004)
    box("Wing cut-face row", (-1.02, 1.00, .26), (.60, .30, .03), "cutwood", .003)
    block("Wing joint", -.55, .55, .16, .22, .07, 1.66, "armor", .05)
    cable("Wing utility run", (-.55, .36, .55), (-.55, 1.20, -.40), .016, "dark")


def t6_saw_hall():
    for x in (-1.05, 1.05):
        block("Hall side wall", x, -.10, .16, 1.60, .07, 1.93, "wood", .05)
    box("Hall roof slab", (0, 2.05, -.10), (2.26, .10, 1.74), "body", .007)
    box("Hall light row", (0, 1.96, -.60), (1.60, .08, .08), "light", .004)
    for x in (-.50, 0, .50):
        work_light(x, 1.88, -.60)
    box("Hall gable stripe", (0, 2.02, -1.00), (2.10, .06, .04), "warning", .003)
    block("Paved transfer bed", -.10, -.55, 1.44, .34, .07, .12, "worn", .07)
    cable("Hall hoist line", (0, 1.95, -.60), (0, 1.20, -.10), .014, "dark")


def t7_guard_corners():
    for x, z in ((-1.16, -1.14), (1.14, -1.14)):
        block("Guard corner", x, z, .40, .40, .07, 2.33, "armor", .07)
        box("Corner hazard band", (x, 2.06, z), (.34, .14, .34), "warning", .005)
    box("Guard base band", (0, .40, -1.12), (2.06, .30, .30), "armor", .08)
    kit.cyl("Dust stack", (.62, 2.30, -.58), .06, .40, "steel", 12)
    box("Dust hood", (.62, 2.12, -.58), (.24, .08, .24), "steel", .004)
    power_module(-.50, -.92, .42, 7)
    box("Dust duct", (.20, 1.60, -1.20), (1.10, .12, .09), "steel", .005)
    cable("Guard trunk", (-.82, .52, .40), (-.40, 1.46, .40), .018, "dark")


def t8_sorting_zone():
    block("Sorting rack block", -.75, .30, .70, 1.10, .07, 2.63, "wood", .08)
    block("Rack cap", -.75, .30, .78, 1.18, 2.70, .08, "body", .06)
    for y in (1.10, 1.70, 2.30):
        box("Sorting shelf void", (-.75, y, .30), (.60, .42, 1.00), "dark", .006)
        box("Sorting shelf", (-.75, y - .24, .30), (.60, .05, 1.00), "cutwood", .003)
    box("Secured facade", (0, 1.00, -1.44), (1.70, .85, .06), "wood", .008)
    for x in (-.60, 0, .60):
        box("Facade post", (x, 1.00, -1.47), (.05, .80, .045), "armor", .004)
    box("Sort light bank", (0, 2.52, -1.22), (1.30, .10, .10), "light", .006)
    for x in (-.40, 0, .40):
        work_light(x, 2.62, -1.30)
    block("Board annex", .55, .80, .55, .40, .07, 1.05, "cutwood", .06)


def t9_closed_shell():
    block("Left stack band", -1.28, -.05, .22, 1.60, .07, 3.13, "armor", .07)
    block("Right stack band", 1.28, -.05, .22, 1.60, .07, 3.13, "armor", .07)
    for x, z in ((-1.12, .70), (1.12, .70), (-1.12, -.70), (1.12, -.70)):
        block("Stack pilaster", x, z, .28, .28, .07, 3.18, "armor", .06)
    block("Sealed gable edge", .10, .78, 1.45, .07, .07, .80, "steel", .05)
    box("Dust vent band", (0, 2.90, .40), (1.30, .08, .18), "steel", .004)
    box("Closed cap band", (0, 3.25, .05), (1.55, .10, 1.35), "wood", .007)
    box("Vent rank", (0, 3.05, .40), (1.20, .10, .14), "steel", .004)


def t10_infeed_store():
    block("Infeed plinth", .10, .10, 1.30, 1.10, 3.00, .45, "wood", .09)
    for z in (-.30, .50):
        box("Infeed rail", (.10, 3.50, z), (1.20, .08, .08), "steel", .004)
    box("Travelling saw bridge", (.10, 3.58, .10), (1.10, .10, .18), "warning", .005)
    box("Bridge hoist block", (.10, 3.48, .10), (.16, .14, .14), "dark", .004)
    cable("Bridge hoist rope", (.10, 3.41, .10), (.10, 3.00, .10), .012, "dark")
    box("Store housing", (.10, 3.45, .10), (.50, .30, .50), "canvas", .008)
    for x in (-.35, .55):
        box("Infeed beacon", (x, 3.52, .30), (.10, .10, .10), "warning", .02)
    box("Gate head bay", (0, 1.42, -1.44), (1.30, .55, .08), "wood", .007)
    box("Gate head plate", (0, 1.58, -1.38), (.36, .26, .035), "warning", .004)


def build(tier):
    collection = kit.begin(f"Sawmill_T{tier}")
    foundation()
    if tier <= 2:
        t1_open_saw()
        if tier >= 2:
            t2_frame_saw()
    else:
        loose_trunk(-.92, -.20, .18, .80)
        log_pile(-.92, .30, layers=2)
        power_module(-.55, -.85, .42, tier)
        gate_marker()
        t2_frame_saw()
        t3_saw_block()
        if tier >= 4:
            t4_cutting_line()
        if tier >= 5:
            t5_stack_wing()
        if tier >= 6:
            t6_saw_hall()
        if tier >= 7:
            t7_guard_corners()
        if tier >= 8:
            t8_sorting_zone()
        if tier >= 9:
            t9_closed_shell()
        if tier >= 10:
            t10_infeed_store()
    return collection


def main():
    extra_materials = [
        ("wood", (.070, .037, .018), (.30, .15, .055), .82, 0, .22),
        ("cutwood", (.16, .10, .045), (.52, .34, .16), .78, 0, .22),
        ("canvas", (.10, .095, .06), (.32, .30, .20), .84, 0, .22),
    ]
    render_family(
        "Sawmill", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-sawmill-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
