# Wall_straight native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is a timber barricade: palisade teeth, barbed wire strands, warning boards.
- T2 adds timber A-frame bracing with walers and warning bands.
- T3 adds the south access ramp and two bright wall lamps; full stone parapet.
- T4 adds the massive concrete core band with hazard striping.
- T5 adds the north shell with deck and anchor-bolt rows.
- T6 fits the walkway: railing posts, top/mid rails, lamps, crest shields.
- T7 adds the south access stair (6 steps, nosings, stringers, lit head).
- T8 skins both faces with steel armour plates, chevrons and bolt rows.
- T9 adds the crown band with pilaster strips and a signal beacon.
- T10 terminates the run with massive joint heads (0.5 x 0.9 pillars, caps, bands,
  beacons, banners) docking toward corner/gate/tower.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites, alpha 0/255 every tier. 112 PPU, Pivot (0.5, 0.25),
  `unity-ortho-30-minus45-v1`, max projection error `0.00020142613414009247` px.
- Footprint within 3 x 3, y >= 0, lower than same-tier HQ r004 (T10 3.960 < 5.480).
- Minimum adjacent normalized RGB RMS `0.02998` (above baseline and 0.025 target).

## Builder fixes during render
- T10 joint heads moved inward (x +-1.20, faces at +-1.45) to respect the render bound.
- Armour belt narrowed to 2.90, stair stringers shortened, access ramp shifted inward,
  stair head lamp lowered - all to stay within footprint and heightWorld + 0.08.

## Installation (pending)
Awaiting visual approval. Baseline in `Wall_straight/baseline/` at install time, then copy
ten `runtime-candidate` PNGs preserving `.meta` GUIDs.

## Remaining
Unity import check (tier assignment, ground contact, sorting, neighbour placement).
