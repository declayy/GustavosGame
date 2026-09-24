# ResearchLab native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is a sealed laboratory container with a single analysis bench, sample crates
  and a compact filter unit; much of the 3 x 3 footprint stays clear.
- T2 adds the second sealed bench cell with a gated airlock passage and an
  expansion scaffold.
- T3 establishes the permanent sealed lab core: closed roof, central analysis
  bench, compact filter rail and revolving airlock entry.
- T4 adds the distinct sample/quarantine chamber with sealed windows and a
  separate reagent store; the opposite side stays open.
- T5 completes the first two-flank lab shape with the second analysis wing and
  its repeating window rows.
- T6 grows wings and core into a full laboratory: expanded analysis floor, light
  row, sealed service court with cart ramps.
- T7 fortifies the plant with heavy containment corners, a sealed base band and
  a redundant filter/energy module; the clean lab core stays dominant.
- T8 dominates the block: broadened wings, secured entrance facade with mullions,
  a dominant analysis light bank and a connected reagent annex.
- T9 nearly seals the shell: left/right filter bands, heavy exhaust pilasters,
  sealed gable edges and a sealed cap band close the contour.
- T10 tops the high-security laboratory with an integrated crown: stepped plinth
  stack, analysis tower tiers, light row, work beacons and a dual filter crown,
  staying clearly below the HQ and never reading as residence, barracks, factory
  or second HQ.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004
  model (`lowerThanSameTierHeadquarters: true`; T10 4.070 < HQ 5.480).
- Minimum adjacent normalized RGB RMS is `0.02882338465949005` (above the 0.0189 baseline
  and the 0.025 family target).
- Alpha extrema valid in every tier.

## Visual caution flags (for the approval check)

- The weakest adjacent transition is T2 -> T3 (RMS 0.0288): the open two-cell
  station closes into the sealed core; roof and filter rail change the silhouette
  at once by design.
- T3 filter rail was reduced to a compact rail (builder fix) so T3 stays within
  its 1.95 heightWorld + tolerance; the analysis crown later carries vertical growth.
- T4/T5 growth is horizontal (sample chamber, second wing) before the T6 analysis
  floor adds the next vertical step - consistent with the lab widening before rising.

The candidate package is isolated in `revisions/r001/runtime-candidate`. It is not loaded by
Unity until an import and approval are confirmed.

## Installation (pending)

- Awaiting user visual/art approval of the native r001 set. Baseline will be preserved once
  in `art/production/buildings-s-tier/ResearchLab/baseline/` at install time.
- After approval: copy ten `runtime-candidate` PNGs into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/` preserving existing `.meta`
  GUIDs, then set `artApproved`/`runtimeInstalled` and re-verify hashes.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.
