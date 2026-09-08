"""Render native ShootingRange composition anchors (T1, T10) and later tiers.

The family is a long, clearly fenced firing range with a back-stop, protective
baffles and a covered firing point.  It must never read as residential housing,
a barracks copy or an HQ command center.
"""
from __future__ import annotations

import argparse
import hashlib
import importlib.util
import json
import math
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[4]
LEGACY = ROOT / "art/production/tier04-v1"
HQ_RENDERER = ROOT / "art/production/buildings-s-tier/Headquarters/source/build_native_r004.py"
REVISION = HERE.parent / "revisions/r001"
sys.path.insert(0, str(LEGACY))

import bpy
import bmesh
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view
import kit
from rig import make_camera
from render import camera_error, bounds

module_spec = importlib.util.spec_from_file_location("hq_native_shared", HQ_RENDERER)
shared = importlib.util.module_from_spec(module_spec)
module_spec.loader.exec_module(shared)


def sha(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def block(name, x, z, w, d, bottom, height, mat="body", cut=.10):
    return shared.r002.block(name, x, z, w, d, bottom, height, mat, min(cut, w/3, d/3))


def box(name, pos, size, mat="armor", bevel=.012):
    return kit.box(name, pos, size, mat, bevel)


def cable(name, a, b, radius=.016, mat="dark"):
    return kit.beam(name, a, b, radius, mat)


def work_lamp(x, y, z):
    kit.cyl("Work light", (x, y, z), .022, .07, "light", 10)


def target_stake(x, z, h=.52):
    box("Target post", (x, .07 + h/2 + .02, z), (.05, h, .05), "body", .004)
    box("Target plate", (x, .07 + h + .03, z), (.40, .10, .05), "repair", .003)


def range_floor():
    block("Range 3x3 footprint datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    box("Earth firing lane", (0, .10, -.05), (.78, .05, 2.38), "worn", .010)
    box("Firing line marking", (0, .113, -1.24), (.80, .03, .06), "dark", .003)
    box("Range start marker", (-.21, .16, -1.33), (.30, .10, .035), "red", .003)
    for sign in (-1, 1):
        box("Lane edge curb", (sign * .41, .12, -.02), (.06, .11, 2.24), "body", .006)
        cable("Lane guard rail", (sign * .47, .35, -1.05), (sign * .47, .35, .88), .014, "repair")
        box("Rail stanchion", (sign * .47, .22, -1.00), (.045, .09, .045), "body", .003)
        box("Rail stanchion", (sign * .47, .22, .85), (.045, .09, .045), "body", .003)


def back_stop_early():
    block("Earth back-stop core", 0, 1.16, 1.40, .30, .07, .62, "worn", .08)
    block("Timber back-stop cap", 0, 1.16, 1.50, .34, .69, .20, "repair", .06)
    for x in (-.50, -.14, .14, .50):
        box("Back-stop timber", (x, .79, 1.22), (.09, .18, .40), "wood", .006)
    box("Back-stop crown", (0, .86, 1.28), (1.42, .08, .26), "steel", .003)


def t1_open_lane():
    back_stop_early()
    block("Open ammo workbench", 1.06, -1.02, .40, .30, .07, .44, "worn", .05)
    box("Workbench tool wall", (1.24, .72, -1.02), (.045, .56, .24), "steel", .005)
    target_stake(-.20, -.66)
    target_stake(.20, -.04)
    target_stake(0, .60)
    work_lamp(1.06, 1.02, -1.02)


def t2_lane_edge():
    for sign in (-1, 1):
        box("Low side baffle", (sign * .50, .56, -.82), (.05, .72, .78), "armor", .008)
        box("Baffle stanchion", (sign * .45, .34, -.82), (.07, .66, .07), "body", .005)
        box("Baffle top rail", (sign * .50, .95, -.82), (.045, .05, .76), "steel", .003)
    block("Fixed target rack", 0, .46, .72, .14, .07, .40, "body", .05)
    target_stake(-.16, .50, .40)
    target_stake(.16, .46, .40)
    box("Fixed bull plate", (0, .16, .30), (.66, .04, .05), "steel", .003)
    for x in (-.72, .72):
        box("Planned stand frame", (x, .16, -.90), (.09, .10, .80), "body", .008)


def t3_covered_stand():
    block("Firing stand base", 0, -1.08, 1.16, .64, .07, .40, "body", .08)
    for side in (-1, 1):
        block("Stand side wall", side * .56, -1.08, .15, .74, .07, 1.34, "armor", .05)
        block("Stand shoulder", side * .56, -.34, .34, .20, .07, 1.02, "body", .05)
    block("Stand armored roof", 0, -1.06, 1.34, .80, 1.41, .13, "armor", .08)
    box("Stand opening void", (0, .58, -1.46), (1.00, .96, .05), "dark", .008)
    box("Stand lintel", (0, .60, -1.44), (1.12, .16, .06), "body", .006)
    block("Stand ammo bench", -.34, -1.28, .40, .26, .07, .36, "worn", .04)
    box("Ammo crate", (-.42, .50, -1.26), (.22, .14, .16), "wood", .005)
    box("Ammo crate", (-.22, .44, -1.30), (.16, .12, .16), "repair", .005)
    work_lamp(.56, 1.18, -1.00)
    for x in (-.50, .50):
        cable("Stand anchor cable", (x, .50, -1.44), (x, 1.46, -1.06), .014, "repair")


def t4_function_wing():
    block("Right function wing", 1.06, -.64, .46, 1.08, .07, 1.06, "worn", .08)
    block("Wing roof", 1.06, -.64, .54, 1.16, 1.13, .11, "armor", .07)
    box("Ammo rack row", (1.02, .60, -.30), (.40, .76, .28), "steel", .006)
    for y in (.42, .68, .94):
        box("Ammo rack shelf", (1.02, y, -.32), (.36, .03, .22), "repair", .002)
    block("Maintenance table", 1.12, -1.00, .26, .34, .07, .34, "worn", .04)
    cable("Wing supply trunk", (1.12, .48, .08), (1.12, 1.16, -.62), .018, "dark")
    work_lamp(1.12, 1.22, -.62)


def t5_lane_wall():
    block("Left lane-wall base", -.64, .03, .16, 2.30, .07, 1.12, "body", .05)
    block("Left lane-wall cap", -.64, .03, .22, 2.34, 1.19, .12, "armor", .05)
    block("Lane-wall signal post", -.70, 1.12, .14, .18, .07, 1.55, "armor", .04)
    box("Range distance board", (0, .16, -.92), (.56, .05, .05), "body", .002)
    box("Range distance stripe", (0, .175, -.92), (.44, .025, .04), "red", .002)
    box("Range distance board", (0, .16, -.34), (.52, .05, .05), "body", .002)
    box("Range distance stripe", (0, .175, -.34), (.40, .025, .04), "red", .002)
    box("Range distance board", (0, .16, .30), (.50, .05, .05), "body", .002)
    work_lamp(-.64, 1.24, -.60)


def t6_two_zone():
    block("Cross-zone baffle", 0, .18, 1.10, .12, .07, 1.82, "armor", .07)
    box("Baffle steel edge", (0, 1.94, .18), (1.16, .06, .16), "steel", .003)
    box("Cross-zone baffle seam", (0, 2.04, .18), (.020, .10, .14), "repair", .002)
    box("Back-stop steel edge", (0, .99, 1.24), (1.50, .07, .36), "steel", .004)
    for x in (-.58, .58):
        block("Back-stop stanchion", x, 1.24, .18, .14, .07, 1.46, "body", .04)
    work_lamp(.56, 1.40, -.30)


def t7_armored_screens():
    for sign in (-1, 1):
        block("Armored side screen", sign * .66, .04, .18, 2.36, .07, 2.30, "armor", .07)
        block("Side screen cap", sign * .66, .04, .26, 2.40, 2.37, .13, "body", .06)
        for z in (-.85, .06, 1.00):
            box("Screen stanchion", (sign * .66, 1.21, z), (.10, 2.28, .10), "body", .006)
    for side in (-1, 1):
        block("Raised stand wall", side * .56, -1.06, .15, .76, .07, 2.12, "armor", .06)
        box("Stand wall seam", (side * .56, 2.24, -1.06), (.14, .10, .02), "steel", .003)
    block("Stand raised roof", 0, -1.04, 1.40, .86, 1.66, .14, "armor", .09)
    work_lamp(-.56, 1.60, -1.00)
    work_lamp(.56, 1.60, -1.00)


def t8_ammo_house():
    block("Secured ammo house", 1.06, -.64, .58, 1.12, .07, 1.92, "armor", .09)
    block("Ammo house roof", 1.06, -.64, .66, 1.20, 1.99, .12, "body", .07)
    for x, z in ((1.32, -1.02), (1.32, -.28)):
        block("House heavy corner", x, z, .22, .22, .07, 2.18, "body", .05)
    box("Ammo roll door", (1.06, .55, -.10), (.34, .92, .05), "steel", .005)
    box("Roll door hinge", (1.06, .55, -.13), (.36, .08, .03), "repair", .002)
    for y in (.52, .86, 1.20):
        box("House vent louver", (1.38, y, -.72), (.032, .30, .16), "dark", .003)
    cable("House security trunk", (1.12, .50, .18), (1.12, 1.30, -.55), .020, "dark")
    work_lamp(1.12, 1.42, -.55)


def t9_impound_block():
    block("Armored impound block", 0, 1.04, 1.66, .54, .07, 2.86, "armor", .09)
    block("Impound block cap", 0, 1.02, 1.74, .60, 2.93, .28, "body", .08)
    for x in (-.64, .64):
        block("Impound stanchion", x, 1.30, .20, .16, .07, 3.28, "body", .05)
    box("Angled protective edge", (0, 3.18, 1.14), (1.70, .10, .30), "steel", .004)
    block("Armored backing wall", 0, 1.30, 1.78, .20, .07, 3.18, "armor", .07)
    box("Backing armor seam", (0, 3.30, 1.30), (1.74, .10, .03), "steel", .003)
    work_lamp(-.70, 2.60, -.40)
    work_lamp(.70, 2.60, -.40)


def t10_endgame_contour():
    for sign in (-1, 1):
        block("Endgame enclosing armor", sign * .80, .02, .22, 2.44, .07, 2.42, "armor", .08)
        block("Enclosing armor cap", sign * .80, .02, .30, 2.48, 2.49, .14, "body", .07)
    for sign in (-1, 1):
        block("Endgame mantle wall", sign * 1.14, -.28, .30, 1.90, .07, 1.62, "body", .07)
        box("Mantle armor belt", (sign * 1.14, 1.26, -.28), (.26, .10, .16), "steel", .004)
    for side in (-1, 1):
        block("Endgame stand wall", side * .56, -1.04, .17, .80, .07, 2.42, "armor", .07)
    block("Endgame stand roof", 0, -1.02, 1.48, .94, 1.92, .16, "armor", .10)
    box("Endgame firing slit", (0, 2.18, -1.44), (1.10, .14, .04), "dark", .004)
    block("Lifted cross-zone baffle", 0, .18, 1.16, .12, .07, 2.34, "armor", .07)
    block("Endgame impound crown", 0, 1.00, 1.30, .54, 3.52, .62, "armor", .10)
    block("Crown roof", 0, 0.96, 1.42, .60, 4.14, .14, "body", .09)
    box("Range crown sign blade", (0, 4.28, .08), (.86, .10, .045), "red", .004)
    box("Crown work beacon", (-.62, 4.12, .42), (.11, .16, .11), "warning", .02)
    box("Crown work beacon", (.62, 4.12, .42), (.11, .16, .11), "warning", .02)
    work_lamp(-.56, 1.72, -1.00)
    work_lamp(.56, 1.72, -1.00)
    work_lamp(.62, 3.20, -.30)
    work_lamp(-.62, 3.20, -.30)


def build(tier):
    collection = kit.begin(f"ShootingRange_T{tier}")
    range_floor()
    if tier <= 2:
        t1_open_lane()
        if tier >= 2:
            t2_lane_edge()
    else:
        t3_covered_stand()
        if tier >= 4:
            t4_function_wing()
        if tier >= 5:
            t5_lane_wall()
        if tier >= 6:
            t6_two_zone()
        if tier >= 7:
            t7_armored_screens()
        if tier >= 8:
            t8_ammo_house()
        if tier >= 9:
            t9_impound_block()
        if tier >= 10:
            t10_endgame_contour()
    for obj in collection.objects:
        if obj.type != "MESH":
            continue
        bm = bmesh.new()
        bm.from_mesh(obj.data)
        bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
        bm.to_mesh(obj.data)
        bm.free()
    return collection


def parse_args():
    parser = argparse.ArgumentParser()
    parser.add_argument("--tiers", nargs="+", type=int, default=[1, 10])
    parser.add_argument("--output", type=Path, default=REVISION / "anchors")
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    args = parser.parse_args(argv)
    if any(t < 1 or t > 10 for t in args.tiers):
        parser.error("tiers must be in 1..10")
    args.tiers = sorted(set(args.tiers))
    return args


def main():
    args = parse_args()
    out = args.output.resolve()
    out.mkdir(parents=True, exist_ok=True)
    report_path = out / ("manifest.json" if len(args.tiers) == 10 else "anchor-report.json")
    if report_path.exists():
        raise FileExistsError("Completed ShootingRange r001 output is immutable: " + str(out))

    native_spec = json.loads((HERE / "native-r001-spec.json").read_text(encoding="utf-8"))
    tier_spec = json.loads((HERE / "tier-spec-v1.json").read_text(encoding="utf-8"))
    active = ROOT / "Codebereich/Client/Assets/Resources/Apocalypse/Buildings"
    baseline = {p.name: sha(p) for p in sorted(active.glob("ShootingRange_t*.png*"))}

    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    kit.M.clear()
    shared.make_materials()
    shared.material("canvas", (.075, .065, .045), (.24, .205, .125), .88, 0, .20)
    shared.material("wood", (.070, .037, .018), (.30, .15, .055), .82, 0, .22)
    cfg = json.loads((LEGACY / "projection.json").read_text(encoding="utf-8"))
    scene = bpy.context.scene
    camera = make_camera(scene, cfg)
    shared.lighting(scene)

    collections = {tier: build(tier) for tier in args.tiers}
    bpy.context.view_layer.update()
    error = camera_error(scene, camera)
    dependencies = [Path(__file__), HERE / "native-r001-spec.json", HERE / "tier-spec-v1.json",
                    HQ_RENDERER, LEGACY / "kit.py", LEGACY / "rig.py", LEGACY / "render.py",
                    LEGACY / "projection.json"]
    report = {
        "schemaVersion": 1,
        "status": "native-shootingrange-candidate-not-installed",
        "runtimeInstalled": False,
        "artApproved": False,
        "renderedTiers": args.tiers,
        "contract": native_spec,
        "camera": cfg,
        "maxProjectionErrorPixels": error,
        "activeRuntimeBaseline": baseline,
        "dependencies": {str(p.relative_to(ROOT)): sha(p) for p in dependencies},
        "tiers": [],
    }
    for tier, collection in collections.items():
        for other, other_collection in collections.items():
            other_collection.hide_render = other_collection.hide_viewport = other != tier
        bpy.context.view_layer.update()
        b = bounds(collection)
        assert all(b["min"][axis] >= -1.501 and b["max"][axis] <= 1.501 for axis in (0, 2)), (tier, b)
        assert b["min"][1] >= -.001, (tier, b)
        assert b["max"][1] <= tier_spec["tiers"][tier-1]["heightWorld"] + .08, (tier, b)
        for obj in collection.objects:
            if obj.type != "MESH":
                continue
            for corner in obj.bound_box:
                q = world_to_camera_view(scene, camera, obj.matrix_world @ Vector(corner))
                assert .012 < q.x < .988 and .012 < q.y < .988, (tier, obj.name, tuple(q))
        png = out / f"ShootingRange_t{tier}_native.png"
        scene.render.filepath = str(png)
        bpy.ops.render.render(write_still=True)
        row = tier_spec["tiers"][tier-1]
        report["tiers"].append({"tier": tier, "phase": row["phase"],
                                "visibleChange": row["visibleChange"], "boundsUnity": b,
                                "objects": len(collection.objects), "image": png.name,
                                "imageSha256": sha(png)})
        print(f"SHOOTINGRANGE_R001_RENDERED T{tier}", flush=True)
    for tier, collection in collections.items():
        collection.hide_render = collection.hide_viewport = tier != args.tiers[0]
    blend = out / ("ShootingRange_progression_r001.blend" if len(args.tiers) == 10 else
                   "ShootingRange_anchors_r001.blend")
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))
    report["source"] = blend.name
    report["sourceSha256"] = sha(blend)
    report_path.write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
    print("SHOOTINGRANGE_R001_PASS " + json.dumps({"tiers": args.tiers,
          "maxProjectionErrorPixels": error}), flush=True)


if __name__ == "__main__":
    main()