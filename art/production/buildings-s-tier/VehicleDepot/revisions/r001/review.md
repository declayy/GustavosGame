# VehicleDepot native r001 review

Status: **installed, visually approved, awaiting in-game import check (runtimeReview offen)**

## Result

- T1 is a small open repair shelter with a single wide vehicle gate, spare posts and workbench.
- T2 adds the permanent gate wall, protective cheeks and low foundation frame.
- T3 closes the workshop core around the original shelter with repair plates kept at the gate.
- T4 builds the distinct low right-side service wing; T5 adds the different left-side storage wing.
- T6 raises a full hall level with the visible crane rail, ventilation housings and light band;
  both low wings remain attached below.
- T7 turns both wings into massive plated support tracts with deep recesses and strong pillars.
- T8 adds the second heavy roll-door bay front and gate house, forming a large vehicle yard.
- T9 adds the compact recovery crane stand above the rail and partial outer armor.
- T10 becomes the armored recovery and maintenance complex with heavy base, integrated mantle,
  two heavy gate fronts and a proportionate maintenance crown without becoming an HQ-style tower.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004 model
  (`lowerThanSameTierHeadquarters: true`; T6 crane rail 2.510 < HQ 2.525).
- Minimum adjacent normalized RGB RMS is `0.010134820592370765` (T7 -> T8).
- All 20 active VehicleDepot PNG and meta files remain byte-for-byte unchanged.

## Visual caution flags (for the approval check)

- The weakest adjacent transitions are T4 -> T5 (new left storage wing, RMS 0.0118) and
  T7 -> T8 (second gate front, RMS 0.0101). They are measurably distinct but subtle.
- Alpha coverage grows steadily (T1 0.068 -> T10 0.171); the low service and storage tracts add
  little silhouette area early, which matches the brief's horizontal-hall identity.

The candidate package is isolated in `revisions/r001/runtime-candidate`. It is not loaded by Unity.

## Installation (2026-09-08)

- User granted visual/art approval for the native r001 set via the installation prompt.
- Baseline of the previous active runtime files was preserved once in
  `art/production/buildings-s-tier/VehicleDepot/baseline/` (20 files + `manifest.txt` hash
  list) and never overwritten afterwards.
- The ten `runtime-candidate` PNGs were copied into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/`, preserving existing `.meta`
  GUIDs. Post-install hashes match the native manifest `tiers[].imageSha256` values for all
  10 tiers; no `.meta` file changed.
- `artApproved` and `runtimeInstalled` are now true in the native manifest and anchor report.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.