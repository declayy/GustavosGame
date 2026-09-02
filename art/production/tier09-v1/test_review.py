import importlib.util
import math
import unittest
from pathlib import Path


MODULE_PATH = Path(__file__).with_name("review.py")
spec = importlib.util.spec_from_file_location("tier_review", MODULE_PATH)
review = importlib.util.module_from_spec(spec)
assert spec.loader is not None
spec.loader.exec_module(review)


class ReviewChecksTest(unittest.TestCase):
    def asset(self, minimum=(-1, 0, -1), maximum=(1, 2, 1), footprint=(2, 2)):
        return {"type": "Farm", "footprint": list(footprint), "boundsUnity": {"min": list(minimum), "max": list(maximum)}}

    def test_correct_bounds_pass(self):
        self.assertEqual(review.check_bounds(self.asset(), [2, 2], "Farm"), [])

    def test_nan_inf_and_wrong_dimensions_fail(self):
        self.assertTrue(review.check_bounds(self.asset(minimum=(math.nan, 0, 0)), [2, 2], "Farm"))
        self.assertTrue(review.check_bounds(self.asset(maximum=(1, 2, math.inf)), [2, 2], "Farm"))
        self.assertTrue(review.check_bounds({"boundsUnity": {"min": [0, 0], "max": [1, 1, 1]}}, [2, 2], "Farm"))

    def test_min_greater_than_max_fails(self):
        self.assertTrue(review.check_bounds(self.asset(minimum=(2, 0, 0), maximum=(1, 1, 1)), [2, 2], "Farm"))

    def test_footprint_escape_fails(self):
        self.assertTrue(review.check_bounds(self.asset(maximum=(1.1, 2, 1)), [2, 2], "Farm"))

    def camera(self, error=0.0):
        return {"framePixels": [1024, 1024], "pixelsPerWorldUnit": 112,
                "groundOriginPixelsFromTopLeft": [512, 768], "maxProjectionErrorPixels": error}

    def test_camera_valid_error_passes(self):
        self.assertEqual(review.check_camera(self.camera()), [])

    def test_camera_negative_nan_inf_and_threshold_fail(self):
        for error in (-1.0, math.nan, math.inf, 0.001):
            with self.subTest(error=error):
                self.assertTrue(review.check_camera(self.camera(error)))

    def hierarchy_assets(self):
        return [
            {"type": "Headquarters", "footprint": [4, 4], "boundsUnity": {"min": [0, 0, 0], "max": [0, 3, 0]}},
            {"type": "Farm", "footprint": [2, 2], "boundsUnity": {"min": [0, 0, 0], "max": [0, 2, 0]}},
        ]

    def test_hq_is_strictly_taller_and_larger(self):
        self.assertEqual(review.check_hq_hierarchy(self.hierarchy_assets()), [])

    def test_hq_hierarchy_rejects_equal_or_greater_height_and_area(self):
        assets = self.hierarchy_assets()
        assets[1]["footprint"] = [4, 4]
        assets[1]["boundsUnity"]["max"][1] = 3
        errors = review.check_hq_hierarchy(assets)
        self.assertTrue(any("height" in error for error in errors))
        self.assertTrue(any("area" in error for error in errors))


if __name__ == "__main__":
    unittest.main()
