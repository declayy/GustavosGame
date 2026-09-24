import sys, unittest
from pathlib import Path
FAMILIES = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(FAMILIES))
from family_contract import native_spec_case

TestSteelMillNativeContract = native_spec_case(
    "SteelMill",
    source_dir=Path(__file__).resolve().parent,
    max_tier10_height_world=4.30,
    required_silhouette=("steel", "furnace", "casting"),
    forbidden_silhouette=("hq",),
)

if __name__ == "__main__":
    unittest.main()
