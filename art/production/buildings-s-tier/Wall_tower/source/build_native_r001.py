"""Render native Wall_tower composition anchors (T1..T10).

Slender observation tower in tile centre (1.2 x 1.2) with bilateral
walkway joints on Wall_straight walkway height: W(T) = 0.80 + 0.22*(T-1).
Bridges leave the tower faces (x = +-0.60) at walkway top edge and run to
x = +-1.47 (nominal joint +-1.50 with the 0.03 datum inset). The crown
above the platform always closes exactly at the tier heightWorld.

Bounds: x/z within +-1.47, y >= 0, max <= heightWorld + 0.07.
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

TIER_H = {1: 1.20, 2: 1.40, 3: 1.80, 4: 1.90, 5: 2.05,
          6: 2.30, 7: 2.70, 8: 3.10, 9: 3.60, 10: 4.00}


def walkway(tier: int) -> float:
    return 0.80 + 0.22 * (tier - 1)


def foundation():
    block("3x3 tower datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    block("Tower yard earth", 0, .05, 1.90, 1.10, .055, .02, "worn", .08)
    box("Court paving", (0, .075, -.30), (2.30, .03, 1.55), "worn", .010)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)
    box("Contamination stripe", (0, .082, -1.44), (2.0, .02, .06), "warning", .004)


def tower_shaft(w):
    block("Tower base flare", 0, 0, 1.40, 1.40, .07, .18, "body", .10)
    block("Tower shaft", 0, 0, 1.20, 1.20, .07, w - .07, "towerstone", .10)
    box("Shaft steel band", (0, w * .5, 0), (1.26, .08, 1.26), "steel", .008)


def walkway_bridges(w):
    for sx in (-1, 1):
        box(f"Walkway bridge {'+X' if sx > 0 else '-X'}",
            (sx * 1.035, w - .04, 0), (.87, .08, .60), "timber", .008)
        for sz in (-.26, .26):
            box(f"Bridge rail {'+X' if sx > 0 else '-X'}",
                (sx * 1.035, w + .05, sz), (.87, .10, .04), "steel", .006)
        box(f"Joint warning plate {'+X' if sx > 0 else '-X'}",
            (sx * 1.30, w + .005, 0), (.10, .03, .50), "warning", .004)


def tower_platform(w):
    box("Tower platform", (0, w + .04, 0), (1.50, .08, 1.50), "steel", .010)
    for sz in (-.70, .70):
        box("Platform edge stripe", (0, w + .08, sz), (1.30, .02, .06), "warning", .003)


def base_ring(w):
    y = w + .08 + .06
    box("Base ring front", (0, y, .69), (1.50, .12, .12), "body", .008)
    box("Base ring back", (0, y, -.69), (1.50, .12, .12), "body", .008)
    box("Base ring left", (-.69, y, 0), (.12, .12, 1.26), "body", .008)
    box("Base ring right", (.69, y, 0), (.12, .12, 1.26), "body", .008)


def t2_buttresses(w):
    for x in (-.69, .69):
        for z in (-.69, .69):
            block("Corner strut", x, z, .18, .18, .07, w - .07, "timber", .05)
            box("Strut warning band", (x, w * .5, z), (.20, .08, .20), "warning", .004)


def t3_ladder(w):
    for x in (-.12, .12):
        box("Ladder rail", (x, (.07 + w) / 2, .64), (.05, w - .07, .05), "steel", .005)
    y = .25
    top_rung = True
    while y < w - .05:
        mat = "warning" if y + .22 >= w - .05 else "steel"
        box("Ladder rung", (0, y, .64), (.29, .04, .04), mat, .004)
        y += .22


def t4_ground_crates():
    box("Watch crate", (.95, .07 + .11, .45), (.22, .22, .22), "timber", .006)
    box("Crate lid band", (.95, .07 + .11, .45 + .075), (.18, .22, .012), "dark", .003)
    box("Rope coil crate", (-.95, .07 + .10, -.20), (.20, .20, .20), "timber", .006)
    box("Tower warning plate", (0, .55, .615), (.30, .20, .02), "warning", .004)


def t5_store_annex():
    block("Storage annex", -.95, -.80, .55, .45, .07, .55, "timber", .08)
    box("Annex roof", (-.95, .64, -.80), (.61, .06, .51), "steel", .006)
    box("Annex warning stripe", (-.95, .40, -.565), (.45, .08, .02), "warning", .003)
    box("Step block low", (-.95, .10, -.45), (.40, .06, .18), "body", .006)
    box("Step block high", (-.95, .16, -.52), (.40, .06, .12), "body", .006)


def searchlight(x, y, z):
    box("Searchlight housing", (x, y, z), (.16, .16, .16), "steel", .008)
    box("Searchlight lens", (x, y, z + .085), (.10, .10, .03), "light", .003)


def crown(tier, w, h):
    y0 = w + .20
    hc = h - y0
    if tier <= 3:
        box("Parapet front", (0, y0 + hc / 2, .70), (1.50, hc, .10), "towerstone", .008)
        box("Parapet back", (0, y0 + hc / 2, -.70), (1.50, hc, .10), "towerstone", .008)
        box("Parapet left", (-.70, y0 + hc / 2, 0), (.10, hc, 1.30), "towerstone", .008)
        box("Parapet right", (.70, y0 + hc / 2, 0), (.10, hc, 1.30), "towerstone", .008)
        for x in (-.70, .70):
            for z in (-.70, .70):
                box("Corner cap", (x, h - .03, z), (.16, .06, .16), "warning", .004)
        box("Tower sigil plate", (0, y0 + hc / 2, .76), (.30, .14, .02), "warning", .003)
    elif tier <= 5:
        box("Cabin back wall", (0, y0 + hc / 2, -.70), (1.50, hc, .12), "towerstone", .008)
        box("Cabin left wall", (-.69, y0 + hc / 2, 0), (.12, hc, 1.28), "towerstone", .008)
        box("Cabin right wall", (.69, y0 + hc / 2, 0), (.12, hc, 1.28), "towerstone", .008)
        fh = min(.20, hc)
        box("Cabin front low wall", (0, y0 + fh / 2, .70), (1.50, fh, .12), "body", .008)
        box("Cabin timber lintel", (0, y0 + hc - .04, .60), (1.30, .07, .10), "timber", .005)
        box("Observation slit", (0, y0 + hc * .6, -.63), (.60, .10, .02), "dark", .003)
        box("Cabin warning plate", (-.40, y0 + fh / 2, .77), (.22, .10, .02), "warning", .003)
    elif tier <= 7:
        box("Post back wall", (0, y0 + hc / 2, -.70), (1.50, hc, .12), "body", .008)
        box("Post left wall", (-.69, y0 + hc / 2, 0), (.12, hc, 1.28), "body", .008)
        box("Post right wall", (.69, y0 + hc / 2, 0), (.12, hc, 1.28), "body", .008)
        fh = min(.22, hc)
        box("Post front parapet", (0, y0 + fh / 2, .70), (1.50, fh, .12), "towerstone", .008)
        box("Post light bar", (0, h - .12, -.55), (.80, .06, .06), "light", .003)
        if tier == 6:
            searchlight(0, h - .22, .45)
        else:
            searchlight(-.45, h - .22, .45)
            searchlight(.45, h - .22, .45)
            for x in (-.60, .60):
                box("Head post", (x, y0 + (hc - .10) / 2, .60), (.10, hc - .10, .10), "timber", .005)
        box("Post warning cap", (0, h - .03, -.70), (.50, .06, .14), "warning", .004)
        cable("Post power feed", (.30, w - .30, .30), (.30, h - .25, -.30), .016, "dark")
    elif tier <= 9:
        box("Loop front wall", (0, y0 + hc / 2, .67), (1.50, hc, .16), "body", .008)
        box("Loop back wall", (0, y0 + hc / 2, -.67), (1.50, hc, .16), "body", .008)
        box("Loop left wall", (-.67, y0 + hc / 2, 0), (.16, hc, 1.18), "body", .008)
        box("Loop right wall", (.67, y0 + hc / 2, 0), (.16, hc, 1.18), "body", .008)
        for x in (-.67, .67):
            for z in (-.67, .67):
                box("Armor corner pillar", (x, y0 + hc / 2, z), (.20, hc, .20), "armor", .008)
        for x in (-.45, 0, .45):
            box("Front slit", (x, y0 + hc * .55, .755), (.16, .08, .02), "dark", .002)
            box("Back slit", (x, y0 + hc * .55, -.755), (.16, .08, .02), "dark", .002)
        for z in (-.35, .35):
            box("Side slit left", (-.755, y0 + hc * .55, z), (.02, .08, .16), "dark", .002)
            box("Side slit right", (.755, y0 + hc * .55, z), (.02, .08, .16), "dark", .002)
        if tier == 8:
            searchlight(-.45, h - .25, .50)
            searchlight(.45, h - .25, .50)
        else:
            for x in (-.67, .67):
                for z in (-.67, .67):
                    box("Turret cap", (x, h - .08, z), (.24, .16, .24), "towerstone", .008)
                    box("Turret warning band", (x, h - .14, z), (.26, .05, .26), "warning", .003)
            box("Crown light row", (0, h - .12, .60), (.90, .06, .06), "light", .003)
            searchlight(0, h - .30, .50)
        cable("Loop power feed", (.30, w - .30, .30), (.30, h - .30, -.30), .016, "dark")
    else:
        hl = hc - .32
        box("Crown front wall", (0, y0 + hl / 2, .67), (1.50, hl, .16), "body", .008)
        box("Crown back wall", (0, y0 + hl / 2, -.67), (1.50, hl, .16), "body", .008)
        box("Crown left wall", (-.67, y0 + hl / 2, 0), (.16, hl, 1.18), "body", .008)
        box("Crown right wall", (.67, y0 + hl / 2, 0), (.16, hl, 1.18), "body", .008)
        for x in (-.67, .67):
            for z in (-.67, .67):
                box("Crown corner pillar", (x, y0 + hl / 2, z), (.20, hl, .20), "armor", .008)
        for x in (-.45, 0, .45):
            box("Crown front slit", (x, y0 + hl * .55, .755), (.16, .08, .02), "dark", .002)
            box("Crown back slit", (x, y0 + hl * .55, -.755), (.16, .08, .02), "dark", .002)
        for mx in (-.67, 0, .67):
            for mz in (-.67, .67):
                box("Merlon", (mx, h - .26, mz), (.20, .12, .12), "towerstone", .005)
        for mz in (-.30, .30):
            box("Merlon side", (-.67, h - .26, mz), (.12, .12, .20), "towerstone", .005)
            box("Merlon side", (.67, h - .26, mz), (.12, .12, .20), "towerstone", .005)
        box("Hood step low", (0, h - .14, 0), (1.00, .12, 1.00), "steel", .008)
        box("Hood step high", (0, h - .04, 0), (.60, .08, .60), "armor", .008)
        box("Hood warning beacon", (.35, h - .12, .35), (.10, .08, .10), "warning", .004)
        box("Hood light crown", (0, h - .10, -.30), (.44, .06, .06), "light", .003)
        searchlight(-.45, y0 + hl - .20, .50)
        searchlight(.45, y0 + hl - .20, .50)
        cable("Crown power feed", (.30, w - .30, .30), (.30, h - .35, -.30), .016, "dark")


def build(tier):
    collection = kit.begin(f"Wall_tower_T{tier}")
    w = walkway(tier)
    h = TIER_H[tier]
    foundation()
    tower_shaft(w)
    walkway_bridges(w)
    tower_platform(w)
    base_ring(w)
    if tier >= 2:
        t2_buttresses(w)
    if tier >= 3:
        t3_ladder(w)
    if tier >= 4:
        t4_ground_crates()
    if tier >= 5:
        t5_store_annex()
    crown(tier, w, h)
    return collection


def main():
    extra_materials = [
        ("towerstone", (.20, .20, .19), (.55, .54, .50), .85, 0, .20),
        ("timber", (.070, .037, .018), (.30, .15, .055), .82, 0, .22),
    ]
    render_family(
        "Wall_tower", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-wall_tower-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
