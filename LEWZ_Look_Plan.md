# Plan: LEWZ-Optik-System nachbauen (Apocalypse Rising)

Ziel: den **Look** von Last Empire War Z erreichen — nicht durch Einzel-Tweaks, sondern indem wir
sein **Optik-System** (die Ebenen, aus denen der Look entsteht) übernehmen und nur thematisch umfärben.

---

## 1. Woraus LEWZ' Look wirklich besteht (die 6 Ebenen)

Von unten nach oben — **die Reihenfolge ist auch die Wichtigkeit**:

1. **Basis-Plattform / Fundament**
   Die Basis steht auf einer gestalteten, erhöhten **Terrasse** mit Stützmauern/Böschung am Rand.
   Kein flacher Boden — ein designtes „Podest", auf dem die ganze Stadt sitzt.

2. **Gepflasterter Innenhof + Bau-Pad-Raster** ← *das ist der Kern*
   Der Bauplatz ist ein **gepflasterter Hof** mit einem **dichten, regelmäßigen Raster** aus
   iso-rautenförmigen **Bau-Pads**. Jedes Pad hat einen klaren Rahmen/Bordüre, leicht vertieft,
   mit Eck-Markern; leere Pads zeigen einen Fundament-/„+"-Marker. Die Pads **grenzen aneinander /
   sind über Wege verbunden** — keine isolierten Platten in einer Wiese.

3. **Perimeter: Mauer + Böschung + Tor**
   Ein gestalteter Festungsring fasst den Hof ein (Mauer, Türme, Tor, Terrassen-Böschung nach außen).

4. **Gebäude bündig auf den Pads**
   Detaillierte (vorgerenderte) Iso-Gebäude, die ihr Pad **exakt ausfüllen** und flach aufsitzen.
   → Haben wir jetzt (ChatGPT-Art). Nur Grounding/Skalierung müssen aufs Pad passen.

5. **Deko-Schicht**
   Straßen/Wege zwischen den Pads, Bäume, Wracks/Props, Wasser/Brunnen, Banner, Event-Deko,
   Level-Fahnen/Sterne über Gebäuden.

6. **Atmosphäre/Licht**
   Reiches, **lesbares** Licht. LEWZ ist hell genug, dass Boden, Pads und Gebäude klar lesbar sind.

---

## 2. Wo wir stehen (Gap-Analyse)

| Ebene | LEWZ | Wir aktuell | Lücke |
|---|---|---|---|
| Plattform | Gestaltete Terrasse | flache grüne Wiese | **groß** |
| Hof + Pads | Gepflastertes dichtes Raster, gerahmt | isolierte dunkle Rauten mit Lücken | **groß** |
| Perimeter | Mauer + Böschung + Tor | einfache Mauer | mittel |
| Gebäude | vorgerendert, bündig | ChatGPT-Art (gut), sitzt aber nicht bündig | klein (Grounding) |
| Deko | Straßen, Bäume, Wasser, Banner | tote Bäume, wenige Props | mittel |
| Licht | hell, lesbar | dunkel, Regen | mittel (Thema-Entscheidung) |

**Fazit:** Unsere Gebäude sind okay — der Look-Unterschied kommt fast komplett aus **Ebene 1+2**
(Plattform + gepflastertes Pad-Raster) und **Ebene 3** (Perimeter). Da setzen wir zuerst an.

---

## 3. Der Plan (phasenweise, priorisiert)

### PHASE 0/1 — DAS BASIS-SZENENBILD als Fundament  ★★★  (der eigentliche Kern)
Erkenntnis: LEWZ baut NICHT aus Einzelkacheln, sondern hat **ein großes, gestaltetes Basis-Hintergrundbild**,
auf dem alles sitzt. Das ist einfacher UND sieht sofort stimmig aus. **Das ist unser Fundament.**

- **Ein großes Basis-Szenenbild** = die komplette Umgebung in einem Bild: erhöhter, gepflasterter Hof +
  Mauern + Böschung + Straßen + Wasser + Terrain + Deko (Wracks, Zäune, Bäume, Zelte) — **kein Leerraum**.
  Im Zentrum eine **freie, gepflasterte Baufläche mit dezent angedeutetem Pad-Raster**.
- **Gebäude + Einheiten sitzen nur OBEN DRAUF** an Punkten der zentralen Baufläche (unsere flexible Grid
  bleibt erhalten — nur der Untergrund ist jetzt gestaltet statt leere Wiese).
- **Feste Iso-Kamera** (freies Drehen aus/limitiert), damit die eingebackene Perspektive immer passt.
  *Code:* Kamera-Rotation (RMB/Q/E) begrenzen; `BuildGround()` → großes Quad mit dem Szenenbild; die
  isolierten Pad-Boxen entfallen (das Raster ist Teil des Bildes, optional leichte Klick-Highlights).
- **Später Ausbaustufen:** mehrere Basisbilder (z. B. je HQ-Meilenstein), die Stadt „wächst" per Bildwechsel.
- **Asset via ChatGPT:** **1 großes Basis-Szenenbild** (iso, düster-apokalyptisch, hochauflösend) +
  optional 2–3 Ausbaustufen. → `Resources/Ground/base_scene.png` (bzw. `base_scene_t1..t3.png`).
- **Plot-Anker:** wir legen die Pixel-/Weltpositionen der Bauplätze auf dem Bild einmal fest (Mapping
  Server-Gebäude → Anker), dann snappen Gebäude sauber auf die Plätze im Bild.

### PHASE 2 — Perimeter: Mauer + Böschung + Tor  ★★
Ziel: der Hof wirkt eingefasst und erhöht (Podest-Effekt).
- Mauerring aufwerten (Türme, Tor, Zinnen — teils vorhanden in `BuildPerimeter()`).
- **Böschung/Terrasse** nach außen: eine schräge Stützmauer-Kachel rund um den Hof (Podest-Kante).
- Außen die **Aussenwelt** als Backdrop (Ödland/Ruinen), die mit der Böschung verschmilzt.
- **Asset via ChatGPT:** Mauer-Segment, Eckturm, Tor, Böschungs-Kachel (iso, transparent).
  → `Resources/Wall/wall_segment.png`, `wall_tower.png`, `wall_gate.png`, `embankment.png`.

### PHASE 3 — Gebäude bündig aufs Pad  ★★
- **Billboard-Fix** (erledigt: volles Kamera-Billboard → kein Stauchen).
- **Grounding:** ChatGPT-Bilder haben teils gebackenen Boden/Schatten → beim Zuschnitt den Bodenrand
  sauber entfernen, Auflagepunkt = echte Gebäudebasis, damit es bündig aufs Pad sitzt.
- **Skalierung:** Gebäude füllt sein Pad exakt (Faktor/GrowScale final justieren).
  *Code:* `BuildSpriteVisual()` Skalierung + Pivot; ggf. Zuschnitt-Skript nachschärfen.

### PHASE 4 — Deko-Schicht  ★
- Bäume (lebendig statt nur tot), Wracks, Fässer, Wasser/Brunnen, Banner, String-Lights.
- **Level-Fahnen/Sterne** über Gebäuden wie LEWZ (statt nur nackter Zahl).
  *Code:* `BuildEnvironment()`, `BuildProps()`, `DrawFlagNum()`.

### PHASE 5 — Atmosphäre/Licht  ★  (Thema-Entscheidung nötig, siehe unten)
- Reiches, lesbares Licht. Entweder LEWZ-hell (Tag) **oder** düster-apokalyptisch **aber lesbar**
  (heller als jetzt, Regen dezent). Optional Tag/Nacht.

### PHASE 6 — Politur  ★
- Auswahl-Highlight aufs Pad, Bau-/Upgrade-FX, Hover, Bau-Menü zeigt das Pad-Ghost.

---

## 4. Reihenfolge & wichtigster erster Schritt

**Zuerst PHASE 1** — das ist 80 % des Look-Unterschieds. Konkret der allererste Schritt:
1. Ein **gerahmtes Bau-Pad** + eine **gepflasterte Hof-Textur** beschaffen (ChatGPT, wie die Gebäude).
2. Boden auf den gepflasterten Hof umstellen und die Pads als dichtes, aneinandergrenzendes Raster legen.
3. Gebäude bündig drauf.

Danach fügt sich alles zusammen wie bei LEWZ, weil die Gebäude dann in einer **gestalteten Umgebung**
stehen statt einzeln in einer Wiese.

---

## 5. Ton-Entscheidung — GETROFFEN: düster bleiben (Nacht/Regen)

Wir übernehmen **LEWZ' STRUKTUR** (Hof + Pad-Raster + Böschung + Deko), bleiben aber beim
**düster-apokalyptischen Nacht/Regen-Ton**. Wichtige Auflage: **Lesbarkeit** — dunkler, verwitterter
Beton, ABER mit klaren Kanten/Kontrast (leuchtende Pad-Bordüren, warme Fenster, dezente Emissive-Marker),
damit der Look nicht wieder im Schwarz verschwindet. Regen bleibt dezent (bereits reduziert).

---

## 6a. FINALISIERTE Zonen & Pad-Zahlen (verbindlich)

Insgesamt **46 Bau-Pads** + eine Armee-Aufstellungsfläche:

| Zone | Pads | Inhalt |
|---|---|---|
| **Verwaltung/Kommando** | 10 | HQ, Labor, Botschaft, Lager, Lazarett, Kaserne, Schießstand, Fahrzeugdepot (8) + 2 Reserve |
| **Ressourcen** | 24 | 6× Farm, 6× Sägewerk, 6× Stahlwerk, 6× Raffinerie (4 Untergruppen à 6) |
| **Notfallzelte** | 6 | Notfallzelt (NEU) – erhöht Lazarett-Kapazität + senkt Heilzeit (mehrfach bis 6) |
| **Häuser** | 6 | Wohnhaus – erhöht Ausbildungskapazität (mehrfach bis 6) |
| **Armee-Aufstellung** | – | Formationsfläche: zeigt Truppen (Miliz/Schützen/Fahrzeuge) nach Bestand (wie LEWZ) |

**Umsetzungs-Konsequenzen:**
- **Neues Gebäude „Notfallzelt" (EmergencyTent)** – server-seitig analog zum Wohnhaus (mehrfach, +Lazarett-
  Kapazität, −Heilzeit). Eigenes Art-Asset später (`Buildings2D/EmergencyTent.png`).
- **Pads werden im CODE platziert**, nicht ins Basisbild gemalt (46 exakte Pads kann ChatGPT nicht treffen).
  Das Basisbild liefert nur die **Zonen-Umgebung** (Böden/Deko/Mauer/Straßen/Wasser/Armee-Fläche);
  Pads + Gebäude + Truppen-Formationen setzt der Code exakt pro Zone.
- **Feste Zonen-Zuordnung** je Gebäudetyp (Militär-Pads bekommen Truppengebäude etc.).

## 6b. Zusätzliche Erkenntnisse (weitere LEWZ-Screenshots)

Diese verschärfen/ergänzen den Plan:

- **NULL Leerraum** — das ist der Hauptunterschied. LEWZ füllt JEDEN Fleck: Straßen, Wracks, Zelte,
  Fässer, Zäune, Kisten, Bäume, Stacheldraht, Wasser. Unsere leere grüne Fläche killt den Look.
  → **Deko-Dichte massiv hoch** (aus Phase 4 wird ein Kern-Punkt, nicht „nice-to-have").
- **Einheiten auf der Map** — Truppen stehen/marschieren in **Formationen** neben ihren Gebäuden
  (Basketballplatz voller Miliz, Reihen von Schützen/Fahrzeugen). Macht die Basis lebendig.
  → **Neue Phase 4b: Einheiten-Anzeige** (Formation je Truppengebäude, Anzahl ~ Garnison). Passt zu
  deinen geplanten „laufenden 2D-Unit-Models".
- **Straßen als Struktur** — Asphaltstraßen mit Mittellinie durchziehen die Basis (Autos fahren sogar).
  → Straßen aufwerten und als Layout-Rückgrat nutzen (nicht nur schmale Pfade).
- **Wasser + Böschung** — Fluss/Graben + massive Staumauer als erhöhende Kulisse.
  → In Phase 2 (Perimeter/Böschung) + Aussenwelt einplanen.
- **Umherlaufende NPCs/Zombies** in Basis & Welt → **Phase 4c: Ambient-NPCs** (ein paar wandernde Zombies).
- **Ressourcengebäude mit eigenem Look** (Gewächshaus-Farm, Öl-Pumpjack) — haben wir via ChatGPT bereits.
- **Weltkarte** ist eine eigene reiche Terrain-Ebene (Basen als Knoten, Level-Tags, Schild-Blasen,
  Marsch-Linien) → eigener späterer Block „Weltkarte-Look".

**Neue Prioritäten-Reihenfolge:**
1. Phase 1 (Hof + Pad-Raster) — Fundament.
2. **Deko-Dichte + Straßen + Einheiten-Formationen** (killt den Leerraum → 2. großer Hebel).
3. Phase 2 (Perimeter/Böschung/Wasser).
4. Ambient-NPCs, Politur, später Weltkarte.

## 6. Was wir via ChatGPT generieren (analog zu den Gebäuden)
- `Resources/Ground/build_pad.png` — leeres iso Bau-Pad, gerahmt, gepflastert, transparent.
- `Resources/Ground/courtyard.png` — tileable Hof-Boden (Beton/Kopfstein, verwittert).
- `Resources/Wall/{wall_segment,wall_tower,wall_gate,embankment}.png` — Perimeter-Teile, iso, transparent.
- (später) Deko: `Resources/Deco/{tree,wreck,barrel,water,banner}.png`.

Für jedes gilt: **derselbe Iso-Winkel** wie die Gebäude (30° von der vorderen Ecke), transparent,
Auflagepunkt unten-mittig — dann passt alles zusammen.
