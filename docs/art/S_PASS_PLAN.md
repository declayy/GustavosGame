# S-Qualitätsdurchlauf

Ziel: alle Produktionsreihen sichtbar auf den höchsten Qualitätsanspruch bringen.
S ist ein Abnahmeziel, kein automatisch vergebener Dateistatus.

## Aktueller Auftrag: nur Gebäude (29.08.2026)

Für die weitere Arbeit gilt der
[Plan „Gebäude einzeln auf S-Qualität“](../superpowers/plans/2026-08-29-building-s-tier.md).
Zusätzlich ist die [Machtkurve T1–T10](TIER_POWER_CURVE.md) verbindlich:
T1 zeigt einen hochwertigen, aber sichtbar provisorischen Anfängerzustand;
T10 eine erst nach jahrelangem Ausbau glaubwürdige Endgame-Form.
Zuerst das HQ als Maßstab, danach jeweils eine Gebäudefamilie T1–T10 mit
begründeter Sichtabnahme. Automatische Farb-/Kantenwerte vergeben keine
gestalterische S-Freigabe. Die nachfolgende breite Produktionsreihenfolge
ist historischer Kontext und erweitert diesen aktuellen Auftrag nicht.

## Kontextprüfung nach LEWZ-Referenz

Die neue [LEWZ-Referenz- und Gap-Analyse](LEWZ_REFERENZ_GAP_ANALYSE.md) zeigt,
dass isolierte Gebäudegrafiken allein keine S-würdige Gesamtansicht ergeben.
Die familienweise Gebäudeproduktion bleibt bestehen. Nach den ersten vier
T1-Ankergebäuden wird jedoch eine vollständige Basis-Vertikalscheibe mit
Umgebungsdichte, Zuständen, Gebäudeauswahl und Kern-HUD geprüft. Danach wird jede
weitere Gebäudereihe sowohl freigestellt als auch in diesem Kontext abgenommen.

LEWZ ist dabei nur die Mindestmesslatte für Umfang und Dichte. Die alte, enge
Mobile-Oberfläche wird nicht kopiert. GustavosGame muss die Referenz durch bessere
Komposition, konsistentere 2,5D-Art, funktionale Animation, klarere Bedienung und
echte responsive Smartphone-/Desktop-Layouts sichtbar übertreffen. Ein bloßes
Erreichen der Referenzqualität erhält keine S-Freigabe.

## Verbindliche Gestaltung

Zurückeroberte Industrie-Enklave: dunkler lackierter Stahl, verwitterter Beton,
Rost an konstruktiv plausiblen Stellen, zurückhaltende rote Stoffmarkierungen und
wenige warme Arbeitslichter. HQ bleibt auf jedem Tier das größte Hauptgebäude.
Große und mittlere Formen müssen auch bei 128/256 px erkennbar sein.
Mikrodetails ersetzen keine gute Silhouette. T1 ist handwerklich hochwertig,
zeigt aber knappe Mittel und einen unvollständigen Anfängerzustand. T10 ist
ultra mächtig und sichtbar jahrelang ausgebaut, nicht bloß voller oder heller.

## Technische Abnahme

- Echte RGBA-Transparenz; ein aufgemaltes Schachbrett wird verworfen.
- Gleiches orthografisches 30°/-45°-Kameramodell für native Weltassets.
- Winkel, Maßstab, Bodenpivot und vollständige Objektgrenzen werden geprüft.
- Grundrender, Quellen, Prompts, Hashes und Sichtprüfung bleiben nachvollziehbar.
- Kein Asset wird allein wegen einer Existenz- oder Alphaprüfung als S bewertet.
- Finale Freigabe benötigt auch die Prüfung im Unity-Spiel, derzeit nicht verfügbar.
- Login, Lizenz und Gameplaywerte werden durch diesen Durchlauf nicht geändert.

## Reihenfolge

1. Base-Außenansichten: T1-Leitmotiv, danach T2–T10 und drei reale Blickvarianten.
2. Gebäude: alle T1-Familien gemeinsam vergleichen, dann tierweise bis T10.
3. Schützen, breite menschliche Tanks und Fahrzeuge T1–T10 ohne Stilbruch.
4. Zombies und Champions an gemeinsame Licht-/Materialregeln angleichen.
5. Terrain, Dekoration, Weltknoten, Kosmetik und Zustände vervollständigen.
6. UI und abschließende Integrationsprüfung.

## Aktueller erster Durchlauf

`base-t01-concept-r1.png` ist eine hochwertige Stilreferenz, aber kein fertiger
Sprite: die Bildgenerierung lieferte RGB mit gemaltem Schachbrett, auch beim
Korrekturversuch. Deshalb nicht in Resources kopieren. Der native Blender-Pass
setzt die Richtung mit echter Geometrie und Alphaausgabe um. Neue Quellbilder
für Materialien dürfen als Texturen auf native Geometrie gelegt werden.

Keine S-Freigabe bisher. Vorhandene v2-Dateien bleiben als Rückfall erhalten.

## Base-Fortsetzung: unterscheidbare Bauphasen

Die Grundfläche und Kamera bleiben identisch. Ausbauten verändern das Gebäude,
nicht seine Exportvergrößerung. Zuerst alle zehn Hauptansichten vergleichen,
danach die zwei weiteren realen Blickrichtungen rendern.

| Tier | Neuer sichtbarer Schwerpunkt |
| --- | --- |
| T1 | Breiter Kommandobunker, offene Wachtürme, einfache Stahltore |
| T2 | Auskragender Kommandovordach-Riegel, verstärkter Zugang |
| T3 | Zurückgesetzte obere Einsatzzentrale |
| T4 | Geschlossenes Torhaus und gepanzerte Turmkabinen |
| T5 | Abgeschrägte Torpanzerung und massive Außenpfeiler |
| T6 | Zwei hohe HQ-Seitenbastionen und breite taktische Brücke |
| T7 | Seitliche Energieanlage und klar erkennbare Sensorplattformen |
| T8 | Breite gepanzerte HQ-Schultern, schwere Turmkronen |
| T9 | Zitadellenkrone mit auf allen Seiten gestalteter Fassade |
| T10 | Geteilte vertikale Kronenflügel, schwerster Befehlsstand |

Nach jedem Geometrieumbau müssen alle drei Ansichten eines Tiers dieselbe
Quellversion verwenden. Prüfberichte speichern Hashes beim Rendern und lehnen
veraltete Bilder ab; ein später gelesener neuer Blend-Hash ist kein Nachweis
für ein zuvor erzeugtes Bild.
