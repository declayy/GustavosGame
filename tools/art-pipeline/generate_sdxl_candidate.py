"""Queue a deterministic SDXL candidate in a running local ComfyUI server."""

from __future__ import annotations

import argparse
import json
import time
import uuid
from pathlib import Path
from urllib.request import Request, urlopen


def post_json(url: str, payload: dict) -> dict:
    request = Request(url, data=json.dumps(payload).encode("utf-8"), headers={"Content-Type": "application/json"})
    with urlopen(request, timeout=30) as response:
        return json.loads(response.read())


def get_json(url: str) -> dict:
    with urlopen(url, timeout=30) as response:
        return json.loads(response.read())


def workflow(model: str, positive: str, negative: str, seed: int, prefix: str) -> dict:
    return {
        "1": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": model}},
        "2": {"class_type": "CLIPTextEncode", "inputs": {"text": positive, "clip": ["1", 1]}},
        "3": {"class_type": "CLIPTextEncode", "inputs": {"text": negative, "clip": ["1", 1]}},
        "4": {"class_type": "EmptyLatentImage", "inputs": {"width": 1024, "height": 576, "batch_size": 1}},
        "5": {
            "class_type": "KSampler",
            "inputs": {
                "seed": seed,
                "steps": 28,
                "cfg": 6.5,
                "sampler_name": "dpmpp_2m",
                "scheduler": "karras",
                "denoise": 1.0,
                "model": ["1", 0],
                "positive": ["2", 0],
                "negative": ["3", 0],
                "latent_image": ["4", 0],
            },
        },
        "6": {"class_type": "VAEDecode", "inputs": {"samples": ["5", 0], "vae": ["1", 2]}},
        "7": {"class_type": "SaveImage", "inputs": {"filename_prefix": prefix, "images": ["6", 0]}},
    }


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--server", default="http://127.0.0.1:8188")
    parser.add_argument("--model", default="sd_xl_base_1.0.safetensors")
    parser.add_argument("--seed", type=int, default=24082901)
    parser.add_argument("--prefix", default="base_t01_candidate")
    parser.add_argument("--manifest-dir", default="F:/GustavosTools/GustavosArt/manifests")
    parser.add_argument("--prompt", default=(
        "premium dark post-apocalyptic strategy game base interior, fixed 3/4 top-down isometric camera, "
        "large fortified headquarters courtyard with empty modular construction plots, ruined city perimeter, "
        "flooded canal and roads, layered depth, cinematic overcast light, realistic hand-painted 2.5D game art, "
        "high material detail, coherent scale, clean readable silhouettes, no characters, no interface"
    ))
    parser.add_argument("--negative", default=(
        "text, labels, letters, logos, watermark, UI, buttons, border, screenshot, collage, split screen, "
        "low resolution, blurry, noisy, flat vector, cartoon, photorealistic humans, duplicated buildings, "
        "warped perspective, fisheye, extreme saturation"
    ))
    args = parser.parse_args()

    client_id = str(uuid.uuid4())
    queued = post_json(args.server + "/prompt", {"prompt": workflow(args.model, args.prompt, args.negative, args.seed, args.prefix), "client_id": client_id})
    prompt_id = queued["prompt_id"]
    print(f"queued {prompt_id}")
    for _ in range(360):
        time.sleep(2)
        history = get_json(args.server + "/history/" + prompt_id)
        if prompt_id not in history:
            continue
        record = history[prompt_id]
        if record.get("status", {}).get("status_str") == "error":
            print(json.dumps(record, indent=2))
            return 1
        outputs = record.get("outputs", {})
        images = [image for output in outputs.values() for image in output.get("images", [])]
        if images:
            manifest_dir = Path(args.manifest_dir)
            manifest_dir.mkdir(parents=True, exist_ok=True)
            manifest = {
                "prompt_id": prompt_id,
                "asset_class": "base_background_candidate",
                "tier": "T1",
                "model": args.model,
                "seed": args.seed,
                "positive": args.prompt,
                "negative": args.negative,
                "workflow": "tools/art-pipeline/generate_sdxl_candidate.py",
                "images": images,
                "review_status": "candidate",
                "runtime_ready": False,
            }
            (manifest_dir / f"{args.prefix}_{prompt_id}.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")
            print(json.dumps(images, indent=2))
            return 0
    print("timed out waiting for ComfyUI")
    return 1


if __name__ == "__main__":
    raise SystemExit(main())
