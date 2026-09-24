# Hospital — verbindliche Vorbeschreibung T1–T10

Stand: 08.09.2026. Revision 1. Status: **Entwurfsbeschreibung, keine S-Freigabe**.
Setzt die verbindliche Machtkurve aus `docs/art/TIER_POWER_CURVE.md` um. Keine Installation in Resources.

## 1. Aufgabe und Identität

Das Hospital ist die medizinische Versorgungsanlage der Siedlung: ein umgebauter Schutzraum, der
über die Reihe zu einer Festungsklinik wächst. T1 ist eine kleine Behandlungsstation in einem
improvisierten Schutzraum mit Notstromaggregat. T10 ist dieselbe Station nach langer Entwicklung
zur autarken Festungsklinik mit Aufnahme, Operations-, Isolations- und Versorgungstrakt.

Die Familienidentität entsteht aus vier Formen, die über die Reihe wachsen: der helle zentrale
Behandlungskern (Arbeitslichter, saubere Werkbänke, OP-Leuchten), der vorgelagerte Aufnahmebereich
an der Vorderkante (Zugang, Ambulanz-Puffer, Wartefläche), ein seitlicher Isolations-/Sanitärflügel
(eigener kleiner Baukörper mit geschlossener Fassade) und ein Versorgungs-/Lageranbau mit
Energiemodul. T1 zeigt alle vier Merkmale klein, offen und improvisiert; T10 ist eine gepanzerte
Festungsklinik. Die Formen bleiben in jeder Stufe erhalten; nie ein HQ-Bunker, nie eine Kaserne,
nie ein Wohnhaus.

### Rang innerhalb der Base

- Das HQ bleibt auf jeder Stufe der mächtigste Bau. Das Hospital wirkt in T10 maximal als seine
  eigene Funktion: klinisch, hell, gesichert, mit klarer medizinischer Lesart — nie als zweites HQ.
- Grundflächenbudget: 3 × 3 Welteinheiten (gleiches Format wie VehicleDepot/ShootingRange,
  kleiner als das 4 × 4 des HQ), gleiche Kamera, gleicher Exportmaßstab.
- Das helle medizinische Kernmaterial (heller Lack, saubere Flächen) unterscheidet die Familie
  sichtbar von den dunklen Industriegebäuden.

### Bleibt in jeder Stufe erhalten

- Ein heller, sauberer Behandlungskern mit Arbeitslichtern als Zentrum.
- Ein Aufnahmebereich an der Vorderkante (negative Z), vom offenen Vordach zum geschützten
  Aufnahmevorbau wachsend.
- Ein geschlossener Isolations-/Sanitärflügel, der als eigener Baukörper seitlich ansetzt.
- Ein Versorgungsanbau mit Energiemodul (Notstrom/Generator), der in T10 zum gesicherten
  Versorgungstrakt wird.
- Eine einzelne dunkelrote Kennzeichnung (medizinisches Kennzeichen) am Aufnahmeeingang;
  Material und Position bleiben konstant.
- Menschlicher Maßstab: Türen, Tische, Liegen, Treppen und Zugänge wachsen nicht mit dem Tier.

### Feste Darstellung

- Gemeinsames orthografisches Kamerarig: Unity Pitch 30°, Yaw −45°, Roll 0°.
- Exportvertrag: 1024 × 1024, 112 Pixel/Welteinheit, Ursprung (512, 768), Pivot (0.5, 0.25).
- Gleiche Kamera, Beleuchtung und Exportmaßstab für alle Tiers. Kein individueller Zoom, kein Auto-Crop.
- Kaltes, weiches Tageslicht von oben links; am Behandlungskern und am Aufnahmeeingang warme
  Arbeitslichter. Keine Nachtaufnahme.

### Material und Bildqualität

Helles, verwittertes Lack-/Pale-Grau an Kernen und Wänden (medizinische Lesart), dunkler Graphitstahl
an Sicherungsteilen, Holz und Schweißplatten an den frühen improvisierten Teilen. Rost nur an
Befestigungen und Ablaufkanten. Große ruhige Kernflächen halten die Lesart; mittlere Elemente
(Bügelbögen, Isolationsfassaden, Versorgungsschächte) erzählen die Funktion; kleine Details
(Leuchten, Griffe, Riegel) unterstützen die Nahansicht, bestimmen aber nicht die Silhouette.

## 2. Verbindliche Tiermatrix

„Vorne" ist der Aufnahmebereich (negative Z), „hinten" die Versorgungsseite. Neue Bauteile müssen im
festen Blick sichtbar sein; falls verdeckt, wird ihre Platzierung angepasst.

| Tier / Level | Hauptveränderung | Bleibt sichtbar | Noch ausdrücklich nicht vorhanden |
| --- | --- | --- | --- |
| T1 / 1–3 | Umgebauter Schutzraum: Behandlungsplatz, Notstromaggregat, sparsames Vordach, improvisierte Materialien. | Heller Behandlungsplatz und Aufnahmebereich bilden das frühe Familienzeichen. | Geschlossener OP/Raumflügel, Isolationsbaukörper und Versorgungstrakt. |
| T2 / 4–6 | Ein fester Aufnahmevorbau mit Wartefläche und ein erster geschlossener Behandlungsraum. | Die offene T1-Station bleibt vollständig erkennbar. | Eigenständiger Isolationsflügel und gesicherter Versorgungstrakt. |
| T3 / 7–9 | Ein erster permanenter Behandlungskern mit Operationsplatz und geschlossenem Dach. | Aufnahmebereich und Energiemodul bleiben ablesbar. | Isolationsflügel, Wardflügel und schwere Panzerung. |
| T4 / 10–12 | Rechter geschlossener Isolations-/Sanitärflügel als eigener Baukörper. | Kern und Aufnahmebereich bleiben zentral. | Wardflügel, dominante Technikanlage und Panzerring. |
| T5 / 13–15 | Linker Wardflügel bildet die zweite große Funktionszone. | Kern, Aufnahme und Isolationsflügel bleiben getrennt sichtbar. | Hoch geschlossene Panzerform und Endgame-Klinik. |
| T6 / 16–18 | Vollwertige Klinik: Behandlungsbetrieb mit ausgebauter OP-Ebene und geschlossenem Versorgungspflaster. | Alle vier Familienzeichen bleiben in derselben Anordnung. | Fortifikationsmantel und dominante Turmanlage. |
| T7 / 19–21 | Schwere Schutzkörper und redundante Versorgung machen die Klinik krisenfest. | Kern-, Isolations- und Versorgungslesart bleiben ablesbar. | Vollständig geschlossene Endgame-Hülle mit Krone. |
| T8 / 22–24 | Fortgeschrittene Großklinik: breite Flügel, gesicherte Fassade, dominante OP-Beleuchtung. | Gesamte Anlage bleibt als medizinischer Komplex lesbar. | Legendäres Endgame-Ausmaß mit Krone über allen Flügeln. |
| T9 / 25–27 | Nahezu geschlossene Hochleistungsform; Systeme und Panzerung greifen zusammen. | Eigene, einheitlich gedeckte Klinikkontur. | Endgame-Kronenkörper. |
| T10 / 28–30 | Autarke Festungsklinik: Aufnahme, OP-, Isolations- und Versorgungstrakt in einem geschlossenen, kräftigen Körper mit Krone oder Dachlandschaft. | Ursprungslage aller vier Familienzeichen bleibt ablesbar. | Fantasietürme, Laser, übergroße Medizingeräte, HQ-Symbolik oder beliebiger weiterer Höhenausbau. |

## 3. Vollständige Beschreibung pro Tier

### T1 — Umgebauter Schutzraum
Ein kleiner umgebauter Schutzraum an der Vorderkante: helles Vordach aus gebrauchtem Material, ein
Behandlungsplatz mit Liege und Werkbank, ein Notstromaggregat an der Versorgungsseite, Medizinboxen
am Rand. Rund um den Kern bleibt viel des 3×3-Budgets frei. Materialien hochwertig, aber sichtbar
gebraucht und knapp.

**Abnahme:** Kleiner, offener Anfangszustand; klar kleiner und unvollständiger als T3. Heller Kern,
Aufnahmebereich und Energiemodul sind erkennbar.

### T2 — Fester Aufnahmevorbau
Die offene Station bleibt. Um den Eingang wächst ein fester Aufnahmevorbau mit Wartefläche und ein
erster geschlossener Behandlungsraum mit Türe. Ein niedriger Fundamentrahmen plant die Grundfläche.

**Abnahme:** T1/T2 unterscheiden sich durch den geschlossenen Raum und den massiveren Vorbau.

### T3 — Erster Behandlungskern
Der T1-Kern bleibt ablesbar, wird aber von einem ersten permanenten Behandlungskern mit
Operationsplatz, geschlossenem Dach und wärmeren OP-Arbeitslichtern umfasst. Das Energiemodul wird
fest verankert.

**Abnahme:** Der geschlossene Kern ist der erste große Silhouettensprung. T1 und T3 dürfen im
Schwarzbild nicht wie dasselbe Gebäude wirken.

### T4 — Isolationsflügel
Rechts setzt ein geschlossener Isolations-/Sanitärflügel als eigener kleiner Baukörper an (eigene
Fassade, kleine geschlossene Fenster, getrennter Zugang). Er bleibt niedriger als der Kern.

**Abnahme:** Erste seitliche Masse erzeugt bewusste Asymmetrie; ein zweites kleines Gebäude ist klar erkennbar.

### T5 — Wardflügel
Links bildet ein Wardflügel mit Fensterreihen die zweite große Funktionszone. Er ist konstruktiv am
Kern verankert und bleibt niedriger als das Kerndach.

**Abnahme:** Der Komplex wird räumlich greifbar: Kern mit zwei unterschiedlichen Flügeln.

### T6 — Vollwertige Klinik
Behandlungsbetrieb wird die neue Hauptform: Der Kern erhält eine ausgebaute OP-Ebene mit hellerer
Dachkante, der Boden ein geschlossenes Versorgungspflaster, beide Flügel gesicherte Anschlüsse.

**Abnahme:** Die zusammengewachsene Klinik ist der zweite große Silhouettensprung.

### T7 — Befestigte Klinik
Schwere Schutzkörper (Eckpfeiler, Panzerbänder) und redundante Versorgung (zweites Energiemodul,
Schutzschächte) machen die Klinik krisenfest. Der medizinische helle Kern bleibt sichtbar dominant.

**Abnahme:** Größere Seitenkörper unterscheiden T7 klar von T6; Kern- und Flügellesart bleiben.

### T8 — Großklinik
Breite Flügel, eine gesicherte Hauptfassade mit Aufnahmevorbau und eine dominante OP-Beleuchtung
(größeres Vordach, Reihen warmer Leuchten) verändern die Silhouette deutlich.

**Abnahme:** Eine neue zusammenhängende Fassade; die Anlage wirkt als große feste Klinik.

### T9 — Hochleistungsform
Nahezu geschlossene Hochleistungsform: Panzerbänder und Versorgung greifen an allen sichtbaren
Seiten zusammen, die Flügel erhalten schwere Ecken, nur die helle Kernfassade bleibt dominant.

**Abnahme:** Neue geschlossene Kontur, sichtbar unterhalb der finalen T10-Kronenklinik.

### T10 — Festungsklinik
Ultra mächtige, autarke Festungsklinik: geschlossener Körper mit Aufnahme-, OP-, Isolations- und
Versorgungstrakt, Dachlandschaft mit Klinikkranz, gesicherte Eingänge. Die helle medizinische
Lesart bleibt — auch ohne Figuren und Banner wirkt T10 als jahrelang gewachsenes Klinikprojekt.

**Abnahme:** Bereits als Schwarzbild ist T10 klar das Ergebnis jahrelanger Entwicklung, massiver
und dichter als jede Vorstufe, aber erkennbar unterhalb des HQ.

## 4. Negativvorgaben für jede Generierung
Keine Personen/Patienten als Größenersatz, keine gemalten Figuren. Kein Panorama, keine Stadt,
keine Außenmauer. Keine Aufschriften außer dem einfachen roten Kennzeichen. Keine medizinischen
Apparate mit übergroßen Antennen. Keine perspektivische Flucht, kein individueller Zoom. Keine
einheitliche Rauschschicht auf allen Flächen.