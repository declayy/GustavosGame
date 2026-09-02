# Hauptquartier – drei Ankerstufen

Stand: 27.08.2026. **Gestaltungskonzepte, keine fertigen Laufzeit-Sprites.**

> Nachträgliche Nutzerkorrektur: Das Hauptquartier soll das mächtigste Gebäude sein und stärker wirken als diese Reihe. Die neue Endstufen-Interpretation liegt in `../headquarters-progression-v3/`. Die niedrige Höhenobergrenze dieser v2-Reihe ist damit keine aktuelle Vorgabe mehr. Diese Dateien bleiben als vorheriger Entwurfsstand erhalten.

Die Zustimmung des Nutzers betrifft die Ausarbeitung der Ankerstufen 1, 5 und 10 als Grundlage für zehn erkennbar unterschiedliche, aber maßvolle Gebäudestufen. Die hier erzeugten Bilder sind noch nicht gestalterisch freigegeben. Alle bisherigen Laufzeitgrafiken gelten weiterhin als Platzhalter.

## Vergleich

`comparison.html` zeigt die drei unveränderten Bilder nebeneinander. Mit dem Größenregler lässt sich ihre Lesbarkeit bei kleineren Darstellungen vergleichen. Gleiche Bildbreite ist noch kein Nachweis exakt gleicher Baufläche oder Perspektive. Es handelt sich nicht um einen Screenshot aus Unity.

| Datei | Spiellevel | Sichtbare Entwicklung |
| --- | --- | --- |
| Headquarters_t1_concept.png | 1–3 | Niedriger Kommandoposten mit Blechdach und einfacher Antenne |
| Headquarters_t5_concept.png | 13–15 | Erhöhter Funkraum, Dachterrasse und nutzbarer Seitenraum |
| Headquarters_t10_concept.png | 28–30 | Breiterer geschützter Funkraum, festes Eingangsdach, geordnete Brüstungen und Dachtechnik |

## Verbindliche Richtung

- Zehn sichtbare Stufen, jeweils für drei der 30 Spiellevel.
- Identität, Baufläche, Kamera, Lichtseite und Grundmaßstab innerhalb einer Gebäudefamilie erhalten.
- Pro Stufe eine bei üblichem Spielzoom erkennbare Formänderung; reine Farbwechsel oder winzige Zusatzdetails reichen nicht.
- Entwicklung durch Ausbau UND Ersatz bestehender Bauteile. Keine endlose Ansammlung von Aufbauten.
- Höchstens zwei Hauptgeschosse plus kleine Beobachtungskabine beim Hauptquartier; andere Gebäudetypen bekommen eigene Funktionsgrenzen.
- Keine automatische Gold-, Neon-, Palast- oder Wolkenkratzer-Endstufe.
- Erst Anfang, Mitte und Ende beurteilen, anschließend die sieben Zwischenstufen ausarbeiten.

## Tatsächlich geprüft

- Alle drei Bilder existieren als unveränderte PNG-Kopien im Projekt: jeweils 1254 × 1254 Pixel, Farbmodus RGB.
- **Keines der drei Bilder besitzt Alpha-Transparenz.** Das Schachbrett ist Bildinhalt. Auch ein gezielter weiterer Imagegen-Lauf hat dies bei Stufe 1 nicht behoben.
- Alle drei Entwürfe wurden direkt angesehen. Eingang, rechter Anbau, Fahne und Materialfamilie bleiben erkennbar verwandt. Stufe 1 ist deutlich niedriger; Stufe 10 wirkt gegenüber 5 hauptsächlich breiter und geschlossener.
- Der Maßstab, die genaue Grundplattenform und die Bodenposition sind noch nicht exakt gleich. Vor Integration vereinheitlichen; reine Dateibenennung löst dies nicht.
- Die Darstellung ist wärmer als die alte kühle Farbpalette. Die Serie hat daher noch keine verbindliche Farbabnahme.
- Stufe 1 enthält bereits einen kleinen Eingangsüberhang. Die zunächst vorgeschlagene Zwischenstufe 2 darf deshalb nicht einfach denselben Überhang erneut als Upgrade erhalten; bei der Zwischenstufenplanung eine größere, eindeutig andere Formänderung festlegen.
- Noch keine Prüfung im Unity-Player oder auf einem Mobilgerät. Keine Laufzeitdatei ersetzt, keine Gameplay-/Loginänderung.

## Offene Arbeiten vor einer verwendbaren Serie

1. Gestaltung der Ankerstufen beurteilen, insbesondere Umfang und Endhöhe.
2. Freistellung mit tatsächlicher Transparenz herstellen und kontrollieren.
3. Gemeinsames Bildraster, Bodenpunkt, Grundplattengröße und Kamerawinkel fixieren.
4. Stufen 2–4 und 6–9 mit eindeutigem Änderungsschritt ausarbeiten.
5. Alle zehn Stufen in tatsächlicher Spielansicht und bei Zielzoom prüfen.

Die vollständigen Generierungsprompts stehen in `PROMPTS.md`. Die neuen Konzepte dürfen nicht mit der vorhandenen, anders gestalteten Laufzeitserie unter `Assets/Resources/Buildings2D` vermischt werden.
