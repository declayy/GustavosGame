"""Build the empty base underlay geometry with the binding game camera.

This render is a perspective/footprint control image, not final painted art.
Every later material pass must preserve this projection exactly.
"""
from __future__ import annotations

import hashlib
import json
import math
from pathlib import Path

import bpy
from mathutils import Matrix, Vector


HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
OUT = HERE.parent / "guide"
LOCK = json.loads((HERE.parent / "camera-lock.json").read_text(encoding="utf-8"))


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def material(name, color, metallic=0.0, roughness=0.7, emission=None):
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1.0)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    if emission:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = 2.0
    noise = mat.node_tree.nodes.new("ShaderNodeTexNoise")
    noise.inputs["Scale"].default_value = 3.8 if roughness > 0.75 else 2.4
    noise.inputs["Detail"].default_value = 5.0
    noise.inputs["Roughness"].default_value = 0.72
    bump = mat.node_tree.nodes.new("ShaderNodeBump")
    bump.inputs["Strength"].default_value = 0.20 if roughness > 0.75 else 0.13
    bump.inputs["Distance"].default_value = 0.12
    mat.node_tree.links.new(noise.outputs["Fac"], bump.inputs["Height"])
    mat.node_tree.links.new(bump.outputs["Normal"], bsdf.inputs["Normal"])
    return mat


def uv_to_world(u, v):
    """Screen-layout coordinates to Unity x/z, returned as Blender x/y."""
    x = (u + 2.0 * v) / math.sqrt(2.0)
    z = (u - 2.0 * v) / math.sqrt(2.0)
    return x, z


def prism(name, points_xz, bottom, height, mat, bevel=0.08):
    n = len(points_xz)
    vertices = [(x, z, bottom) for x, z in points_xz]
    vertices += [(x, z, bottom + height) for x, z in points_xz]
    faces = [tuple(range(n - 1, -1, -1)), tuple(range(n, 2 * n))]
    faces += [(i, (i + 1) % n, (i + 1) % n + n, i + n) for i in range(n)]
    mesh = bpy.data.meshes.new(name + "Mesh")
    mesh.from_pydata(vertices, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(mat)
    if bevel:
        modifier = obj.modifiers.new("WorldScaleBevel", "BEVEL")
        modifier.width = bevel
        modifier.segments = 2
    return obj


def uv_prism(name, points_uv, bottom, height, mat, bevel=0.08):
    return prism(name, [uv_to_world(u, v) for u, v in points_uv], bottom, height, mat, bevel)


def centered_polygon(u, v, points, bottom, height, mat, bevel=0.08):
    cx, cz = uv_to_world(u, v)
    return prism(name=points[0] if False else "lot", points_xz=[(cx + x, cz + z) for x, z in points],
                 bottom=bottom, height=height, mat=mat, bevel=bevel)


def lot(name, x, z, shape, mat, height=0.34):
    points = [(x + dx, z + dz) for dx, dz in shape]
    return prism(name, points, 0.52, height, mat, 0.09)


def rect(w, d, cut=0.0):
    if cut <= 0:
        return [(-w/2, -d/2), (w/2, -d/2), (w/2, d/2), (-w/2, d/2)]
    return [(-w/2+cut, -d/2), (w/2-cut, -d/2), (w/2, -d/2+cut),
            (w/2, d/2-cut), (w/2-cut, d/2), (-w/2+cut, d/2),
            (-w/2, d/2-cut), (-w/2, -d/2+cut)]


def l_shape(w, d, notch_w, notch_d):
    return [(-w/2, -d/2), (w/2, -d/2), (w/2, d/2-notch_d),
            (w/2-notch_w, d/2-notch_d), (w/2-notch_w, d/2), (-w/2, d/2)]


def grid_center(i, j, w, h):
    """Center of a server plot footprint within PLOT_X0=2,Y0=2,W=34,H=22."""
    return i + w / 2.0 - 19.0, j + h / 2.0 - 13.0


def add_cube(name, center, scale, mat, bevel=0.04):
    bpy.ops.mesh.primitive_cube_add(location=center)
    obj = bpy.context.object
    obj.name = name
    obj.scale = (scale[0] / 2, scale[1] / 2, scale[2] / 2)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mat)
    if bevel:
        modifier = obj.modifiers.new("Bevel", "BEVEL")
        modifier.width = bevel
        modifier.segments = 2
    return obj


def segment(name, a_xz, b_xz, thickness, height, mat, z=1.1):
    ax, ay = a_xz
    bx, by = b_xz
    dx, dy = bx - ax, by - ay
    length = math.hypot(dx, dy)
    obj = add_cube(name, ((ax + bx) / 2, (ay + by) / 2, z), (length, thickness, height), mat, 0.06)
    obj.rotation_euler[2] = math.atan2(dy, dx)
    return obj


def make_camera(scene):
    # Exact Unity Quaternion.Euler(30,-45,0) basis from projection-v1.
    right = Vector((0.7071067811865476, 0.7071067811865476, 0.0))
    up = Vector((-0.3535533905932738, 0.3535533905932738, 0.8660254037844386))
    forward = Vector((-0.6123724356957945, 0.6123724356957945, -0.5))
    data = bpy.data.cameras.new("Gustavos_World_Ortho_30_minus45")
    camera = bpy.data.objects.new(data.name, data)
    scene.collection.objects.link(camera)
    rotation = Matrix((right, up, -forward)).transposed().to_4x4()
    rotation.translation = -forward * 50.0
    camera.matrix_world = rotation
    data.type = "ORTHO"
    data.ortho_scale = 31.0
    data.clip_start = 0.1
    data.clip_end = 200.0
    scene.camera = camera
    return camera


def build():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)

    concrete = material("Foundation concrete", (0.25, 0.28, 0.29), 0.08, 0.78)
    heavy = material("Heavy foundation", (0.19, 0.22, 0.23), 0.22, 0.66)
    road = material("Patched asphalt", (0.075, 0.085, 0.09), 0.0, 0.93)
    soil = material("Farm soil", (0.12, 0.075, 0.04), 0.0, 1.0)
    wall = material("Functional utility divider", (0.14, 0.16, 0.17), 0.16, 0.78)
    water = material("Drainage water", (0.025, 0.10, 0.13), 0.18, 0.32)
    light = material("Utility light", (0.35, 0.18, 0.05), 0.0, 0.5, (1.0, 0.30, 0.04))
    terrace_high = material("Elevation high terrace", (0.22, 0.25, 0.27), 0.12, 0.72)
    terrace_mid = material("Elevation mid terrace", (0.18, 0.21, 0.23), 0.10, 0.76)
    terrace_low = material("Elevation low terrace", (0.14, 0.17, 0.19), 0.08, 0.82)
    riser = material("Elevation riser edge", (0.09, 0.11, 0.13), 0.18, 0.64)

    # The whole base remains aligned to Unity world X/Z. Never rotate the plan
    # into camera/screen space: doing so makes a correct camera look frontal.
    boundary = [(-18.5, -12), (18.5, -12), (19.5, -11), (19.5, 11),
                (18.5, 12), (-18.5, 12), (-19.5, 11), (-19.5, -11)]
    prism("Fortified base island", boundary, 0.0, 0.52, road, 0.12)
    prism("West drainage channel", [(-20.4,-11),(-19.6,-11),(-19.6,11),(-20.4,11)], -0.08, 0.12, water, 0.02)
    prism("East drainage channel", [(19.6,-11),(20.4,-11),(20.4,11),(19.6,11)], -0.08, 0.12, water, 0.02)

    # Three internal functional terraces make the left district read like a
    # fortified city block. They are landscape levels, not walls or lots:
    # HQ/administration is highest, support functions sit in the middle, and
    # military/vehicle operations use the lower deck. The utility district on
    # the right stays one continuous level with its 30 rectangular lots.
    elevation_high = prism("Elevation high terrace", [(-17.6, 4.15), (-3.75, 4.15), (-3.75, 10.55), (-17.6, 10.55)], 0.52, 0.30, terrace_high, 0.08)
    elevation_mid = prism("Elevation mid terrace", [(-17.6, -1.15), (-3.75, -1.15), (-3.75, 4.05), (-17.6, 4.05)], 0.52, 0.20, terrace_mid, 0.08)
    elevation_low = prism("Elevation low terrace", [(-17.6, -9.15), (-3.75, -9.15), (-3.75, -1.25), (-17.6, -1.25)], 0.52, 0.10, terrace_low, 0.08)
    for name, z, h in [("Elevation high riser", 4.10, 0.30), ("Elevation mid riser", -1.20, 0.20)]:
        # A continuous riser edge is kept inside the functional district;
        # crossings at the divider remain open.
        prism(name, [(-17.55, z - 0.07), (-3.82, z - 0.07), (-3.82, z + 0.07), (-17.55, z + 0.07)], 0.52, h, riser, 0.025)
    # Compact stepped access points at the west and divider ends make the
    # height changes usable while keeping the camera silhouette readable.
    for x in (-16.0, -4.8):
        for index, (z, h) in enumerate([(4.0, .24), (3.55, .18), (3.10, .12)]):
            add_cube(f"Elevation high stair {x} {index}", (x, z, 0.52 + h / 2), (1.35, .34, h), riser, .025)
        for index, (z, h) in enumerate([(-1.25, .16), (-1.70, .11), (-2.15, .06)]):
            add_cube(f"Elevation mid stair {x} {index}", (x, z, 0.52 + h / 2), (1.35, .34, h), riser, .025)

    # Every road follows a world axis, therefore both grid directions project
    # at the same +/-26.565 degree diagonals as the building foundations.
    prism("District boulevard", [(-3.0,-11.5),(-1.3,-11.5),(-1.3,11.5),(-3.0,11.5)], 0.53, 0.025, road, 0.01)
    for z_row in (-8.0, -4.0, 0.0, 4.0, 8.0):
        prism(f"East west road {z_row}", [(-18.5,z_row-.52),(18.5,z_row-.52),(18.5,z_row+.52),(-18.5,z_row+.52)], 0.53, 0.025, road, 0.01)

    # Maximum real server occupancy: eight single buildings plus five multiple
    # types at six instances each = 38 lots. Wall is the perimeter, not a lot.
    # Every construction lot is a true four-sided rectangle. Building-specific
    # silhouettes (HQ chamfers, hospital L-wing, lab hex, range lanes) belong
    # to the sprite and must never distort the placement grid.
    singles = [
        ("Headquarters", 7, 18, 4, 4, rect(4.0, 4.0), heavy),
        ("Warehouse", 2, 18, 3, 3, rect(3.0, 3.0), concrete),
        ("Embassy", 12, 18, 2, 3, rect(2.0, 3.0), concrete),
        ("Barracks", 2, 13, 3, 3, rect(3.0, 3.0), concrete),
        ("ResearchLab", 7, 13, 3, 3, rect(3.0, 3.0), concrete),
        ("Hospital", 12, 13, 3, 3, rect(3.0, 3.0), concrete),
        ("ShootingRange", 2, 7, 3, 3, rect(3.0, 3.0), heavy),
        ("VehicleDepot", 8, 7, 3, 3, rect(3.0, 3.0), heavy),
    ]
    lots = []
    for name, i, j, w, h, shape, mat in singles:
        x, z = grid_center(i, j, w, h)
        lots.append((name, x, z, shape, mat, [w, h], 1))

    resource_rows = [
        ("Farm", 2, rect(1.78, 1.78), soil),
        ("Sawmill", 6, rect(1.78, 1.78), concrete),
        ("SteelMill", 10, rect(1.78, 1.78), heavy),
        ("Refinery", 14, rect(1.78, 1.78), heavy),
        ("House", 18, rect(1.78, 1.78), concrete),
    ]
    for type_name, j, shape, mat in resource_rows:
        for instance, i in enumerate((18, 21, 24, 27, 30, 33), start=1):
            x, z = grid_center(i, j, 2, 2)
            lots.append((f"{type_name}_{instance:02d}", x, z, shape, mat, [2, 2], instance))

    for name, x, z, shape, mat, _, _ in lots:
        lot(name, x, z, shape, mat, 0.30 if "_" in name else 0.36)

    # Foundation-specific datum geometry.
    for instance, i in enumerate((18, 21, 24, 27, 30, 33), start=1):
        farm_center = grid_center(i, 2, 2, 2)
        for channel in (-.48, 0, .48):
            add_cube(f"Farm {instance:02d} irrigation", (farm_center[0] + channel, farm_center[1], .84), (.07, 1.45, .04), water, .008)
    range_center = grid_center(2, 7, 3, 3)
    for offset in (-1.02, 1.02):
        add_cube("Range safety wall", (range_center[0], range_center[1] + offset, 1.18), (4.7, .12, .65), wall, .03)
    depot_center = grid_center(8, 7, 3, 3)
    for offset in (-1.0, 1.0):
        add_cube("Depot ramp datum", (depot_center[0] + offset, depot_center[1] - 1.65, .92), (.72, 1.2, .12), concrete, .02)

    # The only wall is the divider between functional buildings and the
    # high-capacity utility district. Open crossings keep the base navigable.
    for a, b in [((-2.8,-11),(-2.8,-1.2)),((-2.8,1.2),(-2.8,11))]:
        segment("District divider", a, b, .36, 1.15, wall, 1.09)

    # Warm marker lights help verify depth without becoming UI.
    for x, z in [(-17.8,-11.7),(17.8,-11.7),(-19.2,-6),(19.2,-6),(-19.2,6),(19.2,6),(-17.8,11.7),(17.8,11.7)]:
        add_cube("Recessed amber marker", (x, z, .86), (.15, .15, .16), light, .015)

    return lots


def configure_scene(scene):
    # Blender 5.2 exposes the Eevee engine as BLENDER_EEVEE.
    scene.render.engine = "BLENDER_EEVEE"
    # Runtime base platform is 1600x1120 (10:7). The portrait UI displays a
    # panned crop of this wide world texture, just like the LEWZ references.
    scene.render.resolution_x = 4960
    scene.render.resolution_y = 3472
    scene.render.resolution_percentage = 25  # 1240x868 guide; full master is 112 px/world-unit.
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA"
    scene.render.film_transparent = False
    scene.render.resolution_percentage = 25
    scene.render.image_settings.color_depth = "8"
    scene.view_settings.look = "AgX - Medium High Contrast"
    scene.view_settings.exposure = 1.35
    world = bpy.data.worlds.new("Storm world")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs["Color"].default_value = (0.018, 0.025, 0.035, 1)
    world.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.24
    scene.world = world
    for name, location, energy, color, size in [
        ("Cold key", (-18, -20, 28), 6200, (0.58, 0.72, 0.90), 18),
        ("Warm fill", (16, -8, 12), 3600, (1.0, 0.48, 0.20), 12),
        ("Rear rim", (4, 22, 20), 4800, (0.35, 0.55, 0.82), 14),
    ]:
        data = bpy.data.lights.new(name, "AREA")
        data.energy = energy
        data.color = color
        data.shape = "DISK"
        data.size = size
        obj = bpy.data.objects.new(name, data)
        scene.collection.objects.link(obj)
        obj.location = location
        obj.rotation_euler = (-obj.location).to_track_quat("-Z", "Y").to_euler()


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    lots = build()
    scene = bpy.context.scene
    configure_scene(scene)
    camera = make_camera(scene)
    guide_png = OUT / "base_underlay_projection_guide.png"
    overlay_png = OUT / "base_underlay_elevation_overlay.png"
    scene.render.filepath = str(guide_png)
    bpy.ops.wm.save_as_mainfile(filepath=str(OUT / "base_underlay_projection_guide.blend"))
    bpy.ops.render.render(write_still=True)
    # Export a transparent layer containing only the elevation geometry. This
    # can be composited above the final painted underlay without baking any
    # building, UI, login or gameplay data into the background.
    mesh_objects = [obj for obj in scene.objects if obj.type == "MESH"]
    previous_visibility = {obj.name: obj.hide_render for obj in mesh_objects}
    for obj in mesh_objects:
        obj.hide_render = not obj.name.startswith("Elevation")
    previous_transparent = scene.render.film_transparent
    scene.render.film_transparent = True
    scene.render.filepath = str(overlay_png)
    bpy.ops.render.render(write_still=True)
    scene.render.film_transparent = previous_transparent
    for obj in mesh_objects:
        obj.hide_render = previous_visibility[obj.name]
    result = {
        "status": "projection-guide-not-final-art",
        "runtimeReady": False,
        "cameraLock": LOCK,
        "render": {
            "masterResolution": [4960, 3472],
            "guideResolution": [1240, 868],
            "masterPixelsPerWorldUnit": 112,
            "orthographicScale": camera.data.ortho_scale
        },
        "lotCount": len(lots),
        "singleBuildingLots": 8,
        "repeatableLots": 30,
        "repeatableTypes": {"Farm": 6, "Sawmill": 6, "SteelMill": 6, "Refinery": 6, "House": 6},
        "lotGeometry": {"type": "axis-aligned-rectangle", "vertexCount": 4, "allLotsFourSided": True},
        "lots": [{"id": name, "worldXZ": [x, z], "footprint": footprint, "instance": instance}
                 for name, x, z, _, _, footprint, instance in lots],
        "files": {
            "blend": "base_underlay_projection_guide.blend",
            "png": "base_underlay_projection_guide.png",
            "elevationOverlayPng": "base_underlay_elevation_overlay.png"
        }
    }
    (OUT / "manifest.json").write_text(json.dumps(result, indent=2, ensure_ascii=False), encoding="utf-8")
    result["files"]["blendSha256"] = sha256(OUT / "base_underlay_projection_guide.blend")
    result["files"]["pngSha256"] = sha256(OUT / "base_underlay_projection_guide.png")
    (OUT / "manifest.json").write_text(json.dumps(result, indent=2, ensure_ascii=False), encoding="utf-8")
    print("BASE_PROJECTION_GUIDE_PASS", json.dumps({"lots": len(lots), "camera": LOCK["unityEulerDegrees"]}))


if __name__ == "__main__":
    main()
