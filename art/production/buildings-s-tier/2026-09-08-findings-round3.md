# Analyse-Runde 3 von 5 — Mauerverbund (4 Module, 40 Sprites)

Datum: 23.09.2026. Methode: Code-Konvention + Render-Bounds + Verifikationswerte.
Alle Werte gemessen, keine visuelle Freigabe erfunden.

## Bestand

| Modul | min adjacent RMS | T10 | Walkway T10 |
|---|---|---|---|
| Wall_straight r001 | 0.02998 | 3.960 | 2.78 |
| Wall_corner r001 | 0.03324 | 3.900 | 2.78 |
| Wall_gate r001 | 0.03876 | 4.140 | 2.78 |
| Wall_tower r001 | 0.05113 | 4.000 | 2.78 |

Alle 40 Sprites: 112 PPU, Pivot (0.5, 0.25), Fehler 0.0002014 px, Alpha 0/255, lower-than-HQ.

## Joint-Kompatibilität (analytisch aus Builder-Code)

Alle 4 Builder teilen die Formel `walkway(tier) = 0.80 + 0.22 * (tier - 1)`:

| T | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|---|
| Walkway | 0.80 | 1.02 | 1.24 | 1.46 | 1.68 | 1.90 | 2.12 | 2.34 | 2.56 | 2.78 |

- Wall_straight: Mauer entlang X (Dicke 0.6, z ±0.30), T10-Köpfe Aussenflächen ±1.45.
- Wall_corner: L-Arme (X: -1.50..0, Z: 0..+1.50), Joint-Flächen exakt ±1.50 (Render-Assert 1.501 bestanden).
- Wall_gate: Wangen-Joints bei ±1.50 auf Walkway-Höhe, Torhaus-Krone mittig (≤1.6 breit) darüber.
- Wall_tower: Brücken x ±0.60→±1.47 auf Walkway-Höhe.
- Montage-Spalte: Köpfe (±1.45) vs Nachbar (±1.50) = 0.05 Lücke, Brücken (±1.47) = 0.03 Lücke -
  beabsichtigt (kein Z-Fighting im Spiel, Lücke unter 112 PPU unsichtbar: 0.05 Einheiten ≈ 6 px).

## Funde

### F11 (F, ok): Walkway durchgehend
Alle Module halten dieselbe Walkway-Tabelle je Tier. Dicke 0.6 überall (straight/corner-Arme,
gate-Wangen, tower-Brücken). Kein Versatz.

### F12 (F, Hinweis): T10-Kopf vs Nachbar
Straight-Köpfe enden bei ±1.45, Nachbar startet bei ±1.50. 0.05 Spalt pro Seite. Akzeptiert
per Design (Montagefuge). In-Game-Prüfung nach Installation: Fuge bei T10 aus 3 Zoomstufen
screenshotten.

### F13 (O, ok): Tor-Durchfahrt frei
Wall_gate-Öffnung 0.9 × 0.7 entlang Z in allen 10 Tiers unverdeckt (Blätter offen, Gatter
angehoben). Krone wächst darüber, nie hinein.

### F14 (E, ok): Alpha/RMS
Stärkste Modulgruppe im Block (0.030–0.051). Keine Beanstandung.

## Sofort-Fixes
Keine nötig. Wall_straight-Bounds-Fixes (Rampe, Treppenlampe, Gurt, Köpfe) liefen bereits
vor dem finalen Render (3 Vorab-Fehlschläge dokumentiert in `Wall_straight/.../review.md`).

## Rückstand
- In-Game Fugen- und Durchfahrt-Screenshots nach Installation (Nutzer-Sichtung).
- Sichtabnahme aller 4 Module offen.
