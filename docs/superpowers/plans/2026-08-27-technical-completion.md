# Technische Fertigstellung – Implementierungsplan

Grundlage: `docs/ANALYSE-2026-08-27.md`, vom Benutzer zur Umsetzung freigegeben.
Ziel: Die technischen Lücken schließen, ohne die spätere gemeinsame Gestaltung vorwegzunehmen.

## Verbindliche Grenzen

- Nur Commands, keine Maus- oder Desktop-Steuerung.
- Keine bestehenden Datenbanken starten, verändern oder löschen; Tests nutzen synthetische Daten.
- `apoc_device_id` bleibt erhalten; keine automatische neue Identität bei Fehlern.
- ServerManager und dessen Lizenz bleiben unverändert.
- Unity/Nakama bleiben der aktive Pfad; keine Farb-, Asset- oder Stilüberarbeitung.
- Kein öffentliches Deployment, keine echten Konten/Schlüssel, keine Veröffentlichung oder Signierung ohne vorhandene Berechtigung.
- Fehlende Unity-/Geräte-/Docker-Abnahme ausdrücklich dokumentieren, nicht durch Mock-Ergebnisse ersetzen.

## Technisches Design

Nakama-RPCs erhalten einen gemeinsamen Transaktionsadapter: Snapshot-Reads mit Versionsprüfung, gestagte Writes und ein atomarer Commit für alle beteiligten Objekte. Neue Objekte erhalten Create-only-Version `*`. Wiederholung nur bei nachgewiesenem Versionskonflikt, keine Wiederholung beliebiger Fehler. Eine optionale Operations-ID wird innerhalb desselben Commits gespeichert; bei Wiederholung bleibt die Aktion einmalig. Externe Gruppen-/Account-Nebenwirkungen werden nicht automatisch erneut ausgeführt.

Die Wirtschaft wird an tatsächlichen Ereigniszeitpunkten fortgeschrieben; Produktionsänderungen wirken erst ab Fertigstellung. Kampfboni erhalten einen expliziten Gegnertyp. Der Client nutzt einen zentralen Sitzung-/RPC-Dienst, erhält vorhandene Geräteidentität und verarbeitet Antworten in Reihenfolge. Fehlende Spielsysteme bekommen funktionale Ansichten im vorhandenen Stil.

Die Weltkarte bekommt persistente serverseitige Spielerpositionen und Ressourcenreservierungen. Bestehende Einzelspieler-Expeditionen müssen weiter zurückkehren können. Neue Weltaktionen führen Ressourcenänderungen und Reservierungen gemeinsam aus.

## Aufgaben und Abnahme

- [ ] **A: Wirtschaft/Kampf** – `state.ts`, `config.ts`, neue `tests/economy.test.cjs`. Erst fehlschlagende Tests: Neubau produziert bis Fertigstellung null; Polling/Offline identisch; Forschungs-/Rookie-Grenzen; PvP ohne Zombiebonus; Migration/Zeitrücklauf. Dann Regeln korrigieren und vorhandene Spielwerte erhalten.
- [ ] **B: Speicherung/Allianz** – neuer `storage.ts`, `main.ts`, `rpcs.ts`, `tests/storage.test.cjs`. Erst Konkurrenz-, Teilfehler-, Idempotenz- und Mitgliedschaftstests, dann atomarer RPC-Adapter, Revisionen, Statusfilter. Keine Truppenduplikation und kein Token-Rollback.
- [ ] **C: Client** – neue Netzwerk-/Eingabehilfen und Teilklassen; Änderungen an `Base3D.cs`, `ModernUI.cs`, `WorldNode.cs`. Erhalt der Geräte-ID, konfigurierbare Endpunkte, Session-Erneuerung, Fehlerzustände, kontrollierter Abbau, Touch/Safe Area, Mauertimer, stabile Chat-Eingabe; Kampagne/Story/Stadt/Erkundung/Ausrüstung/Fähigkeiten/Dialoge funktional anbinden. Tests für reine Hilfslogik und Unity-Tests für Lifecycle/Eingabe.
- [ ] **D: Welt** – neuer `world.ts`, RPC-Registrierung und Client-Anbindung. Tests für persistente Positionen, geteilte Ziele, Reservierung/Zurückkehr und konkurrierende Ressourcenabfragen. Echte Spieler IDs statt dekorativer fremder Basen.
- [ ] **E: Builds/Betrieb/Altbackend** – reproduzierbare Skripte/CI, lokales AssetForge-Paket, Buildszene, sichere Entwicklungsports und Produktionsvorlage, Backup/Restore-Runbook; SQLite-Abhängigkeit und atomare PvP-Speicherung/Rate-Limits im Altbackend. Tests und Builds ohne Zugriff auf vorhandene DB.
- [ ] **F: Integration/Review** – vollständige Tests, beide Backend-Builds, Client-Compilation soweit Runtime verfügbar, Review der Diffs, ehrlicher Abnahmestand und offene Geräte-/Betriebsanforderungen. Historische Defektreproduktion als behoben kennzeichnen und durch Regressionstests ersetzen.

## Ausführung und Zuständigkeiten

A, C und E haben disjunkte Dateien und können gemäß `dispatching-parallel-agents` unabhängig bearbeitet werden. B/D und die Integration liegen beim Hauptagenten. Nakama-`package.json`, `tsconfig.json` und Test-Helfer werden nur vom Hauptagenten geändert. C verwendet die vom Hauptagenten abgestimmten Welt-RPC-Verträge. Jeder Bereich erhält erst Verhaltenstests und anschließend eine Diff-Prüfung.

## Fortschritt

- Arbeitskopie: `F:/GitHub/GustavosGame-technical`, Branch `codex/game-technical-foundation`.
- Ausgangsstand: `cf332ca`; Analyseunterlagen unverändert übernommen.
- Entscheidung: Sichere lokale Umsetzung und reproduzierbare Abnahme statt öffentlicher Veröffentlichung; echte Betreiber-Secrets und Store-Signierung werden nicht erfunden.
