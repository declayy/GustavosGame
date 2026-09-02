# Stufenweise Produktion mit fester Projektion

Stand: 28.08.2026. Technische Referenz, keine fertig produzierten Gebäudegrafiken.

## Reihenfolge

Zuerst alle 14 aktiven Typen auf Optikstufe 1: 13 normale Gebäude plus Mauersegmente, Ecken und Tor. Alle zusammen bei gleichem Zoom prüfen. Erst danach Stufe 2 für alle Typen, dann Stufe 3 usw. Zehn Optikstufen für 30 Spiellevel bleiben erhalten. Höhere HQ-Konzepte bleiben nur Zielreferenzen.

## Projektionsvertrag

- Orthografische Unity-Kamera: Euler (30°, −45°, 0°).
- Gemeinsamer Referenzrahmen: 1024×1024 Pixel, 112 Pixel pro Welteinheit.
- Bodenursprung von oben links: (512, 768); normierter Pivot von unten links: (0,5; 0,25).
- OrthoSize: 1024/224 = 4,57142857; Kamerazentrum entlang Camera.up um 256/112 = 2,28571429 versetzen.
- Kein individuelles Einpassen, Auto-Zoom, Zuschneiden oder Spiegeln.
- Die Bodenkanten liegen bei ±26,565051° im Bild. Die 30° Kameraneigung ist nicht der Kantenwinkel.

Bild-y zeigt nach unten:

```text
screenX = (worldX + worldZ) / sqrt(2)
screenY = (worldX - worldZ) / (2 * sqrt(2)) - worldY * sqrt(3)/2
pixel = (512,768) + 112 * screen
```

Grundlagen: [Unity Quaternion.Euler](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Quaternion.Euler.html), [Camera.orthographicSize](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Camera-orthographicSize.html). Konkrete Winkel aus Base3D.cs und AssetForge/CameraProfile.cs.

## Geometrische Genauigkeit

Endgültige Sprites aus gemeinsamer 3D-Geometrie mit derselben gespeicherten Renderkamera erstellen. Ein Winkel im Bildgenerator-Prompt garantiert keine geometrische Übereinstimmung. Die bisherigen Rasterbilder bleiben Stilreferenzen. Freie neue Bildgenerierung nach dem Render kann die Geometrie wieder verändern.

Mehrere Dach-, Wand- und Sockelpunkte prüfen; eine passende Bodenplatte allein genügt nicht. Ein asymmetrischer Achsenmarker prüft Links/Rechts. Quellengeometrie und Renderdaten behalten.

Die SVGs sind technische Lehren, keine Gebäudeassets. Gestrichelt: vorgeschlagene Hauptmassenhülle bei 82% der jeweiligen Baufläche. HQ-Hauptmasse: Höhe 1,8 Welteinheiten; übrige höchstens 1,05. Dies sind Layoutbudgets, keine fertigen Modelle oder Gameplayänderungen. Der gemeinsame Exportrahmen muss vor dem finalen Bake auch die späteren HQ-Stufen vollständig aufnehmen.

## Vor Integration noch zu bearbeiten

- Base3D.Input.cs erlaubt weiterhin Kameradrehung per Q/E, rechter Maustaste und Zweifingergeste. Für feste Sprites nur Drehung sperren; Pan/Zoom behalten.
- Sprites.cs nutzt Pivot (0.5,0), PPU=Bildbreite/2; das entspricht nicht dem neuen festen Exportmaßstab.
- BuildSpriteVisual skaliert zusätzlich mit lot.W/2 * GrowScale(level). Das darf den Exportmaßstab nicht erneut verändern. Embassy 2×3 vollständig berücksichtigen.
- ComputeIsoFacing nutzt LookRotation(-forward,up). Orientierung mit asymmetrischem Marker im Spiel prüfen; kein Laufzeittest erfolgt.
- TransparentRenderer.FitBounds kombiniert Frame-Overrides und Inhaltsbounds über Max. Für einen festen Export sind harte Rahmen und eine Überlaufprüfung erforderlich.
- Alte BuildingRecipe-Modelle bleiben Platzhalter trotz passender Kamerawinkel.

Diese Änderungen sind noch nicht implementiert. Keine Runtime-, Login-, Lizenz- oder Datenbankänderung in diesem Schritt. Am historischen Pfad C:/Program Files/Unity/Hub/Editor/6000.5.0f1/Editor/Unity.exe wurde kein Editor gefunden; keine vollständige Installationssuche und kein neuer Unity-Renderlauf.

## Freigabe einer vollständigen Reihe

Alle Typen vorhanden; HQ bei gleichem Zoom größte und mächtigste Hauptmasse; Typen anhand ihrer Funktion erkennbar. Gleiche Kamera, Weltmaßstab und Bodenanker, richtige Orientierung, echter Alphakanal, vollständiger Ausschnitt. Anschließend Unity-Prüfung von Auswahl, Überdeckung und Nah-/Fernzoom.

Referenzpunkte innerhalb der Rasterisierung prüfen (höchstens 1 Pixel; Rechenprüfung 1e-9). Diese Kriterien sind keine bereits erteilte Freigabe. Die vollständige erste Grafikreihe fehlt weiterhin.

## Dateien

[comparison.html](comparison.html) zeigt die Lehren bei gemeinsamem Maßstab. projection.json enthält Kameradaten; manifest.json führt alle 14 Typen mit offenen Freigaben. projection.mjs und projection.test.mjs prüfen die Mathematik. build-reference.mjs erzeugt 13 SVG-Lehren und die Übersicht, ohne PNGs oder Spieldateien zu verändern.

```powershell
node --test art/production/projection-v1/projection.test.mjs
node art/production/projection-v1/build-reference.mjs
```
