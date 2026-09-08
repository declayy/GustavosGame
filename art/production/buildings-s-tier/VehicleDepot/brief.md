# VehicleDepot — verbindliche Vorbeschreibung T1–T10

Stand: 08.09.2026. Revision 1. Status: **Entwurfsbeschreibung, keine S-Freigabe**.
Setzt die verbindliche Machtkurve aus `docs/art/TIER_POWER_CURVE.md` um. Keine Installation in Resources.

## 1. Aufgabe und Identität

Das VehicleDepot ist die Wartungs- und Bergestätte der Siedlung. T1 ist ein offener
Reparaturunterstand mit einem Tor, Handwerkzeug und Ersatzteilhaufen. T10 ist derselbe
Standort nach jahrelangem Ausbau zum gepanzerten Berge- und Wartungskomplex mit mehreren
schweren Toren, Kränen und gesicherten Werkstattzonen.

Die Familienidentität entsteht aus drei Formen, die über die Reihe wachsen: eine breite
Toröffnung (Fahrzeugmaßstab), ein darüber auskragender Werkstatthallen- oder
Kranurteil und ein seitlicher Funktions-/Versorgungstrakt. T1 zeigt diese Merkmale in
kleiner, offener, provisorischer Form. Erst T3 besitzt einen geschlossenen Werkstattkern,
erst T6 eine vollwertige Hallenebene mit Kranbahn; T10 verbindet mehrere Tore, Hebegerät
und gesicherte Zonen zur finalen Wartungsfestung. Das Gebäude muss auch ohne Fahrzeuge
und Beschriftung als Werft/Werkstatt erkennbar sein.

### Rang innerhalb der Base

- Das HQ bleibt auf jeder Stufe der mächtigste Bau. Das VehicleDepot wirkt in T10
  maximal als seine eigene Funktion: schwerer, breiter, technisch dichter — nie als
  zweites HQ, nie als Wohnhaus mit Garage.
- Fahrzeugmaßstab prägt jede Stufe: Die Torbreite orientiert sich an einer Welt­einheit
  Fahrzeugbreite und wächst nicht ins Spielerische. Menschliche Bezugselemente
  (Türen, Stufen, Geländer) bleiben konstant klein.
- Grundflächenbudget: 3 × 3 Welteinheiten (bewusst kleiner als das 4 × 4 des HQ),
  gleiche Kamera, gleicher Exportmaßstab wie in der übrigen Reihe.

### Bleibt in jeder Stufe erhalten

- Eine breite Fahrzeugtoröffnung an der Vorderseite. Position, Breite und
  Laufrichtung bleiben; spätere Tore schließen sich seitlich an.
- Ein Hallenkörper, der von der offenen T1-Abdachung zum geschlossenen
  T10-Gebäudekomplex wächst. Keine runden Türme als Hauptmotiv.
- Ein seitlicher Funktions-/Versorgungstrakt (Werkbank-Zone rechts, Lager-Zone links),
  der in T1 als schmaler offener Anbau und in T10 als gesicherter Massivtrakt erscheint.
- Ein einzelner dunkelroter Identitätsstreifen am Werkstatteingang; Material und
  Position bleiben konstant.
- Klarer konstruktiver Zusammenhang: Jede neue Hallen- oder Kraneinheit wird vom
  Tragkörper getragen. Kein schwebendes Gerät als Dekoration.
- Menschlicher Maßstab: Arbeitstüren, Stufen, Geländer und Werkzeugstationen wachsen
  nicht mit dem Tier.

### Feste Darstellung

- Gemeinsames orthografisches Kamerarig: Unity Pitch 30°, Yaw −45°, Roll 0°.
- Exportvertrag: 1024 × 1024, 112 Pixel/Welteinheit, Ursprung (512, 768) von links
  oben, Pivot (0.5, 0.25).
- Gleiche Kamera, Beleuchtung und Exportmaßstab für alle Tiers. Kein individueller Zoom,
  kein Auto-Crop.
- Kaltes, weiches Tageslicht von oben links; an Eingang und Prüfgrube warme
  Arbeitslichter. Keine Nachtaufnahme, kein Nebel vor der Silhouette.

### Material und Bildqualität

Beton-Fundamente und Hallenverkleidungen in verwittertem warmgrauem Beton; Tore und
Traggurte aus dunklem Graphitstahl; Rost an Ablaufkanten, Schienen und Befestigungen.
Sichtbare Schweißnähte und Reparaturplatten an Tragpunkten, keine gleichmäßige
Schmutzschicht. Große ruhige Flächen lassen die Halle lesbar; mittlere Details
(Torprofile, Kranbahn, Lüftergruppen, Werkbänke) erzählen die Funktion; kleine
Schrauben unterstützen die Nahansicht, bestimmen aber nicht die Silhouette.

## 2. Verbindliche Tiermatrix

„Links/rechts" meint vom Haupttor aus gesehen. Neue Bauteile müssen im festen Blick
sichtbar sein; falls der Hallenkörper sie verdeckt, wird ihre Platzierung angepasst.

| Tier / Level | Hauptveränderung | Bleibt sichtbar | Noch ausdrücklich nicht vorhanden |
| --- | --- | --- | --- |
| T1 / 1–3 | Offener Reparaturunterstand mit einem Tor, Satteldach, Werkbank und Ersatzteilhaufen. | Tor, Laufsteg und seitliche Werkbank bilden das frühe Familienzeichen. | Vollständig geschlossene Halle, Kranbahn, zweite Toröffnung und schwere Panzerung. |
| T2 / 4–6 | Der Torbereich erhält eine erste feste Torwand mit Schiebetor und Bodenprofilen. | Der offene T1-Unterstand bleibt vollständig erkennbar. | Große Hallenflügel und zusätzliche Krane. |
| T3 / 7–9 | Aus der Abdachung wird ein geschlossener Werkstattkern mit festen Seitenwänden und Dach. | Torachse und seitliche Werkbank bleiben auf derselben Anordnung. | Vollwertige Kranbahn, zweite Torfront und gesicherter Lagerflügel. |
| T4 / 10–12 | Rechter Funktionsflügel mit Werkbank-Zone, Werkzeugschrank und Lüftergruppe. | Geschlossener Werkstattkern und Haupttor. | Linker Lagerflügel und schwere Hallenausstattung. |
| T5 / 13–15 | Linker Lager-/Ersatzteilflügel ergänzt die breite Anlage. | Rechte Werkstatt bleibt asymmetrisch erkennbar. | Kranbahn und massive geschützte Zonen. |
| T6 / 16–18 | Vollwertige Hallenebene mit Kranbahn und erhöhtem Dachaufbau. | Kern, beide niedrigen Flügel und Haupttor. | Hohe Lagerbastionen und geschlossenes Endgame-Gerüst. |
| T7 / 19–21 | Beide Flügel wachsen zu tragenden Massivtrakten mit Lüftungs- und Versorgungsanlagen. | Kranbahn bleibt zentraler Hauptfokus. | Zweite Torfront und vollständig geschlossenes Endgame-Gerüst. |
| T8 / 22–24 | Zweite schwere Toröffnung an der seitlichen Hallenfront; die Anlage wird zur Großwerft. | Kranbahn, Funktionsflügel und Haupttor bleiben ablesbar. | Oberer Bergekran-Stand und geschlossener Endgame-Mantel. |
| T9 / 25–27 | Großer hebender Bergekran-Stand mit Ausleger; beinahe geschlossene Kontur. | Kranbahn und zwei Toröffnungen bleiben sichtbar getrennt. | Finale geschlossene Endgame-Hülle mit voller zweiter Torfront. |
| T10 / 28–30 | Gepanzerter Berge- und Wartungskomplex: zwei schwere Torfronten, großer Bergekran, gesicherte Werkstatt- und Lagertrakte. | Die ursprüngliche Torachse und alle gewachsenen Zonen bleiben lesbar. | Fantasietürme, Laser, übergroße Waffen oder beliebiger weiterer Höhenausbau. |

Die Matrix ersetzt die vorläufige VehicleDepot-Tierfolge im allgemeinen Plan. Zehn
bauliche Zustände, nicht zehn Qualitätsstufen.

## 3. Vollständige Beschreibung pro Tier

### T1 — Offener Reparaturunterstand

Eine schmale offene Abdachung auf zwei Pfostenreihen schützt einen einzelnen
Fahrzeugarbeitsplatz. Ein weites Tor, eine einfache Werkbank mit Werkzeugwand und ein
kleiner Ersatzteilhaufen an der rechten Seite erklären die Funktion. Kabel führen zu
einem externen Notstromkasten. Rund um den Kern bleibt sehr viel des 3×3-Budgets frei.
Die Materialien sind hochwertig dargestellt, aber sichtbar gebraucht, gemischt und knapp.

**Abnahme:** Kleiner, offener Anfang; klar kleiner und unvollständiger als T3. Drei
Familienzeichen (Tor, Laufsteg, Werkbank) sind erkennbar.

### T2 — Geschützter Zugang

Der offene Unterstand bleibt. Um die Toröffnung wächst eine erste feste Torwand mit
einfachem Schiebetor, seitlichen Schutzwangen und einem festen Bodenprofil. Ein
niedriger umlaufender Fundamentrahmen zeigt die geplante Grundfläche. Notstrom und
Werkzeug werden in einer geschützten Nische zusammengefasst.

**Abnahme:** T1/T2 unterscheiden sich durch Tiefe und Masse des Torzugangs, auch bei
abgeschalteten Leuchten.

### T3 — Geschlossener Werkstattkern

Der T1-Unterstand bleibt im Zentrum lesbar, wird aber von einem geschlossenen
Werkstattkern mit festen Seitenwänden, schweren Eckpfosten und einem durchgehenden Dach
umfasst. Die Werkbank-Zone ist fest eingebaut, der Ersatzteilhaufen wird zum geordneten
Regal. Gemischte alte Platten bleiben an einzelnen Flächen sichtbar.

**Abnahme:** Der geschlossene Kern ist der erste große Silhouettensprung. In einem
Schwarzbild dürfen T1 und T3 nicht wie dasselbe Gebäude wirken.

### T4 — Eigene Werkstatt

Der geschlossene Kern erhält rechts seinen ersten Funktionsflügel: geschlossene
Werkstattzone mit Werkbankreihe, Werkzeugschrank, Lüftergruppe und geschütztem
Werkzeugausgang. Der Flügel ist konstruktiv am Kern verankert und bleibt niedriger als
der Hallenfirst. Links bleibt das Fundament frei.

**Abnahme:** Erste große seitliche Masse erzeugt bewusste Asymmetrie.

### T5 — Vernetzte Lagerung

Der Kern mit Werkstattflügel erhält links einen Lager- und Ersatzteilflügel mit
geschlossenem Lagerraum, gesichertem Ausgang und einfacher Regalreihe. Lager- und
Werkstattflügel unterscheiden sich sichtbar in Aufbau und Dachtechnik, nutzen aber
dieselben konstruktiven Kanten und Materialien.

**Abnahme:** Zweite Schulter verbreitert die Form klar. Noch keine Kranbahn, keine
Kopie des rechten Flügels.

### T6 — Vollwertige Halle

Über dem Kern entsteht eine vollwertige Hallenebene mit erhöhtem Dachaufbau und einer
durchgehenden Kranbahn. Die neue Hauptform wächst sichtbar aus dem tragenden Kern und
besitzt geschützte abgeschrägte Ecken. Seitliche Lüftungsaufsätze, eine schmale
Lichtbandzone und eine klare Traufkante geben der Halle ihren Abschluss.

**Abnahme:** Die neue hallenerhöhte Kranebene ist der zweite große Silhouettensprung.

### T7 — Geschützte Trakte

Beide niedrigen Funktionsflügel wachsen zu tragenden Massivtrakten. Angeschrägte
Außenschalen, kräftige Pfeiler und tiefe Wartungsnischen flankieren die Hallenebene.
Rechts bleibt die Werkstatt an Werkbankzone und Lüftern erkennbar, links das Lager an
seinen gesicherten Ausgängen. Deutliche Rücksprünge verhindern einen einzigen grauen
Block.

**Abnahme:** Die höheren Seitenkörper unterscheiden T7 klar von T6; Kranbahn und
Haupttor bleiben sichtbar.

### T8 — Zweite Torfront

Ein zweites schweres Tor an der seitlichen Hallenfront macht die Anlage zur Großwerft.
Die neue Torachse ist leicht zurückgesetzt, besitzt ein geschütztes Torhaus und
verkürzte Gleis-/Bodenprofile. Unterhalb bleiben die seitlichen Rücksprünge und die
frühere Werkstattzone ablesbar.

**Abnahme:** Eine neue zusammenhängende Torfassade verändert die Silhouette deutlich.

### T9 — Bergekran

Über der Kranbahn wächst ein kompakter, hebender Bergekran-Stand mit sichtbarem
Ausleger und Tragwerk. Gleichzeitig verbinden große äußere Panzerflächen beide Trakte
konstruktiv mit der Hallenmitte. Schräg verlaufende Schutzkanten und tiefe Fugen
schließen den zuvor offeneren Eindruck.

**Abnahme:** Neuer oberer Schwerpunkt und beinahe geschlossene Kontur; bleibt sichtbar
unterhalb der finalen T10-Hülle.

### T10 — Berge- und Wartungskomplex

Die höchste Stufe ist ein ultra mächtiger, vollständig integrierter Berge- und
Wartungskomplex mit breiter gepanzerter Basis, zwei schweren Torfronten, großem
Bergekran über der Kranbahn und gesicherten Werkstatt- und Lagertrakten. Der Endgame-
Mantel verbindet Krone, Trakte und Tore zu einer Form, die T9 noch nicht besitzt. Die
ursprüngliche Torachse, der gewachsene Kern und beide unterschiedlichen Funktionsseiten
sind weiterhin erkennbar. Auch ohne Fahrzeuge, Banner und Licht wirkt T10 als
Jahrzehnte-projekt von Wartungspersonal.

**Abnahme:** Bereits als Schwarzbild ist T10 klar das Ergebnis jahrelanger Entwicklung —
eines, das nicht wie ein zweites HQ aussieht.

## 4. Negativvorgaben für jede Generierung

Keine Fahrzeuge als Größenersatz und keine in die Geometrie gemalten Truppen. Kein
Panorama, keine umgebende Stadt, keine vollständige Außenmauer. Keine Aufschriften,
Logos, Tiernummern oder UI. Keine perspektivische Flucht, kein individueller Zoom, keine
frei erfundene Sockelplatte. Keine einheitliche Rauschschicht auf allen Flächen.