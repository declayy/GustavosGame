# Headquarters r004 runtime candidate

This directory is outside Unity's `Assets` tree. Nothing here is loaded by the
game yet.

The ten PNG files already use the final runtime filenames. They must only replace
the matching active PNGs after explicit visual approval. The existing Unity
`.meta` files must be preserved so their GUIDs remain stable.

Required Unity importer values:

- texture: Sprite (2D and UI), Single
- sRGB: enabled
- alpha is transparency: enabled
- mipmaps: disabled
- pixels per unit: 112
- pivot: custom `(0.5, 0.25)`
- wrap mode: Clamp
- filter mode: Bilinear
- maximum texture size: at least 1024

Source: `../native/Headquarters_progression_r004.blend`

