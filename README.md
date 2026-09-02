# GustavosGame

Zombie-Endzeit-4X-Strategiespiel für Android/iOS mit serverseitigen Spielregeln.
Kein Echtgeld-Shop: Fortschritt, Beschleuniger und Gegenstände werden im Spiel verdient.
Technischer Entwicklungsstand, noch keine abgenommene Store-Veröffentlichung.

## Aktive Architektur

| Teil | Pfad | Rolle |
| --- | --- | --- |
| Unity `6000.5.0f1` | `Codebereich/Client` | Aktive Szene `Assets/hj.unity`, `Base3D`/`ModernUI` |
| Nakama / TypeScript | `Codebereich/GustavosGame.Nakama` | Aktives Backend, RPCs, Storage, Allianzen, Chat |
| PostgreSQL 16 | Nakama Compose | Persistente Konten und Spielstände |
| .NET 10 / SQLite | `Codebereich/GustavosGame.Server` | Separater Altprototyp und Regressionstests |
| Shared C# | `Codebereich/GustavosGame.Shared` | Modelle/Regeln des Altprototyps |

Nakama und das Altbackend besitzen unterschiedliche Konten und Datenmodelle. Es gibt
keine automatische Migration. Vorhandene Geräte-ID `apoc_device_id`, Konten, Tokens und
Datenbanken erhalten; bei Verbindungsfehlern keine neue Identität erzeugen.
Die ältere `Codebereich/Client/README.md` beschreibt den ursprünglichen .NET-Client,
nicht den aktiven Szenenpfad.

## Prüfungen

PowerShell 7, Node/npm, .NET SDK `10.0.400`, Python 3.13:

```powershell
./scripts/check.ps1
```

Das baut/testet beide Backends und die reinen C#-Clienthelfer sowie Backupskripte.
Alle Testdaten sind synthetisch; die versionierte `gustavosgame.db` wird nie geöffnet.
Die GitHub-CI ergänzt einen echten Nakama/PostgreSQL-Integrationstest mit neuen Volumes.
Unity und Geräteabnahme sind separate Prüfungen.

## Neuer lokaler Nakama-Teststack

Nur mit installiertem Docker und einem ausdrücklich neuen Compose-Projekt:

```powershell
Set-Location Codebereich/GustavosGame.Nakama
npm ci --ignore-scripts --no-audit --no-fund
npm test
$env:COMPOSE_PROJECT_NAME = 'synthetic-' + [guid]::NewGuid().ToString('N')
docker compose up -d --wait --wait-timeout 120
node tests/integration.cjs
```

API/WebSocket: `http://127.0.0.1:7350`, Konsole: `http://127.0.0.1:7351`.
PostgreSQL ist nicht am Host veröffentlicht. Lokale Defaultkeys/Passwörter niemals
öffentlich verwenden. Das Root-README gibt keine Freigabe, vorhandene Daten zu starten
oder Volumes zu löschen. Auf Mobilgeräten ist Loopback das Telefon selbst; einen
freigegebenen HTTPS-Endpunkt über die Clientkonfiguration setzen.

## Unity-Build

AssetForge ist als lokales Paket vollständig im Checkout enthalten. Kein externer
Geschwisterordner erforderlich. `hj.unity` ist die aktivierte Buildszene.

```powershell
$env:UNITY_EDITOR = 'C:/Pfad/Unity/6000.5.0f1/Editor/Unity.exe'
./scripts/unity.ps1 -Mode Test
./scripts/unity.ps1 -Mode Build -Target StandaloneWindows64
# Mit installiertem Android-Modul:
./scripts/unity.ps1 -Mode Build -Target Android
```

Nur Batchmodus, kein interaktives Editorfenster. Ausgaben unter
`Codebereich/Client/Builds`, Logs unter `Codebereich/Client/Logs`. Die manuelle Unity-CI
benötigt einen eigenen lizenzierten Runner. Signierung und Store-Veröffentlichung werden
nicht eingerichtet; Android ist eine Development-APK, iOS ein Xcode-Export.

Für den browserfähigen Start wird zusätzlich das Unity-WebGL-Ziel `ApocalypsePWA`
verwendet. Die PWA kann auf PC, Android und iPhone über HTTPS im Browser geöffnet
und installiert werden. Die VPS-/DNS-/Nakama-Topologie und der sichere Web-Release-
Upload sind in [WEB_PWA_HOSTING.md](docs/WEB_PWA_HOSTING.md) dokumentiert. Einen
fertigen Unity-WebGL-Ordner prüft und hasht `./scripts/prepare_web_release.ps1`,
bevor er nach `/srv/gustavosgame/web` übertragen wird.

## Altbackend

`GAME_DB` ist Pflicht und muss bewusst auf eine separate DB außerhalb des Checkouts
zeigen; ohne Angabe bricht der Start ab. Erst ein neues Datenverzeichnis erstellen,
`ASPNETCORE_URLS=http://127.0.0.1:5099` setzen, dann
`dotnet run --project Codebereich/GustavosGame.Server --no-launch-profile`.
Keine bestehende DB ohne Backup/Restoreprobe migrieren. Login-Passworthashes und
Tokenformat bleiben erhalten; neue Passwörter benötigen mindestens 12 Zeichen.
Der globale Mutationslock schützt nur einen Serverprozess, kein Scale-out.

## Dokumentation und Abnahme

- [Buildbefehle, Betriebsgrenzen und Backup/Restore-Runbook](docs/build-implementation.md)
- [Technische Bestandsaufnahme](docs/ANALYSE-2026-08-27.md)
- [Freigegebener Implementierungsplan](docs/superpowers/plans/2026-08-27-technical-completion.md)

Lokale Testresultate belegen keine Unity-Compilation, echten Online-Durchlauf,
Gerätebedienung oder Mehrspielerlast. Fehlende Laufzeiten und Abnahmen stehen im
Buildbericht. Kein öffentliches Deployment, keine echten Betreiber-Secrets und keine
Änderung am ServerManager oder dessen Lizenzsystem.
