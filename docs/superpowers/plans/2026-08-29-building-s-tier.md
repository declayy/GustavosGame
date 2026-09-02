# Gebäude einzeln auf S-Qualität — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking. Umsetzung in dieser Aufgabe, ohne parallele Gebäudebearbeitung.

**Goal:** Die 17 vorhandenen Gebäudefamilien mit jeweils T1–T10 einzeln gestalterisch überarbeiten, nachvollziehbar abnehmen und sicher ins Spiel übernehmen.

**Architecture:** Genau eine Familie befindet sich in gestalterischer Bearbeitung. Das HQ setzt zuerst den Maßstab; jede weitere Familie erhält eine eigene Formensprache innerhalb derselben Welt. Native Blender-Geometrie und ein gemeinsamer Renderaufbau sichern Perspektive und Maßstab; Bilder entstehen zunächst getrennt von den aktiven Spielassets.

**Tech Stack:** Vorhandene Blender-Produktion, PNG/RGBA, Unity-Spritevertrag, bestehende Python-Prüfungen. Bedienung ausschließlich über Commands.

**Spec:** Nutzerauftrag vom 29.08.2026: nur noch Gebäude, nacheinander bis S; Gestaltungsgrundlage: `docs/art/S_PASS_PLAN.md`. Für Umfang, Reihenfolge und Abnahme hat dieser Plan Vorrang vor älteren Produktionslisten.

**Tier progression:** `docs/art/TIER_POWER_CURVE.md` ist verbindlich. T1 muss sichtbar nach Anfängerphase aussehen; T10 nach einem theoretisch jahrelangen, ultra mächtigen Endgame-Ausbau.

## Globale Vorgaben

- Umfang: 13 Einzelgebäude und 4 Mauermodule, insgesamt 170 Sprites. Keine neuen Gebäudetypen.
- HQ bleibt auf jeder vergleichbaren Stufe das größte und mächtigste Hauptgebäude. Dominanz entsteht aus Bauvolumen, Silhouette und Schwerpunkt, nicht aus einem riesigen Exportzoom.
- T1–T10 bezeichnet den Ausbau, nicht die handwerkliche Qualität. T1 wird hochwertig dargestellt, besitzt aber sichtbar knappe Mittel, Provisorien und freie Ausbaufläche. T10 nutzt das zulässige Budget als legendäre, ultra mächtige Endgame-Form.
- Alle drei Gameplay-Level eine neue Optik: T1 = Level 1–3, T2 = 4–6, bis T10 = 28–30. Gameplaywerte bleiben unverändert.
- Orthografische Kamera: Pitch 30°, Yaw −45°. Bestehende Achsenumrechnung aus `rig.py` verwenden, keine frei geschätzten Kamerawinkel.
- Export: 1024 × 1024 RGBA, 112 Pixel pro Welteinheit, Bodenpivot (0.5, 0.25), keine individuelle Einpassung oder automatische Vergrößerung kleiner Gebäude.
- Welt: zurückeroberte Industrie-Enklave im Untergang. Verwitterter Beton, dunkler Stahl, funktionale Reparaturen, zurückhaltende rote Kennzeichnungen, sparsame warme Arbeitslichter.
- Bestehende Grundflächen und Platzierung respektieren. Breitere Formen dürfen Nachbarplätze nicht unbrauchbar machen.
- UI, Einheiten, Zombies, Außenansichten der Base, Boden, Kosmetik, Login, Lizenz, Backend und Spielmechanik sind nicht Teil dieses Auftrags. Vorhandener Boden und UI dienen nur als Prüfkontext.
- Keine aktiven Sprites ersetzen, bevor die betreffende Familie die gestalterische und technische Vorprüfung bestanden hat. Keine Sammelüberarbeitung von 96 oder 170 Dateien.

## 1. Ausgangslage und ehrliche Bewertung

Am 29.08.2026 sind im aktiven Gebäudeordner 17 Familien mit jeweils zehn PNGs vorhanden. Der bisherige Installationsbericht dokumentiert einen Zwischenstand mit 96 ersetzten T5–T10-Sprites und `runtimeVerified: false`. Das ist keine S-Freigabe.

Für diesen Plan wurden HQ T1, HQ T10, ResearchLab T10 und Wall_gate T10 direkt aus dem aktiven Ordner betrachtet. Die übrigen Assets werden in ihrer jeweiligen Familienaufnahme einzeln gesichtet; dieser Plan behauptet keine neue vollständige visuelle Abnahme aller 170 Bilder.

Konkrete Ansatzpunkte aus den Stichproben:

- HQ T1: klare Grundform, aber der Kommandobunker-Charakter und die besondere Machtstellung sind noch zu schwach.
- HQ T10: viele übereinandergesetzte Geschosse und Fensterbänder; wirkt stärker wie ein Bürohochhaus als eine letzte Kommandofestung.
- ResearchLab T10: dominanter zylindrischer Dachaufbau; Forschungsfunktion und funktionale Zusammenhänge sind wenig überzeugend erzählt.
- Wall_gate T10: einfache Pfeiler und Querträger; die höchste Ausbaustufe braucht eine glaubwürdige schwere Toranlage statt weiterer kleiner Leuchten.

`building_quality_audit.py` misst unter anderem Farbvielfalt und Kanten. Seine bisherigen S/A/B/C/D-Werte sind **keine belastbaren Kunsturteile**. Diese Messwerte bleiben Hinweise auf technische oder mögliche Lesbarkeitsprobleme. Mehr Rauschen, mehr Fenster, zusätzlicher Kontrast oder weniger transparente Fläche dürfen keine S-Freigabe erzeugen. Veraltete Kontaktübersichten und widersprüchliche Installationshinweise gelten nicht als Beleg für den aktuellen Zustand.

## 2. Was hier S-Qualität bedeutet

S ist eine begründete gestalterische Abnahme nach den folgenden Kriterien, kein automatisch berechneter Qualitätswert. Jede Zeile muss bestehen; Stärken in einem Bereich gleichen einen Fehler in einem anderen nicht aus.

| Prüfung | Bestehen | Grund für eine weitere Überarbeitung |
| --- | --- | --- |
| Silhouette und Funktion | Gebäude ist ohne Namen von den anderen Familien unterscheidbar; seine Funktion ist an Bauform und Anlagen plausibel erkennbar. | Dasselbe Haus mit anderem Dachobjekt oder Symbol. |
| Rang innerhalb der Base | HQ ist der klare Hauptbau; Produktion, Militär, Wohnen und Versorgung haben passende Größen und Gewichte. | Normales Wohnhaus oder Nebengebäude verdrängt das HQ optisch. |
| Eigenständige Gestaltung | Eine starke Hauptform, funktionale mittlere Formen und gezielt eingesetzte Details. | Gleichförmige Würfel, beliebige Aufbauten, ausschließlich kleine Zierdetails. |
| T1–T10-Entwicklung | Gleiche Identität über zehn Stufen; jeder direkte Übergang verändert mindestens eine bei Spielgröße sichtbare Baugruppe. | Nur neue Farbe, Antenne oder zusätzliche identische Etage. |
| Material, Licht und Stimmung | Beton, Stahl, Glas und andere Funktionsmaterialien sind unterscheidbar; Alterung folgt Nutzung und Konstruktion. | Flache graue Flächen, gleichmäßiger Schmutz, überstrahlte Fenster oder verdeckende Dunkelheit. |
| Lesbarkeit im Spiel | Schwerpunkt bleibt bei normaler Spielansicht und auf schmalem Display erhalten; Gebäude funktioniert auf dem vorhandenen Boden. | Nur der große Einzelrender sieht gut aus; im Kontext werden Formen zu Flecken. |
| Technischer Anschluss | Winkel, Weltmaßstab, Pivot, Transparenz und Platzbedarf stimmen; keine abgeschnittenen oder schwebenden Teile. | Individueller Zoom, falscher Winkel, sichtbare Alpha-Säume, falscher Bodenkontakt. |

**Zwei getrennte Statusfelder:** `artReview` hält die Sichtabnahme fest, `runtimeReview` den Test im tatsächlichen Spiel. Ein zusammengesetztes Vorschaubild ersetzt keine Laufzeitprüfung. Ohne Laufzeitnachweis lautet der Status „gestalterisch abgenommen, Spielprüfung offen“, nicht „fertig“.

## 3. Verbindliche Reihenfolge

HQ zuerst, danach Militär, Versorgung/Forschung, Industrie, Wohnen und zusammenpassende Mauermodule. Alle vorhandenen Familien bleiben dabei auf einer gemeinsamen Vergleichstafel sichtbar. So fällt ein falscher Maßstab früh auf, ohne gleichzeitig an mehreren Familien zu arbeiten.

Jede Zeile bedeutet **eine vollständige Familie T1–T10**. Haken erst nach Abnahme; zum Planungszeitpunkt ist keine Zeile abgeschlossen.

| Fertig | Nr. | Familie / Dateipräfix | Unverwechselbares Leitmotiv | Entwicklung bis T10; vermeiden |
| --- | --- | --- | --- | --- |
| [ ] | 01 | `Headquarters` | Breite Kommandofestung, geschützter Haupteingang, gestaffelter Befehlsstand. | Ausgebauter gepanzerter Kommandokomplex; kein schmaler Bürohochhausstapel. |
| [ ] | 02 | `Barracks` | Niedrige robuste Unterkunftsflügel um einen erkennbaren Ausbildungsbereich. | Geschützter Militärkomplex mit schwereren Unterkünften; kein zweites HQ. |
| [ ] | 03 | `VehicleDepot` | Breite Werkstatthalle, große Tore, Wartungsgrube oder Hebeanlage. | Gepanzerte Wartungs- und Bergeeinrichtung; keine Wohnhausfassade mit Garage. |
| [ ] | 04 | `ShootingRange` | Lange Schießbahnen, Kugelfang, Schutzblenden und überdachter Schützenstand. | Schwer gesicherte Trainingsanlage; keine Barracks-Kopie. |
| [ ] | 05 | `Hospital` | Erkennbarer Behandlungsflügel, Aufnahme unter Schutzdach, eigene Versorgungsanlage. | Geschützte Klinik mit Isolationsflügel; Funktion nicht nur durch ein aufgemaltes Zeichen. |
| [ ] | 06 | `ResearchLab` | Abgedichtete Laborzellen, Luftschleuse und verbundene Filter-/Messanlagen. | Gesichertes Forschungszentrum; kein beliebiger Turm auf einem kleinen Haus. |
| [ ] | 07 | `Embassy` | Kontrollierter repräsentativer Eingang, Verhandlungsbau und zurückhaltende Banner. | Geschütztes diplomatisches Zentrum; kein Palast, der das HQ übertrifft. |
| [ ] | 08 | `Warehouse` | Kräftiger Hallenrhythmus, Laderampe und klar organisierte Lagerbereiche. | Gepanzertes Logistiklager mit sichtbaren Umschlaganlagen; keine riesige leere Schachtel. |
| [ ] | 09 | `SteelMill` | Ofenkörper, Gießbereich, schwere Träger und geordnete Abluftführung. | Geschützte Schwerindustrie mit kontrolliertem Glühen; kein Dauerfeuer als Dekoration. |
| [ ] | 10 | `Refinery` | Tanks, Rohrbrücken, Auffangwannen und plausibel verbundene Prozessanlagen. | Verdichtete gesicherte Anlage; kein Wald zufälliger Rohre oder schwebender Tanks. |
| [ ] | 11 | `Sawmill` | Sägehalle, Holzstapel, Zuführung und abgegrenzter Arbeitsbereich. | Robuster mechanisierter Holzverarbeiter; kein generisches Stahlwerk. |
| [ ] | 12 | `Farm` | Geschützte Beete/Gewächshauskörper, Bewässerung und Vorratsbereich. | Intensive geschützte Nahrungsproduktion; weder grünes Idyll noch unnötiger Hochturm. |
| [ ] | 13 | `House` | Bewohnter Rückzugsort mit Anbauten, Reparaturen und geschützten Zugängen. | Verdichtetes widerstandsfähiges Wohnen; bleibt dem HQ klar untergeordnet. |
| [ ] | 14 | `Wall_straight` | Tragende Mauermasse, Stützen, klar definierte Anschlusspunkte. | Schwerere Abwehr mit durchgehendem Wehrgang; keine Lücken zwischen Modulen. |
| [ ] | 15 | `Wall_corner` | Konstruktiv glaubwürdige Verbindung derselben Mauersprache. | Verstärkte Ecke mit passendem Wehrgang; keine überlappenden Sockel. |
| [ ] | 16 | `Wall_gate` | Schwerer kontrollierter Durchlass mit Torblättern und geschütztem Torhaus. | Gepanzerte Torfestung unterhalb der HQ-Dominanz; kein einfacher Betonrahmen. |
| [ ] | 17 | `Wall_tower` | Sichtbarer Beobachtungsstand und tragender Abwehrkörper. | Schwerer integrierter Wachturm; keine Kameraabweichung oder unpassende Mauerhöhe. |

Die gerade Mauer definiert zuerst Breite, Höhe und Anschlüsse des Mauersystems. Ecke, Tor und Turm werden anschließend einzeln ausgearbeitet, aber im gemeinsamen Aufbau geprüft. Die vier Mauermodule werden erst nach bestandener Verbundprüfung gemeinsam produktiv übernommen.

## 4. Arbeitsablauf für jede Familie

Diese Checkliste wird für die aktive Familie in deren `review.md` geführt. Währenddessen bleibt die nächste Familie unangetastet. Ein kurzer Zwischenstand zeigt konkrete Bilder und verbleibende Mängel; er fordert nicht bei jedem kleinen Schritt eine Rückfrage an den Nutzer.

### A. Bestandsaufnahme und Entwurf

- [ ] Alle zehn aktiven PNGs dieser Familie ansehen, aktuelle Dateihashes sichern und deren tatsächliche Quellen zuordnen. Nicht aus einem alten Kontaktblatt urteilen.
- [ ] Die drei größten gestalterischen Schwächen mit sichtbaren Beispielen festhalten. Zuerst Primärformen, dann Materialien, zuletzt Kleinteile.
- [ ] Zwei deutlich verschiedene Silhouettenentwürfe für T1 und T10 im identischen Kamerarig anlegen; die stärkere Richtung anhand der Kriterien aus Abschnitt 2 auswählen.
- [ ] Die gewählte Richtung neben HQ, stärkster bisheriger Militäranlage und kleinstem Wohnbau im selben Weltmaßstab prüfen. Beim HQ zunächst die vorhandenen anderen Familien als Größenvergleich nutzen.
- [ ] Für alle zehn Stufen je eine konkrete bauliche Veränderung festlegen. Tragende Identitätsmerkmale, maximale Grundfläche und höchste Ausbaustufe dokumentieren.

**Zwischenabnahme:** Die Familie funktioniert bereits als einfache helle/dunkle Hauptform. Wenn nicht, keine Zeit in Texturdetails investieren.

### B. Hochwertige Eckstufen

- [ ] T1 vollständig ausarbeiten: Hauptkörper, funktionale Anbauten, Eingänge, Materialtrennung, Licht und Bodenkontakt.
- [ ] T10 vollständig ausarbeiten und direkt daneben vergleichen: deutlich mächtiger, aber dieselbe Familie und dieselbe Welt.
- [ ] T4 und T7 als Zwischenschritte ausarbeiten. Damit werden Sprünge, Platzprobleme und eine zu früh erreichte Endform sichtbar.
- [ ] Alle vier Eckstufen auf vorhandenen Base-Boden und neben passende Nachbarn setzen. Keine individuelle Bildvergrößerung für diesen Vergleich.

**Zwischenabnahme:** T1 ist bereits vorzeigbar; T10 überzeugt durch Architektur. Kein Ausgleich schwacher Formen durch Fensterreihen, Antennen, Leuchteffekte oder Texturrauschen.

### C. Vollständige Reihe

- [ ] T2 und T3 zwischen T1/T4 gestalten, T5 und T6 zwischen T4/T7, T8 und T9 zwischen T7/T10. Die zehn Stufen nicht über bloße Skalierung interpolieren.
- [ ] Alle neun direkten Übergänge prüfen: Was ist neu, warum gehört es zu dieser Funktion, ist es bei Spielgröße sichtbar?
- [ ] Alle zehn Stufen nebeneinander mit identischer Kamera, Beleuchtung und Weltgröße prüfen. Kein Tier darf aus Versehen weniger entwickelt wirken als sein Vorgänger.
- [ ] Material-, Kanten- und Beleuchtungsfehler bereinigen. Funktionsbereiche klar halten; bewusst ruhige Flächen stehen lassen.

**Zwischenabnahme:** Vollständige Reihe ohne schwaches Einzeltier. Die Gesamtfamilie erhält keine S-Abnahme, wenn nur T10 überzeugt.

### D. Endrender und Sichtabnahme

- [ ] Einheitliche finale Renderkonfiguration verwenden und im Manifest speichern. Entwurfsrender mit wenigen Samples nicht als finale Verbesserung installieren.
- [ ] Am detailreichsten Tier einen Konvergenzvergleich rendern: finale Einstellung und doppelte Samplezahl. Bei sichtbarem Rauschen oder verlorenen Details die Einstellung erhöhen; danach dieselbe geprüfte Einstellung für die Reihe verwenden.
- [ ] Vorher/Nachher, ganze Reihe und Kontextansichten aus genau den geprüften PNGs erstellen; Hashes mitführen. Prüfen bei 1024 px sowie bei 256/128 px vollständigem Exportbild. Zusätzlich die wirkliche Spielgröße verwenden; 128 px sind kein behauptetes Geräte-Laufzeitergebnis.
- [ ] Hellen, dunklen und tatsächlichen Bodenhintergrund prüfen: keine Alpha-Säume, unbeabsichtigten Schattenplatten, schwebenden Bauteile oder Detailwolken.
- [ ] Kriterien aus Abschnitt 2 einzeln mit Befund und Bildverweis abhaken. Bei Ablehnung die höchstens drei wichtigsten Fehler zuerst korrigieren.
- [ ] Wenn zwei Korrekturrunden am selben Grundproblem scheitern, Bauform/Komposition neu entwerfen; nicht weitere Dekoration auf die schwache Grundlage setzen.

**Zwischenabnahme:** `artReview: accepted` nur mit begründeter Sichtprüfung. Das ist eine interne gestalterische Beurteilung, keine vorgetäuschte Zustimmung des Nutzers.

### E. Sichere Übernahme und Spielprüfung

- [ ] Alle zehn Kandidaten vor dem ersten Kopieren technisch prüfen; Renderquellen, PNG-Hashes, Winkel und Pivot müssen zusammenpassen.
- [ ] Aktive Originale separat und unveränderlich sichern. Bestehende Sicherungen unter `buildings-v7/baseline` niemals überschreiben. Vor einer Installation kontrollieren, dass aktive Hashes noch dem aufgenommenen Bestand entsprechen.
- [ ] Nur diese Familie übernehmen, vorhandene `.meta`-Dateien/GUIDs erhalten und Nachher-Hashes prüfen. Bei Fehlern die komplette betroffene Familie aus der neuen Sicherung wiederherstellen.
- [ ] Produktionsquellenwahl dokumentieren, damit ein alter Gesamtexport die neue Familie nicht durch v2-Dateien ersetzt. Die bisherigen pauschalen Deploy-Skripte nicht blind erneut ausführen.
- [ ] Bestehende visuelle und Client-Regeltests laufen lassen; keine Änderungen an Login, Lizenz oder Gameplay vornehmen.
- [ ] Im tatsächlichen Spiel Level 1/3/4 und 27/28/30, danach die gesamte Reihe prüfen: korrekte Stufe, Bodenanschluss, Sortierung/Überdeckung, Auswahl und Nachbarplätze. Bei Mauern gerade Kette, Ecke, Toranschluss und Turmanschluss testen.
- [ ] Im Browserbuild auf schmalem und breitem Viewport sowie Android, iPhone und PC prüfen. Desktop-Viewportsimulation und echte Gerätetests getrennt benennen; Ladezeit/Texturartefakte mit vorherigem Build vergleichen.
- [ ] Review auf „abgenommen und im Spiel geprüft“ setzen, erst dann die Familienzeile abschließen.

Falls die Laufzeitprüfung mangels Editor/Build/Gerät nicht möglich ist: geprüfte Kandidaten behalten, die Freigabe offen kennzeichnen und keine Fertigmeldung erfinden. Die nächste Familie darf gestalterisch vorbereitet werden; der offene Integrationstest bleibt sichtbar und wird nicht übersprungen oder als bestanden gezählt.

## 5. Erster konkreter Arbeitsschritt: Headquarters

Die nachfolgende erste Tieridee wird durch die detaillierte
[HQ-Vorbeschreibung](../../../art/production/buildings-s-tier/Headquarters/brief.md)
präzisiert und ersetzt. Sie legt für jede Stufe den vollständigen Zustand,
den sichtbaren Unterschied und noch nicht erlaubte spätere Bauteile fest.

Die erste Umsetzung bearbeitet ausschließlich HQ T1 und T10 als Entwurfsvergleich. Noch keine anderen aktiven Gebäude austauschen.

**Bevorzugte Richtung:** Breiter, gestaffelter Kommandobunker mit tiefem gepanzertem Eingang, kräftigen seitlichen Tragkörpern und einem erkennbaren Befehlsstand. T10 wird eine zusammengesetzte Kommandofestung mit schwerer Außenhaut und geschützter Kommunikation. Die Machtwirkung muss auch ohne Banner und Leuchten bestehen.

**Zweiter Entwurf zum Vergleich:** Mehrere eng verbundene Bunkerkörper mit zentralem Befehlsstand und klarer horizontaler Gliederung. Im gleichen Platzbudget prüfen, ob diese Variante mehr Gewicht und bessere Lesbarkeit bietet als der gestaffelte Einzelbau.

Vorgeschlagene Entwicklung, nach dem Silhouettenvergleich bei Bedarf gemeinsam nachschärfen:

| Tier | Sichtbarer Bauschritt |
| --- | --- |
| T1 | Breiter befestigter Grundbau mit geschütztem Haupteingang und niedrigem Befehlsstand. |
| T2 | Ausgebauter Eingang mit tiefer Schleuse und schwerem Schutzdach. |
| T3 | Erkennbarer seitlicher Kommunikationsflügel, innerhalb der bestehenden Grundfläche. |
| T4 | Zurückgesetzter oberer Kommandoriegel, von unten tragfähig verbunden. |
| T5 | Verstärkte seitliche Schutzkörper und zusammenhängende gepanzerte Außenhaut. |
| T6 | Breitere geschützte Verbindung von Kommunikation und Befehlsstand. |
| T7 | Neue obere Operationszentrale als kräftige mittlere Bauform. |
| T8 | Schützende Schultern um die obere Zentrale und integrierte Versorgungsanlagen. |
| T9 | Geschlossener schwerer Kronenbereich mit sichtbar ausgebauter Kommunikation. |
| T10 | Vollständig integrierte Kommandofestung mit dominanter gepanzerter Zentrale und klar gestaffelter Gesamtform. |

Die Tabelle ist eine Entwurfsrichtung, keine Abnahme der noch nicht erzeugten Bilder. Bleiben benachbarte Stufen visuell gleich, wird die bauliche Veränderung überarbeitet. Keine zehn identischen Etagen und kein ungeplanter Sprung zur Science-Fiction-Zitadelle.

## 6. Dateien und Nachweise

Alle Pfade relativ zu `F:\GitHub\GustavosGame`. Neue Produktionsdateien entstehen erst bei der Ausführung, nicht durch das Speichern dieses Plans.

| Pfad | Verantwortung |
| --- | --- |
| `docs/superpowers/plans/2026-08-29-building-s-tier.md` | Reihenfolge, Kriterien und Gesamtfortschritt. |
| `docs/art/S_PASS_PLAN.md` | Gemeinsame Stilgrundlage; verweist für den aktuellen Auftrag auf diesen Plan. |
| `art/production/buildings-s-tier/<Family>/source/` | Editierbare native Familienquelle und verwendete Materialquellen. `<Family>` ist exakt ein Dateipräfix aus Abschnitt 3. |
| `art/production/buildings-s-tier/<Family>/revisions/r001/` | Unveränderliche geprüfte Renderausgabe: zehn `<Family>_tN.png`, Manifest und Vergleichsbilder. Neue Prüfung mit geänderten Bildern erhält r002 usw. |
| `art/production/buildings-s-tier/<Family>/review.md` | Aktiver Arbeitsschritt, Entwurfsentscheidung, zehn Einzelabnahmen, neun Übergänge, offene Probleme und Laufzeitstatus. |
| `art/production/buildings-s-tier/<Family>/baseline/` | Einmalige Sicherung des bei Familienbeginn vorgefundenen aktiven Bestands samt Hashliste. Existierende Sicherung bei Wiederaufnahme prüfen, nicht neu beschreiben. |
| `Codebereich/Client/Assets/Resources/Apocalypse/Buildings/` | Nur die übernommenen Laufzeit-PNGs; Namen und `.meta` erhalten. |
| `art/production/tier04-v1/rig.py` | Bestehendes Kamerarig als technische Referenz. |
| `Codebereich/Client/Assets/Scripts/World/VisualAssetRules.cs` und `Sprites.cs` | Verbindlicher Laufzeitmaßstab, Pivot und Tierauswahl; keine geplante Verhaltensänderung. |
| `scripts/tests/test_visual_art.py` und `Codebereich/Client/Assets/Tests/Core/VisualRulesChecks.cs` | Bestehende technische Prüfungen; kein Ersatz für Kunstabnahme. |

Jedes Render-Manifest hält fest: Familie, Revision, Tier, PNG-Pfad und SHA-256, Quellhash zum Renderzeitpunkt, Materialabhängigkeiten/Hashes, Blender-Version, Kameramatrix, Orthomaßstab, Lichtkonfiguration, Samples, Denoiser, Farbmanagement, Ausgabeformat, Pivot, PPU und Renderzeit. Später geänderte Quellen dürfen nicht rückwirkend als Herkunft alter Bilder angegeben werden.

Vergleichsbilder erhalten die Hashes der tatsächlich dargestellten Assets. Ein Bild von einer älteren Revision darf nicht als Beleg für die aktuelle Installation erscheinen. Kein vollständiges Kopieren des Generators in immer neue v8/v9/v10-Skripte; vorhandene Bauteile und Rig weiterverwenden und Familienquellen getrennt halten.

Technische Prüfungen bei der späteren Übernahme, ausgeführt im Projektordner:

```powershell
& 'C:\Users\Gstv\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe' -m unittest discover -s scripts/tests -p test_visual_art.py -v
dotnet run --project Codebereich/Client/Assets/Tests/Core/ClientCoreTests.csproj
```

Erwartung: beide Befehle erfolgreich; zusätzlich die Hash-, Kamera- und Sichtnachweise der übernommenen Familie. Diese Befehle allein vergeben ausdrücklich kein S-Rating. Historische Tests, die den aktiven Bestand auf alte Deployment-Hashes festlegen, müssen bei einer bewussten Übernahme an den neuen Nachweis angepasst werden; die Integritätsprüfung darf dabei nicht abgeschaltet werden.

## 7. Abschluss dieses Auftrags

- [ ] Alle 17 Familien abgeschlossen, jedes der 170 Bilder einzeln abgenommen.
- [ ] Alle 153 Übergänge zwischen aufeinanderfolgenden Tiers geprüft.
- [ ] Für jedes Tier eine gemeinsame Gebäudeübersicht im selben Weltmaßstab geprüft: HQ-Dominanz, unterschiedliche Funktionen, stimmige Materialien und keine ungewollten Doppelgänger.
- [ ] Mauersystem vollständig verbunden geprüft, einschließlich gemischter benachbarter Ausbaustufen, soweit das Spiel sie zulässt.
- [ ] Installierter Bestand stimmt mit den abgenommenen Render-Hashes überein; Rückfallbestand und reproduzierbare Quellen sind erhalten.
- [ ] Spiel-/Browserprüfungen dokumentiert; fehlende Geräteprüfung wird offen ausgewiesen und verhindert die Behauptung „auf allen Plattformen fertig“.

Erst dann ist dieser Gebäudeauftrag abgeschlossen. Der Plan bestätigt nicht, dass alle anderen Spielbereiche bereits fehlerfrei oder fertig sind; sie werden hier lediglich nicht bearbeitet.
