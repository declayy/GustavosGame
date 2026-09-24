# SteelMill native r001 review

Status: **candidate, awaiting visual approval (not installed)**

## Result

- T1 is an open melt spot: small furnace mouth with glow, hand crane, slag tub and
  much free footprint.
- T2 adds the furnace mantle with exhaust stack and a first ingot bed.
- T3 establishes the permanent furnace core house: closed roof, glowing furnace mouth,
  core exhaust and a long slag runner.
- T4 adds the distinct casting hall with hall mouth, ingot molds, crane rail and
  transfer line; the opposite side stays open.
- T5 completes the first two-flank steel shape with the beam wing (rolled beams,
  wing exhaust, glow strip, hazard band) plus a front charging crane with hook block
  and a glowing front slag channel.
- T6 grows core and wings into a full two-line melt shop: melting floor, charge light
  row, second crucible with tap glow, service paving.
- T7 shields the plant with heavy heat-shield corners, hazard bands, a heat base band
  and a second exhaust with cross duct.
- T8 dominates the block: blast furnace tower with top house and stack, tower glow
  slit, hall parapet and beam rack.
- T9 nearly seals the shell: side heat bands, exhaust pilasters, sealed gable edges,
  cap band and vent rank close the contour.
- T10 tops the controlled steelworks with an integrated crown: stepped plinth stack,
  crown furnace house, tapping glow gallery, light row and work beacons, staying
  clearly below the HQ and never reading as sawmill, residence or second HQ.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004
  model (`lowerThanSameTierHeadquarters: true`; T10 4.290 < HQ 5.480).
- Minimum adjacent normalized RGB RMS is `0.02184` (above the 0.0189 baseline; below the
  0.025 family target - documented honestly, see round-1 findings).
- Alpha extrema valid in every tier.

## Visual caution flags (for the approval check)

- T4 -> T5 needed two builder passes (first RMS 0.0089, invisible wing growth): fixed
  with wing exhaust + glow strip + hazard band + front charging crane + slag channel
  (now 0.0327). The weakest transition is now T1 -> T2 (0.0218, mantle + stack on the
  small melt spot).
- Molten-orange accents are deliberately the loudest of the block so far: steel must
  read hot against lab white, embassy stone and depot timber.

The candidate package is isolated in `revisions/r001/runtime-candidate`. It is not loaded by
Unity until an import and approval are confirmed.

## Installation (pending)

- Awaiting user visual/art approval of the native r001 set. Baseline will be preserved once
  in `art/production/buildings-s-tier/SteelMill/baseline/` at install time.
- After approval: copy ten `runtime-candidate` PNGs into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/` preserving existing `.meta`
  GUIDs, then set `artApproved`/`runtimeInstalled` and re-verify hashes.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.
