# Grafiken für die Fertigstellung von GustavosGame

## Neueste Reihenfolge: vollständige Stufenreihen

Der Nutzer hat die Reihenfolge ausdrücklich geändert: **zuerst alle Typen auf Stufe 1, dann alle auf Stufe 2 usw.** Vor jeder Folgestufe erfolgt eine gemeinsame Prüfung der Größenhierarchie und Perspektive. HQ ab Stufe 1 größter und mächtigster Bau; keine Einzelbilder auf gleiche Bildfüllung vergrößern. Die Kadenz (eine Optikstufe je drei Spiellevel) bleibt unverändert.

Die technische Referenz liegt in `art/production/projection-v1/`: feste orthografische Projektion 30°/−45°, gleicher Pixelmaßstab, gemeinsamer Bodenanker und Liste aller 14 aktiven Typen. Diese enthält 13 berechnete Winkellehren sowie den separat geführten Mauerumfang, keine fertigen Gebäudegrafiken. Vorhandene Rasterkonzepte sind nur Stilreferenzen und nicht winkelgeprüft. Die vollständige erste Grafikreihe und Änderungen an Runtime/Renderer stehen noch aus.

## Fortschreibung 28.08.2026

Die neue Auswahl `art/concepts/headquarters-series-v6/` ersetzt die zu schwachen frühen HQ-Stufen aus v5. Stufen 1–5 wurden überarbeitet, Stufen 6–10 unverändert übernommen. Der kräftige Startbau hat bereits einen niedrigen verglasten Leitstand. Darauf folgen Seitenflügel, Portal und ein vollständiges Operationsgeschoss. Das Ende bleibt die bestätigte v4-Gestaltung. Die zugehörige Vergleichsseite und das Manifest dokumentieren die Auswahl einschließlich verbleibender geometrischer Abweichungen.

`docs/art/GEBAEUDE-PROFILE-2026-08-28.md` beschreibt die vorgeschlagenen Themen für alle 14 aktiven Gebäudetypen. Ein Typ darf nicht durch bloßes Umfärben eines HQ-Körpers entstehen. Maßgeblich sind Dachform, Silhouette und sichtbare Funktion; normale Gebäude bleiben gegenüber dem HQ zurückhaltend. Das Dokument ist keine Aussage über bereits produzierte Assets.

Als erste weitere Gebäudekandidaten wurden Farm, Kaserne und Lazarett jeweils auf Stufe 1 unter `art/concepts/building-identities-v1/` erzeugt. Die dortige Vergleichsseite zeigt sie mit dem neuen HQ-Startbau. Damit liegen Konzepte für vier Gebäudefamilien vor; nur das HQ hat bisher eine vollständige Zehnerauswahl. Gleiche Bildbreite in der Galerie ist kein gemeinsamer Spielmaßstab.

Alle neuen HQ-Bilder sind weiterhin Konzepte auf dunklem Hintergrund. Alpha-Freistellung, feste Projektion/Bodenpunkte und Spielprüfung sind offen. Keine Laufzeitdateien, Lizenz- oder Anmeldefunktionen wurden für diese Grafikarbeit geändert. Der folgende Bestand ist die ursprüngliche Prüfung vom 27.08.2026.

## Bestandsaufnahme vom 27.08.2026

Stand: 27.08.2026. Bestandsprüfung und Produktionsreihenfolge. Ein neuer Hauptquartier-Entwurf liegt separat unter `art/concepts/Headquarters_t1_v1.png`; keine vorhandenen Laufzeit-Assets wurden ersetzt.

## Verbindliche Qualitätsvorgabe des Nutzers

Der Nutzer hat nach dieser Bestandsaufnahme klargestellt: **Kein bisheriges optisches Element ist brauchbar.** Damit gilt der gesamte bisherige Grafik- und Oberflächenbestand als Platzhalter, nicht als freigegebene Gestaltung. Die folgenden Zahlen beschreiben ausschließlich vorhandene Dateien und technische Zuordnungen. Sie dürfen nicht als gestalterischer Fertigstellungsgrad verstanden werden. Die neue Gestaltung muss sämtliche sichtbaren Bereiche abdecken; die technische Einbindung kann weiterverwendet werden.

## Tatsächlicher Bestand

Quelle für spielbare Gebäudetypen: `Codebereich/GustavosGame.Nakama/config.ts`, Objekt `BUILDINGS`.
Quelle für Bildzuordnung: `Codebereich/Client/Assets/Scripts/World/Sprites.cs`, Methode `Building`.

Es gibt 14 definierte Gebäudetypen einschließlich der separat dargestellten Außenmauer. Für die 13 übrigen Typen liegen jeweils zehn Tier-PNGs vor: **130 Dateien decken die erwarteten Gebäudenamen und Tiernummern ab**. Eine Tiergrafik gilt jeweils für drei Gebäudelevel; Level 1–30 ergeben zehn sichtbare Stufen.

| Gebäudetyp | Anzeigename | Vorhandene Tierdateien |
| --- | --- | --- |
| Headquarters | Kommandozentrale | t1–t10 |
| Farm | Farm | t1–t10 |
| Sawmill | Sägewerk | t1–t10 |
| Warehouse | Lager | t1–t10 |
| SteelMill | Stahlwerk | t1–t10 |
| Refinery | Raffinerie | t1–t10 |
| Barracks | Kaserne | t1–t10 |
| ShootingRange | Schützenstand | t1–t10 |
| VehicleDepot | Fahrzeugdepot | t1–t10 |
| Hospital | Lazarett | t1–t10 |
| ResearchLab | Labor | t1–t10 |
| Embassy | Botschaft | t1–t10 |
| House | Wohnhaus | t1–t10 |

Zusätzlich enthält `Resources/Buildings2D` zehn `EmergencyTent`-Varianten und `NIGHTTEST_shed.png`. EmergencyTent gehört nicht zum aktuell definierten BUILDINGS-Katalog. Diese Dateien erhöhen nicht die Abdeckung der aktiven Gebäudetypen. Die Mauer wird in `Base3D.BuildVisual` ausdrücklich separat behandelt; fehlende Wall-Tier-PNGs sind deshalb kein Nachweis eines fehlenden Mauerbildes im Spiel.

Weitere PNG-Dateien unter `Assets/Resources`:

| Ordner | Anzahl | Aussagegrenze |
| --- | --- | --- |
| Avatars | 17 | Dateibestand; Zuordnung zu allen aktuellen Helden und Figuren noch zu prüfen |
| Icons | 11 | Ressourcen-/Statusgrafiken; kein vollständiger Nachweis aller UI-Symbole |
| Terrain | 4 | Dirt, Grass, Rubble, Sand; Übergänge und Zusammenspiel offen |
| Props | 7 | Barrel, Crate, Fence, RubblePile, SandbagWall, TireStack, Tree |
| VFX | 1 | Explosion_sheet; weitere Effekte können prozedural entstehen |
| Sprites | 13 | Zusätzlicher Bestand; nicht automatisch gleichbedeutend mit aktiver Verwendung |

## Visuell geprüfte Stichprobe

Direkt angesehen wurden `Headquarters_t1.png`, `Headquarters_t10.png` und `Farm_t1.png`.

- Die Beispiele bestehen überwiegend aus einfachen Quaderformen mit sehr ähnlichen Fassaden. Das Hauptquartier und die Farm unterscheiden sich vor allem durch Farbe und Dachaufbauten. Für das Ziel eigenständig erkennbarer Endzeitgebäude ist eine gestalterische Überarbeitung sinnvoll.
- Bei `Headquarters_t10.png` läuft der obere Aufbau über den oberen Bildrand hinaus. Das Asset zeigt damit nicht das vollständige Gebäude.
- Die Stichprobe erlaubt keine pauschale Qualitätsbewertung aller 130 aktiven Tierdateien. Diese sind einzeln zu prüfen.
- Es wurde kein Unity-Player gestartet. Sichtbarkeit, Sortierung, tatsächliche Bildschirmgröße und Leistung sind nicht abgenommen.

## Produktionsreihenfolge

1. **Ein Referenzgebäude fertigstellen:** Headquarters t1 in der vereinbarten festen Perspektive, passend zum kühlen Endzeitstil der bestehenden `ART_BIBLE_ASSETS.md`. Danach eine hohe Ausbaustufe desselben Gebäudes zur Prüfung von Wachstum, vollständigem Bildausschnitt und Lesbarkeit.
2. **Gesamte Basis auf Grundstufe abdecken:** die übrigen zwölf aktiven Gebäudetypen, Boden, Straßen und die separat dargestellte Mauer samt Tor. So entsteht früh ein zusammenhängendes Stadtbild statt einer einzigen fertig gestalteten Gebäudefamilie in einer unfertigen Umgebung.
3. **Alle vorgesehenen Ausbaustufen vervollständigen:** t2–t10 mit erkennbar gleicher Grundarchitektur und zusätzlichen Bauteilen. Bestehende 30 Spiellevel und zehn Bildstufen bleiben erhalten; keine stillschweigende Kürzung des Umfangs.
4. **Weltkarte und Einheiten:** Rohstoffstellen, Zombieziele, fremde Basen, Marschdarstellung und die dafür tatsächlich benötigten Bewegungsrichtungen. Dateiliste vor der Produktion aus den verwendeten Ansichten ableiten.
5. **Oberfläche und Figurenbilder:** aktive Helden-/Einheitenzuordnung prüfen, anschließend fehlende Porträts und UI-Symbole erstellen. Wiederverwendbare Buttons, Panels, Texte und Fortschrittsanzeigen bleiben UI-Komponenten und müssen nicht als komplette Bilder vorliegen.
6. **Bewegung und Atmosphäre:** Rauch, Feuer, Fensterlicht und kurze Bau-/Belohnungseffekte. Vorhandenen technischen Effektcode nur weiterverwenden, wenn er die neue Darstellung unterstützt; bisherige Optik gilt auch hier nicht als freigegeben.

## Anforderungen an eine fertige Grafik

- Gleiche orthografische Perspektive, einheitliche Lichtseite und stimmige Größenrelation.
- Vollständiges Motiv mit transparentem Hintergrund, ohne abgeschnittene Antennen, Rauchfahnen oder Dachaufbauten.
- Gemeinsame Bodenausrichtung. Der aktuelle Import verwendet unten mittig als Pivot; transparenter Leerraum beeinflusst daher die sichtbare Bodenposition und die Größe.
- Auflösung anhand des vorgesehenen maximalen Zooms bestimmen; große PNGs allein garantieren keine gute Darstellung.
- Dateinamen gemäß Loader, beispielsweise `Headquarters_t1.png`. Der aktuelle Loader bevorzugt levelgenaue `_lN`-Dateien vor Tierdateien und generischen Dateien; solche Overrides vor einem Austausch berücksichtigen.
- Herkunft und Nutzungsrechte dokumentieren. Keine Übernahme fremder Spielgrafiken ohne passende Erlaubnis.
- Im Spiel auf Nah-/Fernansicht, Überdeckung, Auswahl und mobilem Zielgerät prüfen. Einzelne schöne PNGs reichen nicht als Abnahme.

Die vorhandene Asset-Bibel beschreibt überwiegend 3D-Lieferformate und ist eine Gestaltungsvorgabe, kein Beleg fertig produzierter Grafiken. Für die Sprite-Produktion sind deren Stilvorgaben brauchbar; deren technischen Lieferformate dürfen nicht ungeprüft übernommen werden.

## Erster neuer Entwurf und nächste Abnahme

**HQ-Reihe v5:** Der Nutzer hat die mächtige v4-Endstufe bestätigt. Neun neue frühere HQ-Stufen und die unverändert übernommene Endstufe ergeben jetzt eine vollständige Auswahl von zehn Konzepten unter `art/concepts/headquarters-series-v5/`. Die Panzerfassung der Stufe 8 und die obere Breite der Stufe 9 wurden in zusätzlichen Entwürfen korrigiert. Freistellung, verbleibende geometrische Angleichung und die Laufzeitprüfung bleiben offen. Diese Aussage betrifft nur die HQ-Konzeptreihe, nicht fertige Spielgrafik oder alle anderen Gebäude.

**Fortschreibung:** Der Nutzer wünscht die höchste HQ-Stufe noch eindrucksvoller. `art/concepts/headquarters-progression-v4/` enthält den neuesten Kandidaten mit stärker gestaffeltem zentralem Turm. Auch dieser ist ein RGB-Konzept auf dunklem Hintergrund; keine Freistellung oder Laufzeitintegration erfolgt.

**Neuester Stand:** Nach der Nutzerkorrektur, dass das Hauptquartier das mächtigste Gebäude sein soll, liegt eine breitere und höhere Stufe-10-Interpretation in `art/concepts/headquarters-progression-v3/`. Sie ist ein RGB-Konzept mit bewusst dunklem Hintergrund. Die frühere v2-Endstufe ist damit gestalterisch überholt; die Stufen 1 und 5 müssen zur neuen HQ-Architektur passend weiterentwickelt werden. Die Serienproduktion ist noch nicht abgeschlossen.

Nach Zustimmung zur begrenzten Zehn-Stufen-Entwicklung wurden drei neue Hauptquartier-Ankerstufen 1, 5 und 10 unter `art/concepts/headquarters-progression-v2/` erstellt. `comparison.html` stellt sie nebeneinander dar. **Diese drei neuen Dateien sind RGB-Konzepte mit eingebackenem Schachbretthintergrund**, nicht freigestellte Sprites. Die ältere Einzelreferenz unten hat dagegen Alpha. Beide Prüfergebnisse dürfen nicht verwechselt werden. Freistellung, exakte Bildausrichtung, die sieben Zwischenstufen und Prüfung im Spiel stehen noch aus.

`art/concepts/Headquarters_t1_v1.png` wurde mit dem eingebauten Imagegen-Werkzeug neu erzeugt, ohne die alten Platzhalter als Bildreferenz zu verwenden. Prompt und Prüfgrenzen stehen neben dem Bild in `Headquarters_t1_v1.md`. Die PNG-Datei hat 1254 × 1254 Pixel und echte Alpha-Transparenz. Gestalterische Freigabe, passender Bodenpunkt, exakt übereinstimmende Spielperspektive und Prüfung im Unity-Player stehen noch aus. Die Datei ist nicht als Laufzeit-Asset eingebunden.

Als Nächstes den Entwurf gestalterisch beurteilen und die technischen Sprite-Vorgaben prüfen. Erst danach die übrigen Gebäudetypen im gleichen Stil produzieren. Ein generiertes Bild ist zunächst ein Asset-Kandidat, kein Nachweis eines fertigen Spiels.

## Fortschreibung 28.08.2026 – erste gemeinsame 3D-Reihe

Die vereinbarte Reihenfolge wurde umgesetzt: In `art/production/tier01-v1/` liegen jetzt alle 13 normalen Gebäudetypen sowie die vier realen Mauermodule auf Optikstufe 1. Die Modelle entstehen aus editierbarer Blender-Geometrie mit einer gemeinsamen orthografischen Kamera. Die PNGs sind 1024 × 1024 groß, RGBA und verwenden 112 Pixel pro Welteinheit; kein Modell wird individuell eingepasst. Eine zusätzliche `output/overview.png` zeigt alle 17 Modelle gemeinsam.

Die aktuelle Reihe ist ein detaillierter 3D-Entwurf zur Größen-, Winkel- und Identitätsprüfung, noch keine finale Stilfreigabe und noch nicht in Unity eingebunden. Ein technischer Review prüft 17 Dateien, echte Transparenz, unbeschnittene Bildränder, Grundflächen und die HQ-Hierarchie. Der maximale Kamerafehler beträgt 0,000201 Pixel. Stufe 2 bleibt bis zur gestalterischen Abnahme der vollständigen ersten Reihe gesperrt.

Für diese Arbeit wurden keine Laufzeit-, Login-, Lizenz- oder Datenbankdateien geändert. Die neuen Dateien liegen außerhalb der aktiven Unity-Resources, damit der bestehende Spielpfad unverändert bleibt.

## Fortschreibung – Tier 2

Auf Basis der bestätigten ersten Reihe wurde anschließend Tier 2 für dieselben 17 Typen erzeugt und getrennt unter `art/production/tier02-v1/` abgelegt. Die Modelle behalten ihre Tier-1-Silhouette und erhalten zusätzliche Aufbauten: unter anderem einen HQ-Kommandoturm, eine zweite Klimakammer, Kräne, weitere Tanks, einen Aussichtspunkt, eine Klinik-Erweiterung und ein Labor-Modul. Tier 2 gilt für Spiellevel 4–6. Die Exporte sind technisch geprüft; eine finale Laufzeitintegration bleibt bewusst offen.
## Tier 3 Gebäudereihe (2026-08-28)

Die dritte Gebäudereihe liegt unter `art/production/tier03-v1` und gilt für Spiellevel 7–9. Sie enthält 17 funktionale Erweiterungen auf Basis von Tier 2: 13 normale Gebäudetypen und vier Mauermodule.

- 17/17 RGBA-PNG-Exporte mit 1024 × 1024 Pixeln und identischer Orthokamera
- gemeinsame Übersicht `output/overview.png`
- editierbare Quelle `output/source/tier03.blend` und Lineup-Quelle
- `review.py`: `checks-passed`, 17 Dateien, 0 Fehler
- Review-Tests: 8/8 bestanden
- Rig-Test: maximaler Projektionsfehler `0.00020142613414009247` Pixel
- `runtimeReady: false`, `artApproved: false`: noch keine Unity-Laufzeitfreigabe

Die T3-Reihe verändert weder `Codebereich` noch Login, Lizenzprüfung, Datenbank oder Authentifizierung. Die optische Stilabnahme und die spätere Unity-Integration bleiben getrennte Gates.

## Tier 4 Gebäudereihe (2026-08-28)

Die vierte Gebäudereihe liegt unter `art/production/tier04-v1` und gilt für Spiellevel 10–12. Sie baut auf Tier 3 auf und ergänzt jedes der 17 Module um eine weitere funktionale Ebene.

- 17/17 RGBA-PNG-Exporte mit 1024 × 1024 Pixeln und identischer Orthokamera
- gemeinsame Übersicht `output/overview.png`
- editierbare Quelle `output/source/tier04.blend` und Lineup-Quelle
- `review.py`: `checks-passed`, 17 Dateien, 0 Fehler
- Review-Tests: 8/8 bestanden
- Rig-Test: maximaler Projektionsfehler `0.00020142613414009247` Pixel
- `runtimeReady: false`, `artApproved: false`: noch keine Unity-Laufzeitfreigabe

Auch T4 verändert weder `Codebereich` noch Login, Lizenzprüfung, Datenbank oder Authentifizierung.

## Tier 5 Gebäudereihe (2026-08-28)

Die fünfte Gebäudereihe liegt unter `art/production/tier05-v1` und gilt für Spiellevel 13–15. Sie baut auf Tier 4 auf und ergänzt die thematischen Funktionsdetails deterministisch.

- 17/17 RGBA-PNG-Exporte mit 1024 × 1024 Pixeln und identischer Orthokamera
- gemeinsame Übersicht `output/overview.png`
- editierbare Quelle `output/source/tier05.blend` und Lineup-Quelle
- `review.py`: `checks-passed`, 17 Dateien, 0 Fehler
- Review-Tests: 8/8 bestanden
- Rig-Test: maximaler Projektionsfehler `0.00020142613414009247` Pixel
- `runtimeReady: false`, `artApproved: false`: noch keine Unity-Laufzeitfreigabe

Auch T5 verändert weder `Codebereich` noch Login, Lizenzprüfung, Datenbank oder Authentifizierung.

## Tier 6 Gebäudereihe (2026-08-28)

Die sechste Gebäudereihe liegt unter `art/production/tier06-v1` und gilt für Spiellevel 16–18. Sie baut auf Tier 5 auf und ergänzt die kumulativen Funktionsmarker der gemeinsamen Stufenlogik.

- 17/17 RGBA-PNG-Exporte mit 1024 × 1024 Pixeln und identischer Orthokamera
- gemeinsame Übersicht `output/overview.png`
- editierbare Quelle `output/source/tier06.blend` und Lineup-Quelle
- `review.py`: `checks-passed`, 17 Dateien, 0 Fehler
- Review-Tests: 8/8 bestanden
- Rig-Test: maximaler Projektionsfehler `0.00020142613414009247` Pixel
- `runtimeReady: false`, `artApproved: false`: noch keine Unity-Laufzeitfreigabe

Auch T6 verändert weder `Codebereich` noch Login, Lizenzprüfung, Datenbank oder Authentifizierung.

## Units T1–T10 (2026-08-28)

Unter `art/production/units-v1` liegen 30 freigestellte Referenzsprites: `Shooter`, `Vehicle` und `Infantry` jeweils T1–T10. Die Tank-Soldaten sind bewusst breit, schwer und gepanzert gezeichnet; Schützen bleiben kompakt und wendig, Fahrzeuge mechanisch und dreiviertelansichtig.

- 30/30 RGBA-PNGs mit 1024 × 1024 Pixeln
- `output/overview.png` mit der vollständigen Unit-Reihe
- `output/report.json` enthält Klassen, Tiers und Asset-Dateien
- `runtimeReady: false`, `artApproved: false`: nicht in aktive Unity-Resources kopiert
- `Codebereich`, Login, Lizenzprüfung, Datenbank und Authentifizierung unverändert

## Base-Außenansichten T1–T10 (2026-08-28)

Unter `art/production/base-exterior-v1` liegen 30 freigestellte Außenansichten: je T1–T10 die Varianten `front_gate`, `left_flank` und `rear_service`. `front_gate` ist die kanonische Front-/Dreiviertelansicht; die Varianten werden getrennt gehalten, damit sie später nur bei tatsächlichem UI- oder Loaderbedarf integriert werden.

- 30/30 RGBA-PNGs mit 1024 × 1024 Pixeln
- `output/overview.png` mit der vollständigen T1–T10-Reihe
- `output/report.json` und `review.py`: `checks-passed`, 30 Dateien, 0 Fehler
- `runtimeReady: false`, `artApproved: false`: nicht in aktive Unity-Resources kopiert
- `Codebereich`, Login, Lizenzprüfung, Datenbank und Authentifizierung unverändert

## Champions v1 (2026-08-28)

Unter `art/production/champions-v1` liegen je eine Portrait- und eine Idle-Ganzkörperansicht für die sieben vorhandenen IDs `bastion`, `vega`, `diesel`, `falke`, `wall`, `kolben` und `schnitter`.

- 14/14 RGBA-PNGs mit 1024 × 1024 Pixeln
- `output/overview.png`, `output/report.json` und `review.py`
- Review: `checks-passed`, 14 Dateien, 0 Fehler; Unit-Tests: 2/2 bestanden
- `runtimeReady: false`, `artApproved: false`: nicht in aktive Unity-Resources kopiert
- Keine künstliche T1–T10-Progression; Gameplaywerte bleiben ausschließlich im vorhandenen Roster

## Payshop-Kosmetik v1 (2026-08-28)

Unter `art/production/payshop-cosmetics-v1` liegen 24 gameplay-neutrale Referenzkarten: sechs Kategorien (`elite`, `mythic`, `neon`, `industrial`, `seasonal`, `event`) für die Ziele Building, Unit, Base und Champion.

- 24/24 RGBA-PNGs mit stabilen `contentId`-Einträgen in `output/manifest.json`
- `output/overview.png` und Review: `checks-passed`, 24 Dateien, 0 Fehler; Unit-Tests: 2/2 bestanden
- Manifest markiert alle Inhalte als `gameplayNeutral: true`; keine Preis-, Stat- oder Freischaltungsdaten enthalten
- `runtimeReady: false`, `artApproved: false`; Store-/Preiszuordnung bleibt ein späteres Integrations-Gate
- `Codebereich`, Login, Lizenzprüfung, Datenbank und Authentifizierung unverändert

## Tier 7 Gebäudereihe (2026-08-28)

Die siebte Gebäudereihe liegt unter `art/production/tier07-v1` und gilt für Spiellevel 19–21. Sie baut auf der T5-Formensprache und der gemeinsamen Progressionslogik auf; jedes Modul erhält eine eigene T7-Funktionsstufe.

- 17/17 RGBA-PNG-Exporte mit 1024 × 1024 Pixeln und identischer Orthokamera
- gemeinsame Übersicht `output/overview.png`
- editierbare Quelle `output/source/tier07.blend` und Lineup-Quelle
- `review.py`: `checks-passed`, 17 Dateien, 0 Fehler; Review-Tests: 8/8 bestanden
- Rig-Test: maximaler Projektionsfehler `0.00020142613414009247` Pixel
- `runtimeReady: false`, `artApproved: false`; keine Unity-Laufzeitfreigabe
- `Codebereich`, Login, Lizenzprüfung, Datenbank und Authentifizierung unverändert

## Tier 8 Gebäudereihe (2026-08-28)

Die achte Gebäudereihe liegt unter `art/production/tier08-v1` und gilt für Spiellevel 22–24. Sie baut auf Tier 5 und der gemeinsamen Rollenlogik auf; alle 17 Module behalten Winkel, Maßstab und Modul-Fußabdruck.

- 17/17 RGBA-PNG-Exporte mit 1024 × 1024 Pixeln und identischer Orthokamera
- `output/overview.png`, `output/source/tier08.blend` und `tier08-lineup.blend`
- `review.py`: `checks-passed`, 17 Dateien, 0 Fehler; Review-Tests: 8/8 bestanden
- Rig-Test: maximaler Projektionsfehler `0.00020142613414009247` Pixel; Übersicht: `OVERVIEW_PASS`
- `runtimeReady: false`, `artApproved: false`; keine Unity-Laufzeitfreigabe
- `Codebereich`, Login, Lizenzprüfung, Datenbank und Authentifizierung unverändert

## Tier 9 Gebäudereihe (2026-08-28)

Die neunte Gebäudereihe liegt unter `art/production/tier09-v1` und gilt für Spiellevel 25–27. Sie hält dieselbe orthografische Kamera, dieselben Footprints und die sichtbare Funktionsprogression der vorherigen Reihen ein.

- 17/17 RGBA-PNG-Exporte mit 1024 × 1024 Pixeln
- `output/overview.png`, `output/source/tier09.blend` und `tier09-lineup.blend`
- `review.py`: `checks-passed`, 17 Dateien, 0 Fehler; Review-Tests: 8/8 bestanden
- Rig-Test: maximaler Projektionsfehler `0.00020142613414009247` Pixel; Übersicht: `OVERVIEW_PASS`
- `runtimeReady: false`, `artApproved: false`; keine Unity-Laufzeitfreigabe
- `Codebereich`, Login, Lizenzprüfung, Datenbank und Authentifizierung unverändert

## Tier 10 Gebäudereihe (2026-08-28)

Die zehnte und höchste Gebäudereihe liegt unter `art/production/tier010-v1` und gilt für Spiellevel 28–30. Sie schließt die angeforderte T1–T10-Produktionsliste ab. Das HQ bleibt durch die gemeinsame Hierarchieprüfung das größte und mächtigste Modul; Mauermodule behalten kompatible Footprints.

- 17/17 RGBA-PNG-Exporte mit 1024 × 1024 Pixeln und identischer Orthokamera
- `output/overview.png`, `output/source/tier10.blend` und `tier10-lineup.blend`
- `review.py`: `checks-passed`, 17 Dateien, 0 Fehler; Review-Tests: 8/8 bestanden
- Rig-Test: maximaler Projektionsfehler `0.00020142613414009247` Pixel; Übersicht: `OVERVIEW_PASS`
- `runtimeReady: false`, `artApproved: false`; keine Unity-Laufzeitfreigabe
- `Codebereich`, Login, Lizenzprüfung, Datenbank und Authentifizierung unverändert
