# Hospital native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is a converted triage station with a wide and low canopy, a treatment bench, a small
  generator pair and medical boxes; much of the 3 x 3 footprint stays clear.
- T2 adds the fixed admission porch with waiting space, closed side and the first fully
  enclosed treatment room behind the canopy.
- T3 establishes the pale treatment core: the closed operating bay with wall cut-off, the
  glass window band and corner bracing make it read as a fixed clinic block.
- T4 adds the distinct right isolation/sanitation wing with sealed windows, vent stack and
  supply trunk; the treatment core stays dominant.
- T5 completes the two-flank clinical base with the left ward wing and its repeating
  window rows; the clinic silhouette opens into a shallow U.
- T6 expands operations: the raised operating floor, ceiling light row, service paving and
  bedload ramps form a working clinic court.
- T7 fortifies the base with heavy corner shields, an armored base band and a redundant
  energy/utility module with trunk; the plant reads as crisis-proof.
- T8 dominates the block: the wings are thickened, the main facade is secured with
  mullions, an operating light bank and work lights are mounted, and a supply annex with
  roof is attached.
- T9 nearly seals the shell: left/right armor bands, heavy wing corners, connected supply
  risers and a sealed cap band close the contour.
- T10 tops the fortress-clinic with an integrated crown: stepped plinth stack, light row,
  tract corner pillars and work beacons, staying clearly below the HQ and never reading as
  living quarters or a barracks.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004
  model (`lowerThanSameTierHeadquarters: true`; T10 3.490 < HQ 5.480).
- Minimum adjacent normalized RGB RMS is `0.03170638023402884` (above the 0.0189 baseline).
- Alpha extrema valid in every tier.

## Visual caution flags (for the approval check)

- The weakest adjacent transition is the early core curve T3 -> T4 -> T5 (RMS 0.0317):
  the wing phases stay lower than the treatment core roof by design, so vertical growth is
  carried by the crown later. Silhouette density is intentional: open clinic court early,
  fortress crown late.
- T4/T5 keep the same max height as T3 (1.910): the growth in those steps is horizontal
  (the two wings), not vertical - consistent with the clinic widening before fortifying.

The candidate package is isolated in `revisions/r001/runtime-candidate`. It is not loaded by
Unity until an import and approval are confirmed.

## Installation (pending)

- Awaiting user visual/art approval of the native r001 set. Baseline will be preserved once
  in `art/production/buildings-s-tier/Hospital/baseline/` at install time.
- After approval: copy ten `runtime-candidate` PNGs into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/` preserving existing `.meta`
  GUIDs, then set `artApproved`/`runtimeInstalled` and re-verify hashes.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.