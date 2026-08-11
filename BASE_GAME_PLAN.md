# Apocalypse Rising — Base-Game Plan (In-Base zuerst)

> **Ziel:** Die **In-Base-Ansicht zu 100 % fertigstellen** (Gebäude, Optik, UI, Produktion, Forschung) —
> erst dann Außen-Ansicht (State-/World-Map), danach Events.
> **Qualität:** LEWZ optisch **übertreffen**. Assets: kostenlos (CC0) **und** kommerziell verkaufbar.
> **Regel:** Kein weiterer Code, bis dieser Plan perfekt ist.

---

## 1. LAYOUT — das Kachel-System (feste Werte!)

**Ansatz: echte 3D-Szene** mit orthografischer Iso-Kamera (beschlossen, siehe TECH_ANALYSIS). Dadurch ist
kachel-genaues Platzieren **by design exakt** — kein Pixel-Skalieren, kein Raten mehr.

**Grid-Norm (feste Werte):**
| Größe | Wert |
|-------|------|
| Zelle (Kachel) | **1 × 1 Welt-Einheit** (flache XZ-Ebene) |
| Grid | **30 × 16 Zellen** (baubare Fläche) |
| Kamera | orthografisch, Iso-Winkel (Rotation X 30°, Y 45°), Zoom über Ortho-Size |

**Zelle → Weltposition:** Zellenmitte `(i, j)` = **`(i + 0.5, 0, j + 0.5)`** Welt-Einheiten (XZ-Ebene, y=0).

**Gebäude-Footprint-Regel:** Gebäude belegt **w × h Zellen**. Das 3D-Modell ist auf **1 Zelle = 1×1 Einheit**
normiert; ein w×h-Gebäude wird auf **w×h Einheiten** skaliert und in die **Mitte seiner Zellen** gesetzt.
Snapping ist exakt (ganzzahlige Zellen) — endgültige Lösung des Größen-Problems.

| Footprint | Belegt | für |
|-----------|--------|-----|
| 2 × 2 | 4 Zellen | Ressourcengebäude |
| 2 × 3 | 6 Zellen | Botschaft |
| 3 × 3 | 9 Zellen | Labor/Kaserne/Lazarett/Lager |
| 4 × 4 | 16 Zellen | **Kommandozentrale (dominant)** |

**Tiefensortierung:** echte 3D-Position (kein manuelles sortingOrder). **Platzierung:** Funktion links, Mauer Mitte,
Ressourcen rechts (mehrfach). Genaue Zell-Koordinaten siehe Abschnitt 3.

---

## 2. DESIGN — Optik, die mit dem Hintergrund verschmilzt

Weg von der „schwebenden Platte". Die Basis ist Teil einer **Endzeit-Umgebung** (wie LEWZ), in Ebenen:

1. **Fernhintergrund** — zerstörte Stadt-Skyline, Rauch, Himmel (leichter Parallax beim Pan).
2. **Umgebung** — Ruinen, kaputte Straßen, Trümmer, Ödland **rund um die baubare Fläche**; die Kanten des
   Grids **verlaufen weich** in die Umgebung (kein harter Plattform-Rand).
3. **Baubare Kachelfläche** — dezentes Raster (nur leichte Linien/Textur), verschmilzt mit dem Boden.
4. **Gebäude** — kachel-exakt (Abschnitt 1).
5. **FX** — Auswahl-Marker, Bau-Fortschritt, Rauch, kleine Partikel bei Aktionen.

**Stil:** gedeckte Endzeit-Palette (Grau/Ölgrün/Rost + Warn-Akzente), sauber & lesbar (nicht matschig).
**LEWZ übertreffen durch:** einheitlichere Kunst, weiche Animationen (Bau/Truppen), **Tag-/Nachtwechsel**,
Wetter-FX (Regen/Nebel), Partikel-Feedback, flüssiges Pan/Zoom.

**Asset-Strategie (BESCHLOSSEN — Mix, alles CC0/frei + verkaufbar):**
- **Gebäude:** hochwertiger **3D-Iso-Look** (CC0-3D-Modelle, z. B. Meshy, als Iso-Renders in 128×64-Norm exportiert)
  → eindrucksvoller als LEWZ.
- **UI + Umgebung:** **stilisiert & einheitlich** (CC0, z. B. Kenney UI Pack + City/Industrial-Kits) → sauber, lesbar, mobil-freundlich.
- **Eigene** prozedurale Ergänzungen (Trümmer/Rost/Overlays, Grid) — gehören uns.
- Alle Gebäude-Renders auf die **gleiche Kachelnorm (128×64, Footprint = (w+h)·64 px)** exportieren, damit sie exakt sitzen.

---

## 3. GEBÄUDE — Liste (Nutzen, Zone, Footprint, Mehrfach)

**Kern-Gebäude für die fertige In-Base (jetzt):**

| Gebäude | Nutzen | Zone | Footprint | Mehrfach |
|---------|--------|------|-----------|----------|
| **Kommandozentrale (HQ)** | Kern; schaltet alle Gebäude/Level & Limits frei | Kern | **4×4** | nein |
| **Labor** | Forschung (Wirtschaft/Militär/Verteidigung) | Funktion | 3×3 | nein |
| **Kaserne** | Truppen ausbilden | Funktion | 3×3 | nein |
| **Lazarett** | Verwundete heilen | Funktion | 3×3 | nein |
| **Lager** | Rohstoff-Speicher + Plünderschutz | Funktion | 3×3 | nein |
| **Botschaft** | Allianz-Funktionen | Funktion | 2×3 | nein |
| **Mauer** | Verteidigung + Zonentrennung | Trennung | Linie (1×N) | nein |
| **Farm** | Nahrung | Ressource | **2×2** | **ja** (HQ-Limit) |
| **Sägewerk** | Material | Ressource | **2×2** | **ja** |
| **Stahlwerk** | Stahl | Ressource | **2×2** | **ja** |
| **Raffinerie** | Treibstoff | Ressource | **2×2** | **ja** |

**Später (nach Kern, noch In-Base):** Türme (2×2, ab HQ7), Radar (2×2), Combat Reserve (3×3, HQ24),
Klon-Labor (2×2), Event-Center (2×2).

**Konkrete Start-Platzierung (Kachel i,j = obere Ecke):** wird beim Umsetzen final gesetzt, Regel:
Funktion i≈2–13, Mauer i≈14–15, Ressourcen i≈17–28; überlappungsfrei mit 1 Kachel Abstand.

---

## 4. LEVEL — Ausbaustufen, Dauer, Freischaltung

- **HQ gated alles:** Jedes andere Gebäude kann max. bis HQ-Level. HQ-Upgrade schaltet neue Gebäude,
  höhere Truppen-/Forschungslimits und mehr Ressourcengebäude frei.
- **Stufen 1–30** pro Gebäude.
- **Kosten** steigen exponentiell: `Basiskosten × 1.45^(Level-1)` (bereits im Backend).
- **Dauer** steigt: `Basiszeit × 1.35^(Level-1)`, reduziert durch Forschung/VIP/Beschleuniger.
- **Ressourcengebäude-Limit:** `min(6, 1 + HQ/2)` je Typ (bereits im Backend, getestet).
- **Freischalt-Meilensteine (Beispiele):** Mauer/Türme ab HQ7, Combat Reserve ab HQ24.
- **Bau-Queue:** 1 Bauplatz (später per VIP/Item erweiterbar), Timer sichtbar über dem Gebäude.

*(Backend-Logik existiert bereits — hier geht es ums Anzeigen/Balancing im Client.)*

---

## 5. RESSOURCEN — Arten, Produktion, Lager

**5 Rohstoffe:** Nahrung, Material, Stahl, Treibstoff, **Gold** (Premium — nur über Events, nie kaufbar).

- **Produktion:** je Ressourcengebäude & Level, summiert über alle gleichen Gebäude; offline weiterlaufend
  (server-autoritativ, Hochrechnung aus Zeitstempel). Boni durch Forschung/VIP/Helden/Buffs.
- **Lager (Warehouse):** Kapazität steigt mit Level; **schützt** Rohstoffe bis zur Kapazität vor Plünderung,
  Überschuss ist raidbar.
- **Verbrauch:** Bau/Upgrade, Truppen-Ausbildung, Forschung, Heilung.
- **Anzeige:** obere Rohstoffleiste mit Icons + Produktionsrate/h.

*(Backend fertig; Client zeigt an.)*

---

## 6. UI — HUD & Menüs (LEWZ-Layout, sauberer)

**HUD (über der 2D-Welt, uGUI-Canvas):**
- **Oben:** Rohstoffleiste (5 Icons + Werte), links Spieler-Profil (Avatar, Name, Macht, VIP), rechts Einstellungen.
- **Links (vertikal):** Events, Quests, Post.
- **Rechts (vertikal):** Basar (Shop), Allianz, Helden, Inventar, Forschung.
- **Unten:** Chat-Zeile, großer **„WELT"-Button** (später Außen-Ansicht), Schnellaktionen.

**Gebäude antippen →** Bottom-Sheet-Panel: Name, Level, Produktion/Wirkung, **Ausbauen** (Kosten+Zeit),
**Beschleunigen**, gebäudespezifisch (Kaserne→Truppen, Lazarett→Heilen, Labor→Forschung, Botschaft→Allianz,
Ressource→„Weiteres bauen").

**Menüs (Panels):** Forschung (3 Zweige), Helden (Splitter/Level), Inventar (benutzen), Quests (Tages/Haupt/Woche),
Allianz (gründen/beitreten/Mitglieder), Event-Basar (Tokens ausgeben).

**Feedback/Politur:** Timer-Balken über Gebäuden, Auswahl-Rahmen, Toast-Meldungen, sanfte Übergänge.

---

## Umsetzungs-Reihenfolge (bis In-Base 100 %)

1. **Layout-Norm festnageln** (Kachel 128×64, PPU 128, Footprint-Regel) — im Code + Assets.
2. **Design-Grundlage:** Umgebung/Hintergrund, Grid verschmilzt, Kamera-Bounds.
3. **Gebäude-Assets** (CC0-Set, kachel-exakt) einbauen, alle Kern-Gebäude platziert.
4. **Server-Daten** rein: echte Gebäude/Level, Antippen → Panel.
5. **HUD (uGUI)** + alle Menüs in Qualität.
6. **Produktion/Level/Forschung** vollständig sichtbar & bedienbar.
7. **Politur** (Timer, FX, Animation, Tag/Nacht) → **Abnahme: In-Base fertig.**
8. Danach: Außen-Ansicht → Events.

---

## Asset-Quellen (CC0 — frei + verkaufbar)

- **Kenney** — kenney.nl (alles CC0): UI Pack, Isometric Tiles Buildings, Isometric City, City Kit (Industrial)
- **itch.io** — CC0 + Isometric getaggte Packs (Town/Roof/Floor Tiles)
- **OpenGameArt** — CC0-Isometric-Sammlungen
- **Meshy** — CC0 isometrische 3D-Modelle (als Renders nutzbar) für hochwertige, einzigartige Gebäude

Sources: [12 Best Free 2D Asset Sources](https://makegameswithai.com/blog/2-d-game-assets-free/) · [itch.io CC0 Isometric](https://itch.io/game-assets/assets-cc0/tag-isometric) · [OpenGameArt CC0 Isometric](https://opengameart.org/content/cc0-isometric) · [Kenney UI Pack](https://kenney.nl/assets/ui-pack) · [Kenney Isometric Tiles Buildings](https://kenney.nl/assets/isometric-tiles-buildings) · [Meshy Isometric](https://www.meshy.ai/tags/isometric)
