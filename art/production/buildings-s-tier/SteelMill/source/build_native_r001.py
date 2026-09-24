"""Render native SteelMill composition anchors (T1, T10) and later tiers.

The family grows from an open melt site with a hand crane into a controlled
steelworks: a smelting furnace with jacket and glowing tap runner, a casting
hall with mould beds, beam lines with rolled beams and a growing exhaust
plant.  It stays clearly below the HQ, never reads as a sawmill (no timber),
a residential house, an HQ command tower or a refinery tank farm.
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
    block("3x3 mill datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    block("Mill yard slag", 0, .05, 1.90, 1.10, .055, .02, "slag", .08)
    box("Charging paving", (0, .075, -.30), (2.30, .03, 1.55), "worn", .010)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)
    box("Heat stripe", (0, .082, -1.44), (2.0, .02, .06), "warning", .004)


def work_light(x, y, z):
    kit.cyl("Charge work light", (x, y, z), .022, .07, "light", 10)


def exhaust_stack(name, x, y_base, z, h, r=.06, mat="steel"):
    kit.cyl(name, (x, y_base + h/2, z), r, h, mat, 12)


def charge_bin(x, z):
    box("Charge bin", (x, .65, z), (.20, .30, .30), "slag", .005)
    box("Bin rim", (x, .81, z), (.24, .04, .34), "steel", .004)


def t1_melt_site():
    block("Melt furnace base", -.30, -.30, .90, .80, .07, .55, "firebrick", .08)
    kit.cyl("Crucible pot", (-.30, .80, -.30), .26, .45, "steel", 16)
    box("Crucible rim", (-.30, 1.03, -.30), (.56, .05, .56), "dark", .004)
    box("Furnace mouth void", (-.30, .72, .105), (.30, .22, .03), "dark", .005)
    box("Taphole glow", (-.30, .30, .11), (.20, .10, .04), "molten", .004)
    box("Slag runner", (-.30, .12, .45), (.16, .05, .60), "slag", .004)
    box("Molten stream", (-.30, .135, .45), (.08, .02, .50), "molten", .002)
    box("Hand crane post", (-.95, .60, -.60), (.08, 1.06, .08), "steel", .006)
    box("Hand crane post", (-.95, .60, .20), (.08, 1.06, .08), "steel", .006)
    box("Hand crane jib", (-.55, 1.16, -.20), (.90, .07, .09), "steel", .005)
    cable("Crane hoist rope", (-.30, .95, -.20), (-.30, 1.125, -.20), .012, "dark")
    box("Hoist hook block", (-.30, .86, -.20), (.08, .08, .06), "armor", .003)
    block("Ore stock", .75, .55, .50, .45, .07, .40, "slag", .06)
    box("Ingot stack", (.78, .20, .55), (.34, .12, .22), "steel", .004)
    box("Gate heat plate", (0, .55, -1.44), (.30, .20, .035), "warning", .004)


def t2_furnace_jacket():
    kit.cyl("Furnace jacket", (-.30, .75, -.30), .34, .70, "armor", 16)
    box("Jacket band", (-.30, 1.02, -.30), (.72, .08, .72), "steel", .005)
    exhaust_stack("First exhaust stack", -.62, .75, -.52, .66, .07)
    box("Stack cap", (-.62, 1.43, -.52), (.18, .04, .18), "dark", .004)
    block("Charging stage", .45, -.60, .55, .45, .07, .42, "worn", .06)
    charge_bin(.35, -.60)
    charge_bin(.62, -.60)
    box("Slag pot", (.95, .25, .10), (.24, .30, .24), "slag", .005)
    box("Pot glow", (.95, .32, -.03), (.14, .06, .03), "molten", .002)


def t3_furnace_core():
    block("Furnace core house", -.02, -.10, 1.30, 1.20, .07, 1.62, "body", .10)
    block("Core roof", -.02, -.10, 1.42, 1.32, 1.69, .11, "armor", .08)
    box("Furnace mouth glow", (-.02, .55, .51), (.44, .34, .05), "molten", .005)
    box("Core lintel", (-.02, .80, .52), (.56, .12, .07), "steel", .006)
    box("Core sill", (-.02, .30, .52), (.56, .10, .07), "dark", .005)
    exhaust_stack("Core exhaust", .30, 1.78, -.30, .14, .06)
    box("Slag runner long", (-.02, .12, .85), (.14, .05, .60), "slag", .004)
    box("Runner glow", (-.02, .135, .85), (.07, .02, .50), "molten", .002)
    work_light(.35, 1.10, .55)
    work_light(-.45, 1.10, .35)
    for x in (-.60, .56):
        block("Core side bracing", x, -.70, .14, .18, .07, 1.30, "steel", .04)


def t4_casting_hall():
    block("Casting hall", .95, .30, .70, 1.10, .07, 1.45, "body", .08)
    block("Hall roof", .95, .30, .78, 1.18, 1.52, .09, "armor", .07)
    box("Hall mouth", (.95, .70, -.26), (.44, .60, .05), "dark", .005)
    box("Mouth glow", (.95, .45, -.24), (.30, .10, .04), "molten", .003)
    block("Ingot mold bed", .95, -.55, .60, .30, .07, .30, "steel", .05)
    for z in (-.62, -.50):
        box("Cast ingot", (.95, .42, z), (.40, .08, .08), "steel", .003)
    box("Hall crane rail", (.95, 1.66, .30), (.60, .08, 1.00), "steel", .005)
    exhaust_stack("Hall vent", 1.10, 1.61, .55, .28, .055)
    cable("Hot transfer line", (-.02, .40, .50), (.95, .45, -.25), .016, "dark")


def t5_beam_wing():
    block("Beam wing", -1.02, .30, .60, .80, .07, 1.30, "body", .07)
    block("Wing roof", -1.02, .30, .68, .88, 1.37, .08, "armor", .06)
    box("Beam line bed", (-1.02, .30, .30), (.30, .18, 1.30), "steel", .005)
    for z in (-.20, .10, .40, .70):
        box("Rolled beam", (-1.02, .48, z), (.16, .10, .34), "steel", .003)
    block("Wing joint", -.68, .10, .16, .30, .07, 1.66, "armor", .05)
    box("Wing mouth glow", (-1.02, .40, -.11), (.24, .09, .04), "molten", .003)
    cable("Wing utility trunk", (-.68, .50, .10), (-.40, 1.10, -.40), .016, "dark")
    box("Wing glow strip", (-1.02, .62, .30), (.20, .06, 1.10), "molten", .003)
    box("Wing hazard band", (-1.02, 1.02, -.11), (.56, .12, .05), "warning", .004)
    kit.cyl("Wing exhaust", (-1.02, 1.70, .45), .055, .55, "steel", 10)
    box("Exhaust glow ring", (-1.02, 1.86, .45), (.16, .05, .16), "molten", .003)
    box("Front charging crane", (0, 1.52, -1.05), (2.20, .10, .14), "warning", .006)
    for x in (-1.02, 0, 1.02):
        box("Crane leg", (x, .80, -1.05), (.10, 1.44, .10), "steel", .005)
    box("Crane hook block", (.30, 1.30, -1.05), (.16, .22, .12), "dark", .004)
    box("Front slag channel", (0, .16, -1.20), (2.00, .06, .12), "slag", .004)
    box("Channel glow", (0, .19, -1.20), (1.80, .025, .07), "molten", .002)


def t6_two_line_ops():
    block("Melting floor", -.02, -.10, 1.50, 1.44, 1.78, .22, "body", .10)
    box("Charge light row", (-.02, 2.02, .10), (1.20, .07, .08), "light", .004)
    for x in (-.32, .28):
        work_light(x, 2.10, -.20)
    exhaust_stack("Floor exhaust", .30, 1.95, -.30, .25, .06)
    block("Service paving", -.10, -.95, 1.44, .34, .07, .16, "worn", .07)
    box("Second crucible", (.45, .60, -.55), (.30, .50, .30), "firebrick", .006)
    box("Second tap glow", (.45, .45, -.39), (.18, .08, .03), "molten", .003)
    cable("Mill service trunk", (-.68, .55, .10), (-.02, 1.85, -.40), .018, "dark")


def t7_heat_shields():
    for x, z in ((-1.20, -1.20), (1.20, -1.20)):
        block("Heat shield corner", x, z, .40, .40, .07, 2.30, "armor", .07)
        box("Corner hazard band", (x, 1.40, z), (.34, .14, .34), "warning", .005)
    box("Heat base band", (0, .40, -1.15), (2.06, .30, .30), "armor", .08)
    exhaust_stack("Second exhaust", -.55, 1.65, -.60, .90, .06)
    box("Exhaust cross duct", (0, 2.30, -.60), (1.20, .14, .12), "steel", .005)
    cable("Shield utility trunk", (-.68, .60, .40), (-.55, 1.80, -.60), .018, "dark")


def t8_blast_dominance():
    block("Blast furnace tower", -.02, -.55, .90, .80, .07, 2.90, "firebrick", .10)
    block("Tower top house", -.02, -.55, 1.00, .90, 2.97, .22, "armor", .08)
    exhaust_stack("Blast stack", -.02, 3.08, -.55, .18, .09)
    box("Stack rim", (-.02, 3.27, -.55), (.22, .03, .22), "dark", .003)
    box("Tower glow slit", (-.02, 2.20, -.14), (.50, .12, .04), "molten", .004)
    block("Hall parapet", .95, -.35, .78, .20, 1.61, .30, "body", .07)
    box("Beam rack", (1.10, .60, -.80), (.40, .40, .20), "steel", .005)


def t9_closed_shell():
    block("Left heat band", -1.36, -.10, .12, 1.30, .07, 3.30, "armor", .06)
    block("Right heat band", 1.36, -.10, .12, 1.36, .07, 3.30, "armor", .06)
    for x, z in ((-1.20, .60), (1.20, .58), (-1.20, -.60), (1.20, -.58)):
        block("Exhaust pilaster", x, z, .28, .28, .07, 3.24, "armor", .06)
    box("Roof tie beam", (-.02, 3.40, .62), (1.50, .10, .07), "steel", .005)
    for x in (-.56, .56):
        exhaust_stack("Coupled stack", x, 2.90, -.10, .80, .09, "armor")
    box("Shell cap band", (-.02, 3.55, -.10), (1.50, .09, 1.30), "body", .007)
    box("Vent rank", (-.02, 3.40, .30), (1.30, .10, .14), "steel", .004)


def t10_beam_line():
    box("Through beam runway", (-.02, 3.70, .10), (2.40, .12, .22), "steel", .006)
    for x in (-.90, -.30, .30, .90):
        box("Runway trestle", (x, 3.30, .10), (.10, .80, .16), "armor", .005)
    box("Glowing beam length", (-.02, 3.79, .10), (2.20, .06, .10), "molten", .003)
    block("Mill crown plinth", -.02, -.30, 1.40, 1.20, 3.50, .30, "body", .10)
    block("Crown house", -.02, -.30, 1.00, .90, 3.80, .30, "armor", .08)
    box("Crown roof", (-.02, 4.12, -.30), (1.06, .06, .96), "steel", .005)
    exhaust_stack("Crown stack", -.02, 4.07, -.30, .22, .08)
    box("Crown beacon", (-.02, 4.24, -.02), (.12, .10, .12), "warning", .004)
    box("Gate head bay", (0, 1.30, -1.30), (1.40, .55, .08), "body", .007)
    box("Gate heat plate", (0, 1.45, -1.24), (.36, .26, .035), "warning", .004)


def build(tier):
    collection = kit.begin(f"SteelMill_T{tier}")
    foundation()
    t1_melt_site()
    if tier >= 2:
        t2_furnace_jacket()
    if tier >= 3:
        t3_furnace_core()
    if tier >= 4:
        t4_casting_hall()
    if tier >= 5:
        t5_beam_wing()
    if tier >= 6:
        t6_two_line_ops()
    if tier >= 7:
        t7_heat_shields()
    if tier >= 8:
        t8_blast_dominance()
    if tier >= 9:
        t9_closed_shell()
    if tier >= 10:
        t10_beam_line()
    return collection


def main():
    extra_materials = [
        ("firebrick", (.10, .045, .028), (.40, .18, .085), .82, .05, .22),
        ("slag", (.030, .032, .030), (.14, .14, .13), .90, .10, .25),
        ("molten", (.35, .10, .015), (1.0, .42, .06), .30, .10, 0, 3.0),
    ]
    render_family(
        "SteelMill", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-steelmill-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
