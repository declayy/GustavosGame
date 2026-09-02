# Headquarters native r003 review

Status: **technically valid draft, rejected as final art**

## Verified

- Ten native Blender renders exist at 1024 x 1024 RGBA.
- All tiers use the fixed `unity-ortho-30-minus45-v1` camera with no auto-fit.
- Maximum measured projection error: `0.00020142613414009247` pixels.
- Geometry remains inside the shared 4 x 4 world footprint and inside the frame.
- The active Unity Headquarters sprites were not changed.
- T1 reads as a small improvised command shelter; T10 is dramatically larger.

## Visual rejection reasons

- T4 and T5 are too similar at contact-sheet and likely gameplay size because the
  T5 communication system is hidden by the core from the fixed camera angle.
- T10 has the correct scale but its new outer pylons need the dark armor treatment
  used by the rest of the endgame silhouette.
- This revision is therefore neither art-approved nor runtime-ready.

## Required r004 correction

- Move the T5 communication identity to a visible roof/front position and give it
  a coherent mast/dish cluster that persists through later tiers.
- Preserve every camera, scale, pivot, alpha and footprint invariant.
