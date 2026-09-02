# S-Durchlauf: Base-Leitversionen

## Stand

Vollständige überarbeitete native Reihe **T1 bis T10**, jeweils Front, linke
Flanke und Rückseite. Sie ist als technisch geprüfter Zwischenstand installiert;
eine S-Freigabe steht wegen Sicht- und Unity-Laufzeittest noch aus.

Neu modelliert sind HQ, Wachposten, Torhaus, verstrebte Außenwände, Gewächshaus,
Werkstätten, Versorgungsobjekte, Wartungstechnik und Bodenrand. T10 bekommt
eine breite taktische Brücke, seitliche Bastionen und eine eigene Kommandokrone.
Die hohe Stufe besteht nicht mehr aus wiederholten Bürofenster-Geschossen.
T2–T10 besitzen sichtbare Bauphasen: Zugangsbrow, Einsatzzentrale, Torhaus,
Außenpanzer, Seitenbastionen, Energie-/Sensoranlagen, Kommandoschultern und
geteilte Kronenflügel.

## Sichtprüfung

`review.html` vergleicht die echten PNGs mit dem bisherigen v2-Stand, auch bei
128/256 px und auf unterschiedlichen Hintergründen. Die schachbrettartige
Hintergrunddarstellung dort ist CSS, nicht Bestandteil der neuen nativen PNGs.

`world-context-preview.png` zeigt die beiden nativen Modelle auf dem vorhandenen
Ascheboden. Das ist eine Blender-Prüfansicht, **kein Unity-Screenshot**.

Vor der S-Abnahme offen: Premium-Schäden/Decals, Material-/Stilabgleich mit
der Charakterkunst sowie Unity-Import und Laufzeitdarstellung. Front/Flanke/
Rückseite sind Blickvarianten desselben Modells, keine drei unterschiedlichen
Fraktionsskins. `native/source-verification.json` prüft die echte Blend-Quelle,
alle Meilensteine, Bild-Hashes und die drei Projektionen.

## Erzeugte Bilder und Prompts

Die eingebaute Bildgenerierung (`image_gen`) wurde verwendet; keine API/CLI-
Ausweichroute und keine Raster-Nachbearbeitung per Python.

| Datei | Prompt | Verwendung |
| --- | --- | --- |
| `base-t01-concept-r1.png` | `base-t01.prompt.txt` | Stilreferenz; RGB mit gemaltem Schachbrett, als Sprite abgelehnt |
| `base-t01-concept-r2-rejected-alpha.png` | `base-t01-alpha.prompt.txt` | Freistellversuch ebenfalls ohne Alpha, abgelehnt |
| `materials/WeatheredGraphiteSteel.png` | `steel.prompt.txt` | Native Stahloberflächen |
| `materials/AgedBunkerConcrete.png` | `concrete.prompt.txt` | Native Betonoberflächen |

Die Materialbilder sind unveränderte Kopien der Generierung. Die nativen
Sprites entstehen aus Geometrie in Blender und besitzen tatsächliches Alpha.
Quellbilder und Materialbilder sind in `review.json` mit Hash und Herkunft erfasst.

## Reproduzieren

```powershell
E:\Blender\blender.exe --background --factory-startup --python-exit-code 1 --python art/production/s-pass/fortress.py -- --tiers 1 10 --variants front_gate left_flank rear_service --resolution 2048 --samples 32
E:\Blender\blender.exe --background --factory-startup --python-exit-code 1 --python art/production/s-pass/world_preview.py
E:\Blender\5.2\python\bin\python.exe scripts/s_pass_review.py
```

2K-Exports nutzen 224 PPU, 1K-Exports 112 PPU: gleichbleibender Weltmaßstab.
Pivot `(0.5, 0.25)`, festes Kameramodell 30°/-45°. Die Quelle enthält gepackte
Texturen. Ein späterer Deployment-Schritt muss die PPU-Metadaten übernehmen;
ein bloßes Kopieren der 2K-Dateien in den alten 112-PPU-Pfad wäre falsch.

## Nachweis und verbleibende Arbeit

- `native/report.json`: native Projektions- und Frame-Prüfung je Kandidat.
- `review.json`: Alpha, Ränder, Hashes, geschützte Dateien, keine automatische S-Wertung.
- `work-items.json`: Einzelarbeitsliste für bestehende Reihen, inklusive Kosmetik.
- `docs/art/S_PASS_PLAN.md`: gemeinsame Gestaltung und Reihenfolge.

Login, Lizenz und Gameplaydaten wurden für diesen Schritt nicht geändert.
