# HQ T1/T10 — Bildtest der Vorbeschreibungen

Datum: 29.08.2026. **Status: Entwurfsprobe abgeschlossen; gestalterische und technische Freigabe offen.**

## Auftrag und Korrektur

Zunächst wurden die zehn HQ-Stufen vollständig beschrieben. Der Nutzer empfand den Abstand der während der Recherche eingeblendeten älteren T1/T10-Konzepte als zu klein. Die neuen Geometrievorlagen verstärken daher den Unterschied: kompakter niedriger T1-Bunker gegenüber seitlich ausgebauter und wesentlich höherer T10-Kommandofestung. Ein stärkerer Abstand ist das Entwurfsziel; eine Zustimmung des Nutzers zu den neuen Bildern liegt noch nicht vor.

## Erzeugte Dateien

| Datei | Zweck und Herkunft |
| --- | --- |
| `guides/Headquarters_t1_guide.png` | Native T1-Kompositionsvorlage aus dem vorhandenen gemeinsamen Kamerarig. |
| `guides/Headquarters_t10_guide.png` | Native T10-Kompositionsvorlage mit demselben Kamera- und Weltmaßstab. |
| `Headquarters_t1_concept.png` | Erster Bildentwurf; Built-in Imagegen mit T1-Vorlage und `prompt-t1.txt`. Gemaltes Schachbrett, keine Transparenz. |
| `Headquarters_t1_dark-concept.png` | Imagegen-Bearbeitung des ersten T1-Entwurfs mit `prompt-t1-backdrop.txt`; dunkler Präsentationshintergrund. |
| `Headquarters_t10_concept.png` | Built-in Imagegen mit T10-Geometrievorlage als Bild 1, erstem T1-Konzept als Materialreferenz/Bild 2 und `prompt-t10.txt`. |
| `comparison.html` | Gegenüberstellung der Konzepte und separat der maßhaltigen Vorlagen. |
| `concept-check.json` | Dateihashes, Prompt-Hashes, Bildformate, technische Einschränkungen und Nachweis unveränderter aktiver HQ-Dateien. |
| `brief-snapshot.md` | Unveränderter Beschreibungstext, dessen Hash bei dieser r001-Probe verwendet wurde. Die aktuelle Hauptbeschreibung wurde danach durch Revision 2 ersetzt. |

Die Originalausgaben des Bildwerkzeugs bleiben zusätzlich im Codex-Ausgabeordner erhalten. Keine CLI/API-Ausweichlösung wurde verwendet. Die beiden nativen `.blend`-Dateien und ihre zum Renderzeitpunkt gespeicherten Hashes befinden sich unter `guides/`.

## Sichtprüfung

### T1

- Der breite niedrige Körper und die kleine zurückgesetzte Leitstandkappe bleiben erkennbar. Das ist ein sinnvoller Ausgangspunkt für die spätere Aufrüstung.
- Türlaibung, Eckpanzerung, Lüfter und Materialalterung sind gegenüber dem aktiven einfachen Sprite differenzierter ausgearbeitet.
- Das Bild zeigt einen Kommandobunker, aber seine besondere Stellung gegenüber allen anderen Startgebäuden ist mit diesem Einzelbild noch nicht belegt. Hierzu fehlt der neue gemeinsame Familienvergleich.
- Die erste Ausgabe hat ein gemaltes Schachbrett. Sie ist für eine transparente Spielgrafik ungeeignet.
- Die Hintergrundkorrektur hat auch Oberflächendetails verändert; insbesondere die Dachfläche wirkt feiner gerastert. „Nur Hintergrund ändern“ hat keine pixelgleiche Erhaltung des Gebäudes garantiert. Die erste Ausgabe bleibt als Materialreferenz erhalten.

### T10

- Hohe Seitenkörper, gestaffelte Kommandobereiche und die geschützte obere Zentrale machen die Endstufe deutlich komplexer und massiver als T1.
- Beton, dunkle Panzerflächen, tiefe Fenster und der geschützte Eingang erhalten eine gemeinsame Familienidentität.
- Die Seitenkörper sind noch relativ blockhaft. Die spätere native Ausarbeitung muss die Funktionsflügel und konstruktiven Rücksprünge klarer herausarbeiten, ohne mehr unlesbare Kleinteile aufzutragen.
- Der rote Streifen erscheint an mehreren Pfeilern, obwohl die Beschreibung ein einzelnes konstantes Identitätsmerkmal vorsieht. Das ist eine Abweichung, keine zusätzliche Tierleistung.
- Der Generator hat die T10-Komposition stärker bildfüllend gestaltet als die native Vorlage. Ein Teil der sichtbaren Größenwirkung stammt damit aus einer unerwünschten Änderung des Bildmaßstabs.

## Technische Prüfung

- Native Kameravorlagen: gemessener maximaler Fehler an sieben Projektionspunkten rund **0,000201 Pixel**, unter dem verwendeten Grenzwert 0,001 Pixel.
- Native Geometrie: beide Varianten innerhalb des 4×4-Grundflächenbudgets, Bodenkontakt und Bildgrenzen per Assertion geprüft.
- Generierte Konzepte: **1254×1254 RGB**, keine Alphaebene. Die dunklen Hintergründe sind absichtliche Konzeptpräsentation und keine fertige Freistellung.
- Der korrekte Kamerawinkel der nativen Vorlage beweist nicht den Winkel des KI-Bildes. Gleichbleibender Weltmaßstab und exakte Rasterübereinstimmung sind für die Konzepte nicht nachgewiesen.
- Alle zehn aktiven HQ-PNGs und ihre zehn `.meta`-Dateien stimmen nach der Probe weiterhin mit der vorab gespeicherten Hashliste überein. Es wurde nichts installiert.
- Keine Laufzeit- oder Gerätetests behauptet; es wurden keine Laufzeitdateien verändert.

## Schlussfolgerung für das Beschreibungsschema

Die Vorbeschreibungen helfen bei konsistenter Identität, Materialwahl und großen baulichen Unterschieden. Sie garantieren weder Projektionsgenauigkeit noch präzise Bildbearbeitung. Das Schema ist als Entwurfswerkzeug nutzbar; ein automatisches Durchgenerieren und Freigeben aller 170 Bilder wäre durch diese Probe nicht gerechtfertigt.

Nächste Arbeit bleibt beim HQ: den T1/T10-Abstand und die gewünschte Formensprache beurteilen, die noch blockhaften T10-Seitenkörper verbessern und die gewählte Ausarbeitung in die exakt gerenderte Geometrie zurückführen. Danach T4/T7 als Zwischenstufen bearbeiten. Die übrigen Familien bleiben unangetastet.

**Nachtrag nach Nutzerfeedback:** r001 ist als Richtung und Nachweis erhalten, aber als aktuelle Progression verworfen. T1 wirkt noch zu fertig. Die verbindliche Revision 2 beginnt deshalb mit einem kleineren improvisierten Führungsunterstand und verschiebt den permanenten Bunkerkern auf T3. T10 bleibt die jahrelange ultra mächtige Zielstufe.
