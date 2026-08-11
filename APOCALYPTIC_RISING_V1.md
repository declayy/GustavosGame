# APOCALYPTIC RISING — V1 Design-Dokument

> **Was V1 ist:** Unser bestehendes 4X-Endzeit-Strategiesystem (server-autoritativ, komplett gebaut &
> deployed) — aber statt Gebäude anzuklicken, **läuft der Spieler mit einem selbst gewählten Avatar
> in dritter Person durch seine 3D-Stadt und spricht NPCs an**, um die Gebäude-Funktionen zu öffnen.
> Die **Weltkarte** bleibt die strategische Ebene (Zombie-Nester, NPC-Basen, Sammeln, Weltboss).
>
> **V1-Scope:** NUR Single-Player-sichtbar (man sieht nur den eigenen Avatar). Getestet & balanciert
> gegen die **bereits vorhandenen NPC-Basen** und Zombie-Nester. **Kein** Echtgeld. **Kein** sichtbares
> Live-Multiplayer (kommt erst nach V1). Alle Zahlen unten sind die **echten** Server-Werte aus
> `config.ts` — Quelle der Wahrheit, nicht erfunden.

Kern-Fantasie: *„Du bist der Kommandant. Du gehst durch deinen letzten sicheren Ort in einer toten
Welt, redest mit deinen Leuten, und schickst deine Armee hinaus ins Ödland."*

**Was uns vom Genre abhebt (4 Säulen):** (1) eine **begehbare, lebende Stadt** mit Seele statt
Tabellen-Management · (2) eine **echte Single-Player-PvE-Kampagne** mit Story · (3) **kein Echtgeld** ·
(4) eine **unendliche, kohärente Welt aus einem selbstgebauten Generator**. Tiefen-Ausbau: Abschnitt 15–16.

---

## 1. Welt & Ton

- **Setting:** Postapokalyptische Sturmnacht. Eine befestigte Überlebenden-Basis mitten in einer
  zerstörten Stadt / totem Ödland. Regen, ferne Blitze, kaltes Mondlicht durch Wolken.
- **Palette:** Kühle blaugraue Grundtöne, verwitterter Beton & Stahl, Rost. Warm leuchtende
  Fenster/Lampen als Akzent. Vereinzelt **rote** Banner/Warnlichter. Gedämpft, aber klar lesbar.
- **Stil:** Stilisiert (Low-Poly / Comic), **kein** Fotorealismus. Ein Lichteinfall für alle Assets.
- **Referenz-Niveau:** Last Empire War Z / Age of Z / Last Fortress — optisch übertreffen, freundlicher.

---

## 2. Präsentation & Steuerung (die neue Ebene)

**Drei umschaltbare Ebenen:**

| Ebene | Kamera | Was man tut |
|---|---|---|
| **Stadt (begehbar)** | Third-Person, Folgekamera hinter dem Avatar | Herumlaufen, NPCs ansprechen → Gebäude-UIs |
| **Basis-Übersicht** | Orthografische Iso (bestehende Strategie-Kamera, Pan/Zoom/Rotate) | Schneller Überblick, Bauplatzierung |
| **Weltkarte** | Iso-Überblick über die Umgebung | Nester/Basen angreifen, sammeln, Boss, Märsche sehen |

- **Avatar:** 1 von **8 Kommandanten** (`player_variant_0..7`), beim Start gewählt. Geriggt (Mixamo
  Auto-Rig) mit Idle-/Lauf-Animation. WASD/Stick + Maus/Touch-Folgekamera.
- **Interaktion:** Nähert man sich einem NPC/Gebäude-Interaktionspunkt → Prompt „**E / Antippen: Reden**".
  Öffnet **exakt die bestehende Gebäude-UI** (die `Select(building)`-Logik in `Base3D.cs`, nur per
  Nähe+Taste statt Mausklick ausgelöst — die UIs selbst werden **nicht** neu gebaut).
- **Kollision:** Boden begehbar (Collider vorhanden), Gebäude/Mauern blockieren.
- **Umschalter:** Ein HUD-Button wechselt Stadt ↔ Basis-Übersicht ↔ Weltkarte.

---

## 3. Die Stadt (Layout)

Der begehbare Bereich = das feste Bau-Plot aus dem Server: **34 × 22 Kacheln** (`PLOT_X0=2, PLOT_Y0=2,
PLOT_W=34, PLOT_H=22`), umschlossen von der **Außenmauer** mit Tor unten (Checkpoint, Scheinwerfer,
Straße nach draußen zur Weltkarte).

**Zonen (frei begehbar, LEWZ-artig gegliedert):**
- **Zentraler Platz (oben/Mitte):** Kommandozentrale (HQ) — das Herz, prominent.
- **Militär-Viertel:** Kaserne, Schützenstand, Fahrzeughalle, Lazarett, Wohnhäuser.
- **Ressourcen-Viertel:** Farmen, Sägewerke, Stahlwerke, Raffinerien (mehrfach baubar).
- **Ziviles Viertel:** Lager, Labor, Botschaft.
- **Mauerring:** Außenmauer mit Ecktürmen; das Tor führt auf die Weltkarte.

Leere Bauplätze = vorbereitete Betonflächen (man sieht, wo noch gebaut werden kann). Gebäude „wachsen"
sichtbar mit dem Level.

---

## 4. NPCs — mit wem man redet

Jedes bedienbare Gebäude hat einen **Verwalter-NPC** (fester Standpunkt am Gebäude). Ansprechen öffnet
die zugehörige UI. Kurze, charaktervolle Begrüßung + direkter Zugang zu den Aktionen.

| Gebäude | NPC (Vorschlag) | Rolle / Ton | Öffnet |
|---|---|---|---|
| Kommandozentrale | **Adjutant Reyes** | Deine rechte Hand, ruhig-effizient | HQ-Ausbau, Quests, Übersicht |
| Farm | **Bäuerin Mara** | Bodenständig, mütterlich | Nahrungsproduktion / Ausbau |
| Sägewerk | **Holzfäller Kord** | Wortkarg, packt an | Material / Ausbau |
| Stahlwerk | **Schmied Vulk** | Rau, rußig | Stahl / Ausbau |
| Raffinerie | **Ingenieurin Sol** | Technisch, präzise | Treibstoff / Ausbau |
| Lager | **Quartiermeister Bux** | Pedantisch, zählt alles | Lager-Ausbau, Schutzmenge |
| Kaserne | **Drillmeister Stein** | Laut, militärisch | Miliz ausbilden |
| Schützenstand | **Ausbilderin Vega** | Kühl, präzise (auch Heldin) | Schützen ausbilden |
| Fahrzeughalle | **Mechaniker Diesel** | Öl an den Händen (auch Held) | Fahrzeuge ausbilden |
| Lazarett | **Dr. Halden** | Erschöpft, fürsorglich | Verwundete heilen |
| Labor | **Prof. Okonkwo** | Neugierig, verquer | Forschung |
| Botschaft | **Gesandte Yuki** | Diplomatisch, glatt | Allianz (V1: vorbereitet) |
| Wohnhaus | **Verwalter Toma** | Kümmert sich um die Leute | Info: Ausbildungsboni |
| Mauer/Tor | **Torwache Grim** | Misstrauisch, wachsam | Mauer verstärken, Fallen, Weltkarte betreten |

**Ambiente-NPCs** (nicht bedienbar, nur Leben): Überlebende am Feuer, Wachen auf der Mauer, Kinder,
ein Händler, patrouillierende Miliz. Geben der Stadt Leben, ohne Funktion.

---

## 5. Ressourcen & Wirtschaft

**5 Rohstoffe:** `food` (Nahrung), `wood` (Material), `steel` (Stahl), `fuel` (Treibstoff), `gold` (Gold).

**Produktion (pro Stunde):** `baseProducePerHour × 1.22^(Level−1)` (PROD_GROWTH = 1.22).
- Farm: Basis **120** Nahrung/h · Sägewerk: **100** Material/h · Stahlwerk: **60** Stahl/h · Raffinerie: **40** Treibstoff/h.
- Ressourcengebäude sind **mehrfach** baubar; Anzahl gedeckelt durch `resourceLimit(HQ) = min(6, 1 + ⌊HQ/2⌋)` je Typ.
- **Boni** stapeln multiplikativ: Forschung, VIP (+2%/Lvl), Allianz (+10%), Rookie-Boost (+50% erste 7 Tage).

**Lager (`Warehouse`):** schützt Rohstoffe vor Plünderung. Schutzmenge je Rohstoff:
`warehouseProtect(L) = 2000 + 5000·L²`. Kapazität: `2000 + 3000·L² + 150·1.5^L`.

**Baukosten (jedes Gebäude-Upgrade):** `baseCost × 1.28^(L−1) × (1 + 0.02·L²)` (COST_GROWTH = 1.28).
**Bauzeit:** `baseBuildSeconds × 1.46^(L−1)` (TIME_GROWTH = 1.46). Beispiel HQ (Basis 60 s):
L2 ≈ 1,5 min · L10 ≈ 30 min · L20 ≈ 1,3 Tage · L25 ≈ 6 Tage · **L30 ≈ 40 Tage/Stufe**.
→ Endgame ist eine echte Zeit-Wall; Speedups verkürzt man **aktiv** (Events/Zombies), nie mit Geld.

**Bauschlangen:** standardmäßig **1** gleichzeitige Baustelle; VIP 5 → 2, VIP 8 → 3 (`buildQueueSlots`).

---

## 6. Gebäude (14 Typen · alle maxLevel 30)

Format je Gebäude: **Freischaltung (HQ-Level) · Footprint · Funktion · Zahlen · Tripo-Visual.**

### Kommandozentrale (Headquarters) — HQ1 · 4×4 · einzeln
- **Herz der Basis.** Ihr Level begrenzt ALLE anderen Gebäude und schaltet Neues frei. Basiskosten
  {food 500, wood 800, steel 200}, Bauzeit-Basis 60 s.
- **Tripo:** `fortified post-apocalyptic command HQ, weathered concrete bunker tower, antennas, radar, floodlights, red banners, glowing windows, cool blue-grey, stylized low-poly` (t1 kleiner Vorposten → t10 gewaltige Kommando-Bastion mit Spires/Reaktor-Glühen/gold-roten Akzenten).

### Farm — HQ1 · 2×2 · mehrfach
- Produziert **Nahrung** (120/h Basis). Tripo: `greenhouses with crop rows, water silo, small windmill, cool grey stone, red banner`.

### Sägewerk (Sawmill) — HQ1 · 2×2 · mehrfach
- Produziert **Material** (100/h). Tripo: `sawmill with large circular saw blade, stacked logs, gabled roof, weathered wood and steel`.

### Wohnhaus (House) — HQ2 · 2×2 · **mehrfach**
- **Kein** Rohstoff. Beherbergt Überlebende → erhöht **Ausbildungskapazität ALLER** Truppengebäude
  (`+3` je Haus-Level, Summe aller Häuser) und senkt Ausbildungszeit (`−1,5%` je Level, max **−40%**).
- Tripo: `multi-story survivor apartment block, steep roof, chimney, warm glowing windows, laundry lines`.

### Lager (Warehouse) — HQ2 · 3×3 · einzeln
- Schützt Rohstoffe (s. o.). Tripo: `flat wide storage depot, corrugated roof, stacked cargo containers, loading gate`.

### Stahlwerk (SteelMill) — HQ2 · 2×2 · mehrfach
- Produziert **Stahl** (60/h). Tripo: `industrial hall with two tall smokestacks, orange glowing vents, faint smoke`.

### Raffinerie (Refinery) — HQ3 · 2×2 · mehrfach
- Produziert **Treibstoff** (40/h). Tripo: `cluster of cylindrical oil tanks with domed lids, pipes, small control house`.

### Kaserne (Barracks) — HQ3 · 3×3 · einzeln
- Bildet **Miliz** aus (T1–T10). Kapazität `10 + 5·Level` (+ Wohnhaus-Bonus). Tripo: `fortified barracks fort with battlements, watchtower, flag, sandbags`.

### Lazarett (Hospital) — HQ4 · 3×3 · einzeln
- **Heilt Verwundete** statt sie zu verlieren. Kapazität `20 + 30·Level` (+ Forschung `def_hospital`
  +8%/Lvl). Tripo: `field hospital block, big red cross on facade, helipad ring, ambulance`.

### Schützenstand (ShootingRange) — HQ5 · 3×3 · einzeln
- Bildet **Schützen** aus (T1–T10). Tripo: `long shooting range hall, big target on roof, firing lanes, sandbags`.

### Labor (ResearchLab) — HQ6 · 3×3 · einzeln
- **Forschung** (12 Techs, dauerhafte Boni). Tripo: `tech-blue research lab, large dome + satellite dish, glowing blue sensors`.

### Botschaft (Embassy) — HQ7 · 2×3 · einzeln
- **Allianzen** (Beitritt, Verstärkungen). In V1 vorbereitet/optional. Tripo: `dignified embassy, central dome, columned portico, two flags`.

### Fahrzeughalle (VehicleDepot) — HQ8 · 3×3 · einzeln
- Bildet **Fahrzeuge** aus (T1–T10). Tripo: `wide vehicle hall, quonset arch roof, big garage doors, crane`.

### Mauer (Wall) — HQ1 · Sonderobjekt (Ring) · einzeln
- Außenmauer + Türme; **Verteidigung**. Turmkraft `offense 6·L², health 80·L²`. **Fortifikation:**
  verstärkt zusätzlich die Zähigkeit der Garnison um `+1,5%/Level` (max **+50%**). Erlaubt **Fallen**
  (`max 20·L`, Kosten je Falle {wood 200, steel 150}). Tripo: `weathered concrete fortress wall segment with corner watchtower, floodlights, razor wire, red warning light`.

*(Geplante Erweiterung, noch NICHT im Server: **Notfallzelt / EmergencyTent** — mehrfach baubares
Sanitätszelt, das Lazarett-Kapazität erhöht/Heilzeit senkt. Optional für V1.1.)*

---

## 7. Einheiten (3 Klassen × 10 Tiers)

Jede Klasse hat ein eigenes Ausbildungsgebäude. **Tier** = `⌊(Gebäude-Level−1)/3⌋+1` (Gebäude L30 → T10).
Pro Tier: **Stats ×1.42**, Kosten ×1.32, Zeit ×1.34 (höhere Tiers sind effizienter → echte Belohnung).

| Klasse | Gebäude | Rolle | T1-Stats (atk/def/hp) | Traglast | Kosten T1 | Zeit T1 |
|---|---|---|---|---|---|---|
| **Miliz** (Infantry) | Kaserne | Billiger Tank (Zähigkeit/Rohstoff) | 5 / 4 / 12 | 40 | food 18, wood 10 | 5 s |
| **Schützen** (Shooter) | Schützenstand | Glaskanone (Angriff/Rohstoff) | 22 / 4 / 12 | 30 | food 28, wood 18, steel 8 | 8 s |
| **Fahrzeug** (Vehicle) | Fahrzeughalle | Premium-Elite (höchste Stats & Traglast) | 30 / 20 / 60 | 250 | food 55, wood 45, steel 60, fuel 35 | 24 s |

Beispiel-Skalierung (T10 = ×1.42⁹ ≈ ×23,5): Miliz T10 ≈ 117/94/282, Schützen T10 ≈ 517/94/282,
Fahrzeug T10 ≈ 705/470/1410. **Verwundete** kommen ins Lazarett (heilbar), nur der Rest stirbt.

**Tripo-Visuals:** Miliz = `armored militia survivor with riot shield, bronze accents`. Schützen =
`sharpshooter in tactical gear, rifle, crimson accents`. Fahrzeug = `armored technical/APC, steel-blue, mounted gun`.

---

## 8. Helden / Offiziere (7)

Passiver Klassen-Bonus (skaliert mit Helden-Stufe 1–10, ×1,0 → ×2,35) + eine **10-min-Fähigkeit**
(1 h Abklingzeit). Rekrutieren/Aufwerten mit **Tokens**.

| Held | Klasse(n) | Passiv | Fähigkeit (10 min) | Kosten |
|---|---|---|---|---|
| **Bastion** | Miliz | +4% Angriff, +6% Zähigkeit | Schildwall: +10% Miliz-Zähigkeit | 200 |
| **Vega** | Schützen | +6% Angriff | Präzision: +10% Schützen-Angriff | 200 |
| **Diesel** | Fahrzeuge | +5% Angriff & Zähigkeit | Überladung: +8% beides | 250 |
| **Falke** | Schützen+Fahrzeuge | +3% Angriff (beide) | Blitzangriff: +6% Angriff | 300 |
| **Wall** | Miliz+Schützen | +3% Zähigkeit (beide) | Formation: +6% Zähigkeit | 300 |
| **Kolben** | Miliz+Fahrzeuge | +3% Fzg-Angriff, +3% Zähigkeit | Rammbock: +6% Fzg-Angriff, +6% Miliz-Zäh. | 300 |
| **Schnitter** | Zombie-Jäger | +5% vs. Nester, −10% Marsch | Kopfgeld: +10% vs. Zombies, −25% Marsch | 400 |

Tripo-Visuals: Brustporträts, je eigenes Thema (Schild-Offizier, Scharfschützin, Mechaniker mit
Schutzbrille, mobiler Feuerkraft-Spezialist, breiter Formationsführer, brachialer Brecher,
kapuzierter giftgrüner Zombie-Jäger). Dateien `hero_<id>.png`.

---

## 9. Gegner / Monster

### Zombie-Nester (PvE, Weltkarte) — Level 1..12+
- Einheitliche **Tank-Einheit:** atk 5, def 20, hp 50. **Nestgröße** `n = round(6·1.35^(L−1))`
  (L1=6, L5≈20, L9≈66, L10≈89). Kraft: `offense 5n`, `health 90n`.
- **Beute** (Supplement, kein Haupteinkommen): `{food 12n, wood 12n, steel ≈4n·t, fuel ≈2n·t}`, t=1+0,15(L−1).
- **Belohnung:** VIP `6·L`, Speedup `~0,5·L` min, Kill zählt für Quests/Events. **Elite ab L9** (+50% Tokens).
- Tripo: `toxic-green biohazard zombie nest, rotten flesh mound, claws, glowing green` (+ Zombie-Horde-Einheit).

### NPC-Überlebenden-Basen (PvE-Raid-Ziele, Weltkarte) — die V1-„Gegenspieler"
- **Zwei Kampfphasen:** (1) Garnison `n = round(8·1.4^(L−1))`, `offense 14n, health 70n`;
  (2) Befestigung/Türme `offense 6n, health 120n` (viel Leben, wenig Angriff).
- **Lohnendere Beute** als Zombies: `{food 20n, wood 20n, steel 8n, fuel 4n, gold 3n}`.
- Tripo: `fortified survivor outpost, red-flagged battlements, crosshair marker, hostile`.

### Weltboss (geteiltes Ziel, Schadens-Rennen)
- HP `50 000·1.6^(L−1)`. Rückschlag: Armee-Verlust `min(40%, 5%+1%·L)` je Angriff. Belohnung anteilig
  am zugefügten Schaden (Tokens/Speedup/VIP). Energie-Kosten 15. Tripo: `colossal mutated zombie behemoth, glowing weak points`.

---

## 10. Kampfsystem (exakte Abläufe)

**Macht-Formel:** `Macht = √(Angriff · Leben)`. Sieg ⇔ Angriff·Leben des Angreifers ≥ des Verteidigers.
Die ✓/✗-Vorhersage im UI stimmt dadurch 1:1 mit dem echten Ausgang.

**PvE gegen Zombie-Nest (1 Phase):**
1. Armee marschiert (`marchSeconds = 20 + 8·L`, −Helden/Forschung-Marschboni).
2. Armee-Kraft (Summe atk·Stück, hp·Stück + Boni) vs. `zombieForce(L)`.
3. Sieg → Beute + Belohnungen. Verluste: bei **Sieg 60%** der Ausfälle werden **Verwundete** (heilbar,
   bis Lazarett-Cap), Rest tot; bei **Niederlage 50%** verwundet.
4. Rückmarsch, Verwundete landen im Lazarett.

**PvE-Raid gegen NPC-Basis (2 Phasen):** erst **Garnison** brechen, dann **Befestigung**. Beide müssen
gewonnen werden → belohnt überwältigende Kraft + Tanks. Höhere Beute inkl. Gold.

**Verteidigung / PvP-Auflösung** (in V1 gegen die Systeme, später gegen Spieler):
1. **Fallen-Vorphase:** verbrauchen sich, töten Angreifer VOR dem Kampf.
2. Verteidiger = eigene Truppen + Verstärkungen + **Mauer-Türme**, wobei die Garnison-Zähigkeit mit
   `Fortify = 1 + wallFortifyPct(L)·wallBonus` multipliziert wird (Mauer bleibt so immer relevant).
3. **Lager** schützt Rohstoffe bis `warehouseProtect(L)`, nur Überschuss wird geplündert.
4. Nach Plünderung **30 min Auto-Schutz** (kein Chain-Farming).

**Energie (deckelt Farming):** Max `100 + 10·VIP`, Regen 1/90 s. PvE-Angriff kostet **10**, PvP **20**, Boss **15**.

---

## 11. Forschung (Labor · 12 Techs · je maxLevel 10)

Kosten `baseCost·1.3^(L−1)`, Zeit `baseSeconds·3·1.55^(L−1)` (mehrwöchiger Parallel-Track).

| Kategorie | Techs (Effekt je Stufe) |
|---|---|
| **Wirtschaft** | Landwirtschaft +5% Nahrung · Logistik +3% Gesamt · Tragkraft +6% Sammeln · Drillmethoden −3% Ausbildungszeit · Ausdauertraining +4% Energie-Regen |
| **Militär** | Waffenkunde +4% Angriff · Panzerung +4% Zähigkeit · Zombie-Taktik +5% vs. Nester · Marschbefehl −3% Marsch · Plünderung +5% Beute |
| **Verteidigung** | Feldlazarett +8% Lazarett-Kap · Festungsbau +6% Mauer-Verteidigung |

---

## 12. VIP-System (Level 0–10, verdient — nie gekauft)

Schwellen (VIP-Punkte): 0/100/300/700/1500/3000/6000/12000/24000/48000/100000.
Boni je Level: **+2% Produktion**, +1,5% Truppen atk/def, +1 min Gratis-Skip, −2% Bau-/Ausbildungszeit
(max −30%), +3% Beute/Tokens, +10 Max-Energie. **Tages-Truhe** skaliert mit VIP-Level.
VIP-Punkte aus: Zombie-Kills, Events, Quests, Boss.

---

## 13. Progression & Kern-Schleife

**Onboarding (LEWZ-artig):** HQ-Level schaltet Gebäude frei (HQ1 Farm/Sägewerk/Mauer → HQ2 Haus/Lager/
Stahlwerk → HQ3 Raffinerie/Kaserne → HQ4 Lazarett → HQ5 Schützenstand → HQ6 Labor → HQ7 Botschaft → HQ8
Fahrzeughalle). **Rookie-Boost** erste 7 Tage: +50% Produktion, −30% Bau-/Ausbildungszeit. **Anfängerschutz** 3 Tage.

**Täglicher Kreislauf:** Rohstoffe ernten/sammeln → bauen/ausbilden/forschen → Zombie-Nester & NPC-Basen
schlagen → Verwundete heilen → Events/Quests/Login/Basar abräumen → VIP steigt.

- **Quests:** 8 Wachstums-Quests (HQ2, 20 Truppen, 8 Gebäude, 5 Nester, VIP2, 1. Held, 1. Forschung, HQ6) + **3 Tagesmissionen** + Alle-erfüllt-Bonus.
- **Event-Rotation:** alle 3 h ein Fokus-Event (Zombie/Bau/Ausbildung/Sammeln/Forschung/Raid) +
  Tages-Challenge → **Speedups nur hier + durch Kämpfe** verdient.
- **Login-Kalender:** 7-Tage-Zyklus, Tag 7 = Speedup-Meilenstein, jede Woche +50%.
- **Basar:** täglich rotierende Angebote gegen **Event-Tokens** (Rohstoffpakete, Trupp-Pakete, Gold).
- **Items/Inventar:** Rohstoffkisten (schützen vor Plünderung bis geöffnet), Speedup-Packs (gezielt einsetzbar).
- **Beschleunigen:** Timer ≤ 5 min gratis; sonst 1 Token/angefangene Minute (VIP verlängert den Gratis-Skip).

---

## 14. Weltkarte (die „draußen"-Ebene)

Durch das Tor betretbar. Zeigt „das Spielgeschehen":
- **Zombie-Nester** (L1–12+, Elite ab L9), **NPC-Basen** (Raid-Ziele), **Rohstofffelder** (Sammeln,
  `8 Rohstoffe/s`, min 60 s), **Weltboss**.
- **Märsche** sichtbar (Truppen ziehen hin/zurück, Zeit + Beschleunigung).
- Später (nach V1): echte Spieler-Basen, Rallies, Allianz-Territorium.

---

## 15. Design-Upgrades — was V1 next-level macht

> Tiefenanalyse: der System-Kern (oben) ist solide, aber vier blinde Flecken entscheiden, ob das Genre
> wirklich springt oder nur ein LEWZ-Klon mit Avatar wird.

**15.1 Der Grundkonflikt: Begehen ↔ Idle-4X.** LEWZ ist ein *asynchrones Check-in-Spiel*, ein Avatar ist
*synchrone Präsenz*. Blockiert Laufen die Routine (jedes Mal zur Kaserne latschen), stirbt es an Reibung.
→ **Dual-Input:** **Quick-Access-Radialmenü/HUD** für jede Routine-Aktion (kein Laufen nötig); der **Walk
ist freiwillige Immersion/Entdeckung/Story**. Regel: **Der Walk fügt IMMER etwas hinzu, nimmt nie etwas weg.**

**15.2 Der Avatar braucht eigenes Gameplay** (sonst ist er ein langsamer Mauszeiger). → **Walkaround-natives
Gameplay:** Stadt-Events (verwundeter Überlebender am Tor, Saboteur, Händler, Feuer), Erkundungs-Loot in
Ruinen, **Basis-Verteidigung selbst mitspielen** (auf die Mauer laufen, Fallen setzen, Buff geben), NPC-
Questgeber, die die Story treiben.

**15.3 Single-Player braucht einen Grund weiterzuspielen** (LEWZ lebt von PvP, das V1 nicht hat).
→ **Echte PvE-Kampagne:** eskalierende Fraktionen (Marodeure → Kult → Militär-Junta) mit benannten
**Boss-Basen** + narrativem Faden über die NPCs. Solo muss *für sich* fesseln.

**15.4 Zahlen bleiben LEWZ — nur PvP-Schutz ruht.** Entscheidung: **zahlentechnisch bleibt alles exakt
wie LEWZ** (bestehende Config). Timer, Energie-Deckel, Kosten und der Langzeit-Grind sind **bewusst so** —
das ist das echte LEWZ-Gefühl; Speedups verkürzt man **aktiv** über Events/Zombies, nie mit Geld. **Keine
Aufweichung von Timern/Energie/Kosten.**
Der einzige Solo-Unterschied: rein **spieler-gegen-spieler-Schutz** (Schilde, Auto-Schutz nach Raid,
Anfängerschutz) läuft ins Leere, weil niemand dich zufällig angreift — bleibt im Code, **ruht** aber.
**Verteidigung bleibt voll relevant:** Mauer/Fallen/Lazarett/Fortifikation verteidigen gegen die
geskripteten **Fraktions-Raids** (§15.2). Kommt Live-Multiplayer, greifen die Schutz-Systeme automatisch
wieder — ohne dass eine Zahl geändert werden muss.

**15.5 Lebende Kolonie (die Seele, die dem Genre fehlt).** Die abstrakten „Überlebenden" (Wohnhaus-Bonus)
**sichtbar machen:** Bevölkerung läuft/arbeitet/wärmt sich am Feuer; eine **Moral/Versorgungs-Schicht**
(genug Nahrung/Betten → zufrieden → Bonus). Verbindet die begehbare Stadt mit dem Systemkern — Frostpunk-/
Fallout-Shelter-Seele.

---

## 16. Kunst-Direktion & Qualitäts-Ziel (der Look)

> „Tomb Raider oder Minecraft?" — **weder noch.**

- **NICHT Tomb Raider** (Fotoreal-AAA): solo nicht machbar, kein Generator liefert AAA-Photoreal, nicht performant.
- **NICHT Minecraft** (Voxel/klotzig): zu grob, widerspricht „schöner als LEWZ".
- **ZIEL: stilisierter 3D-MMORPG-Look** — *stylized realism*, leicht Richtung Stilisierung. Klare, lesbare
  Formen, PBR-lite-Materialien, malerische Verwitterung, atmosphärisches Sturm-Nacht-Licht.
- **Referenz-Gefühl:** Albion Online / Torchlight / Diablo-Immortal-stilisiert / Last Fortress / Warcraft-
  Endzeit. *Nicht* CoD, *nicht* Roblox. Echtes, stimmungsvolles MMORPG-Feeling.

**Das MMORPG-Gefühl entsteht vor allem aus (nicht aus Polygonen):**
- **Kamera:** Third-Person-Folgekamera über die Schulter/leicht erhöht, sanftes Nachziehen — die klassische
  MMORPG-Kamera verkauft „ich BIN dort" mehr als jedes Modell.
- **Licht & Atmosphäre:** eine kohärente Nacht-Sturm-Beleuchtung (kaltes Mondlicht + Rim-Light + Nebel +
  Bloom auf leuchtenden Fenstern). Atmosphäre > Polygone.
- **Bevölkerung, Regen/Blitz, Audio** (Wind, ferne Zombies, Schritte).

**Verbindliche Qualitäts-Specs (damit alles zusammenpasst):**
- **Proportionen:** heroisch-realistisch, ~7 Kopf-Höhen. NICHT chibi, NICHT hyperreal.
- **Poly-Budget (mobil/Mid-PC):** Gebäude ~3–15k Tris (mit LOD), Charaktere ~8–20k, Props ~200–2k.
- **Materialien:** PBR-lite (Albedo + leichtes Normal/Roughness), **eine geteilte Farbrampe** (kühl blaugrau
  + warme Fenster + rote Akzente), malerische Rost-/Ruß-Decals. Keine grellen Farben.
- **Silhouette-first:** jedes Objekt als schwarze Silhouette erkennbar (Lesbarkeit > Detail).
- **Ein Lichtmodell für alles** → Assets passen automatisch zueinander.
- **UI:** halb-diegetisch, dunkles Glas + Warnrot, passend zur Welt.
- **Feste Weltskala** (Kachel = fester Meter-Wert), Gebäude/Avatar maßstabsgetreu.

**Optik-Qualitäts-Gate (Definition of Done):** ein Asset ist erst fertig, wenn es (1) in der geteilten
Palette liegt, (2) unter Budget ist, (3) neben dem Nachbar-Asset stimmig wirkt, (4) im Nacht-Sturm-Licht
gut lesbar ist. Sonst zurück in die Pipeline (Schicht 1).

### 16.1 UI / HUD (halb-diegetisch — „Feldterminal im Bunker")
- **Material:** dunkles, leicht rauchiges **Glas-Panel** über verwittertem **Metallrahmen** (genietete Ecken,
  Rost an den Kanten). Nicht flach-clean, sondern militärisch-improvisiert.
- **UI-Palette:** anthrazit/blaugraues Glas, **warmes Bernstein** für Werte/aktive Elemente, **Warnrot** für
  Gefahr/Angriff/Timer-Ende, gedämpftes Grün für „fertig/ok".
- **Typo:** kondensierte, technische Schablonen-Sans für Überschriften; klare Lese-Sans für Zahlen.
- **Obere HUD-Leiste:** Rohstoff-Chips (Icon + Zahl + Lager-Balken), rechts VIP-Kristall + Macht-Wert, links
  das gerahmte Kommandanten-Rund-Porträt.
- **Buttons:** angeschrägte Metallplättchen, Hover = Bernstein-Glow, Druck = kurzes Aufleuchten (DOTween, kein hartes Poppen).
- **Gebäude-Panel:** Kopf mit Name + Stufen-Pips, große 3D-Vorschau/Porträt, darunter Aktionen mit
  Kosten-Chips + Timer-Balken (füllt sich, blinkt am Ende bernstein→grün).
- **Radialmenü (Quick-Access):** kreisförmig um den Avatar, dunkle Glassegmente mit Aktions-Icons
  (Bauen/Ausbilden/Forschen/Karte/Heilen); aktives Segment leuchtet bernstein — wirkt wie ein Taktik-Rad.
- **NPC-Dialogfenster:** unten, NPC-Porträt links im Metallrahmen, Text auf Glas, Antworten als angeschrägte Knöpfe.
- **Modals (Event/Basar/Forschung/Helden/Allianz):** gleiche Glas+Metall-Sprache, farbcodierte Kopfzeilen je Bereich.

### 16.2 Welt & Umgebung (die begehbare Stadt)
- **Boden:** verwitterter Beton/Asphalt, Risse, Ölflecken, **Pfützen** (spiegeln Blitz + Fensterlicht),
  abgeblätterte gelbe Straßenlinien.
- **Bauplätze:** vorbereitete Betonflächen mit erhabener Bordüre + Eck-Markierungen (leer = „hier baubar").
- **Viertel-Charakter:** Militär (Sandsäcke, Stacheldraht, Fahnen, Flutlicht) · Ressourcen (Silos, Tanks,
  Rohre, Dampf, Funken) · Zivil (warme Wohnlichter, Wäscheleinen, Feuertonnen).
- **Mauerring:** hohe verwitterte Betonmauer, Ecktürme mit rotierenden Scheinwerfern; **Tor** = befestigter
  Checkpoint mit Schlagbaum + Straße hinaus zur Weltkarte.
- **Ödland ringsum:** zerstörte Stadt, eingestürzte Highways, Autowracks, toter Wald, Krater, Fluss/Graben —
  verliert sich im Nebel (endloses Endzeit-Gefühl, **kein** schwarzer Rand).
- **Himmel:** Sturmnacht, dicke blaugraue Wolken, fahler Mond, ferne Blitz-Silhouetten.
- **Licht:** kaltes Mondlicht (Key) + kühles Fülllicht; **warme** Fenster/Lampen/Feuer als Kontrast (glühen
  via Bloom); kalter Rim-Light-Saum an Kanten.
- **Wetter/FX:** schräger Regen (Streifen), Pfützen-Ripples, ferne Blitze mit kurzem Vollbild-Aufleuchten +
  Donner, Bodennebel in den Gassen, Dampf/Funken an Werken.

### 16.3 Weltkarte
- Iso-Überblick eines Endzeit-Landstrichs: Ödland, Highways, Flüsse, Ruinenstädte.
- **Zombie-Nester** = giftgrün glühende Biohazard-Hügel (größer/heller je Level) · **NPC-Basen** = kleine
  befestigte Lager mit Fraktions-Fahne + Fadenkreuz-Marker · **Rohstofffelder** = Symbol-Kacheln
  (Ähre/Stämme/Barren/Kanister) · **Weltboss** = riesiges pulsierendes Monster-Icon.
- **Märsche:** ziehende Truppen-Kolonne mit Lichtspur + Ziel-Marker + Timer.
- **Fog-of-War:** Unerkundetes dunkler/nebliger; Radar deckt auf.

### 16.4 Avatare — die 8 Kommandanten (Vollfiguren)
Heroisch-realistisch (~7 Kopf), verwittertes Endzeit-Gear, je **eigenes Farb-Thema + Silhouette** (aus den
bestehenden Porträts weiterentwickelt), damit man sich von weitem erkennt:
`0` Gasmasken-Veteran (Ember) · `1` Kapuzen-Aufklärer (Blau) · `2` Bandana + Narbe (Grün) · `3`
Totenkopf-Kriegsbemalung (Rot) · `4` Nachtsicht-Helm (Violett) · `5` Offiziersmütze (Gold) · `6`
Panzervisier (Teal) · `7` Veteran + Augenklappe (Stahlgrau).
Gemeinsam: abgetragener Mantel/Panzerung, Gurte, Werkzeug/Waffe am Rücken, gedämpfte Palette + ein kräftiger Akzentton.

### 16.5 Avatar-Creator
- **Bühne:** dunkler diegetischer Raum (Bunker-Umkleide), der Avatar steht auf einer beleuchteten
  Metall-Plattform, kühles Key- + warmes Rim-Light, per Ziehen drehbar.
- **Bedienung:** links Kategorie-Reiter (Glas+Metall-UI), rechts Optionen als Miniatur-Chips.
- **Anpassbar (V1-Umfang):** Basis-Archetyp (die 8 als Startpunkt) → **Kopf/Gesicht** (Hautton, Züge, Narben),
  **Haar/Bart**, **Kopfbedeckung** (Maske/Helm/Mütze/Kapuze), **Outfit** (Mantel-/Panzerungs-Sets),
  **Akzentfarbe**, **Schulter-Emblem**, Name.
- Alle Teile stammen aus dem **Kit (Schicht 1)** → beliebig kombinierbar, garantiert stilkonsistent. Der
  Creator ist damit selbst „vom Generator gespeist". Ergebnis = begehbarer Avatar **und** UI-Porträt.

### 16.6 NPCs
- **Verwalter (je Gebäude):** thematisch gekleidet, klare Silhouette, fester Standpunkt am Gebäude,
  bernsteiner Interaktions-Glimmer wenn nah. Z. B. Drillmeister (Militärmantel, Barett) · Dr. Halden
  (blutiger Kittel, Stirnlampe) · Prof. Okonkwo (Laborkittel, Schutzbrille) · Schmied Vulk (Lederschürze,
  rußig) · Torwache Grim (schwere Panzerung, Gewehr).
- **Ambiente-NPCs:** Überlebende in Lumpen am Feuer, patrouillierende Miliz, Wachen auf der Mauer, Kinder,
  ein Händler mit Karren. Gedämpfte Palette, kaum Akzent (heben Kommandant/Verwalter ab). Einfache
  Loop-Animationen (idle, gehen, arbeiten, wärmen).

### 16.7 Einheiten (in Stadt & auf der Karte sichtbar)
- **Miliz:** Riot-Schild, bronzene Akzente, kompakt · **Schützen:** taktische Weste, Gewehr, karmesin ·
  **Fahrzeug:** gepanzertes Technical/APC, stahlblau, montierte Waffe.
- Leichte Lauf-/Marsch-Animation (wenige Frames genügen), beim Marsch als Kolonne.

### 16.8 Gegner & Fraktionen (Generator-Varianz)
- **Zombies:** stilisiert, giftgrün-verrottet; mehrere Typen (Läufer, dicker Tank, schneller Springer).
  Nester = Fleisch-/Biohazard-Hügel.
- **Fraktions-Basen (Kampagne):** je Fraktion eigener Look, vom Generator variiert — **Marodeure**
  (Schrott/Wracks, rostrot) · **Kult** (Kerzen/Symbole, giftgrün-violett) · **Militär-Junta** (Panzerplatten,
  Stahl, Warnrot). Benannte Boss-Basen größer/imposanter.
- **Weltboss:** kolossaler mutierter Zombie-Behemoth mit glühenden Schwachpunkten.

### 16.9 Effekte & Icons
- **FX:** Bau-fertig (bernsteiner Aufblitz + Staub) · Level-Up (Lichtsäule + Funken) · Auswahl (teal-Ring) ·
  Kampf-Treffer (Funken/Blut) · Heilung (grüner Schimmer) · Beute (fliegende Rohstoff-Icons).
- **Icons:** kräftige, farbcodierte Silhouetten — Nahrung (grüne Ähre), Material (Holz), Stahl (Barren),
  Treibstoff (Kanister), Gold (Münze), Token (oranger Event-Diamant), Speedup (Uhr/Chevrons), Macht (roter
  Stern), VIP (goldener Kristall).

---

## 17. Der Generator — Kern der Vision (2-Schicht-Architektur)

> „Die ganze Welt aus einem selbstgebauten Generator." Machbar, wenn wir **Assets erzeugen** und **Welten
> zusammensetzen** trennen. Ein Solo-Dev baut kein 3D-Modell-KI von Grund auf — muss er auch nicht.

**Schicht 1 — Asset-Quelle + Normalisierungs-Pipeline (austauschbar!).**
Die Quelle liefert **modulare Teile** (Wände, Dächer, Türme, Rohre, Fahrzeuge, Trümmer, Vegetation,
NPC-Bausteine) — **nicht** ganze Gebäude. **Die Quelle ist steckbar:** Tripo **ODER dein eigener
Generator** (falls er besser wird → einfach umstecken, Rest bleibt gleich; Tripo = Fallback). Eine selbst
geschriebene **Pipeline** normalisiert jedes Teil automatisch auf die Specs aus Abschnitt 16 (Palette,
Poly-Budget/LOD, Collider, Pivot/Skala) und trägt es in einen **Teile-Katalog** (Daten) ein → eine
kohärente, wiederverwendbare Bibliothek.

**Schicht 2 — Welt-/Content-Generator (selbstgebaut, prozedural, datengetrieben).**
Der eigentliche „Generator": **kit-basht** die Teile aus Schicht 1 zu unendlichem, aber kohärentem Inhalt:
- **Gebäude** aus Rezepten + Tier-Regeln (HQ = Turm+Radar+Banner; Raffinerie = Tanks+Rohre …) — keine 140 Handbilder.
- **Distrikte/Stadt** aus Templates + Regeln (platziert Gebäude, Straßen, Props, Licht, Trümmer) → die
  begehbare Stadt „dresst" sich selbst (sonst müsste man jeden Prop von Hand setzen).
- **Zerstörte Umgebung** (endloser Ödland-Gürtel + Ruinen), **Weltkarte** (Regionen/Biome/Nester/Felder),
  **NPC-Basen je Fraktion** (Marodeure ≠ Junta im Look), optional **Quest/Dialog aus Templates**.

Alles **datengetrieben** (JSON/ScriptableObjects): Teile, Rezepte, Distrikt-Templates, Biome, Fraktionen.
→ **Riesige Varianz bei garantierter Konsistenz** (ein Kit, eine Kamera, ein Licht). *Das* ist der
next-level-Hebel: Content-Masse ohne Handarbeit. Und Schicht 2 ist **quellen-agnostisch** — egal ob Tripo
oder dein Generator die Teile liefert.

**Ausbaustufen (nicht alles auf einmal):** (1) Kit + Prefab-Pipeline → (2) Gebäude-Assembler → (3)
District-Dresser (bestehendes 34×22-Plot + Ödland bestreuen) → (4) Voll-Stadt → (5) Weltkarte → (6) Content.

---

## 18. V1-Abarbeitungsplan (Meilensteine, 4 Spuren)

**Spur A — Generator (Fundament für allen Content):**
- A1 Kit + Normalisierungs-Pipeline (Quelle Tripo/eigener Generator → Palette/Budget/Collider → Katalog)
- A2 Gebäude-Assembler (Rezepte → alle Gebäude/Stufen aus dem Kit)
- A3 District-Dresser (Stadt + Ödland-Rand regelbasiert bestreuen)

**Spur B — Begehbares Spiel:**
- B1 Avatar + Third-Person-Controller + Kamera-Umschalter (Stadt↔Übersicht↔Welt)
- B2 Begehbare Stadt (Kollider, Interaktionspunkte) + **Quick-Access-Radialmenü** (Routine ohne Laufen)
- B3 NPC-Verwalter je Gebäude → öffnen bestehende UIs; Ambiente-NPCs + lebende Kolonie
- B4 Walkaround-Gameplay: Stadt-Events, Erkundungs-Loot, Basis-Verteidigung mitspielen

**Spur C — Solo-Inhalt & Balance:**
- C1 Reine PvP-Schutz-Mechaniken (Schilde/Auto-Schutz/Anfängerschutz) in Solo ruhend schalten — **Zahlen bleiben LEWZ-gleich** (keine Timer/Energie/Kosten-Aufweichung)
- C2 PvE-Kampagne: eskalierende Fraktionen + benannte Boss-Basen (Generator liefert die Varianz)
- C3 Narrativer Faden über NPCs
- C4 Test & Balancing gegen die Kampagne; Feel/Beute/Timer abnehmen

**Spur D — Politur:** Kunst-Qualitäts-Gate (Abschnitt 16) durchsetzen, Audio, Regen/Blitz, Feedback → V1 „store-nah".

> Danach (V1+): Notfallzelt, sichtbares Live-Multiplayer (Netcode) + **Rückkehr der PvP-Friktion**, Rallies/Allianz-Tiefe.

---

## 19. MAX-OUT — implementierungsfertige System-Spezifikation

> Der 4X-Kern ist ~90 % fertig. Diese Systeme heben es auf „maxed" — **additiv** (verändern das getunte
> Balancing NICHT). Alle server-seitig in `config.ts`/`state.ts`/`rpcs.ts`, je node-testbar. Reihenfolge =
> Umsetzungsreihenfolge. Danach bleibt nur noch die **Optik**.

> **✅ STATUS — Server komplett „maxed out".** S1–S9 sind **implementiert, node-getestet und auf GitHub
> gepusht** (Commits S1 8acea17 … S9 c3aee15). tsc-Build grün, alle 9 Test-Suites bestehen. **Offen bleibt
> nur noch die optische/Client-Umsetzung** (Avatar-Walkaround, UIs für die neuen Systeme, Tripo-Assets).
> Neue RPCs: `campaign_attack`, `story_claim`, `city_event_choose`, `explore_claim`, `hero_equip`.
> Neue `get_state`-Felder: `population`/`morale`/`colonyCap`, `campaign`, `story`, `npcs`, `cityEvent`,
> `explore`, `zombieMatchup`/`counterTriangle`, `heroGear` (+ `gear` je Held), `incomingRaid`, Doktrin-Flags
> (`doctrine`/`locked`). Alle additiv — das getunte LEWZ-Baseline-Balancing (Timer/Kosten/Energie) ist unverändert.

**S1 — Kolonie / Bevölkerung / Moral (die Seele).** *Additiv, kein Balance-Risiko.*
- State: `population`, `morale` (0–100).
- Formel: `popCap = Σ Wohnhaus-Level · 10`; `popUpkeep = population · 2 Nahrung/h`; Moral steigt bei
  Nahrungsüberschuss + niedriger Auslastung, sinkt bei Hunger/Überbelegung. `moraleProdMult = 0.8 … 1.15`.
- Wirkt: leichter Produktions-/Ausbildungs-Modifikator (kappt bei ±15 %). Sichtbar als laufende Überlebende.
- RPC: erweitert `get_state` (readonly Anzeige). Node-Test: Moral-Kurve über Zeit.

**S2 — PvE-Kampagne + Fraktionen (der Solo-Motor).** *Additiv, neuer PvE-Track.*
- Config: `FACTIONS = { marauders, cult, junta }` je mit `statMult`, `lootMult`, `look`; `CAMPAIGN = [chapter…]`
  je `{ id, faction, targetLevel, bossLevel, unlock: prevChapterDone, reward }`. Boss-Basis = `npcBaseForce
  ·statMult`.
- State: `campaign: { chapter, bossesDone[] }`.
- RPCs: `campaign_state`, `campaign_attack(chapterId)` (nutzt bestehende `resolveBattle` mit Fraktions-Mult).
- Node-Test: Kapitel-Freischaltkette + Boss-Macht vs Spielerarmee.

**S3 — Quest- & Dialog-System (NPC-Gespräche).** *Additiv.*
- Config: `DIALOGUES` je NPC (Baum: Knoten → Optionen → Folgeknoten/Aktion); `QUEST_LINE` (Story-Quests mit
  `trigger`, `condition`, `reward`, `nextQuest`).
- State: `story: { activeQuests[], doneQuests[], dialogueFlags{} }`.
- RPCs: `dialogue_get(npcId)`, `dialogue_choose(npcId,nodeId,optionId)`, `quest_claim(id)`.
- Node-Test: Quest-Zustandsmaschine (trigger→condition→reward→next).

**S4 — Stadt-Events (belebte Welt).** *Additiv.*
- Config: `CITY_EVENTS` (Pool: `{ id, weight, prompt, choices:[{label,outcome}] }` — Überlebender/Saboteur/
  Händler/Feuer).
- State: `cityEvent: { id, spawnedUnix } | null`; Spawn-Kadenz (deterministisch aus Zeit, ~alle 20–40 min bei Aktivität).
- RPCs: `city_event_get`, `city_event_choose(id,choiceId)` → Outcome (Loot/Moral/Truppen/Risiko).
- Node-Test: Spawn-Kadenz + Outcome-Anwendung.

**S5 — Erkundungs-Loot (Walkaround-Belohnung).** *Additiv.*
- Config: `EXPLORE_SPOTS` (Ruinen-Hotspots, Reward-Tabelle, Cooldown).
- State: `explored: { [spotId]: lastUnix }`.
- RPC: `explore_claim(spotId)` (Cooldown-geprüft) → Rohstoffe/Items/Baupläne.
- Node-Test: Cooldown + Reward-Roll.

**S6 — Kampf-Konter-Dreieck (taktische Tiefe).** *Balance-Änderung — vorsichtig, gut testen.*
- Regel: Schützen > Miliz > Fahrzeug > Schützen. Enemy-Klassenprofil: Zombie = „Miliz-artig" (Tank),
  NPC-Basis-Garnison = gemischt, Befestigung = neutral.
- Formel: in `armyForce`/`resolveBattle` je Phase ein `matchupMult` (z. B. ×1.15 im Vorteil, ×0.87 im
  Nachteil) auf die Offense der jeweiligen Klasse. Vorhersage (`battleMight`) muss den Mult mitrechnen,
  damit ✓/✗ stimmt.
- Node-Test: alle 3 Matchups + gemischte Armeen; sicherstellen, dass die bestehende Tier-Progression intakt bleibt.

**S7 — Helden-Tiefe.** *Additiv (Helden haben schon Level 1–10).*
- Config: pro Held `skillTree` (Freischaltung je Stern) + `equipSlots` (Waffe/Rüstung/Relikt aus Splittern
  craftbar); `HERO_SHARDS` (aus Kampagne/Events).
- State: `heroes[id].skills[]`, `heroes[id].equip{}`, `s.heroShards{}`.
- RPCs: `hero_unlock_skill`, `hero_equip`. Node-Test: Bonus-Stacking bleibt gedeckelt.

**S8 — Forschungs-Verzweigung.** *Additiv (erweitert die 12 Techs).*
- Config: neue Techs + `RESEARCH_SCHOOLS` mit gegenseitig ausschließenden Endknoten (Angriff- vs Verteidigungs-
  Doktrin) → Build-Identität.
- State: nutzt bestehendes `research{}`. RPC: bestehendes `research`. Node-Test: Exklusiv-Sperren.

**S9 — Spielbare Basis-Verteidigung.** *Server additiv, Rest = Optik/Client.*
- Server: geskriptete Fraktions-Raids auf die Spielerbasis (`incomingRaid: { faction, level, arriveUnix }`),
  Auflösung über bestehende `resolvePvp` gegen die NPC-Fraktion. Vorwarnzeit → der Spieler kann Fallen/Buffs
  setzen (mitspielen). RPC: `raid_status`, `raid_prepare`. Node-Test: Raid-Auflösung + Mauer/Fallen-Wirkung.

**Umsetzungsreihenfolge:** S1 → S2 → S3 → S4 → S5 (die sicheren additiven zuerst, geben sofort Walkaround-
Inhalt) → dann S6/S7/S8 (Tiefe) → S9 (bindet alles zusammen). Jedes System: implementieren → node-testen →
committen+pushen → als erledigt markieren.

---

*Quelle aller Zahlen: `Codebereich/GustavosGame.Nakama/config.ts` (+ `state.ts`, `rpcs.ts`) — der
deployte, server-autoritative Stand. Ändert sich die Balance im Server, ist der Server maßgeblich.*
