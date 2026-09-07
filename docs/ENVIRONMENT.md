# GustavosGame – Entwicklungsumgebung

Verbindliche Werkzeugversionen für lokale Prüfungen und CI. Die CI
(`.github/workflows/check.yml`, `unity.yml`) ist die Referenzverifikation;
diese Liste macht dieselben Versionen lokal reproduzierbar.

## Pflicht-Toolchain

| Werkzeug | Version | Zweck |
| --- | --- | --- |
| PowerShell | 7 (pwsh) | `scripts/check.ps1`, `scripts/unity.ps1` |
| Node.js + npm | 24.19.0 | Nakama-TypeScript-Build & Tests (`npm ci`) |
| .NET SDK | 10.0.400 | Altbackend `GustavosGame.Server`, `Legacy.Tests`, Client-Core-Tests |
| Python | 3.13.7 | Asset-/Audit-/Backup-Skripte (nur Stdlib + Pillow 12.3.0) |
| Docker Desktop | aktuell | lokaler Nakama/PostgreSQL-Teststack (`docker compose`) |
| Git | ≥ 2.55 | Versionierung; **Git LFS** für Binärdateien |
| Unity | 6000.5.0f1 + Plattformmodule | Client; ausschließlich Batchmodus (lizenzierter Runner) |

## Installation (Windows, winget)

```powershell
winget install --id Microsoft.PowerShell --exact
winget install --id OpenJS.NodeJS.LTS --exact
winget install --id Microsoft.DotNet.SDK.10 --exact
winget install --id Python.Python.3.13 --exact
winget install --id Docker.DockerDesktop --exact   # danach ggf. Neustart
winget install --id Git.Git --exact
```

NPM fehlt als eigenständiges Paket: Nach der Node-Installation ist `npm`
über `npm install -g npm@<passend>` bzw. das mitgelieferte `npm` nutzbar
und wird durch das versionierte `package-lock.json` fixiert.

Unity und die optionalen Mobilmodule werden manuell aktiviert (Betreiberlizenz);
`scripts/unity.ps1` verlangt `UNITY_EDITOR` auf die Editor-Binary.

## Repo-Zustand & Binärdateien

- Remote: `https://github.com/declayy/GustavosGame.git`, Branch `master`.
- **Git LFS**: `.gitattributes` leitet große Binärtypen (`.blend`, `.fbx`,
  `.glb`, Bilder, Modelle, Audio) durch LFS. Vor dem ersten Checkout auf einem
  neuen Rechner: `git lfs install`. Alte, bereits getrackte Blobs bleiben bis
  zur (freiwilligen) Migrations-/History-Umschreibung im Pack-Format.
- Regenerierbare Artefakte (`.blend1`, `*.pyc`, `*.log`, `*.db`) sind laut
  `.gitignore` nicht versioniert; gelöschte Indexeinträge nicht ohne Not
  zurückholen.
- Secrets: Repository ist gitleaks-gescannt (Konfiguration in `.gitleaks.toml`);
  lokale Logins/Passwörter gehören ausschließlich in `local.yml`/`.env` und
  nie ins Repo.

## Lokale Prüfungen (ohne bestehende Daten)

```powershell
./scripts/check.ps1
./scripts/check.ps1 -Npm 'C:/Pfad/npm.cmd' -Node 'C:/Pfad/node.exe' -Python 'C:/Pfad/python.exe'
```

Neuer isolierter Nakama-Teststack (nie vorhandene Volumes anfassen):

```powershell
Set-Location Codebereich/GustavosGame.Nakama
npm ci --ignore-scripts --no-audit --no-fund
npm test
$env:COMPOSE_PROJECT_NAME = 'synthetic-' + [guid]::NewGuid().ToString('N')
docker compose up -d --wait --wait-timeout 120
node tests/integration.cjs
```

Näheres: `README.md`, `docs/build-implementation.md`.