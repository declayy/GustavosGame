# House native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is a repaired small shelter: patched cabin with roof, stove vent, crate stoop.
- T2 adds the shelter porch: canopy frame, bench, firewood stack.
- T3 establishes the permanent dwelling: closed upper floor, chimney, shuttered windows.
- T4 adds the first wing: side room with own roof and joint, courtyard fence.
- T5 adds the eaves band and second windows: the house reads two-storey.
- T6 closes the courtyard: gallery floor over the yard, light row, gate.
- T7 adds the supply floor: attic storey with dormer, second vent, water butt.
- T8 adds the service tract: rear utility rooms, parapet, light bank over the stair.
- T9 nearly seals the shell: side bands, vents, sealed gable edges and cap.
- T10 tops the resilient housing complex with roof terraces: stepped block, pergola
  beams, chimney pots, warm windows, staying clearly below the HQ and never reading
  as command tower, barracks, lab or second HQ.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004
  model (`lowerThanSameTierHeadquarters: true`; T10 3.720 < HQ 5.480).
- Minimum adjacent normalized RGB RMS is `0.02865` (above the 0.0189 baseline and the
  0.025 family target).
- Alpha extrema valid in every tier.

## Visual caution flags (for the approval check)

- No builder rework needed: all transitions above 0.025 on the first render.
- Warm windows are deliberately sparse: inhabited but blackout-conscious - the house
  must not outshine the HQ at night.

The candidate package is isolated in `revisions/r001/runtime-candidate`. It is not loaded by
Unity until an import and approval are confirmed.

## Installation (pending)

- Awaiting user visual/art approval of the native r001 set. Baseline will be preserved once
  in `art/production/buildings-s-tier/House/baseline/` at install time.
- After approval: copy ten `runtime-candidate` PNGs into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/` preserving existing `.meta`
  GUIDs, then set `artApproved`/`runtimeInstalled` and re-verify hashes.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.
