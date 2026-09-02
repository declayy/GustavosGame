# Barracks native r002 review

Status: **verified runtime candidate, not installed, awaiting art approval**

## Result

- T1 is a small salvaged bunk shelter with open muster space and unfinished expansion points.
- T3 replaces the provisional hut with a permanent horizontal dormitory and wash block.
- T4 adds the right drill hall; T5 adds the distinct left armory and readiness wing.
- T6 creates the professional company block; T7 fortifies circulation and utilities.
- T8 adds the broad multi-company dormitory bar; T9 closes the watch circulation.
- T10 becomes a fortress garrison with a wide final hall, entrance bastions, roof defense walk
  and visible side bunk bays without becoming an HQ-style command tower.

## Verified

- Ten 1024 x 1024 RGBA sprites with true transparency.
- Fixed 112 PPU camera profile, no auto-fit or per-tier zoom.
- Maximum projection error: `0.00020142613414009247` pixels.
- Every tier remains within 3 x 3 and lower than the same-tier HQ r004 model.
- Every adjacent pair is measurably distinct; minimum normalized RGB RMS is
  `0.026488164636071152`.
- All 20 active Barracks PNG and meta files remain byte-for-byte unchanged.

The candidate package is isolated in `runtime-candidate`. It is not loaded by Unity.
