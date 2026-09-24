# Wall_tower (Beobachtungsturm) — S-Tier-Scaffolding (Kandidat)

## Identität

Schlanker Beobachtungsturm in Kachelmitte (Grundriss 1.2 × 1.2) mit
Wehrgang-Anschluss an beiden Seiten (x = ±1.50 nominal, gebaut bis ±1.47).
Schlüsselmerkmale: massiver Turmschaft, Plattform, Brüstung mit
Schiessscharten, geschützter Stand, Dach/Haube mit Turmkrone, Scheinwerfer
ab T6. Stein/Holz, helle Warn- und Lichtakzente, nie Wohnhaus, nie Kaserne,
nie Fabrik, nie HQ-Kommandosymbolik.

## Joint-Konvention (kompatibel mit Wall_straight)

- Footprint [3, 3]. Turm zentriert (0, 0), 1.2 × 1.2.
- Wehrgang-Anschluss auf Wehrgang-Höhe des Tiers an beiden Seiten:
  Oberkante W(T) = 0.80 + 0.22 × (T − 1), identisch zu Wall_straight.
- Brückenplatten: Oberkante = W(T), 0.6 breit bei z = 0, von Turmface
  (x = ±0.60) bis x = ±1.47 (nominale Fuge ±1.50, 0.03 Einzug wie
  ResearchLab-Datum 2.94). Dicke 0.08, Geländer niedrig.
- Turmkrone darüber, max = heightWorld je Tier.

## Verlauf (T1 → T10)

- T1: niedriger Schaft, kleine Plattform, niedrige Brüstung.
- T2: Eckstützen/Streben (Meilenstein Stützen), verstärkte Plattform.
- T3: höherer Schaft, Leiter, Verstärkungsband.
- T4: erste Aufbauten/Kanzel (Meilenstein Aufbauten), Kisten.
- T5: Lageranbau/Treppenblock, Warnbänder.
- T6: geschützter Stand (Meilenstein) + erster Scheinwerfer (light).
- T7: Standwände höher, Pfosten, zweiter Scheinwerfer, Kabel.
- T8: Brüstung mit Schiessscharten (Meilenstein), Eckpfeiler.
- T9: Ecktürmchen-Ansätze, verstärkte Krone, Lichtreihe.
- T10: massive integrierte Turmkrone mit Dach/Haube + Bake (Meilenstein).

## Messbare Ziele

- Jede Stufe < HQ-Höhe gleicher Stufe; T10 (4.00) deutlich unter HQ T10 (5.10).
- occupiedFootprintFraction: 0.25 → 0.60, streng monoton (Turm bleibt schlank;
  bewusst unter der 0.85-Schwelle des Standard-Family-Contracts).
- Wehrgang-Oberkanten: T1 0.80, T2 1.02, T3 1.24, T4 1.46, T5 1.68,
  T6 1.90, T7 2.12, T8 2.34, T9 2.56, T10 2.78.
- Max Bauhöhen = heightWorld je Tier (Toleranz +0.07, Bounds ±1.47, y ≥ 0).
- Alpha 0/255 in jeder Stufe wahr (echte Transparenz); kein Auto-Fit/Zoom.

## Status

Kandidat (Scaffolding angelegt), **nicht** installiert. Sichtfreigabe durch
Nutzer erforderlich, danach native Produktion (Blender), Baseline-Erstellung
und Runtime-Installation. KEIN Render, KEINE revisions/, KEINE Unity-Resources
in diesem Schritt.
