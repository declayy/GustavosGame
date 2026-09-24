# Warehouse native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is a roofed storage yard: open canopy, pallet stacks, a hand cart and much free
  footprint.
- T2 adds the loading ramp with rails and the first closed store cell.
- T3 establishes the permanent storage hall: closed roof, shelf rows, sealed windows
  and an anchored gate.
- T4 adds the distinct rack rows with labelled bays and a goods office; the opposite
  side stays open.
- T5 completes the first two-flank logistics shape with the second rack wing and its
  repeating bay frames.
- T6 grows hall and wings into a full depot: support truss, skylight strip, sealed
  service yard with ramps.
- T7 fortifies the plant with heavy corner guards, a sealed base band and a redundant
  handling module; the storage hall stays dominant.
- T8 dominates the block: high-bay racks, secured dispatch facade, loading light bank
  and a connected packing annex.
- T9 nearly seals the shell: left/right hall bands, heavy corner posts, sealed gable
  edges and a sealed cap band close the contour.
- T10 tops the logistics centre with an integrated crane hall: stepped plinth stack,
  travelling crane bridge, light row and work beacons, staying clearly below the HQ
  and never reading as factory, barracks or second HQ.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004
  model (`lowerThanSameTierHeadquarters: true`; T10 3.950 < HQ 5.480).
- Minimum adjacent normalized RGB RMS is `0.02354` (above the 0.0189 baseline; below the
  0.025 family target - documented honestly, see round-1 findings).
- Alpha extrema valid in every tier.

## Visual caution flags (for the approval check)

- The weakest adjacent transition is T4 -> T5 (RMS 0.0235): the rack phase grows
  horizontally (second wing) before the T6 truss adds the next vertical step.
- Warehouse stays the lowest family of the block (T10 3.95): logistics mass without
  vertical dominance - intended, so HQ keeps the skyline.

The candidate package is isolated in `revisions/r001/runtime-candidate`. It is not loaded by
Unity until an import and approval are confirmed.

## Installation (pending)

- Awaiting user visual/art approval of the native r001 set. Baseline will be preserved once
  in `art/production/buildings-s-tier/Warehouse/baseline/` at install time.
- After approval: copy ten `runtime-candidate` PNGs into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/` preserving existing `.meta`
  GUIDs, then set `artApproved`/`runtimeInstalled` and re-verify hashes.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.
