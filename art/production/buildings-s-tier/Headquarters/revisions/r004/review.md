# Headquarters native r004 review

Status: **verified runtime candidate, not installed, awaiting art approval**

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

## Approval boundary

The user's “Ja ich glaube das ist okay” approved the HQ direction and power curve.
It did not explicitly approve these later native r004 files. Therefore
`artApproved` and `runtimeInstalled` remain false.
