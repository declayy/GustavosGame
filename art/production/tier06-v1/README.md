# Gebäudereihe 06 – Ausbau-Entwürfe

Stand: 28.08.2026. **Sechste vollständige Modellreihe, keine finale gestalterische oder Unity-Abnahme.**

Diese Reihe baut auf Tier 5 auf und gilt für Spiellevel 16–18. Jeder Typ behält seine Grundsilhouette und erhält zusätzliche Aufbauten, Geräte und Fassadendetails. Die Ausrichtung und der gemeinsame Maßstab bleiben identisch.

## Inhalt

13 normale Gebäudetypen auf Optikstufe 6 sowie vier Mauermodule (gerade, Ecke, Tor, Wachturm). Optikstufe 6 gilt für Spiellevel 16–18. Zehn Optikstufen für 30 Level bleiben vorgesehen. Höhere Stufen werden nicht vorgezogen.

- `output/comparison.html`: beschriftete Vergleichsseite. Alle Karten nutzen denselben Bildmaßstab und denselben Anzeigeausschnitt; Klick öffnet den unveränderten vollständigen Export.
- `output/*_t6.png`: 17 RGBA-Exporte, je 1024 × 1024 Pixel, echter transparenter Hintergrund.
- `output/overview.png`: gemeinsame räumliche Übersicht, 2048 × 2048. Alle Modelle haben untereinander denselben Maßstab und dieselbe Orientierung. Die Übersicht hat einen weiteren Bildrahmen und gleichmäßiges Sonnenlicht; sie ist kein Sprite-Export.
- `output/source/tier06.blend`: sämtliche editierbaren Modelle und die gemeinsame Sprite-Kamera. Beim Öffnen ist nur die HQ-Collection sichtbar. Für Einzelansichten immer genau eine Gebäude-Collection sichtbar schalten.
- `output/source/tier01-lineup.blend`: Modelle nebeneinander in der Vergleichsaufstellung.
- `output/report.json`: tatsächlich gerenderte Dateien, Weltmaße und Kameraprüfung.
- `output/verification.json`: Dateiprüfung gegen den aktiven Gebäudekatalog.
- `source-manifest.json`: unveränderte ursprüngliche Planung, **kein aktueller Produktionsstatus**. Dessen Layoutbudget und Freigabefelder sind historisch; aktuelle Daten stehen im Renderbericht.

## Gestaltungsansatz

Das HQ besitzt die größte Gebäudegrundfläche (4 × 4), den höchsten Baukörper, breite Betonstützen, ein großes Eingangsportal, Kommandoraum und rote Banner. Die anderen Typen erhalten eigene Grundformen: Folientunnel und Pflanzen, offenes Sägewerk mit Holzvorräten, Lager mit Laderampe, Schmelzofen, Tankanlage, lange Unterkunft mit Übungsplatz, offene Schießbahnen, Rundbogenwerkstatt, Klinik mit Behandlungszelt, Labor mit Technikaufbauten, Versammlungspavillon und kompaktes Wohnhaus. Einfache Ausbaustufe mit Raum für die späteren neun Schritte.

Die Modelle sind ein überprüfbarer erster Entwurf. Materialwirkung, Fassadentiefe, Gebrauchsspuren und Lesbarkeit kleiner Details müssen noch im Gesamtstil beurteilt und verfeinert werden. Ein bestandener Kameratest ist keine gestalterische Freigabe.

## Feste Projektion

- Unity Euler `(30, -45, 0)`, orthografisch; Bodenachsen im Bild bei ±26,565°.
- 112 Pixel pro Welteinheit, Bodenursprung `(512, 768)` von oben links.
- Normierter Pivot von unten links `(0.5, 0.25)`.
- Keine individuellen Kameraänderungen, kein Auto-Fit, kein Zuschneiden oder Spiegeln der Exportdateien.
- Blender verwendet `(Unity.x, Unity.z, Unity.y)`; die vollständige Kamerabasis wird explizit übernommen.
- Sieben räumliche Prüfpunkte werden mit Blenders tatsächlicher Kameraprojektion verglichen. Toleranz: weniger als 0,001 Pixel.
- Alle ausgewerteten Mesh-Bounds inklusive Modifier bleiben innerhalb der jeweiligen Grundfläche (numerische Randtoleranz 0,035 Welteinheiten).
- Die Toröffnung ist 5 Welteinheiten breit. Das Tor ist daher als separates Mauermodul breiter als das HQ; es ist kein konkurrierendes Hauptgebäude.

## Neu erzeugen – nur Commands

Getestet mit lokalem Blender 5.2.0 LTS; Python-Dateiprüfung benötigt Pillow. Keine Installation oder Anmeldung notwendig.

```powershell
$root = 'F:\GitHub\GustavosGame\art\production\tier01-v1'
$blender = 'E:\Blender\blender.exe'
$python = 'C:\Users\Gstv\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe'
& $blender --background --factory-startup --python-exit-code 1 --python "$root\test_rig.py"
& $blender --background --factory-startup --python-exit-code 1 --python "$root\render.py"
& $blender --background --factory-startup --python-exit-code 1 --python "$root\overview.py"
& $python -m unittest discover -s $root -p test_review.py -v
& $python "$root\review.py"
```

`render_saved.py` rendert alle Einzelbilder aus der gespeicherten Blender-Datei erneut, ohne Modelle neu aufzubauen. Nach Änderungen an `kit.py` oder `buildings.py` zuerst `render.py` ausführen. `render.py -- --only Headquarters` ist nur ein Teiltest und schreibt ausdrücklich keinen vollständigen `report.json`.

## Herkunft und Schutz des Projekts

Geometrie, Materialien und Details werden vollständig durch die beiliegenden Python-Rezepte erstellt. Keine fremden Spielgrafiken, heruntergeladenen Modelle oder Rastertexturen wurden übernommen. Frühere Bildkonzepte dienen nur als gestalterische Referenz. Blender-Systemmaterialien ohne Verwendung sind keine Bestandteil-Abhängigkeit dieser Modelle.

Die Produktion liegt außerhalb der Unity-Resources. **Keine Änderungen an Gameplay, Anmeldungen, Lizenzen oder Datenbanken.** Die aktuelle Laufzeit nutzt noch andere Pivot-/Skalierungsregeln und erlaubt Kameradrehung. Deshalb nicht einfach diese Bilder über die vorhandenen Resources kopieren. Import, feste Kameraführung, Sortierung, Zoom, Schatten und Darstellung auf Zielgeräten müssen vor einer Laufzeitfreigabe gesondert geprüft werden.
