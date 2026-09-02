# Hauptquartier – dominante Endstufe

> Weiterer Entwurfsstand: Der Nutzer wünscht für die höchste Stufe noch mehr Präsenz. Die nächste Interpretation mit höherem, gestaffeltem Kommandoturm liegt in `../headquarters-progression-v4/`. Diese v3-Datei bleibt als Vergleich erhalten.

Stand: 27.08.2026. Neuer Gestaltungskandidat nach der Nutzerkorrektur: **Das Hauptquartier soll mächtiger aussehen und das mächtigste Gebäude der Siedlung sein.**

## Datei und Status

- Bild: `Headquarters_t10_dominant_concept.png`, vorgesehen als Stufe 10 für Spiellevel 28–30.
- Werkzeug: eingebautes Imagegen, keine CLI/API-Ausweichlösung.
- Referenz: `../headquarters-progression-v2/Headquarters_t10_concept.png`.
- Format geprüft: PNG, 1254 × 1254 Pixel, RGB, 2.281.462 Bytes.
- SHA-256: `11b0ab69f71efe879c6c051f80864e9744b6d0cdf0d086323d606d9f9acbad48`.
- Der dunkle Hintergrund ist für diese Architekturansicht ausdrücklich angefordert. Das Bild hat keine Transparenz und ist noch kein Laufzeit-Sprite.
- Die vorherige Serie bleibt unverändert erhalten. Kein Gameplay, Login, Lizenzsystem oder Laufzeit-Asset wurde geändert.

## Geänderte Gestaltungsvorgabe

Die frühere, sehr niedrige Hauptquartier-Endstufe aus v2 ist nicht mehr die aktuelle Zielrichtung. Das Hauptquartier bekommt eine stärkere Hierarchie als gewöhnliche Produktions- und Wohngebäude: breiter Hauptbau, integrierte Seitenflügel, deutlich erhöhter zentraler Kommandobereich und markanter geschützter Haupteingang.

Die Grundidee maßvoller Entwicklung bleibt: zehn Stufen, ein Upgrade alle drei Level, dieselbe Gebäudefamilie und dieselbe Baufläche innerhalb ihrer Serie. Das Hauptquartier darf jedoch ausdrücklich mehr Volumen und Höhe als die übrigen Gebäudetypen haben. Die bestehende HQ-Baufläche von 4 × 4 bleibt die technische Vorgabe; das Konzept ist noch nicht dagegen eingemessen. Andere Gebäude sollen nicht automatisch dieselbe Masse oder Turmhöhe bekommen.

Das neue Bild wurde visuell angesehen: Seitenflügel, zentrale erhöhte Kommandostruktur und breiter Treppeneingang erzeugen eine deutlich dominantere Silhouette. Es ist eine Architekturinterpretation; weder exakte Geschosshöhen noch Grundrissmaße wurden aus dem Bild als technische Daten abgeleitet. Der Eindruck als größtes Gebäude der Stadt lässt sich erst im Vergleich zu deren anderen Gebäuden in gleicher Weltgröße bestätigen.

## Nächste Schritte

1. Neue HQ-Endstufe gestalterisch beurteilen.
2. Ankerstufen 1 und 5 an dieselbe neue Architektur anpassen; die alte v2-Reihe nicht einfach mit dieser Endstufe vermischen.
3. Sieben Zwischenstufen mit klar erkennbaren, passenden Formänderungen ausarbeiten.
4. Transparenz, Bodenpunkt, Kamerawinkel, Maßstab und Einhaltung der Baufläche herstellen und in Unity prüfen.

## Vollständiger Generierungsprompt

```text
Use case: precise-object-edit.
Asset type: revised tier-10 HEADQUARTERS architectural concept for GustavosGame, a post-apocalyptic mobile settlement strategy game.
Image 1: edit target and approved art-style reference. Preserve its painterly 3D-render appearance, material detail, worn concrete and dark steel, warm amber windows, muted rust-red banners, and the orthographic diagonal viewpoint. The user likes this style, but says the headquarters must look substantially more powerful and must be the settlement's strongest, most important building.
Primary change: redesign the ARCHITECTURAL MASSING, not just the zoom. Transform this fairly ordinary workshop-like outpost into the unmistakable main command headquarters of the whole survivor settlement. A BROAD substantial two-storey concrete command block with two integrated lower wings supports a clearly visible CENTRAL COMMAND TOWER, about one storey higher than the wings. Strong stepped silhouette, thick battered concrete piers, reinforced structural framing, deep roof overhangs and a protected wraparound observation gallery. The main command tower is the focal point and remains recognizable at small gameplay size. The tower should rise roughly 35–45 percent above the side wings, not become a skyscraper.
Entrance: replace the small garage impression with a substantial protected command entrance: broad short concrete stairs, thick double steel doors recessed beneath a large angular concrete-and-steel canopy, flanked by two functional reinforced piers. Two restrained worn brick-red vertical cloth banners near the entrance help identify it as the seat of command; no insignia or text.
Roof: compact disciplined communications equipment: one modest satellite dish and a short antenna array on the central tower, low floodlights. No oversized radar, no immense antenna mast. A few protected warm windows and useful roof access, not clutter.
Scale and limits: HQ is intended for its existing 4-by-4 building plot while ordinary city buildings occupy smaller plots. Use that footprint for a broad dominant main structure; all wings and stairs remain on ONE compact coherent square foundation. Do not add a surrounding town or perimeter fortress. Maximum three functional occupied levels in the central portion, two in the wings. No giant castle, palace, medieval battlements, gold decoration, luxurious corporate skyscraper, fantastical glowing core or sci-fi superweapons. It should look like the strongest working building of a believable survivor city, still within human scale.
Visual hierarchy: powerful through width, volume, reinforced architecture, commanding central silhouette and entry, not a proliferation of decorative details. Remain related to the reference building and keep the appealing hand-crafted weathered style.
Composition: one complete building, centered, orthographic three-quarter game view with front and right facade visible. Entire foundation, roof and antennas inside frame with generous margin. Square canvas. No people, UI, labels, numbers, watermarks or multiple variants.
Background for this DESIGN REVIEW image: replace the reference's checkerboard with a uniform matte deep slate grey (#202A33), no checkerboard, no scenery. This is an architectural concept presentation, not yet a transparent runtime sprite.
```
