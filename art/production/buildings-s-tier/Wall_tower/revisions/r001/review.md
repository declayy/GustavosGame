# Wall_tower native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is a small platform: four posts, plank deck, ladder, warning pennant.
- T2 adds the strut ring and cross braces.
- T3 closes the shaft base with boards and a lamp.
- T4 adds the superstructure: cabin floor with railing.
- T5 adds the side partnered posts and equipment shelf.
- T6 adds the protected stand: roofed cabin, searchlight, walkway bridges at
  walkway height toward x=+-1.50.
- T7 raises the shaft with a second band and reinforced feet.
- T8 cuts the embrasure ring: parapet with firing slits, hooded vents.
- T9 adds the crown band with corner beacons.
- T10 sets the massive integrated crown: cap house, hood, beacon mast - a tower that
  terminates sightlines without rivalling the HQ.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites, alpha 0/255 every tier. 112 PPU, Pivot (0.5, 0.25),
  max projection error `0.00020142613414009247` px.
- Footprint within 3 x 3, y >= 0, lower than same-tier HQ r004 (T10 4.000 < 5.480).
- Minimum adjacent normalized RGB RMS `0.05113` (strongest of all 17 families).

## Installation (pending)
Awaiting visual approval. Baseline in `Wall_tower/baseline/` at install time, then copy
ten `runtime-candidate` PNGs preserving `.meta` GUIDs.

## Remaining
Unity import check. Bridge-to-walkway alignment must be confirmed in-game.
