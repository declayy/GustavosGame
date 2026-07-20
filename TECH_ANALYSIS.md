# Apocalypse Rising — Tiefen-Analyse & Verbesserungen

> Ehrliche Analyse **von allem**: Rendering, Engine, Backend, Datenformate, Code-Art, Assets, Tools, Skalierung.
> Ziel: LEWZ **step by step deutlich übertreffen** — optisch *und* technisch. Alles kostenlos + kommerziell nutzbar.

---

## 1. RENDERING — die wichtigste Weiche: **3D statt 2D-Sprites**

**Analyse:** LEWZ ist 2D vorgerenderte Sprites — jede Ausbaustufe = eigenes Bild, keine dynamische Beleuchtung,
starre Kamera. **Die große Mehrheit isometrischer Spiele wird in 3D gebaut** (Low-Poly-Modelle + orthografische
Kamera im Iso-Winkel). Vorteile, mit denen wir LEWZ **direkt übertreffen**:
- **Dynamische Beleuchtung, Schatten, Tag/Nacht, Wetter** in Echtzeit.
- **Zoom & optional Kamera-Drehung** ohne Neu-Rendern.
- **Kachel-exaktes Platzieren** trivial (Modell auf Grid-Zelle) — löst unser Größen-Problem endgültig.
- **Asset-Wiederverwendung** & schnellere Entwicklung; oft **bessere Mobile-Performance** als große Sprite-Sheets.
- Ausbaustufen = **ein Modell mit Varianten/Anbauten** statt N Bilder.

**Empfehlung:** Basis als **echte 3D-Szene** mit orthografischer Kamera (Iso-Winkel). Low-Poly **CC0-3D-Modelle**
(Kenney 3D City/Tower-Kits, Meshy CC0). Unity rendert nativ.
**Trade-off:** Ich kann den Unity-Editor hier nicht bedienen → 3D-Setup läuft **code-getrieben** (meine Skripte laden
Modelle & bauen Kamera/Licht) + wenige Editor-Schritte deinerseits. Aufwand lohnt sich massiv.
*(Fallback, falls 2D: Unity **Isometric Tilemap** nutzen — echtes Kachelsystem, exakte Platzierung. Aber 3D ist der Weg zum „LEWZ übertreffen".)*

---

## 2. GRID / KACHELN — Unity-Standardsysteme statt Handarbeit

- **3D:** Grid-Ebene mit Kachel-Koordinaten; Gebäude snappen auf Zellen. Tiefensortierung durch echte 3D-Position.
- **2D-Fallback:** Unity **Grid + Isometric Tilemap** (eingebaute Iso-Koordinaten, Snapping) statt hand-gezeichnetem Boden.
  Tiefensortierung über **Transparency Sort Axis (0,1,0)** statt manuellem sortingOrder.
- Ergebnis: **feste Werte, exakte Kachel-Treffer** — das aktuelle manuelle Skalieren entfällt komplett.

---

## 3. ASSET-PIPELINE — wie wir Kunst erstellen (frei + einheitlich)

**Tools (alle kostenlos):**
- **Blender** — 3D-Modelle bauen/anpassen/rendern, Iso-Kamera fix (X 35.264°, Y 45°). Der Profi-Standard, gratis.
- **Meshy** — KI-3D-Modelle (CC0), Basis für Gebäude, in Blender verfeinern → Konsistenz.
- **Kenney** — CC0 3D-Kits (City/Industrial/Towers) + 2D UI-Pack.
- **Krita/GIMP** — Texturen/Overlays (Rost, Trümmer). **Tiled** — Kartenlayouts (Außen-Ansicht).

**Norm (verbindlich):** einheitlicher Iso-Winkel, gleiche Lichtsetzung, feste Kachel-/Footprint-Maße.
Bei 3D: Modelle auf **1×1-Kachel-Grundeinheit** normiert, Footprints = ganzzahlige Vielfache.
Bei 2D: Blender-Batch-Render → Sprites in exakter `(w+h)·64 px`-Norm, **Sprite-Atlas** für wenige Draw-Calls (Mobile).

---

## 4. BACKEND — vom Prototyp zur MMO-Architektur

**Kritik am Ist-Stand:** globales Lock (serialisiert ALLE Requests), SQLite (Single-Writer), JSON-Blob (nicht
quer-abfragbar), **REST-Polling** (kein Echtzeit). Gut für Prototyp, **skaliert nicht** für ein MMO.

**Verbesserungen:**
- **In-Memory-State** (autoritativ pro Spieler/Entität) + **Write-Behind-Persistenz** → DB ist nicht mehr der Flaschenhals.
- **Pro-Entität-Serialisierung** (Actor/Queue je Spieler) statt globalem Lock → hoher Durchsatz, „lockless".
- **Shard-/State-Architektur** — jeder **State = isolierte Welt** mit begrenzter Spielerzahl (wie LEWZ). Von Anfang an
  einplanen → horizontale Skalierung durch weitere States, nie eine Riesen-DB.
- **Echtzeit: WebSockets** für Push (Chat, Angriffs-Alarme, Marsch-Ankünfte, Rallies, Timer). REST für Aktionen.
- **Effizientes Protokoll: MessagePack/Protobuf** statt JSON → kleinere Pakete, weniger Mobilfunk/Akku.
- **Datenhaltung hybrid:** Spieler-Aggregat als Dokument (schnelles Laden/Speichern) + **indizierte Tabellen** für
  Karte/Allianzen/Märsche/Chat + **Redis** für Echtzeit-Ranglisten (Sorted Sets), Cache, Pub/Sub.
  Dev: SQLite; Skalierung: PostgreSQL. **Deterministische Simulation** für Kampf/Marsch (Anti-Cheat).

---

## 5. DATEN & PERSISTENZ

- Spieler-Basis als Dokument/Blob (schnelles Aggregat) **behalten**; für Abfragen indizierte Spalten/Tabellen (power, alliance, coords) erweitern.
- **Balancing datengetrieben:** `GameConfig` aus C# in **JSON/Remote-Config** auslagern → Live-Ops-Tuning ohne Recompile/Update.
- Optional **Dapper** für sauberere Datenzugriffe.

---

## 6. CODE-ARCHITEKTUR

- **Shared-Code entdoppeln:** Client hat DTOs dupliziert → **eine Quelle** (Shared-Lib netstandard2.1 mit Polyfills
  ODER Source-Sharing) → keine Drift, weniger Fehler.
- **Command-Pattern** für Aktionen (prüfen→anwenden→speichern) = testbar & konsistent.
- **Automatisierte Tests** (xUnit) für Spiellogik statt nur curl → Qualität & keine Regressionen.
- **Datengetriebene Defs** (Gebäude/Truppen/Forschung) als ScriptableObject (Client) / JSON (Server).
- **CI (GitHub Actions):** Build + Tests bei jedem Push.

---

## 7. UNITY-CLIENT — konkrete Verbesserungen

- **URP (Universal Render Pipeline)** mit 2D/3D-Renderer → Lichter/Schatten/Glow/Post-Processing → Tag/Nacht, Wetter.
- **Addressables statt Resources-Ordner** → Assets on-demand laden, **Mobile-Speicher** im Griff (Resources lädt alles in den Build).
- **Cinemachine** → professionelles Pan/Zoom/Follow (gratis).
- **DOTween** → weiche Animationen/Tweens (Bau, UI, Truppen) — gratis.
- **Object-Pooling** für Truppen/Effekte/Märsche (Performance).
- **Input System (neu)** statt altem Input Manager → robuste Touch-Gesten (Pinch/Drag) für Mobile.
- **UI: uGUI** jetzt (stabil, laufzeitreif) für das HUD; UI Toolkit später für Editor-Tools.

---

## 8. TOOLS, WORKFLOW & HOSTING

- **Git + Git LFS** für Binärassets (große PNGs/Modelle) + saubere Unity-`.gitignore` — Pflicht für ein asset-lastiges Projekt.
- **Blender / Meshy / Kenney / Krita / Tiled** (alle gratis) für Assets & Karten.
- **Hosting:** Start auf Gratis-Cloud (z. B. Oracle Cloud „Always Free"), später skalierbar; HTTPS, Rate-Limiting.
- **Telemetrie/Analytics** (Gratis-Tier) für Live-Ops-Entscheidungen.

---

## 9. PRIORISIERTE VERBESSERUNGS- ROADMAP

| Prio | Maßnahme |
|------|----------|
| **P0 (Fundament, jetzt)** | Entscheidung **3D vs 2D**; Unity Grid/Tilemap bzw. 3D-Grid; **URP**; **Cinemachine**; **Addressables**; **Git LFS**; Shared-Code entdoppeln |
| **P1** | **WebSockets + MessagePack**; In-Memory-State + Pro-Spieler-Locks; DOTween/Pooling; Input System |
| **P2** | **Shard/State-Architektur**; **Redis**-Ranglisten; PostgreSQL-Migrationspfad |
| **P3** | Automatisierte Tests + CI; datengetriebenes Balancing/Remote-Config; Analytics |

---

## 10. BESCHLOSSENE ARCHITEKTUR-ENTSCHEIDUNGEN ✅

1. **3D-Basis** — echte Low-Poly-3D-Modelle (CC0) + orthografische Iso-Kamera. Übertrifft LEWZ optisch.
2. **Echtzeit-MMO-Architektur von Anfang an** — WebSockets + MessagePack, Shard/State-System, In-Memory-State + Redis-Ranglisten.
3. **Volle Profi-Toolchain** — URP, Addressables, Cinemachine, DOTween, Input System, Git LFS, Blender/Meshy/Kenney; datengetriebenes Balancing, Tests, CI.

*Diese Entscheidungen sind verbindlich und prägen MASTERPLAN + BASE_GAME_PLAN.*

---

Sources: [2D/3D Iso optimieren (RetroStyle)](https://retrostylegames.com/blog/best-features-optimize-2d-3d-isometric-games/) · [Iso 2D oder 3D? (Unity Discussions)](https://discussions.unity.com/t/isometric-game-2d-or-3d/539448) · [MMO-Architektur: Lockless Queues](https://prdeving.wordpress.com/2025/01/02/mmo-architecture-optimizing-server-performance-with-lockless-queues/) · [MMO-Sharding & Fleet (Edgegap)](https://edgegap.com/blog/how-mmo-games-architecture-scales-with-a-smart-fleet-manager) · [WebSockets & REST (GameDev.net)](https://gamedev.net/forums/topic/672244-real-time-websockets-and-rest/)
