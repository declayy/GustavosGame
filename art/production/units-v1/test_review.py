import unittest
from pathlib import Path

from review import validate, OUT

class UnitReviewTest(unittest.TestCase):
    def test_all_thirty_assets_exist(self):
        self.assertEqual(len(list(OUT.glob("unit_*_t*.png"))), 30)

    def test_validation_passes(self):
        self.assertEqual(validate(), 0)

if __name__ == "__main__":
    unittest.main()
