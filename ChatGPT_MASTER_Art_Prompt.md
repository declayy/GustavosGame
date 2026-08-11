# APOCALYPSE RISING — Master-Art-Prompt (alle Grafiken, konsistent, der Reihe nach)

Ein einziges Dokument für die komplette Spielgrafik. **Ablauf:** zuerst den STIL-ANKER (Basisbild) erzeugen,
dann alles andere „im selben Stil/Winkel/Palette wie der Anker" — Phase für Phase, in Reihenfolge.
So wirkt am Ende alles wie EIN Spiel.

> Vor JEDER Anfrage: den passenden **STIL-BLOCK** (unten) + den passenden **TECHNIK-BLOCK** (je nach
> Asset-Art) kopieren, dann die konkrete **Motivzeile**. Immer ergänzen: „Gleicher Kunststil, gleiche
> Beleuchtung, gleiche Palette wie die bisherigen Bilder / wie der Anker."

---

## 0) STIL-ANKER (Weltlook — Quelle der Wahrheit)

```
Kunststil für "Apocalypse Rising", ein düster-apokalyptisches Zombie-Iso-Strategiespiel (Look wie
Last Empire War Z, aber eigener Charakter).
- Stilisierter Comic-/Low-Poly-Look, KEIN Fotorealismus. Klare Formen, saubere Kanten, weiche Schattierung.
- Stimmung: düster-apokalyptische Sturmnacht, endzeitliches Ödland, verwitterter Beton/Stahl, Rost.
- Palette: kühle blaugraue Grundtöne + warm leuchtende Fenster/Lampen als Akzent; einzelne rote Warnlichter,
  vereinzelt gold/grün/toxisch für Fraktionen. Gedämpft, harmonisch, ABER klar lesbar mit gutem Kontrast.
- Gleichmäßiges Licht (Haupt-Licht von oben-vorne-links + kalte Randkante), damit alle Assets zueinander passen.
```

---

## TECHNIK-BLÖCKE (je nach Asset-Art einen davon nehmen)

**T-WORLD — Gebäude / Deko (stehen später in der Iso-Welt):**
```
- SCHRÄGE isometrische Ansicht von der vorderen ECKE (3/4-Iso, ~30° Höhe, ~45° gedreht) – GENAU wie das
  Basisbild, damit alles zusammen im selben Winkel steht.
- VOLLSTÄNDIG TRANSPARENTER Hintergrund. EIN freistehendes Objekt, KEIN Boden, KEIN Schatten, keine Bodenplatte.
- Auflagepunkt (vordere Boden-Ecke) mittig an der UNTERKANTE. Hochkant, höchste Auflösung, Objekt füllt den Rahmen.
- Kein UI, kein Text, keine Zahlen, keine Menschen.
```

**T-PORTRAIT — Avatare / Helden / Gegner-Embleme:**
```
- Brustporträt (Kopf + Schultern) bzw. Emblem, frontal/leicht angewinkelt, stilisiert.
- QUADRATISCH 1024×1024, transparenter Hintergrund (oder dezente dunkle Vignette). Figur zentriert, füllt den Rahmen.
- Kein Text, kein Rahmen, keine Waffe vorm Gesicht. Gleiche Palette/Beleuchtung wie der Weltlook.
```

**T-ICON — Ressourcen-/Stat-Icons:**
```
- Einzelnes, klares Symbol, frontal, quadratisch 512×512, transparenter Hintergrund, kräftige Silhouette,
  leichte Comic-Schattierung, farbkodiert. Kein Text.
```

---

## PHASE 1 — Basisbild (der Anker, ZUERST)
Datei: `Resources/Ground/base_scene.png` · Technik: eigenes Format (siehe `ChatGPT_Prompt_Ground.md`).
→ Bereits erstellt. Es definiert Winkel, Palette, Stimmung — ALLES andere referenziert dieses Bild.

## PHASE 2 — Gebäude (T-WORLD)  →  `Resources/Buildings2D/<Typ>_t<1..10>.png`
Jeder Typ als 10 Stufen (t1 klein/rau … t10 groß/mächtig/mehr Licht+Aufbauten) – immer DASSELBE Gebäude,
das wächst. Erst t1, dann „dasselbe Gebäude, Stufe höher, größer/stärker, gleicher Winkel/Stil".

| Typ (Dateiname `<Typ>_tN`) | Motiv |
|---|---|
| **Headquarters** | Befestigtes Kommando-HQ: t1 Beton-Vorposten mit Antenne/Fahne → t10 gewaltige Kommando-Bastion mit Spires, Radar, Energie-Glühen, Bannern, gold-roten Akzenten. (Details: `ChatGPT_Prompt_HQ.md`) |
| **ResearchLab** | Forschungslabor: techblauer Block, große Kuppel + Satellitenschüssel/Antenne, blaue Leucht-Sensoren; wächst zu Hightech-Komplex. |
| **Hospital** | Lazarett: heller Klinikblock, großes rotes Kreuz an der Fassade, Helipad-Ring, Krankenwagen; wächst zu Klinik-Komplex. |
| **Barracks** | Kaserne: Fort-Block mit Zinnen, Wachturm, Fahne, Sandsäcke; wächst zu Festungs-Kaserne. |
| **ShootingRange** | Schützenstand: langgestreckte Halle mit großer Zielscheibe auf dem Dach, Schießbahnen, Sandsäcke. |
| **VehicleDepot** | Fahrzeughalle: breite Halle mit halbrundem Bogendach (Quonset), große Garagentore, Kran. |
| **Warehouse** | Lager: flach-breite Halle, Giebel-/Wellblechdach, gestapelte Frachtcontainer, Ladetor. |
| **Farm** | Farm: Gewächshäuser mit Pflanzreihen, Getreidesilo, Windrad. |
| **Sawmill** | Sägewerk: Mühle mit großem Kreissägeblatt, gestapelte Baumstämme, Giebeldach. |
| **SteelMill** | Stahlwerk: Industriehalle mit zwei hohen Schloten (orange glühende Öffnungen), etwas Rauch. |
| **Refinery** | Raffinerie: Cluster aus zylindrischen Öltanks (gewölbte Deckel), Rohre, kleines Kontrollhaus. |
| **Embassy** | Botschaft: würdevoller Bau mit zentraler Kuppel, Säulen-Portikus, zwei Fahnen. |
| **House** | Wohnhaus: mehrstöckiges Wohngebäude, steiles Giebeldach, Schornstein, warm erleuchtete Fenster. |
| **EmergencyTent** | Notfall-/Sanitätszelt: großes verstärktes Militär-Sanitätszelt mit rotem Kreuz, Feldbetten-Andeutung, Generator, Lichter. |

## PHASE 3 — Spieler-Avatare (T-PORTRAIT)  →  `Resources/Avatars/player_variant_<0..7>.png`
8 wählbare Kommandanten, je eigenes Thema:
`0` Gasmaske/Ember · `1` Kapuzen-Aufklärer/Blau · `2` Bandana+Narbe/Grün · `3` Totenkopf-Kriegsbemalung/Rot ·
`4` Nachtsicht-Helm/Violett · `5` Offiziersmütze/Gold · `6` Panzervisier/Teal · `7` Veteran+Augenklappe/Stahlgrau.

## PHASE 4 — Einheiten (T-PORTRAIT)  →  `Resources/Avatars/unit_<Klasse>.png`
`unit_Infantry` Miliz (Tank, Schild, Bronze) · `unit_Shooter` Schütze (Scharfschütze, Karmesin, Fadenkreuz) ·
`unit_Vehicle` Fahrzeug-Crew (gepanzert, Stahlblau, mechanisch).

## PHASE 5 — Helden (T-PORTRAIT)  →  `Resources/Avatars/hero_<id>.png`
`hero_bastion` Schild-Offizier (Miliz) · `hero_vega` Scharfschützin · `hero_diesel` Mechaniker mit Schutzbrille ·
`hero_falke` beweglicher Feuerkraft-Spezialist · `hero_wall` breiter Formationsführer · `hero_kolben` brachialer
Brecher · `hero_schnitter` kapuzierter Zombie-Jäger (giftgrün).

## PHASE 6 — Gegner-Embleme (T-PORTRAIT)  →  `Resources/Avatars/enemy_<x>.png`
`enemy_zombie` toxisch-grünes Biohazard-Emblem (verrottetes Fleisch/Klauen) ·
`enemy_base` rote befestigte Festung mit Zinnen + Fadenkreuz.

## PHASE 7 — Icons (T-ICON)  →  `Resources/Icons/<kind>.png`
`food` (grüner Apfel/Ähre) · `wood` (Holzscheite) · `steel` (Stahlbarren) · `fuel` (Treibstoffkanister) ·
`gold` (Goldmünze) · `token` (oranger Event-Diamant) · `energy` (blauer Blitz) · `speedup` (Uhr/Chevrons) ·
`might` (roter Stern/Schwert) · `vip` (goldener Stern) · `build` (Kelle/Hammer).

---

## Empfohlene Reihenfolge (für maximale Konsistenz)
1. **Basisbild** (Anker) → 2. **HQ t1** als „Referenz-Gebäude" → 3. alle übrigen Gebäude „im Stil von HQ/Anker",
je Typ t1→t10 → 4. **Avatare** (erst ein Spieler als Referenz, dann Rest „im gleichen Porträt-Stil") →
5. **Einheiten/Helden/Gegner** → 6. **Icons**.

## Konsistenz-Regeln (immer dranhängen)
- „Gleicher Kunststil, gleiche Beleuchtung, gleiche Palette und gleicher Winkel wie die bisherigen Bilder."
- Bei Gebäuden: „schräge 3/4-Iso, ~45° gedreht, freigestellt, transparenter Hintergrund, kein Boden/Schatten,
  Auflagepunkt unten-mittig."
- Transparenz prüfen; notfalls „vollständig transparenter Hintergrund, freigestelltes Objekt" ergänzen.

## Dateien wohin
- Basis: `…/Resources/Ground/` · Gebäude: `…/Resources/Buildings2D/` · Avatare: `…/Resources/Avatars/`
- Icons: `…/Resources/Icons/`  (Ordner ggf. anlegen; nach dem Einlegen Unity fokussieren → Auto-Import).

Alle Detail-Prompts existieren separat: `ChatGPT_Prompt_Ground.md` (Basis), `ChatGPT_Prompt_HQ.md` (HQ-10),
`ChatGPT_Art_Prompt.md` (Gebäude/Avatare-Ersatzsatz). Dieses Master-Dokument ist der geordnete Gesamtplan.
