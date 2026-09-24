# Wall_gate (Torhaus) — r001 Baubericht

## Identität

Ein walled gatehouse als begehbarer Mauer-Durchlass: Torhaus in Kachelmitte
(Breite 1.6 in X, Tiefe 1.0 in Z), Durchfahrt entlang Z, flankiert von zwei
Wangen, die bei x=±1.50 auf Wehrgang-Höhe anschliessen. Schlüsselmerkmale:
offene Torblätter, Fallgatter (angehoben lesbar), Kontrollkammer über der
Durchfahrt, Schleuse (zweiter Torrahmen rückseitig), Zinnen, Pechnasen,
Torhaus-Krone mit Banner und Warnlicht. Wehrhaft/steinern, helle
Signalfarben nur als Akzente, nie Wohnhaus, nie Fabrik, nie HQ-Symbolik.

## Joint-Konvention (kompatibel mit Wall_straight)

- Footprint [3,3]. Torhaus: X ±0.80, Z ±0.50.
- Toröffnung: 0.9 breit (X ±0.45), Höhe 0.7 ab Boden (Y 0.07–0.77),
  bleibt bis T10 begehbar-offen lesbar (nie zubauen).
- Wangen/Joint-Flächen bei x=±1.50 halten Wehrgang-Oberkante des Tiers:
  0.80 + 0.22*(T-1) (T1 0.80 … T10 2.78).
- Torhaus-Krone (Mitte, Breite ≤1.6) darf über Wehrgang-Höhe ragen,
  max = heightWorld des Tiers.

## Verlauf (T1 -> T10)

- T1: enger Durchlass — zwei niedrige Wangen, Holz-Torblätter offen,
  Riegelbalken, Warnzeichen, Lampe.
- T2: Portal-Rahmen — Holzrahmen mit Oberbalken überspannt die Durchfahrt.
- T3: Steinbogen — Frontpilaster, Bogenband, Schlussstein.
- T4: Doppeltor — zwei offene Torblätter vorn, angehobenes Fallgatter lesbar.
- T5: Verstärkung — gepanzerte Eckpfosten, Fugendeck, Kantenlichter.
- T6: Turmkontrollen — Kontrollkammer über der Durchfahrt (Öffnung bleibt),
  Kontrollstände an den Wangen, Leitstand-Bake.
- T7: Oberband — obere Frontplatte mit Warnband und Lichtreihe,
  Stahlbeschläge an den Wangen.
- T8: Schleuse — zweiter Torrahmen rückseitig + offene Blätter, Zinnen,
  Pechnasen mit Guss-Schlitzen.
- T9: Flankentürme — zwei massive Tortürme mit Scharten, Bändern, Kappen.
- T10: Torhaus-Krone — monumentales Torhaus: gestufte Krone, Banner,
  Warnlicht; nie zweites HQ.

## Messbare Ziele

- Höhen: T1 1.10, T2 1.30, T3 1.70, T4 1.80, T5 1.95, T6 2.20, T7 2.60,
  T8 3.00, T9 3.50, T10 4.10 — jede Stufe < HQ-Höhe gleicher Stufe;
  T10 (4.10) deutlich unter HQ T10 (5.48).
- occupiedFootprintFraction: 0.30 -> 0.75, streng monoton.
- Toröffnung 0.9 x 0.7 in jeder Stufe frei (begehbar-offen lesbar).
- Bounds: |x| ≤ 1.50 (nur Joint-Flächen), sonst ±1.47; y ≥ 0;
  max ≤ heightWorld + 0.07.
- Jede Stufe: grosses neues Element + helle Akzente (Warn-/Licht-/Glas).
- Alpha 0/255 in jeder Stufe wahr (echte Transparenz); kein Auto-Fit/Zoom.

## Status

Kandidat (Scaffolding angelegt), **nicht** installiert. Sichtfreigabe durch
Nutzer erforderlich, danach Baseline-Erstellung und Runtime-Instaposition.
