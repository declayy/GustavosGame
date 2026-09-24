# Wall_straight (Gerade Mauer) — r001 Baubericht

## Identität

Ein durchgehender gerader Mauerzug entlang der X-Achse durch die
Kachelmitte (z=0), Dicke 0.6 (z von -0.30 bis +0.30), Footprint [3,3].
Schlüsselmerkmale: massiver Mauerblock, Wehrgang-Bodenplatte auf der
Mauerkrone, Brüstung mit Zinnen/Scharten auf der Feldseite (Süd, z=-),
Anschlussköpfe an den Stössen (x=±1.50) zum Andocken von
Wall_corner / Wall_gate / Wall_tower. T1 Holz-Barrikade mit Stacheldraht,
T10 gewaltige Mauer mit Panzerhaut und massiven Anschlussköpfen.
Niemals Haus-, Kasernen-, Fabrik- oder HQ-Silhouette.

## Joint-Konvention Mauerverbund (alle 4 Wall-Module)

- Footprint [3,3]; Mauer verläuft entlang X durch z=0, Dicke 0.6.
- Wehrgang-Oberkante pro Tier T: 0.80 + 0.22*(T-1) — verbindlich:

| Tier | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|------|------|------|------|------|------|------|------|------|------|------|
| Wehrgang | 0.80 | 1.02 | 1.24 | 1.46 | 1.68 | 1.90 | 2.12 | 2.34 | 2.56 | 2.78 |

- Basis-Höhe (Mauerfuss bis Wehrgang) je Tier identisch in allen 4 Modulen.
- Volle Steinbrüstung 0.35 über Wehrgang ab T7 (T3 Erstauftritt);
  T1/T2 Palisadenkrone, T4–T6 provisorische niedrige Krone
  (Betonkern-Band / Geländer), damit jede Stufe unter
  heightWorld + 0.07 bleibt.
- Eck-/Tor-/Turm-Module docken bei x=±1.50 an (T10-Anschlussköpfe
  Pfeiler 0.5×0.9×H bei x=±1.35 definieren die Andockebene).

## Verlauf (T1 -> T10)

- T1: Holz-Barrikade mit Stacheldraht, Planken-Wehrgang auf 0.80.
- T2: GROSSE Holzverstrebung (A-Böcke + Längsholme beidseitig).
- T3: steinerner Mauerblock, erste Zinnenbrüstung (0.35), Südrampe.
- T4: GROSSER Betonkern-Band um den Schaft + Warnstreifen.
- T5: zweite Schale (Nord), verbreiterter Wehrgang, Ankerbolzen.
- T6: GROSSER Wehrgang-Ausbau: Geländer + Fackeln/Lampen + Schilde.
- T7: volle Steinbrüstung 0.35, Treppenaufgang Süd mit Lampe.
- T8: GROSSE Panzerhaut (Stahlplatten beidseitig) + Chevrons + Bolzen.
- T9: Kronenband, Pfeilervorlagen, Signalbake (kurz, unter H+0.07).
- T10: GROSSE massive Anschlussköpfe (0.5×0.9×H bei x=±1.35),
  Kappen + Baken: riesiger Torso, nie zweites HQ.

## Messbare Ziele

- Jede Stufe < HQ-Höhe gleicher Stufe (HQ r004: T1 1.66, T2 1.66,
  T3 2.38, T4 2.38, T5 2.38, T6 2.525, T7 3.55, T8 3.55, T9 4.27,
  T10 5.48). Wall: T1 1.00 … T10 3.90.
- occupiedFootprintFraction: 0.30 -> 0.70, streng monoton
  (Mauer belegt Streifen, nie Vollfläche).
- Jede Stufe ein GROSSES neues Element + helle Akzente
  (RMS-Lektion: klein/dunkel ist unsichtbar).
- min-adjacent-RGB-RMS > 0.0189 (Referenz-ShootingRange); Ziel > 0.025.
- Alpha 0/255 in jeder Stufe wahr (echte Transparenz); kein Auto-Fit/Zoom.
- Bounds: XZ innerhalb ±1.50 (Schaft), y >= 0,
  max <= heightWorld + 0.07 (T10-Köpfe definieren Andockebene ±1.50).

## Status

Kandidat (Scaffolding angelegt), **nicht** installiert. Sichtfreigabe durch
Nutzer erforderlich, danach Baseline-Erstellung und Runtime-Instaposition.
