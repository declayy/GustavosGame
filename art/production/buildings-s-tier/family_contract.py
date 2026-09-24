"""Shared S-tier family contract tests (single source of truth).

Each family's `source/test_*.py` files build a small concrete TestCase from
these factories, so the S-tier contract cannot diverge across families:
fixed camera profile, 1024x1024 RGBA, 112 PPU, pivot (0.5, 0.25), no auto-fit,
footprint [3,3], power curve T1 small -> T10 dominant, T10 < same-tier HQ.
"""
from __future__ import annotations

import json
import unittest
from pathlib import Path


def load(path: Path) -> dict:
    return json.loads(path.read_text(encoding="utf-8"))


def tier_spec_case(building: str, source_dir: Path, footprint=None,
                   silhouette_keywords=(), forbidden_keywords=(),
                   max_tier10_height_world=5.0):
    """Build a TestCase for tier-spec-v1.json of a family."""
    if footprint is None:
        footprint = [3, 3]
    base = f"{building}_tier_spec"

    def make_tier_spec_tests(self):
        spec = load(source_dir / "tier-spec-v1.json")
        self.assertEqual(spec["building"], building)
        self.assertEqual(spec["schemaVersion"], 1)
        self.assertEqual(spec["footprintWorld"], footprint)
        self.assertEqual(spec["cameraProfile"], "unity-ortho-30-minus45-v1")
        self.assertEqual(spec["pixelsPerWorldUnit"], 112)
        self.assertEqual(list(spec["pivot"]), [.5, .25])
        rows = spec["tiers"]
        self.assertEqual([r["tier"] for r in rows], list(range(1, 11)))
        self.assertEqual([r["geometryStage"] for r in rows], list(range(1, 11)))
        self.assertEqual([r["power"] for r in rows], list(range(1, 11)))
        self.assertLess(rows[0]["occupiedFootprintFraction"], .45)
        self.assertGreater(rows[-1]["occupiedFootprintFraction"], .85)
        # Strict monotony: a tier never shrinks power/height/occupancy.
        for a, b in zip(rows, rows[1:]):
            self.assertGreater(b["occupiedFootprintFraction"],
                               a["occupiedFootprintFraction"])
            self.assertGreaterEqual(b["heightWorld"], a["heightWorld"])
            self.assertGreater(b["largeSystems"], a["largeSystems"])
        self.assertLess(rows[-1]["heightWorld"], max_tier10_height_world)
        # T1 never cramped; T10 approaching but never hitting 100%.
        self.assertLess(rows[0]["heightWorld"], rows[-1]["heightWorld"])
        self.assertLess(rows[-1]["occupiedFootprintFraction"], 1.0)
        for kw in silhouette_keywords:
            self.assertIn(kw, spec["silhouetteRule"].lower())
        for kw in forbidden_keywords:
            self.assertIn(kw, spec["silhouetteRule"].lower())
        for row in rows:
            self.assertIn("phase", row)
            self.assertTrue(row.get("visibleChange"))
            self.assertTrue(row.get("completeState"))
            self.assertTrue(row.get("mustNotContain"))

    attrs = {
        f"test_{base}_complete_power_curve": make_tier_spec_tests,
        "__module__": f"{base}.module",
    }
    return type(f"Test{base.capitalize()}", (unittest.TestCase,), attrs)


def native_spec_case(building: str, source_dir: Path, max_tier10_height_world=5.0,
                     required_silhouette=(), forbidden_silhouette=()):
    """Build a TestCase for native-r001-spec.json of a family."""
    base = f"{building}_native_spec"

    def make_native_tests(self):
        spec = load(source_dir / "native-r001-spec.json")
        self.assertEqual(spec["building"], building)
        self.assertEqual(spec["revision"], "r001")
        self.assertEqual(list(spec["resolution"]), [1024, 1024])
        self.assertEqual(spec["colorMode"], "RGBA")
        self.assertTrue(spec["transparentFilm"])
        self.assertEqual(spec["pixelsPerWorldUnit"], 112)
        self.assertEqual(list(spec["pivot"]), [.5, .25])
        self.assertEqual(spec["cameraProfile"], "unity-ortho-30-minus45-v1")
        self.assertFalse(spec["autoFit"])
        self.assertEqual(list(spec["tiers"]), list(range(1, 11)))
        guards = spec["hierarchyGuards"]
        self.assertEqual(guards["footprintWorld"], [3, 3])
        self.assertLessEqual(guards["maximumTier10HeightWorld"], max_tier10_height_world)
        for kw in required_silhouette:
            self.assertIn(kw, guards["requiredSilhouette"].lower())
        for kw in forbidden_silhouette:
            self.assertIn(kw, guards["forbiddenSilhouette"].lower())
        self.assertTrue(spec["guardrails"])
        self.assertFalse(spec["runtimeInstalled"])
        self.assertFalse(spec["artApproved"])

    attrs = {
        f"test_{base}_native_output_contract": make_native_tests,
        "__module__": f"{base}.module",
    }
    return type(f"Test{base.capitalize()}", (unittest.TestCase,), attrs)