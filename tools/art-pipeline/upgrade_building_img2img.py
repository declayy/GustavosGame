"""Detail-pass an existing building while preserving its measured silhouette."""

from __future__ import annotations

import argparse
import io
import json
import time
import uuid
from pathlib import Path
from urllib.parse import urlencode

import requests
from PIL import Image, ImageFilter


def queue_workflow(server: str, filename: str, model: str, positive: str, negative: str, seed: int, prefix: str, denoise: float) -> dict:
    workflow = {
        "1": {"class_type": "LoadImage", "inputs": {"image": filename, "upload": "image"}},
        "2": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": model}},
        "3": {"class_type": "VAEEncode", "inputs": {"pixels": ["1", 0], "vae": ["2", 2]}},
        "4": {"class_type": "CLIPTextEncode", "inputs": {"text": positive, "clip": ["2", 1]}},
        "5": {"class_type": "CLIPTextEncode", "inputs": {"text": negative, "clip": ["2", 1]}},
        "6": {"class_type": "KSampler", "inputs": {"seed": seed, "steps": 28, "cfg": 6.0, "sampler_name": "dpmpp_2m", "scheduler": "karras", "denoise": denoise, "model": ["2", 0], "positive": ["4", 0], "negative": ["5", 0], "latent_image": ["3", 0]}},
        "7": {"class_type": "VAEDecode", "inputs": {"samples": ["6", 0], "vae": ["2", 2]}},
        "8": {"class_type": "SaveImage", "inputs": {"filename_prefix": prefix, "images": ["7", 0]}},
    }
    response = requests.post(server + "/prompt", json={"prompt": workflow, "client_id": str(uuid.uuid4())}, timeout=30)
    response.raise_for_status()
    return response.json()


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("source", type=Path)
    parser.add_argument("--server", default="http://127.0.0.1:8188")
    parser.add_argument("--model", default="sd_xl_base_1.0.safetensors")
    parser.add_argument("--seed", type=int, default=24082911)
    parser.add_argument("--prefix", default="headquarters_t05_detail_candidate")
    parser.add_argument("--denoise", type=float, default=0.28)
    parser.add_argument("--positive", default="premium hand-painted 2.5D post-apocalyptic strategy game building, preserve exact source silhouette and camera, believable concrete and steel materials, layered grime, bolts, vents, cables, emissive safety lights, readable functional architecture, coherent scale, controlled cinematic light, detailed but clean")
    parser.add_argument("--negative", default="new building shape, changed footprint, extra floors, floating parts, text, letters, logo, watermark, UI, border, blurry, low detail, plastic toy, flat vector, fisheye, warped perspective")
    parser.add_argument("--output-dir", type=Path, default=Path("F:/GustavosTools/GustavosArt/generated"))
    args = parser.parse_args()

    source = Image.open(args.source).convert("RGBA")
    alpha = source.getchannel("A")
    # Give the model a neutral context while retaining the exact source alpha for export.
    backdrop = Image.new("RGBA", source.size, (38, 43, 47, 255))
    backdrop.alpha_composite(source)
    # A faint floor shadow helps the detail pass understand the intended grounding plane.
    shadow = Image.new("RGBA", source.size, (0, 0, 0, 0))
    shadow.putalpha(alpha.filter(ImageFilter.GaussianBlur(18)).point(lambda value: value // 4))
    backdrop.alpha_composite(shadow)
    buffer = io.BytesIO()
    backdrop.convert("RGB").save(buffer, format="PNG")
    upload_name = f"upgrade_{uuid.uuid4().hex}.png"
    upload = requests.post(args.server + "/upload/image", files={"image": (upload_name, buffer.getvalue(), "image/png")}, data={"overwrite": "true"}, timeout=30)
    upload.raise_for_status()
    uploaded = upload.json()["name"]

    queued = queue_workflow(args.server, uploaded, args.model, args.positive, args.negative, args.seed, args.prefix, args.denoise)
    prompt_id = queued["prompt_id"]
    for _ in range(360):
        time.sleep(2)
        history = requests.get(args.server + "/history/" + prompt_id, timeout=30).json()
        record = history.get(prompt_id)
        if not record:
            continue
        if record.get("status", {}).get("status_str") == "error":
            print(json.dumps(record, indent=2))
            return 1
        images = [image for output in record.get("outputs", {}).values() for image in output.get("images", [])]
        if not images:
            continue
        image_info = images[0]
        query = urlencode({"filename": image_info["filename"], "subfolder": image_info.get("subfolder", ""), "type": image_info.get("type", "output")})
        result = Image.open(io.BytesIO(requests.get(args.server + "/view?" + query, timeout=60).content)).convert("RGBA")
        result.putalpha(alpha)
        args.output_dir.mkdir(parents=True, exist_ok=True)
        output_path = args.output_dir / f"{args.prefix}.png"
        result.save(output_path)
        manifest = {"source": str(args.source), "output": str(output_path), "prompt_id": prompt_id, "model": args.model, "seed": args.seed, "denoise": args.denoise, "positive": args.positive, "negative": args.negative, "silhouette_source": "source alpha channel", "review_status": "candidate", "runtime_ready": False}
        manifest_path = args.output_dir.parent / "manifests" / f"{args.prefix}.json"
        manifest_path.parent.mkdir(parents=True, exist_ok=True)
        manifest_path.write_text(json.dumps(manifest, indent=2), encoding="utf-8")
        print(output_path)
        return 0
    print("timed out waiting for ComfyUI")
    return 1


if __name__ == "__main__":
    raise SystemExit(main())
