# ChatGPT Bild-Prompt – Apocalypse Rising (alle Gebäude & Avatare)

> **So benutzt du das:** Kopiere zuerst den **STIL-HEADER** in ChatGPT (GPT-4o Bildgenerierung).
> Hänge dann für jedes Asset die **eine Motivzeile** aus der Liste an und lass ein Bild erzeugen.
> Speichere jedes Bild **exakt unter dem angegebenen Dateinamen** in den Ordner
> `GustavosGame/Codebereich/Client/Assets/Resources/…` – dann ersetzt es automatisch das Platzhalter-Art im Spiel.
> Wichtig für gleichmäßigen Look: **immer denselben Stil-Header** verwenden und ChatGPT bitten, den Stil des
> vorherigen Bildes beizubehalten ("same art style, same lighting, same isometric angle as before").

---

## STIL-HEADER (vor JEDE Anfrage kopieren)

```
Erzeuge ein Spiel-Asset für "Apocalypse Rising", ein düster-apokalyptisches Zombie-Strategiespiel
(mobiler Iso-4X-MMO-Look, ähnlich Last Empire War Z, aber im stilisierten Comic-/Low-Poly-Stil).

STIL:
- Stilisierter Comic-/Low-Poly-Look, KEIN Fotorealismus. Klare Formen, saubere Kanten, weiche Schattierung.
- Stimmung: düster-apokalyptisch, nächtlicher Sturm, kühle blau-graue Grundtöne, warm leuchtende Fenster/Lichter.
- Gedämpfte, harmonische Palette (Beton-Grau, Oliv, Stahlblau, Rost-Braun) + einzelne warme/neonartige Akzente.
- Leichte Verwitterung/Endzeit-Details (Rost, Sandsäcke, boarded windows), aber ordentlich und lesbar – kein Matsch.

TECHNIK (zwingend gleich für ALLE Assets dieser Kategorie):
- ISOMETRISCHE Ansicht, ~30° Blickwinkel von oben, von der vorderen Ecke gesehen,
  sodass ZWEI Wandflächen + das Dach sichtbar sind (klassischer Iso-Würfel). Immer exakt derselbe Winkel.
- VOLLSTÄNDIG TRANSPARENTER Hintergrund (PNG mit Alpha). KEIN Boden, KEIN Schatten unter dem Objekt
  (die Spielszene fügt Kachel und Schatten selbst hinzu).
- Objekt zentriert, die vordere Boden-Ecke (Auflagepunkt) sitzt mittig an der UNTERKANTE des Bildes.
- Auflösung: hochkant, ca. 768 × 1024 px, Objekt füllt den Rahmen (kleiner Rand).
- Ein einzelnes freistehendes Objekt, keine Beschriftung, kein UI, kein Text im Bild.
```

---

## GEBÄUDE  →  Ordner `Assets/Resources/Buildings2D/`

**Dateiname je Gebäude:** `<Typ>.png` (gilt für alle Stufen)
– optional für Stufen-Progression zusätzlich `<Typ>_t1.png` … `<Typ>_t10.png`
(t1 = frisch/klein, 2 Etagen … t10 = groß/ausgebaut, ~10 Etagen, mehr Licht & Aufbauten).

| Datei | Motivzeile (an den Stil-Header anhängen) |
|---|---|
| `Headquarters.png` | Kommandozentrale: hoher Büroturm mit abgesetztem oberen Segment (Setback), Antennenmast, roter Kommando-Fahne, leuchtenden Fenstern. |
| `Farm.png` | Farm/Gewächshaus: niedriges Gebäude mit Giebeldach, daneben ein rundes Getreidesilo und ein kleines Windrad. |
| `Sawmill.png` | Sägewerk: niedrige Mühle mit Giebeldach, großes vertikales Kreissägeblatt, gestapelte Baumstämme. |
| `Warehouse.png` | Lagerhaus: breites flaches Gebäude mit Wellblech-Giebeldach, gestapelte Frachtcontainer daneben, Ladetor. |
| `SteelMill.png` | Stahlwerk: industrielle Halle mit zwei hohen zylindrischen Schloten, orange glühende Öffnungen, etwas Rauch. |
| `Refinery.png` | Raffinerie: Cluster aus großen zylindrischen Öl-Tanks (mit gewölbten Deckeln) + kleines Kontrollhaus + Rohre. |
| `Barracks.png` | Kaserne: niedriger Fort-Block mit Zinnen, aufragender Wachturm mit Fahne, Sandsäcke am Eingang. |
| `ShootingRange.png` | Schützenstand: langgestrecktes flaches Gebäude mit einer großen Zielscheibe auf dem Dach. |
| `VehicleDepot.png` | Fahrzeughalle: breite Halle mit halbrundem Tonnendach (Quonset), mehrere große Garagentore vorne. |
| `Hospital.png` | Lazarett: heller Klinik-Block mit großem rotem Kreuz an der Fassade + Rotkreuz-Schild und Helipad-Ring auf dem Dach. |
| `ResearchLab.png` | Forschungslabor: techblauer Block mit großer glänzender Kuppel auf dem Dach + Satellitenschüssel/Antenne, blaue Leucht-Sensoren. |
| `Embassy.png` | Botschaft: würdevoller Block mit zentraler Kuppel, Säulen-Portikus vorne und zwei Fahnen. |
| `House.png` | Wohnhaus: kleines mehrstöckiges Wohngebäude mit steilem Giebeldach, Schornstein, warm erleuchteten Fenstern. |

---

## AVATARE  →  Ordner `Assets/Resources/Avatars/`

**Für Avatare gilt ein EIGENER Technik-Block** (ersetze den TECHNIK-Teil des Headers durch diesen):

```
TECHNIK (Avatare):
- Brustporträt (Kopf + Schultern), frontal/leicht angewinkelt, Comic-/Stilisiert.
- QUADRATISCH 1024 × 1024 px, transparenter Hintergrund (oder dezent dunkler Vignetten-Hintergrund).
- Figur zentriert, füllt den Rahmen. Kein Text, kein Rahmen, keine Waffe vor dem Gesicht.
- Einheitliche Beleuchtung & Palette wie die Gebäude (düster-apokalyptisch, warme Kante).
```

### 8 wählbare Spieler-Avatare (Kommandanten)
| Datei | Motivzeile |
|---|---|
| `player_variant_0.png` | Kommandant mit Gasmaske, Ember-orange Akzent, Endzeit-Militär. |
| `player_variant_1.png` | Aufklärer mit Kapuze und Visier-Streifen, stahlblauer Akzent. |
| `player_variant_2.png` | Kämpfer mit Bandana und Narbe, toxisch-grüner Akzent. |
| `player_variant_3.png` | Krieger mit bleicher Totenkopf-Kriegsbemalung, blutroter Akzent. |
| `player_variant_4.png` | Soldatin mit Nachtsicht-Helm (grün leuchtende Röhren), violetter Akzent. |
| `player_variant_5.png` | Offizier mit Schirmmütze und Kokarde, goldener Akzent. |
| `player_variant_6.png` | Kämpfer mit Panzer-/Schweißer-Visier (leuchtender Schlitz), Teal-Akzent. |
| `player_variant_7.png` | Veteran mit Augenklappe und Helm, stahlgrauer Akzent. |

### Einheiten-Klassen (Truppen-Porträts)
| Datei | Motivzeile |
|---|---|
| `unit_Infantry.png` | Miliz-Soldat (Tank/Frontkämpfer): schwer gepanzert, Schild, bronzefarbene Töne, robust. |
| `unit_Shooter.png` | Schütze (Glaskanone/DPS): Scharfschützen-Optik, leichtes Gear, karmesinrote Akzente, Fadenkreuz-Motiv. |
| `unit_Vehicle.png` | Fahrzeug-Crew (Premium-Elite): gepanzerter Fahrzeug-Kämpfer mit Helm/Brille, stahlblau, mechanisch. |

### Helden / Offiziere
| Datei | Motivzeile |
|---|---|
| `hero_bastion.png` | Held "Bastion": massiver Schild-Offizier der Miliz, defensiv, Panzerung, ruhig-entschlossen. |
| `hero_vega.png` | Heldin "Vega": Scharfschützin, fokussiert, ein Auge zugekniffen, karmesinrote Akzente. |
| `hero_diesel.png` | Held "Diesel": ölverschmierter Mechaniker mit Schutzbrille, Fahrzeug-Spezialist, stahlblau. |
| `hero_falke.png` | Held "Falke": beweglicher Feuerkraft-Spezialist (Schützen & Fahrzeuge), scharfer Blick. |
| `hero_wall.png` | Held "Wall": Formationsführer, breit, schützend, Miliz & Schützen. |
| `hero_kolben.png` | Held "Kolben": brachialer Brecher, kräftig, Miliz & Fahrzeuge, kantig. |
| `hero_schnitter.png` | Held "Schnitter": Zombie-Jäger-Spezialist, kapuziert, kaltblütig, giftgrüne Akzente. |

### Gegner-Embleme
| Datei | Motivzeile |
|---|---|
| `enemy_zombie.png` | Zombie-Nest-Emblem: toxisch-grünes Biohazard-Symbol mit verrottetem Fleisch/Klauen, bedrohlich. |
| `enemy_base.png` | Feindliche Basis-Emblem: rote befestigte Festung mit Mauerzinnen und Fadenkreuz, aggressiv. |

---

## Tipps für einen einheitlichen Look (wichtig!)
1. **Immer denselben Stil-Header** vorne dranhängen und ergänzen: *"Behalte exakt denselben Kunststil, dieselbe
   Beleuchtung und denselben isometrischen Winkel wie im vorherigen Bild bei."*
2. **Erst ein Referenz-Gebäude** (z. B. `Headquarters`) generieren, dann sagen:
   *"Erzeuge jetzt im GLEICHEN Stil: [nächste Motivzeile]"*. So bleibt die Serie konsistent.
3. **Transparenz prüfen:** Falls ChatGPT einen Hintergrund malt, ergänze: *"vollständig transparenter Hintergrund,
   freigestelltes Objekt, kein Boden, kein Schatten"*. Notfalls Hintergrund nachträglich freistellen.
4. **Bounding/Auflagepunkt:** Für Gebäude wichtig, dass die Figur die Bildunterkante mittig berührt (Auflagepunkt),
   damit sie im Spiel sauber auf der Kachel steht.
5. **Optional Stufen:** Wenn du Progression willst, generiere je Gebäude 3 Varianten (klein/mittel/groß) und speichere
   sie als `<Typ>_t1.png`, `<Typ>_t5.png`, `<Typ>_t10.png` – das Spiel nutzt automatisch die passende Stufe.

## Wohin die Dateien
- Gebäude:  `GustavosGame/Codebereich/Client/Assets/Resources/Buildings2D/`
- Avatare:  `GustavosGame/Codebereich/Client/Assets/Resources/Avatars/`
(Ordner ggf. anlegen. Nach dem Einlegen Unity kurz fokussieren → importiert automatisch, ersetzt die Platzhalter.)
