# Analyse-Runde 5 von 5 — finale Gesamtanalyse mit Re-Verify

Datum: 23.09.2026. Re-Verify aller rückgestellten Funde aus Runden 1–4.

## Rückstand-Status

| Fund | Stand |
|---|---|
| F1 VehicleDepot-Schwäche (0.0101) | Bestätigt, kein Re-Render (aktive GUIDs). Künftige Überarbeitung vorgemerkt. |
| F3 Warehouse (0.0235) / SteelMill (0.0218) unter 0.025-Ziel | Bestätigt, beide über Baseline. Akzeptiert, kein Re-Render. |
| F7 Sawmill-Marge (0.0191, +0.0002) | Bestätigt. Hängesäge trägt; kein dritter Render. Akzeptiert. |
| F12 Montagefugen 0.03–0.05 | Akzeptiert per Design (kein Z-Fighting). In-Game-Kontrolle nach Installation. |
| Sichtabnahme 13 Kandidaten | OFFEN = Nutzerpflicht (Guardrail, keine Installation erfolgt). |
| Unity-Importcheck 13 Kandidaten | OFFEN (Tier-Zuordnung, Bodenkontakt, Sortierung). |

## Vollständigkeit je Familie (17/17)

Jede Familie hat: brief.md, tier-spec, native-spec, 2 Tests (grün), Anker (ausser HQ,
Vorgänger-Konvention), native/ mit manifest.json (10 Tiers, sha256), verification.json,
contact-sheet, review.md, runtime-candidate (10 PNGs + manifest + README).
Audit-Skript: `scripts/step46_audit.py` (17/17 vollständig, 1 akzeptierte Abweichung).

## Fehlerfreiheits-Audit (Schritt 49)

- `python -m unittest discover` je `source/`-Ordner: 17/17 OK (34 Tests).
- `family_qa.py` über alle nativen Revisionen: lower-than-HQ überall (HQ = Referenz),
  Alpha-Extrema neue Familien überall ok, min-RMS alle über Baseline (installierte
  Alt-Familien teils darunter - dokumentiert, kein Blocker).
- Keine verwaisten Dateien in neuen `revisions/r001/`: native (10 PNGs + manifest + blend),
  anchors (2 PNGs + report + blend), runtime-candidate (10 PNGs + manifest + README),
  verification.json, review, contact-sheet. Alte/unbenutzte Dateien: keine neuen.
- Uncommitted/untracked Arbeitsstand (git): 13 neue Familien-Ordner + Plan-Doc +
  Wall-Integration + Runden-Docs. Runtime-Resources unangetastet (alle `.meta`-GUIDs
  unverändert, keine PNG-Installation erfolgt).

## Offene Punkte (ehrlich): 2
1. Visuelle Sichtabnahme aller 13 Kandidaten = Nutzerpflicht.
2. Unity-Importcheck (inkl. Fugen-/Durchfahrt-Screenshots) nach Freigabe + Installation.
