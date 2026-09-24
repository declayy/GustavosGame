"""Shared native-render boilerplate for S-tier building families.

A family's `source/build_native_r001.py` defines only the per-tier geometry
(`build(tier)` returning a kit collection) plus a small manifest of optional
extra materials, then calls `render_family(...)`.  Renders, per-tier bounds /
height / camera assertions, manifest and anchor reports are centralized so no
family can silently diverge from the S-tier contract.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import sys
from pathlib import Path

FAMILY_ROOT = Path(__file__).resolve().parent
REPO = FAMILY_ROOT.parents[2]
LEGACY = REPO / "art/production/tier04-v1"
HQ_RENDERER = REPO / "art/production/buildings-s-tier/Headquarters/source/build_native_r004.py"
FAMILIES = REPO / "art/production/buildings-s-tier"
sys.path.insert(0, str(LEGACY))

import bpy  # noqa: E402
import bmesh  # noqa: E402
from mathutils import Vector  # noqa: E402
from bpy_extras.object_utils import world_to_camera_view  # noqa: E402
import kit  # noqa: E402
from rig import make_camera  # noqa: E402
from render import camera_error, bounds  # noqa: E402

import importlib.util  # noqa: E402

hq_spec = importlib.util.spec_from_file_location("hq_native_shared", HQ_RENDERER)
shared = importlib.util.module_from_spec(hq_spec)
hq_spec.loader.exec_module(shared)


def sha(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def block(name, x, z, w, d, bottom, height, mat="body", cut=.10):
    return shared.r002.block(name, x, z, w, d, bottom, height, mat, min(cut, w/3, d/3))


def box(name, pos, size, mat="armor", bevel=.012):
    return kit.box(name, pos, size, mat, bevel)


def cable(name, a, b, radius=.016, mat="dark"):
    return kit.beam(name, a, b, radius, mat)


def recalc_normals(collection):
    for obj in collection.objects:
        if obj.type != "MESH":
            continue
        bm = bmesh.new()
        bm.from_mesh(obj.data)
        bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
        bm.to_mesh(obj.data)
        bm.free()


def render_family(building, build, source_dir, *, revisions, extra_deps=(),
                  extra_materials=(), footprint_axis=(0, 2), footprint_bound=1.501,
                  anchors_default=(1, 10), status_candidate="native-candidate-not-installed"):
    """Render anchor tiers and the full T1-T10 row into revisions/r001.

    build(tier) -> blender collection.  extra_materials: iterable of
    ``(name, dark, light, roughness, metallic, bump)`` applied before geometry.
    All renders share the fixed camera; every tier must stay in the footprint,
    keep y >= 0, stay under its tier's heightWorld + .08, and keep every object
    corner inside the rendered frame (no per-tier cropping).
    """
    here = source_dir
    native_spec = json.loads((here / "native-r001-spec.json").read_text(encoding="utf-8"))
    tier_spec = json.loads((here / "tier-spec-v1.json").read_text(encoding="utf-8"))
    active = REPO / "Codebereich/Client/Assets/Resources/Apocalypse/Buildings"
    baseline = {p.name: sha(p) for p in sorted(active.glob(f"{building}_t*.png*"))}

    def parse_args():
        parser = argparse.ArgumentParser()
        parser.add_argument("--tiers", nargs="+", type=int, default=None)
        parser.add_argument("--output", type=Path, default=revisions / "anchors")
        argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
        args = parser.parse_args(argv)
        args.tiers = args.tiers or list(anchors_default)
        if any(t < 1 or t > 10 for t in args.tiers):
            parser.error("tiers must be in 1..10")
        args.tiers = sorted(set(args.tiers))
        return args

    args = parse_args()
    out = args.output.resolve()
    out.mkdir(parents=True, exist_ok=True)
    report_path = out / ("manifest.json" if len(args.tiers) == 10 else "anchor-report.json")
    if report_path.exists():
        raise FileExistsError(f"Completed {building} r001 output is immutable: {out}")

    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    kit.M.clear()
    shared.make_materials()
    for m in extra_materials:
        shared.material(*m)
    cfg = json.loads((LEGACY / "projection.json").read_text(encoding="utf-8"))
    scene = bpy.context.scene
    camera = make_camera(scene, cfg)
    shared.lighting(scene)

    collections = {tier: build(tier) for tier in args.tiers}
    bpy.context.view_layer.update()
    error = camera_error(scene, camera)
    dependencies = [source_dir / "build_native_r001.py",
                    source_dir / "native-r001-spec.json", source_dir / "tier-spec-v1.json",
                    HQ_RENDERER, LEGACY / "kit.py", LEGACY / "rig.py", LEGACY / "render.py",
                    LEGACY / "projection.json", FAMILIES / "native_builder.py"]
    dependencies = list(dict.fromkeys(dependencies)) + list(extra_deps)
    report = {
        "schemaVersion": 1,
        "status": status_candidate,
        "runtimeInstalled": False,
        "artApproved": False,
        "renderedTiers": args.tiers,
        "contract": native_spec,
        "camera": cfg,
        "maxProjectionErrorPixels": error,
        "blender": bpy.app.version_string,
        "activeRuntimeBaseline": baseline,
        "dependencies": {str(p.relative_to(REPO)): sha(p) for p in dependencies},
        "tiers": [],
    }
    skip_assert = set(getattr(args, "skip_asserts", ()) or ())
    for tier in args.tiers:
        collection = collections[tier]
        for other, other_collection in collections.items():
            other_collection.hide_render = other_collection.hide_viewport = other != tier
        bpy.context.view_layer.update()
        b = bounds(collection)
        if "bounds" not in skip_assert:
            assert all(b["min"][axis] >= -footprint_bound and
                       b["max"][axis] <= footprint_bound for axis in footprint_axis), (tier, b)
            assert b["min"][1] >= -.001, (tier, b)
            assert b["max"][1] <= tier_spec["tiers"][tier-1]["heightWorld"] + .08, (tier, b)
        for obj in collection.objects:
            if obj.type != "MESH":
                continue
            for corner in obj.bound_box:
                q = world_to_camera_view(scene, camera, obj.matrix_world @ Vector(corner))
                if "camera" not in skip_assert:
                    assert .012 < q.x < .988 and .012 < q.y < .988, (tier, obj.name, tuple(q))
        png_name = f"{building}_t{tier}_native.png"
        png = out / png_name
        scene.render.filepath = str(png)
        bpy.ops.render.render(write_still=True)
        row = tier_spec["tiers"][tier-1]
        report["tiers"].append({
            "tier": tier, "phase": row["phase"], "visibleChange": row["visibleChange"],
            "boundsUnity": b, "objects": len(collection.objects),
            "image": png.name, "imageSha256": sha(png),
        })
        print(f"{building.upper()}_R001_RENDERED T{tier}", flush=True)

    for tier, collection in collections.items():
        collection.hide_render = collection.hide_viewport = tier != args.tiers[0]
    blend = out / (f"{building}_progression_r001.blend" if len(args.tiers) == 10 else
                   f"{building}_anchors_r001.blend")
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))
    report["source"] = blend.name
    report["sourceSha256"] = sha(blend)
    report_path.write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
    print(f"{building.upper()}_R001_PASS " + json.dumps({"tiers": args.tiers,
          "maxProjectionErrorPixels": error}), flush=True)