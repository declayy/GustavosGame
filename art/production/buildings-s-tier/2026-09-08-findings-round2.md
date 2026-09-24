# Analyse-Runde 2 von 5 — HQ bis House (13 Familien, 130 Sprites)

Datum: 23.09.2026. Werkzeug: `family_qa.py`. Alle Werte gemessen, keine visuelle Freigabe erfunden.

## Bestand (neue Kandidaten dieser Runde)

| Familie | min adjacent RMS | T10 vs HQ T10 (5.480) | alpha 0/255 | PPU/Pivot/Kamera |
|---|---|---|---|---|
| Refinery r001 | 0.02067 | 4.060 lower | ja | identisch |
| Sawmill r001 | 0.01907 | 3.630 lower | ja | identisch |
| Farm r001 | 0.01991 | 3.235 lower | ja | identisch |
| House r001 | 0.02865 | 3.720 lower | ja | identisch |

Gesamtblock HQ–House: 13 Familien, 130 Sprites, alle lower-than-HQ, alle Alpha-Extrema ok,
alle Footprints in 3×3, alle Projektionsfehler 0.0002014 px.

## Funde

### F6 (F/O, behoben): drei schwache Übergänge unter Baseline
Erste Renders: Refinery T5→T6 0.0155 (Behälter hinten-links verdeckt), Sawmill T3→T4
0.0185 (flaches Auslaufbett), Farm T1→T2 0.0166 + T4→T5 0.0159 (niedrige Rohre/Kästen).
Behoben: Refinery Front-Rohrverteiler + Armaturen + Lichtleiste (jetzt 0.0278),
Sawmill Hängesäge + Warnstreifen (jetzt 0.0191), Farm Sprinklermast + Wimpel
(jetzt 0.0199) und Windschutzwand + Bogenlicht (jetzt 0.0542). Neu-Renders + Re-Verify je
Familie. Regel bestätigt: jede Stufe braucht ein grosses frontseitiges Element.

### F7 (O, offen): Sawmill-Marge hauchdünn (0.01907 vs 0.01890)
Nur 0.0002 über Baseline. Schwächster Übergang T3→T4 trotz Fix. Kein dritter Render:
die Hängesäge trägt, weitere Anbauten würden T4 überladen. Rückstand: Runde 4 prüft
Sawmill im direkten Nebenvergleich gegen SteelMill (Holz vs Stahl) erneut.

### F8 (O, ok): Familien-Diskriminierung im Nebenvergleich
Refinery (Kuppeltanks, kühl) vs SteelMill (Ofenmaul, heiss) vs Sawmill (Holz, trocken)
vs Farm (Beete/Glas, bodennah) vs House (Fenster/Hof, bewohnt): Material- und
Höhenstaffelung T10 3.24/3.63/3.72/4.06 vs Industrie 4.07–4.29 tragen die Trennung.
Kein Verwechslungsrisiko zwischen den vier neuen Familien.

### F9 (E, ok): keine unnötigen Rauschflächen
Alpha-Coverage steigt monoton mit Tiers in allen vier Familien (T1 ~0.06–0.16,
T10 ~0.11–0.16). Keine Shock-Spots: hellste Elemente sind Arbeitslichter/Warnbänder
per Design, keine Beacon-Überstrahlung.

### F10 (A, ok): Massstab/Pivot konsistent
Alle 40 neuen Sprites 1024×1024 RGBA, 112 PPU, Pivot (0.5, 0.25), kein Auto-Fit/Zoom.

## Sofort-Fixes (max. 3)
1. Refinery T6-Verstärkung — erledigt. 2. Sawmill T4-Verstärkung — erledigt.
3. Farm T2+T5-Verstärkung — erledigt (zählt als ein Familien-Fix).

## Rückstand für Runde 4/5
- F7 (Sawmill-Marge), F1 (VehicleDepot), F3 (Warehouse/SteelMill unter 0.025).
- Sichtabnahme: jetzt 9 Kandidaten (Hospital, ResearchLab, Embassy, Warehouse, SteelMill,
  Refinery, Sawmill, Farm, House) ohne Installation.
- Unity-Importcheck für alle Kandidaten offen.
