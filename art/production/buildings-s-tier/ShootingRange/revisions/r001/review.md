# ShootingRange native r001 review

Status: **installed, visually approved, awaiting in-game import check (runtimeReview offen)**

## Result

- T1 is a small open earth lane with low guard rails, a simple timber-and-earth back-stop,
  free firing line and a workbench; much of the 3 x 3 footprint stays unused.
- T2 adds the permanent lane edge, low side baffles, a fixed target rack and a low
  planned-stand frame around the open lane.
- T3 builds the first covered firing stand with roof, side walls, opening void and ammo
  bench; the original lane and simple back-stop remain readable.
- T4 adds the distinct right-side function wing with ammo rack and maintenance table;
  the left side stays open.
- T5 closes in the corridor with the left lane-wall and adds distance boards on the lane.
- T6 splits the lane into two target zones with the cross-zone baffle and gives the
  back-stop a steel edge and heavy stanchions.
- T7 raises both side screens and the stand walls into tall armored baffles with strong
  stanchions; the central two-zone lane stays readable.
- T8 replaces the open wing with a secured ammo-and-maintenance house with heavy corners,
  roll door and vents, forming a training facility front.
- T9 turns the back-stop into the massive armored impound block with stanchions and armored
  backing; the contour nearly closes.
- T10 becomes the legendary armored training complex: enclosing side armor, raised stand,
  lifted cross-zone baffle and a proportionate impound crown with work beacons, staying
  clearly below the HQ and never reading as a barracks.

## Verified (verification.json)

- Ten 1024 x 1024 RGBA sprites with true transparency (opaque alpha 0/255 present in every tier).
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier lies within 3 x 3 (`footprintWorld [3,3]`) and lower than the same-tier HQ r004
  model (`lowerThanSameTierHeadquarters: true`; T10 4.330 < HQ 5.480).
- Minimum adjacent normalized RGB RMS is `0.01892822694151731` (T3 -> T4).
- All 20 active ShootingRange PNG and meta files were byte-for-byte unchanged before install;
  all `.meta` files remain unchanged after install (verified against the preserved baseline).

## Visual caution flags (for the approval check)

- The weakest adjacent transition is T3 -> T4 (right function wing, RMS 0.0189). It is
  measurably distinct but subtle, consistent with the wing being intentionally lower than
  the stand roof.
- Alpha coverage grows steadily (T1 0.064 -> T10 0.155); early tiers keep much free
  footprint by design (open lane identity), so silhouette density ramps up late.

The installed candidate package is isolated in `revisions/r001/runtime-candidate`. It is not
loaded by Unity until an import is confirmed.

## Installation (2026-09-08)

- User granted visual/art approval for the native r001 set via the installation prompt.
- Baseline of the previous active runtime files was preserved once in
  `art/production/buildings-s-tier/ShootingRange/baseline/` (20 files + `manifest.txt` hash
  list) and never overwritten afterwards.
- The ten `runtime-candidate` PNGs were copied into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/`, preserving existing `.meta`
  GUIDs. Post-install hashes match the native manifest `tiers[].imageSha256` values for all
  10 tiers; no `.meta` file changed.
- `artApproved` and `runtimeInstalled` are now true in the native manifest, anchor report
  and candidate manifest.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.