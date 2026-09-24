"""Render native Embassy composition anchors (T1, T10) and later tiers.

The family grows from a modest negotiation outpost into a representative
diplomacy centre: an open negotiation pavilion, a reception hall, a council
wing, a protective ring, a facade crown and a flat diplomat dome.  It stays
clearly below the HQ, never reads as a palace, a command bunker, a barracks
or a naked factory.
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
    block("3x3 embassy datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    block("Embassy forecourt earth", 0, .05, 1.90, 1.10, .055, .02, "worn", .08)
    box("Court paving", (0, .075, -.30), (2.30, .03, 1.55), "worn", .010)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)
    box("Envoy stripe", (0, .082, -1.44), (2.0, .02, .06), "diplomat", .004)


def gate_marker(z=-1.42):
    box("Embassy gate marker", (0, .60, z), (.22, .22, .035), "diplomat", .004)
    box("Marker post", (0, .42, z), (.05, .20, .05), "steel", .003)


def envoy_light(x, y, z):
    kit.cyl("Reception work light", (x, y, z), .022, .07, "light", 10)


def hall_lantern(x, y, z, h, r=.035):
    kit.cyl("Hall lantern", (x, y + h/2, z), r, h, "steel", 10)
    box("Lantern cap", (x, y + h + .02, z), (.14, .04, .14), "dark", .004)


def archive_crate(x, z, s):
    box("Archive crate", (x, .07 + s/2, z), (s, s, s), "envoy", .006)
    box("Crate lid band", (x, .07 + s/2, z + s*.34), (s*.8, s, .012), "dark", .003)


def negotiation_table(x, z, h=.34):
    block("Negotiation table", x, z, .42, .26, .07, h, "diplomat", .05)
    box("Table top", (x, .07 + h + .02, z), (.36, .035, .18), "steel", .003)
    envoy_light(x + .26, .07 + h + .22, z)


def supply_module(x, z, h, tier):
    box("Sealed supply unit", (x, .07 + h/2, z), (.34, h, .30), "repair", .012)
    kit.cyl("Supply vent", (x+.07, .12 + h, z-.02), .035, h*.45, "steel", 12)
    cable("Supply feed", (x, .15, z), (x*.4, .20, -1.0), .016, "dark")
    if tier >= 7:
        box("Second supply unit", (-x, .07 + h*.8, z*.5), (.24, h*.9, .22), "repair", .010)


def t1_negotiation_outpost():
    block("Negotiation pavilion", -.30, -.35, 1.00, .90, .07, 1.00, "diplomat", .09)
    block("Pavilion roof", -.30, -.35, 1.10, .98, 1.08, .08, "body", .07)
    kit.cyl("Envoy banner pole", (.30, .90, -.60), .025, .50, "steel", 10)
    box("Envoy banner", (.30, 1.02, -.60), (.20, .14, .02), "diplomat", .003)
    negotiation_table(.58, -.20)
    archive_crate(-.95, .55, .22)
    supply_module(-.55, .90, .42, 1)
    box("Gate envoy plate", (0, .55, -1.42), (.30, .20, .035), "diplomat", .004)
    box("Open entry void", (-.30, .60, .11), (.34, .72, .03), "dark", .005)


def t2_reception_cells():
    block("Second reception cell", .55, -.42, 1.00, .86, .07, .92, "diplomat", .08)
    block("Cell roof", .55, -.42, 1.08, .94, 1.00, .07, "body", .06)
    box("Negotiation canopy", (0, .95, -.42), (.62, .10, .72), "armor", .01)
    for x in (-.28, .28):
        box("Canopy post", (x, .50, -.42), (.06, .90, .06), "steel", .004)
    for x in (-1.18, 1.02):
        box("Expansion scaffold", (x, .38, -.30), (.06, .72, .80), "wood", .008)
    archive_crate(.78, .62, .20)
    negotiation_table(-.70, .30, .30)


def t3_reception_hall():
    block("Reception hall", .10, .05, 1.30, 1.20, .07, 1.78, "diplomat", .10)
    block("Hall roof", .10, .05, 1.40, 1.28, 1.86, .10, "body", .08)
    box("Reception desk void", (.10, 1.00, .58), (1.06, .92, .05), "dark", .008)
    box("Hall lintel", (.10, .98, .60), (1.18, .16, .07), "body", .006)
    box("Hall entry", (.10, .68, .60), (.36, .90, .05), "steel", .004)
    for x in (-.50, .10, .70):
        hall_lantern(x, 1.86, -.30, .06)
    for y in (.66, 1.06, 1.46):
        box("Hall window band", (1.42, y, .05), (.035, .32, .80), "glass", .003)
    envoy_light(.30, 1.56, .66)
    envoy_light(1.06, 1.56, -.14)
    envoy_light(-.46, 1.56, .30)
    for x in (-.78, .98):
        block("Hall bracing", x, -1.05, .14, .18, .07, 1.48, "steel", .04)


def t4_protection_chamber():
    block("Protection chamber", 1.08, .36, .60, 1.00, .07, 1.32, "diplomat", .08)
    block("Chamber roof", 1.08, .36, .68, 1.08, 1.40, .08, "armor", .07)
    box("Chamber entry", (1.08, .66, .88), (.34, .82, .045), "steel", .004)
    for z in (-.30, .52):
        box("Chamber window", (1.38, .82, z), (.035, .32, .20), "glass", .003)
    block("Archive store", 1.02, -.70, .46, .40, .07, .62, "repair", .06)
    archive_crate(1.28, -.52, .16)
    cable("Chamber trunk", (1.08, .30, .06), (1.08, .90, -.60), .016, "dark")


def t5_council_wing():
    block("Council wing", -1.08, .28, .72, .70, .07, 1.22, "diplomat", .08)
    block("Wing roof", -1.08, .28, .68, .78, 1.30, .08, "body", .06)
    for x in (-1.30, -1.06, -.82):
        box("Wing window", (x, .68, -.08), (.26, .32, .035), "glass", .003)
    block("Wing joint", -.72, .54, .16, .22, .07, 1.66, "armor", .05)
    cable("Wing utility trunk", (-.72, .36, -.08), (-.72, 1.20, -.66), .016, "dark")


def t6_reception_gallery():
    block("Reception gallery", .10, .05, 1.44, 1.42, 1.94, .20, "diplomat", .10)
    box("Gallery light row", (.10, 2.12, .24), (1.20, .09, .08), "light", .004)
    for x in (-.30, .10, .50):
        envoy_light(x, 2.20, -.10)
    block("Closed forecourt paving", -.10, -.84, 1.44, .34, .07, .16, "worn", .07)
    for z in (-.96, -.72):
        box("Envoy ramp", (0, .17, z), (.90, .08, .34), "steel", .005)
    cable("Gallery service trunk", (-.72, .42, -.40), (.06, 1.66, -.30), .018, "dark")


def t7_protective_ring():
    for x in (-1.14, 1.14):
        block("Protective corner", x, -1.12, .40, .40, .07, 2.24, "armor", .07)
        box("Corner envoy band", (x, 1.32, -1.12), (.34, .14, .34), "diplomat", .005)
    box("Protective base band", (0, .40, -1.10), (2.06, .30, .30), "armor", .08)
    for x in (-.68, .62):
        block("Roof lantern rail", x, -.58, 1.44, .06, .07, .34, "armor", .05)
    supply_module(-.50, -.92, .42, 7)
    box("Lantern duct", (.20, .88, -1.34), (1.10, .16, .09), "steel", .005)
    box("Lantern duct", (.20, 1.22, -1.34), (1.10, .10, .06), "steel", .004)
    cable("Guard trunk", (-.72, .52, .40), (-.40, 1.46, .40), .018, "dark")


def t8_dominant_embassy():
    block("Council wing extension", -1.36, .36, .16, .56, .07, .92, "diplomat", .06)
    block("Chamber extension", 1.36, .32, .16, .50, .07, .80, "diplomat", .06)
    block("Embassy parapet front", .10, -.88, 1.56, .20, 2.20, .30, "diplomat", .08)
    block("Embassy parapet side", -.80, .36, .16, 1.18, 2.20, .26, "diplomat", .07)
    box("Secured reception facade", (0, 1.04, -1.42), (1.70, .88, .06), "diplomat", .008)
    for x in (-.66, 0, .66):
        box("Facade mullion", (x, 1.04, -1.44), (.05, .82, .045), "armor", .004)
    box("Reception light bank", (0, 2.34, -1.20), (1.30, .10, .10), "light", .006)
    for x in (-.40, 0, .40):
        envoy_light(x, 2.42, -1.28)
    block("Archive annex", .30, .70, .62, .46, .07, 1.10, "repair", .07)
    block("Annex roof", .30, .72, .72, .54, 1.17, .09, "body", .05)


def t9_facade_crown():
    block("Left crown band", -1.40, -.10, .12, 1.30, .07, 3.20, "armor", .07)
    block("Right crown band", 1.34, -.12, .12, 1.36, .07, 3.20, "armor", .07)
    for x, z in ((-1.24, .90), (1.22, .88), (-1.22, -.60), (1.24, -.58)):
        block("Crown pilaster", x, z, .30, .30, .07, 3.14, "armor", .06)
    block("Sealed parapet edge", .10, .90, 1.50, .07, .07, .84, "steel", .05)
    block("Sealed parapet edge", -.88, .90, 1.00, .06, .07, .42, "steel", .04)
    box("Crown vent band", (0, 2.48, .5), (1.40, .08, .20), "steel", .004)
    for x in (-.56, .56):
        block("Crown stack", x, -.0, .20, .16, .07, 3.40, "armor", .06)
    box("Sealed crown cap", (0, 3.20, .08), (1.60, .10, 1.40), "diplomat", .007)
    box("Crown vent rank", (0, 3.04, .5), (1.30, .12, .16), "steel", .004)


def t10_diplomacy_dome():
    block("Crown plinth", .10, .05, 1.50, 1.30, 1.96, .40, "diplomat", .10)
    block("Crown plinth cap", .10, .05, 1.56, 1.36, 2.38, .10, "diplomat", .08)
    block("Dome base", .10, .05, 1.28, 1.22, 2.50, .28, "diplomat", .09)
    block("Dome mid tier", .10, .05, 1.02, 1.02, 2.80, .36, "diplomat", .08)
    block("Dome top tier", .10, .05, .72, .72, 3.18, .30, "armor", .07)
    box("Dome light row", (.10, 3.50, -.30), (.56, .08, .26), "light", .004)
    for x in (-.12, .10, .32):
        envoy_light(x, 3.58, -.44)
    for x in (-.78, .98):
        block("Guard corner", x, -1.30, .26, .26, .07, 3.00, "armor", .06)
    box("Gate reception bay", (0, 1.46, -1.42), (1.40, .60, .06), "diplomat", .007)
    box("Gate envoy plate", (0, 1.64, -1.36), (.40, .30, .035), "diplomat", .004)
    box("Flat diplomat dome", (.10, 3.90, .10), (.46, .34, .46), "envoy", .008)
    for x in (-.50, .50):
        box("Dome envoy beacon", (x, 3.94, .42), (.10, .14, .10), "diplomat", .02)


def build(tier):
    collection = kit.begin(f"Embassy_T{tier}")
    foundation()
    if tier <= 2:
        t1_negotiation_outpost()
        if tier >= 2:
            t2_reception_cells()
    else:
        negotiation_table(-.18, -.8)
        archive_crate(-.92, .45, .22)
        supply_module(-.50, -.92, .42, tier)
        gate_marker()
        t3_reception_hall()
        if tier >= 4:
            t4_protection_chamber()
        if tier >= 5:
            t5_council_wing()
        if tier >= 6:
            t6_reception_gallery()
        if tier >= 7:
            t7_protective_ring()
        if tier >= 8:
            t8_dominant_embassy()
        if tier >= 9:
            t9_facade_crown()
        if tier >= 10:
            t10_diplomacy_dome()
    return collection


def main():
    extra_materials = [
        ("diplomat", (.20, .16, .10), (.55, .46, .30), .60, .15, .18),
        ("envoy", (.05, .10, .16), (.12, .30, .50), .55, .20, .15),
        ("wood", (.070, .037, .018), (.30, .15, .055), .82, 0, .22),
    ]
    render_family(
        "Embassy", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-embassy-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
