"""Render native Hospital composition anchors (T1, T10) and later tiers.

The family grows from a converted treatment shelter into a self-sufficient
fortress clinic: a pale medical core, a manned admission front, a closed side
isolation wing and a supply/energy annex.  It must never read as an HQ bunker,
a barracks, a residential house or a naked factory.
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

PALE = (.52, .53, .46)
DOOR_STEP = .07


def foundation():
    block("3x3 treatment datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    block("Treatment yard earth", 0, .05, 1.90, 1.10, .055, .02, "worn", .08)
    box("Court paving", (0, .075, -.30), (2.30, .03, 1.55), "worn", .010)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)


def admission_marker(z=-1.44):
    box("Red admission marker", (0, .60, z), (.24, .22, .035), "red", .004)
    box("Marker post", (0, .42, z), (.05, .20, .05), "steel", .003)


def work_light(x, y, z):
    kit.cyl("Warm work light", (x, y, z), .022, .07, "light", 10)


def energy_module(x, z, h, tier):
    box("Energy module body", (x, .07 + h/2, z), (.34, h, .30), "repair", .012)
    kit.cyl("Generator exhaust", (x+.07, .12 + h, z-.02), .035, h*.45, "steel", 12)
    cable("Power feed", (x, .15, z), (x*.4, .20, -1.0), .016, "dark")
    if tier >= 7:
        box("Second energy module", (-x, .07 + h*.8, z*.5), (.24, h*.9, .22), "repair", .010)


def bench(x, z, h=.34):
    block("Treatment bench", x, z, .40, .26, .07, h, "pale", .05)
    box("Bench pad", (x, .07 + h + .02, z), (.34, .035, .18), "pale", .003)
    work_light(x + .26, .07 + h + .22, z)


def med_box(x, z, s):
    box("Medical box", (x, .07 + s/2, z), (s, s, s), "pale", .006)
    box("Box strap", (x, .07 + s/2, z + s*.34), (s*.7, s, .012), "red", .003)


def t1_open_station():
    for x in (-.50, .50):
        for z in (-1.05, -.15, .55):
            box("Salvaged shelter post", (x, .55, z), (.09, 1.0, .09), "wood", .012)
        cable("Shelter ridge", (x, 1.10, -1.10), (x, 1.10, .60), .028, "steel")
    for z in (-1.02, .52):
        cable("Shelter tie", (-.50, 1.12, z), (.50, 1.12, z), .022, "steel")
    box("Canopy roof", (0, 1.14, -.22), (1.30, .06, 1.84), "canvas", .02)
    bench(.18, -.62)
    med_box(-.92, .45, .22)
    med_box(-1.08, .68, .24)
    energy_module(-.50, -.92, .42, 1)
    admission_marker()
    box("Open admission floor", (0, .075, -1.05), (.90, .04, .50), "worn", .008)


def t2_admission_porch():
    block("Closed treatment room", -.72, -.52, 1.00, .90, .07, 1.28, "pale", .08)
    block("Room roof", -.72, -.50, 1.10, .98, 1.35, .10, "body", .07)
    box("Room door", (-.72, .66, -.92), (.34, .88, .045), "steel", .005)
    box("Door frame", (-.72, .66, -.96), (.40, 1.04, .06), "steel", .006)
    for x in (-1.04, -.40):
        block("Vent shaft", x, .14, .10, .12, .07, 1.0, "steel", .03)
    block("Fixed porch base", .34, -1.10, 1.24, .34, .07, .30, "body", .06)
    box("Porch edge", (.34, .40, -1.12), (1.02, .10, .06), "armor", .005)
    box("Waiting bench", (.52, .32, -.86), (.32, .08, .18), "wood", .004)
    box("Planned wing frame", (.70, .16, -.20), (.05, .24, .70), "wood", .004)
    box("Planned wing frame", (.70, .16, .55), (.05, .24, .18), "wood", .004)
    box("Planned wing frame", (.92, .16, .20), (.05, .24, .30), "wood", .004)


def t3_treatment_core():
    block("Treatment core", .10, .05, 1.30, 1.20, .07, 1.72, "pale", .10)
    block("Core roof", .10, .05, 1.42, 1.30, 1.80, .11, "body", .08)
    box("Operating bay void", (.10, .98, .60), (1.06, .90, .05), "dark", .008)
    box("Core lintel", (.10, .96, .62), (1.18, .16, .07), "body", .006)
    box("Core door", (.10, .68, .60), (.36, .90, .05), "steel", .004)
    for y in (.62, .98, 1.34):
        box("Core window band", (1.46, y, .05), (.035, .30, .80), "glass", .003)
    work_light(.30, 1.52, .66)
    work_light(1.06, 1.52, -.14)
    work_light(-.46, 1.52, .30)
    for x in (-.78, .62):
        block("Core corner bracing", x, -1.05, .14, .18, .07, 1.42, "steel", .04)


def t4_isolation_wing():
    block("Isolation wing", 1.10, .34, .62, 1.06, .07, 1.30, "body", .08)
    block("Isolation roof", 1.10, .34, .70, 1.14, 1.37, .09, "armor", .07)
    box("Isolation door", (1.10, .66, .94), (.34, .84, .045), "steel", .004)
    block("Isolation vent stack", 1.10, -.12, .14, .14, .07, 1.10, "steel", .03)
    for z in (-.20, .56):
        box("Sealed wing window", (1.36, .82, z), (.035, .34, .20), "glass", .003)
    cable("Isolation supply trunk", (1.10, .30, .10), (1.10, 1.06, -.18), .016, "dark")


def t5_ward_wing():
    block("Ward wing", -1.12, .26, .74, .70, .07, 1.18, "pale", .08)
    block("Ward roof", -1.12, .26, .72, .78, 1.25, .08, "body", .06)
    for x in (-1.34, -1.06, -.78):
        box("Ward window", (x, .66, -.10), (.28, .32, .035), "glass", .003)
    block("Ward joint", -.82, .52, .16, .22, .07, 1.62, "armor", .05)
    cable("Ward utility trunk", (-.82, .34, -.10), (-.82, 1.16, -.66), .016, "dark")


def t6_clinic_operations():
    block("Operating floor", .10, .05, 1.44, 1.42, 1.88, .20, "body", .10)
    box("Operating light row", (.10, 2.06, .24), (1.20, .09, .08), "light", .004)
    for x in (-.30, .10, .50):
        work_light(x, 2.12, -.10)
    block("Service paving", -.10, -.84, 1.44, .34, .07, .16, "worn", .07)
    for z in (-.96, -.72):
        box("Bedload ramp", (0, .17, z), (.90, .08, .34), "steel", .005)
    cable("Clinical trunk", (-.82, .40, -.40), (.06, 1.60, -.30), .018, "dark")


def t7_fortified_clinic():
    for x, z in ((-1.16, -1.14), (1.14, -1.14)):
        block("Heavy corner shield", x, z, .40, .40, .07, 2.20, "armor", .07)
        box("Shield armor band", (x, 1.30, z), (.34, .14, .34), "steel", .005)
    block("Armored base band", 0, -1.12, 2.06, .30, .07, .55, "armor", .08)
    for x in (-.68, .62):
        block("Roof edge bolster", x, -.58, 1.44, .06, .07, .34, "armor", .05)
    energy_module(-.50, -.92, .42, 7)
    box("Supply duct", (.20, .85, -1.36), (1.10, .16, .09), "steel", .005)
    box("Supply duct", (.20, 1.18, -1.36), (1.10, .10, .06), "steel", .004)
    cable("Security trunk", (-.82, .50, .40), (-.40, 1.40, .40), .018, "dark")


def t8_dominant_clinic():
    block("Ward wing extension", -1.40, .34, .16, .58, .07, .90, "pale", .06)
    block("Isolation extension", 1.40, .30, .16, .50, .07, .78, "body", .06)
    block("Clinic parapet front", .10, -.88, 1.56, .20, 2.14, .30, "pale", .08)
    block("Clinic parapet side", -.80, .34, .16, 1.18, 2.14, .26, "pale", .07)
    box("Secured facade", (0, 1.02, -1.44), (1.70, .86, .06), "pale", .008)
    for x in (-.66, 0, .66):
        box("Facade mullion", (x, 1.02, -1.47), (.05, .80, .045), "armor", .004)
    box("Operating light bank", (0, 2.28, -1.22), (1.30, .10, .10), "light", .006)
    for x in (-.40, 0, .40):
        work_light(x, 2.36, -1.30)
    block("Supply annex", .30, .70, .62, .46, .07, 1.06, "repair", .07)
    block("Annex roof", .30, .72, .72, .54, 1.12, .09, "body", .05)


def t9_sealed_shell():
    block("Left armor band", -1.44, -.10, .12, 1.30, .07, 3.10, "armor", .07)
    block("Right armor band", 1.38, -.12, .12, 1.36, .07, 3.10, "armor", .07)
    for x, z in ((-1.24, .90), (1.22, .88), (-1.22, -.60), (1.24, -.58)):
        block("Wing heavy corner", x, z, .30, .30, .07, 3.05, "armor", .06)
    block("Sealed gable edge", .10, .90, 1.50, .07, .07, .8, "steel", .05)
    block("Sealed gable edge", -.88, .90, 1.00, .06, .07, .40, "steel", .04)
    box("Armored vent band", (0, 2.40, .5), (1.40, .08, .20), "steel", .004)
    for x in (-.56, .56):
        block("Supply riser", x, -.0, .20, .16, .07, 3.30, "armor", .06)
    box("Sealed cap band", (0, 3.10, .08), (1.60, .10, 1.40), "body", .007)
    box("Vent rank", (0, 2.96, .5), (1.30, .12, .16), "steel", .004)


def t10_fortress_clinic():
    block("Crown plinth", .10, .05, 1.50, 1.30, 1.90, .40, "pale", .10)
    block("Crown plinth cap", .10, .05, 1.56, 1.36, 2.32, .10, "body", .08)
    block("Clinic crown base", .10, .05, 1.30, 1.24, 2.44, .26, "pale", .09)
    block("Crown mid tier", .10, .05, 1.06, 1.06, 2.72, .34, "pale", .08)
    block("Crown top tier", .10, .05, .76, .76, 3.08, .26, "armor", .07)
    box("Crown light row", (.10, 3.36, -.30), (.60, .08, .26), "light", .004)
    for x in (-.14, .10, .34):
        work_light(x, 3.44, -.44)
    for x in (-.78, .98):
        block("Tract corner pillar", x, -1.35, .26, .26, .07, 2.9, "armor", .06)
    box("Admission head bay", (0, 1.42, -1.44), (1.40, .60, .08), "pale", .007)
    box("Head bay sign plate", (0, 1.60, -1.38), (.40, .30, .035), "red", .004)
    for x in (-.50, .50):
        box("Crown work beacon", (x, 3.42, .42), (.10, .14, .10), "warning", .02)


def build(tier):
    collection = kit.begin(f"Hospital_T{tier}")
    foundation()
    if tier <= 2:
        t1_open_station()
        if tier >= 2:
            t2_admission_porch()
    else:
        bench(-.18, -.8)
        med_box(-.92, .45, .22)
        energy_module(-.50, -.92, .42, tier)
        admission_marker()
        t3_treatment_core()
        if tier >= 4:
            t4_isolation_wing()
        if tier >= 5:
            t5_ward_wing()
        if tier >= 6:
            t6_clinic_operations()
        if tier >= 7:
            t7_fortified_clinic()
        if tier >= 8:
            t8_dominant_clinic()
        if tier >= 9:
            t9_sealed_shell()
        if tier >= 10:
            t10_fortress_clinic()
    return collection


def main():
    extra_materials = [
        ("pale", (.30, .31, .26), (.78, .80, .70), .70, .06, .16),
        ("canvas", (.075, .065, .045), (.24, .205, .125), .88, 0, .20),
        ("wood", (.070, .037, .018), (.30, .15, .055), .82, 0, .22),
    ]
    render_family(
        "Hospital", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-hospital-candidate-not-installed",
    )


if __name__ == "__main__":
    main()