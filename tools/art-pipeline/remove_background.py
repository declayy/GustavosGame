"""Create a real RGBA game sprite from a generated flat-background image."""

from __future__ import annotations

import argparse
import io
import os
from pathlib import Path

from PIL import Image
from rembg import new_session, remove


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("source", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("--model", default="isnet-general-use")
    args = parser.parse_args()

    os.environ.setdefault("U2NET_HOME", "F:/GustavosTools/rembg/models")
    session = new_session(args.model)
    result = remove(
        args.source.read_bytes(),
        session=session,
        alpha_matting=False,
    )
    image = Image.open(io.BytesIO(result)).convert("RGBA")
    source = Image.open(args.source).convert("RGB")
    source_pixels = source.load()
    pixels = image.load()
    for y in range(image.height):
        for x in range(image.width):
            red, green, blue = source_pixels[x, y]
            _, _, _, alpha = pixels[x, y]
            # Remove low-confidence haze from the segmentation mask.
            alpha = 0 if alpha < 72 else min(255, round((alpha - 72) * 255 / 183))
            magenta = min(red, blue) - green
            if magenta > 58:
                alpha = round(alpha * max(0.0, 1.0 - (magenta - 58) / 100.0))
            if alpha and magenta > 18:
                # Neutralize chroma spill without touching orange warning lights.
                cap = min(255, round(green * 1.35 + 26))
                red = min(red, cap)
                blue = min(blue, cap)
            pixels[x, y] = (red, green, blue, alpha)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    image.save(args.output)
    print(args.output)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
