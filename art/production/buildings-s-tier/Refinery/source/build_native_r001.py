"""Render native Refinery composition anchors (T1, T10) and later tiers.

The family grows from a small fuel-processing yard with a single tank into
an armored refinery: cylindrical storage tanks with dome caps, bundled
pipe bridges, domed process vessels, containment basins and a low security
ring.  It stays clearly below the HQ, never reads as a steelworks furnace
(no firebrick, no slag, no glowing tap runner), never as a pipe jungle
(pipes run only bundled on bridges and registers), never as a residential
house and never as an HQ command tower.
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
    block("3x3 refinery datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    block("Refinery yard oilstain", 0, .05, 1.90, 1.10, .055, .02, "worn", .08)
    box("Tank paving", (0, .075, -.30), (2.30, .03, 1.55), "worn", .010)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)
    box("Spill stripe", (0, .082, -1.44), (2.0, .02, .06), "warning", .004)


def gate_marker(z=-1.44):
    box("Refinery gate marker", (0, .60, z), (.22, .22, .035), "warning", .004)
    box("Marker post", (0, .42, z), (.05, .20, .05), "steel", .003)


def work_light(x, y, z):
    kit.cyl("Refinery work light", (x, y, z), .022, .07, "light", 10)


def tank(name, x, z, r, h, base=.07, mat="tankcoat"):
    """Vertical storage/process tank with dome cap and short relief vent."""
    kit.cyl(name, (x, base + h/2, z), r, h, mat, 20)
    kit.cyl(name + " dome cap", (x, base + h + .035, z), r*.86, .07, "steel", 20)
    kit.cyl(name + " relief vent", (x, base + h + .13, z), .045, .12, "steel", 12)
    box(name + " hazard band", (x, base + h*.55, z + r*.99),
        (r*1.2, .10, .02), "warning", .003)


def t1_fuel_yard():
    block("Containment basin", -.60, -.50, .90, .80, .07, .18, "armor", .09)
    box("Basin rim", (-.60, .27, -.50), (.96, .05, .86), "steel", .004)
    tank("Primary storage tank", -.60, -.50, .30, .70)
    block("Hand pump block", .45, -.75, .34, .30, .07, .50, "steel", .06)
    box("Pump lever", (.45, .62, -.75), (.30, .05, .05), "warning", .003)
    for z in (-.05, .30):
        kit.cyl("Fuel drum", (.85, .24, z), .11, .34, "fuel", 14)
        box("Drum lid", (.85, .42, z), (.16, .03, .16), "steel", .003)
    gate_marker()
    box("Light mast", (-.05, .50, -1.30), (.05, .90, .05), "steel", .003)
    work_light(-.05, .99, -1.30)


def t2_tank_protection():
    tank("Secondary day tank", .85, -.35, .22, .60)
    block("Tank blast wall west", -1.12, -.50, .16, .90, .07, .95, "armor", .05)
    block("Tank blast wall south", -.65, -1.12, 1.10, .16, .07, .80, "armor", .05)
    box("West hazard band", (-1.12, .90, -.50), (.18, .10, .92), "warning", .003)
    box("South hazard band", (-.65, .78, -1.12), (.90, .08, .18), "warning", .003)
    cable("Tank crossover line", (-.60, .45, -.50), (.85, .40, -.35), .030, "steel")
    work_light(-1.12, 1.055, -.50)


def t3_process_core():
    block("Refinery process core", -.30, .75, 1.30, 1.00, .07, 1.55, "body", .10)
    block("Core roof", -.30, .75, 1.42, 1.12, 1.62, .10, "armor", .08)
    kit.cyl("Core relief vent", (-.60, 1.77, .90), .06, .10, "steel", 12)
    box("Core service door", (-.30, .60, .26), (.36, .90, .05), "dark", .004)
    box("Core lintel", (-.30, 1.10, .27), (.48, .10, .07), "steel", .004)
    box("Core hazard plate", (.05, .35, .27), (.16, .22, .03), "warning", .003)
    for x in (-.75, .15):
        box("Rack post", (x, .55, -.05), (.07, .96, .07), "steel", .004)
    box("Rack crossbar", (-.30, 1.06, -.05), (1.00, .07, .09), "steel", .004)
    work_light(-.60, 1.13, -.05)
    work_light(.0, 1.13, -.05)
    box("Core work light row", (-.30, 1.42, .30), (.90, .07, .08), "light", .003)


def t4_pipe_bridge():
    for x in (-1.20, 1.20):
        for z in (-.30, .10):
            box("Bridge leg", (x, .82, z), (.10, 1.50, .10), "steel", .005)
    box("Pipe bridge deck", (0, 1.60, -.10), (2.60, .08, .50), "steel", .006)
    box("Bridge warning edge", (0, 1.65, -.33), (2.60, .03, .04), "warning", .002)
    cable("Product line 1", (-1.30, 1.70, -.20), (1.30, 1.70, -.20), .034, "tankcoat")
    cable("Product line 2", (-1.30, 1.76, -.10), (1.30, 1.76, -.10), .038, "steel")
    cable("Product line 3", (-1.30, 1.82, .00), (1.30, 1.82, .00), .030, "fuel")
    cable("Bridge downcomer west", (-.90, 1.20, -.10), (-.75, .90, -.30), .026, "steel")
    cable("Bridge downcomer east", (.80, 1.20, -.10), (.70, .80, -.30), .026, "steel")
    box("Lamp drop rod", (0, 1.53, -.10), (.03, .06, .03), "steel", .002)
    work_light(0, 1.47, -.10)


def t5_settling_wing():
    block("Settling basin", .30, -.80, .70, .50, .07, .45, "armor", .07)
    box("Crude surface", (.30, .50, -.80), (.56, .04, .36), "oil", .004)
    box("Basin hazard rim", (.30, .545, -.80), (.72, .03, .52), "warning", .003)
    box("Day vessel", (-.70, .55, .15), (.60, .34, .34), "tankcoat", .008)
    for x in (-.90, -.50):
        block("Vessel saddle", x, .15, .12, .40, .07, .31, "steel", .04)
    box("Vessel warning band", (-.70, .60, .15), (.62, .08, .36), "warning", .003)
    cable("Vessel feed line", (-.70, .60, .15), (-.70, 1.06, -.05), .026, "steel")
    box("Basin lamp post", (.62, .30, -.80), (.05, .46, .05), "steel", .003)
    work_light(.62, .565, -.80)
    box("Yard lamp post", (-1.32, .75, .60), (.07, 1.36, .07), "steel", .005)
    work_light(-1.32, 1.465, .60)


def t6_process_vessel():
    block("Vessel skirt", -1.08, .92, .56, .56, .07, .22, "armor", .07)
    tank("Tall process vessel", -1.08, .92, .24, 1.80)
    box("Vessel platform", (-1.08, 1.32, .92), (.62, .06, .62), "steel", .005)
    for dx in (-.27, .27):
        for dz in (-.27, .27):
            box("Platform rail post", (-1.08 + dx, 1.50, .92 + dz),
                (.04, .36, .04), "steel", .002)
    box("Platform rail front", (-1.08, 1.66, 1.19), (.58, .04, .04), "steel", .002)
    box("Platform rail back", (-1.08, 1.66, .65), (.58, .04, .04), "steel", .002)
    box("Vessel ladder", (-1.08, .70, .64), (.16, 1.10, .04), "steel", .003)
    box("Vessel mid band", (-1.08, 1.00, 1.17), (.30, .10, .02), "warning", .003)
    cable("Vessel feed trunk", (-1.08, 1.10, .92), (-.60, 1.70, -.10), .030, "steel")
    work_light(-.85, 1.42, .70)
    box("Front pipe manifold", (0, .80, -1.15), (2.10, .14, .12), "steel", .006)
    for x in (-.70, 0, .70):
        box("Manifold valve", (x, .95, -1.15), (.12, .16, .14), "warning", .004)
        cable("Manifold drop", (x, .45, -1.15), (x, .05, -1.15), .028, "steel")
    box("Vessel sight glass", (-1.08, 1.10, .66), (.10, .60, .03), "light", .003)
    box("Manifold lamp bar", (0, 1.02, -1.15), (1.60, .05, .06), "light", .003)


def t7_security_corners():
    for x in (-1.24, 1.24):
        block("Containment corner", x, 1.16, .40, .40, .07, 2.30, "armor", .07)
        box("Corner hazard band", (x, 1.60, 1.16), (.42, .12, .42), "warning", .005)
        box("Corner beacon", (x, 2.42, 1.16), (.10, .10, .10), "warning", .004)
    box("Security base band", (0, .40, -1.26), (2.06, .30, .26), "armor", .08)
    for x in (-1.20, 1.20):
        box("Upper deck post", (x, 1.95, -.10), (.08, .62, .08), "steel", .004)
    box("Upper pipe deck", (0, 2.30, -.10), (2.60, .07, .44), "steel", .006)
    cable("Upper product line 1", (-1.30, 2.39, -.16), (1.30, 2.39, -.16),
          .032, "tankcoat")
    cable("Upper product line 2", (-1.30, 2.45, -.04), (1.30, 2.45, -.04),
          .028, "fuel")
    work_light(-.60, 2.20, -.10)
    work_light(.60, 2.20, -.10)


def t8_twin_tanks():
    tank("Twin tank east-A", .72, .68, .32, 2.20)
    box("Twin A hazard collar", (.72, 1.60, .68), (.40, .10, .66), "warning", .004)
    tank("Twin tank east-B", .90, -.62, .28, 2.00)
    box("Twin B hazard collar", (.90, 1.50, -.62), (.36, .10, .58), "warning", .004)
    box("Manifold column", (.40, 1.60, .68), (.10, 1.70, .10), "steel", .005)
    box("Manifold crossbar", (.72, 2.52, .03), (.90, .09, 1.50), "steel", .006)
    cable("Manifold line", (.72, 2.60, -.62), (.72, 2.60, .68), .030, "tankcoat")
    box("Mast post", (1.32, 1.435, -1.10), (.07, 2.73, .07), "steel", .005)
    work_light(1.32, 2.84, -1.10)


def t9_closed_bands():
    block("Left guard band", -1.36, -.10, .16, 1.30, .07, 3.10, "armor", .06)
    block("Right guard band", 1.36, -.10, .16, 1.36, .07, 3.10, "armor", .06)
    for x, z in ((-1.30, .60), (1.30, .58), (-1.30, -.70), (1.30, -.68)):
        block("Guard pilaster", x, z, .28, .28, .07, 3.04, "armor", .06)
    box("Roof tie beam north", (0, 3.20, .62), (1.60, .10, .07), "steel", .005)
    box("Roof tie beam south", (0, 3.20, -.72), (1.60, .10, .07), "steel", .005)
    cable("Coupled register 1", (-.70, 3.28, .10), (.70, 3.28, .10), .030, "steel")
    cable("Coupled register 2", (-.70, 3.36, .10), (.70, 3.36, .10), .034, "tankcoat")
    cable("Coupled register 3", (-.70, 3.44, .10), (.70, 3.44, .10), .028, "fuel")
    box("Cap band", (0, 3.50, .05), (1.50, .09, 1.30), "body", .007)
    for x in (-1.30, 1.30):
        box("Pilaster beacon", (x, 3.16, .60), (.10, .12, .10), "warning", .004)


def t10_compression_ring():
    block("Ring wall north", 0, 1.32, 2.60, .14, .07, .90, "armor", .06)
    block("Ring wall east", 1.32, 0, .14, 2.50, .07, .90, "armor", .06)
    block("Ring wall west", -1.32, 0, .14, 2.50, .07, .90, "armor", .06)
    block("Ring wall south-west", -.75, -1.32, 1.10, .14, .07, .90, "armor", .06)
    block("Ring wall south-east", .75, -1.32, 1.10, .14, .07, .90, "armor", .06)
    for x in (-.25, .25):
        box("Gate post", (x, .60, -1.32), (.10, 1.06, .10), "steel", .005)
    box("Gate beam", (0, 1.16, -1.32), (.60, .10, .12), "warning", .004)
    for x, z in ((-1.32, .60), (1.32, -.60), (-.75, -1.32), (.75, -1.32)):
        work_light(x, 1.05, z)
    block("Gate house", .55, -1.05, .50, .30, .07, .70, "body", .06)
    box("Gate house roof", (.55, .80, -1.05), (.56, .07, .36), "armor", .005)
    box("Gate house plate", (.55, .55, -.89), (.30, .16, .03), "warning", .003)
    block("Compression deck", -.10, .30, 1.50, 1.20, 3.50, .34, "tankcoat", .10)
    box("Compression slab", (-.10, 3.87, .30), (1.56, .06, 1.26), "steel", .005)
    kit.cyl("Relief vent west", (-.50, 3.98, .30), .09, .16, "steel", 14)
    kit.cyl("Relief vent east", (.30, 3.98, .30), .09, .16, "steel", 14)
    box("Compression light row", (-.10, 3.93, -.26), (.90, .07, .08),
        "light", .003)
    for x in (-.70, .50):
        box("Deck beacon", (x, 3.96, .70), (.10, .12, .10), "warning", .004)


def build(tier):
    collection = kit.begin(f"Refinery_T{tier}")
    foundation()
    t1_fuel_yard()
    if tier >= 2:
        t2_tank_protection()
    if tier >= 3:
        t3_process_core()
    if tier >= 4:
        t4_pipe_bridge()
    if tier >= 5:
        t5_settling_wing()
    if tier >= 6:
        t6_process_vessel()
    if tier >= 7:
        t7_security_corners()
    if tier >= 8:
        t8_twin_tanks()
    if tier >= 9:
        t9_closed_bands()
    if tier >= 10:
        t10_compression_ring()
    return collection


def main():
    extra_materials = [
        ("tankcoat", (.14, .13, .10), (.42, .38, .28), .62, .35, .12),
        ("fuel", (.12, .05, .01), (.45, .22, .05), .60, .10, .20),
        ("oil", (.010, .012, .012), (.060, .055, .050), .55, .30, .08),
    ]
    render_family(
        "Refinery", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-refinery-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
