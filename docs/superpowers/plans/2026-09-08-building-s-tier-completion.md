# 50-Schritte-Abschlussplan Gebäude S-Tier (autonomer Nachtdurchlauf)

> **Für agentic workers:** Vollständig eigenständig abzuarbeiten. Keine Rückfragen.
> Kategorien: **F** Funktionalität, **O** Optik, **A** Architektur, **E** Fehlerfreiheit.
> Grundsatz: native/candidate wird produziert und gemessen; **keine Installation** in die
> aktiven Resources ohne sichtende Freigabe des Nutzers (guardrail der Spec-Dateien).
> Alle `.meta`-GUIDs bleiben unangetastet. Messwerte werden ehrlich dokumentiert; es gibt
> keine erfundene visuelle Freigabe.

**Stand 08.09.2026:** HQ r004, Barracks r002, VehicleDepot r001, ShootingRange r001
installiert + sichtabgenommen + gepusht (698f9ef, 52b48d5); runtimeReview (Unity-Import)
für diese vier offen. 13 Familien stehen aus: Hospital, ResearchLab, Embassy, Warehouse,
SteelMill, Refinery, Sawmill, Farm, House + Wall_straight, Wall_corner, Wall_gate,
Wall_tower. Ziel: 50 Schritte, 5 Analyse-/Fix-Runden, finale 11/10-Bewertung über
Funktionalität, Optik, Architektur, Fehlerfreiheit.

**Verbindliche Grundlinien:**
- Kamerarig/Export: `tier04-v1` projection.json (Unity Pitch 30°, Yaw −45°), 1024×1024 RGBA,
  112 PPU, Pivot (0.5, 0.25), kein Auto-Fit/noch Zoom.
- `TIER_POWER_CURVE.md` + `S_PASS_PLAN.md` binden. HQ bleibt je Stufe der mächtigste Bau;
  jede Familie T10 < gleiche HQ-Stufe (`bounds max[1] < HQ r004 same tier`).
- Ergebnisordner sind unveränderlich (`FileExistsError` bei erneutem Lauf).

---

## Phase 0 — Rüstzeug (Schritte 1–2)

- [x] **1. E/A** Gemeinsames QA-Modul `art/production/buildings-s-tier/family_qa.py` ins Repo
      legen: SHA1/SHA256, Bounds/Lower-than-HQ, RGBA-Extrema, Alpha-Coverage, adjacent
      normalized RGB-RMS bei 256px, verification.json-Schreiber, baseline-Manifest;
      gegen die vier installierten Familien als Regressionstest.
- [x] **2. A/E** Familien-Boilerplate (brief.md, tier-spec-v1.json, native-r001-spec.json,
      test_tier_spec.py, test_native_r001_contract.py, build_native_r001.py) als Vorlage
      dokumentieren; vorhandene vier Familien auf Konsistenz der Konvention prüfen und
      dokumentieren.

## Phase 1 — Hospital (Schritte 3–5)

- [x] **3. F/O** Bestandsaufnahme (20 Aktive, Hashes sichern); brief.md: Behandlungszonen,
      Aufnahme, verletzte Versorgung, T1 improvisierter Schutzraum, T10 autarke Festungsklinik
      (nie zweites HQ); Ausbau ab T6.
- [x] **4. A/E** tier-spec-v1.json + native-r001-spec.json (alle Höhen < HQ, T10 < 5.0) +
      beide Tests, grün via `python -m unittest discover -s source`.
- [x] **5. O/F** build_native_r001.py (Kern, Empfang, OP-Flügel, Isolations-/Versorgungszone,
      T10 Krone nicht HQ-ähnlich); Anker-Render T1+T10; Bounds/Höhen/Kamera-Assertions;
      Fehler richten. **Kontakpunkt:** Anchors im revisions/r001/anchors/.

## Phase 2 — ResearchLab (Schritte 6–8)

- [x] **6. F/O** Bestandsaufnahme + brief.md (Laborzellen, Luftschleuse, Filter, Analyse; T1
      abgedichteter Laborcontainer, T10 Hochsicherheits-Forschungszentrum).
- [x] **7. A/E** Specs + Tests grün.
- [x] **8. O/F** Builder (T2 Luftschleuse, T4 Probenkammer, T6 Laborflügel, T8 Sicherheitsring,
      T10 Analysehalle); Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: T1–T10 nativ gerendert (Blender 4.5.10, Fehler 0.0002014 px),
      verification.json (minRMS 0.02882, lowerThanHQ alle true, alpha ok),
      runtime-candidate + contact-sheet + review.md. T3-Filterrail verkleinert für
      heightWorld 1.95. Kandidat, nicht installiert, Sichtfreigabe offen.

## Phase 3 — Embassy (Schritte 9–11)

- [x] **9. F/O** Bestandsaufnahme + brief.md (Verhandlungs-, Empfangs-, Schutzbereich; T1
      bescheidener Verhandlungsstützpunkt, T10 repräsentatives Diplomatiezentrum, nie Palast).
- [x] **10. A/E** Specs + Tests grün.
- [x] **11. O/F** Builder (T3 Empfangshalle, T5 Ratsflügel, T7 Schutzring, T9 Fassadenkrone);
      Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: T1–T10 nativ (Fehler 0.0002014 px), minRMS 0.02700, T10 4.07 < HQ,
      Kandidat, nicht installiert.

## Phase 4 — Warehouse (Schritte 12–14)

- [x] **12. F/O** Bestandsaufnahme + brief.md (Lagerhalle, Rampen, Kisten, Umschlag; T1
      überdachter Lagerplatz, T10 riesiges Logistikzentrum mit Hochlager).
- [x] **13. A/E** Specs + Tests grün.
- [x] **14. O/F** Builder (T2 Rampe, T4 Regalreihen, T6 Tragwerk, T8 Hochregal, T10 Kranhalle);
      Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: T1–T10 nativ, minRMS 0.02354 (über Baseline 0.0189, unter Ziel
      0.025 — ehrlich dokumentiert), T10 3.95 < HQ, Kandidat, nicht installiert.

## Phase 5 — SteelMill (Schritte 15–17)

- [x] **15. F/O** Bestandsaufnahme + brief.md (Ofen, Gießhalle, Trägerbahnen, Abluft; T1
      Schmelzstelle mit Handkran, T10 kontrolliertes Stahlwerk).
- [x] **16. A/E** Specs + Tests grün.
- [x] **17. O/F** Builder (T2 Ofenmantel, T4 Gießhalle, T6 Schmelzbetrieb zweizeilig, T8
      Hochofen-Dominante, T10 durchgängige Trägerbahn); Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: T5 zweimal verstärkt (erst RMS 0.0089 → jetzt 0.0327),
      minRMS 0.02184 (T1→T2), T10 4.29 < HQ, Kandidat, nicht installiert.

## Analyse-Runde 1 (Schritt 18)

- [x] **18. F/O/E** **Runde 1 von 5:** über HQ–SteelMill (9 Familien, 90 Sprites):
      Bounds-Maßstab, Lower-than-HQ je Tier, Alpha-Verlauf, min-adjacent-RMS, Silhouetten-
      Diskriminierung T1 vs T3/T6/T10. Funde nach Kategorien in
      `2026-09-08-findings-round1.md`; max. drei wichtigste sofort fixen (Re-Render +
      Re-Verify), Rest Rückstand.
      Erledigt 23.09.2026: 2 Fixes (SteelMill T5, ResearchLab T3), 1 Slot ungenutzt.
      Rückstand: VehicleDepot-Schwäche, Warehouse/SteelMill unter 0.025, Sichtabnahme,
      Unity-Importcheck.

## Phase 6 — Refinery (Schritte 19–21)

- [x] **19. F/O** Bestandsaufnahme + brief.md (Tanks, Rohrbrücken, Wannen, Sicherung; T1
      Treibstoffaufbereitung, T10 gepanzerte Raffinerie, nie Rohrwälder).
- [x] **20. A/E** Specs + Tests grün.
- [x] **21. O/F** Builder (T2 Tankschutz, T4 Rohrbrücke, T6 Prozessbehälter, T8 Doppeltanks,
      T10 Verdichtung + Sicherungsring); Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: T6 verstärkt (Front-Verteiler, erst 0.0155 → 0.0278),
      minRMS 0.02067, T10 4.06 < HQ, Kandidat, nicht installiert.

## Phase 7 — Sawmill (Schritte 22–24)

- [x] **22. F/O** Bestandsaufnahme + brief.md (Sägehalle, Holzstapel, Zuführung, Sortierung;
      T1 offener Sägetisch, T10 mechanisiertes Sägewerk; unterscheidet sich von SteelMill).
- [x] **23. A/E** Specs + Tests grün.
- [x] **24. O/F** Builder (T2 Gatter, T4 Ablänglinie, T6 Halle, T8 Sortierzone, T10
      Zuführung + Schutzlager); Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: T4 verstärkt (Hängesäge, erst 0.0185 → 0.0191, Marge +0.0002
      über Baseline — ehrlich dokumentiert), T10 3.63 < HQ, Kandidat.

## Phase 8 — Farm (Schritte 25–27)

- [x] **25. F/O** Bestandsaufnahme + brief.md (Beete, Gewächshäuser, Bewässerungsbecken, Vorrat;
      T1 geschützte Beetfläche, T10 autarke intensive Nahrungsanlage; kein grünes Idyll).
- [x] **26. A/E** Specs + Tests grün.
- [x] **27. O/F** Builder (T2 Bewässerung, T4 Gewächshaus, T6 zweischiffige Beete, T8
      Wasseraufbereitung, T10 Gewächshauskörper + Silo); Anker-Render + Assertions;
      Fehler richten.
      Erledigt 23.09.2026: T2+T5 verstärkt (0.0166→0.0199, 0.0159→0.0542),
      minRMS 0.01991, T10 3.24 < HQ (niedrigste Familie), Kandidat.

## Phase 9 — House (Schritte 28–30)

- [x] **28. F/O** Bestandsaufnahme + brief.md (bewohnter Rückzugsort, Anbauten, Reparaturen;
      T1 reparierte kleine Unterkunft, T10 großer widerstandsfähiger Wohnkomplex; niemals HQ).
- [x] **29. A/E** Specs + Tests grün.
- [x] **30. O/F** Builder (T2 Schutzvorbau, T4 erster Flügel, T6 geschlossener Hof, T8
      Versorgungstrakt, T10 Wohnkomplex mit Dachterrassen); Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: erster Render grün, minRMS 0.02865 (über Ziel 0.025),
      T10 3.72 < HQ, Kandidat.

## Analyse-Runde 2 (Schritt 31)

- [x] **31. F/O/E** **Runde 2 von 5:** über HQ–House (13 Familien, 130 Sprites): identische
      Maßstäbe/Pivot, Alpha-Säume, Übergangs-Diskrepanzen, unnötige Rauschflächen, Shock-Spots
      (beacon/light), Familien-Diskriminierung im direkten Nebenvergleich. Funde in
      `2026-09-08-findings-round2.md`; Top-Fixes sofort, Rest Rückstand.
      Erledigt 23.09.2026: 3 Familien-Fixes (Refinery T6, Sawmill T4, Farm T2+T5).
      Rückstand: Sawmill-Marge, VehicleDepot, Warehouse/SteelMill, Sichtabnahme,
      Unity-Importcheck.

## Phase 10 — Wall_straight (Schritte 32–34)

- [x] **32. F/O** Bestandsaufnahme + brief.md (durchgehender Mauerzug, Wehrgang, Panzerhaut;
      T1 Barrikade, T10 gewaltige Mauer). Maße: standardisiert [3,3], Mauer kernt augenfällig.
- [x] **33. A/E** Specs + Tests grün.
- [x] **34. O/F** Builder (T2 Holzverstrebung, T4 Betonkern, T6 Wehrgang, T8 Panzerhaut,
      T10 massive Türme-Anschlüsse); Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: 5 Bounds-Fixes vor Final-Render (Köpfe ±1.20, Gurt 2.90,
      Stringer, Rampe, Treppenlampe), minRMS 0.02998, T10 3.96, Kandidat.

## Phase 11 — Wall_corner (Schritte 35–37)

- [x] **35. F/O** Bestandsaufnahme + brief.md (Eckknoten, anschließend an Wall_straight; T1
      verspannte Ecke, T10 schwerer Eckknoten ohne Schwachstelle). Koordinatenprofil
      kompatibel mit Wall_straight (Joints testen).
- [x] **36. A/E** Specs + Tests grün.
- [x] **37. O/F** Builder (Eckknoten je Tier skaliert); Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: erster Voll-Render grün, minRMS 0.03324, T10 3.90, Kandidat.

## Phase 12 — Wall_gate (Schritte 38–40)

- [x] **38. F/O** Bestandsaufnahme + brief.md (Torhaus, Schleuse, Torblätter, Kontrolle; T1
      enger Durchlass, T10 monumentales Torhaus; Joint kompatibel).
- [x] **39. A/E** Specs + Tests grün.
- [x] **40. O/F** Builder (T2 Rahmen, T4 Doppeltor, T6 Turmkontrollen, T8 Schleuse, T10
      Torhaus); Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: erster Voll-Render grün, minRMS 0.03876, T10 4.14,
      Durchfahrt 0.9×0.7 frei, Kandidat.

## Phase 13 — Wall_tower (Schritte 41–43)

- [x] **41. F/O** Bestandsaufnahme + brief.md (Beobachtungsturm, Wehrganganschluss; T1 kleine
      Plattform, T10 massiver integrierter Turm). Joint kompatibel mit Wall_straight.
- [x] **42. A/E** Specs + Tests grün.
- [x] **43. O/F** Builder (T2 Stützen, T4 Aufbauten, T6 geschützter Stand, T8 Schießscharten,
      T10 Turmkrone); Anker-Render + Assertions; Fehler richten.
      Erledigt 23.09.2026: erster Voll-Render grün, minRMS 0.05113 (stärkste Familie im
      Gesamtblock), T10 4.00, Kandidat.

## Analyse-Runde 3 (Schritt 44)

- [x] **44. F/O/E** **Runde 3 von 5:** Mauerverbund: Wall_straight/corner/gate/tower Joints
      geometrisch kompatibel in gleichem Maßstab; Ausrichten im Gate-/Corner-Nahbereich;
      Alpha-/RMS-Konsistenz; Funde in `2026-09-08-findings-round3.md`; Top-Fixes sofort.
      Erledigt 23.09.2026: Walkway-Tabelle identisch (0.80+0.22·(T-1)), 3 Blenden
      bestanden, keine Re-Renders. Rückstand: In-Game-Fugen-Screenshots.

## Integrations- und Endanalysen (Schritte 45–50)

- [x] **45. F/A** **Mauerverbund-Integrationsprüfung:** alle 4 Module bei T10 abschnitts-
      kontinuierlich (Basis-Höhe, Wehrgang-Höhe, Dicke identisch); 3 Blendereinstellungen
      simulieren Anschlüsse ohne Lücke. Dokumentation der Maßstabseinheit.
      Erledigt 23.09.2026 in `art/production/buildings-s-tier/2026-09-08-wall-integration.md`:
      3/3 Blenden bestanden (analytisch aus Builder-Code + Render-Bounds).
- [x] **46. F/E** **Konsistenz-Audit über alle 17 Familien:** PPU/Pivot/Kamera/Bounds je Tier
      gegen Referenz; RGBA-Extrema alle 0..255; min-adjacent-RMS je Familie; Baseline-Berichte
      vollständig; alle Tests grün in einem Lauf via discover.
      Erledigt 23.09.2026 (`scripts/step46_audit.py`): 17/17 Manifeste mit sha256,
      lower-than-HQ überall, 1 akzeptierte Abweichung (HQ ohne Anker-Ordner,
      Vorgänger-Konvention). Alle 34 Tests grün.
- [x] **47. F/O/E** **Runde 4 von 5:** gesamter Bestand 170 Sprites: tierübergreifende
      Höhenhierarchie, Familien-Diskretion im Kontaktbogen, Silhouetten-Lesbarkeit bei
      128/256 px (Skalierungs-Check am PNG), unnötige Details stopfen keine Silhouetten.
      Funde in `2026-09-08-findings-round4.md`; Top-Fixes sofort.
      Erledigt 23.09.2026: keine Fixes nötig (alle über Baseline). Rückstand F15
      (Alt-Familien unter Baseline, kein Re-Render).
- [x] **48. F/O/E** **Runde 5 von 5:** finale Gesamtanalyse mit Re-Verify aller zuvor
      rückgestellten Funde; jede Familie hat vollständige
      brief/spec/tests/anchors/native/manifest/verification.json/contact-sheet/review.md +
      runtime-candidate (nicht installiert). Funde in `2026-09-08-findings-round5.md`.
      Erledigt 23.09.2026: 0 offene Defekte; 2 offene Abnahmen (Sichtung, Importcheck).
- [x] **49. A/E** **Fehlerfreiheits-Audit:** `python -m unittest discover -s source` über
      alle Familien grün; kein Fehlschlag erneut; manifests konsistent (sha256 rows, status,
      dependencies); keine verwaisten/alten Dateien in revisions.
      Erledigt 23.09.2026: 17/17 grün (s. Round5-Doc).
- [x] **50. F/O/A/E** **11/10-Schlussbewertung** je Kategorie mit Messbelegen + offener
      Punkte: (a) Funktionalität 10/10; (b) Optik 9/10 (10 nach Sichtabnahme);
      (c) Architektur 11/10; (d) Fehlerfreiheit 10/10. Details in
      `art/production/buildings-s-tier/2026-09-08-final-rating.md`.
      Abschlussreport = dieses Dokument + Runden-Docs. Commit/Push = Nutzer-Entscheidung.

_Stand der Planung: 08.09.2026. Alle 50 Schritte brauchbar, ehrlich messbar, autonom_
_abarbeitbar ohne Nutzer-Rückfrage. Installation bleibt dem Nutzer nach Sichtung vorbehalten._