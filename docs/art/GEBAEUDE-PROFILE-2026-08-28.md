# Gebäudeprofile — neue Sprite-Serie

> **Neueste Reihenfolge:** Diese Profile werden zeilenweise produziert: erst t1 für alle Typen, gemeinsame Winkel-/Maßstabs-/Hierarchieprüfung, dann t2 für alle usw. Höhere HQ-Entwürfe sind nur Referenzen. `art/production/projection-v1/` definiert die gemeinsame Projektionsvorgabe. Vorhandene Konzeptbilder sind nicht als geometrisch korrekte Sprites freigegeben.

**Stand:** 28.08.2026  
**Status:** Entwurfs- und Produktionsdokument; keine Laufzeitgrafik wird hiermit freigegeben.

## Zweck und Quellen

Dieses Dokument beschreibt eine neue, eigenständige Gestaltung für alle 14 aktiven Einträge im
Serverobjekt `BUILDINGS`. Es ersetzt weder Runtime-Code noch vorhandene Dateien. Die Angaben
„Ist“ stammen aus `Codebereich/GustavosGame.Nakama/config.ts`; Bauform, Materialien und
Stufen sind Vorschläge („Soll“). Vorhandene PNGs sind Platzhalterbestand und kein Qualitätsnachweis.

Quellen:

- `Codebereich/GustavosGame.Nakama/config.ts`, `BUILDINGS` (Name, `maxLevel`, `footprint`, Mehrfachbau, Freischaltung).
- `ART_BIBLE_ASSETS.md` (Palette und historische Formideen; aktuelle Vorranghinweise gelten vor alten Höhen-/Goldvorgaben).
- `docs/ASSET_PRODUKTION-2026-08-27.md` (Bestandsgrenzen, Sprite-Abnahme, fehlende Wall-Tier-PNGs).
- Bestätigte HQ-Referenz für die Endstufe: `art/concepts/headquarters-progression-v4/Headquarters_t10_landmark_concept.png`.

## Gemeinsamer Produktionsvertrag

Die Serie bleibt painterly-realistisch und postapokalyptisch: kühler blaugrauer Beton, matter
Stahl, Rostläufer, Holz und Segeltuch; warme Fenster und gedämpfte rote Stoffakzente. Kein Neon,
keine Fantasy-Technik, keine Goldzier, keine pauschalen Türme oder überhöhte Repräsentationsarchitektur.

`tier = floor((level-1)/3)+1`: Level 1–3 = t1, …, Level 28–30 = t10. Jede Zeile unten ist
eine sichtbare Bildstufe. Eine Tieränderung braucht eine lesbare Dachlinie oder eine größere
funktionale Masse; einzelne Fenster, Antennen, Banner oder Kleindeko zählen nicht als eigener
Meilenstein. Kernform, Vorderseite und Bodenpunkt bleiben über die Reihe stabil; zusätzliche
Details dürfen die feste Baufläche nicht sprengen. Varianten für Schaden und Kleindeko sind
außerhalb dieser zehn Stufen optional und später zu planen.

## Hierarchie und Abnahme

Das HQ ist ab t1 der visuelle Mittelpunkt und bleibt die stärkste Endstufe der Siedlung. Andere
Gebäude gewinnen Funktion und Dichte, aber keine HQ-artige Zentralhöhe. Belegte Gebäude bleiben
im Allgemeinen bei einem bis zwei Geschossen; nur schmale industrielle Maschinen dürfen lokal
darüber ragen. Hospital bleibt der hellste Bau, House der wärmste, ResearchLab der einzige mit
deutlich tech-blauen Lichtpunkten; Produktionsgebäude lesen sich über Arbeitsmaschinen statt Höhe.

Für jede Stufe gilt: vollständiger Ausschnitt einschließlich Antennen, Rauch, Fahnen und Dach;
transparenter Hintergrund; gemeinsamer Bodenpunkt; kleine Thumbnail-Ansicht muss Typ, Dachform und
Hauptakzent erkennen lassen. Die neue Serie ist erst nach Einzelprüfung in Nah-/Fernansicht und
im Unity-Kontext als Laufzeitgrafik freigabefähig. Vorhandene 130 PNGs und EmergencyTent-Dateien gelten nicht
als geliefert; Wall-Tier-Dateien sind nicht vorhanden und die Mauer wird im Client separat aufgebaut.

---

## 1. Headquarters — Kommandozentrale

**Ist:** `Headquarters`, 4×4 Kacheln, `maxLevel: 30`, einzigartig, HQ-Freischaltung 1.  
**Soll:** Breite, mächtige Operationshalle mit niedriger mittiger Clerestory und flachem Dach;
der Kommandobereich wächst als gestaffelte Dachaufbauten, nicht als früher Turm. Beton/Panzerstahl dominieren,
rote Banner und warme Leitwartenfenster markieren die Führung. t10 folgt der bestätigten v4-
Landmarke; diese Datei liefert kein neues HQ-Bild.

| Tier | sichtbarer Meilenstein (je 3 Level) |
|---|---|
| t1 | breite mächtige Kommandhalle, flaches Dach, niedrige mittige Leitstandkappe mit Fensterband und geschützter Eingang |
| t2 | klar angesetzter niedriger rechter Flügel; Hallenbreite bleibt die Hauptsilhouette |
| t3 | passender niedriger linker Flügel; ausgewogene Operationshalle mit zwei Seitenmassen |
| t4 | substanzielles Eingangsportal mit Treppe, verstärktem Sturz und zwei roten Bannern |
| t5 | volle rechteckige Operationsetage ersetzt die niedrige Leitstandkappe; Kern und niedrige Seitenflügel bleiben erhalten |
| t6 | zweigeschossige Flügel und verstärktes Portal; nur lokale Höhe, keine Zentralspitze |
| t7 | breite gepanzerte Fassung um die Operationsetage; schwere, horizontale Beobachtungsebene |
| t8 | kleines oberes polygonales Kontrollzimmer auf dem Kragen; Antennen bleiben Nebenakzent |
| t9 | Turmterrasse als kompakter Dachaufbau, mehr Beobachtungsfläche, keine monumentale Höhe |
| t10 | bestätigte v4-Landmarke: oberste Kommandokabine mit Schüssel, vollständig im Bildausschnitt, höchste Basiswirkung |

## 2. Farm — Farm

**Ist:** `Farm`, 2×2, `maxLevel: 30`, mehrfach baubar, HQ 1.  
**Soll:** Liegendes Bogengewächshaus plus ein einzelner stehender Silo; gebogenes Dach bleibt lichtdurchlässig
und niedrig. Milchige Kunststoffplatten, Holz, Wellblech und sichtbare Pflanzenreihen; Akzent ist
gedämpftes Blattgrün und warmes Arbeitslicht.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | Folientunnel, Außenbeet, kleiner Arbeitsschuppen und Regenwassertank; erster Bildkandidat vorhanden |
| t2 | zusätzlicher flacher Anzuchtkasten mit aufklappbarem Glasdach entlang des Tunnels, geregelte Bewässerung |
| t3 | kleiner Silo mit Kegeldach und Leiter, Werkzeugwand |
| t4 | festes Gewächshaus, Windrad auf kurzem Mast, erstes rotes Ährenbanner |
| t5 | zweiter Tunnel, Hochbeete, Pumpenkasten und Schlauchführung |
| t6 | Stahlrahmen, Zaun, größere Zisterne, Arbeitslampen unter Traufe |
| t7 | Doppelgewächshaus, hoher Silo, Windrad, sichtbare Bewässerungsrohre |
| t8 | gestufte Anbauhalle, Saatgutregale, zweiter Tank, Reparaturbleche |
| t9 | dichter Anbaukomplex, Solarfläche, klarere Glasfelder, sparsame rote Markierungen |
| t10 | zweigeschossiger Gewächshauskern mit 2 Silos und üppigen Reihen; Höhe bleibt unter HQ-Niveau |

## 3. Sawmill — Sägewerk

**Ist:** `Sawmill`, 2×2, `maxLevel: 30`, mehrfach, HQ 1.  
**Soll:** Offene Werkhalle mit markantem vertikalem Kreissägeblatt und Satteldach. Holzrahmen,
Blech, Sägestaub und Stammstapel sind die Erkennung; warmes Licht nur an der Maschine.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | Sägebock unter Plane, Handsäge, kleiner Stammstapel |
| t2 | Holzrahmen mit niedrigem Satteldach, Handwinde, Bretterstapel |
| t3 | kleines Kreissägeblatt, offener Maschinenschuppen, Späne |
| t4 | feste Halle, mittleres Blatt mit Riemenantrieb, rotes Sägeblattbanner |
| t5 | seitlicher Holzschuppen, mehr Stämme, einfache Schiene |
| t6 | Stahlträger, geschützter Motor, Kranarm und Werkbank |
| t7 | Doppelhalle, großes Blatt, Förderband, Stammkran |
| t8 | gedecktes Bretterlager, zweites Antriebsgehäuse, stärkere Staubabsaugung |
| t9 | kompakter Industriehof mit Portalkran und geordneten Stapeln |
| t10 | zwei Blätter, Portalkran, Förderstrecke und Motorhaus; robuste Breite statt Turm |

## 4. Warehouse — Lager

**Ist:** `Warehouse`, 3×3, `maxLevel: 30`, einzigartig, HQ 2.  
**Soll:** Breite flache Halle mit großem Rolltor und asymmetrischem Containerstapel; sanftes
Pult-/Satteldach, Betonfundament, Stahlhaut und Holzpaletten. Erkennung über Tor und Container,
nicht über Schornsteine.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | verschließbare Blechkiste, Plane, zwei Paletten, kleines Tor |
| t2 | niedrige Lagerhütte mit Pultdach, erstes Rolltor |
| t3 | fester Betonboden, zweiteilige Halle, drei Kistenreihen |
| t4 | breite Halle mit Satteldach, großes Rolltor, Container an einer Seite |
| t5 | überdachte Laderampe, Kranbahn und beschriftete Paletten |
| t6 | Betonstützen, Stahlplatten, zweites Tor, Wachlicht |
| t7 | hoher Containerstapel, seitliche Kranbahn, zwei Rampen |
| t8 | geschützter Innenhof, Kran, verriegelte Container und Dachlüfter |
| t9 | verstärkte Logistikhalle, geordnete Containerbrücke, dezentes rotes Leitschild |
| t10 | mehrfeldrige Lagerbastion mit drei Toren und abgestuften Containern; flach und breit |

## 5. SteelMill — Stahlwerk

**Ist:** `SteelMill`, 2×2, `maxLevel: 30`, mehrfach, HQ 2.  
**Soll:** Kompakte asymmetrische Schmelzhalle mit flachem Sheddach, zwei ungleich hohen Schloten
und Ofentor;
genieteter Stahl, Ruß, Rost und gedämpftes Orange im Ofenspalt. Schlote sind funktionale Signatur,
kein beliebig wachsender Turm.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | Feldesse unter Blechdach, Blasebalg, ein Barrenstapel |
| t2 | niedrige Schmiedehalle, kleiner Schlot, Ofenöffnung |
| t3 | fester Ofenkubus, Kühlrohr, Erzkarren auf kurzer Schiene |
| t4 | Halle mit einem hohen Schlot, klarer Ofenspalt, Barrenbanner |
| t5 | zweiter niedriger Schlot, Druckkessel, Schlackehaufen |
| t6 | genietete Außenhaut, Kranarm, Funken und Kühlbecken |
| t7 | zwei ungleiche Schlote, Schmelztiegelkipper, größerer Kran |
| t8 | Hochofenmantel, Rohrbrücke, dampfendes Kühlbecken |
| t9 | geordnete Gießbahn, dritte kleine Abgasleitung, weniger improvisierte Flicken |
| t10 | massiver Ofenkomplex mit drei Schloten, Gießbahn und Portalkran; heißestes Ressourcengebäude |

## 6. Refinery — Raffinerie

**Ist:** `Refinery`, 2×2, `maxLevel: 30`, mehrfach, HQ 3.  
**Soll:** Einzigartiger Tankcluster aus Zylindern mit gewölbten Deckeln und flachen Wartungsdächern,
Laufstegen und sichtbarem Rohrgeflecht; kleines Kontrollhaus bleibt unten. Stahl, dunkle Dichtungen, Rost und einzelne warme
Kontrollfenster; keine chemisch-neonfarbenen Flüssigkeiten.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | ein liegender Tank, Handpumpe, Schlauch und Plane |
| t2 | kleiner stehender Tank mit Leiter, Auffangwanne |
| t3 | zwei Tanks, kurze Rohrbrücke, Kontrollkiste |
| t4 | Tankcluster mit Laufsteg, Kontrollhaus, rotes Gefahrenschild |
| t5 | dritter Tank, Ventilräder, kleine Fackel ohne große Flamme |
| t6 | Isolierflicken, Rohrrahmen, Messuhr und Leckwanne |
| t7 | vier Tanks auf unterschiedlicher Höhe, dichtes Rohrgeflecht |
| t8 | Wartungsplattform, Pumpenhaus, Tankwagenanschluss |
| t9 | sechs Tanks, geordnete Leitungen, matte Warnstreifen |
| t10 | kompakter Raffineriehof mit Tankkranz, Rohrbrücke und Kontrollhaus; zylindrisch statt turmartig |

## 7. Barracks — Kaserne

**Ist:** `Barracks`, 3×3, `maxLevel: 30`, einzigartig, HQ 3.  
**Soll:** Wehrhafter rechteckiger Kasernenbau aus versetzten Zwillingsflügeln mit zwei flach geneigten
Satteldächern und offenem Drillhof. Ein kleiner seitlicher Wachposten genügt; kein zentraler HQ-Turm.
Beton, Sandsäcke, dunkler Stahl und rote Kriegsbanner; der Trainingshof bleibt sichtbar.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | lange niedrige Unterkunft mit Blech-Satteldach, seitlichem Ausrüstungsvordach und offenem Übungshof; erster Bildkandidat vorhanden |
| t2 | zusätzlicher niedriger Versorgungsanbau mit eigenem Pultdach an der Rückseite der Unterkunft |
| t3 | versetzter zweiter Flügel, kleiner Innenhof und Waffenständer |
| t4 | fester Zwillingsbau mit gedecktem Drillhof und seitlichem Wachposten |
| t5 | verbindender Querbau, getrennte Eingänge und sichtbarer Ausrüstungsbereich |
| t6 | Panzerplatten, seitliches MG-Nest, verstärkte Türen und Übungshindernisse |
| t7 | längere Flügel, überdachter Drillhof, kleiner erhöhter Seitenposten |
| t8 | zusätzliche Werkstatt-/Munitionsmasse am Rand, geschützte Laufwege |
| t9 | geschlossenes Hofensemble mit klarer Kasernenfront, ohne Zentralaufbau |
| t10 | kompakte zweigeschossige Zwillingsflügel-Kaserne mit Drillhof; höchste Masse bleibt horizontal |

## 8. ShootingRange — Schützenstand

**Ist:** `ShootingRange`, 3×3, `maxLevel: 30`, einzigartig, HQ 5.  
**Soll:** Langer, niedriger Bau mit Pultdach über parallelen Schießbahnen, Erdwall und großer
runder Zielscheibe. Holz, Sandsäcke, dunkler Stahl und rote Warnmarkierung; Zielscheibe bleibt
größtes Einzelzeichen.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | zwei offene Bahnen, Sandsackblenden, kleine Zielscheibe |
| t2 | Pultdach über Schießstand, Erdwall und Gewehrständer |
| t3 | drei Bahnen, feste Trennwände, Zielscheibe mit Einschusslöchern |
| t4 | niedrige Halle, große Frontzielscheibe, rotes Fadenkreuzbanner |
| t5 | vier Bahnen, Beobachtungsplattform, Munitionskisten |
| t6 | Stahlblenden, überdachter Waffenraum, Warnlampe |
| t7 | fünf Bahnen, hoher Beobachtungsstand, bewegliche Ziele |
| t8 | Dachzielscheibe, gedeckte Laufwege und Schallschutzwände |
| t9 | sechs Bahnen, Scharfschützenplattform, geordnete Zielschienen |
| t10 | vollständiges Ausbildungszentrum mit Beobachtungsturm und sechs Bahnen; lang statt hoch |

## 9. VehicleDepot — Fahrzeughalle

**Ist:** `VehicleDepot`, 3×3, `maxLevel: 30`, einzigartig, HQ 8.  
**Soll:** Breite Quonset-/Tonnenhalle mit zwei bis drei hohen Garagentoren; gebogenes Dach,
Kranarm und sichtbare Fahrzeuggrube. Dunkler Stahl, Beton, Reifen und Ölflecken; rotes Zahnrad
als sparsame Markierung.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | Plane über Werkbank, Reifen, zerlegter Motor |
| t2 | kleiner Bogenrahmen, ein Garagentor, Werkzeugwand |
| t3 | feste Tonnenhalle, Fahrzeuggrube, erstes Torlicht |
| t4 | breite Halle, zwei Tore, rotes Zahnradbanner, Transporterrahmen |
| t5 | seitliche Teilelager, Kettenzug, Reifenstapel |
| t6 | Stahlbogen, Schweißplatz, Kraftstofffässer mit Auffangwanne |
| t7 | drei Tore, Kranarm, halb montiertes Fahrzeug, größere Werkstatt |
| t8 | überdachte Rampe, Hebebühne, Ersatzteilregale |
| t9 | verstärkte Bogenhalle, zweiter Kran, geordnete Fahrzeugplätze |
| t10 | Fahrzeugzentrum mit drei Toren, Kranbahn und sichtbarem Reparaturhof; breiteste Produktionshalle |

## 10. Hospital — Lazarett

**Ist:** `Hospital`, 3×3, `maxLevel: 30`, einzigartig, HQ 4.  
**Soll:** Helle, niedrige Klinik in U-/L-Grundform mit flachem Dach, Triage-Vordach und geschütztem
Innenhof. Ein fiktives, gut lesbares tealfarbenes Medizinschild aus Schild und Verband ersetzt
medizinische Marken. Geweißelter Beton, Segeltuch, warmes Fensterlicht; hellster Bau der Basis.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | kleiner fester Behandlungsraum mit Rampe und angeschlossenem Sanitätszelt; tealfarbenes Schild-Verbandsymbol; erster Bildkandidat vorhanden |
| t2 | das angeschlossene Sanitätszelt erhält eine feste niedrige Wandschale und ein Pultdach; Behandlungsraum und Rampe bleiben |
| t3 | erster Klinikflügel mit flachem Dach, Triagefenster und geschützter Tür |
| t4 | L-förmiger Bau mit klarer Triagefront und hellem Medizinschild |
| t5 | zweiter niedriger Flügel, Sauerstoffbank und überdachter Innenhof |
| t6 | verbundene U-Form, Medikamentenlager, Krankenwagen am Rand |
| t7 | verbreiterte Triagehalle, geschützter Hof und helle Dachaufbauten |
| t8 | kleiner Quarantäneanbau, gedeckte Wege und medizinische Versorgungsrampe |
| t9 | vollständiger niedriger Klinikcampus, zweigeschossiger Eckbereich statt Hochhaus |
| t10 | helle U-Klinik mit großer Triage, Medizinschild und Innenhof; maximal zwei Geschosse |

## 11. Wall — Mauer / interne District-Trennung

**Ist:** `Wall`, logischer Eintrag 1×1, `maxLevel: 30`, `multiple: false`, HQ 1. Der Client
behandelt Wall separat: `BuildVisual` liefert kein Gebäude, `BuildPerimeter` erzeugt ausschließlich die
interne District-Trennmauer mit offenen Durchgängen und eigener Auswahl. `wallDefenseForce`,
`wallFortifyPct` und `maxTraps` binden die sichtbare Verstärkung an Verteidigung, Garnisonsbonus
und Fallen-Kapazität. Das ist ein Soll für modulare Assets, kein vorhandener Dateibestand.

**Dach/Krone:** Die Mauer hat kein Gebäudedach; ihre Dachfunktion ist eine durchgehende Wehrgangkrone
aus Brüstung, Zinnen, Gitterrost und Stacheldraht. Diese Krone muss im Ring durchgehend lesbar sein.
Der vorhandene Code in `Base3D.BuildPerimeter` begrenzt die Mauerlaufhöhe bereits:
`H = 1.7 + 0.09 * min(24, max(0, wallLvl - 1))`, also maximal 3,86 Welteinheiten
 ohne Kappe/Zinnen. Die Eckturmkörper verwenden separat `TH = 2.7`. Das sind Werte der
alten Darstellung, keine Abnahme für neue Sprites. Das künftige Höhenbudget relativ zu den
niedrigen Gebäudedächern muss in der festen Kamera geprüft werden.

**Vorgeschlagene Modulnamen (kein Runtime-Loadervertrag):** `bld_Wall_straight_tXX`,
`bld_Wall_corner_tXX`, `bld_Wall_tower_tXX`, `bld_Wall_gate_tXX`; zusätzlich `prop_wall_buttress`.
Die Benennung muss vor Produktion gegen den tatsächlichen Loader geprüft werden. Gerade Segmente müssen kachelbar sein,
Ecken ohne sichtbare Naht anschließen und Türme gestalterisch über den Segmenten liegen.
Der aktuelle Torparameter lautet `gate = 5f` in Welteinheiten; Pfeiler und Durchfahrt müssen
gemeinsam geprüft werden, statt daraus pauschal fünf Meter lichte Breite abzuleiten. Der konfigurationsseitige 1×1-Footprint beschreibt den Logikanker,
nicht die sichtbare Ringfläche.

| Tier | sichtbarer Meilenstein für Ring und Module |
|---|---|
| t1 | Palisade aus Autowracks, Bauzäunen und Sandsäcken; Torlücke, niedrige Ecken |
| t2 | verbundene Holz-/Blechsegmente, erste Betonfüße, einfache Schlagbäume |
| t3 | niedrige Betonsegmente mit Ankerlöchern, Leiter und provisorischem Tor |
| t4 | durchgehende Betonmauer mit Wehrgang, geraden Segmenten, Ecken und Torhauskern |
| t5 | Brüstung, Zinnen, Sektorennummern, Innenaufgänge und erste Fallenhalter |
| t6 | Verstärkungspfeiler, Gitterrost, Sandsacknester und geschweißtes Schiebetor |
| t7 | verstärkte Mauerabschnitte, vier Ecktürme mit Plattformen und Suchscheinwerferhalter |
| t8 | verstärkte Torflügel, Torwachhaus, Stacheldrahtkrone und klar erkennbare Fallenpunkte |
| t9 | geschlossene Ringwirkung, breitere Wehrgänge und geordnete Turmplattformen; Höhe bleibt im Kamerabudget |
| t10 | stärkste zulässige interne District-Barriere innerhalb des Kamerabudgets; Sensoren und offene Durchgänge, keine Außenringwirkung |

## 12. ResearchLab — Labor

**Ist:** `ResearchLab`, 3×3, `maxLevel: 30`, einzigartig, HQ 6.  
**Soll:** Niedriger Laborcluster aus zwei flachen Beton-/Stahlkörpern mit einer kleinen segmentierten
Dachkuppel. Kabeltrassen, Solarpaneele und Sensoren verteilen sich an den Seiten; Antennen sind
Nebenfunktion und keine Upgrade-Hauptform. Beton, Glas und Stahl; Tech-Blau bleibt der einzige
deutliche blaue Emissive-Akzent, Probenlicht nur sehr schwach.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | Bretterlabor unter Plane, kleine Solarzelle, Probenkiste und Kabelbündel |
| t2 | niedriger Technikcontainer mit flachem Dach, Lüftungsgitter und einem Sensorlicht |
| t3 | fester Laborblock, seitlicher Generator und kleines Probenfenster |
| t4 | zweiter niedriger Körper, kleine Segmentkuppel, geschützter Eingang |
| t5 | verbundener Laborraum, Solarpaneele und seitliche Kühlboxen |
| t6 | flacher Cluster mit Kabeltrasse, Batteriebank und Wetterstation |
| t7 | verbreiterte Laborgruppe, Kuppel klar sichtbar, Serverfenster und Sensorrahmen |
| t8 | Kuppel mit kleinem Öffnungssegment, überdachter Probenhof und Versorgungsanbau |
| t9 | geordneter Forschungscluster, zusätzliche Dachgeräte und abgeschirmter Technikraum |
| t10 | niedriger Observatoriums-/Laborhof mit kleiner Kuppel und Serverkern; maximal zwei Geschosse |

## 13. Embassy — Botschaft

**Ist:** `Embassy`, 2×3, `maxLevel: 30`, einzigartig, HQ 7.  
**Soll:** Bescheidener, rechteckiger Versammlungspavillon mit kleinem Portikus, flachem Pultdach
und zwei Fahnen. Ein gepflasterter Innenhof und ein sichtbarer Sitzungstisch geben die Funktion;
helle Stein-/Betonflächen, patiniertes Metall, Rot und neutrales Weiß schaffen Würde durch Ordnung und Maßstab.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | Zeltpavillon, Verhandlungstisch, zwei Fahnen und Laterne |
| t2 | kleiner Holz-/Blechpavillon mit geradem Pultdach und Stufen |
| t3 | niedriger Steinraum, zwei Pfeiler, Plakette und markierter Hof |
| t4 | klarer Portikus, flache Dachkante, Sitzbank und neutraler Fahnenpartner |
| t5 | seitlicher Besprechungsraum, überdachter Hof und zwei feste Masten |
| t6 | heller Beton-/Steinbau mit geschütztem Eingang und Sandsäcken am Rand |
| t7 | vollständiger Pavillon mit kleinem Portikus, Innenhof und Empfangstisch |
| t8 | niedriger Seitenflügel, gedeckte Verbindung und vier kleine Fahnen |
| t9 | geordnetes Hofensemble, Laternen und gepflasterter Vorplatz |
| t10 | bescheidener Botschaftspavillon mit Portikus und Innenhof; höchstens zwei Geschosse, klare Fahnen- und Eingangssilhouette |

## 14. House — Wohnhaus

**Ist:** `House`, 2×2, `maxLevel: 30`, mehrfach baubar, HQ 2.  
**Soll:** Schmales, bewohntes Wohnhaus mit steilem Satteldach und Schornstein; die einzige stark
geneigte Dachform. Beton/Ziegel, Holzverschalung, geflicktes Blech, Wäsche und Pflanzen machen
den Typ menschlich. Warmes Fensterlicht ist der stärkste Wohnakzent.

| Tier | sichtbarer Meilenstein |
|---|---|
| t1 | Hütte aus Brettern und Plane, ein warmes Fenster, Ofenrohr |
| t2 | fester Erdgeschossblock, kleines Satteldach, Regentonne |
| t3 | zweigeschossiger Kern, zwei Fenster, Wäscheleine und Blumenkasten |
| t4 | Haus mit steilem Dach, Außentreppe, roter Stoffakzent an der Tür |
| t5 | kleiner Balkon, Holzverschalung, Fahrrad und mehr Fenster |
| t6 | reparierter Dachfirst, Schornsteinrauch, Vorbau und Pflanzenkisten |
| t7 | zweigeschossiger Kern mit Außentreppe, Balkon und kleinem Seitenanbau |
| t8 | zusätzlicher Wohnflügel, überdachter Balkon und Dachkasten für Pflanzen |
| t9 | kompakter Wohnhof, mehrere Anbauten und Laternen; Dachlinie bleibt niedrig |
| t10 | vollständiges zweigeschossiges Wohnhaus mit variierter Fassade, Balkon, Gartenkasten und Bänken |

## Offene Produktionsprüfung

Vor jeder Folgestufe muss die aktuelle Stufe für alle 14 aktiven Typen vollständig geprüft sein.
Es werden keine weiteren t4/t7/t10-Anker einzelner Gebäude vorgezogen. Für jede Stufe sind Silhouette,
Bodenpunkt, vollständiger Ausschnitt, Farbpalette, kleine Lesbarkeit und Funktionszeichen zu
prüfen. Wall braucht zusätzlich Nahttest für gerade Segmente/Ecken, Torbreite, Turmübergang und
Ringdarstellung. Die Prüfung entscheidet über die Eignung der Asset-Kandidaten; sie ändert weder `config.ts` noch
den Loader und macht vorhandene Platzhalter nicht nachträglich zu freigegebenen Assets.


## Bereits erzeugte Konzeptkandidaten

Die HQ-Auswahl v6 enthält zehn Bilder. Für Farm, Kaserne und Lazarett liegen zusätzlich drei Grundstufen in `art/concepts/building-identities-v1/` vor. Diese neuen Bilder sind RGB-Konzepte auf dunklem Hintergrund, keine freigestellten oder im Spiel geprüften Sprites. Die Angaben oben wurden auf diese ersten Kandidaten abgestimmt; alle späteren Stufen der anderen Familien bleiben Entwürfe. Lunas Erstfassung wurde bei der Hauptprüfung hinsichtlich alter Höhenvorgaben, HQ-Stufenfolge und bestehender Mauergeometrie korrigiert.
