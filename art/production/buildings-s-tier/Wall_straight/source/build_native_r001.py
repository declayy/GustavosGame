"""Render native Wall_straight composition anchors (T1, T10) and later tiers.

A straight defensive wall segment along the X axis through the tile centre
(z=0, 0.6 thick).  It grows from a timber barricade with barbed wire into a
dockable fortress wall with armor skin and massive joint heads at x=+-1.35
(dock planes x=+-1.50 for Wall_corner / Wall_gate / Wall_tower).  Walkway
heights follow the joint wall-compound convention 0.80 + 0.22*(T-1), shared
by all four wall modules.  It stays below the HQ at every tier and never
reads as a house, barracks, factory or second HQ.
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

# Joint wall-compound convention: walkway top per tier (identical in all
# four wall modules).  Nominal overall heights from tier-spec-v1.json.
WEHRGANG = [0.80, 1.02, 1.24, 1.46, 1.68, 1.90, 2.12, 2.34, 2.56, 2.78]
HEIGHTS = [1.00, 1.20, 1.60, 1.70, 1.85, 2.10, 2.50, 2.90, 3.40, 3.90]
# Provisional low crown T1/T2 (palisade) and T4-T6 (concrete band / railing
# phases); full 0.35 stone parapet T3 and permanently from T7, so every
# stage stays under heightWorld + 0.07.
PARAPET = [0.20, 0.18, 0.35, 0.24, 0.17, 0.20, 0.35, 0.35, 0.35, 0.35]


def W(tier):
    return WEHRGANG[tier - 1]


def P(tier):
    return PARAPET[tier - 1]


def foundation():
    # Aprons flank the wall (no overlap with the shaft); end sills mark
    # the x=+-1.50 dock planes.  Shaft bottom stays at y=0.
    for z in (-0.95, 0.95):
        box("Wall apron", (0, .025, z), (2.94, .05, 1.00), "foundation", .010)
    for x in (-1.44, 1.44):
        box("Joint sill", (x, .04, 0), (.12, .08, .70), "worn", .008)
    box("Hazard sill stripe", (0, .058, -1.44), (2.0, .02, .06), "warning", .004)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .09, z), .040, .08, "steel", 12)


def shaft_and_deck(tier, mat):
    w = W(tier)
    block("Wall shaft", 0, 0, 3.0, 0.6, 0, w, mat, .10)
    # Deck plate sunk so its top is exactly the walkway height.
    box("Walkway deck", (0, w - .01, 0), (2.90, .02, 0.56), "timber", .004)
    # South (field-side) parapet teeth with embrasure gaps; max = W + P.
    p = P(tier)
    tooth_mat = "timber" if (tier <= 2 or tier == 6) else "wallstone"
    x = -1.30
    i = 0
    while x <= 1.31:
        i += 1
        box(f"Parapet tooth {i}", (x, w + p / 2, -.24), (.34, p, .12),
            tooth_mat, .006)
        x += .52
    # Low north curb (city side); the T6 railing stands on the deck inside it.
    box("North curb", (0, w + .06, .24), (3.0, .12, .12), tooth_mat, .006)


def barbed_wire(w):
    for x in (-1.10, -.35, .35, 1.10):
        box("Wire post", (x, w + .10, .18), (.05, .20, .05), "timber", .004)
    cable("Wire strand low", (-1.45, w + .10, .18), (1.45, w + .10, .18),
          .014, "dark")
    cable("Wire strand high", (-1.45, w + .18, .18), (1.45, w + .18, .18),
          .014, "dark")
    for x in (-.75, 0, .75):
        box("Barricade warning board", (x, w * .45, -.315), (.50, .18, .02),
            "warning", .004)


def t2_bracing(w):
    # Massive timber A-frames + full-length walers (T2 milestone).
    for x in (-1.10, -.35, .35, 1.10):
        cable("Bracing strut south", (x, .05, -.95), (x, w * .85, -.28),
              .045, "timber")
        cable("Bracing strut north", (x, .05, .95), (x, w * .85, .28),
              .045, "timber")
        box("Strut foot", (x, .06, -.95), (.16, .12, .16), "worn", .008)
        box("Strut foot", (x, .06, .95), (.16, .12, .16), "worn", .008)
    for z in (-.37, .37):
        box("Longitudinal waler", (0, w * .55, z), (2.94, .12, .10),
            "timber", .008)
    box("Waler warning band", (0, w * .55, -.435), (1.4, .10, .02),
        "warning", .003)


def t3_ramp_lamps(w):
    # South access ramp (4 steps) + two bright wall lamps.
    for i in range(4):
        top = w * (i + 1) / 4
        box(f"Ramp step {i + 1}", (0, top / 2, -.41 - .30 * (3 - i)),
            (.90, top, .30), "worn", .008)
    box("Shaft warning stripe", (0, w * .45, -.315), (2.60, .14, .02),
        "warning", .003)
    for x in (-.90, .90):
        box("Wall lamp", (x, w * .62, -.33), (.10, .14, .06), "light", .004)


def t4_core_band():
    # Massive concrete core band with hazard striping (T4 milestone).
    box("Concrete core band", (0, .75, 0), (3.0, .60, .74), "body", .012)
    box("Core hazard band", (0, .95, -.385), (2.94, .14, .02), "warning", .003)
    box("Core hazard band", (0, .55, .385), (2.94, .14, .02), "warning", .003)


def t5_north_shell(w):
    # Second north shell + widened deck + bright anchor-bolt rows.
    block("North shell", 0, .42, 2.94, .24, 0, w, "wallstone", .08)
    box("Widened deck", (0, w - .01, .10), (2.90, .02, 0.76), "timber", .004)
    for i, x in enumerate([x / 4 for x in range(-5, 6)]):
        bolt = kit.cyl(f"Anchor bolt {i + 1}", (x, w * .55, -.33), .020,
                       .030, "steel", 10)
        bolt.rotation_euler[0] = 1.5707963
    box("Shell warning stripe", (0, w * .30, -.315), (2.60, .12, .02),
        "warning", .003)


def t6_walkway(w):
    # Walkway fit-out: railing, lamps, shields (T6 milestone).
    for i, x in enumerate(((-1.35, -0.68, 0, 0.68, 1.35))):
        box(f"Railing post {i + 1}", (x, w + .10, .20), (.06, .20, .06),
            "timber", .004)
        box(f"Railing lamp {i + 1}", (x, w + .13, .20), (.09, .09, .09),
            "light", .004)
    box("Railing top rail", (0, w + .185, .20), (2.94, .05, .06), "timber",
        .004)
    box("Railing mid rail", (0, w + .10, .20), (2.94, .04, .05), "timber",
        .003)
    for i, x in enumerate((-.90, -.30, .30, .90)):
        box(f"Crest shield {i + 1}", (x, w - .12, -.315), (.30, .22, .02),
            "warning", .003)


def t7_stair(w):
    # South access stair (6 steps) with nosing stripes + lit stair head.
    for i in range(6):
        top = w * (i + 1) / 6
        box(f"Stair step {i + 1}", (0, top / 2, -1.32 + .18 * i),
            (.80, top, .20), "wallstone", .006)
        box(f"Step nosing {i + 1}", (0, top - .02, -1.40 + .18 * i),
            (.80, .03, .03), "warning", .002)
    for z, depth in ((-0.90, 1.10), (-0.52, 1.00)):
        box("Stair stringer", (.48, w / 2, z), (.08, w, depth), "body",
            .008)
    box("Stair head post", (.45, w + .20, -.30), (.07, .40, .07), "steel",
        .004)
    box("Stair head lamp", (.45, w + .28, -.30), (.11, .11, .11), "light",
        .004)


def t8_armor(w):
    # Steel armor skin on both faces + chevrons + bolt rows (T8 milestone).
    for i, x in enumerate(((-1.09, -0.36, 0.36, 1.09))):
        box(f"Armor plate S{i + 1}", (x, w * .42, -.325), (.68, w * .72, .04),
            "plate", .006)
        box(f"Armor plate N{i + 1}", (x, w * .42, .325), (.68, w * .72, .04),
            "plate", .006)
    for i, x in enumerate((-.72, 0, .72)):
        box(f"Chevron plate {i + 1}", (x, w * .42, -.355), (.40, .30, .02),
            "warning", .003)
    box("Armor belt", (0, w * .85, 0), (2.90, .12, .68), "steel", .008)
    for i, x in enumerate([x / 4 for x in range(-5, 6)]):
        for y in (w * .12, w * .72):
            bolt = kit.cyl(f"Plate bolt {i + 1}", (x, y, -.36), .018, .026,
                           "steel", 10)
            bolt.rotation_euler[0] = 1.5707963


def t9_crown(w, p):
    # Crown band + pilaster strips + short signal beacon (under H + .07).
    box("Crown band", (0, w + p + .04, -.24), (3.0, .08, .20), "steel", .006)
    for x in (-.90, .90):
        box("Pilaster strip", (x, (w + p) / 2, -.335), (.34, w + p, .10),
            "wallstone", .008)
        box("Pilaster inset", (x, (w + p) * .55, -.395), (.16, .50, .02),
            "warning", .003)
    kit.cyl("Beacon pole", (.90, (w + 3.30) / 2, .05), .035,
            3.30 - w, "steel", 12)
    box("Beacon head", (.90, 3.36, .05), (.16, .16, .16), "light", .004)


def t10_joint_heads(h):
    # Massive joint heads: 0.5 x 0.9 x H pillars at x=+-1.20.  Their outer
    # faces (x=+-1.45) sit just inside the +-1.47 render bound and dock
    # against the +-1.50 planes of corner/gate/tower (0.03 assembly gap).
    for x in (-1.20, 1.20):
        box("Joint head", (x, h / 2, 0), (.50, h, .90), "wallstone", .012)
        box("Joint head cap", (x, h + .03, 0), (.50, .06, .90), "armor",
            .008)
        for y in (2.20, 3.10):
            box("Joint head band", (x, y, 0), (.52, .18, .92), "warning",
                .004)
        box("Joint beacon", (x * .82, 3.50, -.20), (.12, .16, .12), "light",
            .004)
        box("Joint banner", (x, 2.62, -.47), (.40, .60, .03), "repair", .004)


def build(tier):
    collection = kit.begin(f"Wall_straight_T{tier}")
    w = W(tier)
    foundation()
    if tier <= 2:
        shaft_and_deck(tier, "timber")
        barbed_wire(w)
        if tier >= 2:
            t2_bracing(w)
    else:
        shaft_and_deck(tier, "wallstone")
        if tier <= 5:
            # Kept timber backup bracing while the stone wall settles.
            t2_bracing(w)
        t3_ramp_lamps(w)
        if tier >= 4:
            t4_core_band()
        if tier >= 5:
            t5_north_shell(w)
        if tier >= 6:
            t6_walkway(w)
        if tier >= 7:
            t7_stair(w)
        if tier >= 8:
            t8_armor(w)
        if tier >= 9:
            t9_crown(w, P(tier))
        if tier >= 10:
            t10_joint_heads(HEIGHTS[tier - 1])
    return collection


def main():
    extra_materials = [
        ("wallstone", (.16, .155, .14), (.52, .50, .44), .85, 0, .22),
        ("timber", (.070, .037, .018), (.30, .15, .055), .82, 0, .22),
        ("plate", (.10, .13, .15), (.38, .46, .50), .45, .75, .08),
    ]
    render_family(
        "Wall_straight", build, HERE,
        revisions=REVISION,
        extra_materials=extra_materials,
        status_candidate="native-wall-straight-candidate-not-installed",
    )


if __name__ == "__main__":
    main()
