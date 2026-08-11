# Apocalypse Rising — Systems Deep-Design

> Tiefe System-/Balance-Spezifikation. Konsolidiert die beste MMO-Strategy-Mathematik (aus externer Analyse)
> + gute Ideen (aus dem VSCode-Prototyp), **gemünzt auf unsere Architektur**: Nakama-Server (autoritativ,
> deterministisch, TypeScript-Module) + Unity-3D-Client. Ergänzt BASE_GAME_PLAN um die System-Tiefe.

**Umsetzung überall gleich:** Systeme laufen **server-autoritativ als Nakama-Module**; der Client sendet nur Aktionen,
zeigt Ergebnisse. Zahlen-Konstanten werden über das **Balancing-Sheet** (§7) getunt, nicht hart im Code fixiert.

---

## 0. Design-Gesetze (verbindlich)

- **Kopplung:** Jede Aktion beeinflusst ≥ 2 von **Ökonomie · Kampf · Progression** (Meta-Regel).
- **Stabilität:** `lim(t→∞) Economy(t)` bleibt beschränkt (keine Inflation).
- **Anti-Snowball:** `PowerGap ↑ → Efficiency ↓` (Starke gewinnen langsamer gegen Schwache).
- **Risiko = Belohnung:** `Reward ∝ Risk × Exposure`.
- **Server entscheidet alles**, Client wird nie vertraut (Anti-Cheat).

**Core Loop:** `Sammeln → Bauen → Forschen → Ausbilden → Erweitern → Kämpfen → Beute → Verstärken → Wiederholen`
`ΔProgress = Produktion + Kampfgewinn − Kosten − Verluste − Zeitverfall`

---

## 1. Ökonomie-System (zentral) — Stabilität & Anti-Inflation

**Formeln (Base-Werte + k werden im Sheet getunt):**
```
Produktion:  P(L) = Base × 1.18^(L-1)        (exponentiell, belohnt Ausbau)
Kosten:      C(L) = Base × 1.28^L × (1 + 0.02·L²)   (übersteigt Produktion = Senke)
Bauzeit:     T(L) = Base × 1.35^(L-1)
```
> Migration: unser aktuelles `GameConfig` nutzt lineare Produktion + Cost 1.45 → auf dieses Modell umstellen
> (weichere Kurve, wissenschaftlich tunbar).

**Anti-Inflation (Soft-Cap):** `Effektiv = Roh / (1 + k × Gesamtproduktion)` → diminishing returns bei Massenausbau.
**Lager:** Hard-Cap; Überschuss = Verlust; Produktion stoppt am Cap; Lager schützt vor Plünderung bis Cap.
**Senken (Sinks):** Bau/Upgrade, Ausbildung, Forschung, Heilung, Beschleuniger — halten die Wirtschaft beschränkt.

---

## 2. Deterministische Kampf-Engine (ersetzt unseren Ein-Schlag-Kampf)

**Prinzip:** *gleicher Input → gleiches Ergebnis*. Seeded RNG pro Kampf (`seed = battleId`) → **replaybar** (Kampfberichte!).
Server simuliert vollständig; Client schickt nur die Truppen-Zusammenstellung.

**Tick-Loop:** 1 Tick = 1 s, **max 300 Ticks**. Ende: eine Seite tot ODER 300 Ticks.
**Einheit:** `{ hp, attack, defense, speed, type, critChance }`.
**Schaden/Tick:** `D = Attack × (100 / (100 + Defense))`, **× Konter-Bonus** (Infanterie>Schützen>Fahrzeuge>Infanterie, ×1.5).
**Krit:** `if rand < critChance → D × 2`.
**Zielwahl (Score):** `Score = TypeWeight + 1/HP + Distanz + Rausch(seed)` → Priorität: Konter-Typ, dann schwächstes Ziel.
**Zwei-Phasen-Check (LEWZ):** eigener Angriff vs. gegn. Verteidigung **und** umgekehrt — Armee braucht Angriff/Verteidigung-Balance.
**Outputs:** Sieg/Niederlage, Verluste je Klasse (tot/verwundet), Beute, Power-Delta, Kampf-Log (aus Seed reproduzierbar).

---

## 3. Grid & Terrain (Basis + Weltkarte)

**Basis-Grid:** unser 3D-Zellraster (feste 1×1-Zellen, aktuell 30×90). Jede Zelle:
```
Tile { x, y; terrain; buildable; occupied; building? }
```
**Terrain-Typen (Buffs):** Gras (neutral) · Wald (+Ressourcen) · Berg (+Verteidigung) · Straße (+Marschtempo) ·
Wasser (blockiert) · Ruinen (Event-Zonen). Basis meist Gras; Spezialkacheln geben strategische Platzierung.
**Platzierung:** Footprint muss **vollständig auf freie, baubare Zellen** passen (kachel-exakt, §BASE_GAME_PLAN).
**Weltkarte (später):** großes Node-Raster (Besitzer/Ressourcen/PvP-Status/Kontrolle), Rohstofffelder & Monster-Kacheln.

---

## 4. Gebäude: 3-Schichten-Architektur

- **Definition (statisch):** Kosten, Skalierung, Funktion, **Footprint** → unser `BuildingDef`/`GameConfig`.
- **Instanz (runtime):** Level, Position (Zelle), Timer, Buffs → unser `Building` (server-persistiert via Nakama-Storage).
- **Visual (Client):** 3D-Modell, Animation, VFX, UI — rein Client, keine Logik.

---

## 5. Power-Index (Matchmaking & Progression)

`Power = Σ Gebäude + Σ Truppen + Σ Tech + Σ Helden`
`AnzeigePower = log10(RawPower) × scale` (verhindert absurde Zahlen). Basis für Ranglisten & faires Matchmaking.

---

## 6. NPC-Füll-Basen (Kaltstart-Lösung — **deine Idee**)

Neue States/Shards sind sonst leer & tot. **Simulierte Basen (Bots)**, deren Stärke mit **Server-Uptime** skaliert:
frühe, faire Angriffsziele + belebte Welt. Server-seitig, klar als NPC markiert; werden nach und nach von echten
Spielern verdrängt. Ebenso **Elite-Zombies** als Event-PvE-Content.

---

## 7. Balancing-Simulation (Sheet-Modell) — wissenschaftliches Tuning

Tabellen-Struktur pro Gebäude/Einheit:
```
Level | Produktion P(L) | Kosten C(L) | Zeit T(L) | Effizienz | NetGain
```
**Kern-Kennzahlen:**
- `EconHealth = Gesamtproduktion / Gesamt-Kostenwachstum` → Ziel: **Früh 1.5–2.5 · Mitte 1.2–1.8 · Spät 0.9–1.3**.
- `Snowball = PowerGap × ResourceGain × WinRate` → muss beschränkt bleiben (Anti-Snowball greift).
Alle Base-Konstanten & k werden hier getunt (nicht im Code) → **datengetriebenes Balancing** (JSON/Remote-Config).

---

## 8. Weitere Systeme (kurz, bauen auf Vorhandenem auf)

- **Forschung:** Graph-Tech-Tree, `Effekt = Base × (1 + Σ Boni)`, an Einheiten-/Wirtschafts-Level gekoppelt.
- **Truppen:** Queue + begrenzte Slots, `T = Base × (1 + Tier × 0.25)`; „vorhanden" vs. „in Ausbildung" getrennt.
- **Helden/Offiziere:** `HeroPower = log(Level) × Modifikatoren`; Zuweisung je Truppentyp (LEWZ-Offiziere).
- **Allianz:** Buff-Stacking, Territorienkontrolle, Hilfe `Zeitreduktion = min(50%, 1% pro Hilfe)`.
- **PvP (Wirtschafts-Motor):** `Loot = min(Lager × 0.2, Kapazität × 0.5)`; Schilde (Schutzfenster); Anti-Snowball-Skalierung.
- **Marsch:** `Zeit = Distanz / Tempo × Modifikatoren` (Terrain/Forschung/Buffs).
- **Events:** State-Machine `Event = Trigger + Regeln + Timeline + Rewards`; täglich/wöchentlich/saisonal/Global-Wars.
- **Save/Sync:** PlayerState (häufig, Delta-Sync via Nakama) · WorldState (nur Server) · EventState (zeitbasiert).

---

## 9. Mapping auf unsere Architektur (Nakama + Unity-3D)

| System | Umsetzung |
|--------|-----------|
| Ökonomie, Kampf, Grid, Tech, Truppen, Helden, PvP, Marsch, Events | **Nakama-TypeScript-Server-Module** (autoritativ, deterministisch) |
| Accounts, Echtzeit, Chat, Gruppen(=Allianz), Ranglisten, Matchmaking, Storage | **Nakama-Built-ins** |
| Balancing-Konstanten | **JSON/Remote-Config** (Sheet-getunt) |
| Visual/UI/VFX/Kamera/Atmosphäre/Audio | **Unity-3D-Client** (Muster teils aus VSCode-Prototyp) |
| Kaltstart | **NPC-Füll-Basen** (uptime-skaliert) |

---

**Damit ist der Plan nicht nur strukturell, sondern system-tief komplett:** Ökonomie-Stabilität, deterministischer Kampf,
Terrain, 3-Schichten-Gebäude, Power-Index, NPC-Kaltstart, Balancing-Sheet — alles server-autoritativ auf Nakama, mit 3D-Client.
