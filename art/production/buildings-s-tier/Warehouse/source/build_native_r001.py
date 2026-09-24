"""Render native Warehouse composition anchors (T1..T10).

The family grows from a roofed open storage yard into a self-sufficient
logistics centre with high-bay storage: storage hall, loading ramps, crate
and rack rows, support truss and a flat crane hall with travelling bridge.
It stays clearly below the HQ, never reads as a factory with chimneys, an
HQ tower, a barracks or a residential house.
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
    block("3x3 depot datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    block("Depot yard earth", 0, .05, 1.90, 1.10, .055, .02, "worn", .08)
    box("Transfer paving", (0, .075, -.30), (2.30, .03, 1.55), "worn", .010)
    for x in (-1.30, 1.30):
        for z in (-1.30, 1.30):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)
    box("Yard stripe", (0, .082, -1.36), (2.0, .02, .06), "warning", .004)


def gate_marker(z=-1.36):
    box("Depot gate marker", (0, .60, z), (.22, .22, .035), "warning", .004)
    box("Marker post", (0, .42, z), (.05, .20, .05), "steel", .003)


def yard_light(x, y, z):
    kit.cyl("Yard work light", (x, y, z), .022, .07, "light", 10)


def storage_crate(x, z, s, dy=.07):
    box("Storage crate", (x, dy + s/2, z), (s, s, s), "cratewood", .006)
    box("Crate lid band", (x, dy + s/2, z + s*.34), (s*.8, s, .012), "dark", .003)


def pallet_row(x, z):
    box("Pallet", (x, .10, z), (.44, .06, .34), "cratewood", .004)
    storage_crate(x - .10, z, .18)
    storage_crate(x + .12, z + .02, .16)


def power_module(x, z, h, tier):
    box("Yard power unit", (x, .07 + h/2, z), (.34, h, .30), "repair", .012)
    kit.cyl("Power exhaust", (x+.07, .12 + h, z-.02), .035, h*.35, "steel", 12)
    cable("Power feed", (x, .15, z), (x*.4, .20, -1.0), .016, "dark")
    if tier >= 7:
        box("Second power unit", (-x, .07 + h*.8, z*.5), (.24, h*.9, .22), "repair", .010)


def t1_open_yard():
    for x, z in ((-0.75, -0.85), (0.75, -0.85), (-0.75, 0.15), (0.75, 0.15)):
        block("Canopy post", x, z, .12, .12, .07, .95, "cratewood", .04)
    block("Canopy roof", 0, -.35, 1.70, 1.30, 1.02, .10, "canvas", .08)
    box("Canopy edge beam", (0, 1.00, -1.00), (1.70, .07, .07), "cratewood", .004)
    storage_crate(-0.45, 0.55, .24)
    storage_crate(-0.43, 0.55, .18, dy=.31)
    storage_crate(0.55, 0.45, .22)
    pallet_row(0.10, 0.70)
    box("Gate tally board", (0, .55, -1.36), (.30, .20, .035), "warning", .004)
    box("Open drop void", (-0.30, .30, -0.90), (.50, .45, .04), "dark", .004)


def t2_loading_ramp():
    block("Loading ramp dock", .55, -1.05, 1.30, .50, .07, .30, "worn", .08)
    box("Ramp slope", (.55, .20, -.65), (1.10, .10, .30), "steel", .005)
    box("Dock edge", (.55, .38, -1.28), (1.30, .05, .06), "warning", .004)
    block("Storage container office", -.85, .70, .90, .60, .07, 1.13, "body", .08)
    block("Container roof", -.85, .70, .98, .68, 1.20, .07, "steel", .06)
    box("Container door void", (-.85, .55, .38), (.34, .70, .04), "dark", .004)
    storage_crate(.75, -.55, .20)
    yard_light(-.85, 1.42, .70)


def t3_storage_hall():
    block("Storage hall", .10, .15, 1.40, 1.30, .07, 1.65, "body", .10)
    block("Hall gable roof", .10, .15, 1.52, 1.42, 1.72, .10, "worn", .08)
    box("Hall gate void", (.10, .70, -.51), (.80, .90, .05), "dark", .008)
    box("Hall lintel", (.10, 1.18, -.50), (.92, .14, .07), "cratewood", .006)
    box("Hall side hatch", (-.62, .66, .15), (.04, .72, .36), "steel", .004)
    for z in (-.20, .30):
        box("Hall vent slit", (.82, 1.30, z), (.035, .14, .30), "steel", .003)
    storage_crate(-.20, .30, .20)
    storage_crate(.35, .40, .18)
    yard_light(.30, 1.50, -.40)
    for x in (-.55, .75):
        block("Hall bracing", x, -.62, .12, .14, .07, 1.45, "steel", .04)


def t4_rack_rows():
    block("Rack annex", 1.02, .30, .55, 1.00, .07, 1.25, "canvas", .07)
    block("Annex roof", 1.02, .30, .63, 1.08, 1.32, .07, "steel", .06)
    for z in (-.05, .45):
        box("Rack upright pair", (1.02, .70, z), (.50, 1.10, .06), "steel", .004)
        box("Rack shelf", (1.02, .60, z), (.50, .05, .34), "cratewood", .003)
        box("Rack shelf", (1.02, 1.00, z), (.50, .05, .34), "cratewood", .003)
    storage_crate(.92, -.02, .16)
    storage_crate(1.12, .48, .15)
    cable("Annex feed", (1.02, .30, .06), (.60, .90, -.50), .016, "dark")


def t5_rear_wing():
    block("Rear hall wing", -.55, .95, 1.10, .55, .07, 1.45, "body", .08)
    block("Rear wing roof", -.55, .95, 1.18, .63, 1.52, .08, "worn", .06)
    for x in (-.85, -.55, -.25):
        box("Rear wing hatch", (x, .70, .66), (.26, .60, .035), "dark", .003)
    block("Wing joint", -.10, .62, .16, .22, .07, 1.66, "armor", .05)
    for x in (-.45, .45):
        block("Yard sign post", x, -1.10, .08, .08, .07, 1.75, "steel", .03)
    box("Yard sign beam", (0, 1.85, -1.10), (.98, .10, .08), "cratewood", .004)
    cable("Wing utility run", (-.10, .36, .62), (-.10, 1.20, -.40), .016, "dark")


def t6_truss_frame():
    for x, z in ((-1.05, -0.75), (1.05, -0.75), (-1.05, 0.55), (1.05, 0.55)):
        block("Truss column", x, z, .14, .14, .07, 1.95, "steel", .04)
    for x in (-1.05, 1.05):
        box("Truss side beam", (x, 2.07, -.10), (.08, .10, 1.60), "steel", .005)
    box("Truss cross beam", (0, 2.10, -.75), (2.20, .10, .10), "steel", .005)
    box("Truss cross beam", (0, 2.10, .55), (2.20, .10, .10), "steel", .005)
    block("Paved transfer bed", -.10, -.10, 1.44, .34, .07, .12, "worn", .07)
    pallet_row(-.50, -.15)
    cable("Truss hoist line", (0, 2.05, -.75), (0, 1.20, -.10), .014, "dark")


def t7_corner_depot():
    for x, z in ((-1.10, -1.10), (1.10, -1.10)):
        block("Depot corner block", x, z, .40, .40, .07, 2.40, "armor", .07)
        box("Corner hazard band", (x, 2.50, z), (.34, .10, .34), "warning", .005)
    box("Depot base band", (0, .35, -1.05), (2.00, .28, .28), "armor", .08)
    block("Upper storage deck", .10, .15, 1.50, 1.20, 1.82, .55, "body", .09)
    storage_crate(-.30, .10, .22, dy=2.37)
    storage_crate(.45, .25, .20, dy=2.37)
    power_module(-.55, -.85, .42, 7)
    box("Deck edge rail", (.10, 2.42, -.48), (1.50, .08, .06), "steel", .004)


def t8_highbay():
    block("High-bay rack block", -.75, .20, .70, 1.10, .07, 2.85, "body", .08)
    block("High-bay cap", -.75, .20, .78, 1.18, 2.92, .08, "worn", .06)
    for y in (.80, 1.50, 2.20):
        box("High-bay shelf void", (-.75, y, .20), (.60, .42, 1.00), "dark", .006)
        box("High-bay shelf", (-.75, y - .24, .20), (.60, .05, 1.00), "cratewood", .003)
    storage_crate(-.85, -.05, .16)
    storage_crate(-.65, .45, .15)
    box("Secured facade", (0, 1.00, -1.32), (1.70, .85, .06), "body", .008)
    for x in (-.60, 0, .60):
        box("Facade post", (x, 1.00, -1.35), (.05, .80, .045), "armor", .004)
    box("Bay light bank", (0, 2.20, -1.10), (1.20, .09, .10), "light", .006)
    block("Crate annex", .55, .75, .55, .40, .07, 1.05, "cratewood", .06)


def t9_closed_shell():
    block("Left rack band", -1.28, -.05, .22, 1.60, .07, 3.20, "armor", .07)
    block("Right rack band", 1.28, -.05, .22, 1.60, .07, 3.20, "armor", .07)
    for x, z in ((-1.12, .70), (1.12, .70), (-1.12, -.70), (1.12, -.70)):
        block("Rack pilaster", x, z, .28, .28, .07, 3.25, "armor", .06)
    block("Covered gable edge", .10, .78, 1.45, .07, .07, .80, "steel", .05)
    box("Rack vent band", (0, 2.60, .40), (1.30, .08, .18), "steel", .004)
    box("Closed cap band", (0, 3.35, .05), (1.55, .10, 1.35), "worn", .007)
    box("Vent rank", (0, 3.15, .40), (1.20, .10, .14), "steel", .004)


def t10_crane_hall():
    block("Crane hall plinth", .10, .10, 1.30, 1.10, 3.00, .45, "body", .09)
    for z in (-.30, .50):
        box("Crane rail", (.10, 3.32, z), (1.20, .08, .08), "steel", .004)
    box("Travelling crane bridge", (.10, 3.42, .10), (1.10, .10, .18), "warning", .005)
    box("Crane hoist block", (.10, 3.32, .10), (.16, .14, .14), "dark", .004)
    cable("Crane hoist rope", (.10, 3.25, .10), (.10, 2.80, .10), .012, "dark")
    box("Crane cab", (.55, 3.55, .10), (.22, .20, .22), "glass", .004)
    box("Crane housing", (.10, 3.70, .10), (.50, .30, .50), "steel", .008)
    for x in (-.35, .55):
        box("Crane beacon", (x, 3.90, .30), (.10, .10, .10), "warning", .02)
    box("Gate head bay", (0, 1.42, -1.32), (1.30, .55, .08), "body", .007)
    box("Gate head plate", (0, 1.58, -1.26), (.36, .26, .035), "warning", .004)


def build(tier):
    collection = kit.begin(f"Warehouse_T{tier}")
    foundation()
    if tier <= 2:
        t1_open_yard()
        if tier >= 2:
            t2_loading_ramp()
    else:
        storage_crate(-.92, .45, .22)
        pallet_row(-.18, -.80)
        power_module(-.55, -.85, .42, tier)
        gate_marker()
        t3_storage_hall()
        if tier >= 4:
            t4_rack_rows()
        if tier >= 5:
            t5_rear_wing()
        if tier >= 6:
            t6_truss_frame()
        if tier >= 7:
            t7_corner_depot()
        if tier >= 8:
            t8_highbay()
        if tier >= 9:
            t9_closed_shell()
        if tier >= 10:
            t10_crane_hall()
    return collection


def main():
    extra_materials = [
        ("canvas", (.10, .095, .06), (.32, .30, .20), .84, 0, .22),
        ("cratewood", (.070, .040, .018), (.32, .17, .06), .80, 0, .22),
    ]
    render_family(
        "Warehouse", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-warehouse-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
