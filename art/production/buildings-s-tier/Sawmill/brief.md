# Sawmill (Sägewerk) — r001 Baubericht

## Identität

Ein mechanisiertes Sägewerk: offener Sägetisch mit Kreissägeblatt, Gatter
(Rahmensäge), Holzstapel aus Balken und Stämmen, Zuführung, Ablänglinie und
Sortierung unter einer Sägehalle. Schlüsselmerkmale: Sägetisch mit flacher
Sägeblattscheibe, gestapelte Balken mit hellen Schnittflächen, Gatterrahmen,
Rollen-Ablänglinie, Sortierrechen, Stammzuführung mit Laufbrücke,
Schutzlager. Holz (wood/cutwood) dominant, warme Arbeitslichter, dezente
Warnsignale — aber klar handwerklich/hölzern und nie schwerindustriell.

## Verbotene Silhouetten

- Stahlwerk (NIEMALS Ofen, Schmelzglut, Schlacke, Schornsteinbatterie,
  molten/slag-Material).
- Wohnhausfassade (kein Satteldach-Idyll, keine Fensterläden, kein Vorgarten).
- Kaserne (keine geschlossenen Mannschaftsblocks mit Stallreihen).
- HQ-Symbole (keine Kommandotürme, keine Zwingersymbolik, kein Trio-Signal).
- Abgrenzung zum SteelMill: Holzstapel/Gatter/Kreissäge statt Ofen;
  zum Warehouse: Sägelinie statt reiner Lagerhalle.

## Verlauf (T1 -> T10)

- T1: offener Sägetisch mit Kreissägeblatt, loser Stammstapel, viel freie Fläche.
- T2: Gatter — großer Rahmensägen-Ständer mit Querbalken als neues Hauptelement.
- T3: fester Sägeblock (Gatterhaus) mit Dach über Tisch und Gatter.
- T4: Ablänglinie — lange Rollen-Auslaufstrecke als eigener Baukörper.
- T5: zweiter Stapel-Flügel mit Trockenschuppen und Planenabdeckung.
- T6: Sägehalle — Seitenwände und Dach schließen Kern und Linie ein.
- T7: Schutz-Eckblöcke + Späneabsaugung (redundantes Staubmodul, krisenfest).
- T8: dominant: Sortierzone mit Sortierrechen, gesicherter Hauptfassade,
  großer Arbeitslichtreihe.
- T9: Hülle fast geschlossen: Seitenbänder, abgedichtete Giebel, Anschlüsse.
- T10: integrierte Zuführung (Stammzufuhr mit Laufbrücke) plus Schutzlager
  unter einer Haube; nie zweites HQ.

## Messbare Ziele

- Jede Stufe < HQ-Höhe gleicher Stufe; T10 (3.60) deutlich unter HQ T10 (5.48).
- occupiedFootprintFraction: 0.36 -> 0.95, streng monoton.
- min-adjacent-RGB-RMS > 0.0189 (Referenz-ShootingRange); Ziel streben > 0.025.
- Jede Stufe ein GROSSES neues Element + helle Akzente (Schnittflächen,
  Warnbänder, Arbeitslichter) für klare Unterscheidbarkeit (RMS-Lektion).
- Alpha 0/255 in jeder Stufe wahr (echte Transparenz); kein Auto-Fit/Zoom.

## Status

Kandidat (native spezifiziert, **nicht** gerendert), **nicht** installiert.
Sichtfreigabe durch Nutzer erforderlich, danach Baseline-Erstellung und
Runtime-Instaposition.
