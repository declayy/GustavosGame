# Sawmill native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is an open saw table: trestle table, circular blade disc, log pile and much free
  footprint.
- T2 adds the frame saw: timber gate frame over the table with blade guide.
- T3 establishes the permanent saw block: closed shed with roof, blade housing and
  dust chute.
- T4 adds the distinct cutting line: outfeed bed with rollers, gantry posts, gantry
  beam with warning stripe and a hanging saw blade with hub.
- T5 adds the stack wing: timber stack house with tarp cover and cut-face row.
- T6 grows into a full saw hall: roofed hall over table and line, skylight strip.
- T7 guards the plant with heavy timber corners, hazard bands and a dust exhaust.
- T8 dominates with the sorting zone: sorting rakes, graded stack rows, tall cabin.
- T9 nearly seals the shell: side boards, corner posts, sealed gable edges and cap.
- T10 tops the mechanised sawmill with infeed plus guard store: raised infeed bridge,
  covered log store, staying clearly below the HQ and never reading as steelworks,
  residence or second HQ.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004
  model (`lowerThanSameTierHeadquarters: true`; T10 3.630 < HQ 5.480).
- Minimum adjacent normalized RGB RMS is `0.01907` (above the 0.0189 baseline by 0.0002;
  below the 0.025 family target - documented honestly).
- Alpha extrema valid in every tier.

## Visual caution flags (for the approval check)

- T3 -> T4 needed a builder pass (first 0.0185, low outfeed bed): fixed with warning
  stripe, hanging blade and hoist (now 0.0191). Margin over baseline is thin; keep the
  hanging blade - it carries the transition.
- Wood vs SteelMill: timber browns, canvas tarps and cut faces, no molten glow anywhere -
  the sawmill reads dry/carpentered against the hot steelworks.

The candidate package is isolated in `revisions/r001/runtime-candidate`. It is not loaded by
Unity until an import and approval are confirmed.

## Installation (pending)

- Awaiting user visual/art approval of the native r001 set. Baseline will be preserved once
  in `art/production/buildings-s-tier/Sawmill/baseline/` at install time.
- After approval: copy ten `runtime-candidate` PNGs into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/` preserving existing `.meta`
  GUIDs, then set `artApproved`/`runtimeInstalled` and re-verify hashes.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.
