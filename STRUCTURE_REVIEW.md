# Apocalypse Rising — Struktur-Review (2. Tiefenpass)

> Kritischer Blick auf die Gesamtstruktur: Was übersehen wir? Was geht einfacher/besser?

---

## 🔧 A. Workflow-Durchbruch: Ich kann Unity selbst prüfen (kein Blind-Coden mehr)

**Fund:** Unitys `Editor.log` liegt lesbar unter `%LOCALAPPDATA%/Unity/Editor/Editor.log`; Unity 6000.5.0f1 ist
installiert (`C:\Program Files\Unity\Hub\Editor\6000.5.0f1\Editor\Unity.exe`).
**Bedeutung:**
- Ich lese **Compile-Fehler direkt aus dem Log**, statt dass du sie mir meldest.
- Ich kann Unity im **Batch-Modus** kompilieren/testen (`-batchmode -quit -logFile`), wenn der Editor zu ist.
- Mit **Unity Test Framework** kann ich Client-Logik automatisiert prüfen.
→ **Massiv weniger blindes Hin-und-Her.** Adoptieren: sofort.

---

## 🏗️ B. Größte Vereinfachung: fertiges Game-Backend (Nakama) statt alles selbst bauen

**Problem:** Wir wollten MMO-Infrastruktur (WebSockets, Real-Time-Sync, Ranglisten, Chat, Allianzen, Accounts,
Sharding, Skalierung) **von Hand** bauen — riesig, fehleranfällig, monatelang.

**Bessere Lösung: [Nakama](https://heroiclabs.com/nakama/)** (Open Source, gratis, selbst-hostbar via Docker):
liefert fertig — **Accounts (inkl. Device-/Google-/Apple-Login), Echtzeit (WebSocket), Speicher, Ranglisten,
Chat, Gruppen (=Allianzen), Matchmaking, Notifications, Skalierung.** Unity-Client-SDK vorhanden.
Spiellogik schreibt man als **Server-Module (TypeScript/Go/Lua)**.

**Trade-off / Entscheidung:**
- **Pro:** Wir bauen die schwersten MMO-Teile NICHT selbst → Monate gespart, weniger Bugs, sofort skalierbar/social.
  TS-Module kann ich hier **lokal testen** (Node/Docker) — anders als Unity.
- **Contra:** Unser bestehendes **.NET-Backend** (Wirtschaft/Militär/Forschung/Helden/VIP/Items/PvE/PvP/Allianz/Events,
  getestet) müsste als TS-Module **neu geschrieben** werden (die Formeln/Balance portieren sich aber recht direkt).
  Neuer Stack (Docker/Postgres), etwas Lernkurve.
- **Timing:** Jetzt ist der ideale Moment — bevor wir die ganze MMO-Infra selbst bauen.

→ **Empfehlung: auf Nakama wechseln.** (Deine Entscheidung — siehe unten.)

---

## 🎨 C. Assets: mit fertigen Kenney-CC0-3D-Kits starten (nicht sofort Meshy/Blender)

Kenney hat **fertige, einheitliche CC0-3D-Kits** (City/Buildings/Towers) — sofort nutzbar, gratis, konsistent.
→ Damit **sofort** eine hochwertige 3D-Basis, später eigene Meshy/Blender-Modelle für Einzigartigkeit.
Spart die komplette Render-Pipeline am Anfang.

---

## 🌍 D. Übersehen: diese Dinge früh einplanen (sonst teuer nachzurüsten)

- **Lokalisierung von Anfang an** — MMO ist international. Aktuell alles hart auf Deutsch. → String-Tabellen
  (Unity Localization), keine Texte im Code. Sonst später riesiger Umbau.
- **Account-System** — Device-Login + optional Google/Apple statt Name+Passwort (Mobile-Standard; Nakama liefert das).
- **Config zentral & datengetrieben** — alle Balance/Defs in **einer JSON-Datei** (Client+Server lesen dieselbe),
  live tunebar ohne Update. Keine Werte-Duplikate mehr.
- **Anti-Cheat/Live-Ops** — server-autoritativ (haben wir) + Rate-Limiting + Remote-Config für Events ohne Redeploy.
- **CI:** **GameCI** (gratis Unity-GitHub-Actions) + Tests → keine kaputten Builds.
- **Git LFS + Unity-.gitignore** — jetzt einrichten, bevor Assets/Modelle sich stapeln.

---

## 🎯 E. Wichtigste Disziplin: erst ein FUN Vertical Slice, dann Breite

Größtes Risiko: „unendliches Fundament" ohne spielbaren Kern. Gegenmittel: ein klarer **MVP-Meilenstein** —
*„Einloggen → schöne 3D-Basis → bauen/ausbauen → Ressourcen → Truppen → Zombiewelle schlagen — alles hübsch & flüssig"* —
und **relentless** darauf zu, bevor wir verbreitern. MMO-**geformt** bauen, aber Redis/Postgres/Sharding erst,
wenn der Kern steht und Spaß macht.

---

## 🏆 F. „LEWZ übertreffen" — explizite Design-Säulen

Aus den LEWZ-Schwächen (Nutzer-Recherche) unsere Vorteile festschreiben:
- **Zeitzonen-faire Events** (unser Tageszyklus — haben wir) statt US-Nacht-Events.
- **Kein Pay-to-Win** (F2P nur über Events — haben wir) → fairer, breiterer Reiz.
- **Moderne 3D-Optik** (Licht/Tag-Nacht) statt alter 2D-Sprites.
- **Besseres Onboarding, weniger Grind, flüssiges Echtzeit, saubere UX.**

---

## Entscheidungen ✅

1. **Backend: Nakama** — BESCHLOSSEN. Braucht Docker Desktop + Node.js (noch zu installieren). .NET-Backend = Referenz; Logik als TS-Module neu.
2. Rest (Unity-Log-Workflow, Kenney-3D-Start, Lokalisierung, zentrale Config, CI, Git LFS, MVP-Disziplin) = **übernommen**.

Sources: [Nakama (Heroic Labs)](https://heroiclabs.com/nakama/) · [Nakama GitHub](https://github.com/heroiclabs/nakama) · [Nakama Unity SDK](https://github.com/heroiclabs/nakama-unity)
