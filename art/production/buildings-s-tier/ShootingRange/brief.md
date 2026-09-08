# ShootingRange — verbindliche Vorbeschreibung T1–T10

Stand: 08.09.2026. Revision 1. Status: **Entwurfsbeschreibung, keine S-Freigabe**.
Setzt die verbindliche Machtkurve aus `docs/art/TIER_POWER_CURVE.md` um. Keine Installation in Resources.

## 1. Aufgabe und Identität

Die ShootingRange ist die Schießbahn-Anlage der Siedlung: ein langer, klar abgegrenzter
Feuerkorridor mit Kugelfang, Schutzblenden und überdachtem Schützenstand. T1 ist eine
schlichte offene Erdbahn mit einfachem Kugelfang und freiem Schießplatz. T10 ist derselbe
Standort nach jahrelangem Ausbau zur schwer gesicherten Trainingsanlage mit gepanzerten
Ständen, Bahn-Unterteilung, Munitions- und Wartungszone.

Die Familienidentität entsteht aus drei Formen, die über die Reihe wachsen: die lange
Schießbahn (als zentraler linearer Korridor), der dahinter aufragende Kugelfang (Impakt-
oder Panzerschutz) und eine seitliche Begleitzone aus Schützenstand, Munitionsvorrat und
Sicherungs-/Wartungsanbau. T1 zeigt diese Merkmale klein, offen und improvisiert; T10 ist
eine gepanzerte Trainingseinrichtung. Längsausrichtung und Kugelfang bleiben in jeder
Stufe erhalten; keine radialen Ränge, keine Zuschauertribüne als Hauptmotiv.

### Rang innerhalb der Base

- Das HQ bleibt auf jeder Stufe der mächtigste Bau. Die ShootingRange wirkt in T10
  maximal als ihre eigene Funktion: lang, technisch, mit klarer Absperrung — nie als
  zweites HQ, nie als Barracks-Kopie.
- Die Bahn ist das Hauptmaß: Sie liegt zentral, wird von Stufe zu Stufe länger
  verfügbar und bleibt bei jeder Stufe als gerade Linie ablesbar.
- Grundflächenbudget: 3 × 3 Welteinheiten (gleiches Format wie VehicleDepot, kleiner
  als das 4 × 4 des HQ), gleiche Kamera, gleicher Exportmaßstab wie in der übrigen Reihe.

### Bleibt in jeder Stufe erhalten

- Eine durchgehende gerade Schießbahnachse von der Vorderkante zum Kugelfang.
- Ein Kugelfang als rückwärtiger Abschluss, von der offenen Erd-/Holzwand zum
  gepanzerten Impaktblock wachsend.
- Ein Schützenstand an der Vorderkante, der vom freien Bodenprofil zum gedeckten
  Stahlbetonstand mit Schutzblenden wächst.
- Eine seitliche Begleitzone (Munitions-/Wartungsanbau), die in T1 als einfacher
  Werkzeugtisch und in T10 als gesicherter Funktionsflügel erscheint.
- Absperrungen/Seitenwände, die den Schusskorridor sichtbar eingrenzen; in T1
  als niedrige Leitplanken, in T10 als hohe gepanzerte Trennwände mit Ständern.
- Eine einzelne dunkelrote Kennzeichnung am Bahnbeginn; Material und Position bleiben
  konstant.
- Menschlicher Maßstab: Schützentische, Stände, Treppen und Absperrungen wachsen
  nicht mit dem Tier.

### Feste Darstellung

- Gemeinsames orthografisches Kamerarig: Unity Pitch 30°, Yaw −45°, Roll 0°.
- Exportvertrag: 1024 × 1024, 112 Pixel/Welteinheit, Ursprung (512, 768) von links
  oben, Pivot (0.5, 0.25).
- Gleiche Kamera, Beleuchtung und Exportmaßstab für alle Tiers. Kein individueller Zoom,
  kein Auto-Crop.
- Kaltes, weiches Tageslicht von oben links; am Schützenstand und am Kugelfang warme
  Arbeitslichter. Keine Nachtaufnahme, kein Nebel vor der Silhouette.

### Material und Bildqualität

Verwittertes warmgraues Erdreich und Beton an Bahn und Kugelfang; dunkler Graphitstahl an
Standblenden und Ständern; Holz und Schweißplatten an den frühen improvisierten Teilen.
Rost an Ablaufkanten, Befestigungen und Punktionsflächen. Große ruhige Bahnflächen lassen
die Anlage lesbar; mittlere Details (Blenden, Bahn-Unterteilungen, Munitionsregale,
Stand Gebäude) erzählen die Funktion; kleine Schrauben unterstützen die Nahansicht,
bestimmen aber nicht die Silhouette.

## 2. Verbindliche Tiermatrix

„Vorne" ist der Schützenstand, „hinten" ist der Kugelfang. Neue Bauteile müssen im festen
Blick sichtbar sein; falls der Baukörper sie verdeckt, wird ihre Platzierung angepasst.

| Tier / Level | Hauptveränderung | Bleibt sichtbar | Noch ausdrücklich nicht vorhanden |
| --- | --- | --- | --- |
| T1 / 1–3 | Offene Erdbahn mit einfachem Holz-/Erdkugelfang, freiem Schützenplatz und Werkzeugtisch. | Bahnachse, Kugelfang und seitliche Absperrung bilden das frühe Familienzeichen. | Gedeckter Stand, gepanzerte Blenden, Bahn-Unterteilung und Munitionsflügel. |
| T2 / 4–6 | Der Schützenbereich erhält eine erste feste Bahnwand mit Bodenprofil und niedrigen Seitenblenden. | Die offene T1-Bahn bleibt vollständig erkennbar. | Geschlossener Standaufbau und schwere Panzerung. |
| T3 / 7–9 | Ein überdachter Schützenstand mit Schutzblenden und Munitionstisch wird fest gebaut. | Bahnachse und Kugelfang bleiben auf derselben Anordnung. | Bahn-Unterteilung, gesicherter Funktionsflügel und schwerer Impaktblock. |
| T4 / 10–12 | Rechter Funktionsanbau mit Munitionsregal, Wartungstisch und Werkzeugwand. | Gedeckter Stand, Bahn und einfacher Kugelfang. | Bahn-Unterteilung und Panzerpaket am Kugelfang. |
| T5 / 13–15 | Linke Zieltrennwand ergänzt den Korridor; erste Distanzmarken im Bahnmaterial. | Rechte Funktionszone bleibt asymmetrisch erkennbar. | Panzerblenden und materielle Stand-Umbauung. |
| T6 / 16–18 | Die Bahn wird in zwei Zielzonen unterteilt, der Kugelfang erhält eine tragende Stahlkante. | Kern, Funktionsseite und Hauptachse bleiben ablesbar. | Durchgehend gepanzerte Standwand und Hochblenden. |
| T7 / 19–21 | Beide Standblenden und die Seitenwand wachsen zu tragenden Panzerungen mit Ständern. | Bahnlinie bleibt zentraler Hauptfokus. | Geschlossenes Munitionshaus und vollflächige Panzerwand zum Gelände. |
| T8 / 22–24 | Ein gesichertes Munitions- und Wartungshaus ersetzt den offenen Funktionsanbau. | Panzerstand, Unterteilungsblenden und Kugelfang bleiben ablesbar. | Hochgeschlossene Panzerblende über die ganze Bahn und Endgame-Festung. |
| T9 / 25–27 | Der Kugelfang wird zum massiven gepanzerten Impaktblock mit Ständerwerk; die Kontur schließt sich. | Stand, Funktionshaus und Zwei-Zonen-Bahn bleiben sichtbar getrennt. | Vollständig geschlossene Endgame-Hülle mit Deckelsystem. |
| T10 / 28–30 | Schwer gesicherte Trainingsanlage: gepanzerter Schützenstand, Zwei-Zonen-Bahn, Impaktblock und gesichertes Funktionshaus in einer zusammenhängenden, langen Form. | Die ursprüngliche Bahnachse und alle gewachsenen Zonen bleiben lesbar. | Fantasietürme, Laser, übergroße Waffen, zweite HQ-Symbolik oder beliebiger weiterer Höhenausbau. |

Die Matrix ersetzt die vorläufige ShootingRange-Tierfolge im allgemeinen Plan. Zehn
bauliche Zustände, nicht zehn Qualitätsstufen.

## 3. Vollständige Beschreibung pro Tier

### T1 — Offene Erdbahn

Eine schmale, lange Erdbahn mit zwei niedrigen Seitenleitplanken führt von einer freien
Schießlinie zum einfachen Holz- und Erdwall-Kugelfang. Ein einfacher Werkzeug-/Munitionstisch
an der rechten Seite, Zielsockel auf der Bahn und ein paar Zielmarkierungen erklären die
Funktion. Rund um den Korridor bleibt viel des 3×3-Budgets frei. Die Materialien sind
hochwertig dargestellt, aber sichtbar gebraucht und knapp.

**Abnahme:** Kleine, offene Anfangslänge; klar kleiner und unvollständiger als T3. Drei
Familienzeichen (Bahnachse, Kugelfang, Absperrung) sind erkennbar.

### T2 — Fester Bahnbeginn

Die offene Bahn bleibt. Um die Schießlinie wächst eine erste feste Bahnwand mit klarem
Bodenprofil, niedrigen seitlichen Schutzblenden und befestigten Zielsockeln entlang der
Bahn. Ein niedriger umlaufender Fundamentrahmen zeigt die geplante Grundfläche.

**Abnahme:** T1/T2 unterscheiden sich durch Tiefe und Masse des Bahnbeginns, auch bei
abgeschalteten Leuchten.

### T3 — Überdachter Schützenstand

Der T1-Korridor bleibt lesbar, wird aber am vorderen Ende von einem überdachten
Schützenstand mit Seitenblenden, Munitionstisch und Schutzständer umfasst. Der Kugelfang
bleibt einfach; gemischte alte Platten bleiben an einzelnen Flächen sichtbar.

**Abnahme:** Der gedeckte Stand ist der erste große Silhouettensprung. In einem
Schwarzbild dürfen T1 und T3 nicht wie dasselbe Gebäude wirken.

### T4 — Funktionsseite

Der gedeckte Stand erhält rechts seinen ersten Funktionsanbau: Munitionsregal,
Wartungstisch mit Werkzeugwand und geschützten Zugang. Der Anbau ist konstruktiv am
Stand verankert und bleibt niedriger als das Standdach. Links bleibt die Bahn offen.

**Abnahme:** Erste seitliche Masse erzeugt bewusste Asymmetrie.

### T5 — Zieltrennwand

Zwischen Stand und Kugelfang wächst eine linke Zieltrennwand; zusammen mit Distanzmarken
im Bahnmaterial wird die Linienführung klarer. Die rechte Funktionszone bleibt als
Werkzeugwand erkennbar.

**Abnahme:** Der Korridor wird räumlich greifbar und klar von einer offenen Betonfläche
unterscheidbar.

### T6 — Zwei-Zonen-Bahn

Die Bahn wird durch eine mittige Querblende in zwei Zielzonen unterteilt; der Kugelfang
erhält eine tragende Stahlkante und erste stabile Ständer. Der unterteilte Korridor wird
die neue Hauptform.

**Abnahme:** Die Bahn-Unterteilung ist der zweite große Silhouettensprung.

### T7 — Panzerblenden

Beide Seitenblenden und die Standwand wachsen zu tragenden Panzerungen mit kräftigen
Ständern und sichtbaren Rücksprüngen. Recht bleibt die Funktionszone, links das
Bahnsystem erkennbar.

**Abnahme:** Die höheren Seitenkörper unterscheiden T7 klar von T6; Bahnachse und
Kugelfang bleiben sichtbar.

### T8 — Funktionshaus

Der offene Funktionsanbau wird zum gesicherten Munitions- und Wartungshaus mit schweren
Ecken, Rolltor und Lüftungsschlitzen. Der Korridor daneben bleibt ablesbar und erhält
eine feste Bahnkante.

**Abnahme:** Eine neue zusammenhängende Gebäudefassade verändert die Silhouette deutlich.

### T9 — Impaktblock

Der Kugelfang wächst zum massiven gepanzerten Impaktblock mit Ständerwerk, schrägen
Schutzkanten und gepanzerter Rückwand. Die beiden Zonen des Korridors bleiben offen
erkennbar und gleichzeitig von Panzerblenden gefasst.

**Abnahme:** Neuer rückwärtiger Schwerpunkt und beinahe geschlossene Kontur; bleibt
sichtbar unterhalb der finalen T10-Hülle.

### T10 — Trainingsfestung

Die höchste Stufe ist eine ultra mächtige, lang gestreckte, vollständig integrierte
Trainingsanlage: gepanzerter Schützenstand mit Decke, Zwei-Zonen-Korridor mit hohen
Blenden, gesichertes Munitions-/Wartungshaus und massiver Impaktblock mit Krone. Die
ursprüngliche Bahnachse und alle gewachsenen Zonen sind weiterhin erkennbar. Auch ohne
Figuren, Banner und Licht wirkt T10 als Jahrzehnteprojekt eines Schießplatzes — eines,
der nicht wie eine Barracks-Kaserne aussieht.

**Abnahme:** Bereits als Schwarzbild ist T10 klar das Ergebnis jahrelanger Entwicklung,
lang und technisch dichter als jede Vorstufe.

## 4. Negativvorgaben für jede Generierung

Keine Truppen oder Schießfiguren als Größenersatz und keine in die Geometrie gemalten
Personen. Kein Panorama, keine umgebende Stadt, keine vollständige Außenmauer. Keine
Aufschriften, Logos, Tiernummern oder UI. Keine Zielscheiben-Bilder im Raster; Ziele
bleiben einfache geometrische Sockel/Platten. Keine perspektivische Flucht, kein
individueller Zoom, keine frei erfundene Sockelplatte. Keine einheitliche Rauschschicht
auf allen Flächen.