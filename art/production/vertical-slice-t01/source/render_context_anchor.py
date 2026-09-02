"""Render a 3D anchor without its presentation plinth for context composition."""
from __future__ import annotations

import argparse
from pathlib import Path
import sys

import bpy


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--source", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    raw = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    args = parser.parse_args(raw)
    bpy.ops.wm.open_mainfile(filepath=str(args.source))
    hidden = 0
    for obj in bpy.data.objects:
        name = obj.name.lower()
        if any(token in name for token in ("shared footprint datum", "planned foundation rail", "foundation anchor")):
            obj.hide_render = True
            hidden += 1
    scene = bpy.context.scene
    scene.render.film_transparent = True
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA"
    scene.render.filepath = str(args.output)
    bpy.ops.render.render(write_still=True)
    print(f"context-anchor-render hidden={hidden} output={args.output}")


if __name__ == "__main__":
    main()
