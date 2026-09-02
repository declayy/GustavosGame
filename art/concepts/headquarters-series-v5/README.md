# Hauptquartier – zehn Ausbaustufen als Konzeptserie

Stand: 27.08.2026. **Zehn ausgewählte Konzepte vorhanden; noch keine freigestellten, im Spiel abgenommenen Sprites.**

## Ergebnis

Die vom Nutzer bestätigte mächtige v4-Endstufe wurde unverändert als Stufe 10 übernommen. Die neun früheren Stufen wurden mit dem eingebauten Imagegen-Werkzeug aus dieser Gebäudefamilie entwickelt. Eine zusätzliche Korrektur stellt bei Stufe 8 die zwischenzeitlich veränderte Panzerfassung wieder her. Stufe 9 wurde im zweiten Lauf direkt aus der Endstufe abgeleitet, um den zuvor zu breiten Turm zu korrigieren. Beide nicht ausgewählten Erstfassungen bleiben erhalten.

`comparison.html` zeigt alle zehn ausgewählten Stufen nebeneinander mit veränderbarer Bildgröße. Die genaue Dateizuordnung, Levelbereiche und Prüfnotizen stehen in `manifest.json`. Die Einzelprompts sind als `PROMPT_tN.md` gespeichert; für Stufen 8 und 9 kommen `PROMPT_t8_correction.md` und `PROMPT_t9_correction.md` hinzu. Stufe 10 wurde in dieser Runde nicht neu generiert.

| Stufe | Level | Entwicklung | Bild |
| --- | --- | --- | --- |
| 1 | 1–3 | Kommandoposten | Headquarters_t1_concept.png |
| 2 | 4–6 | Erster Seitenflügel | Headquarters_t2_concept.png |
| 3 | 7–9 | Breite Basis | Headquarters_t3_concept.png |
| 4 | 10–12 | Befestigter Zugang | Headquarters_t4_concept.png |
| 5 | 13–15 | Operationszentrale | Headquarters_t5_concept.png |
| 6 | 16–18 | Ausgebaute Flügel | Headquarters_t6_concept.png |
| 7 | 19–21 | Geschützte Kommandoebene | Headquarters_t7_concept.png |
| 8 | 22–24 | Oberer Kommandoturm | Headquarters_t8_concept_v2.png |
| 9 | 25–27 | Turmterrasse | Headquarters_t9_concept_v2.png |
| 10 | 28–30 | Hauptquartier der Siedlung | Headquarters_t10_concept.png |

## Sichtprüfung

Alle ausgewählten Bilder wurden direkt angesehen. Die Folge zeigt erkennbare Hauptänderungen: Kernbau, erster Seitenflügel, zweiter Seitenflügel, Portal, Operationsgeschoss, aufgestockte Flügel, Panzerfassung, oberer Kontrollraum, verbreiterte Turmgalerie, abschließende Kommandokabine.

**Diese Sichtprüfung ist keine Bestätigung einer fehlerfreien Laufzeitserie:**

- Alle neuen Konzepte wurden auf dunklem Präsentationshintergrund angefordert. Freistellung mit echter Alpha-Transparenz steht aus.
- Die Grundplatte soll denselben reservierten 4×4-Plot darstellen, wird vom Generator aber nicht geometrisch identisch reproduziert.
- Bodenpunkt, Treppenposition, Perspektivdetails, Türgröße und Gebäudemaßstab schwanken. Vor Einbindung ist eine einheitliche technische Ausrichtung erforderlich.
- Der erste Stufe-9-Entwurf verbreiterte den Turm stärker als die bestätigte Endstufe. Der ausgewählte zweite Entwurf wurde deshalb direkt aus Stufe 10 abgeleitet und entfernt nur die oberste Kabine samt Funktechnik. Der konkrete Breitenrückschritt wurde gestalterisch korrigiert; eine maßhaltige Serienabnahme ist damit noch nicht erfolgt.
- Die Endstufe besitzt stärker ausgearbeitete Stützen und Außenfassungen als einige Vorstufen. Diese Änderungen dürfen nicht unbeabsichtigt zwischen Bildvarianten springen.
- Der Vergleich bei kleiner Bildbreite hilft bei der Sichtprüfung, ist aber kein Beleg für die Erkennbarkeit auf einem bestimmten Mobilgerät.
- Keine neue Grafik wurde unter `Assets/Resources` eingebunden. Keine Änderung an Spiellogik, Gebäudestufen, Kontoidentitäten, Login oder Lizenz.
- Die übrigen Gebäudetypen sind mit dieser Hauptquartier-Serie noch nicht fertig gestaltet.

## Ausgeführte Dateiprüfungen und Vorschau

- Zehn ausgewählte Bilder anhand von `manifest.json` geöffnet und als gültige PNGs geprüft: alle 1254 × 1254 Pixel, RGB, zehn unterschiedliche SHA-256-Prüfsummen.
- Alle Levelbereiche, Promptverweise, Korrekturpromptverweise und Bildverweise der Vergleichsansicht geprüft.
- Prüfsumme der übernommenen Stufe 10 mit der bestätigten v4-Datei verglichen: identisch.
- Größenregler der Vergleichsansicht mit Initialwert und beiden Grenzwerten geprüft.
- Vergleichsansicht über Chrome im Headless-Modus bei 1440 × 1300 gerendert und angesehen. Alle zehn Bilder, Titel und Beschreibungen werden dargestellt. Der Screenshot liegt als `comparison-preview.png` neben den Bildern.
- Die Prüfung verwendete ein eigenes Browserprofil im ignorierten Build-Ordner, keine Maussteuerung und keine bestehende Browsersitzung.
- Maschinelle Prüfdaten: `verification.json`. Keine Unity-Abnahme und kein Leistungsnachweis für Mobilgeräte.

## Nächster Produktionsschritt

Die ausgewählte Reihe gestalterisch abnehmen und verbleibende Geometrie-/Ausrichtungsabweichungen bereinigen. Anschließend sauber freistellen, gemeinsames Raster und Pivot herstellen, als Sprite-Serie importieren und bei Zielzoom auf dem Zielgerät prüfen. Die zehn Konzepte sind die Gestaltungsgrundlage für diese Arbeit, kein Ersatz für sie.

Die früheren v1–v4-Entwürfe bleiben unverändert erhalten. Die Nutzervorgabe „Hauptquartier als mächtigstes Gebäude“ gilt für die gesamte Serie; normale Gebäude sollen sich ihr unterordnen.
