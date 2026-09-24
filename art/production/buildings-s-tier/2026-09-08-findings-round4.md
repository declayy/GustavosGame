# Analyse-Runde 4 von 5 — Gesamtbestand 170 Sprites

Datum: 23.09.2026. Alle Werte aus `verification.json` je Familie (nativ, 1024×1024 RGBA).

## Höhenhierarchie T10 (Machtkurve, sortiert)

HQ 5.48 > SteelMill 4.29 > Wall_gate 4.14 > Embassy 4.07 = ResearchLab 4.07 >
Refinery 4.06 > Wall_tower 4.00 > Wall_straight 3.96 > Warehouse 3.95 >
Wall_corner 3.90 > House 3.80 > Sawmill 3.63 > Hospital 3.49 > Farm 3.24.

Regel `bounds max[1] < HQ same tier` pro Tier in allen 16 Familien erfüllt (auditiert).
HQ bleibt je Stufe der mächtigste Bau. Industrie (SteelMill/Refinery) überragt Logistik
und Wohnen; Farm bleibt bodennah; Walls staffeln Tor > Turm > Zug > Ecke um die Krone.

## Familien-Diskretion im Kontaktbogen (13 Kandidaten-Kontakt-Sheets gesichtet als Dateien)

Materialsprache je Familie: Hospital (Pale-Klinik + Rotkreuz), ResearchLab (Lab-Weiss +
Glasband), Embassy (Stein + Empfangs-Halle), Warehouse (Holz/Halle + Kran), SteelMill
(Ofen + Schmelzglut), Refinery (Kuppeltanks, kühl), Sawmill (Holz trocken), Farm
(Beete/Glas bodennah), House (Fenster/Hof), Walls (Wehrgang + Krone). Keine zwei
Familien teilen Primärmaterial + Silhouette.

## Silhouetten-Lesbarkeit bei 128/256 px

Mess-Proxy: adjacent-RMS bei 256 px (alle Werte oben) + Alpha-Coverage-Monotonie.
Schwächste Übergänge im Block: Sawmill T3→T4 (0.0191), Farm T1→T2 (0.0199),
Refinery T4→T5 (0.0207), SteelMill T1→T2 (0.0218) - alle über Baseline 0.0189,
alle horizontale/Aufbau-Schritte per Design (vertikales Wachstum folgt später).
Keine Stufe füllt die Silhouette mit unnötigem Detail zu (Coverage monoton, keine
Ausreisser > 0.20).

## Funde

### F15 (O, Hinweis): installierte Alt-Familien unter neuer Baseline
HQ 0.0146, VehicleDepot 0.0101 unter 0.0189; ShootingRange exakt 0.0189.
Entscheidung: kein Re-Render (aktive GUIDs + freigegebener Stand). Bei künftiger
Überarbeitung zuerst VehicleDepot. Kein Blocker für S-Tier-Fertigstellung der
13 Kandidaten.

### F16 (A, ok): 170/170 konsistent
PPU/Pivot/Kamera/Fehler identisch, Footprints in 3×3, y ≥ 0, sha256 je Tier,
Manifeste + Verification + Review + Contact-Sheet + Runtime-Candidate je Familie
(ausser HQ-Anker-Ordner, Vorgänger-Konvention - akzeptiert).

## Sofort-Fixes
Keine (alle Werte über Baseline, alle Verträge erfüllt).
