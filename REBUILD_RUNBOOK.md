# APOCALYPTIC RISING — Wiederherstellungs-Runbook (nach PC-Reset)

> Ziel: Nach einem kompletten PC-Reset alles sauber wieder aufsetzen und **sofort weiterarbeiten** können.
> Begleitdokument zum Spiel-Design in **`APOCALYPTIC_RISING_V1.md`** (das WAS wir bauen). Dieses Doc ist
> das WIE-baue-ich-die-Maschine-wieder-auf.

---

## 0. Das Wichtigste — nichts geht verloren
- **Alles liegt auf GitHub:** `https://github.com/declayy/GustavosGame.git` (Branch `master`).
- Nach Reset schlicht: `git clone https://github.com/declayy/GustavosGame.git`
- Die **9 weiteren Gustavos-Projekte** sind ebenfalls je ein eigenes Repo unter `github.com/declayy/…`
  (GustavosClothes, GustavosCompanion, GustavosGarage, GustavosLicences, GustavosProtector,
  GustavosServerManager, GustavosTweak, GustavosWebTool). Jeweils einzeln klonen.
- **WICHTIG — Laufwerksbuchstabe ist egal/instabil:** Das Projekt lag schon auf `D:` und dann `F:`.
  **Nichts** hardcodet einen Laufwerksbuchstaben — der Client verbindet über `127.0.0.1`, Pfade sind
  relativ. Nach dem Klonen einfach an den neuen Ort legen; nur die Pfade in Befehlen unten anpassen.

---

## 1. Tools installieren (mit exakten Versionen)
| Tool | Version / Hinweis | Wofür |
|---|---|---|
| **Git** | aktuell | Repos klonen |
| **Unity Hub + Unity** | **6000.5.0f1** (exakt, siehe `Codebereich/Client/ProjectSettings/ProjectVersion.txt`) | Client (URP-Projekt) |
| **Node.js** | LTS (18/20/22) | Nakama-TS-Server bauen (`tsc`) |
| **Docker Desktop** | aktuell | Nakama + PostgreSQL laufen lassen |
| **.NET SDK** | 8.0+ | nur für das Legacy-.NET-Backend (Referenz, `GustavosGame.Server/.Shared`) |
| **Tripo3D** | Account (Web) | 3D-Asset-Quelle (Schicht 1) — oder dein eigener Generator |
| **Mixamo** | Adobe-Login (gratis) | Auto-Rigging + Lauf-/Idle-Animationen für Avatar/NPCs |
| *(optional)* Blender | aktuell | Modelle nachbearbeiten |

---

## 2. Server (Nakama) hochfahren — Runbook
Verzeichnis: `Codebereich/GustavosGame.Nakama`

```bash
cd Codebereich/GustavosGame.Nakama
npm install                       # einmalig nach Klon
npm run build                     # = tsc  → bündelt config.ts/state.ts/rpcs.ts/main.ts nach build/
docker compose up -d              # startet Nakama + PostgreSQL
docker compose restart nakama     # lädt das frische TS-Modul
```
- **Nakama-Server-Key:** `defaultkey` · **Host/Port:** `127.0.0.1:7350` (HTTP) — so verbindet der Client.
- **Konsole:** `http://127.0.0.1:7350` (Nakama Dev-Konsole).
- **REGEL:** `docker compose restart nakama` **NIE, während gespielt wird** (kickt die Session).
- **Server-Logik testen ohne Unity:** die reinen Formeln lassen sich in eigenständigen Node-Skripten
  prüfen (Funktionen aus `config.ts` importieren/kopieren, Zahlen gegenrechnen) — so wurde das Balancing verifiziert.

---

## 3. Client (Unity) öffnen & starten
1. Unity Hub → **Add project** → Ordner `Codebereich/Client` → mit **6000.5.0f1** öffnen.
2. Szene öffnen: `Assets/hj.unity`.
3. **Einstieg (kein Editor-Aufbau nötig):** ein leeres GameObject trägt `Base3D.cs`; das fügt beim Start
   automatisch `ModernUI` hinzu. **Play** drücken.
4. Der Client verbindet automatisch mit `127.0.0.1:7350` (`defaultkey`), authentifiziert per **Device-ID**
   (in `PlayerPrefs` unter `apoc_device_id`). Ist der Server offline → klarer Offline-Testmodus.

---

## 4. Projektstruktur-Karte (wo liegt was)
```
GustavosGame/
├─ APOCALYPTIC_RISING_V1.md      ← DER Spiel-Plan (Design, Zahlen, Optik, Generator, Meilensteine)
├─ REBUILD_RUNBOOK.md            ← dieses Doc
├─ MASTERPLAN.md, BUILDINGS_L1_30.md (volle L1–30-Tabellen), MVP_AND_STYLE.md, BASE_GAME_PLAN.md
├─ ChatGPT_*.md                  ← ALTE Art-Prompts (überholt durch den Generator-Ansatz; nur Referenz)
└─ Codebereich/
   ├─ Client/                    ← Unity-6-Projekt (URP)
   │  └─ Assets/
   │     ├─ hj.unity             ← Hauptszene
   │     └─ Scripts/World/
   │        ├─ Base3D.cs         ← 3D-Welt, Iso-Kamera, IMGUI, Nakama-Client, Gebäude-Platzierung
   │        │                       ← HIER kommen Avatar/Walkaround/NPC-Interaktion rein
   │        ├─ ModernUI.cs       ← UITK/LEWZ-Style-UI (alle Panels)
   │        ├─ Sprites.cs        ← prozedurale 2D-Gebäude + PNG-Drop-in-Override (Buildings2D/<Typ>_t<tier>)
   │        ├─ Avatars.cs        ← 8 Kommandanten, Auswahl (PlayerPrefs apoc_avatar)
   │        └─ Icons.cs          ← prozedurale Icons + Override
   │     └─ Resources/
   │        ├─ Buildings2D/      ← gecuttete Gebäude-PNGs (Platzhalter)
   │        ├─ Buildings/        ← einige echte 3D-Modelle (Commercial/Industrial, Colormap)
   │        ├─ Avatars/          ← Porträts: player_variant_0..7, unit_*, hero_*, enemy_*
   │        └─ Icons/, Sprites/
   ├─ GustavosGame.Nakama/       ← SERVER (TypeScript, Docker)
   │  ├─ config.ts               ← BALANCE-BIBEL (alle Zahlen: Gebäude/Truppen/Helden/Zombies/NPC-Basen/VIP/Forschung/Events)
   │  ├─ state.ts                ← Spielzustand + Kampf-Auflösung (resolveBattle, resolvePvp)
   │  ├─ rpcs.ts                 ← alle Server-RPCs (Client-Aktionen)
   │  ├─ main.ts                 ← Modul-Registrierung
   │  ├─ docker-compose.yml, local.yml, tsconfig.json, package.json
   │  └─ build/                  ← generiertes Bundle (aus npm run build)
   ├─ GustavosGame.Server/       ← ALTES .NET-Backend (nur Referenz für Formeln)
   ├─ GustavosGame.Shared/       ← .NET Shared/DTOs (Referenz)
   └─ GustavosGame.slnx          ← .NET-Solution (Referenz)
```

---

## 5. Aktueller Stand (was ist gebaut / Platzhalter / schlafend)
- **Server ✅ komplett & deployed:** Wirtschaft (5 Rohstoffe, Gebäude, HQ-Gate, Mehrfach-Ressourcen +
  Limits), Militär (3 Klassen × 10 Tiers, Heilung), 2-Phasen-Kampf, Wall-Fortify + House-Mechanik,
  Forschung (12), Helden (7), VIP (0–10), Items/Truhen, PvE (Zombie-Nester + NPC-Basen), PvP-Logik,
  Allianz, Chat, Events (Rotation/Login/Quests/Basar), Weltboss. Node-getestet.
- **Client 🟨 funktioniert, Optik = Übergang:** Login, 3D-Basis, alle Panels, Pan/Zoom/Rotate. Aktuell
  `Use2DBuildings = true` → 2D-Sprite-Standees im Iso-Winkel. Die prozeduralen 3D-Kits
  (`BuildProcedural`/`BuildTypeStructure` in Base3D.cs) sind vorhanden, aber **schlafend**.
- **Assets 🟨 Platzhalter:** prozedural + einige gecuttete PNGs + ein paar 3D-Modelle unter `Resources/Buildings`.
- **NOCH NICHT gebaut (= die V1-Arbeit):** Avatar-Walkaround + Third-Person-Controller, NPC-Interaktion,
  Avatar-Creator, der **Generator** (Schicht 1+2), die **PvE-Kampagne/Fraktionen**, die lebende Kolonie.

---

## 6. Startpunkt nach dem Reset (Reihenfolge)
1. `git clone …/GustavosGame.git` (+ Tools aus §1 installieren).
2. Server hoch (§2), Client öffnen (§3) → prüfen, dass alles wie vorher läuft.
3. **`APOCALYPTIC_RISING_V1.md` lesen** — v. a. §15 (Design-Upgrades), §16 (Optik-Bibel), §17 (Generator),
   §18 (4-Spuren-Plan).
4. Loslegen mit **§18**: entweder **A1** (Generator: Kit + Normalisierungs-Pipeline) oder **B1**
   (Avatar + Third-Person-Controller). Empfehlung: A1 zuerst, weil alles Weitere Assets braucht.

---

## 7. Kritische Mini-Fakten (nicht vergessen)
- Server-Key **`defaultkey`**, Host **127.0.0.1:7350**, Device-Auth (`apoc_device_id`).
- **Nie** `restart nakama` während des Spielens.
- Unity **exakt 6000.5.0f1**, URP-Projekt, Hauptszene `hj.unity`.
- Laufwerksbuchstabe egal — nichts hardcoden, alles relativ / über 127.0.0.1.
- **Kein Echtgeld** im Spiel (alles über verdiente Event-Tokens).
- Spielsprache/UI: **Deutsch**.
- Nach Änderungen an `config.ts`/`state.ts`/`rpcs.ts`: `npm run build` → `docker compose restart nakama`.
- **Regelmäßig committen + pushen** — das ist die einzige echte Reset-Versicherung.
