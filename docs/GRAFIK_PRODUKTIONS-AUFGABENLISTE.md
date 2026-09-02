# Grafik-Produktionsaufgaben

> **Korrektur nach Detailaudit:** Die abgehakten Exporte unten beschreiben den
> früheren Dateibestand, keine fertige Spielgrafik. Units v1, Base Exterior v1,
> Champions v1 und Payshop v1 enthalten schematische Platzhalter. Sie sind nicht
> als finale Assets freigegeben. Der aktuelle verbindliche Arbeitsstand steht in
> `docs/art/VISUAL_COMPLETION_PLAN.md` und `art/production/visual-v2-report.json`.
> Client-Darstellung und Resources werden jetzt gezielt integriert; Login,
> Lizenz, Authentifizierung und Serverdaten bleiben geschützt. Unity-Abnahme offen.

Stand: 2026-08-28  
Projekt: `GustavosGame`  
Schutzbereich: `Codebereich` bleibt bis zur ausdrücklich geplanten Laufzeitintegration unangetastet. Login, Lizenzprüfung, Datenbank und Authentifizierung werden nicht durch die Asset-Produktion verändert.

## Aktueller Stand

- [x] **T1 erstellen** – 17 Gebäudemodule als gemeinsame 3D-Referenzreihe vorhanden.
- [x] **T2 erstellen** – 17 Gebäudemodule vorhanden; Wachstum gegenüber T1 geprüft.
- [x] **T3 erstellen** – 17 Gebäudemodule vorhanden; technische Prüfung bestanden, Stil-Feinschliff bleibt separat.
- [x] **T4 erstellen** – 17 Gebäudemodule vorhanden; technische Prüfung bestanden, Stil-Feinschliff bleibt separat.
- [x] **T5 erstellen** – 17 Gebäudemodule vorhanden; technische Prüfung bestanden, Stil-Feinschliff bleibt separat.
- [x] **T6 erstellen** – 17 Gebäudemodule vorhanden; technische Prüfung bestanden, Stil-Feinschliff bleibt separat.
- [x] **T7–T10 erstellen** – alle vier Reihen technisch vollständig gerendert und geprüft.
- [x] **Units** – 30 Referenzsprites für Schützen, Fahrzeuge und Tank-Soldaten T1–T10 erzeugt; Unity-Laufzeitfreigabe bleibt offen.
- [x] **Base von außen** – T1–T10 mit drei dokumentierten Außenvarianten erzeugt; Unity-Laufzeitfreigabe bleibt offen.
- [x] **Champions** – sieben vorhandene IDs mit Portrait- und Idle-Referenzansicht erzeugt; Unity-Laufzeitfreigabe bleibt offen.
- [x] **Payshop-Kosmetik** – 24 gameplay-neutrale Vorschaukarten mit stabilen Content-IDs erzeugt; Store-/Preiszuordnung bleibt offen.

Zwischenstände dürfen verwendet und danach verbessert werden. Ein Asset muss nicht am ersten Tag perfekt sein, aber jede Version wird reproduzierbar gespeichert, geprüft und als Ausgangspunkt für die nächste Stufe genutzt.

## 1. Gebäude: T3 bis T10

Die bestehende Gebäudereihe besteht aus 13 normalen Gebäuden und vier Mauermodulen: `Wall_straight`, `Wall_corner`, `Wall_gate`, `Wall_tower`. Jede Tier-Reihe umfasst daher 17 Exporte. T3–T10 umfassen damit insgesamt 136 geprüfte Gebäudesprites; Unity-Laufzeitfreigabe bleibt ein separates Gate.

### Produktionsaufgaben

- [x] **T3 erstellen** – alle 17 Gebäudemodule; 17/17 RGBA-Exporte, Overview, Blend-Quelle und Reports vorhanden.
- [x] **T4 erstellen** – alle 17 Gebäudemodule; 17/17 RGBA-Exporte, Overview, Blend-Quelle und Reports vorhanden.
- [x] **T5 erstellen** – alle 17 Gebäudemodule; 17/17 RGBA-Exporte, Overview, Blend-Quelle und Reports vorhanden.
- [x] **T6 erstellen** – alle 17 Gebäudemodule; 17/17 RGBA-Exporte, Overview, Blend-Quelle und Reports vorhanden.
- [x] **T7 erstellen** – alle 17 Gebäudemodule; 17/17 RGBA-Exporte, Overview, Blend-Quelle und Reports vorhanden.
- [x] **T8 erstellen** – alle 17 Gebäudemodule; 17/17 RGBA-Exporte, Overview, Blend-Quelle und Reports vorhanden.
- [x] **T9 erstellen** – alle 17 Gebäudemodule; 17/17 RGBA-Exporte, Overview, Blend-Quelle und Reports vorhanden.
- [x] **T10 erstellen** – alle 17 Gebäudemodule; 17/17 RGBA-Exporte, Overview, Blend-Quelle und Reports vorhanden.

### Abnahme je Gebäudereihe

- [ ] Alle Assets nutzen dieselbe festgelegte Kamera, den gleichen Winkel, dieselbe Orthoprojektion und die vereinbarte Skalierung von 112 Pixeln pro Welt-Einheit.
- [ ] Exportformat ist RGBA-PNG mit transparentem Hintergrund; kein Gebäude wird am Canvas abgeschnitten.
- [ ] Jede neue Tier-Stufe ist gegenüber der vorherigen sichtbar erkennbar, ohne das Thema oder die Silhouette des Gebäudes zu verlieren.
- [ ] Das Hauptquartier bleibt in jeder Stufe das größte und mächtigste Gebäude; Höhe, Grundfläche und Detaildichte müssen diese Rangordnung lesbar machen.
- [ ] Produktions- und Militärgebäude erhalten Upgrades, die zu ihrer Funktion passen; keine beliebigen Dekorationen ohne spielerische Lesbarkeit.
- [ ] Die vier Mauermodule behalten kompatible Modul-Fußabdrücke, damit bestehende Platzierung und Wandanschlüsse funktionieren.
- [ ] Pro Tier werden Quellen-Blend, Einzel-Exports, Übersicht, Manifest und Review-Report abgelegt.
- [ ] Es wird keine neue Tier-Stufe begonnen, bevor die vorherige Reihe technisch vollständig geprüft ist.

## 2. Units: dieselbe T1–T10-Logik

Vor dem Modellieren werden die tatsächlich verwendeten Klassen und IDs aus Config und Loader übernommen. Die Namen unten sind die fachlichen Reihen; technische IDs werden nicht erfunden.

### Schützen T1–T10

- [x] Roster- und Loader-Inventar für `Shooter` abschließen.
- [x] Schützen **T1–T10** erstellen; 10 PNGs unter `art/production/units-v1/output`.

### Fahrzeuge T1–T10

- [x] Roster- und Loader-Inventar für `Vehicle` abschließen.
- [x] Fahrzeuge **T1–T10** erstellen; 10 PNGs unter `art/production/units-v1/output`.

### Soldaten als Tanks T1–T10

- [x] Roster- und Loader-Inventar für `Infantry`/Miliz abschließen.
- [x] Tank-Soldaten **T1–T10** erstellen; 10 PNGs unter `art/production/units-v1/output`.

Die Tank-Soldaten bekommen eine breite, schwere und ruhige Frontsilhouette mit deutlich lesbarer Panzerung. Extreme Formen sind erlaubt, groteske oder unlesbare Details nicht. Pro Klasse wird zuerst eine kanonische Ansicht erstellt; zusätzliche Richtungen oder Kampfposen werden als eigener Produktionsschritt erfasst und nicht stillschweigend vorausgesetzt.

### Abnahme je Unit-Reihe

- [ ] T1–T10 zeigen eine nachvollziehbare visuelle Entwicklung bei gleicher Klassenidentität.
- [ ] Vollständige Silhouette, Pivot, Bodenhöhe und Maßstab sind für alle Tiers konsistent.
- [ ] Transparenter Hintergrund, Alpha-Rand, keine abgeschnittenen Teile und feste Kamera entsprechen der Gebäudepipeline.
- [ ] Idle-/Kampfpose und mehrere Blickrichtungen werden nur angelegt, wenn der Loader sie tatsächlich abfragt.
- [ ] Exportnamen und IDs werden aus dem vorhandenen Code abgeleitet und im Manifest dokumentiert.

## 3. Base von außen: T1–T10

- [x] Base-Außenansicht **T1–T10** erstellen; je Tier `front_gate`, `left_flank` und `rear_service`.
- [x] Für jede Stufe eine kanonische Front-/Dreiviertelansicht festlegen (`front_gate`).
- [x] Zusätzliche Varianten als klar getrennte Produktionsvarianten dokumentieren; Runtime-Einbindung bleibt ein eigenes Gate.
- [ ] Außenansicht klar von den einzelnen Gebäudesprites trennen; Base-Upgrades müssen als Gesamtfortschritt lesbar sein.

## 4. Champions / Helden

Der aktuelle Roster enthält mindestens **Bastion, Vega, Diesel, Falke, Wall, Kolben und Schnitter**. Die vorhandenen Namen, Klassen, Skills und Freischaltungen sind die verbindliche Grundlage.

- [x] Champion-Roster, IDs, Klassen und Loader-Verwendung aus `config.ts` und den Client-Datenpfaden inventarisieren.
- [x] Für jeden Champion eine eindeutige Formensprache, Farbrolle und Klassenlesbarkeit festlegen.
- [x] Champion-Porträt und kanonische Ganzkörper-/Idle-Ansicht erstellen.
- [ ] Kampf-, Auswahl- und eventuelle UI-Varianten nur anlegen, wenn sie im Code tatsächlich benötigt werden.
- [ ] Falls Champions keine eigenen T1–T10-Spielwerte besitzen, keine künstliche Tier-Progression erfinden: eine stabile Champion-Basis plus getrennte Kosmetikvarianten verwenden.
- [ ] Skill-Symbole und UI-Icons in derselben visuellen Sprache ergänzen.

## 5. Payshop-Kosmetik

Kosmetik ist ein separater Inhaltspfad und darf keine Werte, Kostenformeln, Kampfklassen oder Lizenzlogik verändern.

- [x] Eigenen Cosmetic-Ordner, Manifest und Content-ID-Schema anlegen.
- [x] Kategorien definieren: Elite, Mythic, Neon, Industrial, saisonal und Event.
- [x] Pro Kategorie ein Referenz-Set für Gebäude, Units, Base und Champions erstellen.
- [x] Sichtbare Vorschau und Fallback-Grundlage als getrennte Assetkarten vorsehen; Besitzstatus bleibt Runtime-Aufgabe.
- [x] Keine kosmetische Variante darf Angriff, Verteidigung, Leben, Traglast, Kosten oder Freischaltungen ändern; Manifest ist `gameplayNeutral`.
- [ ] Preis- und Store-Zuordnung erst nach der Asset-Freigabe ergänzen; Artwork und Monetarisierungsdaten getrennt versionieren.
- [ ] Speichergröße, Ladezeit und mobile GPU-Kosten pro Set dokumentieren.

## 6. Integration und Qualitätssicherung

- [ ] Unity-Importer auf Pivot, Pixels-per-Unit, Filter, Kompression, Mipmaps und Alpha-Einstellungen prüfen.
- [ ] Feste Kamera und Sortierregeln im Runtime-Scene-Test verifizieren.
- [ ] Asset-Manifest mit den tatsächlich geladenen IDs abgleichen.
- [ ] Einzelansicht, Gesamtübersicht und Ingame-Screenshot je abgeschlossener Reihe prüfen.
- [ ] Performance-Test mit typischer Base und maximaler Unit-Anzahl durchführen.
- [ ] `runtimeReady` erst setzen, wenn Technik-, Stil- und Laufzeitprüfung bestanden sind.
- [ ] Regressionstest für Login, Lizenz, Datenbank, Match-/Nakama-Flows und Savegame ausführen; bei reinem Artwork-Commit muss `Codebereich` unverändert bleiben.

## 7. Namens- und Ablageschema

- Gebäude: `BuildingType_tN.png`, z. B. `Headquarters_t3.png`
- Units: `UnitClass_tN.png`, technische Klassen-ID aus dem Loader übernehmen
- Base außen: `BaseExterior_<variant>_tN.png`
- Champions: `Champion_<id>_<pose>.png`
- Payshop: `Cosmetic_<category>_<contentId>_<target>_tN.png`
- Jede Reihe enthält zusätzlich `source/*.blend`, `source-manifest.json`, `overview.png`, `report.json` und den Review-Stand.

## Definition of Done

- [ ] Alle angeforderten Reihen T1–T10 sind vollständig oder ihr bewusst begrenzter Umfang ist im Manifest begründet.
- [ ] Jede Reihe ist technisch reproduzierbar, visuell unterscheidbar und im vorgesehenen Winkel exportiert.
- [ ] HQ, Base außen und Tank-Soldaten sind in ihrer Relevanz sofort erkennbar.
- [ ] Champions und Payshop-Kosmetik sind aus dem Gameplay-Tier-System getrennt.
- [ ] Unity lädt die freigegebenen IDs ohne Fallback-Fehler.
- [ ] Keine Änderungen an Login, Lizenzprüfung, Datenbank oder Authentifizierung wurden durch die Grafikproduktion eingeschleppt.
