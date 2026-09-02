# Visual Quality Audit

Dieser Bericht trennt Dateivollständigkeit von sichtbarer Produktionsqualität.
Die Bilder wurden als Reihen und in der Weltansicht beurteilt; `runtimeVerified` bleibt false, weil kein Unity-Editor verfügbar ist.

## Base-Außenansichten — B-

Status: **needs-premium-pass**

Befunde:
- The native S-pass row is installed as an intermediate 2K set with distinct T2–T10 silhouettes, a clear HQ focal point, gatehouse, watchtowers and tier-dependent defenses.
- It still reads as a low-poly diorama at close inspection: wall faces are broad and the perimeter lacks authored damage, decals and faction marks.
- T10 is materially stronger than T1, but its detail density is still below the champion/zombie reference quality.
- At map zoom, small support structures and props disappear; the silhouette carries the scene and needs stronger large-scale landmarks.

Erforderlich: Add authored damage, decals and two or three unmistakable faction landmarks per tier, then run the Unity import and world-map acceptance pass.

## Gebäude T1-T10 — C

Status: **needs-style-pass**

Befunde:
- Tier progression is structurally present and HQ is the largest building.
- HQ still reads as a pale office tower with repeated windows instead of a brutal endgame command fortress.
- Most rows use box-heavy silhouettes and rely on small windows for detail; damage, cables, signage and asymmetry are sparse.
- The building family is more coherent than the base exterior, but it does not yet match the painterly quality of the character art.

Erforderlich: Give each family a material and silhouette pass; rebuild HQ T8-T10 around stepped armored masses, a dominant command bridge and readable dark/rust contrast.

## Units — D

Status: **replacement-required**

Befunde:
- Generated T1/T2 units have a strong isolated-painting finish.
- T3-T10 are native fallback renders: tiny block primitives with limited anatomy, armor breakup and vehicle identity.
- The same category therefore changes style abruptly after T2; this is visible in a single roster screen.
- Tank and vehicle silhouettes are not yet distinctive enough for ten readable tiers.

Erforderlich: Replace native-fallback rows with authored high-detail sprites or a substantially richer 3D render pass before calling the unit set final.

## Zombies — A-

Status: **art-direction-pass**

Befunde:
- Strong silhouettes, readable escalation and transparent cutouts.
- Painterly detail is visibly ahead of buildings and native units, creating a style mismatch.
- A final pass should unify outline/lighting language with the rest of the roster.

Erforderlich: Keep the silhouettes, then harmonize palette, rim light and shadow treatment after the building/unit replacement pass.

## Champions — A-

Status: **art-direction-pass**

Befunde:
- Portraits are the strongest finished-looking assets and have clear role silhouettes.
- Their painterly portrait treatment is not yet shared by the low-poly building/unit rows.

Erforderlich: Use these portraits as the visual quality bar and derive a shared palette, edge and lighting guide.

## Terrain — B+

Status: **usable-with-props**

Befunde:
- Material values and texture contrast read well at ground scale.
- The world still lacks enough debris, decals, vegetation and landmark props to ground the simple base geometry.

Erforderlich: Keep the textures; add a small reusable prop/decal library and scatter it around bases and roads.

## Reihenfolge der Überarbeitung

1. Base-Außenansichten als eigenständige Festungsarchitektur neu komponieren.
2. Native Unit-Fallbacks ersetzen; T1/T2 als Qualitätsreferenz verwenden.
3. HQ T8-T10 und danach die übrigen Gebäudefamilien mit Material- und Silhouettenpass überarbeiten.
4. Props/Decals ergänzen und anschließend Unity-Weltansicht mit festem Kamera-Setup prüfen.
5. Die 170 Einzelwerte und die Kontaktübersicht in `art/production/building-quality-audit.json` und `building-quality-contact-sheet.png` vor jeder S-Freigabe prüfen.
