"""Render native House composition anchors (T1, T10) and later tiers.

The family grows from a repaired small shelter into a resilient inhabited
housing complex: dwelling core, protective porch, side wings, closed courtyard,
supply tract and roof terraces with parapet.  It stays clearly below the HQ,
never reads as a command tower, a barracks, a laboratory or a naked factory.
Warm windows are a sparse accent; otherwise muted plaster, timber and repair
tones dominate.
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
    block("3x3 house datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    block("House yard earth", 0, .05, 1.90, 1.10, .055, .02, "worn", .08)
    box("Court paving", (0, .075, -.30), (2.30, .03, 1.55), "worn", .010)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)
    box("Doorstep stripe", (0, .082, -1.44), (2.0, .02, .06), "repair", .004)


def gate_marker(z=-1.44):
    box("House gate marker", (0, .60, z), (.22, .22, .035), "timber", .004)
    box("Marker post", (0, .42, z), (.05, .20, .05), "steel", .003)


def porch_lamp(x, y, z):
    kit.cyl("Porch work light", (x, y, z), .022, .07, "light", 10)


def chimney(x, y_bottom, z, h, r=.045):
    kit.cyl("Stove flue", (x, y_bottom + h / 2, z), r, h, "steel", 12)
    box("Flue cap", (x, y_bottom + h + .02, z), (.14, .04, .14), "dark", .004)


def supply_crate(x, z, s):
    box("Supply crate", (x, .07 + s / 2, z), (s, s, s), "timber", .006)
    box("Crate lid band", (x, .07 + s / 2, z + s * .34), (s * .8, s, .012), "dark", .003)


def home_table(x, z, h=.34):
    block("Dwelling table", x, z, .42, .26, .07, h, "timber", .05)
    box("Table top", (x, .07 + h + .02, z), (.36, .035, .18), "wood", .003)
    porch_lamp(x + .26, .07 + h + .22, z)


def stove_module(x, z, h, tier):
    box("Sealed stove unit", (x, .07 + h / 2, z), (.34, h, .30), "repair", .012)
    kit.cyl("Stove vent", (x + .07, .12 + h, z - .02), .035, h * .45, "steel", 12)
    cable("Stove feed", (x, .15, z), (x * .4, .20, -1.0), .016, "dark")
    if tier >= 7:
        box("Second stove unit", (-x, .07 + h * .8, z * .5), (.24, h * .9, .22), "repair", .010)


def fire_barrel(x, z):
    kit.cyl("Fire barrel", (x, .07 + .21, z), .11, .42, "dark", 12)
    kit.cyl("Ember glow", (x, .50, z), .09, .03, "light", 12)


def laundry_line(x0, x1, z, y_top=.50):
    for x in (x0, x1):
        box("Laundry post", (x, (y_top - .46 / 2 + .07 / 2) + .115, z), (.05, .46, .05), "timber", .003)
    cable("Laundry line", (x0, y_top, z), (x1, y_top, z), .008, "dark")
    for i, dx in enumerate((.25, .55, .80)):
        x = x0 + (x1 - x0) * dx
        box(f"Laundry cloth {i + 1}", (x, y_top - .09, z), (.13, .15, .02), "worn", .002)


def t1_repaired_shelter():
    # Max top 1.10 (roof 1.06, flue tip 1.10).
    block("Repaired hut", -.38, -.42, 1.06, .92, .07, .90, "home", .09)
    block("Patched roof", -.38, -.42, 1.16, 1.00, .98, .08, "repair", .07)
    chimney(-.70, 1.06, -.60, .04, r=.035)
    box("Warm hut window", (-.38, .62, .05), (.30, .26, .035), "light", .003)
    box("Hut door void", (.02, .45, .05), (.30, .64, .03), "dark", .005)
    box("Repair patch", (-.60, .54, -.885), (.34, .30, .025), "repair", .005)
    box("Timber lintel", (-.38, .90, .05), (.44, .07, .05), "timber", .003)
    home_table(.55, -.55)
    supply_crate(-.95, .55, .22)
    stove_module(-.55, .90, .42, 1)
    fire_barrel(.78, -.10)
    laundry_line(-.95, -.35, .80, y_top=.50)
    box("Gate repair plate", (0, .55, -1.44), (.30, .20, .035), "repair", .004)


def t2_protective_porch():
    # Max top ~1.10 (T1 flue stays the tallest); T2 limit 1.30.
    block("Second dwelling cell", .55, -.42, 1.02, .88, .07, .85, "home", .08)
    block("Cell roof", .55, -.42, 1.12, .96, .93, .07, "repair", .06)
    for x in (-.28, .28):
        box("Porch post", (x, .50, -1.10), (.06, .86, .06), "timber", .004)
    box("Porch canopy", (0, 1.00, -1.02), (.80, .08, .50), "repair", .010)
    box("Porch warm lamp", (0, .90, -1.02), (.10, .06, .10), "light", .003)
    for x in (-1.18, 1.02):
        box("Expansion scaffold", (x, .38, -.30), (.06, .72, .80), "wood", .008)
    supply_crate(.78, .62, .20)
    home_table(-.70, .30, .30)


def t3_dwelling_core():
    # Core top 1.57, roof top 1.68, flue tip 1.73; T3 limit 1.75.
    block("Dwelling core", .10, .05, 1.30, 1.20, .07, 1.50, "home", .10)
    block("Core roof", .10, .05, 1.42, 1.30, 1.58, .10, "repair", .08)
    chimney(.45, 1.68, -.25, .05)
    box("Core door void", (.10, .55, .66), (.36, .76, .05), "dark", .008)
    box("Core timber lintel", (.10, .98, .67), (1.18, .12, .07), "timber", .006)
    box("Core entry step", (.10, .66, .67), (.36, .10, .05), "steel", .004)
    box("Core glass window L", (-.30, .70, .66), (.24, .28, .035), "glass", .003)
    box("Core warm window", (.10, .70, .66), (.24, .28, .035), "light", .003)
    box("Core glass window R", (.50, .70, .66), (.24, .28, .035), "glass", .003)
    for y in (.66, 1.06):
        box("Core side glass", (.76, y, .05), (.035, .28, .70), "glass", .003)
    porch_lamp(.30, 1.30, .72)
    porch_lamp(1.00, 1.30, -.10)
    for x in (-.78, .98):
        block("Core timber bracing", x, -1.05, .14, .18, .07, 1.30, "timber", .04)


def t4_first_wing():
    # Wing roof top 1.41, joint top 1.66; T4 limit 1.85.
    block("East dwelling wing", 1.08, .36, .60, 1.00, .07, 1.25, "home", .08)
    block("East wing roof", 1.08, .36, .68, 1.08, 1.33, .08, "repair", .07)
    box("East wing entry", (1.08, .60, .87), (.32, .66, .045), "timber", .004)
    for z in (-.30, .52):
        box("East warm window", (1.39, .80, z), (.035, .26, .18), "light", .003)
    block("East joint", .72, .54, .16, .22, .07, 1.52, "timber", .05)
    block("Repair store", 1.02, -.70, .44, .38, .07, .55, "repair", .06)
    supply_crate(1.24, -.52, .16)
    cable("Wing utility trunk", (.72, .36, .20), (.72, 1.10, -.60), .016, "dark")


def t5_second_wing():
    # Eave band top 1.85; T5 limit 1.95.
    block("West dwelling wing", -1.02, .28, .68, .70, .07, 1.18, "home", .08)
    block("West wing roof", -1.02, .28, .64, .78, 1.26, .08, "repair", .06)
    box("West glass window L", (-1.24, .66, -.08), (.24, .28, .035), "glass", .003)
    box("West warm window", (-1.00, .66, -.08), (.24, .28, .035), "light", .003)
    box("West glass window R", (-.76, .66, -.08), (.24, .28, .035), "glass", .003)
    block("West joint", -.70, .54, .16, .22, .07, 1.52, "timber", .05)
    block("Eave band", .10, .05, 1.36, 1.26, 1.69, .16, "home", .08)
    cable("West utility trunk", (-.70, .36, .20), (-.70, 1.10, -.60), .016, "dark")


def t6_closed_courtyard():
    # Gallery top 2.06, light row top 2.02; T6 limit 2.15.
    block("Gallery floor", .10, .05, 1.44, 1.42, 1.86, .20, "home", .10)
    box("Gallery warm light row", (.10, 1.98, .77), (.90, .08, .06), "light", .004)
    for x in (-.30, .10, .50):
        porch_lamp(x, 2.02, .60)
    block("Courtyard paving", -.10, -.84, 1.44, .34, .07, .12, "worn", .07)
    block("Courtyard low wall", -.10, -1.05, 1.60, .12, .07, .42, "home", .06)
    for z in (-.96, -.72):
        box("Yard ramp", (0, .15, z), (.90, .06, .30), "worn", .005)
    laundry_line(-.60, .20, -.80, y_top=.52)
    cable("Courtyard service trunk", (-.70, .42, -.40), (.06, 1.60, -.30), .018, "dark")


def t7_fortified_upper():
    # Upper retreat top 2.37, flue tip 2.55; T7 limit 2.60.
    for x, z in ((-1.14, -1.12), (1.14, -1.12)):
        block("Protective corner", x, z, .40, .40, .07, 2.17, "home", .07)
        box("Corner repair band", (x, 1.25, z), (.34, .12, .34), "repair", .005)
    box("Protective base band", (0, .35, -1.10), (2.02, .24, .26), "repair", .06)
    block("Upper retreat", .10, .05, 1.28, 1.18, 2.07, .30, "home", .09)
    box("Upper warm windows", (.10, 2.22, .65), (.70, .16, .05), "light", .004)
    box("Upper timber rail", (.10, 2.40, -.55), (1.30, .06, .06), "timber", .004)
    chimney(-.30, 2.37, -.30, .18)
    stove_module(-.50, -.92, .42, 7)
    box("Flue duct", (.20, .88, -1.30), (1.10, .14, .08), "steel", .005)
    cable("Guard trunk", (-.70, .52, .40), (-.40, 1.46, .40), .018, "dark")


def t8_utility_tract():
    # Parapet top 2.68, lamp tips 2.63; T8 limit 3.00.
    block("West stoop extension", -1.36, .36, .16, .56, .07, .85, "home", .06)
    block("East stoop extension", 1.36, .32, .16, .50, .07, .75, "home", .06)
    block("Dwelling parapet front", .10, -.84, 1.56, .20, 2.38, .30, "home", .08)
    block("Dwelling parapet side", -.72, .36, .16, 1.10, 2.38, .26, "home", .07)
    box("Secured entrance facade", (0, 1.00, -1.40), (1.66, .84, .06), "home", .008)
    for x in (-.62, 0, .62):
        box("Facade mullion", (x, 1.00, -1.43), (.05, .78, .045), "timber", .004)
    box("Entrance warm light bank", (0, 2.50, -1.18), (1.26, .10, .10), "light", .006)
    for x in (-.38, 0, .38):
        porch_lamp(x, 2.56, -1.26)
    block("Supply annex", .30, .68, .58, .42, .07, 1.02, "repair", .07)
    block("Annex roof", .30, .70, .68, .50, 1.10, .09, "repair", .05)


def t9_closed_shell():
    # Flue tips 3.12, cap top 3.00; T9 limit 3.40.
    block("Left dwelling band", -1.40, -.10, .12, 1.26, .07, 2.83, "home", .07)
    block("Right dwelling band", 1.36, -.12, .12, 1.32, .07, 2.83, "home", .07)
    for x, z in ((-1.20, .86), (1.18, .84), (-1.18, -.58), (1.20, -.56)):
        block("Dwelling pilaster", x, z, .28, .28, .07, 2.66, "home", .06)
    block("Sealed gable edge", .10, .86, 1.46, .07, .07, .78, "timber", .05)
    block("Sealed gable edge low", -.80, .86, .90, .06, .07, .40, "timber", .04)
    box("Dwelling vent band", (0, 2.42, .50), (1.36, .08, .18), "timber", .004)
    for x in (-.52, .52):
        block("Dwelling flue", x, -.05, .18, .15, .07, 3.05, "home", .06)
    box("Sealed cap band", (0, 2.95, .08), (1.56, .10, 1.36), "home", .007)
    box("Vent rank", (0, 2.80, .50), (1.26, .12, .14), "steel", .004)


def t10_roof_terraces():
    # Pergola beam top 3.66, chimney pot top 3.72; T10 limit 3.80.
    block("Terrace plinth", .10, .05, 1.46, 1.26, 2.10, .40, "home", .10)
    block("Terrace plinth cap", .10, .05, 1.52, 1.32, 2.51, .10, "home", .08)
    block("Retreat base", .10, .05, 1.24, 1.18, 2.62, .28, "home", .09)
    block("Retreat mid tier", .10, .05, .98, .98, 2.91, .36, "home", .08)
    block("Retreat top room", .10, .05, .68, .68, 3.28, .30, "home", .07)
    box("Top warm window", (.10, 3.43, .40), (.44, .14, .05), "light", .004)
    block("Terrace parapet front", .10, -.60, 1.50, .10, 3.01, .34, "home", .07)
    block("Terrace parapet side", -.60, .10, .10, 1.30, 3.01, .30, "home", .06)
    for x, z in ((-.40, -.30), (.60, -.30), (-.40, .40), (.60, .40)):
        box("Pergola post", (x, 3.30, z), (.06, .60, .06), "timber", .004)
    box("Pergola beam", (.10, 3.63, .05), (1.20, .06, .90), "timber", .005)
    box("Terrace warm strip", (.10, 3.42, -.30), (.50, .07, .10), "light", .004)
    for x in (-.12, .10, .32):
        porch_lamp(x, 3.50, -.38)
    for x in (-.74, .94):
        block("Guard corner", x, -1.28, .24, .24, .07, 2.80, "home", .06)
    box("Gate dwelling bay", (0, 1.42, -1.40), (1.36, .56, .08), "home", .007)
    box("Gate warm plate", (0, 1.58, -1.34), (.36, .26, .035), "light", .004)
    box("Terrace chimney pot", (.10, 3.66, .10), (.40, .12, .40), "timber", .008)
    cable("Terrace laundry line", (-.40, 3.28, .30), (.60, 3.28, .30), .008, "dark")
    for x in (-.15, .10, .35):
        box("Terrace laundry", (x, 3.19, .30), (.13, .15, .02), "worn", .002)


def build(tier):
    collection = kit.begin(f"House_T{tier}")
    foundation()
    if tier <= 2:
        t1_repaired_shelter()
        if tier >= 2:
            t2_protective_porch()
    else:
        home_table(-.18, -.8)
        supply_crate(-.92, .45, .22)
        stove_module(-.50, -.92, .42, tier)
        fire_barrel(.80, .55)
        gate_marker()
        t3_dwelling_core()
        if tier >= 4:
            t4_first_wing()
        if tier >= 5:
            t5_second_wing()
        if tier >= 6:
            t6_closed_courtyard()
        if tier >= 7:
            t7_fortified_upper()
        if tier >= 8:
            t8_utility_tract()
        if tier >= 9:
            t9_closed_shell()
        if tier >= 10:
            t10_roof_terraces()
    return collection


def main():
    extra_materials = [
        ("home", (.12, .085, .055), (.42, .32, .20), .78, .05, .20),
        ("timber", (.07, .040, .020), (.28, .16, .07), .80, 0, .22),
        ("wood", (.070, .037, .018), (.30, .15, .055), .82, 0, .22),
    ]
    render_family(
        "House", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-house-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
