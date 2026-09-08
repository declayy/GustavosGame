# Headquarters native r004 review

Status: **installed, visually approved, awaiting in-game import check (runtimeReview offen)**

## What changed after r003

- T5 now adds a camera-visible communications mast, receiver array and directional
  dish on the front half of its communications wing.
- The array persists through T10 and keeps a consistent functional identity.
- T10 uses dark armored raking pylons rather than the visually pale r003 treatment.

## Verified

- Ten 1024 x 1024 RGBA sprites with real transparent backgrounds.
- Fixed `unity-ortho-30-minus45-v1` camera and 112 pixels per world unit.
- Maximum projection error: `0.00020142613414009247` pixels.
- No auto-fit, auto-crop or per-tier zoom.
- All geometry stays within the common 4 x 4 world footprint and image frame.
- All adjacent tiers are raster-distinct; minimum normalized RGB RMS difference is
  `0.014630970358504278` for T4 to T5.
- Alpha coverage grows from `0.09858417510986328` at T1 to
  `0.27721118927001953` at T10.
- All 20 active Unity HQ files remain byte-for-byte identical to the render baseline.

## Installation (2026-09-08)

- User granted visual/art approval for the r004 native set via the installation prompt.
- Baseline of the previous active runtime files was preserved once in
  `art/production/buildings-s-tier/Headquarters/baseline/` (20 files + `manifest.txt` hash
  list) and never overwritten afterwards.
- The ten `runtime-candidate` PNGs were copied into
  `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/`, preserving existing `.meta`
  GUIDs. Post-install hashes match the manifest `tiers[].imageSha256` values for all 10 tiers.
- `artApproved` and `runtimeInstalled` are now true in the native manifest.

## Remaining before family completion

- In-game import check (Unity): correct tier assignment, ground contact, sorting/overlap,
  selection and neighbour placement at levels 1/3/4 and 27/28/30.

## Approval boundary

The user's “Ja ich glaube das ist okay” approved the HQ direction and power curve.
Installation of the native r004 files was explicitly approved on 2026-09-08; therefore
`artApproved` and `runtimeInstalled` are true. The Unity in-game runtime check
(`runtimeReview`) remains open and is not claimed as passed.
