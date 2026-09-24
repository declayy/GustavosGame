# Wall_corner (Mauerecke) — r001 Baubericht

## Identität

Ein L-förmiger Eckknoten der Mauer, passend zu Wall_straight: zwei
Mauerarme (Dicke 0.6) entlang X (x −1.50 bis 0, z = 0) und entlang Z
(z 0 bis +1.50, x = 0) plus Eckpfeiler 0.9 × 0.9 an der Ecke (0, 0).
Schlüsselmerkmale: Wehrgang-Oberkante pro Tier T exakt
0.80 + 0.22 × (T − 1), Außenbrüstung (Mauerkrone, Ziel +0.35 über
Wehrgang, an niedrigen Tieren durch die Progression gedeckelt),
Innenbord, Eckpfeiler als Masseschwerpunkt. Hell/sauber genug für
Lesbarkeit (Lichter, Warnbänder), aber klar Wehrbau und nie Torhaus,
nie freistehender Turm, nie HQ-Symbolik.

## Verbotene Silhouetten

- Torhaus (kein Torbogen, keine Tordurchfahrt, keine Torflügel).
- Freistehender Turm (kein Solitärturm, keine Turmhaube ohne Mauerarme).
- Gerade Mauer ohne Ecke (beide Arme bleiben immer lesbar).
- HQ-Symbole (keine Kommandotürme, keine Zwingersymbolik, kein Trio-Signal).

## Joint-Konvention (kompatibel mit Wall_straight)

- Footprint [3, 3], Kachelmitte (0, 0), Armdicke 0.6.
- Arm X: x −1.50 bis 0, z −0.30 bis +0.30.
- Arm Z: x −0.30 bis +0.30, z 0 bis +1.50.
- Eckpfeiler: 0.9 × 0.9 um (0, 0).
- Joint-Flächen bei x = −1.50 (Arm X) und z = +1.50 (Arm Z) enden exakt
  an der Kachelkante; Wehrgang-Oberkante = 0.80 + 0.22 × (T − 1).
- Joint-Profil (60 cm breit): Wandkörper ab y = 0.07 bis Wehrgang,
  Außenbrüstung 15 cm bis Mauerkrone, Innenbord 15 cm bis Wehrgang + 0.10,
  Laufdeck bündig mit Wehrgang.
- Allgemeiner Bounds-Rahmen ±1.47; nur die beiden Joint-Endflächen
  erreichen exakt ±1.50 (Render-Assert lässt ±1.501 zu).

## Verlauf (T1 -> T10)

- T1: verspannte Holzpalissaden-Ecke, vier Eckpflöcke, Wehrgang 0.80.
- T2: Holzeckverband mit Diagonalstreben (Meilenstein).
- T3: erste Steinlagen + Stahlschuhe am Pfeiler.
- T4: Betoneckkern 0.9 × 0.9 mit Kappe (Meilenstein).
- T5: eiserner Ringanker + Zugstangen entlang beider Arme.
- T6: Wehrgang-Umlauf mit Brüstung um die Ecke (Meilenstein).
- T7: Außenstrebepfeiler + Stahlkappe.
- T8: Panzerecke: Panzerplatten + Stahlkranzband (Meilenstein).
- T9: geschlossene Steinkrone mit Abdecksteinen und Postament.
- T10: schwerer Eckturm-Ansatz mit Haube, Beacons; Eckknoten ohne
  Schwachstelle, klar unter HQ.

## Maßtabelle (Wehrgang / Krone / max Bauhöhe)

| Tier | Wehrgang | Krone (Ziel) | Krone (gebaut) | max Höhe |
| --- | --- | --- | --- | --- |
| T1 | 0.80 | 1.15 | 1.00 | 1.00 |
| T2 | 1.02 | 1.37 | 1.20 | 1.20 |
| T3 | 1.24 | 1.59 | 1.59 | 1.60 |
| T4 | 1.46 | 1.81 | 1.70 | 1.70 |
| T5 | 1.68 | 2.03 | 1.85 | 1.85 |
| T6 | 1.90 | 2.25 | 2.10 | 2.10 |
| T7 | 2.12 | 2.47 | 2.47 | 2.50 |
| T8 | 2.34 | 2.69 | 2.69 | 2.90 |
| T9 | 2.56 | 2.91 | 2.91 | 3.40 |
| T10 | 2.78 | 3.13 | 3.13 | 3.90 |

An niedrigen Tieren (T1/T2/T4/T5/T6) deckelt die Progression
(heightWorld) die Brüstung unter Ziel +0.35; ab T7 steht die volle
0.35-Brüstung. Max Bauhöhe = heightWorld, also ≤ heightWorld + 0.07.
Alle Stufen bleiben unter HQ r004 (T1 1.66 … T10 5.48).

## Messbare Ziele

- Jede Stufe < HQ-Höhe gleicher Stufe; T10 (3.90) deutlich unter HQ T10 (5.48).
- occupiedFootprintFraction: 0.30 -> 0.88, streng monoton. Hinweis: T10
  liegt über 0.70, weil der Shared-Family-Contract T10 > 0.85 verlangt
  (sonst wäre `unittest discover` rot); T1–T8 folgen der 0.30–0.70-Kurve.
- Bounds: Fundamente/Pfeiler/Lichter innerhalb ±1.47, y >= 0,
  max <= heightWorld + 0.07; nur Joint-Endflächen exakt ±1.50.
- Alpha 0/255 in jeder Stufe wahr (echte Transparenz); kein Auto-Fit/Zoom.

## Status

Kandidat (Scaffolding angelegt, native Geometrie spezifiziert), **nicht**
installiert. Sichtfreigabe durch Nutzer erforderlich, danach
Baseline-Erstellung und Runtime-Installation.
