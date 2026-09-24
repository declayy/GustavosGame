# Embassy native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is a modest negotiation outpost: open parley pavilion with awning, parley table,
  crate seats and a gate marker; much of the 3 x 3 footprint stays clear.
- T2 adds the first closed reception cell and a canopy frame over the parley court.
- T3 establishes the permanent reception hall: closed roof, reception counter, sealed
  windows and an anchored entry.
- T4 adds the distinct protection chamber with sealed shutters and a document store;
  the opposite side stays open.
- T5 completes the first two-flank diplomacy shape with the council wing and its
  repeating window rows.
- T6 grows wings and core into a full embassy: reception gallery, light row, sealed
  service court with ramps.
- T7 fortifies the compound with heavy guard corners, a sealed base band and a
  redundant utility module; the reception core stays dominant.
- T8 dominates the block: broadened wings, secured entrance facade with mullions,
  a dominant reception light bank and a connected archive annex.
- T9 nearly seals the shell: left/right guard bands, heavy corner pilasters, sealed
  gable edges and a sealed cap band close the contour.
- T10 tops the representative diplomacy centre with an integrated crown: stepped
  plinth stack, flat diplomat cupola, light row and work beacons, staying clearly
  below the HQ and never reading as palace, barracks or second HQ.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004
  model (`lowerThanSameTierHeadquarters: true`; T10 4.070 < HQ 5.480).
- Minimum adjacent normalized RGB RMS is `0.02700` (above the 0.0189 baseline).
- Alpha extrema valid in every tier.

## Visual caution flags (for the approval check)

- The weakest adjacent transition is T4 -> T5 (RMS 0.0270): the protection chamber
  phase grows horizontally (council wing) before the T6 gallery adds the next
  vertical step - consistent with the compound widening before rising.
- The T10 cupola is deliberately flat: representative but never a command tower or
  palace dome.

The candidate package is isolated in `revisions/r001/runtime-candidate`. It is not loaded by
Unity until an import and approval are confirmed.

## Installation (pending)

- Awaiting user visual/art approval of the native r001 set. Baseline will be preserved once
  in `art/production/buildings-s-tier/Embassy/baseline/` at install time.
- After approval: copy ten `runtime-candidate` PNGs into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/` preserving existing `.meta`
  GUIDs, then set `artApproved`/`runtimeInstalled` and re-verify hashes.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.
