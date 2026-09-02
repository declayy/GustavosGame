# Visuelle Referenzanalyse: LEWZ gegen GustavosGame

Stand: 29.08.2026

Status: Referenz- und Projektinventar abgeschlossen, Produktionslücken offen

Schutzbereich: Login, Lizenz, Authentifizierung, Serverdaten und Spielwerte bleiben unverändert.

## 1. Umfang und belastbare Aussage

Die zehn bereitgestellten Screenshots werden ausschließlich als visuelle Referenzen
ausgewertet. Sie zeigen drei Basis-Innenansichten sowie Inventar, Shop, zwei
Forschungsansichten, Gebäudeauswahl, Allianz und Weltkarte. In der Beschreibung
wird zusätzlich ein elftes Bild des Weltzentrums erwähnt; eine getrennte elfte
Datei lag bei dieser Analyse nicht vor. Einzelheiten eines Weltzentrums werden
daher nicht ausgedacht, sondern als noch zu definierender Inhalt geführt.

Die wichtigste Erkenntnis ist positiv: Die Wirkung von LEWZ entsteht überwiegend
mit vorgerenderten 2D-Grafiken. GustavosGame muss deshalb weder Unity verlassen
noch auf eine freie 3D-Kamera wechseln. Die richtige Zielarchitektur ist eine
feste orthografische Kamera mit geschichteten 2D-Sprites, räumlich verankerten
Overlays, Animationsebenen und einer vollständigen UI-Bibliothek.

## Zielkorrektur: LEWZ ist die Untergrenze, nicht die Vorlage

GustavosGame soll LEWZ sichtbar übertreffen. Die Referenz definiert den mindestens
benötigten Inhaltsumfang, die Weltbelebung und die funktionale Tiefe. Ihr teilweise
veralteter Mobile-Look wird nicht kopiert: kleine Schriften, enge Bedienflächen,
schwere Chromrahmen, konkurrierende Seitenleisten und dauerhaft sichtbare Werbung
sind keine Zielmerkmale.

Unser Qualitätsziel verbindet die Dichte eines großen Strategiespiels mit einer
modernen, ruhigen Hierarchie. Die Welt bleibt im Mittelpunkt. Informationen
erscheinen kontextbezogen, Animationen erklären Zustände, und jede Oberfläche
passt sich Smartphone, Tablet und Desktop an. Das Ergebnis muss in sechs
Dimensionen besser sein:

| Dimension | LEWZ-Messlatte | Ziel für GustavosGame |
| --- | --- | --- |
| Weltkomposition | dichte vorgerenderte Stadt | dichtere, klarer gegliederte Festung mit Vorder-, Mittel- und Hintergrund |
| Art-Qualität | detaillierte 2D-Illustration | konsistente High-End-2,5D-Art mit kontrolliertem Licht, Materialtiefe und sauberer Skalierung |
| Belebung | Figuren- und Zombiegruppen | funktionale Tagesabläufe, Patrouillen, Produktion, Wetter und reaktive Ereignisse |
| Bedienung | viele dauerhaft sichtbare Controls | kontextbezogene Aktionen, progressive Offenlegung und größere Touchziele |
| Oberfläche | dekorative alte Mobile-Rahmen | reduzierte taktische Panels, starke Typografie, klare Zustände und subtile Tiefe |
| Plattformen | primär schmales Hochformat | echte responsive Komposition für Android, iPhone und PC-Browser |

Die Referenz darf weder nachgebaut noch in Motiven kopiert werden. Gebäude,
Embleme, Figuren, Farbdramaturgie und UI-Komponenten erhalten eine eigenständige
Formensprache für GustavosGame.

**2D ist nicht die Ursache unseres Qualitätsabstands.** Der Abstand entsteht aus
der geringen Inhaltsdichte, fehlenden Zustandsbildern, fast fehlender Umweltbelebung,
einem zu kleinen Icon-Bestand und aus Oberflächen, die funktionale Daten als Listen
zeigen, statt jeder Funktion eine eigene visuelle Identität zu geben.

## 2. Was LEWZ visuell besser macht

### 2.1 Basis-Innenansicht

LEWZ behandelt die Basis als große, komponierte Stadtillustration. Straßen,
Brücken, Mauern, Kanäle, Höhenstufen, Skyline, Bauflächen und Gebäude teilen eine
einheitliche Perspektive und Beleuchtung. Die Gebäude wirken nicht wie Figuren
auf einer Textur, sondern wie Teile eines Ortes. Soldaten, Arbeiter, Fahrzeuge,
Zombies, Fahnen, Wasser, Rauch und kleine Produktionsabläufe halten die Szene in
Bewegung. Funktionsbereiche sind schon an Silhouette und Umgebung erkennbar.

GustavosGame besitzt bereits einen hochwertigen dunklen Basis-Untergrund mit
Mauer, Tor, Straßenkreuz, Lichtinseln und vier großen Bauquartieren. Im aktuellen
Zustand bleibt die Fläche jedoch sehr leer. Die wenigen Gebäude stehen optisch
isoliert; zwischen ihnen fehlen Bezirke, Wegebeziehungen, Nebengebäude, Personal,
Produktionsabläufe und Zustandslayer. Das Bild liest sich dadurch als Bauplatte,
nicht als über Jahre gewachsene Festung.

### 2.2 Persistentes HUD

LEWZ verbindet die Weltansicht mit einem permanenten Informationsrahmen:
Ressourcenleiste, Profil/VIP/Macht, Bau- und Forschungswarteschlangen, Eventleiste,
Aufgabenhinweis, Chat-Ticker und Hauptnavigation. Jede Ebene hat eigene Icons,
Rahmen, aktive Zustände, Zähler und Benachrichtigungen.

GustavosGame besitzt dieselben grundlegenden Daten und Navigationen bereits in
`ModernUI`, erzeugt die Optik aber fast vollständig durch C#-Inline-Stile und nur
elf allgemeine Ressourcen-Icons. Es fehlen eine echte 9-Slice-Skin-Bibliothek,
Navigation-Icons, Badge-Zustände, Modalgrafiken und visuelle Prioritätsstufen.

### 2.3 Inventar

Die Referenz nutzt ein kompaktes Vier-Spalten-Raster mit hochwertigen
Gegenstandsillustrationen, Seltenheitsrahmen, Mengen, `NEW`-Bändern, Tabs und klaren
Leerzuständen. Man erkennt die Bedeutung eines Gegenstands vor dem Lesen.

GustavosGame zeigt Speedup-Vorräte und Gegenstände funktional, aber als Textzeilen
mit Benutzen-Button. Es gibt weder eine Item-Art-Bibliothek noch Seltenheitsrahmen,
Kategorien, Rasterkarten, neue Gegenstände, gesperrte Slots oder visuelle Stapel.

### 2.4 Shop / Bazaar

LEWZ inszeniert den Shop als Ort: Händlerfigur, Waffenraum, Warengruppen, Pack-Art,
Währungen und auffällige Angebotskarten. GustavosGame besitzt Event-Bazaar,
Bestände, Kosten, Käufe und Truppenangebote, zeigt sie aber als wiederholte
Zeilen mit den elf vorhandenen Basis-Icons. Händlerkulisse, Produktsilhouetten,
Seltenheitsstufen, Angebotstypen und Verkaufszustände fehlen.

### 2.5 Forschung

Die Referenz trennt Übersicht und Forschungsbaum. Sie nutzt eine Labor-Hero-Grafik,
Kategorieembleme, runde Technologiemedaillen, Sterne, Schlösser, Fortschritt,
beleuchtete Verbindungen, Voraussetzungen und Warteschlangen.

GustavosGame besitzt drei Forschungszweige, 14 echte Technologien, Level,
Voraussetzungen, Kosten, Laufzeit und Beschleunigung. Die Oberfläche reduziert
diese Struktur auf gruppierte Listenzeilen und Fortschritts-Pips. Es fehlt der
visuelle Graph samt Knoten-, Verbindungs- und Zustandsbibliothek.

### 2.6 Gebäudeauswahl

LEWZ verankert ein radiales Aktionsmenü direkt am ausgewählten Gebäude. Auswahl,
Lager, Details, Ausbau, Umgestaltung und Ausbildung sind räumlich mit dem Objekt
verbunden. GustavosGame öffnet rechts unten ein 400 Pixel breites Detailpanel.
Dieses Panel ist funktional umfangreicher, wirkt aber wie ein separates Formular.
Eine Auswahlkontur am Gebäude, radiale Schnellaktionen und klare Weltzustände
fehlen.

### 2.7 Allianz

Die Referenz zeigt Emblem, Banner, Führung, Sprache, Mitgliederzahlen, Aktivität
und einen großen Modul-Hub für Kämpfe, Technologie, Hilfe, Weltherrschaft,
Territorium, Boss, Shop, Lohn und Mitteilungen.

GustavosGame unterstützt Gründung, Beitritt, Austritt, Mitglieder, Hilfe,
Verstärkung, Spenden und Allianzforschung. Die funktionale Basis ist vorhanden,
aber die Allianz hat kein visuelles Gesicht und keinen Modul-Hub. Emblem-System,
Banner, Rangzeichen, Aktivitätsgrafik, Territoriumsansicht, Boss- und Shop-Art
fehlen.

### 2.8 Weltkarte und Weltzentrum

LEWZ zeigt zahlreiche Spielerbasen mit Namen, Allianz, Status, Level, Marker,
Entfernungen und ein großes befestigtes Ziel. Bodenvariation und Basisdichte
erzeugen sofort eine bevölkerte Welt. Märsche, Rückkehrstatus, Suche, Koordinaten,
Events und Chat bleiben sichtbar.

GustavosGame besitzt Spielerbasen, Ressourcenfelder, Zombie- und NPC-Ziele,
Weltlabels, Levelmarker, Angriff, Spähen, Sammeln sowie eine echte Marschlinie mit
bewegten Einheiten. Die Weltoberfläche ist aber teilweise noch altes IMGUI. Es
fehlen ein durchgängiges UI-Toolkit-Overlay, Allianzabzeichen, Besitz-/Kampfstatus,
zoomabhängige Lesbarkeit, reichere Biome, Welt-POIs, ein ausgearbeitetes
Weltzentrum und Ereigniszustände.

## 3. Tatsächlicher Bestand im Projekt

Der aktive Client ist Unity. Die Welt- und Basisdarstellung läuft über `Base3D`,
`ApocalypseArt`, feste Kameraregeln und zur Laufzeit geladene Sprites. Die moderne
Oberfläche wird mit UI Toolkit vollständig in C# aufgebaut; UXML/USS-Prefabs sind
im Projekt nicht als gestaltete Screenbibliothek vorhanden. Daneben existiert
noch IMGUI-Fallback-Code, besonders sichtbar bei Weltlabels und Weltaktionen.

| Bestand | PNG-Dateien | Bewertung |
| --- | ---: | --- |
| Gebäude | 170 | vollständig benannt, Qualität pro Familie weiterhin S-Gate |
| Basis außen | 30 | drei Ansichten mal zehn Tiers, aktuelle Kunst noch nicht S |
| Units | 30 | drei Klassen mal zehn Tiers, aktuelle Kunst noch nicht S |
| Zombies | 10 | T1–T10 vorhanden, Animation/Zustände fehlen |
| Champions | 7 | Porträts vorhanden, Skill- und Zustandssets fehlen |
| Terrain | 4 | gute Ausgangsbasis, zu wenig Varianten/Übergänge |
| Avatare | 17 | funktional, kein vollständiges Portraitsystem |
| UI-Icons | 11 | nur Kernressourcen/Status, massiv unvollständig |
| Umgebungsprops | 7 | Barrel, Crate, Fence, RubblePile, SandbagWall, TireStack, Tree |
| VFX | 1 | nur Explosions-Sheet |

Es existiert nur eine Unity-Szene. Inventar, Forschung, Allianz, Shop, VIP,
Helden, Quests, Events, Berichte und Kampf sind funktionale Runtime-Modals, keine
eigenständig gestalteten Szenen. Die Mechanik ist weiter als die Optik.

## 4. Fehlende Produktionsbibliotheken

Die folgenden Zahlen sind Produktionsziele für einen vollständigen ersten
Qualitätspass. Varianten eines Assets werden nur gezählt, wenn sie im Spiel einen
eigenen Zustand oder eine eigene Funktion zeigen.

### A. Basis als bewohnter Ort

- 12 bis 18 Bezirks- und Übergangselemente: Straßenstücke, Wege, Treppen,
  Rampen, Kanal-/Grabenstücke, Brücken und gebrochene Kanten.
- 8 Bauplatzzustände: frei, gewählt, gesperrt, baubereit, im Bau, Upgrade,
  beschädigt und vollendet/abholbereit.
- 40 bis 60 kleine Umweltprops statt aktuell sieben: Generatoren, Kabel,
  Leitungen, Schrott, Barrikaden, Tanks, Container, Werkbänke, Lampen,
  Schilder, Vegetation und fahrbare Geräte.
- 12 bis 18 funktionale Gebäude-Umfeldsets, jeweils passend zur Familie:
  Lazarett mit Triage, Kaserne mit Drillfläche, Labor mit Sensoren,
  Raffinerie mit Leitungen, Farm mit Beeten usw.
- 12 bis 20 Ambient-Figuren/-Gruppen: Arbeiter, Wachposten, Patrouille,
  Verwundete, Techniker, Träger, Zivilisten und äußere Zombiegruppen.
- 10 bis 14 Ambient-Animationen: Rauch, Staub, Funken, Warnlicht, Wasser,
  Fahnen, Fahrzeugbewegung, Baukran, Schweißlicht, Produktionsimpuls.
- Vordergrund-, Mittelgrund- und Hintergrundebenen mit atmosphärischer Tiefe.

### B. Gemeinsames UI-System

- Eine 9-Slice-Bibliothek für Panel, Karte, Modalheader, Tab, Button,
  Tooltip, Toast, Ressourcenleiste, Navigationsslot und Dialog.
- Zustände für normal, hover, gedrückt, gewählt, gesperrt, deaktiviert,
  neu, Warnung, fertig und Premium.
- Mindestens 60 eindeutige Funktionsicons als erste Welle; Zielbestand etwa
  100 bis 140, wenn Forschung, Allianz, Shop, Kampf und Events vollständig sind.
- Fünf Seltenheitsrahmen mit Slot, Glow und Kompaktvariante.
- Badges, Mengenmarker, `NEW`-Band, Timer, Fortschrittsring, Warteschlange,
  Schloss, Plus, Hilfe, Suche, Koordinaten, Post und Benachrichtigung.
- Screen-Hero-Grafiken für Forschung, Shop, Allianz, Event, VIP und Champions.
- Gemeinsame Typografie-, Abstands- und Farbtoken statt mehrfacher Inline-Werte.

### C. Inventar und Shop

- 40 bis 60 Item-Icons für den tatsächlich vorhandenen und geplanten Katalog.
- Rasterkarten in zwei Größen, Kategorien, Filter, Sortierung und Detailkarte.
- Bildzustände für neu, ausgewählt, nicht nutzbar, laufend und verbraucht.
- 12 bis 20 Pack-/Angebotsillustrationen und eine eigene Händlerkulisse.
- Preis-, Limit-, Rabatt-, Ausverkauft- und Premiumzustände.

### D. Forschung

- Drei Zweig-Hero-Grafiken oder eine Laborbühne mit drei klaren Varianten.
- 14 Technologieicons für den aktuellen Katalog, plus Zustandsrahmen.
- Knoten normal/gesperrt/verfügbar/aktiv/maximal sowie beleuchtete und
  gesperrte Verbindungen.
- Warteschlangen-Slots, Forschungsfortschritt, Voraussetzungshinweis und
  kompakte Bonusvorschau.
- Ein datengetriebenes Layout des Baums; Positionen dürfen nicht aus der
  Listenreihenfolge geraten.

### E. Gebäudeauswahl

- Weltverankerter Auswahlring und Silhouetten-Glow.
- Radialmenü für Details, Upgrade, Verschieben, Drehen, Produktion/Ausbildung,
  Forschung und kosmetische Umgestaltung.
- Schnellaktionen bleiben kompakt; Kosten, Werte und Training öffnen weiterhin
  ein ausführliches Panel. Das Radialmenü ersetzt keine notwendigen Daten.
- Zustände für gesperrt, Ressource fehlt, Warteschlange voll, aktiv und fertig.

### F. Allianz

- Editierbares oder kuratiertes Emblemsystem mit mindestens 20 Grundwappen,
  20 Symbolen und 8 Farbpaletten.
- Banner-/Hintergrundsystem, Rangabzeichen und Rollenicons.
- 10 bis 12 Allianzmodul-Icons für Hilfe, Technologie, Kampf, Territorium,
  Boss, Shop, Lohn, Mitteilungen und Verwaltung.
- Eigene Oberflächen für Hub, Mitglieder, Forschung, Territorium und Aktivität.
- Ereignisbadges, Spendenfortschritt, Bosszustände und Belohnungsansicht.

### G. Weltkarte und Weltzentrum

- Mindestens drei zusammenpassende Weltbiome mit Übergangskacheln,
  Straßen-/Flussvarianten und Landmarken.
- S-Pass der 30 Basis-Außenansichten mit lesbarer T1–T10-Machtkurve.
- Ressourcen-, Zombie- und NPC-POIs mit aktiven, belegten, erschöpften,
  angegriffenen und Eventzuständen.
- Spielername, Allianz, Level, Schild, Kampfstatus und Zielauswahl als
  zoomabhängige Overlays.
- Marschpfade, Zielpuls, Scout-/Angriff-/Sammelmarker und Rückkehrstatus.
- Ein einzigartiges Weltzentrum als mehrstufiges Eventmonument mit neutralem,
  umkämpftem, erobertem, beschädigtem und Belohnungszustand. Seine genaue
  Bildsprache wird erst nach Vorliegen der fehlenden elften Referenz festgelegt.
- UI-Toolkit-Migration der verbleibenden IMGUI-Weltlabels und Aktionsboxen.

### H. VFX und Belebung

- Rauch, Feuer, Staub, Funken, Strom, Gift, Wasser, Treffer, Heilung,
  Konstruktion, Upgrade, Abschluss, Auswahl und Belohnung.
- Idle- und Arbeitszyklen für wichtige Gebäude; bei 2D reichen kurze,
  wiederholbare Overlay-Sheets.
- Einheitliche Partikelintensität nach Tier: T1 sparsam und improvisiert,
  T10 kontrolliert, mächtig und technisch überlegen.

## 5. Warum perfekte Einzelgebäude allein nicht reichen

Die S-Arbeit an HQ und den übrigen Gebäudefamilien bleibt notwendig. Ein perfektes
HQ auf einer großen leeren Betonfläche wirkt trotzdem wie ein freigestelltes
Produktbild. Der nächste belastbare Qualitätsmaßstab muss daher eine vollständige
vertikale Szene sein:

1. T1-HQ, T1-Kaserne und zwei weitere T1-Gebäude im gemeinsamen Maßstab.
2. Ein belebtes Basisquartier mit Straßenrand, Props, Personal und VFX.
3. Auswahlring und radiale Aktionen am Gebäude.
4. Fertige Top-HUD- und Bottom-Navigation-Skin.
5. Mobile Aufnahme in 9:16 und Desktop-Aufnahme in breitem Format.

Erst diese Szene zeigt, ob Winkel, Kontrast, Größenhierarchie, Lesbarkeit und
Detaildichte gemeinsam S-Niveau erreichen. Danach werden die übrigen Gebäude
tierweise in dasselbe System eingepasst.

## 6. Empfohlene Umsetzungsreihenfolge

### Phase 0: visuelle Grammatik festziehen

- Feste Kamera, Beleuchtungsrichtung, Maßstab, Pivot und Schattenregeln als
  unveränderliche Vorlage sichern.
- UI-Tokens und Atlasgruppen definieren.
- Den vorhandenen Basis-Untergrund in Ebenen zerlegen: Hintergrund, bebaubare
  Fläche, Straßen/Übergänge, Props, Gebäude, Figuren, VFX und UI-Anker.

### Phase 1: eine vollständige Basis-Vertikalscheibe

- T1-HQ und T1-Kaserne als Anker verwenden, ohne unfertige Kandidaten vorschnell
  in die Runtime zu kopieren.
- Zwei passende Zivil-/Produktionsgebäude ergänzen.
- Einen belebten Abschnitt, Gebäudeauswahl und Kern-HUD vollständig umsetzen.
- Auf Smartphone und Desktop prüfen. Dieses Ergebnis wird neue S-Referenz.

### Phase 2: Basis und Gebäude vervollständigen

- Alle Gebäudefamilien zuerst auf T1 gegeneinander abnehmen.
- Danach T2 bis T10 tierweise ausbauen; T10 muss jahrelangen Fortschritt zeigen.
- Bezirkssets, Bauzustände, Props und Animationen parallel ergänzen.

### Phase 3: Kernoberflächen

- Inventar-Raster und Itembibliothek.
- Forschungsbaum mit 14 echten Technologien.
- Gebäude-Radialmenü plus ausführlichem Detailpanel.
- Shop mit Händlerkulisse und Angebotskarten.

### Phase 4: Weltkarte

- Weltboden, Übergänge und POIs.
- Basis-Außenansichten auf S-Qualität.
- UI-Toolkit-Weltoverlays, Märsche, Status und Weltzentrum.

### Phase 5: Allianz, Champions, Events und Premiumkosmetik

- Allianzidentität und Modul-Hub.
- Champion-Skills, Auswahl- und Kampfzustände.
- Event- und Bossgrafiken.
- Erst danach hochwertige kosmetische Varianten für den Payshop; keine
  Spielwerte in kosmetischen Assets.

### Phase 6: Abschlussprüfung

- Alle aktiven IDs und Fallbacks gegen das Assetmanifest prüfen.
- 9:16, Tablet und Desktop-Breite testen; Safe Area und Touchziele kontrollieren.
- Speicher, Atlasgröße, Draw Calls, Ladezeit und WebGL-Kompression messen.
- Login-/Lizenzdateien per Hash gegen die Baseline prüfen.

## 7. Technische Leitentscheidung

Unity bleibt passend. Die Welt wird als 2,5D-Komposition umgesetzt:

- feste orthografische Kamera, keine freie Rotation;
- vorgerenderte RGBA-Gebäude und Charaktere;
- große, aber getrennte Terrain- und Umgebungsebenen;
- `SortingGroup`/definierte Sortierlagen für Gebäude, Figuren und Effekte;
- UI Toolkit für alle Bildschirmoberflächen und Weltaktionen;
- UXML/USS oder zentral erzeugte Style-Klassen für wiederverwendbare Komponenten;
- getrennte SpriteAtlases für Gebäude, Weltprops, Units, HUD, Items,
  Forschung, Allianz und VFX;
- Addressables oder kontrollierte Asset-Bundles erst dann, wenn WebGL-Größe und
  Ladeprofile gemessen sind.

Eine einzige riesige Basisgrafik wäre bequem, würde aber Auswahl, Ausbau,
Animation, saisonale Varianten und mobile Speicherbudgets erschweren. Sinnvoll
ist ein hochwertiger statischer Grund mit getrennten interaktiven Ebenen.

### Moderne Bildsprache

- Dunkler Beton und gealterter Stahl bilden den ruhigen Grund; warmes Licht zeigt
  Sicherheit und Betrieb, kaltes Cyan Technik, toxisches Grün ausschließlich
  Infektion. Rot bleibt Warnung, Gefahr und Fraktionsakzent.
- Große Silhouetten und klare Funktionszonen tragen das Bild. Mikrodetails werden
  erst in mittlerer und naher Zoomstufe eingeblendet.
- Beleuchtung ist Teil des Gameplays: aktive Produktion, Alarm, Baufortschritt,
  beschädigte Versorgung und Eventzustände verändern Licht und Bewegung.
- Panels verwenden matte, leicht durchscheinende Flächen, präzise Kanten und
  wenige hochwertige Materialakzente. Keine breiten Fantasyrahmen und keine
  glänzenden Standard-Mobile-Buttons.
- Motion ist kurz und funktional: 120–220 ms für UI-Reaktion, längere Animationen
  nur für Bauabschluss, Freischaltung, Belohnung und Welt-Ereignisse.
- Auf Desktop wird zusätzliche Breite für Kontext und Vergleich genutzt; die
  Spielfläche wird nicht einfach vom Hochformat hochskaliert.

### Qualitätsvorsprung, der im Screenshot sichtbar sein muss

Eine fertige Vergleichsaufnahme muss gegenüber LEWZ gleichzeitig zeigen:

1. weniger visuelles Gedränge im HUD bei mindestens gleicher Informationsmenge;
2. besser lesbare Gebäudehierarchie ohne dauerhafte Namensschilder über allem;
3. mehr räumliche Tiefe durch Occlusion, Schatten, Atmosphäre und Ebenen;
4. sichtbar lebende Funktionsbezirke statt zufällig verteilter Dekoration;
5. klarere aktive, fertige, gesperrte und gefährdete Zustände;
6. hochwertige Darstellung in Hochformat und Breitbild.

## 8. Abnahmekriterien für „S“

Ein Screen oder Asset ist erst S, wenn alle folgenden Punkte erfüllt sind:

- Funktion und Thema sind ohne Text erkennbar.
- Perspektive, Licht, Schatten, Pivot und Maßstab stimmen im Spielkontext.
- T1 wirkt hochwertig, aber provisorisch; T10 sichtbar endgamewürdig.
- Die Szene wirkt auch ohne UI bewohnt und zusammenhängend.
- Icons, Rahmen, Schrift und Zustände gehören sichtbar zu derselben Marke.
- Kein wichtiges Element ist ein generisches Textfeld oder ein Platzhaltericon.
- Mobile Lesbarkeit, Safe Area und Touchflächen sind geprüft.
- Runtime-Aufnahme und Performancewerte liegen vor.
- Es wurden keine Login-, Lizenz-, Auth-, Savegame- oder Spielwertdateien geändert.

Zusätzlich gilt: Ein Ergebnis, das LEWZ nur erreicht oder dessen alte UI-Sprache
modern einfärbt, besteht die Abnahme nicht. Die Vergleichsmatrix muss in
Weltkomposition, Lesbarkeit, Bewegung, Responsivität und Zustandsdarstellung
mindestens vier klare Vorteile von GustavosGame dokumentieren. Art-Detail allein
genügt nicht.

## 9. Unmittelbarer nächster Produktionsschritt

Nicht weitere 170 Einzelbilder blind nacheinander austauschen. Zuerst wird die
vollständige T1-Basis-Vertikalscheibe gebaut und als Screenshot abgenommen. Die
Gebäudereihen werden weiterhin einzeln auf S gebracht, aber ab diesem Punkt immer
zusätzlich in dieser Szene bewertet. Dadurch verhindern wir, dass am Ende viele
gute Einzelgrafiken erneut wegen falscher Größe, Leere oder uneinheitlicher
Beleuchtung überarbeitet werden müssen.
