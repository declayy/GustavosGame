# Farm native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is a protected bed area: two bed rows with dusty crops, tool crate, tarp pile.
- T2 adds irrigation: third bed row, header tank on legs with warning band, mains,
  drip lines, trough and a sprinkler mast with pennants.
- T3 adds the tool shed: closed shed with roof, door void, eave light, compost bins,
  potting bench.
- T4 adds the distinct greenhouse: post frame with glass walls and roof, inner beds,
  door frame, ridge light.
- T5 adds the second wing: cold frames with soil and glass lids plus a canvas
  windbreak wall with stripe and a hoophouse ridge light.
- T6 grows into a twin-canopy farm: canopy posts, tarp roof, light row and drip lines
  over the beds.
- T7 adds silo and fence: feed silo, paddock fence, second lamp.
- T8 adds water treatment: treatment tank, filter beds, pipe run.
- T9 adds the store barn: closed barn with roof, crate rows, loft hatch.
- T10 tops the self-sufficient food plant with hall plus silo: stepped hall block,
  greenhouse crown, silo pair, staying clearly below the HQ and never reading as
  green idyll, residence, factory or second HQ.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004
  model (`lowerThanSameTierHeadquarters: true`; T10 3.235 < HQ 5.480).
- Minimum adjacent normalized RGB RMS is `0.01991` (above the 0.0189 baseline).
- Alpha extrema valid in every tier.

## Visual caution flags (for the approval check)

- T1 -> T2 and T4 -> T5 needed builder passes (first 0.0166/0.0159, low pipes and cold
  frames): fixed with sprinkler mast + pennants (now 0.0199) and windbreak wall +
  hoophouse light (now 0.0542). Farm stays the lowest family by design (T10 3.24).
- Dusty crops, soil browns and canvas - no lush green: the farm reads survivalist,
  not idyllic.

The candidate package is isolated in `revisions/r001/runtime-candidate`. It is not loaded by
Unity until an import and approval are confirmed.

## Installation (pending)

- Awaiting user visual/art approval of the native r001 set. Baseline will be preserved once
  in `art/production/buildings-s-tier/Farm/baseline/` at install time.
- After approval: copy ten `runtime-candidate` PNGs into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/` preserving existing `.meta`
  GUIDs, then set `artApproved`/`runtimeInstalled` and re-verify hashes.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.
