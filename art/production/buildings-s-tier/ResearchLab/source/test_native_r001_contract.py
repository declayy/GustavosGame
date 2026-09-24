import sys, unittest
from pathlib import Path
FAMILIES = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(FAMILIES))
from family_contract import native_spec_case

TestResearchLabNativeContract = native_spec_case(
    "ResearchLab",
    source_dir=Path(__file__).resolve().parent,
    max_tier10_height_world=4.45,
    required_silhouette=("research", "laboratory", "filter"),
    forbidden_silhouette=("hq",),
)

if __name__ == "__main__":
    unittest.main()