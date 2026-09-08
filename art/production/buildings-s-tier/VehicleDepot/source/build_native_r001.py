"""Render native VehicleDepot composition anchors (T1, T10) and later tiers.

The family is a broad horizontal maintenance hall with one wide vehicle gate,
a growing crane installation and distinct service and storage tracts.  It must
never read as residential housing, HQ command center or a vertical tower.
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


def rolling_gate(name, x, z, w, h, y_base=.07, blades=5):
    """A wide vehicle-scale roll-gate opening with a braced steel door."""
    box(name + " recess", (x, y_base+h/2, z), (w+.16, h+.10, .11), "dark", .02)
    box(name + " door", (x, y_base+h/2, z-.058), (w, h, .04), "steel", .004)
    for i in range(blades):
        bx = (i - (blades-1)/2) * (w/(blades))
        box(name + " blade", (x+bx, y_base+h/2, z-.085), (.030, h-.06, .014), "repair", .002)
    cable(name + " gate rail", (x-w/2, y_base+.10, z-.07), (x+w/2, y_base+.10, z-.07),
          .020, "steel")


def vehicle_apron(x, z, name, width=1.00):
    """Short floor profiles in front of a vehicle gate (kept inside 3x3)."""
    box(name + " apron", (x, .13, -1.39), (width, .09, .22), "worn", .008)
    cable(name + " guide rail", (x-width*.44, .19, -1.44), (x+width*.44, .19, -1.44),
          .022, "repair")


def foundation():
    block("Shared 3x3 footprint datum", 0, 0, 2.94, 2.94, 0, .055, "foundation", .09)
    box("Workshop yard earth", (0, .072, -.45), (2.60, .026, 1.30), "worn", .012)
    for x in (-1.37, 1.37):
        for z in (-1.37, 1.37):
            kit.cyl("Foundation anchor", (x, .10, z), .040, .08, "steel", 12)


def t1_open_shelter():
    # Two post lines, one wide entry; the bay stays open on both flanks.
    for x in (-.62, .62):
        for z in (-1.10, -.25, .60):
            box("Salvaged shelter post", (x, .51, z), (.10, .88, .10), "wood", .012)
        cable("Shelter ridge beam", (x, .99, -1.12), (x, .99, .62), .030, "steel")
    for z in (-1.05, 0.55):
        cable("Shelter cross tie", (-.62, 1.00, z), (.62, 1.00, z), .024, "steel")
    kit.roof("Patched corrugated roof", 0, -.22, 1.58, 1.96, 1.00, .22, "repair", axis="x")
    # One wide gate opening: dark void, simple check posts, lintel.
    box("Gate opening void", (0, .54, -1.47), (1.26, .92, .05), "dark", .008)
    for x in (-.80, .80):
        block("Gate cheek post", x, -1.37, .18, .24, .07, 1.02, "steel", .04)
    block("Gate lintel", 0, -1.38, 1.68, .20, 1.06, .10, "armor", .05)
    vehicle_apron(0, -1.38, "T1 gate")
    # Right side: hand workbench with a tool wall.
    block("Open workbench", 1.04, -.10, .42, .36, .07, .50, "worn", .05)
    box("Hand tool wall", (1.22, .80, -.10), (.045, .70, .38), "steel", .006)
    for y in (.56, .74, .92):
        box("Tool wall shelf", (1.25, y, -.06), (.018, .022, .26), "repair", .002)
    for x in (.90, 1.16):
        kit.cyl("Work light", (x, 1.10, -.24), .022, .07, "light", 10)
    # Left side: spare-parts pile and an external power box.
    kit.crate(-.98, .40, .07, .22)
    kit.crate(-1.08, .66, .07, .24)
    kit.barrel(-.88, .78, .07, .13, .32, "repair")
    box("External power box", (.92, .36, .74), (.22, .50, .30), "repair", .012)
    cable("Power feed", (.59, .42, .62), (.92, .62, .68), .016, "dark")
    cable("Pulled tool cable", (.78, .46, .12), (.98, .30, -.08), .014, "dark")
    # Three unfinished stubs mark the future covered expansion.
    for x in (-1.15, 0, 1.15):
        box("Unfinished expansion stub", (x, .18, -1.28), (.06, .22, .06), "wood", .006)


def t2_gate_wall():
    box("Sliding gate wall", (0, .58, -1.45), (1.52, .96, .05), "armor", .008)
    for x in (-.66, -.33, 0, .33, .66):
        box("Gate wall blade", (x, .58, -1.48), (.028, .86, .018), "steel", .002)
    for x in (-.86, .86):
        block("Gate door cheek", x, -1.37, .20, .24, .07, 1.10, "armor", .045)
    vehicle_apron(0, -1.44, "T2 gate")
    # Low foundation frame plans the future covered core.
    for z, w, d, x in ((0, 2.36, .10, 0), (-1.30, 2.40, .10, 0), (1.32, 2.40, .10, 0)):
        box("Planned foundation rail", (x, .12, z), (w, .10, d), "body", .01)
    for x in (-1.22, 1.22):
        box("Planned foundation rail", (x, .12, -.05), (.10, .10, 2.72), "body", .01)
    # Protected power-and-tool niche attached to the right flank.
    block("Protected power niche", 1.02, .66, .42, .40, .07, .86, "armor", .06)
    box("Power niche tool hatch", (.96, .74, .44), (.040, .40, .22), "steel", .004)
    cable("Niche supply cable", (.78, .44, .52), (1.10, .62, .62), .016, "dark")


def t3_workshop_core():
    # The original gate stays; the closed core grows around it.
    block("Closed workshop core", 0, -.55, 2.20, 1.75, .07, 1.30, "body", .12)
    for x, z in ((-1.05, -1.30), (1.05, -1.30), (-1.05, .22), (1.05, .22)):
        block("Heavy corner pillar", x, z, .20, .20, .07, 1.48, "armor", .05)
    block("Workshop armored roof", 0, -.55, 2.32, 1.87, 1.40, .12, "armor", .12)
    box("Retained shell repair", (0, .82, -1.471), (.86, .30, .030), "repair", .005)
    for x in (-.35, .35):
        box("Repair plate seam", (x, .96, -1.486), (.018, .14, .020), "dark", .002)
    rolling_gate("T3 gate", 0, -1.40, 1.00, .88)
    vehicle_apron(0, -1.38, "T3 gate")
    front_window("West work window", -.52, .92, -1.425, .22, .26, True)
    front_window("East work window", .52, .92, -1.425, .22, .26, True)
    block("Ordered parts rack", -.88, -.48, .40, .30, .07, .86, "worn", .05)
    for y in (.24, .42, .60, .78):
        box("Parts rack shelf", (-.88, y, -.42), (.36, .025, .20), "repair", .002)


def front_window(name, x, y, z, width=.22, height=.22, warm=False):
    box(name + " frame", (x, y, z), (width+.07, height+.07, .055), "armor", .008)
    box(name + " glazing", (x, y, z-.035), (width, height, .018), "light" if warm else "glass", .003)


def t4_service_wing():
    # Right flank: the service and hand-tool workshop arrives first.
    block("Right service wing", 1.18, -.55, .56, 1.85, .07, 1.00, "body", .08)
    block("Service wing roof", 1.18, -.55, .64, 1.88, 1.07, .10, "armor", .07)
    for x in (1.00, 1.15, 1.31):
        box("Wall fan housing", (x, .74, -1.42), (.045, .30, .16), "dark", .004)
        for y in (.60, .70, .80):
            box("Fan blade", (x, y, -1.45), (.030, .035, .10), "steel", .002)
    box("Tool cabinet", (1.12, .72, -1.37), (.34, .70, .20), "repair", .010)
    box("Service door recess", (.90, .55, -1.36), (.38, .90, .10), "dark", .020)
    box("Service access door", (.90, .52, -1.42), (.28, .78, .035), "steel", .007)
    vehicle_apron(.98, -1.38, "T4 service")
    cable("Service wing trunk", (1.18, .52, .86), (1.18, .92, -.40), .020, "dark")


def t5_storage_wing():
    # Left flank: a distinct parts storage wing; intentionally different roofline.
    block("Left storage wing", -1.18, -.45, .56, 1.60, .07, .95, "worn", .08)
    block("Storage wing low roof", -1.18, -.45, .64, 1.72, 1.02, .10, "body", .06)
    for x in (-.90, -1.08, -1.26):
        box("Storage vent louver", (x, .72, -1.40), (.050, .34, .14), "dark", .004)
    box("Parts store door recess", (-1.20, .54, -.84), (.30, .82, .10), "dark", .020)
    box("Secured store door", (-1.20, .50, -.90), (.24, .68, .035), "armor", .007)
    box("Store identity stripe", (-1.42, .96, -1.28), (.050, .08, .44), "red", .003)
    cable("Storage transfer duct", (-1.18, .34, .95), (-1.18, .90, -.70), .018, "dark")


def t6_raised_hall():
    # A full raised hall level with crane rail becomes the new dominant form.
    block("Raised workshop hall", 0, -.55, 2.20, 1.75, 1.52, .72, "body", .14)
    block("Hall armored roof", 0, -.55, 2.30, 1.85, 2.26, .13, "armor", .14)
    for x in (-.80, 0, .80):
        box("Hall light mullion", (x, 1.82, -1.426), (.055, .24, .055), "armor", .007)
    box("Protected light band", (0, 1.92, -1.44), (1.90, .13, .030), "glass", .004)
    for x in (-.75, .75):
        for z in (-.90, -.25):
            box("Crane rail stanchion", (x, 2.36, z), (.07, .30, .07), "steel", .006)
    cable("Crane rail north", (-.95, 2.47, -.90), (.95, 2.47, -.90), .030, "steel")
    cable("Crane rail south", (-.95, 2.47, -.25), (.95, 2.47, -.25), .030, "steel")
    for x in (-.95, .95):
        box("Crane rail end stop", (x, 2.44, -.57), (.05, .12, .65), "repair", .004)
    box("Crane trolley", (0, 2.46, -.57), (.30, .10, .90), "armor", .008)
    cable("Trolley hook cable", (0, 2.44, .12), (0, 2.16, .12), .020, "dark")
    for x in (-.72, .72):
        block("Hall ventilation housing", x, -.55, .30, .55, 2.39, .11, "armor", .05)
        for y in (2.43, 2.47):
            box("Vent louver", (x, y, -.30), (.032, .045, .38), "steel", .002)


def t7_plated_tracts():
    block("Raised service tract", 1.18, -.55, .60, 1.90, .07, 1.85, "armor", .10)
    block("Service tract cap", 1.18, -.55, .56, 1.88, 1.92, .12, "body", .09)
    for y in (.50, 1.00, 1.50):
        box("Service armor belt", (1.18, y, -1.431), (.60, .06, .040), "steel", .005)
    for x in (.98, 1.38):
        block("Service pillar", x, -.70, .18, .32, .07, 1.60, "body", .04)
    block("Raised storage tract", -1.18, -.45, .60, 1.70, .07, 1.90, "armor", .10)
    block("Storage tract cap", -1.18, -.45, .56, 1.80, 1.97, .12, "body", .09)
    for x in (-1.39, -1.01):
        block("Storage pillar rest", x, -.38, .20, .44, .07, 1.66, "worn", .04)
    # Deep maintenance recesses keep both sides from reading as plain blocks.
    for x in (1.16, 1.30):
        box("Service recess", (x, .90, -.30), (.045, .70, .38), "dark", .004)
        cable("Recess drop cable", (x-.02, .34, -.26), (x-.02, 1.60, -.26), .016, "repair")
    box("Storage recess", (-1.18, .95, .30), (.050, .80, .42), "dark", .004)


def t8_second_gate_front():
    # A second heavy roll-gate bay on the camera-visible right hall front.
    box("Second gate recess", (1.12, .60, -1.45), (.70, 1.00, .06), "dark", .010)
    rolling_gate("T8 yard gate", 1.05, -1.40, .56, .82, .07, 4)
    block("Gate house", 1.12, -1.34, .72, .28, 1.10, .34, "armor", .07)
    vehicle_apron(1.05, -1.40, "T8 yard", .66)
    for x in (.90, 1.34):
        block("Yard cheek pillar", x, -1.36, .20, .26, .07, 1.46, "body", .05)
    for y in (.60, .90, 1.20):
        box("Yard gate blade", (1.12, y, -1.47), (.60, .055, .030), "steel", .004)
    cable("Second gate transfer", (1.12, .30, .78), (1.12, 1.32, -.50), .020, "dark")


def t9_recovery_crane():
    # Compact lifting recovery-crane stand with visible jib above the rail.
    block("Crane support stand", 0, -.42, .72, .62, 1.40, 1.75, "steel", .07)
    block("Crane stand top", 0, -.42, .82, .72, 3.15, .20, "armor", .08)
    cable("Recovery boom", (0, 3.22, -.32), (0, 3.70, -1.28), .045, "steel")
    cable("Boom tie", (0, 2.90, -.35), (0, 3.18, -1.05), .026, "repair")
    box("Boom lifting head", (0, 3.72, -1.30), (.16, .18, .16), "repair", .008)
    cable("Boom lift cable", (0, 3.62, -1.31), (0, 2.90, -1.31), .018, "dark")
    box("Workshop hook", (0, 2.86, -1.31), (.05, .14, .05), "steel", .004)
    for sign in (-1, 1):
        box("Crane gantry frame", (sign * .60, 3.32, -1.32), (.05, .80, .05), "steel", .005)
    # Partial outer armor already connects the two raised tracts.
    for sign in (-1, 1):
        block("Partial outer mantle", sign*1.36, -.45, .26, 1.90, .07, 3.30, "armor", .06)


def t10_legendary_complex():
    block("Heavy armored base", 0, -.35, 2.78, 2.08, .07, .58, "armor", .12)
    for x in (-1.36, 1.36):
        block("Deep endgame mantle", x, -.35, .28, 1.72, .65, 2.80, "body", .07)
        box("Mantle armor belt", (x, 1.10, -1.428), (.26, .10, .045), "steel", .005)
    # Both gate fronts are now heavy and permanent.
    rolling_gate("T10 main gate", 0, -1.40, 1.00, 1.00)
    vehicle_apron(0, -1.38, "T10 main")
    rolling_gate("T10 yard gate", 1.05, -1.40, .56, .92, .07, 4)
    block("Yard gate house", 1.12, -1.34, .72, .28, 1.24, .38, "armor", .07)
    vehicle_apron(1.05, -1.38, "T10 yard", .66)
    for x, z in ((-1.05, -1.20), (1.05, -1.20), (-1.05, .22), (1.05, .22)):
        block("Endgame corner pillar", x, z, .22, .22, .07, 1.72, "body", .05)
    # Secured workshop and storage tracts keep their distinct function.
    box("Workshop access stripe", (1.18, 1.88, -1.395), (.30, .30, .045), "warning", .004)
    box("Store lock hatch", (-1.18, 1.62, -1.30), (.42, .52, .050), "dark", .005)
    for x in (-.55, 0, .55):
        box("Endgame light mullion", (x, 2.02, -1.435), (.055, .30, .055), "armor", .007)
    # The final recovery crane and integrated maintenance crown.
    block("Endgame recovery crane", 0, -.42, .82, .66, 1.30, 2.45, "steel", .08)
    block("Crane crown stand", 0, -.42, .92, .76, 3.75, .30, "armor", .09)
    cable("Endgame recovery boom", (0, 3.92, -.30), (0, 4.42, -1.32), .050, "steel")
    cable("Endgame boom tie", (0, 3.62, -.32), (0, 3.95, -1.08), .030, "repair")
    box("Endgame lifting head", (0, 4.44, -1.34), (.18, .20, .18), "repair", .009)
    cable("Endgame lift cable", (0, 4.34, -1.35), (0, 3.40, -1.35), .020, "dark")
    box("Endgame recovery hook", (0, 3.36, -1.35), (.06, .18, .06), "steel", .005)
    for sign in (-1, 1):
        cable("Crown cheek extension", (sign*.84, 3.56, -.30), (sign*.95, 4.15, -.30), .028, "steel")
    block("Maintenance crown", 0, .30, 1.22, .86, 3.55, .72, "armor", .10)
    block("Crown roof", 0, .30, 1.34, .98, 4.27, .12, "body", .09)
    box("Vehicle identity blade", (0, 4.33, .05), (.86, .09, .045), "red", .004)
    for x in (-.62, .62):
        box("Workshop beacon", (x, 4.18, .46), (.10, .16, .10), "warning", .02)


def build(tier):
    collection = kit.begin(f"VehicleDepot_T{tier}")
    foundation()
    if tier <= 2:
        t1_open_shelter()
        if tier >= 2:
            t2_gate_wall()
    else:
        t3_workshop_core()
        if tier >= 4:
            t4_service_wing()
        if tier >= 5:
            t5_storage_wing()
        if tier >= 6:
            t6_raised_hall()
        if tier >= 7:
            t7_plated_tracts()
        if tier >= 8:
            t8_second_gate_front()
        if tier >= 9:
            t9_recovery_crane()
        if tier >= 10:
            t10_legendary_complex()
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
        raise FileExistsError("Completed VehicleDepot r001 output is immutable: " + str(out))

    native_spec = json.loads((HERE / "native-r001-spec.json").read_text(encoding="utf-8"))
    tier_spec = json.loads((HERE / "tier-spec-v1.json").read_text(encoding="utf-8"))
    active = ROOT / "Codebereich/Client/Assets/Resources/Apocalypse/Buildings"
    baseline = {p.name: sha(p) for p in sorted(active.glob("VehicleDepot_t*.png*"))}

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
        "status": "native-vehicledepot-candidate-not-installed",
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
        png = out / f"VehicleDepot_t{tier}_native.png"
        scene.render.filepath = str(png)
        bpy.ops.render.render(write_still=True)
        row = tier_spec["tiers"][tier-1]
        report["tiers"].append({"tier": tier, "phase": row["phase"],
                                "visibleChange": row["visibleChange"], "boundsUnity": b,
                                "objects": len(collection.objects), "image": png.name,
                                "imageSha256": sha(png)})
        print(f"VEHICLEDEPOT_R001_RENDERED T{tier}", flush=True)
    for tier, collection in collections.items():
        collection.hide_render = collection.hide_viewport = tier != args.tiers[0]
    blend = out / ("VehicleDepot_progression_r001.blend" if len(args.tiers) == 10 else
                   "VehicleDepot_anchors_r001.blend")
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))
    report["source"] = blend.name
    report["sourceSha256"] = sha(blend)
    report_path.write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
    print("VEHICLEDEPOT_R001_PASS " + json.dumps({"tiers": args.tiers,
          "maxProjectionErrorPixels": error}), flush=True)


if __name__ == "__main__":
    main()