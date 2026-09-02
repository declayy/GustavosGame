"""Controlled SDXL detail pass for the camera-locked base underlay guide."""
from __future__ import annotations

import argparse
import io
import json
import time
import uuid
from pathlib import Path
from urllib.parse import urlencode

import requests
from PIL import Image


def queue(server, image_name, model, positive, negative, seed, prefix, denoise):
    workflow = {
        "1": {"class_type": "LoadImage", "inputs": {"image": image_name, "upload": "image"}},
        "2": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": model}},
        "3": {"class_type": "VAEEncode", "inputs": {"pixels": ["1", 0], "vae": ["2", 2]}},
        "4": {"class_type": "CLIPTextEncode", "inputs": {"text": positive, "clip": ["2", 1]}},
        "5": {"class_type": "CLIPTextEncode", "inputs": {"text": negative, "clip": ["2", 1]}},
        "6": {"class_type": "KSampler", "inputs": {
            "seed": seed, "steps": 30, "cfg": 6.2, "sampler_name": "dpmpp_2m",
            "scheduler": "karras", "denoise": denoise, "model": ["2", 0],
            "positive": ["4", 0], "negative": ["5", 0], "latent_image": ["3", 0]}},
        "7": {"class_type": "VAEDecode", "inputs": {"samples": ["6", 0], "vae": ["2", 2]}},
        "8": {"class_type": "SaveImage", "inputs": {"filename_prefix": prefix, "images": ["7", 0]}},
    }
    response = requests.post(server + "/prompt", json={"prompt": workflow, "client_id": str(uuid.uuid4())}, timeout=30)
    response.raise_for_status()
    return response.json()["prompt_id"]


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("source", type=Path)
    parser.add_argument("--server", default="http://127.0.0.1:8188")
    parser.add_argument("--model", default="sd_xl_base_1.0.safetensors")
    parser.add_argument("--seed", type=int, default=29082638)
    parser.add_argument("--denoise", type=float, default=0.35)
    parser.add_argument("--prefix", default="base_underlay_38slot_diagonal_candidate_v003")
    parser.add_argument("--output", type=Path, default=Path("F:/GitHub/GustavosGame/art/production/base-underlay-v3/base_underlay_38slot_diagonal_candidate_v003.png"))
    args = parser.parse_args()

    source = Image.open(args.source).convert("RGB")
    buffer = io.BytesIO(); source.save(buffer, format="PNG")
    upload_name = f"base_guide_{uuid.uuid4().hex}.png"
    uploaded = requests.post(args.server + "/upload/image", files={"image": (upload_name, buffer.getvalue(), "image/png")}, data={"overwrite": "true"}, timeout=30).json()["name"]
    positive = (
        "premium hand-painted 2.5D post-apocalyptic strategy game base underlay, "
        "preserve exact source geometry and camera, true diagonal orthographic isometric world grid, "
        "weathered reinforced concrete, dark steel divider wall between two districts, patched asphalt, "
        "open outer edges with roads and drainage channels, subtle cracks, grime, puddles, weeds, cables, "
        "pipe trenches, amber and cyan utility lights, surrounding ruined city, high detail, "
        "readable construction foundations, no buildings on lots"
    )
    negative = (
        "change camera, frontal view, top down, perspective lens, fisheye, rotate base plan, "
        "add or remove foundations, merge lots, extra lots, buildings, houses, towers on pads, "
        "vehicles, people, zombies, tents, cranes, targets, text, labels, logo, UI, watermark, blurry, low poly"
    )
    prompt_id = queue(args.server, uploaded, args.model, positive, negative, args.seed, args.prefix, args.denoise)
    for _ in range(360):
        time.sleep(2)
        record = requests.get(args.server + "/history/" + prompt_id, timeout=30).json().get(prompt_id)
        if not record:
            continue
        if record.get("status", {}).get("status_str") == "error":
            raise RuntimeError(json.dumps(record, indent=2))
        images = [image for output in record.get("outputs", {}).values() for image in output.get("images", [])]
        if not images:
            continue
        info = images[0]
        query = urlencode({"filename": info["filename"], "subfolder": info.get("subfolder", ""), "type": info.get("type", "output")})
        result = requests.get(args.server + "/view?" + query, timeout=60).content
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_bytes(result)
        print(args.output)
        return
    raise TimeoutError("timed out waiting for ComfyUI")


if __name__ == "__main__":
    main()
