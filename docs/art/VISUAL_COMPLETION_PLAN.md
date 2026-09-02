# Visueller Ausbau – verbindlicher Arbeitsstand

## Auftrag und Abnahme

Base-Boden, Außenwelt, Zombies T1–T10, vorhandene Gebäude/Units/Champions,
visuelle Lücken und anschließend UI überarbeiten. Commands only; keine Maus.
Login, Lizenz, Geräteidentität, Serverökonomie und Savegames bleiben unverändert.
Client-Darstellung und Resources dürfen für diesen Auftrag gezielt geändert werden.

Die vorherige Fertigmeldung war auf Dateiexporte begrenzt und zu weitgehend.
Units v1, Base Exterior v1, Champions v1 und Shopkarten v1 sind schematische
Platzhalter. PNG-Anzahl und bestandene Dateiprüfungen sind keine Stilabnahme.
Die Gebäude sind editierbare 3D-Entwürfe; Progression und Runtime-Pivot werden
zusätzlich geprüft. Keine Platzhalter werden als fertige Payshop-Skins verkauft.

## Gestaltung

Eine zurückeroberte Industrie-Enklave im Untergang: kalter rissiger Beton,
Asche, verwitterter Asphalt, Rost und einzelne toxische Zonen. Warme Notbeleuchtung
kennzeichnet sichere Bereiche. Leuchtgrün bleibt auf Infektion beschränkt.
Im Hof ruhige, kleinteilige Oberflächen; kein riesiges Symbol unter jedem Gebäude.
Außen mehr Brandnarben, tote Vegetation und Schutt. Stil: plastische, klare Formen
mit malerischen Materialien, gut lesbare Silhouetten, kein flaches Clipart.

### Technische Entscheidung

Texturen werden senkrecht von oben ohne Perspektive erzeugt und auf echte
Bodenflächen gelegt: Die Spielkamera erzeugt den identischen Winkel wie bei
Gebäuden. Kein perspektivischer Hintergrund wird auf eine zweite Perspektive
gelegt. Gebäudesprites behalten 112 Pixel/Welteinheit, Pivot (0.5, 0.25), feste
Kamera (30, -45, 0) und werden nicht pro Gebäude passend verzerrt.
Echte generierte Rastergrafiken verwenden Imagegen; Blender bleibt die Quelle
für exakt projizierte native Gebäudegeometrie. Neue Assets liegen zuerst versioniert
unter art/production, ausgewählte Dateien werden in eigene Resources-Pfade kopiert.

## Reihenfolge und Tests

- [ ] Baseline: Client-Core-Tests, Asset-/Loader-Inventar und Auth-Dateihashes sichern.
- [ ] Base Concrete, Ash Earth, Broken Asphalt, Contaminated Soil erzeugen; Bilder
      prüfen, Provenienz und Hashes erfassen; Material-Integration mit Fallback testen.
- [ ] Zombies T1–T10 einzeln erzeugen: Drifter, Runner, Worker, Raider, Spitter,
      Armored, Brute, Stalker, Behemoth, Overlord. Alle vollständige Figuren in
      fester Dreiviertelansicht; keine UI-Texte im Sprite. Gameplaywerte unverändert.
- [ ] Tier-Loader testen: Clamp 1–10, Gebäude-Tier alle drei Level, Unit-/Zombie-Tier
      direkt; eigene Resources-Namespaces vor Legacy-Fallbacks.
- [ ] Feste Kamera, Gebäudesprite-Pivot und Skalierung in isoliertem Smoke-Test prüfen.
- [ ] Visuelle Lücken aus echten Aufrufen/IDs erfassen, nicht aus erfundenen Kategorien.
- [ ] Platzhalter bei Units, Champions, Base-Ansichten und Cosmetics ersetzen; fehlende
      Ressourcen, Weltknoten, Zustände, Effekte und Skill-Icons ergänzen.
- [ ] Danach UI-System mit neuen Panel-/Headergrafiken gestalten; bestehende Aktionen,
      Tastatur-/Touchverhalten, Safe Area, Dialoge und Chatentwürfe erhalten.
- [ ] Unity-Build + EditMode + gerenderte Offline-Smoke-Ansichten prüfen. Ohne diese
      Nachweise keinen Zustand als runtimeReady oder 100 Prozent fertig markieren.
- [ ] Erst nach visueller Abnahme Spielsystem nach Fehlern untersuchen.

## Bekannte Lücken

Avatars.Unit lädt nur unit_<class>, nicht die Tier-Reihe. Enemy lädt nur ein
Zombie-Bild. Hero-Resources verwenden teils andere IDs als der aktuelle Roster.
Base3D.Input erlaubt Rotation trotz fester Sprites. Sprites.Building verwendet
den alten Pivot (0.5, 0) und normalisiert jedes PNG auf zwei Welt-Einheiten.
Der Boden verwendet 64px-Noise, Welt-Nester primitive Quader und Punktlichter.
T7–T10-Planmanifeste und Galerien enthalten kopierte Metadaten. All das bleibt
offen, bis jeweils tatsächliche Korrektur und Prüfung vorliegen.
