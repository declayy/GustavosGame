import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";
import test from "node:test";
import { fileURLToPath } from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, "../../../..");
const lock = JSON.parse(fs.readFileSync(path.join(here, "../camera-lock.json"), "utf8"));
const rules = fs.readFileSync(path.join(root, "Codebereich/Client/Assets/Scripts/World/VisualAssetRules.cs"), "utf8");
const profile = fs.readFileSync(path.join(root, "Codebereich/Client/Packages/com.gustavos.assetforge/Editor/Core/CameraProfile.cs"), "utf8");
const layout = JSON.parse(fs.readFileSync(path.join(here, "../layout.json"), "utf8"));
const guide = JSON.parse(fs.readFileSync(path.join(here, "../guide/manifest.json"), "utf8"));

test("the complete world-art pipeline uses the same fixed orthographic camera", () => {
  assert.deepEqual(lock.unityEulerDegrees, [30, -45, 0]);
  assert.equal(lock.projection, "orthographic");
  assert.match(rules, /const float Pitch = 30f;/);
  assert.match(rules, /const float FixedYaw = -45f;/);
  assert.match(profile, /Euler = new Vector3\(30f, -45f, 0f\), Orthographic = true/);
  assert.deepEqual(layout.camera.unityEulerDegrees, lock.unityEulerDegrees);
  assert.equal(layout.camera.projection, lock.projection);
  assert.equal(layout.familyAnchors.length, 13);
  assert.equal(new Set(layout.familyAnchors.map(slot => slot.id)).size, 13);
  assert.equal(layout.rules.slotCount, 38);
  assert.equal(guide.lotCount, 38);
  assert.equal(guide.singleBuildingLots + guide.repeatableLots, 38);
  assert.deepEqual(guide.lotGeometry, { type: "axis-aligned-rectangle", vertexCount: 4, allLotsFourSided: true });
  assert.deepEqual(layout.lotGeometry, guide.lotGeometry);
});
