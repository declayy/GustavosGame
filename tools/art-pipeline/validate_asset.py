"""Deterministic checks for generated game art.

This intentionally checks production hygiene, not artistic taste. A model output
must still pass an art review before it is copied to the approved library.
"""

from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

from PIL import Image


def check_asset(path: Path, min_width: int, min_height: int, allow_opaque: bool) -> dict:
    result: dict = {"path": str(path), "ok": False, "errors": [], "warnings": []}
    if not path.exists():
        result["errors"].append("file does not exist")
        return result
    try:
        image = Image.open(path)
        image.load()
    except Exception as exc:  # pragma: no cover - defensive IO boundary
        result["errors"].append(f"cannot decode image: {exc}")
        return result

    result.update({"format": image.format, "mode": image.mode, "width": image.width, "height": image.height})
    if image.width < min_width or image.height < min_height:
        result["errors"].append(f"minimum size is {min_width}x{min_height}")
    if image.mode not in {"RGBA", "LA"}:
        if allow_opaque and image.mode in {"RGB", "L"}:
            result["warnings"].append("opaque image accepted by flag; runtime cutout assets normally need alpha")
        else:
            result["errors"].append("asset must have an alpha channel (RGBA or LA)")
    else:
        alpha = image.getchannel("A")
        bbox = alpha.getbbox()
        if bbox is None:
            result["errors"].append("alpha channel is empty")
        else:
            result["alpha_bbox"] = list(bbox)
            if bbox[0] == 0 or bbox[1] == 0 or bbox[2] == image.width or bbox[3] == image.height:
                result["warnings"].append("alpha touches canvas edge; inspect for accidental clipping")
            alpha_values = list(alpha.get_flattened_data())
            coverage = sum(value > 8 for value in alpha_values) / len(alpha_values)
            result["alpha_coverage"] = round(coverage, 4)
            if coverage < 0.002:
                result["errors"].append("visible alpha coverage is below 0.2%")
    result["ok"] = not result["errors"]
    return result


def main() -> int:
    parser = argparse.ArgumentParser(description="Validate a generated GustavosGame art asset")
    parser.add_argument("paths", nargs="+", type=Path)
    parser.add_argument("--min-width", type=int, default=512)
    parser.add_argument("--min-height", type=int, default=512)
    parser.add_argument("--allow-opaque", action="store_true", help="allow RGB/L assets for backgrounds")
    args = parser.parse_args()

    results = [check_asset(path, args.min_width, args.min_height, args.allow_opaque) for path in args.paths]
    print(json.dumps(results, indent=2, ensure_ascii=False))
    return 0 if all(item["ok"] for item in results) else 1


if __name__ == "__main__":
    sys.exit(main())
