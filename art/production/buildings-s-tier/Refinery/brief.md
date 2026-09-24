# Refinery (Raffinerie) — r001 Baubericht

## Identität

Eine gepanzerte Raffinerie zur Treibstoffaufbereitung: zylindrische Tanks mit
Kuppeldeckel statt Öfen, erhöhte Rohrbrücken statt Schornsteinreihen,
Auffangwannen und Prozessbehälter statt Schlackehalden, dazu ein
Sicherungsring mit Tor. T1 ist eine kleine Treibstoffaufbereitung (ein Tank
in Wanne, Handpumpe, Fässer), T10 ist eine gepanzerte Raffinerie mit
Doppeltanks, flachem Verdichtungsblock und geschlossenem Sicherungsring.
NIEMALS Rohrwald (kein ungeordnetes Rohrdickicht), NIEMALS Stahlwerk-Ofen
(kein Hochofen, keine Gießhalle, keine Schlacke, kein Glühabstich),
NIEMALS Wohnhaus (kein Satteldach, keine Fensterläden) und NIEMALS HQ
(kein Kommandoturm, keine Trio-Symbolik).

## Verbotene Silhouetten

- Stahlwerk (kein Ofenmantel, keine Gießhalle, keine Schlackerinne, kein
  Glüh-/Schmelz-Akzent, keine Schornsteinbatterie).
- Rohrwald (kein ungeordnetes Rohrdickicht; Rohre laufen nur gebündelt auf
  Brücken und Registern).
- Wohnhausfassade (kein Satteldach, keine Fensterläden, kein Vorgarten).
- HQ-Symbole (kein Kommandoturm, keine Zwingersymbolik, kein Trio-Signal).

## Verlauf (T1 -> T10)

- T1: Treibstoffaufbereitung — ein Kleintank in Auffangwanne, Handpumpe,
  zwei Fässer, Torplatte, Arbeitslichtmast.
- T2: Tankschutz — zweiter Tagestank plus L-förmige Schutzmauer mit
  Warnbändern und Übergangstrasse.
- T3: fester Raffineriekern mit Dach, Bedientür, Rohrgestell und
  Arbeitslichtreihe.
- T4: eigene Rohrbrücke auf Stahlbeinen mit drei Produktlinien,
  Fallleitungen und Unterlicht.
- T5: Absetzbecken mit Rohölspiegel plus liegender Tagesbehälter auf
  Sätteln (zweiter Prozessflügel).
- T6: Prozessbehälter — hoher Kuppelbehälter mit Bühne, Leiter und
  Geländer (Westseite).
- T7: Sicherungs-Eckblöcke mit Warnbändern, Sockelband und zweiter,
  oberer Rohrbrücke (krisenfest).
- T8: dominant: Doppeltanks (zwei Großtanks) mit gemeinsamem
  Rohrverteiler und Lichtmast.
- T9: Hülle fast geschlossen: hohe Seitenbänder, Eckpilaster, gekoppeltes
  Rohrregister, Deckband.
- T10: flacher Verdichtungsblock mit kurzen Entlastungsstutzen plus
  vollständigem niedrigem Sicherungsring mit Torhaus; nie Ofen, nie
  Schornsteinbatterie, nie HQ-Turm.

## Messbare Ziele

- Jede Stufe < HQ-Höhe gleicher Stufe (HQ r004: T1 1.66, T2 1.66, T3 2.38,
  T4 2.38, T5 2.38, T6 2.525, T7 3.55, T8 3.55, T9 4.27, T10 5.48).
  Refinery: T1 1.25, T2 1.40, T3 1.85, T4 1.90, T5 2.00, T6 2.20,
  T7 2.70, T8 3.10, T9 3.60, T10 4.10 (T10 deutlich unter HQ T10).
- occupiedFootprintFraction: 0.36 -> 0.95, streng monoton.
- Jede Stufe bringt mindestens ein GROSSES neues Element (neuer Tank,
  neue Brücke, neuer Ring) plus Warn-/Arbeitslicht-Akzente, damit
  min-adjacent-RGB-RMS > 0.0189 bleibt (Lektion SteelMill T5: kleine
  dunkle Anbauten sind unsichtbar).
- Alpha 0/255 in jeder Stufe wahr (echte Transparenz); kein Auto-Fit/Zoom.

## Status

Kandidat (Scaffolding angelegt, nativ noch nicht gerendert), **nicht**
installiert. Sichtfreigabe durch Nutzer erforderlich, danach
nativ-r001-Render, Baseline-Erstellung und Runtime-Instaposition.
