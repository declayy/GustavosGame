# Wirtschaft und Kampf – Umsetzung A

Stand: 27.08.2026. Ausschließlich synthetische Zustände im Node-VM-Testlauf; keine Datenbank, Anmeldung oder Netzwerkverbindung verwendet.

## Änderungen

- `state.ts` rechnet zuerst bis zum nächsten tatsächlichen Ereignis mit den bisherigen Produktions- und Regenerationswerten. Anschließend werden Mauer, Forschung, Gebäude und Ausbildung abgeschlossen, Expeditionen aufgelöst/zurückgeführt und Fraktions-Raids verarbeitet. Das gilt auch bei mehreren Ereignissen während einer Offlinephase.
- Fertigstellungen und Rückkehrbelohnungen verwenden ihren tatsächlichen Zeitabschnitt. Tagesmissionen und Fokus-Events werden nicht auf den Zeitpunkt des späteren Abrufs umgebucht. Forschungsboni und Neuling-Bonus gelten nur innerhalb ihrer Zeitgrenzen.
- Bevölkerung folgt `dP/dh = 0,1 × (Kapazität − P)`. Moral folgt `dM/dh = 0,2 × (Versorgungsziel − M)`. Produktionsboni werden über die Moral-Kurve integriert, einschließlich des Übergangs bei Moral 50. Die vorhandenen Produktionswerte, Boni, Kapazitäten und Ereignisbelohnungen bleiben unverändert.
- Das Versorgungsziel wird auf UTC-Minuten und bei Zustandsereignissen bestimmt. Das optionale gespeicherte `colonyStep` hält dieses Ziel über beliebige Abrufe und JSON-Speichervorgänge hinweg fest; erwartete Ressourcen-/Bevölkerungs-/Moralwerte erkennen Aktionen zwischen Abrufen. Sichere konstante Ziele überspringen das Minutenraster, damit sehr alte Stände keine jahrzehntelange Minuten-Schleife auslösen.
- Rückläufige Zeit setzt `lastTickUnix` nicht zurück. Fehlende Zeitstempel beginnen am aktuellen Zeitpunkt; nichtendliche Anfragezeitpunkte werden abgewiesen. Alte Mauer-Gebäude behalten ein laufendes Upgrade bei der Migration ins Perimeterfeld. Vorhandene Ressourcen, Null-Moral und fehlender historischer Neuling-Schutz bleiben erhalten.
- `armyForce` hat den optionalen vierten Parameter `CombatTarget`: `zombie`, `boss`, `base`, `pvp`; Standard bleibt zur Kompatibilität `zombie`. Zombie-Forschung sowie passive/aktive/Skill-Boni des Zombie-Helden gelten nur gegen Zombies und den Zombie-Weltboss. Alle direkten Aufrufe in `state.ts` wurden zugeordnet, einschließlich Verstärkungen und Fraktionsverteidigung.
- Mit dem Hauptagenten abgestimmt: optionale `PlayerState.revision` und `Expedition.nodeId` für Transaktionen/Weltreservierungen. `rpcs.ts` und Test-Helfer gehören dem Hauptagenten; Scouts benötigen `pvp`, Weltboss-Vorschau und -Angriff `boss`.

## Prüfungen

Die Regressionen wurden vor der jeweiligen Korrektur ausgeführt: zunächst 17 fehlgeschlagene Fälle, nach Korrektur einer zu starken NPC-Testarmee ebenfalls der 18. Kampf-Fall. Drei weitere Fehler wurden anschließend separat rot/grün geprüft: zukünftiger Erstellungszeitpunkt, Stadtbelohnung bei Moral null, Raid-Verlust bei Moral null.

Aktuelle Suite: **24 Tests** in `Codebereich/GustavosGame.Nakama/tests/economy.test.cjs`. Enthalten sind Neubau, Upgrade, Forschung, Energie, Neuling-Grenzen, Ereignis-/Tageswechsel, Bevölkerung/Moral, JSON-Neuladen zwischen Abrufen, Änderungen durch RPCs, Lagergrenzen/Überlauf, Zeitrücklauf/Migration, Kampfzeitpunkt, mehrere Raids und alle Kampfumgebungen. Ergänzende Schutzprüfungen decken ungültige Zeitstempel und die effiziente Fortschreibung eines synthetischen 1970-Stands ab.

```powershell
# Im Nakama-Verzeichnis, mit Node im PATH:
node node_modules/typescript/bin/tsc --pretty false
node --test tests/economy.test.cjs
```

## Grenzen und Rollout

- Offline-/Polling-Gleichheit gilt bis auf übliche Gleitkomma-Rundungsreste; Tests vergleichen Wirtschaftswerte mit einer Toleranz von `1e-8`. Das Minutenraster für das Versorgungsziel ist eine ausdrücklich definierte Simulation, keine kontinuierlich exakte Lösung der rückgekoppelten Nahrungsversorgung.
- Bereits früher falsch gutgeschriebene Ressourcen werden nicht nachträglich entfernt. Überfällige Altjobs vor `lastTickUnix` werden am gespeicherten Cursor abgeschlossen; ihre nicht vorhandene historische Reihenfolge wird nicht erfunden.
- Raids folgen nun auch offline der bestehenden Kadenz aus Intervall und Vorwarnzeit. Diese notwendige Konsequenz gleicher Online-/Offline-Regeln sollte beim Balancing abgenommen werden; Ereignisse werden nicht stillschweigend wegen langer Abwesenheit ausgelassen.
- Node-VM und TypeScript-Compiler sind keine Nakama-/PostgreSQL-, Mehrspielerlast- oder Geräteabnahme. Solche Tests wurden in diesem Teilauftrag nicht ausgeführt.
- Die Scout-Anzeige nutzt nun dieselbe PvP-Zielklassifizierung wie die Kampfauflösung und
  berücksichtigt Mauerforschung, Fortifikation und stationierte Verstärkungen. Das ist durch
  eine gezielte Regression abgedeckt; die tatsächliche Unity-Darstellung bleibt Geräteabnahme.
