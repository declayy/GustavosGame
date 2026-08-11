# ChatGPT-Prompt – Hauptquartier (HQ), 10 Stufen, immer mächtiger

Erzeugt das HQ in 10 Ausbaustufen (Stufe 1 = bescheidener Vorposten … Stufe 10 = gewaltige Kommando-Bastion),
im GLEICHEN Winkel wie das Basisbild, damit es sauber auf die Plaza passt.

**So benutzen:** Stil-Header vor JEDE Anfrage, dann je Stufe die Motivzeile. Speichern unter dem
Dateinamen in `GustavosGame\Codebereich\Client\Assets\Resources\Buildings2D\`.
**Wichtig:** Immer bitten „gleicher Stil, gleicher Winkel, gleiche Beleuchtung wie das vorherige Bild –
es ist DASSELBE Gebäude, nur weiter ausgebaut."

---

## STIL-HEADER (vor jede Anfrage kopieren)

```
Gebäude-Sprite für "Apocalypse Rising", ein düster-apokalyptisches Zombie-Iso-Strategiespiel.
STIL – EXAKT wie das Basisbild: stilisierter Comic-/Low-Poly-Look, KEIN Fotorealismus, NICHT warm/braun
und NICHT gritty-fotoreal. KÜHLE blaugraue Palette, verwitterter grauer Beton/Stahl, dezenter Rost, warm
leuchtende Fenster/Lampen nur als Akzent, ein paar rote Banner/Warnlichter. Kühle Nacht-Beleuchtung wie
die Basis. Klar lesbar.

WINKEL & TECHNIK (zwingend, für alle 10 gleich):
- FRONTALE, SYMMETRISCHE Iso-Ansicht: das Gebäude steht MITTIG und schaut mit seiner Vorderfront DIREKT
  ZUR KAMERA (auf uns gerichtet). Man sieht die Front + das Dach + nur ganz wenig von den Seiten.
  NICHT über die Ecke, NICHT um 45° gedreht, KEINE asymmetrische Eck-Ansicht. Leicht erhöhter Blickwinkel
  (~35° von oben), passend zum Basisbild.
- VOLLSTÄNDIG TRANSPARENTER Hintergrund. EIN einzelnes freistehendes Gebäude, kein Boden, kein Schatten,
  keine Bodenplatte darunter.
- Quadratischer Grundriss (das HQ ist das größte Gebäude). Auflagepunkt (Vorderkante der Basis) mittig an
  der UNTERKANTE. Hochkant, höchste Auflösung, Gebäude füllt den Rahmen.
- Kein UI, kein Text, keine Zahlen, keine Menschen.
```

---

## Die 10 Stufen  →  `Resources/Buildings2D/Headquarters_t<N>.png`

Es ist immer DASSELBE Hauptquartier – von Stufe zu Stufe größer, höher, stärker befestigt, mehr Technik,
mehr Licht, imposanter.

| Datei | Motivzeile (an den Stil-Header anhängen) |
|---|---|
| `Headquarters_t1.png` | Stufe 1: bescheidener befestigter Kommando-Vorposten – ein kleiner Beton-Bunker/Kommandostand mit einer Funkantenne, einer Fahne, Sandsäcken, wenigen Lichtern. Klein und rau. |
| `Headquarters_t2.png` | Stufe 2: verstärkter Kommandoposten – ein Stockwerk höher, zweite Antenne, kleiner Wachaufsatz, mehr Fenster/Lichter, Stacheldraht. |
| `Headquarters_t3.png` | Stufe 3: Kommandostation – 3 Stockwerke, Kommunikations-Schüssel, verstärkte Betonwände, ein Banner, Flutlicht. |
| `Headquarters_t4.png` | Stufe 4: befestigtes HQ – deutlich höher, Eck-Strebepfeiler, mehrere Antennen/Schüsseln, Scheinwerfer, glühende Kommandofenster. |
| `Headquarters_t5.png` | Stufe 5: Kommandozentrale – imposanter mehrstöckiger Beton-Bau, Radar, Satellitenschüsseln, ein zentraler Kommandoturm, Fahnen, viele erleuchtete Fenster. |
| `Headquarters_t6.png` | Stufe 6: Militär-HQ – größer, Panzerplatten, Geschützstellungen an den Ecken, zusätzliche Türme, Warnlichter. |
| `Headquarters_t7.png` | Stufe 7: Festungs-HQ – massiv, mehrere Türme, schwere Antennen-/Radaranlagen, Scheinwerfer, Kriegsbanner, glühende Fenster. |
| `Headquarters_t8.png` | Stufe 8: Zitadelle – aufragende befestigte Zitadelle, große Radar-Arrays, ein glühender Energie-/Reaktorkern, mehr Erhabenheit, kräftige Akzentlichter. |
| `Headquarters_t9.png` | Stufe 9: Kommando-Zitadelle – kolossal, mehrere Spitzen/Spires, schwere Befestigung, dramatische Beleuchtung, Banner, Leuchtfeuer, Energie-Glühen. |
| `Headquarters_t10.png` | Stufe 10: Apokalypse-Kommando-Bastion – das ultimative HQ: eine gewaltige, ehrfurchtgebietende befestigte Bastion mit hohen Spires, riesigen Antennen-/Radaranlagen, glühendem Energiekern, Suchscheinwerfern, Kriegsbannern und gold-roten Akzenten. Dominante, mächtigste Erscheinung. |

---

## Tipps für eine saubere Progression
1. Erst `Headquarters_t1` generieren. Dann: „Erzeuge Stufe 2 – DASSELBE Hauptquartier, weiter ausgebaut
   (größer/höher/stärker), im GLEICHEN Stil, GLEICHEN Winkel, GLEICHER Beleuchtung."
2. So Stufe für Stufe hochbauen – jede Stufe erkennbar mächtiger als die vorige, aber klar dasselbe Gebäude.
3. Transparenz prüfen: falls ein Hintergrund erscheint, ergänzen: „freigestellt, vollständig transparenter
   Hintergrund, kein Boden, kein Schatten".
4. Auflagepunkt: das Gebäude berührt die Bildunterkante mittig – dann steht es später sauber auf der Plaza.

Wenn du die 10 hast, leg sie in `Resources/Buildings2D/` ab – das Spiel nutzt automatisch die passende
Stufe (`Headquarters_t1` … `_t10`). Sag Bescheid, dann geht's ans Einbauen.
