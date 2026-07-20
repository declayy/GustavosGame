# Apocalypse Rising — Masterplan

> Zombie-Endzeit 4X-Strategie-MMO fürs Handy. Free-to-play **ohne Echtgeld** (alles über Event-Tokens).
> Vorbild-Niveau: *Last Empire War Z* / *Age of Z* / *Last Fortress*.
> **Qualitätslatte: Store-fertig. Kein Baustein gilt als fertig, bis er die Abnahme besteht.**

---

## 1. Arbeitsprinzipien (WIE wir arbeiten)

**Reihenfolge pro Baustein — immer gleich:**
1. **Design** — kurzer Spezifikations-Punkt: was genau, welche Werte, welche Assets.
2. **Assets** — Bilder/Texturen/Icons in **höchster Qualität** zuerst erzeugen (Stil-Guide, Abschnitt 4).
3. **Funktion** — Backend + Client-Code darauf aufbauen.
4. **Politur** — Feinschliff Optik, Animation, Feedback.
5. **Quality-Gate (Abnahme)** — erfüllt es die Definition of Done? Erst dann weiter.

**Definition of Done (für jeden Baustein):**
- Funktioniert server-autoritativ, im Client sichtbar/bedienbar.
- Assets im Zielstil, scharf, einheitlich.
- Kein Platzhalter mehr sichtbar.
- Vom Nutzer per Screenshot/Test abgenommen.

**Rollen:**
- **Ich:** Backend, gesamter Code, Asset-Generierung/Specs, Tests des Servers, Anleitung für Unity-Schritte.
- **Du:** Unity-Editor-Schritte (die ich hier nicht ausführen kann), Asset-Freigabe, visuelle Tests (Screenshots).

**Regel:** Nie mehrere Phasen mischen. Immer eine Sache sauber zu Ende, dann Abnahme, dann die nächste.

---

> **Beschlossene Architektur (Details: TECH_ANALYSIS.md):** 3D-Basis · Echtzeit-MMO (WebSockets/Sharding/In-Memory) · volle Profi-Toolchain.

- **Client:** Unity 6, **echtes 3D** mit **orthografischer Iso-Kamera** (Low-Poly-CC0-Modelle). **URP** (Licht/Schatten/Tag-Nacht/FX), **Cinemachine** (Pan/Zoom), **Addressables** (Mobile-Assets), **DOTween**, **Input System**. HUD als **uGUI-Canvas**. Aufbau code-getrieben + minimale, angeleitete Editor-Schritte.
- **Server: Nakama** (Open-Source-Game-Backend, gratis, Docker + PostgreSQL) — liefert **Accounts (Device/Google/Apple), Echtzeit (WebSocket), Speicher, Ranglisten, Chat, Gruppen (=Allianzen), Matchmaking, Notifications, Skalierung** fertig. **Spiellogik als TypeScript-Server-Module** (Formeln aus dem bisherigen .NET-Backend portiert). Das alte .NET-Backend dient als Referenz. Braucht: Docker Desktop + Node.js.
- **Drei Ebenen** wie im Vorbild: **In-Base** → **State-Map** → **World-Map**, umschaltbar.
- **Qualität/Prozess:** Git LFS, datengetriebenes Balancing, automatisierte Tests, CI.

---

## 3. Asset-Pipeline & Stil-Guide (die „höchste Qualität")

**Stil-Guide (verbindlich für ALLE Assets):**
- Perspektive: **Isometrisch 2:1** (Standard-Iso), einheitlicher Lichteinfall oben-links.
- Thema: **zerstörte Endzeit-Stadt** — Beton, Rost, Trümmer, verwittert, gedeckte Farben.
- Palette: dunkle Grautöne + Ölgrün + Rost-Orange + Warnrot-Akzente.
- Auflösung: Gebäude 512², Icons 128², Kacheln 256×128, UI-Rahmen 9-slice.
- Format: PNG mit Alpha. Namenskonvention: `Kategorie_Name_Stufe.png`.

**Asset-Kategorien:**
| Kategorie | Beispiele |
|-----------|-----------|
| Terrain/Umgebung | Basis-Terrasse, **zerstörte Stadt** drumherum, Straßen, Trümmer |
| Gebäude | je Typ, idealerweise 3 Ausbaustufen-Varianten (klein/mittel/groß) |
| HUD/UI | Rahmen, Panels, Buttons, Rohstoff-Icons, Währungs-Icons |
| Truppen | Krieger, Schützen, Fahrzeuge, Zombies (Icon + Einheit) |
| Offiziere | Portraits (Karten-Look, Seltenheitsrahmen) |
| Items | Beschleuniger, Truhen, Pakete, Boosts (Icons) |
| Map-Kacheln | Rohstofffelder, Monster-/Zombie-Kacheln, fremde Basen, Highways |
| Effekte | Bau-fertig, Kampf, Rauch, Auswahl-Marker |

**Produktionsweg (Qualitäts-Entscheidung — in Abschnitt „Offene Entscheidungen"):**
Kandidaten: (A) externes KI-Bild-Tool nach meinen Prompts, (B) kuratierte Asset-Packs, (C) prozedural/Vektor von mir. Für höchste Qualität wahrscheinlich A oder B, ich verdrahte alles.

**Asset-Quality-Gate:** einheitlicher Stil, scharf bei Zielauflösung, sauberer Alpha-Rand, passt neben die Nachbar-Assets.

---

## 4. Phasenplan (die REIHENFOLGE)

> Jede Phase: **Assets → Funktionen → Abnahme.** Status: ⬜ offen · 🟨 teilweise · ✅ fertig.

### Phase 0 — Fundament-Umbau Client (🟨)
Ziel: solide technische Basis für alles Weitere.
- **Assets:** — (technisch)
- **Funktionen:** Umstieg IMGUI → Unity-2D (Weltkamera Pan/Zoom, SpriteRenderer-System, uGUI-HUD-Gerüst); API-Client & DTOs übernehmen (stehen schon).
- **Abnahme:** Basis lädt in echter 2D-Szene, flüssiges Pan/Zoom, HUD als Canvas.

### Phase 1 — In-Base-Ansicht perfekt (🟨)
Ziel: die Heimat-Basis in Store-Qualität.
- **Assets:** Terrain-Terrasse + **zerstörte-Stadt-Umgebung**, alle 11 Gebäude (mehrstufig), HUD-Rahmen/Icons, Mauer-Trennung, Bau-/Timer-Effekte.
- **Funktionen:** Zwei-Zonen-Layout (Funktion links / Ressourcen rechts, mehrfach) ✅ logisch da; Gebäude antippen → schönes Panel; Bau/Upgrade/Beschleunigen; Timer-Balken; alle Seiten-Menüs (Event, Basar, Forschung, Helden, Items, Quests, Allianz) in UI-Qualität.
- **Abnahme:** sieht aus wie ein echtes Spiel; alle Aktionen funktionieren & fühlen sich gut an.

### Phase 2 — Wirtschaft & Militär komplett (🟨)
- **Assets:** 4. Truppentyp **Zombie** (Icon/Einheit), Offiziers-Portraits, Forschungs-Icons.
- **Funktionen:** 4. Truppentyp; **Zwei-Phasen-Kampf** (Angriff vs. Verteidigung, nicht nur HP); Forschungs-Spezialisierung (Feld/Belagerung/Stadt); **Offiziers-System** (Zuweisung je Truppentyp, Boni, Camping an Gebäuden).
- **Abnahme:** Kämpfe taktisch korrekt; Offiziere spürbar; Forschung tief.

### Phase 3 — State-Map (⬜)
- **Assets:** Karten-Terrain, Rohstofffeld-Kacheln, Zombie-/Monster-Kacheln, fremde Basen, Highways, Marker.
- **Funktionen:** scrollbare Karte (Koordinaten), Basis + Nachbarn, Rohstoffe sammeln (Gather), Zombies jagen, **Märsche** mit Zeit/Beschleunigung, Radar.
- **Abnahme:** man verlässt die Basis, sammelt/jagt auf der Karte, Truppen marschieren sichtbar.

### Phase 4 — PvP & Allianz-Tiefe (🟨)
- **Assets:** Rally-/Reinforcement-Icons, Schild-Effekt, Allianz-Banner.
- **Funktionen:** Spielerangriffe über die Karte, Plünderung ✅-Logik, **Schilde**, **Rallies** (koordinierte Angriffe), Reinforcement, Allianz-Forschung/Hilfe.
- **Abnahme:** echtes PvP + Allianz-Zusammenspiel.

### Phase 5 — World-Map / States (⬜)
- **Assets:** Welt-/State-Kacheln.
- **Funktionen:** Shard-Struktur (States), Übersicht, Teleport per Koordinaten.
- **Abnahme:** State-Wechsel & Makro-Übersicht.

### Phase 6 — Live-Ops, Verteidigung, Balancing (🟨)
- **Assets:** Türme, Combat-Reserve, Event-Center-UI.
- **Funktionen:** Türme/Radar (ab HQ7), Combat Reserve (HQ24), Event-Center-Dashboard, saisonale Events, Gesamt-Balancing.
- **Abnahme:** langfristige Motivation & faire Progression.

### Phase 7 — Politur, Audio, Härtung, Launch (⬜)
- **Assets:** Sound/Musik, App-Icon, Store-Grafiken.
- **Funktionen:** Performance, Rate-Limiting, pro-Spieler-Locks, HTTPS-Deploy, Token-Persistenz, Android/iOS-Build, Store-Einreichung.
- **Abnahme:** im Store, läuft auf dem Handy, stabil.

---

## 5. Bestandsaufnahme (Stand heute)

- **Backend ✅ stark:** Auth, Wirtschaft (5 Rohstoffe, Gebäude, HQ-Gate, **Mehrfach-Ressourcengebäude + Limits**), Militär (3 Truppen, Heilung), Forschung (14), Helden (4), VIP, Items/Truhen, Buffs, PvE, PvP (Plünderung/Schilde), Allianz, Chat, Events (Basar/Login/Quests/Wochenziel), Leaderboard. Getestet.
- **Client 🟨 Prototyp:** IMGUI-basiert, funktioniert (Login, Basis, alle Panels, Drag-Pan, Zwei-Zonen). Optik = Übergangs-Qualität → wird in Phase 0/1 auf Zielqualität gehoben.
- **Assets 🟨:** prozedurale Iso-Sprites + Gras-Terrasse als Platzhalter → werden durch Top-Qualität ersetzt.

---

## 6. Beschlossene Entscheidungen

- **Asset-Strategie: CC0 (Public Domain) + eigene prozedurale Originale.** Beides gratis in der Produktion UND kommerziell verkaufbar (Nutzer hat kein Budget, Spiel muss verkaufbar bleiben).
  - Hauptquelle: **Kenney.nl** — alle Assets CC0, gratis, kommerziell nutzbar, keine Namensnennung nötig. Relevante Packs: *UI Pack*, *Isometric Tiles Buildings*, *Isometric City*, *City Kit (Industrial)*.
  - Ergänzung: von mir per Code erzeugte Assets (Rost/Trümmer/Endzeit-Overlays, fehlende Teile) — Originalwerke, gehören dem Nutzer.
  - Verboten: bezahlte Packs (kein Budget) und „gratis"-KI-Tiers ohne klare kommerzielle Rechte.
- **Client-Umbau: JA** — IMGUI-Prototyp → code-getriebenes Unity-2D (Weltkamera Pan/Zoom, SpriteRenderer, uGUI-HUD).
- **Umgebung:** zerstörte Stadt (mit Kenney Industrial/City + eigenen Grime-Overlays).
- **Layout:** Gebäude größer, zwei Zonen klarer, sichtbare Mauer-Trennung.

**Stil-Hinweis:** Kenney-Look ist sauber-stilisiert (nicht foto-gritty). Wir gehen bewusst diesen hochwertigen, einheitlichen Stil + eigene Endzeit-Akzente — sieht professionell aus und ist zu 100% frei/verkaufbar.

---

## 7. Nächster Schritt

Nach Freigabe dieses Plans + Klärung der Asset-Produktion → **Phase 0** (Fundament-Umbau), Schritt für Schritt, mit Abnahme.
