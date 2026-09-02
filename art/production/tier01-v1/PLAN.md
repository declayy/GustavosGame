# Erste Gebäudestufe – Modellierung und Rendern
> Umsetzung direkt in dieser Sitzung gemäß freigegebener Projektionsvorgabe; keine Rückfragen nötig.

**Ziel:** 13 individuelle Gebäudemodelle plus Mauerbauteile, Stufe 1, mit identischem Winkel und echtem Alpha.
**Architektur:** Blender-Geometrie aus separaten Python-Rezepten. Ein gemeinsames Render-Rig liest projection.json; native .blend-Datei hält Modelle, Kamera und Materialien. PNGs liegen außerhalb Unity Resources.
**Stack:** lokal installiertes Blender 5.2.0, Python, Node für bestehende Projektionstests.
**Spec:** art/production/projection-v1/README.md im Hauptprojekt.
**Grenzen:** nur Stufe1; keine Lizenz-/Login-/Runtimeänderung; keine fremden Assets; keine freie Bildgenerierung nach dem Render.

- [x] Rig-Test zuerst: Blender `world_to_camera_view` für Ursprung und drei Achsen gegen die vorgegebene Bildprojektion vergleichen; Fehler >0.001 Pixel ablehnen.
- [x] kit.py: Koordinaten Unity(x,y,z) -> Blender(x,z,y), parametrische Körper, Dachformen, Rohre, Fenster, Materialoberflächen.
- [x] buildings.py: eigenständige Rezepte für HQ, Farm, Sägewerk, Lager, Stahlwerk, Raffinerie, Kaserne, Schießstand, Fahrzeughalle, Lazarett, Labor, Botschaft, Haus; Mauerbauteile separat.
- [x] render.py: feste Kamera und PPU, Modellbounds/Footprints prüfen, Renderbericht und .blend speichern, PNGs nacheinander rendern.
- [x] Alle PNGs auf Alpha, Beschnitt, Transparenz, Hashes und identische Kamera prüfen; vollständige Vergleichsszene rendern und visuell prüfen.
- [x] Nur geprüfte neue Dateien ins Hauptprojekt übernehmen. Stufe2 bleibt gesperrt. Grafik ist ein erster 3D-Entwurf, keine vorweggenommene Stilfreigabe.
