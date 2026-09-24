import sys, unittest
from pathlib import Path
FAMILIES = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(FAMILIES))
from family_contract import tier_spec_case

TestWarehouseTierSpec = tier_spec_case(
    "Warehouse",
    source_dir=Path(__file__).resolve().parent,
    silhouette_keywords=("warehouse", "logistics"),
    forbidden_keywords=("never",),
    max_tier10_height_world=5.0,
)

if __name__ == "__main__":
    unittest.main()
