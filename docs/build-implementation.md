# Builds, Betrieb und Altbackend

Stand: 2026-08-27. Aktiver Pfad: Unity `Assets/hj.unity` → Nakama → PostgreSQL.
Das .NET-/SQLite-Backend ist ein separat getesteter Altprototyp; Konten werden nicht
automatisch zwischen beiden Backends migriert.

## Reproduzierbare Voraussetzungen

| Werkzeug | Festlegung |
| --- | --- |
| Unity | `6000.5.0f1`, erforderliches Plattformmodul und gültige Betreiberlizenz |
| Node CI | `24.19.0`; `npm ci` verwendet das versionierte Nakama-Lockfile |
| .NET SDK CI | `10.0.400`; `Microsoft.Data.Sqlite 10.0.11`, NuGet-Lockfiles |
| Python CI | `3.13.7`; Backupskript verwendet ausschließlich Standardbibliothek |
| Nakama | `3.26.0`, Docker-Manifest-Digest im Compose festgelegt |
| PostgreSQL | Major 16 Alpine, exakter Docker-Manifest-Digest im Compose festgelegt |

Docker-Digests und GitHub-Actions-Commit-IDs wurden gegen die jeweiligen Registry/
Git-Remotes aufgelöst. Aktualisierungen erfolgen bewusst mit erneuter Integration.
AssetForge `0.1.0` liegt jetzt einschließlich vorhandener Unity-GUIDs unter
`Codebereich/Client/Packages/com.gustavos.assetforge`; die externe Geschwisterkopie
ist nicht mehr erforderlich. Paketquelle auf Schlüssel/Passwörter/absolute Pfade
geprüft: keine Zugangsdaten übernommen. Lokale Generierungsdienste bleiben optional.
URP ist auf die bereits im Lockfile aufgelöste Editorversion `17.5.0` ausgerichtet.

## Lokale Prüfung ohne bestehende Daten

Im Repository-Stamm, PowerShell 7 mit `dotnet`, `npm`, `python` im PATH:

```powershell
./scripts/check.ps1
```

Wenn die Windows-NPM-Verknüpfung nicht verfügbar ist, akzeptiert das Skript auch den
Node-Interpreter und das versionierte CLI explizit:

```powershell
./scripts/check.ps1 -Node 'C:/Pfad/node.exe' -Npm 'F:/Pfad/npm-cli.js' -Python 'C:/Pfad/python.exe'
```

Einzelne Befehle:

```powershell
dotnet restore tests/Legacy/Legacy.Tests.csproj --locked-mode
dotnet build Codebereich/GustavosGame.slnx --no-restore -c Release --nologo
dotnet test tests/Legacy/Legacy.Tests.csproj --no-restore -c Release --nologo
dotnet run --project Codebereich/Client/Assets/Tests/Core/ClientCoreTests.csproj --nologo
python -m unittest discover -s scripts/tests -v
```

Im Nakama-Verzeichnis: `npm ci --ignore-scripts --no-audit --no-fund`, dann `npm test`.
`npm test` umfasst aktuell 43 synthetische Regressionen. Zusätzlich kann die offizielle
Nakama-3.26-Binärdatei die erzeugte Runtime ohne Datenbank prüfen:
`build/tools/nakama/nakama.exe check --runtime.path ./build`.
`check.ps1` startet keine echten Spielserver. Die Legacy-Tests starten kurzlebige
HTTP-Prozesse auf Loopback mit eigens erzeugten Datenbanken in OS-Temp-Verzeichnissen;
sie öffnen niemals die versionierte `gustavosgame.db`. Bestehende DB-Dateien wurden
bei dieser Arbeit nicht geöffnet, migriert oder verändert.

## Unity ausschließlich per Command

```powershell
$env:UNITY_EDITOR = 'C:/Pfad/Unity/6000.5.0f1/Editor/Unity.exe'
./scripts/unity.ps1 -Mode Test
./scripts/unity.ps1 -Mode Build -Target StandaloneWindows64
./scripts/unity.ps1 -Mode Build -Target Android
# iOS: auf geeignetem macOS-Host mit installiertem iOS-Modul exportieren
./scripts/unity.ps1 -Mode Build -Target iOS
```

Alle Aufrufe verwenden `-batchmode -nographics`. Tests verwenden ausdrücklich kein
`-quit` und müssen ein erfolgreiches, nicht leeres NUnit-Ergebnis liefern. Builds
verwenden `Gustavos.Build.GameBatchBuild.Build`, prüfen Editorversion/erste Buildszene
und schlagen bei Buildfehlern fehl. `hj.unity` ist die erste aktivierte Buildszene.
Ausgaben: `Codebereich/Client/Builds/`; Logs/Testergebnisse: `Codebereich/Client/Logs/`.
Android erzeugt nur eine Development-APK mit Debug-Signatur, iOS ein Xcode-Projekt;
Store-Signierung, Veröffentlichung, Zielgeräte und Performance sind separate Abnahmen.
Die optionale manuelle Unity-CI benötigt einen vorbereiteten Runner mit dem Label
`unity-6000.5`, PowerShell 7, `UNITY_EDITOR` und einer gültigen Lizenz. Unvertrauenswürdige
Branches dürfen auf einem selbst gehosteten Runner nicht ausgeführt werden.

## Entwicklung und echte Integration

`docker-compose.yml` veröffentlicht nur Loopback-Ports: 7350 API/WebSocket, 7351 Konsole,
7349 gRPC. PostgreSQL bleibt im Compose-Netz. `localdb` und Nakama-Defaultkeys sind
ausschließlich lokale Entwicklungswerte. Bestehende Volumes nicht löschen oder
unbemerkt mit neuen Images starten: vor Updates Backup und Restoreprobe durchführen.

Für einen ausdrücklich neuen Teststack im Nakama-Verzeichnis:

```powershell
$env:COMPOSE_PROJECT_NAME = 'synthetic-' + [guid]::NewGuid().ToString('N')
docker compose up -d --wait --wait-timeout 120
node tests/integration.cjs
# Nur das oben neu erzeugte synthetische Projekt entfernen, nie Produktionsdaten:
docker compose down --volumes --remove-orphans
```

Die reguläre CI führt Backend-/Backup-/Client-Hilfstests sowie einen eigenen echten
Nakama/PostgreSQL-Job mit eindeutiger Projekt-ID und frischen synthetischen Volumes aus.
Die CI-Datei allein ist kein Nachweis eines erfolgreichen CI-Laufs.

## Produktionsvorlage und Geheimnisse

`Codebereich/GustavosGame.Nakama/deploy/compose.production.example.yml` ist eine
eigenständige Vorlage, **kein Override** der Entwicklungsdatei. Alle Geheimnisse sind
Pflicht-Umgebungsvariablen; fehlende Werte brechen Compose ab. Variablennamen stehen in
`deploy/.env.example`. Echte Werte außerhalb des Git-Checkouts verwalten. Keine
Secret-Werte in Konsolenprotokolle oder `docker compose config` kopieren. Docker-Daemon-
Zugriff gibt Zugriff auf Env/Prozessargumente und muss privilegiert bleiben.

`NAKAMA_DATABASE_ADDRESS` hat die Form
`nakama:URL_ENCODED_PASSWORD@postgres:5432/nakama?sslmode=disable` und muss zum
`POSTGRES_PASSWORD` passen. Die unverschlüsselte DB-Verbindung ist nur für das private
Compose-Netz derselben Maschine vorgesehen; externes PostgreSQL benötigt überprüftes TLS.
Session-, Refresh- und Console-Signierschlüssel stabil erhalten: spontane Rotation
invalidiert Sitzungen. Der Client-Server-Key ist keine geheime Benutzerberechtigung.

Erst eine Restoreprobe, danach kontrolliert Migration und Dienststart durchführen.
Schema-Migration wird in der Produktionsvorlage bewusst nicht automatisch beim Restart
ausgeführt. Beispiel im `deploy`-Verzeichnis mit bereitgestellten Betreiber-Variablen:

```powershell
docker compose -p approved-game -f compose.production.example.yml up -d postgres
docker compose -p approved-game -f compose.production.example.yml run --rm nakama migrate up --database.address $env:NAKAMA_DATABASE_ADDRESS
docker compose -p approved-game -f compose.production.example.yml up -d nakama
```

Diese Befehle wurden nicht auf vorhandenen Daten ausgeführt. Vor Internetbetrieb fehlen
ein freigegebener TLS-Reverse-Proxy mit WebSocket-Unterstützung, Zertifikatserneuerung,
Firewall/Proxy-Limits, eingeschränkter Admin-Zugriff (VPN/SSH), Monitoring und Lasttest.
Nur den Proxy veröffentlichen; Port 7351 bleibt administrativ und nicht öffentlich.
Siehe [Nakama-Konfiguration](https://heroiclabs.com/docs/nakama/getting-started/configuration/).

## Backup und Restore-Runbook

Backups enthalten Konten, Tokens und persönliche Daten: außerhalb Git, verschlüsselt,
mit eingeschränkten Zugriffsrechten und verschlüsselter Offsite-Kopie speichern. Betreiber
legen RPO/RTO und Aufbewahrung fest; Startwert für die Abnahme: täglich plus vor jedem
Upgrade, 30 tägliche und 12 wöchentliche Stände. Erfolg/Misserfolg, Alter, Größe und freien
Speicher überwachen. Mindestens monatlich in einer isolierten Umgebung wiederherstellen.

### SQLite (Altbackend)

```powershell
python scripts/database_backup.py backup /explicit/live/game.db /secure/backups/game-20260827.db
python scripts/database_backup.py restore /secure/backups/game-20260827.db /isolated/new-game.db
```

Quelle ist explizit und read-only, Ziel muss neu sein und dessen Verzeichnis existieren.
SQLite-Backup-API übernimmt committed WAL-Daten; `integrity_check` prüft die Kopie. Ein
atomarer Hardlink veröffentlicht sie ohne Überschreiben; Dateisysteme ohne Hardlinks
brechen sicher ab. Niemals die aktive `.db` ohne WAL als normale Dateikopie sichern.
Restore überschreibt keine aktive DB: erst isoliert prüfen, Dienst anhalten, `GAME_DB`
gezielt auf die geprüfte neue Datei umstellen, starten und Stichproben durchführen.
Alte Datei für Rollback erhalten. Backups nicht auf FAT-/Cloud-Sync-Ziele schreiben.

### PostgreSQL (aktiver Nakama-Pfad)

`pg_dump --format=custom --no-owner --no-acl --file=/secure/new-snapshot.dump` mit einer
expliziten Verbindung zum freigegebenen Datenbankziel verwenden. Passwort über sichere
`PGPASSFILE`-Datei mit restriktiven Rechten, nicht im Kommando oder Repository. Das
PostgreSQL-Clienttool muss zur Server-Majorversion passen. Vorher prüfen, dass das
Ziel noch nicht existiert; der Backupjob darf keine vorherigen Sicherungen überschreiben.
`pg_restore --list /secure/new-snapshot.dump` und Prüfsumme protokollieren. Bei lokaler
Docker-Ausführung binäre Dumps per `docker cp` kopieren, nicht durch PowerShell-Textpipes.

Für die Restoreprobe einen **neuen Compose-Projektnamen und ein neues Volume** ohne
öffentliche Ports wählen, dort eine neue Datenbank anlegen und
`pg_restore --exit-on-error --single-transaction --no-owner --no-acl --dbname=NEUE_DB SNAPSHOT`
ausführen. Niemals `--clean` oder ein vorhandenes Produktionsziel verwenden. Passende
Nakama-Version gegen die isolierte DB starten, Konten/Spielstände/Allianzen und die
Idempotenz nach Wiederholung kontrollieren. Erst nach dokumentierter Prüfung ist ein
geplanter Umschaltvorgang zulässig; alte Volumes bis zum Ende des Rollbackfensters behalten.
Siehe [pg_dump](https://www.postgresql.org/docs/16/app-pgdump.html) und
[pg_restore](https://www.postgresql.org/docs/16/app-pgrestore.html).

Operations-Receipts werden zusammen mit Spielzuständen gesichert und haben derzeit keine
automatische Ablaufzeit. Sie schützen auch späte Wiederholungen. Weder Receipts blind
löschen noch eine willkürliche Ablaufzeit einführen; dafür erst ein serverseitig erzwungenes
Replayfenster entwerfen. Storage-Wachstum und freien Plattenplatz überwachen.

## Altbackend-Härtung und Grenzen

PvP speichert beide Teilnehmer einschließlich Power/Allianz-ID in einer SQLite-Transaktion;
ein Fehler oder verschwundener Spieler rollt alles zurück. Der vorhandene globale
Read/Modify/Write-Lock bleibt für einen **einzelnen Prozess** erhalten; mehrere Prozesse
auf derselben SQLite-DB sind nicht unterstützt. PBKDF2 läuft außerhalb dieses Locks.
Schema, bestehende PBKDF2-Parameter, Hashes und Tokens werden nicht migriert. Erfolgreicher
Login rotiert den Token wie zuvor; ein Serverupgrade allein ändert ihn nicht.

Neue Passwörter benötigen 12–1024 Zeichen, bestehende kurze Passwörter bleiben beim Login
gültig. Login/Registrierung gemeinsam: 10 Anfragen je Minute/Verbindungs-IP; insgesamt
120 je Minute/IP, keine Warteschlange, HTTP 429 mit Retry-After. Unbekannte Loginnamen
führen ebenfalls PBKDF2 aus. Maximal 16 KiB HTTP-Body und begrenzte Anmeldedaten.
Proxy-Header werden nicht vertraut; hinter einem Proxy teilen Clients standardmäßig
dessen Limit. Eine erlaubte Proxykonfiguration und verteilte Limits sind vor Scale-out
gezielt zu ergänzen. Das ist kein vollständiger DDoS-Schutz.

`GAME_DB` muss explizit gesetzt sein; fehlend/leer stoppt das Programm, bevor eine DB
geöffnet wird. Für einen neuen lokalen Testbetrieb ein neues Verzeichnis außerhalb des
Checkouts wählen und `ASPNETCORE_URLS=http://127.0.0.1:5099` setzen.

Die Abhängigkeit wurde auf [Microsoft.Data.Sqlite 10.0.11](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.11)
mit SQLitePCLRaw 2.1.12 aktualisiert. Ein Test fragt die tatsächliche native SQLite-Version
ab und verlangt mindestens 3.50.2, die Reparatur von
[CVE-2025-6965 laut SQLite](https://sqlite.org/cves.html).

## Lokal nachgewiesen / noch offen

- Legacy-Redphase: 5 erwartete Fehler (Teilcommit, fehlendes Authlimit, schwache Neupasswörter,
  überlange Anmeldedaten, native SQLite 3.46.1), 1 bestehender Erfolgsfall.
- Nach Reparatur: 6/6 reale HTTP-/SQLite-Tests in Debug und Release bestanden;
  Release-Build mit 0 Warnungen/0 Fehlern. NuGet meldet bei `--vulnerable
  --include-transitive` keine bekannten anfälligen Pakete.
- Backupskript: 4/4 Tests mit synthetischen DBs bestanden, einschließlich WAL und Nichtüberschreiben.
- Unity/Docker/`postgres`/`pg_ctl` ursprünglich nicht im PATH, geprüften Standardverzeichnissen
  oder als entsprechende Dienste gefunden. Der Integrationsbereich hat anschließend die
  offizielle portable Nakama-3.26.0-Binary in `build/tools/nakama` bereitgestellt;
  deren Modulprüfung ist keine PostgreSQL-Integration. Keine GUI gestartet.
- Unity-Compilation/Playerbuild, echte Nakama/PostgreSQL-Integration, Produktions-Restore,
  Geräte-/Touch-/Grafikprüfung und veröffentlichte CI-Läufe sind lokal **nicht abgenommen**.
  Client-Hilfstests und VM-Tests ersetzen diese Prüfungen nicht.
