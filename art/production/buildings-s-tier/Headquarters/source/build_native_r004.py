"""Render native HQ runtime candidates from the approved r002 progression.

The output is deliberately isolated from Unity's active Resources folder.  It
uses the mathematically verified shared camera without per-tier fitting.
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
R002_SOURCE = HERE / "build_progression_r002.py"
REVISION = HERE.parent / "revisions/r004"
sys.path.insert(0, str(LEGACY))

import bpy
import bmesh
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view
import kit
from rig import make_camera
from render import camera_error, bounds

module_spec = importlib.util.spec_from_file_location("hq_r002", R002_SOURCE)
r002 = importlib.util.module_from_spec(module_spec)
module_spec.loader.exec_module(r002)


def sha(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def material(name, dark, light, roughness, metallic=0.0, bump=.12, emission=0.0):
    """World-space two-scale weathering that remains coherent across tiers."""
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    bsdf = nodes.get("Principled BSDF")
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if emission:
        bsdf.inputs["Emission Color"].default_value = (*light, 1)
        bsdf.inputs["Emission Strength"].default_value = emission

    texcoord = nodes.new("ShaderNodeTexCoord")
    broad = nodes.new("ShaderNodeTexNoise")
    broad.inputs["Scale"].default_value = 2.6
    broad.inputs["Detail"].default_value = 3.2
    broad.inputs["Roughness"].default_value = .72
    fine = nodes.new("ShaderNodeTexNoise")
    fine.inputs["Scale"].default_value = 24.0
    fine.inputs["Detail"].default_value = 2.0
    fine.inputs["Roughness"].default_value = .64
    links.new(texcoord.outputs["Generated"], broad.inputs["Vector"])
    links.new(texcoord.outputs["Generated"], fine.inputs["Vector"])

    ramp = nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].position = .22
    ramp.color_ramp.elements[0].color = (*dark, 1)
    ramp.color_ramp.elements[1].position = .78
    ramp.color_ramp.elements[1].color = (*light, 1)
    links.new(broad.outputs["Fac"], ramp.inputs["Fac"])
    links.new(ramp.outputs["Color"], bsdf.inputs["Base Color"])
    if bump:
        bump_node = nodes.new("ShaderNodeBump")
        bump_node.inputs["Strength"].default_value = bump
        bump_node.inputs["Distance"].default_value = .018
        links.new(fine.outputs["Fac"], bump_node.inputs["Height"])
        links.new(bump_node.outputs["Normal"], bsdf.inputs["Normal"])
    kit.M[name] = mat
    return mat


def make_materials():
    # Dark mid-values preserve the apocalyptic character without collapsing
    # silhouettes into black at the 1024px source resolution.
    material("body", (.105, .12, .115), (.285, .30, .275), .82, bump=.20)
    material("worn", (.072, .078, .068), (.215, .22, .185), .88, bump=.25)
    material("armor", (.025, .038, .043), (.125, .155, .16), .57, .56, .11)
    material("repair", (.10, .050, .024), (.37, .175, .070), .70, .42, .22)
    material("steel", (.055, .068, .069), (.24, .27, .26), .48, .72, .08)
    material("dark", (.008, .012, .014), (.035, .050, .052), .64, .20, .05)
    material("glass", (.018, .080, .095), (.10, .31, .35), .23, .30, .025, .16)
    material("light", (.32, .10, .016), (1.0, .38, .055), .28, .18, 0, 4.2)
    material("red", (.105, .008, .006), (.42, .036, .018), .64, .45, .10)
    material("foundation", (.025, .032, .032), (.105, .115, .105), .94, 0, .26)
    material("warning", (.22, .085, .006), (.72, .27, .025), .58, .42, .06)


def box(name, pos, size, mat="armor", bevel=.012):
    return kit.box(name, pos, size, mat, bevel)


def cable(name, a, b, radius=.018, mat="dark"):
    return kit.beam(name, a, b, radius, mat)


def front_bolts(prefix, xs, y, z, radius=.018):
    # Cylinders are rotated so their cap faces the camera-visible front wall.
    for i, x in enumerate(xs):
        bolt = kit.cyl(f"{prefix} bolt {i+1}", (x, y, z), radius, .026, "steel", 10)
        bolt.rotation_euler[0] = math.radians(90)


def sloped_pylon(name, lower_x, upper_x, z, lower_w=.42, upper_w=.28,
                 lower_d=.52, upper_d=.34, top=4.70, mat="body"):
    """A massive inward-raking eight-sided support in Unity coordinates."""
    verts = []
    for x, y, w, d in ((lower_x, .07, lower_w, lower_d),
                       (upper_x, top, upper_w, upper_d)):
        verts.extend([
            (x-w/2, y, z-d/2), (x+w/2, y, z-d/2),
            (x+w/2, y, z+d/2), (x-w/2, y, z+d/2),
        ])
    faces = [(3, 2, 1, 0), (4, 5, 6, 7),
             (0, 1, 5, 4), (1, 2, 6, 5),
             (2, 3, 7, 6), (3, 0, 4, 7)]
    return kit.mesh(name, verts, faces, mat, .035)


def common_detail(tier):
    # Entrance remains a persistent human-scale reference at every tier.
    z = -.99 if tier <= 2 else -1.625
    box("Door lintel wear strip", (0, .985 if tier <= 2 else 1.105, z),
        (.81, .035, .030), "repair", .004)
    box("Door hazard plate", (0, .31, z-.018), (.18, .25, .015), "warning", .002)
    front_bolts("Door", (-.35, .35), .76, z-.035, .015)
    for x in (-1.80, 1.80):
        box("Foundation anchor", (x, .085, -1.80), (.12, .09, .12), "steel", .018)
        box("Foundation anchor", (x, .085, 1.80), (.12, .09, .12), "steel", .018)


def beginner_detail(tier):
    box("Riveted front repair plate", (-.55, .54, -.652), (.48, .38, .025), "repair", .005)
    front_bolts("Repair", (-.73, -.37), .66, -.67, .014)
    cable("Exposed radio cable", (.24, 1.42, .30), (.72, .76, .50), .014, "dark")
    cable("Exposed power cable", (.72, .76, .50), (.89, .33, .29), .017, "dark")
    box("Handmade vent", (.85, .57, -.18), (.035, .32, .30), "dark", .004)
    for yy in (.48, .56, .64):
        box("Handmade vent blade", (.875, yy, -.18), (.018, .025, .23), "steel", .002)
    if tier >= 2:
        for x, z in ((-1.23, -1.18), (1.23, -1.18), (-1.23, 1.25), (1.23, 1.25)):
            kit.cyl("Permanent foundation fastener", (x, .14, z), .035, .05, "steel", 12)
        box("Airlock outer brace", (0, .68, -1.105), (1.05, .10, .055), "armor", .01)


def permanent_detail(tier):
    # Large panel breaks and rain channels stop the core reading as a plain box.
    for x in (-.88, 0, .88):
        box("Core vertical armor seam", (x, .74, -1.123), (.026, 1.10, .027), "dark", .003)
    box("Core rain channel", (0, 1.27, -1.137), (2.48, .035, .025), "steel", .004)
    for x in (-1.37, 1.37):
        box("Buttress identity inset", (x, .78, -1.08), (.16, .66, .025), "red", .004)
        front_bolts("Buttress", (x,), 1.18, -1.10, .017)
    cable("Protected data conduit", (-1.05, .31, -1.15), (-1.05, 1.16, -1.15), .018, "steel")
    if tier >= 4:
        # Service wing exhaust stack and access markings.
        for z in (-.52, .02, .56):
            box("Service intake hood", (1.90, .76, z), (.07, .08, .38), "armor", .010)
        kit.cyl("Generator exhaust", (1.63, 1.39 if tier < 7 else 2.79, .77), .055, .34,
                "steel", 14)
        box("Service access stripe", (1.872, .33, -.50), (.026, .42, .08), "warning", .003)
    if tier >= 5:
        # The r004 landmark sits on the camera-visible front half of the wing.
        # It is deliberately taller than the r003 dish so T5 can be identified
        # at gameplay size, while remaining far below the later command crown.
        wing_top = 1.43 if tier < 7 else 2.72
        mast_x, mast_z = -1.49, -.43
        kit.cyl("Communications array base", (mast_x, wing_top+.055, mast_z),
                .16, .11, "armor", 18)
        cable("Visible communications mast", (mast_x, wing_top+.10, mast_z),
              (mast_x, wing_top+.68, mast_z), .022, "steel")
        cable("Communications crossbar", (mast_x-.26, wing_top+.55, mast_z),
              (mast_x+.26, wing_top+.55, mast_z), .018, "steel")
        for offset, height in ((-.22, .18), (0, .29), (.22, .15)):
            cable("Communications receiver", (mast_x+offset, wing_top+.54, mast_z),
                  (mast_x+offset, wing_top+.54+height, mast_z), .012, "steel")
        dish = kit.cone("Directional comms dish", (mast_x, wing_top+.36, mast_z-.08),
                        .235, .095, "repair", 24, .055)
        dish.rotation_euler[1] = math.radians(-58)
        cable("Comms trunk", (mast_x, wing_top+.12, mast_z), (-1.16, .47, -.43), .018, "dark")
        box("Comms wing frequency marker", (-1.872, .63, -.20), (.025, .50, .12), "red", .003)
    if tier >= 6:
        for x in (-.82, 0, .82):
            box("Operations armored mullion", (x, 1.82, -.745), (.055, .29, .055), "armor", .007)
        for x in (-.64, .64):
            kit.cyl("Operations roof turbine", (x, 2.42, .69), .13, .13, "steel", 16)
            kit.cyl("Operations turbine cap", (x, 2.50, .69), .16, .05, "armor", 16)
        box("Operations command stripe", (0, 2.14, -.82), (1.34, .065, .035), "red", .005)
    if tier >= 7:
        for x in (-1.51, 1.51):
            for z in (-.88, 0, .88):
                box("Bastion vertical rib", (x, 1.39, z), (.82, 1.73, .045), "steel", .007)
            box("Bastion lower armor belt", (x, .62, -.91), (.84, .18, .045), "armor", .008)
        for y in (.76, 1.13, 1.50):
            box("Service bastion heat blade", (1.923, y, .15), (.025, .055, .74), "steel", .003)
    if tier >= 8:
        for x in (-1.38, -.69, 0, .69, 1.38):
            box("Bridge armored mullion", (x, 3.02, -.535), (.06, .28, .055), "armor", .007)
        for x in (-1.05, 1.05):
            cable("Bridge diagonal transfer", (x-.16, 2.46, -.50), (x+.16, 2.79, -.50), .030, "steel")
        box("Bridge command light rail", (0, 3.27, -.55), (2.12, .045, .045), "light", .005)
    if tier >= 9:
        for x in (-.64, 0, .64):
            box("Situation room mullion", (x, 3.77, -.30), (.050, .35, .050), "armor", .006)
        for x in (-1.73, 1.73):
            for y in (2.80, 3.16):
                box("Outer mantle lamination", (x, y, -.72), (.30, .12, .045), "steel", .005)
        box("Strategic tier marker", (0, 4.10, -.38), (.86, .06, .035), "red", .004)
    if tier >= 10:
        # The legendary level receives two ground-to-crown raking pylons. They
        # turn the stacked command block into a fortified silhouette and are
        # unique to T10.
        for sign in (-1, 1):
            sloped_pylon("Legendary raking super-pylon", sign*1.73, sign*1.24,
                         -.70, top=4.73, mat="armor")
            for y, scale in ((.62, 1.0), (1.46, .90), (2.31, .78), (3.15, .66), (4.02, .54)):
                x = sign * (1.73 + (1.24-1.73) * ((y-.07)/(4.73-.07)))
                box("Super-pylon laminated armor", (x, y, -.975),
                    (.44*scale, .13, .055), "steel", .007)
            box("Super-pylon lower service hatch", (sign*1.72, .48, -.982),
                (.24, .48, .045), "dark", .005)
            front_bolts("Super-pylon", (sign*1.66, sign*1.78), .70, -.999, .016)
        for x in (-1.15, 1.15):
            for y in (3.82, 4.20, 4.58):
                box("Crown armor rib", (x, y, -.445), (.47, .105, .055), "steel", .006)
            cable("Crown tension member", (x, 3.55, -.40), (x*.80, 4.74, -.40), .035, "armor")
        for x in (-.55, 0, .55):
            box("Final heart mullion", (x, 4.31, -.235), (.055, .40, .055), "armor", .007)
        kit.cyl("Secondary command mast", (.38, 5.02, .58), .018, .43, "steel", 12)
        cable("Crown antenna brace", (-.38, 4.89, .74), (.38, 4.85, .58), .020, "repair")
        box("Legendary identity blade", (0, 4.78, -.30), (1.14, .075, .05), "red", .007)
        for x in (-.24, 0, .24):
            kit.cyl("Crown antenna array", (x, 5.15+abs(x)*.22, .34),
                    .012 if x else .020, .46 if x else .64, "steel", 10)
            kit.cyl("Crown signal lamp", (x, 5.41+abs(x)*.22, .34),
                    .025, .035, "light", 10)
        box("Final entrance armored brow", (0, 1.30, -1.63),
            (1.42, .18, .20), "armor", .025)


def decorate(tier):
    common_detail(tier)
    if tier <= 2:
        beginner_detail(tier)
    else:
        permanent_detail(tier)


def recalc(collection):
    for obj in collection.objects:
        if obj.type != "MESH":
            continue
        bm = bmesh.new()
        bm.from_mesh(obj.data)
        bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
        bm.to_mesh(obj.data)
        bm.free()


def lighting(scene):
    world = bpy.data.worlds.new("Cold ash sky")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs["Color"].default_value = (.075, .095, .105, 1)
    world.node_tree.nodes["Background"].inputs["Strength"].default_value = .34
    scene.world = world
    lights = [
        ("Cold overcast key", (-5, -7, 10), 1180, (.70, .82, .94), 6.5),
        ("Dirty warm bounce", (5, -3, 4), 710, (1.0, .54, .25), 5.0),
        ("Steel rim", (1, 6, 7), 1050, (.37, .58, .78), 4.0),
    ]
    for name, loc, energy, color, size in lights:
        data = bpy.data.lights.new(name, "AREA")
        data.energy = energy
        data.color = color
        data.shape = "DISK"
        data.size = size
        obj = bpy.data.objects.new(name, data)
        scene.collection.objects.link(obj)
        obj.location = loc
        obj.rotation_euler = (-obj.location).to_track_quat("-Z", "Y").to_euler()

    scene.render.engine = "BLENDER_EEVEE_NEXT"
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA"
    scene.render.film_transparent = True
    scene.render.resolution_percentage = 100
    scene.render.use_file_extension = True
    scene.render.use_freestyle = True
    scene.render.image_settings.color_depth = "8"
    scene.view_settings.view_transform = "AgX"
    scene.view_settings.look = "AgX - Medium High Contrast"
    scene.view_settings.exposure = .20
    scene.view_layers[0].freestyle_settings.linesets[0].linestyle.color = (.008, .013, .015)
    scene.view_layers[0].freestyle_settings.linesets[0].linestyle.thickness = .72
    scene.render.image_settings.color_mode = "RGBA"


def parse_args():
    parser = argparse.ArgumentParser()
    parser.add_argument("--tiers", nargs="+", type=int, default=list(range(1, 11)))
    parser.add_argument("--output", type=Path, default=REVISION / "native")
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
    complete_manifest = out / "manifest.json"
    if complete_manifest.exists():
        raise FileExistsError("Completed r004 output is immutable: " + str(out))

    spec = json.loads((HERE / "native-r004-spec.json").read_text(encoding="utf-8"))
    progression = json.loads((HERE / "tier-spec-r002.json").read_text(encoding="utf-8"))
    active = ROOT / "Codebereich/Client/Assets/Resources/Apocalypse/Buildings"
    active_baseline = {p.name: sha(p) for p in sorted(active.glob("Headquarters_t*.png*"))}

    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    kit.M.clear()
    make_materials()
    cfg = json.loads((LEGACY / "projection.json").read_text(encoding="utf-8"))
    scene = bpy.context.scene
    camera = make_camera(scene, cfg)
    lighting(scene)

    collections = {}
    for tier in args.tiers:
        collection = r002.build(tier)
        decorate(tier)
        recalc(collection)
        collections[tier] = collection
    bpy.context.view_layer.update()
    error = camera_error(scene, camera)

    dependencies = [Path(__file__), HERE / "native-r004-spec.json", HERE / "tier-spec-r002.json",
                    R002_SOURCE, HERE / "build_guides.py", LEGACY / "kit.py", LEGACY / "rig.py",
                    LEGACY / "render.py", LEGACY / "projection.json"]
    report = {
        "schemaVersion": 1,
        "status": "native-runtime-candidate-awaiting-visual-approval",
        "runtimeInstalled": False,
        "artApproved": False,
        "renderedTiers": args.tiers,
        "contract": spec,
        "camera": cfg,
        "maxProjectionErrorPixels": error,
        "blender": bpy.app.version_string,
        "dependencies": {str(p.relative_to(ROOT)): sha(p) for p in dependencies},
        "activeRuntimeBaseline": active_baseline,
        "tiers": [],
    }
    for tier, collection in collections.items():
        for other, other_collection in collections.items():
            other_collection.hide_render = other_collection.hide_viewport = other != tier
        bpy.context.view_layer.update()
        b = bounds(collection)
        assert all(b["min"][axis] >= -2.001 and b["max"][axis] <= 2.001 for axis in (0, 2)), (tier, b)
        assert b["min"][1] >= -.001, (tier, b)
        for obj in collection.objects:
            if obj.type != "MESH":
                continue
            for corner in obj.bound_box:
                q = world_to_camera_view(scene, camera, obj.matrix_world @ Vector(corner))
                assert .012 < q.x < .988 and .012 < q.y < .988, (tier, obj.name, tuple(q))
        png = out / f"Headquarters_t{tier}_native.png"
        scene.render.filepath = str(png)
        bpy.ops.render.render(write_still=True)
        row = progression["tiers"][tier - 1]
        report["tiers"].append({
            "tier": tier,
            "phase": row["phase"],
            "visibleChange": row["visibleChange"],
            "boundsUnity": b,
            "objects": len(collection.objects),
            "image": png.name,
            "imageSha256": sha(png),
        })
        print(f"HQ_R004_RENDERED T{tier}", flush=True)

    for tier, collection in collections.items():
        collection.hide_render = collection.hide_viewport = tier != args.tiers[0]
    blend = out / ("Headquarters_progression_r004.blend" if len(args.tiers) == 10 else
                   "Headquarters_anchors_r004.blend")
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))
    report["source"] = blend.name
    report["sourceSha256"] = sha(blend)
    report_path = complete_manifest if len(args.tiers) == 10 else out / "anchor-report.json"
    report_path.write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
    print("HQ_R004_PASS " + json.dumps({"tiers": args.tiers, "maxProjectionErrorPixels": error}), flush=True)


if __name__ == "__main__":
    main()
