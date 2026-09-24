"""Render native ResearchLab composition anchors (T1, T10) and later tiers.

The family grows from a sealed laboratory container into a self-sufficient
high-security research centre: clean sealed lab cells, an airlock, filter
stacks and analysis benches.  It stays clearly below the HQ, never reads as a
residential house, a hospital ward, a barracks or a naked factory.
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
    block("3x3 lab datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    block("Lab yard earth", 0, .05, 1.90, 1.10, .055, .02, "worn", .08)
    box("Court paving", (0, .075, -.30), (2.30, .03, 1.55), "worn", .010)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)
    box("Contamination stripe", (0, .082, -1.44), (2.0, .02, .06), "warning", .004)


def gate_marker(z=-1.44):
    box("Lab gate marker", (0, .60, z), (.22, .22, .035), "warning", .004)
    box("Marker post", (0, .42, z), (.05, .20, .05), "steel", .003)


def work_light(x, y, z):
    kit.cyl("Analysis work light", (x, y, z), .022, .07, "light", 10)


def filter_stack(x, y, z, h, r=.035):
    kit.cyl("Filter stack", (x, y + h/2, z), r, h, "steel", 10)
    box("Filter band", (x, y + h + .02, z), (.14, .04, .14), "dark", .004)


def sample_crate(x, z, s):
    box("Reagent crate", (x, .07 + s/2, z), (s, s, s), "reagent", .006)
    box("Crate lid band", (x, .07 + s/2, z + s*.34), (s*.8, s, .012), "dark", .003)


def analysis_bench(x, z, h=.34):
    block("Analysis bench", x, z, .42, .26, .07, h, "labwhite", .05)
    box("Bench top", (x, .07 + h + .02, z), (.36, .035, .18), "steel", .003)
    work_light(x + .26, .07 + h + .22, z)


def power_module(x, z, h, tier):
    box("Sealed power unit", (x, .07 + h/2, z), (.34, h, .30), "repair", .012)
    kit.cyl("Power exhaust", (x+.07, .12 + h, z-.02), .035, h*.45, "steel", 12)
    cable("Power feed", (x, .15, z), (x*.4, .20, -1.0), .016, "dark")
    if tier >= 7:
        box("Second power unit", (-x, .07 + h*.8, z*.5), (.24, h*.9, .22), "repair", .010)


def t1_sealed_shelter():
    block("Lab container", -.38, -.42, 1.06, .92, .07, 1.00, "labwhite", .09)
    block("Container roof", -.38, -.42, 1.16, 1.00, 1.08, .08, "body", .07)
    filter_stack(-.80, 1.16, -.60, .22)
    analysis_bench(.58, -.20)
    sample_crate(-.95, .55, .22)
    power_module(-.55, .90, .42, 1)
    box("Gate warning plate", (0, .55, -1.44), (.30, .20, .035), "warning", .004)
    box("Sealed door void", (-.38, .60, .05), (.34, .72, .03), "dark", .005)


def t2_airlock_cells():
    block("Second lab cell", .55, -.42, 1.02, .88, .07, .92, "labwhite", .08)
    block("Cell roof", .55, -.42, 1.12, .96, 1.00, .07, "body", .06)
    box("Airlock chamber", (0, .42, -.42), (.62, .70, .72), "armor", .01)
    box("Airlock hatch", (0, .60, -.06), (.34, .74, .03), "dark", .005)
    box("Airlock outer frame", (0, .86, -.06), (.72, .12, .05), "steel", .006)
    for x in (-1.18, 1.02):
        box("Expansion scaffold", (x, .38, -.30), (.06, .72, .80), "wood", .008)
    sample_crate(.78, .62, .20)
    analysis_bench(-.70, .30, .30)


def t3_lab_core():
    block("Sealed lab core", .10, .05, 1.30, 1.20, .07, 1.78, "labwhite", .10)
    block("Core roof", .10, .05, 1.42, 1.30, 1.86, .11, "body", .08)
    box("Analysis bay void", (.10, 1.00, .58), (1.06, .92, .05), "dark", .008)
    box("Core lintel", (.10, .98, .60), (1.18, .16, .07), "body", .006)
    box("Core hatch", (.10, .68, .60), (.36, .90, .05), "steel", .004)
    for x in (-.50, .10, .70):
        filter_stack(x, 1.97, -.30, 0.01)
    for y in (.66, 1.06, 1.46):
        box("Core window band", (1.46, y, .05), (.035, .32, .80), "glass", .003)
    work_light(.30, 1.56, .66)
    work_light(1.06, 1.56, -.14)
    work_light(-.46, 1.56, .30)
    for x in (-.78, .98):
        block("Core lab bracing", x, -1.05, .14, .18, .07, 1.48, "steel", .04)


def t4_sample_chamber():
    block("Sample chamber", 1.10, .36, .64, 1.04, .07, 1.32, "labwhite", .08)
    block("Chamber roof", 1.10, .36, .72, 1.12, 1.40, .08, "armor", .07)
    box("Chamber hatch", (1.10, .66, .96), (.34, .82, .045), "steel", .004)
    for z in (-.30, .52):
        box("Quarantine window", (1.36, .82, z), (.035, .32, .20), "glass", .003)
    block("Reagent store", 1.04, -.70, .46, .40, .07, .62, "repair", .06)
    sample_crate(1.30, -.52, .16)
    cable("Sample trunk", (1.10, .30, .06), (1.10, .90, -.60), .016, "dark")


def t5_analysis_wing():
    block("Analysis wing", -1.12, .28, .76, .70, .07, 1.22, "labwhite", .08)
    block("Wing roof", -1.12, .28, .72, .78, 1.30, .08, "body", .06)
    for x in (-1.34, -1.06, -.78):
        box("Wing window", (x, .68, -.08), (.28, .32, .035), "glass", .003)
    block("Wing joint", -.82, .54, .16, .22, .07, 1.66, "armor", .05)
    cable("Wing utility trunk", (-.82, .36, -.08), (-.82, 1.20, -.66), .016, "dark")


def t6_lab_operations():
    block("Analysis floor", .10, .05, 1.44, 1.42, 1.94, .20, "labwhite", .10)
    box("Analysis light row", (.10, 2.12, .24), (1.20, .09, .08), "light", .004)
    for x in (-.30, .10, .50):
        work_light(x, 2.18, -.10)
    block("Sealed service paving", -.10, -.84, 1.44, .34, .07, .16, "worn", .07)
    for z in (-.96, -.72):
        box("Cart ramp", (0, .17, z), (.90, .08, .34), "steel", .005)
    cable("Lab service trunk", (-.82, .42, -.40), (.06, 1.66, -.30), .018, "dark")


def t7_containment_ring():
    for x, z in ((-1.16, -1.14), (1.14, -1.14)):
        block("Containment corner", x, z, .40, .40, .07, 2.24, "armor", .07)
        box("Corner hazard band", (x, 1.32, z), (.34, .14, .34), "warning", .005)
    box("Sealed base band", (0, .40, -1.12), (2.06, .30, .30), "armor", .08)
    for x in (-.68, .62):
        block("Roof filter rail", x, -.58, 1.44, .06, .07, .34, "armor", .05)
    power_module(-.50, -.92, .42, 7)
    box("Filter duct", (.20, .88, -1.36), (1.10, .16, .09), "steel", .005)
    box("Filter duct", (.20, 1.22, -1.36), (1.10, .10, .06), "steel", .004)
    cable("Security trunk", (-.82, .52, .40), (-.40, 1.46, .40), .018, "dark")


def t8_dominant_lab():
    block("Analysis wing extension", -1.40, .36, .16, .56, .07, .92, "labwhite", .06)
    block("Chamber extension", 1.40, .32, .16, .50, .07, .80, "labwhite", .06)
    block("Lab parapet front", .10, -.88, 1.56, .20, 2.20, .30, "labwhite", .08)
    block("Lab parapet side", -.80, .36, .16, 1.18, 2.20, .26, "labwhite", .07)
    box("Secured facade", (0, 1.04, -1.44), (1.70, .88, .06), "labwhite", .008)
    for x in (-.66, 0, .66):
        box("Facade mullion", (x, 1.04, -1.47), (.05, .82, .045), "armor", .004)
    box("Analysis light bank", (0, 2.34, -1.22), (1.30, .10, .10), "light", .006)
    for x in (-.40, 0, .40):
        work_light(x, 2.42, -1.30)
    block("Reagent annex", .30, .70, .62, .46, .07, 1.10, "repair", .07)
    block("Annex roof", .30, .72, .72, .54, 1.17, .09, "body", .05)


def t9_sealed_shell():
    block("Left filter band", -1.44, -.10, .12, 1.30, .07, 3.20, "armor", .07)
    block("Right filter band", 1.38, -.12, .12, 1.36, .07, 3.20, "armor", .07)
    for x, z in ((-1.24, .90), (1.22, .88), (-1.22, -.60), (1.24, -.58)):
        block("Exhaust pilaster", x, z, .30, .30, .07, 3.14, "armor", .06)
    block("Sealed gable edge", .10, .90, 1.50, .07, .07, .84, "steel", .05)
    block("Sealed gable edge", -.88, .90, 1.00, .06, .07, .42, "steel", .04)
    box("Filter vent band", (0, 2.48, .5), (1.40, .08, .20), "steel", .004)
    for x in (-.56, .56):
        block("Exhaust stack", x, -.0, .20, .16, .07, 3.40, "armor", .06)
    box("Sealed cap band", (0, 3.20, .08), (1.60, .10, 1.40), "labwhite", .007)
    box("Vent rank", (0, 3.04, .5), (1.30, .12, .16), "steel", .004)


def t10_analysis_tower():
    block("Crown plinth", .10, .05, 1.50, 1.30, 1.96, .40, "labwhite", .10)
    block("Crown plinth cap", .10, .05, 1.56, 1.36, 2.38, .10, "labwhite", .08)
    block("Analysis tower base", .10, .05, 1.28, 1.22, 2.50, .28, "labwhite", .09)
    block("Tower mid tier", .10, .05, 1.02, 1.02, 2.80, .36, "labwhite", .08)
    block("Tower top tier", .10, .05, .72, .72, 3.18, .30, "armor", .07)
    box("Tower light row", (.10, 3.50, -.30), (.56, .08, .26), "light", .004)
    for x in (-.12, .10, .32):
        work_light(x, 3.58, -.44)
    for x in (-.78, .98):
        block("Strongbox corner", x, -1.35, .26, .26, .07, 3.00, "armor", .06)
    box("Gate head bay", (0, 1.46, -1.44), (1.40, .60, .08), "labwhite", .007)
    box("Gate head plate", (0, 1.64, -1.38), (.40, .30, .035), "warning", .004)
    box("Dual filter crown", (.10, 3.90, .10), (.46, .34, .46), "steel", .008)
    for x in (-.50, .50):
        box("Crown analysis beacon", (x, 3.94, .42), (.10, .14, .10), "warning", .02)


def build(tier):
    collection = kit.begin(f"ResearchLab_T{tier}")
    foundation()
    if tier <= 2:
        t1_sealed_shelter()
        if tier >= 2:
            t2_airlock_cells()
    else:
        analysis_bench(-.18, -.8)
        sample_crate(-.92, .45, .22)
        power_module(-.50, -.92, .42, tier)
        gate_marker()
        t3_lab_core()
        if tier >= 4:
            t4_sample_chamber()
        if tier >= 5:
            t5_analysis_wing()
        if tier >= 6:
            t6_lab_operations()
        if tier >= 7:
            t7_containment_ring()
        if tier >= 8:
            t8_dominant_lab()
        if tier >= 9:
            t9_sealed_shell()
        if tier >= 10:
            t10_analysis_tower()
    return collection


def main():
    extra_materials = [
        ("labwhite", (.28, .30, .31), (.68, .72, .75), .62, .18, .12),
        ("reagent", (.16, .085, .02), (.44, .24, .05), .66, .10, .20),
        ("wood", (.070, .037, .018), (.30, .15, .055), .82, 0, .22),
    ]
    render_family(
        "ResearchLab", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-researchlab-candidate-not-installed",
    )


if __name__ == "__main__":
    main()