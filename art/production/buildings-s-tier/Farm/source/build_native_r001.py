"""Render native Farm composition anchors (T1, T10) and later tiers.

The family grows from a fenced protected bed plot into a self-sufficient
intensive end-time food facility: framed soil beds, a matte-glazed greenhouse,
irrigation, a water treatment basin, a store barn and squat silos.  Muted
dusty tones throughout, never a lush green idyll, never a residential house,
never a factory, never an HQ.  Lowest family by design.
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
    block("3x3 farm datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    block("Farm soil base", -.10, .10, 2.30, 1.70, .055, .02, "soil", .08)
    box("Dirt path", (.95, .085, -.45), (.45, .02, 1.80), "worn", .008)
    for x in (-1.38, 1.38):
        for z in (-1.38, 1.38):
            kit.cyl("Fence corner post", (x, .30, z), .035, .50, "wood", 10)
    for x, z, sx, sz in ((0, -1.38, 2.76, .05), (0, 1.38, 2.76, .05),
                         (-1.38, 0, .05, 2.76), (1.38, 0, .05, 2.76)):
        box("Fence rail", (x, .45, z), (sx, .05, sz), "wood", .006)
    for x in (-.35, .35):
        box("Gate pillar", (x, .45, -1.38), (.12, .80, .12), "worn", .010)
    box("Gate head plate", (0, .87, -1.38), (.80, .07, .06), "warning", .004)


def bed_row(x, z, w=.85, d=.55):
    block("Bed frame", x, z, w, d, .075, .20, "wood", .07)
    box("Bed soil", (x, .24, z), (w - .08, .10, d - .08), "soil", .008)
    for dx in (-w / 4, 0.0, w / 4):
        box("Dusty crop tuft", (x + dx, .34, z), (.13, .10, .13), "crop", .006)
    cable("Hoop frame", (x - w / 2 + .05, .55, z), (x + w / 2 - .05, .55, z),
          .012, "steel")


def work_lamp(x, z, base_y, h, head_top):
    kit.cyl("Farm work lamp post", (x, base_y + h / 2, z), .028, h, "steel", 10)
    box("Lamp head", (x, head_top - .025, z), (.10, .05, .10), "light", .004)


def t1_protected_beds():
    bed_row(-.65, -.50)
    bed_row(-.65, .10)
    box("Tool crate", (-1.05, .16, -.95), (.18, .18, .18), "wood", .008)
    box("Tarp pile", (.30, .14, .60), (.34, .14, .26), "canvas", .010)
    work_lamp(1.15, -1.05, .35, .50, .90)


def t2_irrigation():
    bed_row(-.65, .70, .85, .50)
    for x, z in ((-1.05, -.55), (-.65, -.55), (1.15, -1.05)):
        box("Tank leg", (x, .30, z), (.07, .50, .07), "steel", .008)
    kit.cyl("Header tank", (.95, .80, -1.05), .16, .50, "steel", 14)
    box("Tank warning band", (.95, .93, -1.05), (.34, .07, .34), "warning", .004)
    box("Tank cap", (.95, 1.055, -1.05), (.20, .03, .20), "armor", .004)
    cable("Irrigation main", (-1.05, .55, -.15), (.95, .55, -.15), .030, "repair")
    cable("Tank riser", (.95, .60, -.60), (.95, .60, -1.00), .030, "repair")
    for z in (-.50, .10, .70):
        cable("Drip line", (-.65, .45, -.15), (-.65, .45, z), .012, "dark")
    box("Water trough", (.30, .20, -.60), (.40, .26, .30), "wood", .010)
    box("Trough water", (.30, .32, -.60), (.34, .03, .24), "glass", .003)
    box("Sprinkler mast", (-.65, .60, -.15), (.07, .90, .07), "steel", .006)
    box("Sprinkler crossbar", (-.65, 1.02, -.15), (.90, .05, .05), "steel", .004)
    for dx in (-.40, -.20, 0, .20, .40):
        box("Sprinkler pennant", (-.65 + dx, .94, -.15), (.07, .12, .02), "warning", .002)
    box("Mast lamp", (-.65, 1.08, -.15), (.09, .05, .09), "light", .003)


def t3_tool_shed():
    block("Tool shed", -.85, -1.00, .80, .60, .07, 1.30, "worn", .09)
    block("Shed roof", -.85, -1.00, .90, .70, 1.37, .10, "armor", .08)
    box("Shed door void", (-.85, .60, -.685), (.30, .90, .03), "dark", .004)
    box("Eave light strip", (-.85, 1.50, -.63), (.60, .05, .06), "light", .004)
    for x in (-.30, .10):
        box("Compost bin", (x, .295, -.45), (.28, .45, .28), "soil", .012)
    box("Potting bench", (-.30, .42, -.05), (.50, .06, .24), "wood", .008)
    box("Seed sack", (.05, .16, -.05), (.16, .18, .16), "canvas", .008)


def t4_greenhouse():
    block("Greenhouse curb", .60, .30, 1.06, .96, .07, .18, "armor", .08)
    for x in (.12, 1.08):
        for z in (-.13, .73):
            kit.cyl("Greenhouse post", (x, .67, z), .035, 1.20, "steel", 10)
    for z in (-.15, .75):
        box("Greenhouse glass wall", (.60, .70, z), (1.00, 1.10, .03),
            "glass", .003)
    for x in (.10, 1.10):
        box("Greenhouse glass side", (x, .70, .30), (.03, 1.10, .90),
            "glass", .003)
    box("Inner bed", (.60, .32, .30), (.80, .16, .60), "soil", .010)
    box("Inner crop", (.60, .43, .30), (.60, .08, .40), "crop", .006)
    box("Greenhouse door frame", (.60, .70, -.17), (.34, 1.10, .05), "steel",
        .005)
    box("Door warning plate", (.60, 1.10, -.19), (.20, .12, .02), "warning",
        .003)
    box("Greenhouse roof frame", (.60, 1.30, .30), (1.12, .07, 1.02), "steel",
        .006)
    box("Greenhouse glass roof", (.60, 1.365, .30), (1.00, .04, .90), "glass",
        .003)
    box("Roof ridge beam", (.60, 1.42, .30), (1.06, .06, .10), "steel", .004)
    box("Ridge light", (.60, 1.50, .30), (.50, .05, .12), "light", .004)


def t5_second_wing():
    for x in (-.65, .35):
        block("Cold frame", x, 1.16, .85 if x < 0 else .80, .40, .07, .55,
              "wood", .07)
        box("Cold frame soil", (x, .58, 1.16), (.70, .08, .28), "soil", .006)
        box("Cold frame lid", (x, .65, 1.16), (.79, .04, .34), "glass", .003)
        cable("Cold frame hoop", (x - .35, 1.00, 1.16), (x + .35, 1.00, 1.16),
              .012, "steel")
    work_lamp(-.1375, 1.16, 1.05, .70, 1.78)
    box("Windbreak wall", (-.15, .90, 1.42), (1.90, .70, .06), "canvas", .008)
    box("Windbreak stripe", (-.15, 1.18, 1.45), (1.90, .08, .02), "warning", .002)
    box("Hoophouse ridge light", (-.15, 1.62, 1.16), (1.40, .05, .10), "light", .003)
    for dx in (-.75, -.15, .45):
        cable("Hoophouse arch", (dx - .30, 1.00, 1.16), (dx + .30, 1.55, 1.16),
              .014, "steel")


def t6_twin_canopy():
    for x in (-1.15, -.15):
        for z in (-.85, .95):
            kit.cyl("Canopy post", (x, 1.00, z), .040, 1.70, "steel", 10)
    box("Canopy frame", (-.65, 1.90, .05), (1.20, .07, 2.00), "steel", .008)
    box("Canopy tarp roof", (-.65, 1.96, .05), (1.10, .05, 1.90), "canvas",
        .008)
    box("Canopy light row", (-.65, 2.01, .05), (.90, .05, .12), "light", .004)
    for z in (-.50, .10, .70):
        cable("Canopy drip line", (-1.05, .50, z), (-.25, .50, z), .012,
              "dark")
    box("Canopy feed crate", (-1.00, .20, .10), (.24, .26, .24), "canvas",
        .010)


def t7_silo_fence():
    block("Silo base", 1.02, 1.02, .56, .56, .07, .20, "armor", .07)
    kit.cyl("Storage silo", (1.02, 1.20, 1.02), .24, 2.10, "steel", 16)
    box("Silo warning band", (1.02, 2.02, 1.02), (.50, .10, .50), "warning",
        .005)
    box("Silo cap", (1.02, 2.28, 1.02), (.52, .06, .52), "armor", .005)
    box("Silo ladder", (1.02, 1.20, .76), (.08, 1.90, .04), "dark", .003)
    cable("Silo feed pipe", (1.02, .90, .80), (.60, .60, .30), .028, "repair")
    for x, z, sx, sz in ((0, -1.38, 2.76, .04), (0, 1.38, 2.76, .04),
                         (-1.38, 0, .04, 2.76), (1.38, 0, .04, 2.76)):
        box("Reinforced rail", (x, .72, z), (sx, .04, sz), "steel", .005)
    for x in (-1.38, 1.38):
        for z in (-1.38, 1.38):
            box("Post hazard band", (x, .62, z), (.09, .08, .09), "warning",
                .003)


def t8_water_treatment():
    block("Treatment basin", .20, -1.00, .90, .55, .07, .75, "armor", .07)
    box("Basin rim", (.20, .845, -1.00), (.98, .05, .63), "steel", .006)
    box("Basin water", (.20, .70, -1.00), (.78, .04, .43), "glass", .003)
    box("Basin divider", (.20, .50, -1.00), (.05, .55, .43), "steel", .005)
    kit.cyl("Clarifier tank", (.20, 1.60, -1.00), .20, 1.70, "steel", 16)
    box("Clarifier cap", (.20, 2.48, -1.00), (.44, .06, .44), "armor", .005)
    box("Clarifier cap light", (.20, 2.54, -1.00), (.12, .05, .12), "light",
        .004)
    cable("Treatment feed bridge", (.20, 2.30, -1.00), (.60, 1.60, .30), .035,
          "repair")
    cable("Basin return pipe", (.20, 1.00, -1.00), (-.65, .60, -.50), .025,
          "dark")


def t9_store_barn():
    block("Store barn", -.85, -.95, .95, .75, .07, 2.55, "worn", .09)
    block("Barn roof", -.85, -.95, 1.05, .85, 2.62, .18, "armor", .08)
    box("Barn eave band", (-.85, 2.66, -.95), (1.00, .08, .80), "steel", .006)
    box("Barn door void", (-.85, 1.00, -.56), (.44, 1.70, .04), "dark", .005)
    box("Barn facade light", (-.85, 2.45, -.56), (.70, .06, .05), "light",
        .004)
    box("Barn warning stripe", (-.85, 1.90, -.56), (.80, .08, .03), "warning",
        .003)
    for x in (-1.05, -.65):
        kit.cyl("Barn vent", (x, 2.85, -.95), .05, .15, "steel", 10)
        box("Vent cap", (x, 2.93, -.95), (.13, .03, .13), "armor", .003)


def t10_food_hall():
    for z in (-.15, .75):
        box("Hall glass wall", (.60, 1.95, z), (1.00, 1.10, .03), "glass",
            .003)
    for x in (.10, 1.10):
        box("Hall glass side", (x, 1.95, .30), (.03, 1.10, .90), "glass",
            .003)
    for x in (.12, 1.08):
        for z in (-.13, .73):
            kit.cyl("Hall mullion", (x, 1.95, z), .030, 1.10, "steel", 10)
    box("Hall roof frame", (.60, 2.54, .30), (1.12, .07, 1.02), "steel", .006)
    box("Hall glass roof", (.60, 2.60, .30), (1.00, .05, .90), "glass", .003)
    box("Crown tank neck", (.60, 2.64, .30), (.20, .06, .20), "steel", .004)
    kit.cyl("Crown tank", (.60, 2.90, .30), .22, .50, "steel", 16)
    box("Crown warning band", (.60, 3.05, .30), (.46, .07, .46), "warning",
        .004)
    box("Crown cap", (.60, 3.17, .30), (.48, .05, .48), "armor", .004)
    box("Crown beacon", (.60, 3.21, .30), (.10, .05, .10), "light", .004)
    cable("Crown feed pipe", (.60, 2.90, .30), (1.02, 2.20, 1.02), .030,
          "repair")
    box("Entrance canopy", (.95, 1.10, -.60), (.50, .05, .40), "canvas", .006)
    for x in (.75, 1.15):
        kit.cyl("Canopy pole", (x, .60, -.60), .025, 1.00, "steel", 8)


def build(tier):
    collection = kit.begin(f"Farm_T{tier}")
    foundation()
    if tier <= 2:
        t1_protected_beds()
        if tier >= 2:
            t2_irrigation()
    else:
        t1_protected_beds()
        t2_irrigation()
        t3_tool_shed()
        if tier >= 4:
            t4_greenhouse()
        if tier >= 5:
            t5_second_wing()
        if tier >= 6:
            t6_twin_canopy()
        if tier >= 7:
            t7_silo_fence()
        if tier >= 8:
            t8_water_treatment()
        if tier >= 9:
            t9_store_barn()
        if tier >= 10:
            t10_food_hall()
    return collection


def main():
    extra_materials = [
        ("soil", (.045, .030, .020), (.20, .13, .075), .92, 0, .25),
        ("crop", (.075, .085, .030), (.30, .32, .16), .85, 0, .20),
        ("canvas", (.14, .13, .10), (.45, .42, .33), .80, 0, .18),
        ("wood", (.070, .037, .018), (.30, .15, .055), .82, 0, .22),
    ]
    render_family(
        "Farm", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-farm-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
