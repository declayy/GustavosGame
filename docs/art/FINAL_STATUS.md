# Grafik-Durchlauf – belastbarer Übergabestand

Stand 2026-08-28. Die Dateiprüfung ist bestanden, die Unity-Laufzeitprüfung
ist wegen fehlendem Unity-Editor noch nicht möglich. Die Statusberichte setzen
deshalb bewusst `runtimeVerified: false`.

Ein separater **S-Qualitätsdurchlauf** wurde begonnen. Die neue Base-Reihe
T1–T10 liegt unter `art/production/s-pass`, inklusive drei Blickvarianten,
Vergleichsansicht, Quellen und Prompts. Sie ist als technisch geprüfter
Zwischenstand mit 224 PPU in die Runtime-Resources übernommen, aber noch nicht
als S freigegeben. Die Unity-Laufzeitprüfung steht weiterhin aus.

## Erledigt und integriert

- BaseConcrete, AshEarth, BrokenAsphalt und ContaminatedSoil als echte
  generierte Materialtexturen; Mirror-Wrapping im Unity-Importer.
- Zombies T1–T10 mit Alpha, eigenem Loaderpfad und Boden-Pivot.
- Gebäude T1–T10: 17 Typen pro Stufe, T5–T10 mit strukturellen nativen
  Upgrades; 112 PPU, feste 30°/−45°-Kamera, kein per Asset Auto-Fit.
- Base außen T1–T10: `front_gate`, `left_flank`, `rear_service`; aus den
  echten Gebäudemodellen bei unveränderter Kamera, sichtbaren Meilensteinen
  und korrekter 224-PPU-Metadatenübernahme. `active-art-sources.json` hält die
  Auswahl dauerhaft fest.
- Einheiten Infantry/Shooter/Vehicle T1–T10. Die fünf erzeugten T1/T2-
  Bilddaten bleiben bytegenau erhalten; die fehlenden Tiers sind native,
  exakt projizierte Blender-Sprites mit denselben Resource-IDs.
- Champion-Portraits für den aktuellen Roster: bastion, vega, diesel, falke,
  wall, kolben und schnitter.
- ModernUI erhält eine zurückgenommene AshEarth-Materialschicht. Ein eigener
  `Apocalypse/UI/icon_*`-Overridepfad ergänzt Icons ohne Legacy-Überschreiben.

## Sichtqualität: noch nicht freigegeben

Die Dateiprüfung ist kein Qualitätsurteil. Die neue Sichtprüfung in
`docs/art/VISUAL_QUALITY_AUDIT.md` bewertet die Reihen getrennt:

- Base-Außenansichten: **B- Zwischenstand** nach dem vollständigen Festungs-/
  Gate-Pass; noch fehlen Premium-Decals, Schäden, große Fraktionslandmarken
  und der Unity-Laufzeittest.
- Gebäude: **C**; die Reihe ist strukturell, HQ T8–T10 hat einen zusätzlichen
  Panzer-/Command-Pass, bleibt aber materialseitig unter dem Charakterstandard.
- Units: **D**; T3–T10 sind ausdrücklich native Fallbacks und müssen ersetzt
  werden, bevor die Units als fertig gelten.
- Zombies/Champions: **A-**; starke Referenzqualität, aber stilistisch noch
  nicht vollständig an Gebäude und Units angeglichen.
- Terrain: **B+**; Texturen sind verwendbar, die Welt braucht noch Schutt,
  Decals und Landmarken.

Der aktuelle Qualitäts-Gate bleibt deshalb `blocked-by-units-buildings`.

## Abnahmekriterien

`scripts/visual_art.py --deploy` meldet 81/81 neue Rasterassets, keine
Rejections und keine Änderungen an den geschützten Auth-/Lizenzdateien.
`scripts/visual_gap_audit.py` bestätigt 4 Terrain, 10 Zombies, 170 Gebäude,
30 Base-Außenansichten, 30 Units und 7 Champions. Legacy-.NET-, Client-Core-
und Python-Assettests bestehen. Diese Zahlen belegen Vollständigkeit, nicht
die oben dokumentierte Stilabnahme.

## Offen wegen Umgebung

Der Unity-6000.5-Editor ist auf diesem Rechner nicht installiert. Daher müssen
Import, SpriteRenderer, Kamera, UI-Layout und echte GPU-Performance in Unity
noch ausgeführt werden. Das Gesamtprüfskript konnte Nakama nicht starten, weil
`npm`/Node fehlt. Keine Lizenz- oder Login-Umgehung wurde vorgenommen.
