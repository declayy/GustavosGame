# APOCALYPTIC RISING — ASSET-BIBEL (Generator-Spezifikation)

> **Neueste Nutzerkorrektur – Produktion nach Stufen statt nach Gebäuden:** Zuerst alle Gebäudetypen auf Optikstufe 1, bei gemeinsamem Winkel und Weltmaßstab prüfen, erst danach Stufe 2 für alle Typen. Das HQ ist schon ab Stufe 1 der größte und mächtigste Bau. Die höheren HQ-Konzepte sind vorerst nur Referenzen. Projektionsvorgabe und vollständige erste Produktionsliste: `art/production/projection-v1/`. Bisherige frei generierte Bilder sind nicht winkelgeprüft. Zehn Optikstufen für 30 Spiellevel bleiben bestehen.

> **Aktueller Produktionsstand, 28.08.2026 – Vorrang vor den historischen Vorgaben unten:** Die neue HQ-Auswahl liegt in `art/concepts/headquarters-series-v6/`. Stufen 1–5 haben eine kräftigere Grundform; Stufen 6–10 wurden aus v5 übernommen. Nur die v4-Endstufe ist gestalterisch bestätigt. Alle zehn Bilder bleiben Konzepte mit dunklem Hintergrund, ohne Laufzeitfreigabe. Die verbindliche Nutzerkorrektur lautet: HQ schon am Anfang dominant, jeder andere Gebäudetyp eigenständig und funktional erkennbar, zehn sichtbare Stufen ohne pauschales Wachstum zu Türmen oder Palästen. Die neuen Themenentwürfe stehen in `docs/art/GEBAEUDE-PROFILE-2026-08-28.md`. Alte Gold-, Höhen- und 3D-Lieferformatregeln sind keine Produktionsvorgabe für diese neue Serie.

## Historie der HQ-Entwürfe

> **HQ-Konzeptserie v5:** Nach Bestätigung der v4-Endstufe liegen zehn ausgewählte Hauptquartier-Konzepte für Level 1–30 in `art/concepts/headquarters-series-v5/`. `comparison.html` zeigt die Reihe, `manifest.json` ordnet die Dateien zu. Stufen 8 und 9 verwenden jeweils einen korrigierten zweiten Entwurf. Dies sind Bilder auf dunklem Hintergrund, noch keine freigestellten oder im Spiel geprüften Sprites. Verbleibende Ausrichtungsabweichungen sind vor Serienfreigabe zu bereinigen. Andere Gebäudefamilien sind damit nicht fertiggestellt.

> **Aktuellster HQ-Entwurf:** Auf Wunsch nach einer noch mächtigeren höchsten Stufe entstand `art/concepts/headquarters-progression-v4/`. Der höhere gestaffelte Kommandoturm ist ein neuer Stufe-10-Kandidat; seine Gestaltung und Einpassung sind noch nicht abgenommen. Frühere Höhenvorgaben und Entwürfe dienen nur als Entwicklungshistorie, soweit sie dieser Nutzerkorrektur widersprechen.

> **Neueste HQ-Korrektur vom Nutzer:** Das Hauptquartier soll das mächtigste Gebäude der Siedlung sein. Es erhält mehr Breite, Volumen und einen höheren zentralen Kommandobereich als normale Gebäude; die zuvor sehr niedrige HQ-Endstufe ist überholt. Die neueste Interpretation steht in `art/concepts/headquarters-progression-v3/README.md`. Zehn erkennbare Stufen und die feste Baufläche bleiben bestehen. Dies erlaubt keine pauschale Rückkehr zu Goldpalästen oder endlosem Höhenwachstum für alle Gebäudetypen.

> **Aktualisierung 27.08.2026 – Vorrang vor widersprüchlichen Altvorgaben:** Der Nutzer hat sämtliche bisherige Optik als Platzhalter verworfen. Neue Gebäudegrafiken werden für eine feste Kameraperspektive als Sprite-Serie geplant: zehn sichtbare Stufen für Level 1–30, erkennbare Formänderung alle drei Level, unveränderte Baufläche und begrenzte Höhe. Ausbaustufen dürfen nicht automatisch in monumentalen Türmen, Goldzier oder Palästen enden. Die alten Höhen-, Gold- und 3D-Lieferformatvorgaben unten sind deshalb keine gültigen Produktionsaufträge für die neue Sprite-Serie. Die ersten drei Hauptquartier-Konzepte und ihre offenen Prüfungen stehen in `art/concepts/headquarters-progression-v2/README.md`; die Bilder sind noch keine freigegebenen Laufzeit-Assets.

> **Zweck:** Vollständige, hochdetaillierte Aussehensbeschreibung **jedes** Assets im Spiel — Gebäude,
> Props, Charaktere, Gegner, Umgebung, Icons, VFX. Geschrieben als **Generator-Vertrag**: jedes Asset hat
> feste Felder (ID/Datei, Maße, Silhouette, Details, Materialien mit Hex, Emissive, Stufen-Progression,
> Prompt EN). Wer diese Datei abarbeitet, kann die komplette Spielgrafik erzeugen, ohne das Spiel zu kennen.
>
> **Bezugsdokumente:** `APOCALYPTIC_RISING_V1.md` (Design/Systeme, §16 Kunst-Direktion) ·
> `REBUILD_RUNBOOK.md` (Setup). **Alle Namen/Footprints hier stammen 1:1 aus `config.ts` (Server = Wahrheit).**

---

# TEIL A — GLOBALE SPEZIFIKATION (gilt für ALLES)

## A1. Stil-Ziel in einem Satz
**Stilisierter 3D-MMORPG-Look** (*stylized realism*, leicht Richtung Stilisierung) — klare lesbare Formen,
PBR-lite-Materialien, malerische Verwitterung, atmosphärisches Sturm-Nacht-Licht.
**NICHT** Fotorealismus (Tomb Raider). **NICHT** Voxel/Klötzchen (Minecraft). **NICHT** Cartoon-Bunt.
Referenz-Gefühl: *Albion Online · Torchlight · Diablo Immortal (stilisiert) · Last Fortress · Warcraft-Endzeit.*

**Die drei Regeln, die über allem stehen:**
1. **Silhouette first** — jedes Objekt muss als **schwarze Silhouette** eindeutig erkennbar sein.
2. **Ein Lichtmodell** — alle Assets werden im selben Nacht-Sturm-Licht gebaut → sie passen automatisch zusammen.
3. **Lesbarkeit > Detail** — düster, aber niemals matschig. Warme Lichtakzente führen das Auge.

## A2. Verbindliche Farbpalette (Hex — NUR diese Familien verwenden)

**Basis (90 % jeder Oberfläche):**
| Rolle | Hex | Einsatz |
|---|---|---|
| Beton hell | `#6B7079` | Sonnenseiten, obere Flächen |
| Beton mittel | `#4A4F57` | Hauptton Wände |
| Beton dunkel | `#33373D` | Schattenseiten, Sockel |
| Beton-Verfärbung | `#565B62` | Flecken, Ausbesserungen |
| Stahl | `#5A6068` | Träger, Platten, Rohre |
| Stahl dunkel | `#3A3F45` | Tore, Rahmen, Maschinen |
| Rost hell | `#8C5A32` | Kanten, Laufspuren |
| Rost tief | `#6B3F22` | Durchrostung, Nieten |
| Holz alt | `#6A5238` | Balken, Paletten, Bretter |
| Sandsack/Segeltuch | `#7A7053` | Barrikaden, Planen, Zelte |

**Akzente (max. 10 % der Fläche — sparsam, gezielt):**
| Rolle | Hex | Emissive? | Einsatz |
|---|---|---|---|
| Fensterlicht warm | `#FFC978` | **JA** (1.5–3.0) | bewohnte Fenster |
| Lampe/Feuer warm | `#FFB65C` | **JA** (2.0–4.0) | Laternen, Feuertonnen |
| Banner-Rot (Spieler) | `#B3352F` | nein | Fahnen, Stoffbahnen, Streifen |
| Warnrot | `#E0453A` | **JA** (2.0) | Warnleuchten, Gefahr |
| Tech-Blau | `#4FA3D9` | **JA** (2.5) | Labor, Bildschirme, Sensoren |
| Toxisch-Grün | `#7FBF3F` | **JA** (2.5) | Zombies, Kult, Biohazard |
| Gold | `#D4A24C` | nein | nur Stufe 9–10 + VIP |
| Teal (System) | `#36C9C0` | **JA** (2.2) | Auswahl-Marker, UI-Highlights |

**Umgebung:**
| Rolle | Hex |
|---|---|
| Asphalt | `#3B3E42` |
| Ödland-Erde | `#5F553B` |
| Totes Gras/Olive | `#5A5E3A` |
| Sturmnebel | `#3C4450` |
| Mondlicht (Key) | `#8496AD` |
| Nachthimmel | `#2A2F36` |

**VERBOTEN:** reine Sättigung (`#FF0000`, `#00FF00`), Pastelltöne, Neon außer den Emissive-Akzenten oben,
warme braune Gesamtstimmung (das Spiel ist **kühl blaugrau**).

## A3. Weltmaßstab (verbindlich)
- **1 Bau-Kachel = 4,0 m × 4,0 m.** Bau-Plot gesamt = 34 × 22 Kacheln = **136 m × 88 m** (begehbare Stadt).
- **Charakterhöhe = 1,80 m** (Referenz für alles). Proportion **heroisch-realistisch ~7 Kopfhöhen** —
  NICHT chibi, NICHT hyperreal.
- **Türhöhe = 2,2 m · Stockwerkshöhe = 3,2 m · Mauerhöhe = 8,0 m.**
- Ein 3×3-Gebäude ist also **12 m × 12 m** Grundfläche — daneben wirkt der Avatar korrekt klein.

## A4. Technische Asset-Vorgaben
| Punkt | Vorgabe |
|---|---|
| **Format** | GLB (bevorzugt) oder FBX, +Y oben, **−Z = Vorderseite/Kamera** |
| **Pivot** | Gebäude/Props: **Bodenmitte** (0,0,0 = Mittelpunkt der Grundfläche, y=0 = Boden). Charaktere: zwischen den Füßen |
| **Einheiten** | 1 Unit = 1 Meter, Scale 1.0 (kein 0.01-FBX-Import-Fehler) |
| **Poly-Budget** | Gebäude 3.000–15.000 Tris · Charaktere 8.000–20.000 · Props 200–2.000 · Deko-Kleinteile <500 |
| **LOD** | LOD0 100 % · LOD1 50 % · LOD2 25 % (Gebäude ab 5k Tris) |
| **Texturen** | Albedo + Normal + ORM (Occlusion/Roughness/Metallic), 2048² Gebäude, 1024² Props, 2048² Charaktere |
| **Material** | PBR-lite: Roughness 0.55–0.9 (fast alles matt), Metallic nur echtes Metall (0.8–1.0) |
| **Emissive** | separater Kanal, NUR die Akzentfarben aus A2 |
| **Collider** | einfache Box/Convex, separat als `<name>_col` |
| **Nullpunkt** | Modell muss auf y=0 stehen (kein Schweben, kein Versinken) |
| **Naming** | `<Kategorie>_<ID>_t<Tier>.glb` — z. B. `bld_Headquarters_t07.glb`, `prop_barrel_rust.glb`, `char_hero_vega.glb` |

## A5. Verwitterungs-System (auf JEDES Objekt anwenden)
Drei Ebenen, immer in dieser Reihenfolge:
1. **Struktureller Schaden** — Risse, abgeplatzter Beton mit sichtbarem Bewehrungsstahl, verbeulte Bleche, geflickte Löcher.
2. **Laufspuren** — Rost-/Wasserläufer **von oben nach unten** unter jeder Kante, jedem Bolzen, jedem Fenstersims. Ruß über Öffnungen.
3. **Menschliche Reparatur** — Improvisation: aufgeschraubte Blechflicken, Spanngurte, Kabelbäume außen an der Wand, Holzverstrebungen, Planen.

**Verwitterungsgrad sinkt mit der Ausbaustufe:** Stufe 1 = 90 % improvisiert/verrostet → Stufe 10 = 25 %
(gepflegte Festung, aber nie „neu").

## A6. Stufen-System (t1–t10) — gilt für alle 14 Gebäude
Server-Mapping: `tier = floor((level-1)/3)+1` → Gebäudelevel 1–30 ergibt **10 sichtbare Stufen**.
**Regel: Es ist IMMER dasselbe Gebäude, das wächst.** Kernform + Position der Hauptfassade bleiben erkennbar.

| Stufe | Zustand | Höhe | Licht | Merkmal |
|---|---|---|---|---|
| **t1** | improvisierter Anfang, Planen, Holz, viel Rost | 1 Geschoss | 1–2 Fenster | Notbehelf |
| **t2** | erste feste Wand, Blechdach | 1–2 | 3 | Fundament |
| **t3** | solider Bau, Betonsockel | 2 | 5 | erste Struktur |
| **t4** | verstärkt, Eck-Pfeiler, erstes Banner | 2 | 8 | wirkt „richtig" |
| **t5** | ausgebaut, Anbau, Flutlicht | 3 | 12 | Zwischenstufe-Meilenstein |
| **t6** | befestigt, Panzerplatten, Sandsäcke | 3 | 16 | militarisiert |
| **t7** | Turm-/Aufbau-Erweiterung, 2 Banner | 4 | 22 | imposant |
| **t8** | Bastion, schwere Technik, Suchscheinwerfer | 4–5 | 28 | dominant |
| **t9** | monumentale Erweiterung, erste **Gold**-Zier `#D4A24C` | 5 | 35 | prestigeträchtig |
| **t10** | Wahrzeichen: Spitzen, glühender Kern, Gold+Rot, Suchscheinwerfer | 6 | 45+ | Endstufe |

**Empfohlener Generator-Ansatz:** 4 volle Modelle (**t1, t4, t7, t10**) + modulare Aufbauten
(Antennen, Türme, Banner, Panzerplatten, Lichtkränze), die t2/t3, t5/t6, t8/t9 dazwischen erzeugen.

## A7. Prompt-Baustein (vor JEDEN Asset-Prompt setzen)
```
Stylized realistic 3D game asset, post-apocalyptic survivor base, cool blue-grey palette:
weathered concrete (#4A4F57), rusted steel (#5A6068 with #8C5A32 rust streaks), warm glowing
windows (#FFC978), red cloth banners (#B3352F). Muted desaturated, painterly weathering,
rust running downward from every edge. Clean readable silhouette, PBR game-ready, medium poly,
single object, no ground plane, no background, no text, no people.
```

---

# TEIL B — GEBÄUDE (14 + 1 geplant)

*Alle Maße = Grundfläche in Metern (Kachel × 4 m). Höhe = t1 → t10.*

---

## B1. Headquarters — „Kommandozentrale"
`bld_Headquarters_t01..t10` · **Footprint 4×4 Kacheln = 16 m × 16 m** · Höhe **6 m → 34 m** · HQ-Level 1 · einzigartig

**Rolle im Spiel:** Herz der Basis, steht auf dem zentralen Platz. Das **größte und wichtigste** Gebäude —
muss aus jeder Entfernung als Zentrum lesbar sein.

**Silhouette:** Quadratischer, wehrhafter Betonblock mit **mittig aufgesetztem Kommandoturm**. Klare
Vertikale in der Mitte, breite Basis. Symmetrisch zur Vorderfront. Von weitem: **Bunker + Turm + Antennenkrone**.

**Detailelemente:**
- **Basis:** massiver Betonkubus, abgeschrägte Sockelzone (Böschung), umlaufender Wehrgang mit Metallgeländer auf ca. 60 % Höhe.
- **Eingang:** breite Doppel-Stahltür `#3A3F45`, 3 m hoch, mittig an der Vorderfront, darüber ein Sturz mit Basis-Emblem; davor eine kurze Betontreppe (5 Stufen) und zwei Sandsackstellungen.
- **Kommandoturm:** quadratisch, mittig, mit **verglaster Leitwarte** (großes schräges Panoramafenster, warm erleuchtet `#FFC978`, Silhouetten von Karten/Bildschirmen dahinter).
- **Technik:** Funkmasten (2–6 je Stufe), Parabolantennen (Ø 1,5–3 m), rotierendes Radar ab t7, Kabelbäume außen, Klimakästen.
- **Militär:** rote Kriegsbanner `#B3352F` (vertikale Stoffbahnen 1 m × 4 m mit weißem Basis-Emblem), Flutlichtstrahler an den Ecken, ab t6 Panzerplatten aufgeschraubt, ab t8 Suchscheinwerfer (drehbar, sichtbarer Lichtkegel).
- **Charakter-Details:** angeschraubte Blechflicken, eine Wetterfahne, ein Schwarzes Brett mit Papieren neben dem Eingang, Munitionskisten, ein alter Generator mit Auspuffrohr an der Seitenwand.

**Materialien:** Beton `#4A4F57`/`#6B7079` (60 %), Stahlplatten `#5A6068` (25 %), Rost `#8C5A32` (10 %), Stoff-Rot `#B3352F` (5 %). Roughness 0.75, Metallic nur Platten/Türen.

**Emissive:** Leitwarten-Fenster `#FFC978` (Intensität 2.5), Fensterreihen `#FFC978` (1.5), Warnleuchten am Turm `#E0453A` (2.0, blinkend), ab t8 Reaktorkern-Glühen `#FFB65C` (3.5) durch Bodengitter sichtbar.

**Stufen-Progression:**
- **t1** (6 m): einstöckiger Betonbunker, Flachdach, **eine** Antenne, eine rote Fahne an provisorischem Mast, Sandsäcke, 2 kleine Fenster, viel Rost/Planen.
- **t4** (14 m): 2 Geschosse + niedriger Aufsatz, Eck-Strebepfeiler, 3 Antennen + 1 Schüssel, umlaufender Wehrgang, 2 Banner, Flutlicht, 8 Fenster.
- **t7** (24 m): 4 Geschosse, ausgeprägter Kommandoturm mit verglaster Leitwarte, rotierendes Radar, Panzerplatten, Geschützstellungen an 4 Ecken, 4 Banner, 22 Fenster.
- **t10** (34 m): 6 Geschosse + hoher Spitzturm, riesiges Radar-Array + Antennenkrone, **glühender Energiekern** sichtbar, 4 Suchscheinwerfer mit Lichtkegeln, Gold-Zierbänder `#D4A24C` an Traufe und Turmkranz, 6 große Kriegsbanner, 45+ erleuchtete Fenster, Adlerschwingen-artige Dachausleger.

**Prompt (EN):** `Fortified post-apocalyptic command headquarters, square concrete bunker base with central command tower and glazed control room, radio antennas and satellite dishes, rotating radar, floodlights, red war banners, sandbag emplacements, armor plating, glowing warm windows, weathered concrete and rusted steel, symmetrical front facade, stylized realistic game asset`

---

## B2. Farm
`bld_Farm_t01..t10` · **2×2 = 8 m × 8 m** · Höhe **3 m → 11 m** · HQ 1 · **mehrfach baubar (bis 6×)**

**Rolle:** Produziert Nahrung (120/h Basis). Muss von weitem als **„hier wächst was"** lesbar sein.

**Silhouette:** Flaches, breites **Gewächshaus mit Bogendach** + **vertikaler Silo** an einer Ecke + kleines Windrad.
Die Silhouette lebt vom Kontrast: liegende Halle ↔ stehender Silo.

**Detailelemente:**
- **Gewächshaus:** Stahlrohr-Rahmen mit **trüben, teils geflickten Kunststoffplatten** (halbtransparent, milchig `#A8B0A5`, Alpha 0.6). Dahinter erkennbar **Reihen grüner Pflanzen** `#5A7A38` in Hochbeeten.
- **Silo:** Wellblech-Zylinder Ø 2,5 m, Kegeldach, Außenleiter, Rostläufer, aufgemalte Füllstandsmarkierungen.
- **Wasser:** IBC-Tank auf Holzgerüst, Regenrinnen-Provisorium aus Blech, Schläuche über den Boden.
- **Windrad:** kleines Metall-Windrad (4–8 Blätter, Ø 1,5 m) auf 4-m-Gittermast, **drehbar animiert**.
- **Charakter:** Werkzeuge an der Wand (Hacke, Schaufel), Erdsäcke, Schubkarre, Vogelscheuche mit Gasmaske, Wäscheleine, Katzenkorb.
- **Banner:** rote Stoffbahn `#B3352F` mit **weißem Ähren-Symbol**.

**Materialien:** Wellblech `#5A6068` + Rost `#8C5A32` (40 %), Kunststoffplatten milchig (25 %), Holz `#6A5238` (20 %), Pflanzengrün `#5A7A38` (10 %), Stoff (5 %).

**Emissive:** warme Arbeitslampen unter dem Gewächshausdach `#FFB65C` (1.8), ab t6 blasse **Wachstumslampen violett-weiß** `#C8B8FF` (2.0) — der einzige violette Akzent im Spiel.

**Progression:** **t1** ein einzelnes Folientunnel-Beet + Fass. **t4** richtiges Gewächshaus + kleiner Silo + Windrad.
**t7** Doppel-Gewächshaus, großer Silo, Wassertank, Wachstumslampen, Zaun. **t10** Gewächshaus-Komplex über
2 Ebenen, 2 Silos, Bewässerungssystem mit Rohren, Solarpaneele, Gold-Zierleiste an der Traufe, üppige Pflanzenpracht.

**Prompt (EN):** `Post-apocalyptic survivor farm building, arched greenhouse with cloudy patched plastic panels and rows of green crops inside, corrugated metal grain silo with ladder, water tank on wooden frame, small metal windmill, hand tools, red banner with wheat symbol, weathered steel and wood, warm work lamps, stylized realistic game asset`

---

## B3. Sawmill — „Sägewerk"
`bld_Sawmill_t01..t10` · **2×2 = 8 m × 8 m** · Höhe **4 m → 12 m** · HQ 1 · mehrfach

**Silhouette:** Offene Werkhalle mit **Satteldach** + **großes vertikales Kreissägeblatt** (Ø 2–3,5 m,
das Erkennungsmerkmal!) + gestapelte Baumstämme davor.

**Detailelemente:**
- **Sägeblatt:** großes Stahlblatt mit sichtbaren Zähnen, teils rostig, an einer Achse mit Riemenantrieb; **animiert drehend**, Funken bei Kontakt.
- **Halle:** Holzständerwerk `#6A5238` mit Blechdach, eine Seite offen (man sieht die Maschine).
- **Stämme:** Stapel von 6–20 entrindeten Stämmen (Ø 0,4 m), Schnittflächen hell `#B09A72`, mit Spanngurten gesichert.
- **Zubehör:** Sägespäne-Haufen, Bretterstapel, Schubkarre, Kettensägen an der Wand, Ölkanister, ein Baumstumpf als Hackklotz mit Axt.
- **Banner:** rote Bahn mit **weißem Sägeblatt-Symbol**.
- **Rauch/Staub:** feiner Holzstaub-Partikeleffekt.

**Materialien:** Holz `#6A5238` (45 %), Blech/Stahl `#5A6068` (30 %), Rost (15 %), Schnittholz hell `#B09A72` (10 %).

**Emissive:** eine Arbeitsleuchte `#FFB65C` (2.0) über der Säge, Funken-VFX bei Betrieb.

**Progression:** **t1** Handsäge-Bock unter Plane, kleiner Stammstapel. **t4** feste Halle + mittleres
Kreissägeblatt + Riemenantrieb. **t7** Doppelhalle, großes Sägeblatt, Kran-Ausleger zum Stammheben, Förderband.
**t10** Industrie-Sägewerk: 2 Sägeblätter, Portalkran, Förderbänder, Bretterlager, Gold-Zierleiste, Motorhaus mit Auspuff.

**Prompt (EN):** `Post-apocalyptic sawmill, open timber-frame workshop with corrugated metal gable roof, huge vertical circular saw blade with visible teeth and belt drive, stacked debarked logs with straps, sawdust piles, plank stacks, axe in chopping block, chainsaws on wall, red banner with saw blade symbol, weathered wood and rusted steel, stylized realistic game asset`

---

## B4. SteelMill — „Stahlwerk"
`bld_SteelMill_t01..t10` · **2×2 = 8 m × 8 m** · Höhe **6 m → 18 m** · HQ 2 · mehrfach

**Silhouette:** Kompakte Industriehalle mit **zwei ungleich hohen Schloten** (das Erkennungsmerkmal) —
asymmetrisch, dadurch von weitem sofort identifizierbar.

**Detailelemente:**
- **Schlote:** Stahlrohre Ø 1,2 m, verstärkt mit Nietbändern und Abspannseilen, an der Mündung **orange glühend** `#FF8A3C`; darüber aufsteigender Rauch (grau, halbtransparent, animiert).
- **Halle:** genietete Stahlplatten, sichtbare Träger, ein großes **Ofentor** mit orange leuchtendem Spalt — Herzstück.
- **Technik:** Kühlrohre, Druckkessel, Manometer, Ventile, Schlackehaufen `#3A3530`, Erzkarren auf Schmalspurschiene.
- **Material:** gestapelte **Stahlbarren** `#8A9099` mit Glanz, Schrottberg, Zangen und Schmiedewerkzeug.
- **Hitze:** Hitzeflimmer-Effekt über Ofen und Schloten, Funkenflug.
- **Banner:** rote Bahn mit **weißem Barren-Symbol**.

**Materialien:** Stahl dunkel `#3A3F45` (40 %), Stahl `#5A6068` (25 %), starker Rost `#6B3F22` (25 %), Ruß/Schwarz (10 %). Metallic hoch (0.85), Roughness 0.6.

**Emissive:** Ofenspalt `#FF8A3C` (**4.0** — hellste Lichtquelle im Ressourcen-Viertel), Schlotmündungen (3.0), glühende Barren (1.5), Funken.

**Progression:** **t1** Feldschmiede mit Esse und Blasebalg unter Blechdach. **t4** kleine Halle, ein Schlot, Ofentor.
**t7** zwei Schlote, Kran, Schmelztiegel-Kipper, Kühlbecken mit Dampf. **t8+** Hochofen-Anmutung.
**t10** Stahlwerk-Komplex: 3 Schlote, glühender Hochofen, Portalkran, Gießbahn mit fließendem Metall, Gold-Zier.

**Prompt (EN):** `Post-apocalyptic steel mill, riveted industrial hall with two uneven tall smokestacks glowing orange at the top, large furnace door with bright orange glowing gap, cooling pipes and pressure vessels, stacked steel ingots, scrap heap, slag piles, ore cart on rails, smoke and heat haze, red banner with ingot symbol, heavy rust and soot, stylized realistic game asset`

---

## B5. Refinery — „Raffinerie"
`bld_Refinery_t01..t10` · **2×2 = 8 m × 8 m** · Höhe **5 m → 16 m** · HQ 3 · mehrfach

**Silhouette:** **Cluster zylindrischer Tanks** mit gewölbten Deckeln, verbunden durch ein sichtbares
**Rohrgeflecht**, dazu ein kleines Kontrollhaus. Rundformen — der einzige Bau mit dominanten Zylindern.

**Detailelemente:**
- **Tanks:** 2–6 Zylinder (Ø 2–4 m), gewölbte Deckel, Außenleitern, umlaufende Laufstege mit Gitterrost, Rostläufer unter jeder Naht, aufgemalte Gefahrgut-Symbole und Füllstandsstriche.
- **Rohre:** dickes Rohrgeflecht (Ø 20–40 cm) mit Flanschen, Ventilrädern, Manometern; einige Rohre mit **Isolierung und Spanngurten geflickt**, tropfende Verbindungen mit Ölpfützen `#1E1A16` am Boden.
- **Kontrollhaus:** kleiner Betonkubus mit einem erleuchteten Fenster und einer Stahltür.
- **Fackel:** ab t5 ein **Abfackel-Rohr** mit kleiner Dauerflamme oben — starkes Erkennungsmerkmal bei Nacht.
- **Zubehör:** Fasslager `#8C5A32`, Zapfschlauch, Warnschilder „ENTZÜNDLICH", Feuerlöscher, Auffangwanne.
- **Banner:** rote Bahn mit **weißem Kanister-Symbol**.

**Materialien:** verwitterter Tankstahl `#5A6068` mit starken Rostläufern (55 %), Rohre `#3A3F45` (25 %), Beton (10 %), Warngelb-Schwarz-Streifen sparsam (10 %).

**Emissive:** Fackelflamme `#FFB65C` (3.5, flackernd), Kontrollhaus-Fenster `#FFC978` (1.8), rote Warnleuchten `#E0453A` (2.0) an den Tanks.

**Progression:** **t1** zwei Fässer + Handpumpe + Schlauch unter Plane. **t4** ein großer Tank + Rohre + Kontrollhaus.
**t7** vier Tanks, Laufstege, Abfackel-Flamme, Pumpstation. **t10** Raffinerie-Komplex: 6 Tanks, Destillationskolonne
(hohes schmales Rohr, 16 m), Rohrbrücke, 2 Fackeln, Gold-Zierbänder, Tanklaster-Zapfstelle.

**Prompt (EN):** `Post-apocalyptic fuel refinery, cluster of cylindrical storage tanks with domed lids and external ladders and catwalks, thick pipe network with flanges and valve wheels, small concrete control house with lit window, flare stack with small flame, oil drums, oil puddles, hazard markings, red banner with fuel canister symbol, heavy rust streaks, stylized realistic game asset`

---

## B6. Warehouse — „Lager"
`bld_Warehouse_t01..t10` · **3×3 = 12 m × 12 m** · Höhe **5 m → 14 m** · HQ 2 · einzigartig

**Silhouette:** **Breite, flache Halle** mit sanftem Satteldach und einem **großen Rolltor** vorne;
davor/darauf gestapelte **Frachtcontainer** — die Container sind das Erkennungsmerkmal.

**Detailelemente:**
- **Halle:** Wellblechfassade mit vertikaler Profilierung, Betonsockel 1 m, Regenrinne, Oberlichtband im Dach.
- **Rolltor:** breites Segmenttor `#3A3F45` mit horizontalen Rippen, daneben eine Personentür; Ladeplattform mit Rampe und Gummipuffern.
- **Container:** 3–8 Seefrachtcontainer (6 m), gestapelt bis 2 hoch, in **gedeckten** Farben (rostrot `#8C5A32`, olivgrün `#5A6042`, stahlblau `#46586A`), abgeblätterte Aufschriften, Wellblech-Struktur.
- **Ladehof:** Paletten, Kisten mit Schablonenschrift, Fässer, Gabelhubwagen, Netze, Spanngurte, Inventarliste auf Klemmbrett an der Tür.
- **Sicherung:** ab t6 Gitter vor Fenstern, Vorhängeschloss-Kette am Tor, Kamera-Attrappe, Wachtposten-Stand.
- **Banner:** rote Bahn mit **weißem Kisten-Symbol**.

**Materialien:** Wellblech `#5A6068` (45 %), Container-Farbtöne (25 %), Beton `#4A4F57` (20 %), Rost (10 %).

**Emissive:** Torbeleuchtung `#FFB65C` (2.0), Oberlichter schwach `#FFC978` (1.2).

**Progression:** **t1** Bretterverschlag mit Plane, ein paar Kisten. **t4** feste Halle mit Rolltor, 3 Container.
**t7** Doppelhalle, Ladeplattform, 6 Container, Kran-Ausleger. **t10** Logistikzentrum: 3 Tore, Containerburg
(2 Ebenen), Portalkran, Sicherheitszaun, Gold-Zierleiste, Beleuchtungsmasten.

**Prompt (EN):** `Post-apocalyptic warehouse depot, wide corrugated metal hall with gable roof and large segmented roller door, loading dock with ramp, stacked shipping containers in muted rust-red olive and steel-blue, pallets and crates and barrels, cargo nets, security bars, red banner with crate symbol, weathered metal, stylized realistic game asset`

---

## B7. Barracks — „Kaserne"
`bld_Barracks_t01..t10` · **3×3 = 12 m × 12 m** · Höhe **6 m → 18 m** · HQ 3 · einzigartig

**Rolle:** Bildet **Miliz** aus. Muss **militärisch-wehrhaft** wirken (Fort-Charakter).

**Silhouette:** Kompakter Fort-Block mit **Zinnenkranz** auf dem Dach + **Wachturm an einer Ecke**
+ Fahnenmast. Asymmetrie durch den Eckturm.

**Detailelemente:**
- **Baukörper:** Beton mit aufgeschraubten Panzerplatten, schmale Schießscharten-Fenster (hoch/schmal), Betonsockel mit Böschung.
- **Zinnen:** rechteckige Betonzinnen auf der Dachkante, dazwischen Sandsäcke und MG-Stellungen.
- **Wachturm:** quadratisch, 1,5 Geschosse über Dach, offene oberste Ebene mit Geländer, Suchscheinwerfer, eine Wachfigur-Silhouette.
- **Eingang:** verstärkte Doppeltür mit Sandsack-Trichter davor, Stacheldrahtrolle seitlich, Betonpoller.
- **Militärisches Beiwerk:** Waffenständer im Hof, Schießscheiben an der Wand, Ausrüstungshaken mit Helmen und Westen, Munitionskisten gestapelt, Hindernis-/Trainingsbalken, Trittstufen aus Reifen.
- **Banner:** 2 große rote Kriegsbanner `#B3352F` mit **weißen gekreuzten Klingen**, Fahnenmast mit wehender Fahne (Stoffsimulation/animiert).

**Materialien:** Beton `#4A4F57` (40 %), Panzerplatten `#5A6068` (25 %), Sandsäcke `#7A7053` (15 %), Rot-Stoff (10 %), Rost (10 %).

**Emissive:** Schießscharten warm `#FFC978` (1.5), Suchscheinwerfer `#FFB65C` (3.0, Lichtkegel), Feuertonne im Hof (2.5).

**Progression:** **t1** Zeltlager mit Sandsackwall und einem Fahnenmast. **t4** Fort-Block mit Zinnen + kleinem Wachturm.
**t7** großer Fort mit hohem Wachturm, MG-Stellungen, Panzerplatten, Exerzierhof. **t10** Festungs-Kaserne:
Doppelturm, Geschützstellungen, 4 Kriegsbanner, Gold-Zierbänder, Triumphtor-artiger Eingang, Trainingsanlage.

**Prompt (EN):** `Post-apocalyptic military barracks fort, concrete block with armor plating and battlement crenellations on the roof, corner watchtower with searchlight and railing, narrow slit windows glowing warm, reinforced door with sandbag emplacement and razor wire, weapon racks and ammo crates, two large red war banners with crossed blades, flagpole, stylized realistic game asset`

---

## B8. ShootingRange — „Schützenstand"
`bld_ShootingRange_t01..t10` · **3×3 = 12 m × 12 m** · Höhe **5 m → 13 m** · HQ 5 · einzigartig

**Rolle:** Bildet **Schützen** aus. Erkennungsmerkmal: **langgestreckte Schießbahnen + große Zielscheibe**.

**Silhouette:** **Niedrige, langgestreckte** Halle (breiter als hoch — bewusster Kontrast zur Kaserne),
mit **großer runder Zielscheibe auf dem Dach** und offener Front zu den Schießbahnen.

**Detailelemente:**
- **Zielscheibe (Dach):** Ø 3 m, weiß-rote konzentrische Ringe (`#D8D8DC` / `#B3352F`), mit **Einschusslöchern**, leicht schief montiert.
- **Schießbahnen:** 3–6 parallele Bahnen mit **Trennwänden aus Sandsäcken und Blech**, Kugelfang-Erdwall am Ende, Zielscheiben auf Schienen, Hülsen am Boden verstreut.
- **Überdachung:** Wellblech-Pultdach auf Stahlstützen über den Schützenplätzen, Netze gegen Querschläger.
- **Ausrüstung:** Gewehrständer, Munitionskisten, Gehörschutz an Haken, Fernrohr auf Stativ, Trefferliste auf Tafel mit Kreide, Schießmatten.
- **Sicherheit:** rot-weiße Absperrpfosten, Warnschild „SCHIESSBETRIEB", rote Warnleuchte (blinkt bei Betrieb).
- **Banner:** rote Bahn mit **weißem Fadenkreuz-Symbol**.

**Materialien:** Sandsäcke `#7A7053` (30 %), Wellblech `#5A6068` (30 %), Beton (20 %), Holz (10 %), Rot-Weiß-Akzente (10 %).

**Emissive:** Bahnbeleuchtung (Reihe kleiner Lampen) `#FFB65C` (1.8), Warnleuchte `#E0453A` (2.5, blinkend), Mündungsfeuer-VFX bei Betrieb.

**Progression:** **t1** improvisierte Bahn: Sandsäcke, aufgehängte Blechdosen, ein Erdwall. **t4** überdachte
3-Bahn-Anlage + kleine Dachzielscheibe. **t7** 5 Bahnen, Halle mit Waffenkammer, große Zielscheibe, Beobachtungsstand.
**t10** Schießausbildungszentrum: 6 Bahnen, Turm-Beobachtungsstand, bewegliche Zielanlage, Scharfschützen-Plattform, Gold-Zier.

**Prompt (EN):** `Post-apocalyptic shooting range building, long low hall with corrugated lean-to roof over parallel firing lanes separated by sandbag walls, huge round red-and-white target with bullet holes mounted on the roof, earth backstop berm, target rails, rifle racks, scattered shell casings, red warning light, banner with crosshair symbol, stylized realistic game asset`

---

## B9. VehicleDepot — „Fahrzeughalle"
`bld_VehicleDepot_t01..t10` · **3×3 = 12 m × 12 m** · Höhe **6 m → 15 m** · HQ 8 · einzigartig

**Rolle:** Bildet **Fahrzeuge** aus. Erkennungsmerkmal: **Quonset-Bogendach + große Garagentore**.

**Silhouette:** Halbrundes **Tonnendach** (Quonset-Hütte) — die einzige Bogenform unter den Militärgebäuden,
dadurch sofort unterscheidbar. Davor ein **Kranausleger**.

**Detailelemente:**
- **Bogenhalle:** genietete Blechsegmente in Bogenform, Rippenstruktur außen sichtbar, Rostläufer entlang der Rippen.
- **Tore:** 2–3 große Garagentore `#3A3F45` (4 m breit), eines offen mit Blick auf ein **halb zerlegtes Fahrzeug** auf einer Grube; Ölflecken auf dem Vorplatz.
- **Kran:** Stahl-Kranausleger mit Kette und Haken, Motorblock hängend.
- **Werkstatt:** Werkbank mit Werkzeugwand (Schattenrisse der Werkzeuge aufgemalt), Reifenstapel, Fässer, Batterien, Schweißgerät mit Gasflaschen, Hydraulikheber, Ersatzteilregal.
- **Fahrzeugteile:** Achsen, Türen, Stoßstangen an der Wand gelehnt, ein ausgeschlachtetes Wrack seitlich.
- **Beschilderung:** aufgemalte Nummern über den Toren (01, 02, 03), gelb-schwarze Bodenmarkierung.
- **Banner:** rote Bahn mit **weißem Zahnrad-Symbol**.

**Materialien:** Bogenblech `#5A6068` (45 %), Tore/Stahl dunkel `#3A3F45` (20 %), Rost `#8C5A32` (20 %), Beton-Vorplatz (15 %).

**Emissive:** Hallenbeleuchtung durch offenes Tor `#FFC978` (2.2), **Schweißblitz-VFX** blau-weiß `#BFE0FF` (4.0, sporadisch — sehr charaktergebend), Warnleuchte am Kran `#E0453A` (2.0).

**Progression:** **t1** offener Unterstand mit Plane, ein Wrack, Werkzeugkiste. **t4** kleine Bogenhalle, ein Tor, Kran.
**t7** große Halle, 2 Tore, Hydraulikheber, Teilelager. **t10** Fahrzeugwerk: 3 Tore, Portalkran, Prüfstand,
Tankstelle, Fahrzeugpark davor, Gold-Zierbänder.

**Prompt (EN):** `Post-apocalyptic vehicle depot, quonset hut with riveted arched corrugated roof and exposed ribs, large segmented garage doors one open showing half-disassembled truck over a pit, steel crane arm with hanging engine block, tool wall, tire stacks, welding gear with gas bottles, oil stains, painted door numbers, banner with gear symbol, stylized realistic game asset`

---

## B10. Hospital — „Lazarett"
`bld_Hospital_t01..t10` · **3×3 = 12 m × 12 m** · Höhe **6 m → 16 m` · HQ 4 · einzigartig

**Rolle:** Heilt Verwundete. Muss **hell und beruhigend** wirken — der **hellste** Bau der Basis
(bewusster Kontrast zur düsteren Umgebung, Hoffnungssymbol).

**Silhouette:** Sauberer, kubischer Klinikblock mit **großem rotem Kreuz** an der Fassade und einem
**Helipad-Ring** auf dem Dach.

**Detailelemente:**
- **Fassade:** hellerer, geweißelter Beton `#8A8F94` (deutlich heller als alle anderen Gebäude), teils abgeblättert.
- **Rotes Kreuz:** groß (3 m), auf weißem Kreisfeld, an der Vorderfront **und** flach auf dem Dach; leicht verschmutzt/verwaschen.
- **Helipad:** weißer Kreisring mit „H" auf dem Dach, Randbefeuerung (kleine Lampen), Windsack `#E0453A` am Mast (animiert).
- **Eingang:** Doppelschwingtür mit Milchglas, **Triage-Vordach** aus Segeltuch `#7A7053`, Rollstuhlrampe, Tragen davor.
- **Medizinisches Beiwerk:** Sauerstoffflaschen-Batterie an der Außenwand, Medikamentenkisten mit rotem Kreuz, Wäscheleine mit Verbandstoff, Feldbetten unter dem Vordach, Wasserkanister, Desinfektionsstation.
- **Krankenwagen:** ab t5 ein umgebauter Transporter mit rotem Kreuz und Blaulicht neben dem Gebäude.
- **Fenster:** größer und zahlreicher als bei anderen Gebäuden, mit **Vorhängen**, warm erleuchtet.

**Materialien:** heller Beton `#8A8F94` (50 %), Weiß `#D8D8DC` (15 %), Rot `#B3352F` (10 %), Stahl/Rost (15 %), Segeltuch (10 %).

**Emissive:** Fenster warm `#FFC978` (2.2 — heller als andere Gebäude), Helipad-Randlichter `#FFB65C` (2.0),
rotes Kreuz ab t7 **hinterleuchtet** `#E0453A` (2.5) — nachts weithin sichtbares Wahrzeichen.

**Progression:** **t1** Sanitätszelt mit rotem Kreuz auf Segeltuch, 2 Feldbetten. **t4** fester Klinikblock,
Kreuz an der Fassade, Triage-Vordach. **t7** 3 Geschosse, Helipad, Krankenwagen, hinterleuchtetes Kreuz.
**t10** Klinik-Komplex: 4 Geschosse, großes Helipad mit Hubschrauber, Quarantäne-Anbau, Gold-Zier, Gartenhof mit Bänken.

**Prompt (EN):** `Post-apocalyptic field hospital, pale whitewashed concrete clinic block noticeably brighter than surroundings, large red cross on white circle on facade and roof, rooftop helipad with H marking and perimeter lights and windsock, canvas triage awning over double doors, wheelchair ramp, stretchers, oxygen cylinder bank, medical crates, curtained warm-lit windows, stylized realistic game asset`

---

## B11. ResearchLab — „Labor"
`bld_ResearchLab_t01..t10` · **3×3 = 12 m × 12 m** · Höhe **7 m → 20 m** · HQ 6 · einzigartig

**Rolle:** Forschung. Erkennungsmerkmal: **Kuppel + Satellitenschüssel + blaue Technik-Lichter**
(der **einzige** Bau mit tech-blauem Licht → maximale Unterscheidbarkeit).

**Silhouette:** Kubischer Block mit **aufgesetzter Halbkuppel** und **großer Parabolantenne** schräg daneben.

**Detailelemente:**
- **Kuppel:** Halbkugel Ø 5 m aus Segmentplatten mit sichtbaren Nähten, eine Segmentöffnung mit Teleskop-/Sensor-Andeutung, blaue Kantenlichter.
- **Parabolantenne:** Ø 3–6 m, auf Dreibein, drehbar animiert, mit Kabelbaum und Speiseantenne.
- **Fassade:** Beton mit **großen Fensterflächen**, dahinter Regale, Kolben, Bildschirme mit blauem Flimmern; Lüftungsgitter, Kühlrippen, Kabeltrassen außen.
- **Technik:** Sensormasten mit blinkenden blauen Punkten, Wetterstation (Anemometer, dreht sich), Solarpanel-Reihe, Batteriebank, Generator, dicke Kabelstränge, die in den Boden führen.
- **Wissenschaft:** Probenbehälter mit schwach leuchtender Flüssigkeit auf einem Außenregal, Schutzanzüge an Haken, Warnschild „BIOGEFAHR", Tafel mit Kreideformeln neben der Tür.
- **Banner:** rote Bahn mit **weißem Atom-/Molekül-Symbol** (der einzige rote Akzent im blauen Bau).

**Materialien:** Beton `#4A4F57` (40 %), helles Kuppelmetall `#8A9099` (20 %), Glas dunkel-reflektierend (20 %), Stahl/Kabel (20 %).

**Emissive:** **Tech-Blau** `#4FA3D9` (2.5) für Sensoren, Bildschirme, Kuppelkante; Fenster kühlweiß-blau `#BFE0FF` (2.0);
Probenbehälter schwach grünlich `#7FBF3F` (1.5); rote Antennen-Warnleuchte (2.0).

**Progression:** **t1** Bretterbude mit Antenne und ein paar Solarzellen, Kabelchaos. **t4** fester Block,
kleine Kuppel, Schüssel Ø 3 m, blaue Sensoren. **t7** 3 Geschosse, große Kuppel, Antennenfeld, Solarpark.
**t10** Hightech-Komplex: große Observatoriumskuppel mit Öffnungssegment, Schüsselfeld, blau glühender
Reaktor-/Serverraum, Gold-Zier, Blitzableiter mit Lichtbogen-VFX.

**Prompt (EN):** `Post-apocalyptic research laboratory, concrete block with segmented hemispherical dome on top and large parabolic satellite dish on tripod, big windows revealing shelves and flickering blue screens, sensor masts with blinking blue lights, solar panels, thick cable bundles, sample containers with faint glowing liquid, hazmat suits on hooks, chalkboard with formulas, tech-blue emissive accents, stylized realistic game asset`

---

## B12. Embassy — „Botschaft"
`bld_Embassy_t01..t10` · **2×3 = 8 m × 12 m** (rechteckig!) · Höhe **7 m → 18 m** · HQ 7 · einzigartig

**Rolle:** Allianzen. Muss **würdevoll/repräsentativ** wirken — der **einzige** Bau mit klassischer Architektur
(Säulen, Kuppel, Symmetrie). Bewusster Stilbruch = Wiedererkennung.

**Silhouette:** Symmetrischer Bau mit **Säulenportikus** (Vorhalle) und **zentraler Kuppel**,
flankiert von **zwei Fahnenmasten**. Breiter als tief.

**Detailelemente:**
- **Portikus:** 4–6 Rundsäulen `#8A8F94` (teils mit Rissen/Ausbrüchen, eine notdürftig mit Stahlband geflickt), darüber ein Dreiecksgiebel mit verwaschenem Relief.
- **Kuppel:** flache Kuppel Ø 4 m, teils mit Kupfer-Patina-Andeutung `#6B8F82` (der einzige grünliche Metallton), Laterne obenauf.
- **Treppe:** breite Freitreppe (7 Stufen) über die volle Front, Handläufe, roter Läufer (verschlissen `#8C3A34`) in der Mitte.
- **Fahnen:** 2 hohe Masten mit **wehenden Fahnen** (animiert) — eine rot mit Basis-Emblem, eine neutral-weiß (Diplomatie).
- **Repräsentation:** Bronzeplakette neben der Tür, zwei steinerne Wächterfiguren (verwittert, eine ohne Kopf), Laternen auf Sockeln, gepflasterter Vorplatz, Blumenkübel (halb tot).
- **Kontrast:** ein paar improvisierte Elemente (Sandsäcke an einer Ecke, Stacheldraht) zeigen: auch das Prunkgebäude ist Endzeit.

**Materialien:** heller Stein `#8A8F94` (50 %), Beton (20 %), Kupfer-Patina `#6B8F82` (10 %), Stoff Rot/Weiß (10 %), Bronze/Gold (10 %).

**Emissive:** Laternen `#FFB65C` (2.2), Kuppellaterne (2.0), warme Fenster (1.8), ab t8 angestrahlte Fassade.

**Progression:** **t1** Zeltpavillon mit zwei Fahnen und Tisch (Verhandlungsplatz). **t4** kleiner Steinbau
mit 4 Säulen und Treppe. **t7** Portikus + Kuppel + Wächterfiguren. **t10** Palast-Botschaft: große Kuppel,
8 Säulen, Balkon, 4 Fahnen, Gold-Zierbänder, angestrahlte Fassade, Springbrunnen (ohne Wasser).

**Prompt (EN):** `Post-apocalyptic embassy building, dignified symmetrical stone structure with columned portico and triangular pediment, central shallow dome with copper patina, wide front steps with worn red carpet, two tall flagpoles with waving flags, weathered stone guardian statues, bronze plaque, lanterns on pedestals, a few sandbags showing the apocalypse, stylized realistic game asset`

---

## B13. House — „Wohnhaus"
`bld_House_t01..t10` · **2×2 = 8 m × 8 m** · Höhe **5 m → 16 m** · HQ 2 · **mehrfach baubar**

**Rolle:** Beherbergt Überlebende (Bevölkerung/Moral). Muss **warm und bewohnt** wirken — der **menschlichste**
Bau, emotionaler Anker der Stadt.

**Silhouette:** Schmales, mehrstöckiges Wohnhaus mit **steilem Satteldach** und **Schornstein** —
die einzige stark geneigte Dachform → sofort erkennbar.

**Detailelemente:**
- **Fassade:** Mischbauweise — unten Beton/Ziegel, oben **Holzverschalung** `#6A5238`, teils mit Blech geflickt; sichtbare Reparatur-Patchwork-Ästhetik.
- **Dach:** steil (45°), Ziegel/Blech gemischt, einige fehlende Ziegel mit Plane überdeckt, **rauchender Schornstein** (dünner Rauchfaden animiert).
- **Fenster:** unregelmäßig verteilt, **warm erleuchtet** `#FFC978` mit **Vorhängen und Pflanzentöpfen**; einige mit Brettern gesichert, eines mit Rissen und Klebeband.
- **Leben (das Wichtigste!):** **Wäscheleine** mit Kleidung zwischen den Häusern, Blumenkästen mit zähen Pflanzen, Fahrrad an der Wand, Kinderspielzeug, Stuhl mit Decke neben der Tür, Katze auf der Fensterbank, Vogelhäuschen, aufgemalte Kinderzeichnung an der Wand.
- **Anbauten:** Außentreppe zum Obergeschoss, kleiner Balkon mit Geländer, Regentonne, Vordach aus Wellblech.
- **Individualisierung:** 3 Varianten (A/B/C) pro Stufe mit unterschiedlicher Fensteranordnung, Dachneigung und Anbau → nebeneinander gebaut wirkt es wie ein echtes Viertel, nicht wie Klone.

**Materialien:** Holz `#6A5238` (35 %), Beton/Ziegel `#4A4F57` (30 %), Blech/Rost (20 %), Stoff/Textil bunt-gedeckt (15 %).

**Emissive:** Fenster `#FFC978` (**2.5 — das wärmste Licht der Stadt**), Türlaterne `#FFB65C` (2.0),
Schornstein-Glut schwach (1.0).

**Progression:** **t1** Hütte aus Brettern und Planen, ein Fenster, Ofenrohr. **t4** festes 2-Stock-Haus,
Satteldach, Wäscheleine, Blumenkästen. **t7** 3 Stockwerke, Balkon, Außentreppe, viele erleuchtete Fenster.
**t10** Wohnblock: 5 Stockwerke, Dachterrasse mit Garten, Balkone mit Pflanzen, Gold-Zierleiste, Laternen,
Bänke davor — sieht aus wie **Zuhause**.

**Prompt (EN):** `Post-apocalyptic survivor housing, narrow multi-story home with steep gabled roof and smoking chimney, mixed construction concrete base with patched wooden cladding and metal repairs, irregular warm-lit windows with curtains and flower boxes, laundry line with clothes, bicycle against wall, exterior stairs and small balcony, rain barrel, children's drawing on wall, cozy lived-in feeling, stylized realistic game asset`

---

## B14. Wall — „Mauer" (interne District-Trennung, modular)
`bld_Wall_*_t01..t10` · **Modulbreite 4 m (1 Kachel)** · Höhe **4 m → 12 m** · HQ 1 · Trennung der Basisbezirke

**WICHTIG:** Die Mauer ist **kein einzelnes Gebäude**, sondern ein **Modul-Set**, das der Generator als
Bausteine liefern muss. Sie verläuft ausschließlich intern zwischen Funktions- und Versorgungsbezirk;
die Außenkanten bleiben offen:

| Modul | Datei | Beschreibung |
|---|---|---|
| Gerades Segment | `bld_Wall_straight_tXX` | 4 m breit, Wehrgang oben, Zinnen |
| Eckmodul | `bld_Wall_corner_tXX` | 90°-Innenecke, muss nahtlos an gerade Segmente passen |
| **Eckturm** | `bld_Wall_tower_tXX` | optionaler interner Aussichtspunkt, nur an einem Linienende |
| **Torhaus** | `bld_Wall_gate_tXX` | nicht im Untergrund verwendet; Durchgänge bleiben offen |
| Verstärkungspfeiler | `prop_wall_buttress` | schräger Stützpfeiler außen |

**Silhouette (Segment):** Massive Betonmauer mit **leichter Böschung** (unten breiter), oben **Wehrgang mit
Brüstung und Zinnen**, außen Verstärkungspfeiler.

**Detailelemente:**
- **Mauerkörper:** Betonplatten mit sichtbaren Gussfugen und Ankerlöchern, Risse mit sichtbarer Bewehrung, Ausbesserungen aus anderem Material (Container-Wände, Bahnschwellen, Autowracks eingemauert — Endzeit-Charakter!).
- **Wehrgang:** Gitterrost-Laufweg, Metallgeländer, Sandsackstellungen alle 8 m, Munitionskisten, Suchscheinwerfer.
- **Außenseite:** Stacheldrahtrollen an der Krone, **Panzersperren/Igel** davor, angespitzte Pfähle, Warnschilder, Kratzspuren und getrocknete Blutspritzer (subtil!), eingeschlagene Dellen.
- **Innenseite:** Aufgangstreppen alle 20 m, Leitern, aufgemalte Sektorennummern (A1, A2…), Schwarzes Brett, Wasserfässer.
- **Torhaus:** zwei flankierende Türme, Durchfahrt mit **Fallgitter/Schiebetor** aus verschweißten Trägern, Schlagbaum rot-weiß, Wachhäuschen mit Fenster, Scheinwerfer, großes rotes Banner über der Durchfahrt, Straße führt hindurch nach draußen.

**Materialien:** Beton `#4A4F57`/`#33373D` (60 %), Stahl/Gitterrost `#5A6068` (20 %), Rost (10 %), Sandsäcke (5 %), Stacheldraht (5 %).

**Emissive:** Suchscheinwerfer `#FFB65C` (3.5, drehend, sichtbarer Kegel), Wehrgang-Lampen (1.8),
rote Warnleuchten an den Türmen `#E0453A` (2.0, blinkend).

**Progression:** **t1** niedrige Trennpalisade aus Bauzäunen und Sandsäcken (4 m). **t4** durchgehendes
Betonsegment mit Wehrgang (6 m). **t7** verstärkte interne Trennmauer mit Panzerplatten (9 m).
**t10** technische District-Barriere (12 m) mit Sensoren und Suchscheinwerfern; keine Außenringwirkung.

**Prompt (EN):** `Post-apocalyptic fortress wall segment, massive battered concrete wall with visible casting seams and cracks showing rebar, improvised repairs using container walls and embedded car wrecks, top walkway with grating and railing and sandbag positions, crenellations, razor wire coils on the crown, anti-tank hedgehogs and sharpened stakes outside, searchlight, painted sector numbers, modular tileable 4m segment, stylized realistic game asset`

---

## B15. EmergencyTent — „Notfallzelt" *(geplant, noch nicht im Server)*
`bld_EmergencyTent_t01..t10` · **2×2 = 8 m × 8 m** · Höhe **3,5 m → 8 m** · mehrfach

**Silhouette:** Großes **Tonnen-Militärzelt** (Rundbogen) aus Segeltuch mit rotem Kreuz — weiche,
stoffige Form als Kontrast zu allem Harten.

**Detailelemente:** Segeltuchplanen `#7A7053` über Rohrgerüst, sichtbare Nähte, Spannseile mit Heringen,
Zelteingang mit aufgerollter Plane, **rotes Kreuz** auf dem Dach und der Front, Feldbetten mit Decken innen
sichtbar, IV-Ständer, Generator mit Kabel, Wassertank, Sortier-Bänder (Triage) rot/gelb/grün, Fackeln davor.

**Emissive:** Innenbeleuchtung, die durch das Segeltuch **durchscheint** `#FFC978` (2.0 — sehr schöner Effekt),
Generator-Kontrollleuchte, rote Warnlampe.

**Progression:** t1 kleines Zweimannzelt → t10 Zeltdorf mit 3 verbundenen Zelten, festem Boden, Beleuchtungsmasten.

**Prompt (EN):** `Post-apocalyptic emergency medical tent, large canvas barrel-vault military tent on pipe frame with guy ropes, red cross on roof and front, rolled-up entrance flap, field beds and IV stands visible inside, generator with cables, water tank, triage markers, warm light glowing through the canvas, stylized realistic game asset`

---

# TEIL C — BODEN, PLÄTZE, STRASSEN

## C1. Bauplatz (leer) — `ground_plot_2x2 / _3x3 / _4x4 / _2x3`
Zeigt dem Spieler: **hier kann gebaut werden.**
- Flache Betonplatte, 10 cm über dem Straßenniveau, mit **erhabener Bordüre** (8 cm).
- Oberfläche: geglätteter Beton `#565B62` mit Fugenraster (2 m), Rissen, Ölflecken, Pfützen in Vertiefungen.
- **Vier Eckmarkierungen:** aufgemalte gelbe Winkel `#C8A24C` (verblasst, teils abgeschabt).
- In der Mitte ein schwach sichtbares aufgemaltes Symbol des vorgesehenen Gebäudetyps (optional).
- Ein paar Bewehrungsstäbe ragen an den Ecken heraus, kleine Kieshaufen, ein vergessener Eimer.
- **Zustand „im Bau":** Bauzaun-Module, Gerüststangen, Zementmischer, Sandhaufen, Werkzeug, Baustrahler `#FFB65C` (2.5), Absperrband rot-weiß.

## C2. Straßen — `ground_road_straight / _corner / _tjunction / _cross`
- Asphalt `#3B3E42`, 8 m breit (2 Kacheln), mit **Rissnetz, Flicken in anderem Farbton, Schlaglöchern mit Wasser** (spiegelnd).
- **Verblasste gelbe Mittellinie** `#B8A048` (unterbrochen, teils überteert).
- Randsteine, Gullideckel, Kanaldeckel mit Dampf, aufgemalte Richtungspfeile.
- Reifenspuren, Ölflecken, Schleifspuren.

## C3. Zentraler Platz — `ground_plaza`
- Gepflasterte Fläche (Betonplatten 1×1 m im Verband), erhöht um 30 cm mit umlaufender Stufe.
- Mittiges **kreisförmiges Emblem** der Basis (aufgemalt, verwittert) — Durchmesser 6 m.
- Fahnenmasten am Rand (4 Stück), Laternen, Bänke, eine **Gedenktafel mit Namensliste** und Kerzen davor (emotionaler Anker).

## C4. Boden-Texturvarianten
| ID | Beschreibung | Farbe |
|---|---|---|
| `ground_concrete` | glatte Betonplatten mit Fugen | `#565B62` |
| `ground_asphalt` | Asphalt mit Rissen | `#3B3E42` |
| `ground_dirt` | festgetretene Erde, Steine | `#5F553B` |
| `ground_gravel` | Schotter | `#6A6660` |
| `ground_deadgrass` | totes Gras, Büschel | `#5A5E3A` |
| `ground_mud` | Schlamm mit Pfützen | `#4A4232` |
| `decal_puddle` | Pfütze (spiegelnd, Alpha) | — |
| `decal_crack` | Rissnetz-Decal | — |
| `decal_oil` | Ölfleck | `#1E1A16` |
| `decal_blood` | getrocknete Spritzer (subtil) | `#5A2822` |
| `decal_scorch` | Brandfleck | `#2A2622` |

---

# TEIL D — PROPS (Stadt-Ausstattung)

*Alle Props: 200–2.000 Tris, Pivot Bodenmitte. Der Generator soll je Prop **2–3 Varianten** liefern
(unterschiedliche Beschädigung/Rotation), damit gestreute Props nicht wie Klone wirken.*

## D1. Universal (überall in der Stadt)
| ID | Beschreibung | Maße |
|---|---|---|
| `prop_barrel_rust` | Ölfass, verrostet, Deckel verbeult, teils Aufschrift | Ø0,6×0,9 m |
| `prop_barrel_stack` | 3–5 Fässer gestapelt/umgekippt | 1,5×1,5 m |
| `prop_crate_wood` | Holzkiste mit Schablonenschrift, Bretter lose | 0,8³ m |
| `prop_crate_metal` | Munitionskiste, Militärgrün `#5A6042`, Griffe | 0,7×0,4×0,4 m |
| `prop_sandbag_wall` | Sandsackwall, 3 Lagen, Stoff gerissen | 2×0,6×1 m |
| `prop_sandbag_corner` | Sandsack-Ecke/Nest | 2×2×1,2 m |
| `prop_firebarrel` | brennende Feuertonne, Flamme+Funken, Rußspuren | Ø0,6×1,2 m |
| `prop_lamppost` | Straßenlaterne, schief, Kabel hängt, Schirm verbeult | 5 m hoch |
| `prop_floodlight` | Flutlichtmast auf Dreibein, 2 Strahler | 4 m |
| `prop_generator` | Notstromaggregat, Auspuff, Kabelstrang, Vibration | 1,5×0,8×1 m |
| `prop_watertank` | IBC-Tank im Gitterkäfig, Wasserstand sichtbar | 1,2³ m |
| `prop_pallet` | Europalette, einzeln/gestapelt | 1,2×0,8 m |
| `prop_toolbench` | Werkbank mit Werkzeug, Schraubstock | 2×0,8×1 m |
| `prop_cable_bundle` | Kabelbaum an Wand/über Boden, Kabelbinder | variabel |
| `prop_pipe_run` | Rohrleitung mit Ventil, Isolierung, Leck | variabel |
| `prop_antenna_small` | Antenne/Yagi auf Dach | 2 m |
| `prop_satdish` | Parabolschüssel klein | Ø1,5 m |
| `prop_sign_warning` | Warnschild, Einschusslöcher, verblasst | 0,6×0,8 m |
| `prop_noticeboard` | Schwarzes Brett mit Zetteln, Vermisstenanzeigen | 1,5×1,8 m |
| `prop_bench` | Bank, ein Brett fehlt | 1,8×0,5 m |
| `prop_planter` | Pflanzkübel mit zäher Pflanze | Ø0,8 m |
| `prop_laundry_line` | Wäscheleine mit Kleidung, animiert im Wind | 4–8 m |
| `prop_bicycle` | Fahrrad, angelehnt, ein Rad verzogen | 1,8 m |
| `prop_cart` | Handkarren mit Ladung | 1,5×0,8 m |
| `prop_tire_stack` | Reifenstapel | Ø0,8×1,2 m |
| `prop_scrap_pile` | Schrotthaufen, Metallteile gemischt | 2×2×1 m |
| `prop_razorwire` | Stacheldrahtrolle | 3 m lang |
| `prop_barricade` | Straßensperre aus Beton/Holz, rot-weiß | 2×1 m |
| `prop_hedgehog` | Panzersperre (Stahlträger-Igel) | 1,5³ m |
| `prop_flagpole` | Fahnenmast mit wehender Fahne (animiert) | 6 m |
| `prop_banner_wall` | rote Stoffbahn an Wand, Wind-Animation | 1×4 m |

## D2. Distrikt-spezifisch
**Militär-Viertel:** Waffenständer, Zielscheiben, Helmreihe auf Stangen, Trainings-Hindernis, Exerzier-Bodenmarkierung, Munitionsdepot-Bunker, Feldfunkgerät, Tarnnetz gespannt.
**Ressourcen-Viertel:** Erzkarre auf Schiene, Förderband-Stück, Schlackehaufen, Holzstapel, Baumstamm-Stapel, Zapfsäule, Schlauchtrommel, Dampfventil, Schubkarre mit Kohle.
**Ziviles Viertel:** Marktstand mit Plane, Wassersammelstelle mit Kanistern, Kochstelle mit Topf, Spielplatz-Rest (Schaukel, ein Sitz fehlt), Gemeinschaftstisch mit Bänken, Kinderzeichnungen an der Wand, Hundehütte, Vogelkäfig.
**Am Tor:** Wachhäuschen, Schlagbaum, Absperrgitter, Scheinwerfer auf Stativ, Sandsack-Kontrollpunkt, Registrierungstisch mit Papieren.

## D3. Vegetation (Endzeit)
| ID | Beschreibung |
|---|---|
| `veg_deadtree_a/b/c` | toter Baum, kahl, verkohlt, gebrochene Äste, 4–8 m |
| `veg_bush_dry` | vertrockneter Busch `#5A5E3A` |
| `veg_grass_tuft` | Grasbüschel, im Wind animiert |
| `veg_weeds_crack` | Unkraut aus Betonrissen |
| `veg_vine_wall` | Rankenteppich an Wänden |
| `veg_moss_patch` | Moosfleck (feucht, dunkelgrün) |

---

# TEIL E — CHARAKTERE

## E0. Gemeinsame Charakter-Specs
- **Höhe 1,80 m** (Frauen 1,72 m), **7 Kopfhöhen**, athletisch-normal (keine Superhelden-Proportionen).
- **Rig:** humanoides Standard-Skelett (Mixamo-kompatibel), 65 Bones, damit alle Animationen austauschbar sind.
- **Animationen (Minimum je Charakter):** Idle, Walk, Run, Talk/Gesture, Work, Sit, Alert.
- **Kleidungsschichten:** Basis (Hose/Shirt) → Panzerung/Weste → Mantel/Umhang → Accessoires (Gurte, Taschen, Werkzeug).
- **Gemeinsamer Look:** abgetragen, geflickt, mehrlagig, funktional. Riemen und Taschen überall. Staub an den Beinen.
- **Farbregel:** Kleidung gedeckt (Grau/Oliv/Braun) + **EIN** kräftiger Akzentton je Figur (Wiedererkennung).

---

## E1. Spieler-Avatare (8 Kommandanten) — `char_player_0..7`
Vollfiguren + passendes Brustporträt für die UI (`ui_portrait_player_0..7`, 1024²).
**Alle:** langer Kommandantenmantel (knielang, Kragen hoch, geflickt), Schulterpanzerung links,
Brustgurt mit Taschen, Handschuhe, robuste Stiefel, Waffe am Rücken.

| # | Thema | Akzent | Kopf/Gesicht | Besonderheit |
|---|---|---|---|---|
| **0** | Gasmasken-Veteran | Ember `#D97A3C` | **Gasmaske** mit 2 Filtern, Glasaugen orange spiegelnd, Kapuze darüber | Schläuche zum Rückentank, Mantel mit Brandspuren |
| **1** | Kapuzen-Aufklärer | Blau `#4A7FB5` | tiefe **Kapuze**, Gesicht im Schatten, Tuch über Mund, wache Augen | leicht, Umhang, Fernglas, Karten-Rolle, leise Stiefel |
| **2** | Bandana-Kämpferin | Grün `#6B9A4A` | **Bandana** über Stirn, sichtbare **Narbe** über der Wange, kurzer Zopf | Ärmel abgeschnitten, tätowierter Unterarm, Machete |
| **3** | Kriegsbemalter | Rot `#B3352F` | **Totenkopf-Kriegsbemalung** weiß auf dem Gesicht, wilde Haare | Knochenschmuck, Fell-Schulter, roher Look, zweischneidige Axt |
| **4** | Nachtsicht-Operator | Violett `#8A6BC8` | **Helm mit hochgeklapptem Nachtsichtgerät** (Doppeltubus, schwach violett leuchtend) | taktisch, viele Module, Antenne am Helm |
| **5** | Offizierin | Gold `#D4A24C` | **Offiziersmütze** mit Emblem, streng zurückgebundenes Haar | Uniformmantel mit goldenen Litzen, Rangabzeichen, Fernglas, aufrechte Haltung |
| **6** | Panzervisier-Soldat | Teal `#36C9C0` | **geschlossener Helm mit Visierstreifen** (teal leuchtend), keine Haut sichtbar | schwerste Panzerung, breite Schultern, Schild am Rücken |
| **7** | Veteran | Stahlgrau `#7A828C` | **Augenklappe**, graue Bartstoppeln, Falten, Zigarre | ältester Look, Mantel mit vielen Orden, Gehstock/Gewehr als Stütze |

**Prompt-Muster (EN):** `Post-apocalyptic commander character, full body, [THEMA], long patched knee-length coat with high collar, shoulder armor, chest harness with pouches, gloves and heavy boots, weapon on back, muted grey-olive clothing with [AKZENTFARBE] accent, weathered and layered, heroic realistic proportions 7 heads, game-ready rigged character, stylized realistic`

## E2. Avatar-Creator — modulare Teile
Damit der Creator funktioniert, braucht es **austauschbare Module** auf dem gemeinsamen Rig:
| Slot | Varianten (min.) | Beschreibung |
|---|---|---|
| `head_face` | 8 | Gesichtsformen, 6 Hauttöne (`#F0C8A0` bis `#4A3428`), Narben-Decals (5) |
| `head_hair` | 10 | kurz/lang/Zopf/Irokese/kahl/Dreadlocks + 6 Farben (inkl. grau) |
| `head_beard` | 6 | keiner/Stoppeln/Vollbart/Ziegenbart/Schnurrbart/geflochten |
| `head_gear` | 8 | keine/Gasmaske/Kapuze/Helm/Offiziersmütze/Bandana/Nachtsichthelm/Panzervisier |
| `body_torso` | 8 | Mantel lang/kurz, Weste, Panzerung schwer/leicht, Poncho, Uniform |
| `body_legs` | 5 | Cargohose, Panzerhose, Jeans geflickt, Militärhose, Kilt-Wickel |
| `body_feet` | 4 | Stiefel schwer/leicht, geflickte Schuhe, Panzerstiefel |
| `acc_shoulder` | 6 | keine/einseitig/beidseitig/Fell/Stachel/Rangabzeichen |
| `acc_back` | 6 | Rucksack/Gewehr/Schwert/Schild/Funkgerät/Werkzeug |
| `acc_belt` | 5 | Taschengurt/Munitionsgurt/Werkzeuggürtel/Seil/Kanister |
| `color_accent` | 8 | die 8 Akzentfarben aus E1 (färbt Stoffelemente ein) |

**Creator-Bühne:** dunkler Bunker-Umkleideraum, Avatar auf **beleuchteter Metallplattform** (Ø 2,5 m,
Gitterrost, Kantenlicht teal `#36C9C0`), kühles Key-Licht von vorne-links + warmes Rim-Licht von hinten-rechts,
Spiegel-Attrappe, Kleiderständer und Spinde im Hintergrund (unscharf).

## E3. Verwalter-NPCs (14) — `char_npc_<id>`
*Jeder steht fest an „seinem" Gebäude. Klare Silhouette + berufstypische Requisite in der Hand.
Ansprechbar → bernsteiner Glimmer-Effekt.*

| ID | Name | Gebäude | Aussehen |
|---|---|---|---|
| `reyes` | Adjutant Reyes | HQ | Schlanke Figur, **saubere Uniformjacke** (die gepflegteste der Stadt), Klemmbrett unter dem Arm, Funkgerät an der Schulter, kurzes graumeliertes Haar, aufrechte Haltung, Brille. Akzent: dunkelrot |
| `mara` | Bäuerin Mara | Farm | Kräftige Frau, **Latzhose + Gummistiefel**, Strohhut mit Loch, Handschuhe, Korb mit Gemüse, Erde an den Knien, Kopftuch. Akzent: grün |
| `kord` | Holzfäller Kord | Sägewerk | Großer bärtiger Mann, **kariertes Hemd** mit abgeschnittenen Ärmeln, Hosenträger, **Axt über der Schulter**, Sägespäne im Bart, Verband am Unterarm. Akzent: braun |
| `vulk` | Schmied Vulk | Stahlwerk | Massiger Mann, **Lederschürze** mit Brandlöchern, nackter rußiger Oberkörper darunter, **Schutzbrille auf der Stirn**, Zange in der Hand, Brandnarben. Akzent: orange |
| `sol` | Ingenieurin Sol | Raffinerie | Zierliche Frau, **Overall** mit Werkzeugtaschen, Ölflecken, **Schutzbrille**, Haare unter Kappe, Rohrzange, Notizbuch. Akzent: gelb |
| `bux` | Quartiermeister Bux | Lager | Kleiner rundlicher Mann, **Weste mit vielen Taschen**, Brille auf der Nasenspitze, **Klemmbrett + Stift**, Schlüsselbund am Gürtel, misstrauischer Blick. Akzent: blaugrau |
| `stein` | Drillmeister Stein | Kaserne | Breitschultrig, **Militärmantel**, Barett, Stiefel auf Hochglanz, **Kommandostab**, kantiger Kiefer, Narbe am Kinn, breitbeiniger Stand. Akzent: rot |
| `vega_npc` | Ausbilderin Vega | Schützenstand | Schlanke Frau, **Scharfschützen-Ghillie-Elemente**, Gewehr über der Schulter, **Fernrohr**, Zopf, konzentrierter Blick, Gehörschutz um den Hals. Akzent: karmesin |
| `diesel_npc` | Mechaniker Diesel | Fahrzeughalle | Stämmig, **Overall halb aufgeknöpft**, **Schutzbrille auf der Stirn**, ölige Hände, Schraubenschlüssel, Zigarettenstummel, Basecap rückwärts. Akzent: stahlblau |
| `halden` | Dr. Halden | Lazarett | Hager, **Kittel mit Blutflecken**, **Stirnlampe**, Stethoskop, dunkle Augenringe, müde Haltung, Klemmbrett. Akzent: weiß/rot |
| `okonkwo` | Prof. Okonkwo | Labor | Älter, **Laborkittel** über Strickweste, **Schutzbrille**, wirres graues Haar, Tablet/Notizen, ein Stift hinterm Ohr, neugieriger Blick. Akzent: tech-blau |
| `yuki` | Gesandte Yuki | Botschaft | Elegant, **langer geschnittener Mantel** (der bestgekleidete NPC), Schal, Aktentasche, glattes schwarzes Haar, ruhige diplomatische Haltung. Akzent: violett |
| `toma` | Verwalter Toma | Wohnhaus | Freundlicher älterer Mann, **Strickpullover + Schal**, Mütze, **Kladde mit Namensliste**, warmes Lächeln, Katze am Bein. Akzent: warmocker |
| `grim` | Torwache Grim | Mauer/Tor | Schwer gepanzert, **Helm mit Visier**, Gewehr im Anschlag, Schulterlampe, Stacheldraht-Detail an der Panzerung, misstrauische Haltung, Funkgerät. Akzent: warnrot |

**Interaktions-Marker:** über jedem ansprechbaren NPC ein schwebendes Symbol — Sprechblase-Icon `#FFC978`,
sanft auf/ab schwebend, bei Nähe heller + Ring am Boden `#FFB65C`.

## E4. Ambiente-NPCs — `char_ambient_*`
*Kein Gameplay, nur Leben. Gedeckte Farben (KEIN Akzentton — so heben sich die Verwalter ab).
Je Typ 3 Varianten + Zufalls-Farbtönung.*

| ID | Beschreibung | Animation |
|---|---|---|
| `ambient_survivor_m/f` | Überlebende in Lumpen, Decke um die Schultern, Bündel | gehen, stehen, frieren |
| `ambient_worker` | Arbeiter mit Schubkarre/Kiste, Handschuhe | tragen, schaufeln, hämmern |
| `ambient_guard` | Wache mit Gewehr, leichte Panzerung | patrouillieren, Ausschau halten |
| `ambient_child` | Kind (1,2 m), zu große Jacke, Spielzeug | rennen, spielen, hocken |
| `ambient_elder` | Alte Person, Gehstock, gebeugt | langsam gehen, sitzen |
| `ambient_medic` | Sanitäter mit Tasche | eilen, knien |
| `ambient_cook` | Koch am Kessel, Schürze | rühren, austeilen |
| `ambient_trader` | Händler mit Karren, viele Taschen | anpreisen, sortieren |
| `ambient_dog` | struppiger Hund (0,6 m) | trotten, schnüffeln, liegen |
| `ambient_cat` | Katze (0,3 m) | schleichen, sitzen, putzen |
| `ambient_crow` | Krähe (0,4 m) | picken, auffliegen |

**Gruppen-Szenen (vorgefertigte Prop+NPC-Sets):** `scene_campfire` (4 Personen um Feuertonne, sitzend, Hände wärmend),
`scene_market` (Händler + 2 Kunden am Stand), `scene_repair` (2 Arbeiter an einer Wand mit Leiter),
`scene_watch` (2 Wachen auf der Mauer, zeigend), `scene_children` (3 Kinder mit Ball).

## E5. Einheiten (Truppen) — `char_unit_<Klasse>_t<1..10>`
*Sichtbar in der Stadt (Formation), beim Marsch und im Kampf. Je Klasse 4 Modelle (t1/t4/t7/t10) +
austauschbare Ausrüstung für die Zwischenstufen.*

### Miliz (Infantry) — der Tank
- **Silhouette:** breit, kompakt, **großer Schild** — die einzige Einheit mit Schild → sofort erkennbar.
- **t1:** Zivilkleidung + Motorradhelm, **Schild aus Straßenschild/Autotür**, Rohrknüppel, Sportschützer als Panzerung.
- **t4:** Militärweste, Riot-Helm mit Visier, **echter Riot-Schild** mit Bronze-Emblem, Machete.
- **t7:** schwere Panzerung, Vollhelm, Stahlschild mit Basis-Wappen, Sturmgewehr, Schulterpanzer.
- **t10:** Elite-Panzerung mit **Bronze-Zier** `#B08040`, Turmschild mit Emblem und rotem Wimpel, Helm mit Kamm, Kettenschürze.
- **Akzent:** Bronze `#B08040`.

### Schützen (Shooter) — die Glaskanone
- **Silhouette:** schlank, **langes Gewehr**, Umhang/Ghillie-Fetzen — leicht und beweglich.
- **t1:** Jagdkleidung, Jagdgewehr, Fernglas, Kapuze, Patronengurt.
- **t4:** taktische Weste, Halbautomatik mit Zielfernrohr, Schemel-Zweibein, Karmesin-Schal.
- **t7:** Ghillie-Elemente, Präzisionsgewehr, Nachtsichtoptik, Rückenköcher.
- **t10:** Elite-Scharfschütze, Karmesin-Umhang `#B33A46`, Hightech-Gewehr mit langem Lauf, Helm mit Zieloptik, Munitionsbandolier.
- **Akzent:** Karmesin `#B33A46`.

### Fahrzeug (Vehicle) — die Elite
- **Modell = Fahrzeug**, nicht Person (Höhe 2,4–3,2 m, Länge 4,5–7 m).
- **t1:** ziviler Pick-up mit angeschweißten Blechplatten, Sandsäcke auf der Ladefläche, ein Rohr als „Kanone".
- **t4:** „Technical": gepanzerter Geländewagen, MG auf Drehring, Gitter vor der Scheibe, Ersatzreifen.
- **t7:** gepanzerter Transporter (APC-Anmutung), 6 Räder, Turm mit Kanone, Räumschild vorne, Antennen.
- **t10:** schwerer Kampfwagen: Kettenlaufwerk oder 8 Räder, Geschützturm, Reaktivpanzerung, Stahlblau `#46586A` + Gold-Zier, Suchscheinwerfer, wehender Wimpel.
- **Akzent:** Stahlblau `#46586A`. **Details:** Schlammspritzer, Einschussdellen, aufgemalte Kill-Marks, Auspuffqualm.

---

# TEIL F — GEGNER

## F1. Zombies — `char_zombie_<typ>`
**Gemeinsam:** graugrüne Haut `#7A8A6A` mit **toxisch-grünen** Adern/Wunden `#7FBF3F` (schwach leuchtend 1.5),
zerfetzte Reste von Zivilkleidung (erkennbar wer sie mal waren: Arzt, Arbeiter, Soldat), unnatürlich verdrehte
Gliedmaßen, milchige Augen, offene Wunden mit dunklem Blut `#4A1E1A`, klaffender Kiefer.
**WICHTIG:** stilisiert-bedrohlich, **nicht** ekelhaft-fotoreal (Gore zurückhaltend).

| Typ | Beschreibung | Höhe |
|---|---|---|
| `zombie_walker` | Standard, schlurfend, gebeugt, zerrissene Alltagskleidung | 1,75 m |
| `zombie_runner` | dünn, sehnig, vorgebeugte Sprinthaltung, kaum Kleidung | 1,7 m |
| `zombie_brute` | massiv, aufgedunsen, Knochenauswüchse an Schultern/Armen, Rüstungsreste eingewachsen | 2,4 m |
| `zombie_crawler` | nur Oberkörper, zieht sich mit Armen | 0,8 m |
| `zombie_spitter` | aufgeblähter Bauch mit grün leuchtenden Blasen, säurespuckend | 1,7 m |

## F2. Zombie-Nest — `env_nest_t1/t2/t3`
- **Silhouette:** organischer **Fleischhügel** aus verwachsenem Gewebe, Knochen und Kadavern über einer Ruine.
- **Details:** pulsierende Membranen (Animation!), **toxisch-grün glühende Adern** `#7FBF3F` (2.5), Knochenspitzen,
  Kokons/Eiersäcke, Schleimlachen `#5A7A38`, aufsteigender grüner Dunst, umherstreifende Zombies.
- **Umgebung:** verdorrter Boden im Radius, Kadaverhaufen, Krähen, zerbrochene Fahrzeuge.
- **Größe:** t1 = 6 m (Level 1–4), t2 = 12 m (5–8), **t3 = 20 m (Elite, Level 9+)** mit gewaltigem
  pulsierendem Herz-Organ im Zentrum.

**Prompt (EN):** `Post-apocalyptic zombie nest, organic mound of fused flesh bone and corpses over a ruin, pulsating membranes with toxic green glowing veins, bone spikes, egg cocoons, slime pools, green mist, withered ground around it, stylized realistic game asset, menacing not gory`

## F3. Fraktionen (3) — je eigener Look
### Marodeure (`marauders`) — Schrott & Wracks, **rostrot** `#8C5A32`
- **Truppen:** Punk-Ästhetik, Fellstücke, Stachelschulter, Gasmasken aus Teilen, Nagelkeulen, Sägeblatt-Waffen.
- **Basis:** Barrikaden aus Autowracks und Bauzäunen, Wellblechhütten, brennende Tonnen, Totenkopf-Trophäen auf Stangen, rostrote Fetzenfahnen, Schrottturm.
- **Fahrzeuge:** wilde Buggys mit Stacheln, Rammbügel, Flammen-Aufmalung.

### Aschekult (`cult`) — Kerzen & Symbole, **giftgrün-violett** `#7FBF3F` / `#8A6BC8`
- **Truppen:** lange Kutten mit Kapuze (Gesicht dunkel), **Knochenmasken**, Aschekreuze auf der Stirn, Räuchergefäße, Krummdolche, barfuß.
- **Basis:** Ring aus **Kerzen und Feuerschalen**, Knochen-Schrein mit grün leuchtendem Kristall, aufgehängte Stoffbahnen mit Symbolen, Schädelpyramiden, Kreidezeichen auf dem Boden, grüner Dunst.
- **Stimmung:** unheimlich, rituell, viele kleine Flammen.

### Stahl-Junta (`junta`) — Panzerplatten & Stahl, **warnrot** `#E0453A`
- **Truppen:** uniforme schwere Panzerung, Vollhelme mit Visier, Sturmgewehre, Schulterrangabzeichen, **militärische Ordnung** (Kontrast zum Chaos der anderen).
- **Basis:** Betonbunker mit exakten Linien, Wachtürme mit Suchscheinwerfern, Stacheldrahtzäune in Reihe, Panzersperren, große rote Fahnen mit Zahnrad-Stern-Emblem, Fahrzeugpark in Reih und Glied, Lautsprechermasten.
- **Stimmung:** bedrohlich organisiert, militärisch-brutal.

## F4. NPC-Basen (Weltkarte) — `env_npcbase_<faction>_t1/t2/t3`
Befestigtes Lager 20–50 m: Palisadenring im Fraktions-Stil, 2–4 Wachtürme, Zelte/Hütten, zentrales
Hauptgebäude, Fahne mit Fraktions-Emblem, Feuerstellen, Fahrzeuge, patrouillierende Wachen.
**Marker:** rotes Fadenkreuz-Symbol darüber schwebend + Fraktionsfarbe.

## F5. Weltboss — `char_worldboss_t1..t5`
- **Kolossaler mutierter Zombie-Behemoth, 8–15 m hoch.**
- **Silhouette:** massiver, asymmetrischer Koloss — ein Arm riesig und verknöchert (Rammkeule), der andere
  verkümmert; buckliger Rücken mit Knochenkamm; kein erkennbarer Hals.
- **Details:** aufgeplatzte Haut mit **glühenden grünen Schwachpunkten** `#7FBF3F` (3.5 — die Angriffsziele!),
  eingewachsene Fahrzeugteile und Betonbrocken als Panzerung, Ketten und Speere von früheren Kämpfen im Fleisch,
  Kadaver am Gürtel, dampfender Atem, Sporenwolke.
- **Progression t1→t5:** größer, mehr Knochenpanzer, mehr glühende Punkte, ab t4 sekundäre Arme, t5 mit
  brennenden Augen und Aura.

**Prompt (EN):** `Colossal mutated zombie behemoth boss, 12 meters tall, massively asymmetric with one huge bone-armored ram arm, hunched spiked back, burst skin revealing glowing toxic green weak points, embedded vehicle parts and concrete chunks as armor, chains and spears stuck in flesh, steaming breath, menacing stylized realistic game creature`

---

# TEIL G — WELTKARTE (Außenwelt)

## G1. Terrain
Ödland-Landstrich: rissige Erde `#5F553B`, tote Grasflächen `#5A5E3A`, Felsformationen, ausgetrocknete
Flussbetten, Krater, Salzflächen, Aschefelder. Höhenvariation sanft (keine Berge im Weg).

## G2. Karten-Objekte
| ID | Beschreibung |
|---|---|
| `map_highway` | eingestürzter Highway, Betonpfeiler gebrochen, Fahrzeugwracks, Leitplanken |
| `map_ruin_city` | Ruinenblock: 3–8 ausgebrannte Hochhäuser, eingestürzte Fassaden, freiliegende Etagen |
| `map_ruin_house` | einzelnes Ruinenhaus, halbes Dach |
| `map_bridge_broken` | abgebrochene Brücke über Flussbett |
| `map_river` | trüber Fluss `#3A4A4A`, schaumige Ränder, treibende Trümmer |
| `map_forest_dead` | Gruppe toter Bäume, verkohlt |
| `map_crater` | Bombenkrater mit Wasser |
| `map_wreck_car/truck/bus/tank` | Fahrzeugwracks, ausgebrannt, rostig, Türen offen |
| `map_billboard` | Werbetafel, zerfetzt, verblasst |
| `map_pylon` | Strommast, schief, Kabel hängen |
| `map_train` | entgleister Zug, Waggons umgekippt |

## G3. Ressourcen-Felder (Sammelziele) — `map_node_<res>`
| Ressource | Aussehen | Symbol-Farbe |
|---|---|---|
| **Nahrung** | verwildertes Feld mit Nutzpflanzenresten, Obstbäume, Vogelscheuche | grün `#6B9A4A` |
| **Material** | Waldstück mit Baumstämmen, Sägebock, Holzstapel | braun `#8C6A44` |
| **Stahl** | Schrottplatz, Autopresse, Metallberge, Kran | grau `#8A9099` |
| **Treibstoff** | verlassene Tankstelle, Tanklaster, Zapfsäulen, Pumpe | orange `#D97A3C` |

Jedes Feld mit schwebendem **Ressourcen-Icon** darüber und einem Ring am Boden. 3 Größenstufen
(klein/mittel/groß = mehr Ertrag → mehr Objekte).

## G4. Marsch-Visualisierung
- **Truppen-Kolonne:** 5–12 Miniatur-Einheiten in Formation (Miliz vorne, Schützen mittig, Fahrzeuge außen),
  Staubwolke hinter sich, Fackeln bei Nacht.
- **Pfad:** leuchtende Linie `#FFB65C` (1.5) vom Start zum Ziel, gepunktet, animiert fließend.
- **Ziel-Marker:** pulsierender Ring in der Zielfarbe (grün = sammeln, rot = Angriff).
- **Rückkehr:** Kolonne mit beladenen Karren/Fahrzeugen, langsamer.

## G5. Fog of War
Unerkundetes Gebiet: dichter dunkler Nebel `#2A2F36` (Alpha 0.85), an den Rändern wabernd animiert,
darunter Terrain nur schemenhaft. Radar-Reichweite = klarer Kreis mit weichem Übergang.

---

# TEIL H — ERKUNDUNGSORTE (5, aus `EXPLORE_SPOTS`)

*Begehbare/anklickbare Ruinen-Hotspots am Stadtrand. Je Ort ein „bereit"- und ein „geplündert"-Zustand.*

| ID | Name | Aussehen |
|---|---|---|
| `explore_collapsed_mall` | **Eingestürztes Kaufhaus** | Große Ruine mit eingestürztem Glasdach, umgekippte Rolltreppe, Schaufensterpuppen (verstreut, gruselig), zerbrochene Vitrinen, Einkaufswagen, verblasste Leuchtreklame, Kleiderständer, Ratten |
| `explore_hospital_ruin` | **Klinik-Ruine** | Ausgebrannter Klinikflügel, umgekippte Krankenbetten, Rollstuhl, verstreute Akten, IV-Ständer, zerbrochenes rotes Kreuz-Schild, Vorhangfetzen, OP-Lampe hängend |
| `explore_gas_station` | **Alte Tankstelle** | Vordach halb eingestürzt, 2 aufgebrochene Zapfsäulen, umgekippter Tanklaster, Ölpfützen, Kiosk mit zerbrochener Scheibe, verblasstes Preisschild, Reifenstapel |
| `explore_army_depot` | **Militärdepot** | Bunkertor aufgesprengt, Munitionskisten (leer/voll), Sandsackstellung, Panzersperren, zerstörter Wachturm, Tarnnetz, Fahrzeugwrack mit Militärlackierung, Warnschilder |
| `explore_bank_vault` | **Verschütteter Tresorraum** | Eingestürzte Bankhalle, **massive runde Tresortür** (halb offen, das Schaustück), Schließfächer aufgebrochen, wertlose Geldscheine am Boden verstreut, Marmorsäulen gebrochen, Staubschleier |

**Interaktionsmarker:** schwebendes Lupen-/Hand-Icon `#FFC978`, Bodenring, bei Cooldown grau + Uhr-Symbol.

---

# TEIL I — HELDEN (7 Porträts + Vollfiguren)

`char_hero_<id>` (Vollfigur) + `ui_portrait_hero_<id>` (1024² Brustporträt für Karten).
*Porträts im Karten-Look: Figur zentriert, dunkler Vignetten-Hintergrund, kühles Key + warmes Rim.*

| ID | Name | Klasse | Aussehen |
|---|---|---|---|
| `bastion` | **Bastion** | Miliz | Massiger Schild-Offizier, **riesiger Turmschild** mit Basis-Wappen, schwere Plattenpanzerung mit Bronze-Zier, Vollhelm mit hochgeklapptem Visier, kantiges Gesicht mit Narbe, unerschütterliche Standhaltung. Akzent: Bronze `#B08040` |
| `vega` | **Vega** | Schützen | Schlanke Scharfschützin, **Präzisionsgewehr** mit langem Lauf, Ghillie-Fetzen an Schultern, Zielfernrohr-Monokel am Auge, hoher Zopf, karmesinroter Schal `#B33A46`, Patronengurt, ruhiger fokussierter Blick |
| `diesel` | **Diesel** | Fahrzeuge | Stämmiger Mechaniker, **Schutzbrille auf der Stirn**, ölverschmierter Overall halb aufgeknöpft, Schweißgerät auf dem Rücken, riesiger Schraubenschlüssel als Waffe, Zigarre, tätowierte Unterarme, breites Grinsen. Akzent: Stahlblau `#46586A` |
| `falke` | **Falke** | Schützen+Fahrzeuge | Beweglicher Spezialist, **leichte Panzerung**, zwei Maschinenpistolen, Kapuze + Flugbrille, Falkenfeder am Helm, Umhang im Wind, sprungbereite Haltung. Akzent: Himmelblau `#5A8FC8` |
| `wall` | **Wall** | Miliz+Schützen | Breiter Formationsführer, **Kommandostab + Rundschild**, Offiziersmantel mit Schulterpanzer, kurzgeschorenes graues Haar, Fernglas, Rangabzeichen, befehlende Geste. Akzent: Stahlgrau `#7A828C` |
| `kolben` | **Kolben** | Miliz+Fahrzeuge | Brachialer Brecher, **gewaltiger Vorschlaghammer**, Fellumhang, Stachelschulter, Gasmaske mit einem gesprungenen Glas, muskulös und narbig, aggressive Haltung. Akzent: Rostorange `#B5622F` |
| `schnitter` | **Schnitter** | Zombie-Jäger | Hochgewachsen, **tiefe Kapuze** (Gesicht verborgen), langer zerfetzter Mantel, **gebogene Sense/Klinge**, Trophäen-Zombiezähne an einer Kette, **giftgrüne Glut** `#7FBF3F` in den Augen (emissive 2.5), Bandagen an den Armen, unheimliche Präsenz |

---

# TEIL J — HELDEN-AUSRÜSTUNG (6 Items, aus `HERO_GEAR`)

`item_gear_<id>` — 3D-Objekt + Icon (512²). Slot bestimmt die Form.

| ID | Name | Slot | Aussehen |
|---|---|---|---|
| `scope` | **Zielfernrohr** | Waffe | Kompaktes Optikrohr, Linsen bläulich schimmernd, Montageringe, Kratzer, Gummiabdeckung |
| `barrel` | **Verstärkter Lauf** | Waffe | Schwerer Gewehrlauf mit Kühlrippen, Mündungsbremse, Wärmeanlauffarben am Ende, Herstellerstempel |
| `vest` | **Schutzweste** | Rüstung | Ballistikweste mit Klettflächen, Magazintaschen, Nähte, ein eingeschlagenes Projektil steckt darin |
| `plating` | **Schwere Panzerung** | Rüstung | Dicke Verbundplatte mit Schraubpunkten, Kerben und Dellen, Schweißnähte, Warnstreifen |
| `relic_edge` | **Relikt: Klinge** | Relikt | Alte gebogene Klinge mit eingeätzten Zeichen, **schwach rot glühende** Schneide `#B3352F` (1.5), umwickelter Griff, Lederband |
| `relic_ward` | **Relikt: Bollwerk** | Relikt | Runder Amulett-Schild aus geschichtetem Metall, konzentrische Gravuren, **schwach teal glühender** Kern `#36C9C0` (1.5), Kette |

---

# TEIL K — ITEMS, RESSOURCEN & ICONS

## K1. Ressourcen-Icons (512², kräftige Silhouette, farbkodiert)
| ID | Motiv | Farbe |
|---|---|---|
| `icon_food` | Ähre mit Konservendose | `#6B9A4A` |
| `icon_wood` | 3 Holzscheite + Sägeblatt | `#8C6A44` |
| `icon_steel` | 3 gestapelte Stahlbarren, Glanzkante | `#8A9099` |
| `icon_fuel` | Treibstoffkanister mit Tropfen | `#D97A3C` |
| `icon_gold` | Goldmünze mit Basis-Emblem | `#D4A24C` |
| `icon_token` | oranger Event-Diamant, facettiert, leuchtend | `#E08A3C` |
| `icon_shard` | **Helden-Splitter**: kristalline Scherbe, teal glühend | `#36C9C0` |
| `icon_energy` | blauer Blitz im Kreis | `#4FA3D9` |
| `icon_speedup` | Uhr mit Doppel-Chevron | `#7FD4FF` |
| `icon_might` | roter Stern über gekreuzten Klingen | `#B3352F` |
| `icon_vip` | goldener Kristall mit Strahlenkranz | `#D4A24C` |
| `icon_build` | Kelle + Hammer gekreuzt | `#8A9099` |
| `icon_population` | zwei Personensilhouetten | `#C8B8A0` |
| `icon_morale` | Herz/Flamme kombiniert | `#FFB65C` |

## K2. Inventar-Items (3D + Icon)
| ID | Aussehen |
|---|---|
| `item_crate_food` | Holzkiste, grüne Schablonenschrift, Ähren-Symbol, Konserven schauen heraus |
| `item_crate_wood` | Bretterbündel mit Spanngurt, braunes Label |
| `item_crate_steel` | schwere Metallkiste, graues Barren-Symbol, Vorhängeschloss |
| `item_crate_fuel` | Fasskiste mit Gefahrgut-Rauten, orange |
| `item_sp_general` | Stoppuhr-Item auf Metallsockel, blaue Glut |
| `item_sp_build` | Stoppuhr mit Kelle-Symbol, gelbe Glut |
| `item_sp_train` | Stoppuhr mit Helm-Symbol, rote Glut |

## K3. Basis-Emblem (Corporate Identity!)
Ein **einziges Emblem**, das überall auftaucht (Banner, Schilde, Tore, Fahnen, Münze, Ladebildschirm):
**Kreis aus Stacheldraht, darin ein aufrechter Turm/Bunker, darüber ein aufgehender Halbkreis (Sonne/Hoffnung),
darunter drei Striche (die drei Truppenklassen).** Farben: Weiß `#D8D8DC` auf Rot `#B3352F`,
Gold-Variante `#D4A24C` für VIP/Stufe 10.

---

# TEIL L — VFX (Effekte)

| ID | Beschreibung | Farbe |
|---|---|---|
| `vfx_build_complete` | Lichtsäule + Staubring + aufsteigende Funken, 2 s | `#FFC978` |
| `vfx_levelup` | goldener Ring wächst nach oben, Funkenwirbel | `#D4A24C` |
| `vfx_selection` | pulsierender Bodenring + 4 Eckwinkel | `#36C9C0` |
| `vfx_interact_prompt` | schwebendes Symbol + Bodenring, sanftes Auf/Ab | `#FFC978` |
| `vfx_hit_spark` | Funkensplitter + Rauchpuff | `#FFB65C` |
| `vfx_heal` | aufsteigende grüne Lichtpartikel + Kreuz-Symbol | `#7FD46A` |
| `vfx_loot_gain` | fliegende Ressourcen-Icons zum HUD | je Ressource |
| `vfx_rain` | schräge Regenstreifen + Aufschlag-Ringe auf Pfützen | `#B8C8D8` |
| `vfx_lightning` | Blitz am Himmel + kurzes Vollbild-Aufhellen + Donner | `#DCE8FF` |
| `vfx_fog_ground` | wabernder Bodennebel in Gassen | `#3C4450` |
| `vfx_smoke_chimney` | dünner Rauchfaden (Häuser) | grau |
| `vfx_smoke_industrial` | dicker Rauch (Stahlwerk) | dunkelgrau |
| `vfx_steam` | Dampfstoß (Ventile, Gullys) | weiß |
| `vfx_sparks_weld` | Schweißfunken + blauer Blitz | `#BFE0FF` |
| `vfx_fire_barrel` | Flamme + Funkenflug + Rauch | `#FFB65C` |
| `vfx_toxic_mist` | grüner Dunst (Nester) | `#7FBF3F` |
| `vfx_dust_march` | Staubwolke hinter Truppen | `#6A6252` |
| `vfx_searchlight` | rotierender Lichtkegel mit Volumen | `#FFB65C` |
| `vfx_raid_warning` | roter pulsierender Himmelsschein + Alarmleuchten | `#E0453A` |

---

# TEIL M — UI-GRAFIK

## M1. Rahmen & Flächen („Feldterminal im Bunker")
- **Panel:** dunkles, leicht rauchiges **Glas** (`#1A1E24`, Alpha 0.88) über **verwittertem Metallrahmen**
  `#4A4F57` mit **genieteten Ecken** (sichtbare Nietköpfe), Rost an den Kanten, 9-Slice-tauglich.
- **Ecken:** abgeschrägte Metallwinkel mit 2 Nieten je Ecke.
- **Trennlinien:** dünne Metallleiste mit einem Rostfleck.
- **Buttons:** angeschrägtes Metallplättchen; **Normal** `#4A4F57` · **Hover** Bernstein-Glow `#FFC978`
  (Rand + schwacher Schein) · **Gedrückt** kurz aufleuchtend · **Deaktiviert** entsättigt, 50 % Alpha.
- **Fortschrittsbalken:** Metallrinne, Füllung Bernstein `#FFB65C`, bei ≤10 % Restzeit blinkend grün `#7FD46A`.
- **Ressourcen-Chip:** Icon + Zahl auf abgerundetem dunklem Glas mit dünnem Metallrand.

## M2. Typografie
- **Überschriften:** kondensierte technische Schablonen-Sans (Militär-Stencil-Anmutung), Versalien, leicht verwittert.
- **Fließtext/Zahlen:** klare humanistische Sans, hoher Kontrast, gute Lesbarkeit auf Glas.
- **Farben:** Text `#D8DCE0` · Werte `#FFC978` · Warnung `#E0453A` · Erfolg `#7FD46A` · Inaktiv `#6A7078`.

## M3. Spezielle UI-Elemente
- **Radialmenü:** 6–8 Kreissegmente aus dunklem Glas um den Avatar, Icons mittig, aktives Segment
  bernstein leuchtend mit Metallrand — wirkt wie ein Taktik-Rad.
- **NPC-Dialogfenster:** unten, links **NPC-Porträt im Metallrahmen** (rund/quadratisch), rechts Text auf Glas,
  darunter Antwortoptionen als angeschrägte Knöpfe mit Bernstein-Rand.
- **Gebäude-Panel:** oben Name + **Stufen-Pips** (10 kleine Rauten, gefüllt = erreicht), links große
  3D-Vorschau des Gebäudes (rotierbar), rechts Werte, unten Aktionen mit Kosten-Chips.
- **Kommandanten-Karte:** gerahmtes Porträt + Name + Macht-Wert + VIP-Kristall + Rang-Abzeichen.
- **Kampf-Vorhersage:** zwei Machtbalken gegeneinander, ✓ grün / ✗ rot, Konter-Dreieck-Symbol wenn relevant.
- **Raid-Warnung:** roter pulsierender Rahmen am Bildschirmrand + Countdown + Fraktions-Emblem.

## M4. Ladebildschirm & Menü
- Ganzseitige Illustration: **Blick auf die beleuchtete Basis von außen bei Nacht im Regen**, ein Kommandant
  im Vordergrund von hinten, Suchscheinwerfer streichen über die Mauer, Blitz am Horizont.
- Logo: **APOCALYPTIC RISING** in verwitterter Stencil-Schrift `#D8DCE0` mit Rostkanten, darunter das
  Basis-Emblem in Rot.

---

# TEIL N — PRODUKTIONS-CHECKLISTE

| # | Kategorie | Assets | Priorität |
|---|---|---|---|
| 1 | **Gebäude** | 14 Typen × 4 Basismodelle (t1/t4/t7/t10) = **56** + modulare Aufbauten | ★★★ |
| 2 | **Mauer-Module** | 5 Module × 4 Stufen = **20** | ★★★ |
| 3 | **Boden/Straßen** | ~15 Kacheln + 11 Decals | ★★★ |
| 4 | **Props universal** | 32 × 2–3 Varianten ≈ **80** | ★★★ |
| 5 | **Props Distrikt** | ~32 | ★★ |
| 6 | **Vegetation** | 6 × 3 Varianten = **18** | ★★ |
| 7 | **Spieler-Avatare** | 8 Vollfiguren + 8 Porträts | ★★★ |
| 8 | **Creator-Module** | ~70 Teile über 11 Slots | ★★ |
| 9 | **Verwalter-NPCs** | **14** | ★★★ |
| 10 | **Ambiente-NPCs** | 11 × 3 = **33** + 5 Gruppen-Szenen | ★★ |
| 11 | **Einheiten** | 3 Klassen × 4 Stufen = **12** | ★★★ |
| 12 | **Zombies** | 5 Typen (+ Varianten) | ★★★ |
| 13 | **Nester** | 3 Größen | ★★★ |
| 14 | **Fraktionen** | 3 × (Truppe + Basis-Set) | ★★ |
| 15 | **Weltboss** | 5 Stufen | ★★ |
| 16 | **Weltkarte** | ~11 Objekttypen + 4 Ressourcenfelder × 3 | ★★ |
| 17 | **Erkundungsorte** | **5** | ★★ |
| 18 | **Helden** | 7 Vollfiguren + 7 Porträts | ★★ |
| 19 | **Helden-Gear** | 6 (3D + Icon) | ★ |
| 20 | **Items/Icons** | 14 Icons + 7 Items + Emblem | ★★★ |
| 21 | **VFX** | 19 Effekte | ★★ |
| 22 | **UI** | Rahmen-Set, Buttons, Radialmenü, Panels, Logo, Ladebild | ★★★ |

**Empfohlene Produktionsreihenfolge:** (1) **Ein Referenz-Gebäude komplett** (HQ t4) als Stil-Anker →
Freigabe → (2) restliche Gebäude t4 → (3) Boden + Props (Stadt wird begehbar) → (4) Avatar + 3 NPCs →
(5) Einheiten + Zombies → (6) Stufen t1/t7/t10 → (7) Weltkarte → (8) Rest.

---

## Qualitäts-Gate (jedes Asset muss bestehen)
1. ✅ Liegt **in der Palette** (A2) — keine Fremdfarben.
2. ✅ **Unter Poly-Budget** (A4), Pivot korrekt, steht auf y=0.
3. ✅ Als **schwarze Silhouette erkennbar**.
4. ✅ Wirkt **neben dem Nachbar-Asset** stimmig (nebeneinander rendern!).
5. ✅ Im **Nacht-Sturm-Licht** gut lesbar (Testszene: Mondlicht `#8496AD` + Nebel + Regen).
6. ✅ **Verwitterung** nach A5 vorhanden (3 Ebenen).
7. ✅ Bei Gebäuden: **Stufe erkennbar** (t1 arm ↔ t10 mächtig), aber **dasselbe Gebäude**.

> Fällt ein Asset durch, geht es zurück in die Pipeline — nicht ins Spiel.
