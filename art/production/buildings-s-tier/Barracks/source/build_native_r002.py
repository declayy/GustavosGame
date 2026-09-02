"""Render native Barracks composition anchors and progression candidates."""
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
REVISION = HERE.parent / "revisions/r002"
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


def front_window(name, x, y, z, width=.25, height=.22, warm=False):
    box(name+" frame", (x, y, z), (width+.075, height+.075, .055), "armor", .008)
    box(name+" glazing", (x, y, z-.035), (width, height, .018), "light" if warm else "glass", .003)
    box(name+" mullion", (x, y, z-.051), (.025, height, .012), "steel", .002)


def side_window(name, x, y, z, width=.25, height=.22, warm=False):
    box(name+" frame", (x, y, z), (.055, height+.075, width+.075), "armor", .008)
    box(name+" glazing", (x+.035, y, z), (.018, height, width),
        "light" if warm else "glass", .003)
    box(name+" mullion", (x+.051, y, z), (.012, height, .025), "steel", .002)


def human_door(x, z, armor=False):
    box("Human entrance recess", (x, .55, z), (.56, .96, .10), "dark", .025)
    box("Human double door", (x, .53, z-.065), (.47, .86, .035), "armor" if armor else "repair", .008)
    box("Door split", (x, .53, z-.086), (.018, .82, .012), "dark", .001)
    for i in range(2):
        box("Entrance tread", (x, .025+i*.035, z-.20-i*.11), (.70, .05+i*.07, .20), "body", .006)
    box("Entrance lamp", (x+.37, .75, z-.09), (.06, .10, .035), "light", .005)


def foundation():
    block("Shared 3x3 footprint datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    box("Muster ground", (0, .065, -.67), (2.58, .025, 1.20), "worn", .012)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)


def early_shelter(tier):
    block("Salvaged bunk shelter", -.16, .43, 1.82, .92, .07, .68, "worn", .08)
    kit.roof("Patched corrugated roof", -.16, .43, 1.98, 1.08, .75, .22, "repair", axis="x")
    human_door(-.52, -.055, False)
    for x in (-.10, .38):
        front_window("Bunk slit", x, .49, -.052, .22, .18, True)
    block("Canvas entry awning", .58, -.25, .72, .70, .69, .08, "canvas", .04)
    for x in (.30, .86):
        box("Awning post", (x, .38, -.52), (.035, .61, .035), "wood", .004)
    for x in (-.72, -.50):
        box("Exterior weapon rack", (x, .32, -.78), (.16, .46, .08), "wood", .005)
        cable("Weapon rack rifle", (x-.04, .14, -.83), (x+.04, .52, -.83), .012, "steel")
    kit.cyl("Water drum", (1.02, .25, .40), .14, .36, "repair", 16)
    kit.cyl("Improvised stove pipe", (-.74, 1.07, .52), .034, .40, "steel", 12)
    for x in (-1.05, 0, 1.05):
        box("Unfinished expansion post", (x, .28, -1.08), (.06, .42, .06), "wood", .006)
    if tier >= 2:
        block("Protected locker vestibule", -.55, -.16, .78, .58, .07, .78, "armor", .07)
        human_door(-.55, -.485, True)
        for x in (-1.15, 1.15):
            box("Controlled muster boundary", (x, .18, -.96), (.08, .24, .78), "steel", .008)
        cable("Low boundary rail", (-1.15, .28, -1.30), (1.15, .28, -1.30), .020, "steel")


def permanent_core():
    block("Permanent dormitory core", 0, .42, 2.34, 1.08, .07, 1.15, "body", .12)
    block("Dormitory armored roof", 0, .42, 2.48, 1.20, 1.22, .14, "armor", .12)
    human_door(-.48, -.145, True)
    for x in (-.92, -.18, .56, .94):
        front_window("Repeated bunk window", x, .66, -.138, .20, .28, x in (-.92, .56))
    block("Wash and sanitation block", 1.23, .60, .42, .72, .07, .88, "worn", .06)
    block("Wash block roof", 1.23, .60, .48, .78, .95, .10, "repair", .06)
    for x in (-1.10, -.68, -.26, .16, .58):
        box("Covered muster post", (x, .52, -.45), (.045, .80, .045), "steel", .006)
    block("Covered muster edge", -.26, -.42, 1.84, .50, .93, .08, "armor", .05)
    box("Retained salvage repair", (-.92, .46, -.163), (.30, .34, .030), "repair", .004)


def drill_hall():
    block("Right drill hall", .90, -.50, 1.03, 1.40, .07, 1.43, "body", .10)
    block("Drill hall roof", .90, -.50, 1.13, 1.50, 1.50, .12, "armor", .10)
    box("Drill service doors", (1.02, .59, -1.215), (.58, .92, .045), "steel", .010)
    box("Training equipment cage", (.45, .44, -1.20), (.30, .62, .06), "dark", .006)
    for y in (.34, .58, .82):
        box("Equipment cage rail", (.45, y, -1.235), (.27, .025, .025), "repair", .003)
    cable("Protected training gantry", (.42, 1.32, -1.10), (1.30, 1.32, -1.10), .030, "steel")
    for x in (.48, 1.24):
        cable("Training gantry support", (x, .10, -1.10), (x, 1.32, -1.10), .022, "steel")


def armory_wing():
    block("Left readiness armory", -.91, -.54, .96, 1.36, .07, 1.23, "armor", .10)
    block("Armory layered roof", -.91, -.54, 1.05, 1.45, 1.30, .12, "body", .09)
    box("Armory blast door", (-.84, .57, -1.235), (.48, .84, .055), "steel", .010)
    box("Weapon issue hatch", (-1.29, .70, -.78), (.045, .34, .36), "dark", .005)
    for y in (.58, .70, .82):
        box("Armory vent blade", (-1.315, y, -.30), (.025, .035, .35), "repair", .003)
    box("Readiness identity stripe", (-.91, 1.27, -1.24), (.66, .08, .040), "red", .005)


def company_floor():
    block("Central personnel and duty floor", 0, .40, 1.62, .94, 1.36, .67, "body", .11)
    block("Personnel floor roof", 0, .40, 1.76, 1.08, 2.03, .14, "armor", .11)
    for x in (-.55, 0, .55):
        front_window("Duty and mess window", x, 1.68, -.085, .27, .22, True)
    box("Company roll-call stripe", (0, 2.00, -.103), (1.18, .065, .035), "red", .004)
    for x in (-.48, .48):
        kit.cyl("Protected roof ventilator", (x, 2.28, .56), .11, .18, "steel", 16)


def fortification():
    for x in (-1.19, 1.19):
        block("Armored stair and guard core", x, -.62, .52, 1.16, .07, 1.87, "armor", .08)
        block("Guard core cap", x, -.62, .59, 1.24, 1.94, .12, "body", .08)
        front_window("Guard observation slit", x, 1.46, -1.214, .24, .14, False)
        box("Guard core personnel marking", (x, 1.08, -1.24), (.28, .07, .035), "red", .004)
    for x in (-1.36, 1.36):
        block("Segmented blast revetment", x, .57, .22, 1.48, .07, 1.42, "body", .045)
    box("Protected utility housing", (1.15, .45, 1.20), (.54, .68, .38), "repair", .06)
    cable("Protected inter-wing walkway", (-1.16, 1.52, -.28), (1.16, 1.52, -.28), .035, "steel")


def upper_dormitory_bar():
    block("Broad upper dormitory bar", 0, .45, 2.54, .94, 2.10, .54, "body", .12)
    block("Upper dormitory armored roof", 0, .45, 2.67, 1.07, 2.64, .13, "armor", .12)
    for x in (-.94, -.47, 0, .47, .94):
        front_window("Upper bunk bay", x, 2.34, -.035, .22, .19, x in (-.94, 0, .94))
    box("Upper dormitory identity band", (0, 2.61, -.065), (1.72, .06, .04), "red", .004)
    for x in (-1.10, 1.10):
        cable("Protected bridge link", (x, 1.84, -.12), (x, 2.20, -.12), .030, "steel")


def watch_gallery():
    block("Compact roll-call command room", 0, .46, 1.26, .70, 2.77, .34, "armor", .10)
    block("Roll-call room roof", 0, .46, 1.39, .82, 3.11, .10, "body", .09)
    front_window("Roll-call observation band", 0, 2.94, .098, .84, .16, False)
    cable("Front armored watch gallery", (-1.20, 2.22, -1.18), (1.20, 2.22, -1.18), .035, "steel")
    for x in (-1.20, -.60, 0, .60, 1.20):
        box("Watch gallery upright", (x, 2.00, -1.18), (.045, .42, .045), "steel", .005)
    for x in (-1.02, 1.02):
        box("Roof sentry post", (x, 2.98, .36), (.30, .44, .30), "armor", .06)
        front_window("Sentry slit", x, 3.02, .195, .15, .10, False)


def legendary_garrison():
    # Broad, defensive additions rather than an HQ-like central tower.
    for x in (-.88, .88):
        block("Legendary entrance bastion", x, -.73, .64, 1.22, .07, 2.14, "armor", .10)
        block("Entrance bastion cap", x, -.73, .72, 1.31, 2.21, .13, "body", .10)
        for y in (.52, .98, 1.44, 1.90):
            box("Bastion armor belt", (x, y, -1.358), (.60, .10, .050), "steel", .006)
    block("Final spanning garrison hall", 0, .40, 2.38, .78, 2.65, .48, "body", .11)
    block("Final garrison roof", 0, .40, 2.52, .92, 3.13, .12, "armor", .11)
    for x in (-.82, -.41, 0, .41, .82):
        front_window("Final roll-call bay", x, 2.88, -.015, .23, .17, x in (-.82, 0, .82))
    for x in (-1.22, -.61, 0, .61, 1.22):
        box("Complete roof defense upright", (x, 3.00, -.06), (.045, .40, .045), "steel", .005)
    cable("Complete roof defense walk", (-1.25, 3.19, -.06), (1.25, 3.19, -.06), .030, "steel")
    for x in (-.68, .68):
        kit.cyl("Garrison watch beacon", (x, 3.29, .40), .035, .08, "light", 12)
    box("Legendary personnel standard", (0, 3.17, -.08), (.92, .08, .045), "red", .005)
    for z, warm in ((-.42, True), (.10, False), (.62, True)):
        side_window("Visible side bunk bay", 1.438, .82, z, .24, .24, warm)
        box("Side bay armor sill", (1.455, .60, z), (.035, .055, .34), "steel", .004)
    for y in (.40, 1.02, 1.64):
        box("Visible side armor course", (1.456, y, .34), (.035, .07, 1.18), "armor", .004)


def build(tier):
    collection = kit.begin(f"Barracks_T{tier}")
    foundation()
    if tier <= 2:
        early_shelter(tier)
    else:
        permanent_core()
        if tier >= 4:
            drill_hall()
        if tier >= 5:
            armory_wing()
        if tier >= 6:
            company_floor()
        if tier >= 7:
            fortification()
        if tier >= 8:
            upper_dormitory_bar()
        if tier >= 9:
            watch_gallery()
        if tier >= 10:
            legendary_garrison()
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
        raise FileExistsError("Completed Barracks r002 output is immutable: " + str(out))

    native_spec = json.loads((HERE / "native-r002-spec.json").read_text(encoding="utf-8"))
    tier_spec = json.loads((HERE / "tier-spec-r001.json").read_text(encoding="utf-8"))
    active = ROOT / "Codebereich/Client/Assets/Resources/Apocalypse/Buildings"
    baseline = {p.name: sha(p) for p in sorted(active.glob("Barracks_t*.png*"))}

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
    dependencies = [Path(__file__), HERE / "native-r002-spec.json", HERE / "tier-spec-r001.json",
                    HQ_RENDERER, LEGACY / "kit.py", LEGACY / "rig.py", LEGACY / "render.py",
                    LEGACY / "projection.json"]
    report = {
        "schemaVersion": 1,
        "status": "native-barracks-candidate-not-installed",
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
        png = out / f"Barracks_t{tier}_native.png"
        scene.render.filepath = str(png)
        bpy.ops.render.render(write_still=True)
        row = tier_spec["tiers"][tier-1]
        report["tiers"].append({"tier": tier, "phase": row["phase"],
                                "visibleChange": row["visibleChange"], "boundsUnity": b,
                                "objects": len(collection.objects), "image": png.name,
                                "imageSha256": sha(png)})
        print(f"BARRACKS_R002_RENDERED T{tier}", flush=True)
    for tier, collection in collections.items():
        collection.hide_render = collection.hide_viewport = tier != args.tiers[0]
    blend = out / ("Barracks_progression_r002.blend" if len(args.tiers) == 10 else
                   "Barracks_anchors_r002.blend")
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))
    report["source"] = blend.name
    report["sourceSha256"] = sha(blend)
    report_path.write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
    print("BARRACKS_R002_PASS " + json.dumps({"tiers": args.tiers,
          "maxProjectionErrorPixels": error}), flush=True)


if __name__ == "__main__":
    main()
