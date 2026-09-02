# Hauptquartier t1 – neuer visueller Entwurf

- Datum: 27.08.2026.
- Werkzeug: eingebautes Imagegen, kein CLI/API-Fallback.
- Datei: `Headquarters_t1_v1.png`.
- Zweck: erster neuer Gestaltungskandidat. Keine Freigabe und keine Unity-Laufzeitintegration.
- Keine Bildreferenzen aus dem verworfenen bisherigen Bestand verwendet.
- Technisch geprüft: PNG, 1254 × 1254 Pixel, RGBA, Alpha-Minimum 0 und Maximum 255.
- SHA-256: `3F984184F771B77491DA59BF41D68F37D0D94E5AF75684A2C1E34CFB5EF3BBA2`.
- Visuell geprüft: vollständiger Hauptbau mit Funkmast, erkennbarer Eingangszone, reparierten Materialien und warmen Fenstern. Der Entwurf wirkt wärmer als die angefragte kühle Palette; dies vor einer Serienproduktion beurteilen.
- Offene technische Prüfung: Der Alpha-Begrenzungsrahmen ist `(0, 17, 1177, 1254)`. Einzelne Alpha-Pixel reichen an den linken und unteren Bildrand; die im Prompt gewünschte umlaufende Reserve ist damit nicht vollständig erfüllt. Bodenpunkt, Randbereinigung und Übereinstimmung mit der tatsächlichen Spielkamera sind vor Verwendung zu prüfen. Keine Änderungen am generierten Original vorgenommen.
- Original bleibt zusätzlich unter dem Imagegen-Ausgabepfad erhalten.

## Vollständiger Generierungsprompt

```text
Use case: stylized-concept.
Asset type: a single isolated building sprite candidate for GustavosGame, a mobile post-apocalyptic settlement strategy game. This is the FIRST NEW VISUAL REFERENCE, not a modification or reproduction of previous placeholder images.
Primary request: create a beautifully crafted, readable level-one survivor headquarters, designed as a production-quality isometric game illustration. It must feel like an inhabited, resourceful survivor command post, with distinctive architecture rather than a generic box with repeated luminous windows.
Subject: a compact squat fortified command building assembled from weathered concrete, repaired corrugated steel and a small central rooftop observation/communications tower. Broad protected entrance facing the viewer, patched metal shutter, a few purposeful sandbags around the entrance, recognizable radio antenna, one small faded brick-red cloth flag. A modest attached utility room gives the silhouette asymmetry. One or two warm lit windows. Early settlement technology, no monumental palace, no skyscraper.
Style/medium: polished stylized realism, painterly textured 3D-render appearance with crisp readable silhouettes and large coherent material areas. Substantial believable forms, tasteful hand-painted weathering, no thick cartoon outlines. Detail serves readability at mobile gameplay scale.
Composition/framing: orthographic game camera, 45-degree diagonal view with approximately 30-degree downward elevation; both visible walls and roof form a consistent isometric/dimetric projection, no perspective convergence. Square image, one building centered, entire antenna and full foundation visible with at least 8 percent clear margin all around. The building stands on a thin compact foundation matching its footprint, not a floating landscape island. No surrounding scenery or separate decorative objects.
Lighting/mood: readable cool blue-grey ambient light, soft key light from upper left, restrained warm amber window accents. Dusk atmosphere encoded in the object only, no dark backdrop. No strong external cast shadow or volumetric haze outside the silhouette.
Color palette: desaturated concrete #4A4F57 and #6B7079, worn steel #5A6068, selective rust #8C5A32, canvas #7A7053, warm window light #FFC978, faded banner red #B3352F. Keep most of the structure clearly visible and distinguish roof from walls; do not crush shadows to black.
Scene/backdrop: genuinely transparent background with alpha. Do not draw a checkerboard, colored background, floor plane, vignette or backdrop.
Constraints: one finished sprite illustration only; no text, no lettering, no numbers, no logos, no watermark, no people, no UI, no contact sheet. Do not crop any part of the building. This is an original game asset design, not a copy of an existing game's building.
```
