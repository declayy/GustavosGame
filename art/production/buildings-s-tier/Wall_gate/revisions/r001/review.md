# Wall_gate native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is a narrow passage: two timber cheeks, open leaves, raised portcullis hint.
- T2 adds the timber frame with head beam and warning plate.
- T3 closes the gatehouse base with keystone and lamps.
- T4 adds the double gate leaves with iron bands and studs.
- T5 adds corner posts with caps and side lamps.
- T6 adds the control room over the passage (opening stays walkable) with beacon.
- T7 adds the upper band and reinforced cheeks.
- T8 adds the sluice: machicolations, crenellation, pitch noses.
- T9 adds tower caps with beacons over both cheeks.
- T10 crowns the monumental gatehouse: stepped crown, warning light, banner - the
  0.9 x 0.7 passage along Z stays open and readable at every tier.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites, alpha 0/255 every tier. 112 PPU, Pivot (0.5, 0.25),
  max projection error `0.00020142613414009247` px.
- Footprint within 3 x 3, y >= 0, lower than same-tier HQ r004 (T10 4.140 < 5.480).
- Minimum adjacent normalized RGB RMS `0.03876` (strongest wall module).

## Installation (pending)
Awaiting visual approval. Baseline in `Wall_gate/baseline/` at install time, then copy
ten `runtime-candidate` PNGs preserving `.meta` GUIDs.

## Remaining
Unity import check. Passage readability must be confirmed in-game (0.9 wide).
