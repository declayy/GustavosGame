"""Tier-five building row, based on the reviewed Tier 4 source."""
import buildings_t4 as base
from tier_progression import make_recipes
RECIPES = make_recipes(base, 5)
