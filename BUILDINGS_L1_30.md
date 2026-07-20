# Apocalypse Rising — Gebäude-Konzept Level 1–30

> Vollständiges Konzept **pro Gebäude von Level 1 bis 30**: Spielfunktion, optische
> Aufwertung (alle 3 Level eine neue **Baustufe**), und der **Levelup-Effekt**.
> Grundsatz: Gebäude **starten schlicht** und werden bis Lv30 **spürbar krasser** –
> **außer den Ressourcengebäuden** (Farm/Sägewerk/Stahlwerk/Raffinerie), die bewusst
> funktional-nüchtern bleiben, damit die „wichtigen" Gebäude visuell dominieren (wie LEWZ).

---

## 1. Das Baustufen-System (10 Stufen über Lv1–30)

`Tier = (Level − 1) / 3` → **10 Baustufen** (Tier 0…9). Alle 3 Level eine neue Stufe.

| Tier | Level | Was optisch dazukommt (Nicht-Ressourcen) |
|------|-------|--------------------------------------------|
| 0 | 1–3 | **Grundmodell**, schlicht. Kein Beiwerk. |
| 1 | 4–6 | Sandsack-Stapel an 1 Ecke; erste Modell-Verdichtung |
| 2 | 7–9 | Sandsäcke an 2 Ecken + **Eck-Antenne**; **Modell-Wechsel A→B** |
| 3 | 10–12 | Sandsäcke 3 Ecken + **Flutlicht-Pfosten** (leuchtender Kopf) |
| 4 | 13–15 | Sandsäcke 4 Ecken, höhere Antenne |
| 5 | 16–18 | **Zweites Flutlicht** (Basis leuchtet nachts) |
| 6 | 19–21 | Antennenmast wächst; **Modell-Wechsel B→C** (Hochhaus/Anlage) |
| 7 | 22–24 | **Fraktionsfahne** am höchsten Mast |
| 8 | 25–27 | Verstärkte Deko, mehr Höhe/Masse |
| 9 | 28–30 | **Maximalausbau** — Wahrzeichen der Basis |

Umgesetzt in `Base3D.cs`:
- **Modell-Wechsel** über `ModelLadder` (3 Kenney-Modelle je Typ, Stufe A/B/C).
- **Prozedurale Deko** über `AddTierProps()` (Sandsäcke, Antenne, Flutlicht, Fahne) — wächst mit Tier.
- Ressourcengebäude sind in `IsResourceType()` ausgenommen.

## 2. Der Levelup-Effekt (jedes Gebäude, jedes Level)

Bei **jedem** Ausbau (`LevelUpFx`): ein **expandierender Licht-Ring** am Boden + **warmer Lichtblitz**
(Punktlicht, das über 0,7 s ausklingt). Zusätzlich:
- Bei **Baustufen-Wechsel** (alle 3 Level): Modell/Deko wird getauscht → sichtbarer „Umbau".
- Statuszeile meldet „… – neue Baustufe!" beim Stufensprung.

Geplante Ausbaustufen des Effekts (Backlog): Partikel-Funken, kurzer Kamera-Punch,
Sound-Cue je Gebäudetyp, schwebende „+1 / LEVEL UP"-Zahl.

## 3. Globale Skalierung (aus `config.ts`, exakt)

**Kosten** `C(L)=Basis·1.28^(L−1)·(1+0.02·L²)` — **Zeit** `T(L)=Basis·1.35^(L−1)` — **Produktion** `P(L)=Basis·1.18^(L−1)`

| Level | Kostenfaktor | Bauzeit (Basis 60 s) |
|-------|-------------|----------------------|
| 1  | ×1.0    | 1m00s |
| 3  | ×1.9    | 1m49s |
| 6  | ×5.9    | 4m29s |
| 9  | ×18.9   | 11m01s |
| 12 | ×58.6   | 27m08s |
| 15 | ×174    | 1h06m |
| 20 | ×980    | 4h59m |
| 25 | ×5051   | 22h22m |
| 30 | ×24426  | 100h21m |

Kurven-Design: früh schnell (Onboarding), spät Tage-Sinks (Endgame-Prestige, wie LEWZ).

---

## 4. Gebäude im Detail (Level 1–30)

Jedes Gebäude: **maxLevel 30**. Reihenfolge nach Wichtigkeit/Layout (links → rechts).

### 4.1 Kommandozentrale (Headquarters) — 4×4, das Herz
**Rolle:** Gatekeeper. Ihr Level **begrenzt** das Level aller anderen Gebäude und die Anzahl der Ressourcengebäude (`resourceLimit`).

| HQ-Level | Schaltet frei |
|----------|----------------|
| 1 | 1 Ressourcengebäude, Basis-Gebäude Lv1 |
| 2 | 2 Ressourcengebäude |
| 4 | 3 Ressourcengebäude, Botschaft-Boost |
| 6 | 4 Ressourcengebäude |
| 8 | 5 Ressourcengebäude |
| 10 | **6** (Maximum) Ressourcengebäude |
| 15 | Zweite Bauschlange (Backlog) |
| 20 | Elite-Forschungen (Backlog) |
| 25 | Allianz-Festungsrang (Backlog) |
| 30 | Endgame-Wahrzeichen |

**Optik L1–30:** Tier0 kleines Verwaltungsgebäude (`building-a`) → Tier2 mittlerer Block (`building-h`)
→ Tier6+ **Wolkenkratzer** (`building-skyscraper-c`) mit Antennenmast, 2 Flutlichtern und Fahne bei Lv22+.
Das HQ ist ab Lv19 das höchste Gebäude — sichtbares Machtsymbol der Festung.

### 4.2 Labor (ResearchLab) — 3×3
**Rolle:** Technologiebaum (Wirtschaft/Militär/Verteidigung). Level = Forschungstempo & max. Tech-Tier.
- **L1–5:** Basis-Wirtschaftstechs (Produktion +%, Bauzeit −%).
- **L6–14:** Militärtechs (Truppenangriff/-leben), Marschtempo.
- **L15–24:** Verteidigung (Mauer-HP, Turmschaden), Sammel-Boni.
- **L25–30:** Elite-Techs, Allianz-Forschung.
**Optik:** Tier0 flaches Laborgebäude → Kuppel/Antenne ab Tier2 → Hightech-Turm Tier6+; die **Forschungskuppel** (prozedural) sitzt oben, Flutlicht ab Lv10.

### 4.3 Kaserne (Barracks) — 3×3
**Rolle:** Truppen ausbilden. Level = **Ausbildungslimit pro Charge**, freigeschaltete Truppentypen, Ausbildungstempo.
- **L1:** Miliz (T1). **L5:** Schützen (T2). **L10:** Fahrzeuge (T3). **L15:** T4. **L20:** T5. **L25:** T6. **L30:** T7-Elite.
- Jeder 5er-Meilenstein = neue Truppenstufe (LEWZ-Prinzip „tier unlocks").
**Optik:** Tier0 Baracke mit Zaun → Sandsäcke/Antenne wachsen → Tier6+ befestigte Kaserne mit Wachtürmchen, Fahne bei Lv22+.

### 4.4 Lazarett (Hospital) — 3×3
**Rolle:** Verwundete Truppen heilen statt sterben (LEWZ-Kernmechanik). Level = **Lazarett-Kapazität** & Heiltempo.
- **L1–10:** Kapazität + Heilrate steigen linear.
- **L15+:** Sofortheil-Reduktion, Schutz-Slots.
- **L30:** max. Kapazität (Kriegs-Sink).
**Optik:** weißes Gebäude mit **rotem Kreuz** (Topper) — bleibt erkennbar; Tier steigert Größe + Flutlicht + Fahne.

### 4.5 Botschaft (Embassy) — 2×3
**Rolle:** Allianz/Diplomatie. Level = **Verstärkungs-Slots** (Truppen von Allianzmitgliedern), Hilfe-Anfragen.
- **L1:** 1 Verstärkungs-Slot. **L10:** mehr Slots + Allianz-Bauhilfe. **L20+:** Allianz-Techs teilen.
**Optik:** schmales hohes Gebäude; ab Tier6 mit mehreren Fahnenmasten (Diplomatie-Thema).

### 4.6 Lager (Warehouse) — 3×3
**Rolle:** **Plünderschutz** — schützt Ressourcen bis zur Kapazität `2000+3000·L²`.

| Level | Geschützte Menge je Rohstoff |
|-------|------------------------------|
| 1 | 5.000 |
| 6 | 110.000 |
| 12 | 434.000 |
| 20 | 1.202.000 |
| 30 | 2.702.000 |

**Optik:** Silos/Container-Look; Tier fügt Container-Stapel & Kran (prozedural, Backlog) hinzu.

### 4.7 Mauer (Wall) — 1×12, die Verteidigung
**Rolle:** Basis-Verteidigungswert, Turm-Kanone, HP-Pool im PvP. Level = Mauer-HP, Turmschaden, Fallen-Slots.
- **L1–10:** HP & Turmschaden. **L15:** Fallen (Backlog). **L20+:** Verstärkte Tore.
**Optik:** **Sonderfall** — die Mauer wird nicht durch `AddTierProps` aufgewertet, sondern durch
den **Festungsring** (`BuildPerimeter`: Zinnen, 4 Ecktürme, Tor). Höhere Level → dickere Mauer,
Turmaufbauten, Torverstärkung (Backlog: Level in Ringoptik einspeisen).

### 4.8–4.11 Ressourcengebäude — 2×2 (bewusst schlicht, **keine** Tier-Deko)
Mehrfach baubar, limitiert durch HQ (`resourceLimit` 1→6). Produktion `Basis·1.18^(L−1)`, gedeckelt durch Lager.

| Gebäude | Rohstoff | Basis/h | Lv6 | Lv15 | Lv30 |
|---------|----------|---------|-----|------|------|
| **Farm** | Nahrung | 120 | 275 | 1.218 | 14.580 |
| **Sägewerk** | Material | 100 | 229 | 1.015 | 12.150 |
| **Stahlwerk** | Stahl | 60 | 137 | 609 | 7.290 |
| **Raffinerie** | Treibstoff | 40 | 92 | 406 | 4.860 |

**Optik L1–30:** dezenter Modellwechsel (klein→größer alle paar Level) + Produktions-Partikel
(Rauch/Staub, Backlog), aber **keine** Sandsäcke/Fahnen — sie bleiben „Industrie", nicht „Wahrzeichen".

---

## 5. Tiefer Vergleich: Apocalypse Rising vs. Last Empire War Z

### Was schon steht (ausgereift ✅)
- **Server-autoritativ** (Nakama): Bauen/Ausbauen/Produktion serverseitig, persistent, offline-Hochrechnung (`accrue`).
- **Kachel-exakte 3D-Basis**, Footprints aus Config, Gebäude drehbar.
- **Geschlossene Festung**: Mauerring, Ecktürme, Tor, Innenhof vs. Ödland.
- **10-Stufen-Optik** + **Levelup-Effekt** (dieses Update).
- **Balance-Modell** mit sauberen Kurven (früh schnell, spät Tage-Sinks).

### Was LEWZ hat und uns noch fehlt (Reifegrad-Backlog, priorisiert)

| # | Feature | LEWZ | Bei uns | Prio |
|---|---------|------|---------|------|
| 1 | **UI mit Icons** (Rohstoffleiste, Baumenü, Gebäude-Panel) | poliert, Icons | Default-IMGUI | 🔴 hoch |
| 2 | **Schwebende Gebäude-Nameplates** (Name, Lv-Badge, Bau-Fortschrittsbalken) | ja | fehlt | 🔴 hoch |
| 3 | **Bau-/Upgrade-Timer sichtbar** + Sofort-Fertig | ja | Server rechnet, UI zeigt nicht | 🔴 hoch |
| 4 | **Truppen & Kampf** (Ausbildung, Marsch, Zwei-Phasen-Kampf) | Kern | nur Datenmodell geplant | 🔴 hoch |
| 5 | **Weltkarte / State-Map** (3 Ebenen) | Kern | nur In-Base | 🟠 mittel |
| 6 | **Zombie-PvE** (Angriffe auf Basis, Events) | ja | fehlt | 🟠 mittel |
| 7 | **Endzeit-Theming** (Sandsäcke ✓, Fahrzeuge, Fässer, Rauch, Figuren) | dicht belebt | Anfang | 🟠 mittel |
| 8 | **Boden-Textur** (Pflaster/Schmutz, Wege) statt Volltonfarbe | ja | Volltonfläche | 🟠 mittel |
| 9 | **Offiziere/Helden** (Boni, Skills) | ja | fehlt | 🟡 später |
| 10 | **Event-Bazaar** (unser Monetarisierungs-Kern: Tokens statt Geld) | (Shop=Geld) | konzipiert, nicht gebaut | 🟡 später |
| 11 | **Sound & Musik** | ja | fehlt | 🟡 später |
| 12 | **Ressourcen-Partikel/Animation** an Produktionsgebäuden | ja | fehlt | 🟡 später |

### Wo wir LEWZ **übertreffen** wollen
- **Fair-to-Play:** kein Echtgeld — alles über **Event-Tokens** (täglich/wöchentlicher Bazaar-Zyklus).
- **Sauberere Simulation:** deterministisch, server-autoritativ, Anti-Snowball-Balance von Anfang an.
- **Konsistente Baustufen-Optik** als klares Fortschritts-Feedback statt beliebiger Icons.

---

## 6. Nächste Schritte (empfohlene Reihenfolge)
1. **UI-Politur** (#1–3): Icons, Nameplates mit Level-Badge + Bau-Fortschrittsbalken, sichtbare Timer.
2. **Endzeit-Theming & Boden** (#7–8): Basis lebendiger, weniger „saubere Stadt".
3. **Truppen & Kampf** (#4): das eigentliche Spielziel hinter der Basis.
4. **Weltkarte** (#5) → **Events/Bazaar** (#10).
