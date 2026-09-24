# Wall_corner native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is a staked corner: timber posts, wire, warning boards on both arms.
- T2 adds the timber corner truss binding both arms.
- T3 closes the corner core with roof and lamps.
- T4 adds the concrete corner kernel.
- T5 adds the second arm shelving and joint plates.
- T6 runs the walkway around the corner: railing, lamps, deck.
- T7 adds the corner stair and reinforced base.
- T8 plates the corner in armour with chevrons.
- T9 adds the crown band around both arms with beacon.
- T10 grows the corner tower approach: raised cap, corner beacon, banner - a heavy
  joint without weakness, docking to straight runs at x=-1.50 / z=+1.50.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites, alpha 0/255 every tier. 112 PPU, Pivot (0.5, 0.25),
  max projection error `0.00020142613414009247` px.
- Footprint within 3 x 3, y >= 0, lower than same-tier HQ r004 (T10 3.900 < 5.480).
- Minimum adjacent normalized RGB RMS `0.03324` (strongest of the straight/corner pair).

## Installation (pending)
Awaiting visual approval. Baseline in `Wall_corner/baseline/` at install time, then copy
ten `runtime-candidate` PNGs preserving `.meta` GUIDs.

## Remaining
Unity import check. Joint test against Wall_straight in round 3 (done analytically, see
`2026-09-08-findings-round3.md`).
