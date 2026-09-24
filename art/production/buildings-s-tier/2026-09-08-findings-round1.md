# Analyse-Runde 1 von 5 — HQ bis SteelMill (9 Familien, 90 Sprites)

Datum: 23.09.2026. Werkzeug: `family_qa.py` (Bounds/Lower-than-HQ, RGBA-Extrema, Alpha-Coverage,
adjacent normalized RGB-RMS bei 256 px). Alle Werte gemessen, keine visuelle Freigabe erfunden.

## Bestand

| Familie | Revision | min adjacent RMS | T10 vs HQ T10 (5.480) | alpha 0/255 alle Tiers |
|---|---|---|---|---|
| Headquarters | r004 (installiert) | 0.01463 | Referenz | ja |
| Barracks | r002 (installiert) | 0.02649 | lower | ja |
| VehicleDepot | r001 (installiert) | 0.01013 | lower | ja |
| ShootingRange | r001 (installiert) | 0.01893 (= Baseline) | lower | ja |
| Hospital | r001 (Kandidat) | 0.03171 | 3.490 lower | ja |
| ResearchLab | r001 (Kandidat) | 0.02882 | 4.070 lower | ja |
| Embassy | r001 (Kandidat) | 0.02700 | 4.070 lower | ja |
| Warehouse | r001 (Kandidat) | 0.02354 | 3.950 lower | ja |
| SteelMill | r001 (Kandidat) | 0.02184 | 4.290 lower | ja |

Kamera/PPU/Pivot/Projection in allen 9 Familien identisch (112 PPU, Pivot 0.5/0.25,
`unity-ortho-30-minus45-v1`, max. Projektionsfehler 0.0002014 px überall).

## Funde

### F1 (O, mittel): installierte Alt-Familien schwächer differenziert als neue Kandidaten
HQ (0.0146), VehicleDepot (0.0101) und ShootingRange (0.0189) liegen unter oder auf der
Baseline, alle fünf neuen Kandidaten darüber (0.0218–0.0317). Kein Handlungszwang für
diese Runde: Neu-Render installierter Familien würde aktive `.meta`-GUIDs und den
freigegebenen Spielstand berühren. Rückstand: bei einer späteren Überarbeitung zuerst
VehicleDepot prüfen (schwächster Wert im Block).

### F2 (F/O, behoben): SteelMill T4 → T5 unsichtbar (RMS 0.0089)
Erster Render: Flügelwachstum ohne Lesbarkeit. Behoben in `source/build_native_r001.py`
(Flügel-Abluft + Glühstreifen + Warnband + Front-Ladekran + Schlackenrinne), neu gerendert,
jetzt 0.0327. Schwächste SteelMill-Transition ist nun T1 → T2 (0.0218, über Baseline).
Dokumentiert in `SteelMill/revisions/r001/review.md`.

### F3 (O, offen): Warehouse (0.0235) und SteelMill (0.0218) unter Familien-Ziel 0.025
Über der verbindlichen 0.0189-Baseline, unter dem angestrebten 0.025-Ziel. Kein Re-Render:
beide Familien lesen pro Stufe klar (schwächste Übergänge T4 → T5 bzw. T1 → T2 sind
horizontale bzw. Aufbauschritte per Design). Rückstand: bei Runde 4 im Gesamtvergleich
gegen Farm/House/Walls erneut prüfen.

### F4 (A, ok): Höhenhierarchie eingehalten
T10-Staffelung: Hospital 3.49 < Warehouse 3.95 < Embassy/ResearchLab 4.07 < SteelMill 4.29,
alle < HQ 5.48.
Pro-Tier-Vergleiche alle `lower: true`. Keine Familie konkurriert mit der HQ-Silhouette.

### F5 (E, ok): Alpha/Transparenz überall echt
Alle 90 Sprites 1024×1024 RGBA mit Alpha 0 und 255 je Tier, kein Auto-Fit/Zoom, alle
Footprints innerhalb 3×3, alle Bounds y ≥ 0.

## Sofort-Fixes (max. 3)
1. SteelMill T5-Verstärkung — erledigt (Re-Render + Re-Verify, s. F2).
2. ResearchLab T3-Filterrail verkleinert (heightWorld 1.95) — erledigt bei Schritt 8.
3. Dritter Fix-Slot nicht benötigt: keine weiterenBlocking-Funde.

## Rückstand für Runde 4/5
- F1 (VehicleDepot-Schwäche), F3 (Warehouse/SteelMill unter 0.025) erneut prüfen.
- Sichtabnahme durch Nutzer für alle 5 Kandidaten weiter offen (Guardrail: keine Installation).
- Unity-Importcheck (Tier-Zuordnung, Bodenkontakt, Sortierung) für alle Kandidaten offen.
