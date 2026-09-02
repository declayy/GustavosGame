# Produktionslog: lokaler T1-Vertical-Slice

## Durchgeführt

- ComfyUI 0.34.0 mit isolierter CUDA-Umgebung auf `F:\GustavosTools` eingerichtet.
- SDXL Base 1.0 geladen und per SHA-256 im Modellmanifest festgehalten.
- Ein T1-Hintergrundkandidat und zwei T5-Gebäude-Detailkandidaten erzeugt.
- Gebäude-Detailpass mit niedriger Entstörung und Wiederherstellung des Original-Alphakanals getestet.
- Kandidaten über dem vorhandenen Base-Hintergrund zusammengesetzt und mit Boden-Schatten geprüft.
- Alle erzeugten PNGs durch den technischen Asset-Validator geschickt.

## Ergebnisstatus

Die Dateien sind **Review-Kandidaten**. Sie sind nicht als fertige Runtime-Grafiken
freigegeben, weil die visuelle Abnahme noch offene Punkte zeigt: Das HQ braucht
mehr Materialtiefe und eine stärkere, eigenständige T1-Silhouette; die Kaserne
braucht eine klarere militärische Formensprache; die AI-Hintergrundvarianten
müssen die festen Bauplätze aus dem Blender-Control-Pass übernehmen. Das ist
Absicht: Der Pipeline-Test soll keine schwachen Bilder automatisch in Unity
schieben.

## Kandidaten

- `F:\GustavosTools\GustavosArt\generated\base_t01_candidate_v002_00001_.png`
- `F:\GustavosTools\GustavosArt\generated\headquarters_t05_detail_candidate_v002.png`
- `F:\GustavosTools\GustavosArt\generated\barracks_t05_detail_candidate_v001.png`
- `F:\GustavosTools\GustavosArt\generated\base_t01_candidate_review.png`

## Nächster Produktionsschritt

Der nächste Lauf verwendet den bestehenden Blender-Control-Pass als verbindliche
Silhouette, erzeugt den Hintergrund als getrennte Ebenen und integriert zuerst
nur HQ und Kaserne. Erst wenn beide im Gesamtbild bestehen, wird die T1-Reihe
um Labor, Lager, Schützenlager und Fahrzeugdepot erweitert.
