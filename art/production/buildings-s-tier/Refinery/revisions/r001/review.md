# Refinery native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is an open fuel preparation yard: drum rows, hand pump, drip tray and much free
  footprint.
- T2 adds tank protection: bund walls around the first drums and a warning frame.
- T3 establishes the permanent process core: closed still house with roof, first
  vertical tank and feed lines.
- T4 adds the distinct pipe bridge: bundled lines on trestles crossing the yard.
- T5 adds the settling wing: open basin with crude surface, day vessel on saddles
  and feed lines.
- T6 grows into a full process plant: tall process vessel with platform, rails and
  ladder plus a front pipe manifold with valves and lamp bar.
- T7 secures the plant with heavy containment corners, hazard bands and a second
  exhaust with cross duct.
- T8 dominates with twin tanks: two large domed tanks flanking the core.
- T9 nearly seals the shell: side bands, pilasters, sealed gable edges and cap band.
- T10 tops the armoured refinery with an integrated compression block: stepped plinth
  stack, short thick vents, secured entrances, staying clearly below the HQ and never
  reading as steelworks furnace, pipe jungle, residence or second HQ.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004
  model (`lowerThanSameTierHeadquarters: true`; T10 4.060 < HQ 5.480).
- Minimum adjacent normalized RGB RMS is `0.02067` (above the 0.0189 baseline; below the
  0.025 family target - documented honestly).
- Alpha extrema valid in every tier.

## Visual caution flags (for the approval check)

- T5 -> T6 needed a builder pass (first 0.0155, vessel hidden back-left): fixed with a
  front pipe manifold, valves, lamp bar and sight glass (now 0.0278). Weakest transition
  is now T4 -> T5 (0.0207, basin + day vessel at the yard edge).
- Tanks vs SteelMill: closed domed cylinders with hazard bands, never glowing furnace
  mouths or slag - the refinery reads cool/technical against the hot steelworks.

The candidate package is isolated in `revisions/r001/runtime-candidate`. It is not loaded by
Unity until an import and approval are confirmed.

## Installation (pending)

- Awaiting user visual/art approval of the native r001 set. Baseline will be preserved once
  in `art/production/buildings-s-tier/Refinery/baseline/` at install time.
- After approval: copy ten `runtime-candidate` PNGs into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/` preserving existing `.meta`
  GUIDs, then set `artApproved`/`runtimeInstalled` and re-verify hashes.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.
