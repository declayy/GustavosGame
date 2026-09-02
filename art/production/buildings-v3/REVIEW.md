# Buildings v3 Review

Status: **candidate only; not installed**.

The reversible raster pass preserves the active camera, dimensions, alpha and
filenames and adds a shared outline, shadow, grain and faction accent treatment.
It is not an S-tier replacement: the visual review found that the existing
low-poly geometry remains the limiting factor, while global raster accents can
look artificial on walls and small structures. The active runtime therefore
continues to use `Codebereich/Client/Assets/Resources/Apocalypse/Buildings`.

Next production step: rebuild each family at the source-geometry level with a
distinct primary silhouette, authored materials, damage language and readable
T8–T10 landmarks, then run the deep audit again before deployment.
