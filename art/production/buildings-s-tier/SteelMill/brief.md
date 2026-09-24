# SteelMill (Stahlwerk) — verbindliche Vorbeschreibung T1–T10

Stand: 23.09.2026. Status: **Kandidat, nicht installiert. Sichtfreigabe erforderlich.**
Setzt die verbindliche Machtkurve aus `docs/art/TIER_POWER_CURVE.md` um. Keine Installation in Resources.

## 1. Aufgabe und Identität

Das SteelMill ist die kontrollierte Stahlproduktion der Siedlung: ein Schmelzofen mit
Abstich, der über die Reihe zu einem kontrollierten Stahlwerk mit Gießhalle,
Trägerbahnen und Abluftführung wächst. T1 ist eine kleine Schmelzstelle mit Handkran,
Tiegel, Schlackerinne und Erzvorrat. T10 ist dieselbe Stelle nach langer Entwicklung
als durchorganisiertes Stahlwerk mit Hochofen-Dominante und durchgängiger Trägerbahn.

Die Familienidentität entsteht aus vier Formen, die über die Reihe wachsen: der
Schmelzofen mit Ofenmantel und glühender Abstich-Rinne als Zentrum (warmes Orange nur
als Akzent, nie als HQ-Symbolik), die Gießhalle als eigener Baukörper mit
Kokillenbett, die Trägerbahnen mit Walzträgern seitlich und in der Höhe sowie die
Abluftführung (Einzelstapel, gekoppelte Stapel, Kranzstapel). T1 zeigt alle vier
Merkmale klein, offen und improvisiert; T10 ist ein geschlossenes, kontrolliertes
Stahlwerk. Die Formen bleiben in jeder Stufe erhalten; Metall und Schlacke bestimmen
das Bild, Holz kommt nicht vor.

### Rang innerhalb der Base

- Das HQ bleibt auf jeder Stufe der mächtigste Bau. Das SteelMill wirkt in T10 maximal
  als seine eigene Funktion: schwer, kontrolliert, metallisch — nie als zweites HQ.
- Grundflächenbudget: 3 × 3 Welteinheiten (gleiches Format wie ResearchLab/Hospital,
  kleiner als das 4 × 4 des HQ), gleiche Kamera, gleicher Exportmaßstab.
- Das dunkle Metall-/Schlackematerial mit Feuerfeststein und Glutakzenten unterscheidet
  die Familie sichtbar vom Sägewerk (Holz), vom Wohnhaus und von der
  Raffinerie-Tankfarm.

### Bleibt in jeder Stufe erhalten

- Ein Schmelzofen mit Tiegel und glühender Abstichstelle als Zentrum.
- Eine Schlackerinne mit Glutstrom, die vom Ofen in den Hof führt.
- Träger oder Kokillen als lesbares Produkt (Blockstapel, Walzträger, Gießgrube).
- Eine Abluftführung, die vom Einzelstapel zur gekoppelten Stapelgruppe wächst.
- Menschlicher Maßstab: Handkran, Türen, Rinnen und Zugänge wachsen nicht mit dem Tier.

### Feste Darstellung

- Gemeinsames orthografisches Kamerarig: Unity Pitch 30°, Yaw −45°, Roll 0°.
- Exportvertrag: 1024 × 1024, 112 Pixel/Welteinheit, Pivot (0.5, 0.25).
- Gleiche Kamera, Beleuchtung und Exportmaßstab für alle Tiers. Kein individueller
  Zoom, kein Auto-Crop, echte Transparenz (Alpha 0/255) in jeder Stufe.
- Warmes Arbeitslicht am Ofen und an der Gießgrube; keine Nachtaufnahme.

### Material und Bildqualität

Dunkler Stahl und Panzerung an Mantel und Tragwerk, Feuerfeststein am Ofen,
Schlacke an Rinnen und Halden, Glut (warmes Orange) nur an Abstich, Rinnenstrom und
Mündungen. Rost nur an Befestigungen und Ablaufkanten. Große ruhige Mantelflächen
halten die Lesart; mittlere Elemente (Ofenmantel, Gießhalle, Trägerbahnen, Stapel)
erzählen die Funktion; kleine Details (Bänder, Nieten, Leuchten) unterstützen die
Nahansicht, bestimmen aber nicht die Silhouette.

## 2. Verbotene Silhouetten

- Sägewerk (kein Holzstapel, kein Sägegatter, keine Holzverarbeitung).
- Wohnhausfassade (kein Satteldach, keine Fensterläden, kein Vorgarten).
- HQ-Kommandoturm (keine Kommandotürme, keine Trio-Signale, keine Herrschaftssymbolik).
- Raffinerie-Tankfarm (keine Tankreihen, keine Kugelbehälter, keine Rohrbrückenfelder).

## 3. Verlauf (T1 -> T10)

- T1: offene Schmelzstelle mit Tiegel, Handkran, Schlackerinne und Erzvorrat.
- T2: Ofenmantel um den Tiegel, erster Abluftstapel, Ladestufe mit Chargenbehältern.
- T3: fester Ofenkern mit geschlossenem Dach, Kernabzug und langer Schlackerinne.
- T4: eigene Gießhalle mit Kokillenbett, Gießgrubenmund und Hallenkranbahn.
- T5: seitliche Trägerbahn (Walzträgerreihe) mit eigenem Dach und Verbund zum Kern.
- T6: Schmelzbetrieb zweizeilig: zweite Schmelzreihe, Schmelzebene und Servicepflaster.
- T7: Hitzeschilde an den Ecken, redundanter Abzug und Abluft-Querkanal (krisenfest).
- T8: Hochofen-Dominante: gemauerter Schachtturm mit Aufsatzhaus und Kranzstapel.
- T9: Hülle fast geschlossen: Hitzebänder, Abzugspfeiler, gekoppelte Stapel, Deckelband.
- T10: kontrolliertes Stahlwerk mit durchgängiger Trägerbahn (glühender Träger als
  Band), Krongehäuse und gesichertem Tor; nie ein zweites HQ.

## 4. Messbare Ziele

- Jede Stufe < HQ-Höhe gleicher Stufe (HQ r004: T1 1.66, T2 1.66, T3 2.38, T4 2.38,
  T5 2.38, T6 2.525, T7 3.55, T8 3.55, T9 4.27, T10 5.48). SteelMill: T1 1.30,
  T2 1.45, T3 1.90, T4 1.95, T5 2.05, T6 2.25, T7 2.85, T8 3.25, T9 3.75, T10 4.30.
- occupiedFootprintFraction: 0.36 -> 0.95, streng monoton.
- Jede Stufe klar unterscheidbar (Meilensteine: T2 Ofenmantel, T4 Gießhalle,
  T6 zweizeiliger Schmelzbetrieb, T8 Hochofen-Dominante, T10 Trägerbahn).
- Alpha 0/255 in jeder Stufe wahr (echte Transparenz); kein Auto-Fit/Zoom.
- Deutlich vom Sawmill unterscheidbar: Metall/Schlacke statt Holz.

## 5. Status

Kandidat (Scaffolding angelegt), **nicht** installiert. Sichtfreigabe durch Nutzer
erforderlich, danach Baseline-Erstellung und Runtime-Installation.
