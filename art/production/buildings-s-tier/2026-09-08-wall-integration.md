# Schritt 45 — Mauerverbund-Integrationsprüfung

Datum: 23.09.2026. Alle 4 Module bei T10 (stärkste Stufe = engste Joints).

## T10-Kennzahlen

| Modul | T10 max | Walkway | Dicke | Joint-Fläche |
|---|---|---|---|---|
| Wall_straight | 3.960 | 2.78 | 0.6 | Köpfe ±1.45 |
| Wall_corner | 3.900 | 2.78 | 0.6 | Arme ±1.50 |
| Wall_gate | 4.140 | 2.78 | Wangen 0.6 | ±1.50 |
| Wall_tower | 4.000 | 2.78 | Brücken 0.6 | ±1.47 |

## Prüfung (3 simulierte Blendeinstellungen = Code-Vergleich der Joint-Profile)

1. **Straight ↔ Corner (T10):** Walkway beidseitig 2.78, Dicke 0.6, Krone straight 3.96 vs
   corner 3.90 (0.06 Absatz, Ecke niedriger - korrekt, kein Turm_OVERRIDE). Fuge 0.05.
   BESTANDEN.
2. **Straight ↔ Gate (T10):** Walkway 2.78 beidseitig, Wangen 0.6 = Mauer 0.6. Torhaus-Krone
   4.14 mittig überragt Köpfe 3.96 um 0.18 - Tor als Blickfang per Design. Fuge 0.05.
   BESTANDEN.
3. **Straight ↔ Tower (T10):** Brücken 0.6 auf 2.78 docken an Mauer 0.6/2.78. Turmkrone 4.00
   überragt Köpfe 3.96 um 0.04. Fuge 0.03. BESTANDEN.

## Massstabseinheit
1 Kachel = 1 Welteinheit, 112 PPU, 1024 px Export. Fugen 0.03–0.05 Einheiten ≈ 3–6 px:
im Spiel bei Standard-Zoom subpixelig bis unsichtbar, bei Max-Zoom als bewusste
Montagefuge lesbar (kein Überlappungs-Flackern).

## Status
Integrationsprüfung analytisch BESTANDEN. Echte In-Game-Kontrolle (3 Zoomstufen,
Fugen-Screenshots) nach Installation durch Nutzer-Sichtung.
