# Kostenlose lokale Asset-Pipeline für GustavosGame

Stand: 29.08.2026  
Hardwareprofil: NVIDIA GeForce RTX 3060, 12 GB VRAM, ca. 34 GB RAM  
Ziel: reproduzierbare 2D-/2,5D-Assets ohne Cloud-Zwang oder laufende API-Kosten

## Die ehrliche Grenze

Es gibt keinen kostenlosen Generator, der alle Gebäude, Tiers, Units, UI-Icons
und Hintergründe automatisch perfekt und konsistent erzeugt. Ein Prompt erzeugt
ein gutes Einzelbild; er garantiert keine gleiche Perspektive, keine gleiche
Silhouette und keinen brauchbaren Alphakanal für 100 weitere Bilder.

Die kostenlose Lösung ist deshalb eine **Pipeline** aus Geometrievorlage,
kontrollierter Generierung, manueller Korrektur und automatischer Prüfung. Die
KI erstellt die Oberflächen und Varianten, aber Kamera, Raster, Fußabdruck,
Tierfortschritt und Dateiverträge werden von unserem Projekt festgelegt.

## Empfohlene Werkzeuge

| Werkzeug | Rolle | Kosten |
| --- | --- | --- |
| Blender | 3D-Master, Kamera, Depth-/Canny-/Normal-Pässe, Gebäuderender | kostenlos, lokal |
| ComfyUI | reproduzierbarer Node-Workflow, ControlNet, Inpainting, Upscaling | kostenlos, lokal |
| SDXL oder quantisiertes FLUX | 2D-Ausarbeitung und Varianten | lokal, Modellbedingungen beachten |
| Krita AI Diffusion | gezielte Regionen, Retusche, Inpainting und Outpainting | kostenlos, lokal, optional |
| Pillow/Projekt-Skripte | Alpha-, Maßstab-, Rand- und Manifestprüfung | kostenlos, lokal |

ComfyUI ist der zentrale Generator, weil jeder Schritt als gespeicherter Graph
mit Seed, Modell, Control-Stärke und Ausgabe reproduzierbar bleibt. Der
Generator wird nicht direkt in Unity eingebaut. Unity erhält nur geprüfte PNGs
und deren Manifest.

## Profil für unsere RTX 3060

Die Standardroute ist SDXL in 1024er Auflösung mit Depth/Canny-ControlNet,
anschließender 2x- oder 4x-Upscale und einem kleinen Inpaint-Pass. Das ist auf
12 GB VRAM realistischer als ein nicht quantisiertes FLUX-Modell. Ein
quantisiertes FLUX-schnell-Profil wird als Qualitätsvergleich vorbereitet, aber
nicht zur Voraussetzung für die Produktion gemacht.

Empfohlene Reihenfolge pro Asset:

1. Blender rendert `beauty`, `depth`, `normal`, `canny` und eine saubere
   Silhouettenmaske aus der festen Kamera (30°/-45°).
2. ComfyUI übernimmt diese Pässe und generiert nur Material, Schmutz,
   Beleuchtung und Umgebung innerhalb der vorgegebenen Kontur.
3. Ein gezielter Inpaint-Schritt korrigiert Türen, Kabel, Beschriftungsflächen,
   Kanten und wiederkehrende Artefakte.
4. Ein Upscale-Schritt erzeugt die Arbeitsauflösung. Die Runtime-Größe wird
   danach deterministisch aus dem Master exportiert.
5. Das Validator-Script prüft Transparenz, Randabstand, Auflösung, Hashes,
   Namensschema und Ziel-ID. Erst dann darf die Datei in einen Runtime-Kandidaten
   kopiert werden.

## Drei getrennte Produktionsmodi

### 1. Hintergrund

Der Grund wird als große 2D-Illustration oder Blender-Komposition erzeugt. Er
enthält keine fertigen Gebäude auf den Bauplätzen. Exportiert werden getrennte
Ebenen für Grund, Mauern, Wege, Kanäle, Vordergrund, atmosphärische Effekte und
Bauplatzmasken.

### 2. Gebäude und Base-Außenansichten

Das 3D-Modell ist verbindliche Form- und Maßstabsquelle. ComfyUI darf die
Oberflächen ausarbeiten, aber nicht den Fußabdruck oder die Tier-Silhouette
verändern. T1–T10 werden mit einem gemeinsamen Kamerarig und einem gemeinsamen
Material-Look gerendert.

### 3. Units, Zombies, Champions und UI

Charaktere erhalten Pose-/Silhouettenkontrolle aus Blender oder einem gezeichneten
Control-Pass. UI-Icons und Karten werden in einer eigenen quadratischen Vorlage
mit festen Raritätsrahmen erzeugt. Keine KI-Ausgabe mit lesbarem Text wird direkt
als UI verwendet; Text bleibt Unity-/UI-Toolkit-Inhalt.

## Verbindliche Ordnerstruktur

```text
art/production/free-pipeline/
  models/                 # nicht ins Spiel kopierte Modelldateien
  workflows/              # ComfyUI-JSON, je Assetklasse ein Workflow
  control-passes/         # depth, normal, canny, silhouette
  prompts/                # versionierte Prompt- und Negativpromptdateien
  generated/              # unbearbeitete Kandidaten, nie Runtime
  approved/               # technisch und visuell geprüfte Exporte
  manifests/              # Modell-, Seed-, Hash- und Ziel-ID-Daten
```

Jedes Asset erhält mindestens `sourceId`, `assetClass`, `tier`, `camera`,
`model`, `workflow`, `seed`, `inputHashes`, `outputSha256`, `alpha`,
`runtimeReady` und `reviewStatus`. `runtimeReady` bleibt `false`, bis das Asset
im Unity-Kontext geprüft wurde.

## Qualitätsgates

Ein Kandidat wird automatisch abgelehnt, wenn:

- kein echter Alphakanal vorhanden ist oder ein Schachbrett mitgerendert wurde;
- die Silhouette außerhalb der festgelegten Maske liegt;
- der feste Winkel oder Pivot nicht eingehalten wird;
- das Asset am Rand abgeschnitten ist;
- T1–T10 keine messbare, funktionale Machtkurve zeigen;
- im Bild Text, Wasserzeichen, fremde Logos oder zufällige UI auftauchen;
- der Output nicht mit dem gespeicherten Workflow reproduzierbar ist.

Danach folgt eine menschliche Sichtprüfung im Gesamtbild. Ein technisch korrektes
PNG ist noch kein S-Asset.

## Erste Produktionsreihe

Die erste echte Reihe ist bewusst klein und vollständig:

1. finaler Basis-Hintergrund mit Bauplatzmasken;
2. T1-HQ aus dem 3D-Master;
3. T1-Kaserne aus dem 3D-Master;
4. T1-Labor und T1-Lager als funktionale Gegenpole;
5. Props, Schatten, Auswahlzustand und ein kleines Ambient-Set;
6. eine mobile und eine Desktop-Aufnahme als Vergleich gegen LEWZ.

Erst nach dieser Abnahme werden die übrigen T1-Gebäude erstellt. Danach folgen
T2 komplett, T3 komplett bis T10 komplett. Ein Tier gilt erst als abgeschlossen,
wenn alle aktiven Gebäude, die Hintergrundintegration und ihre Zustände gemeinsam
geprüft sind.

## Kosten- und Lizenzrealität

Die Software kann lokal kostenlos genutzt werden. Modellbedingungen bleiben
trotzdem dokumentiert. Für private Tests ist das unkompliziert; sollte das Spiel
später als Browsergame, App oder Payshop veröffentlicht werden, müssen nur die
Modelle verwendet werden, deren Bedingungen diese Nutzung erlauben. Das
Manifest verhindert, dass wir später nicht mehr wissen, wo ein Asset entstanden
ist.

## Sicherheitsgrenze

Die Pipeline schreibt ausschließlich unter `art/production`, `docs/art` und den
dafür vorgesehenen Werkzeugordnern. Login, Lizenz, Authentifizierung,
Serverökonomie, Savegames und Client-Netzwerkpfade werden nicht verändert.

## Aktueller Maschinenstand

Der lokale Produktionspfad ist auf dem Entwicklungsrechner eingerichtet:

- ComfyUI: `F:\GustavosTools\ComfyUI` mit isolierter Python-Umgebung
- GPU: PyTorch `2.13.0+cu126`, CUDA auf der RTX 3060 mit 12 GB VRAM verfügbar
- Modell: SDXL Base 1.0 unter `F:\GustavosTools\GustavosArt\models\checkpoints`
- Modellnachweis: `tools/art-pipeline/model-manifests/sdxl-base-1.0.json`

Das ist die erste reproduzierbare Baseline, nicht automatisch S-Tier-Art. Jeder
Output muss weiterhin den Dateitest und die visuelle Gesamtbildprüfung bestehen.
