# Units T1–T10

Diese Reihe enthält 30 freigestellte Referenzsprites:

- `Shooter` – Schützen, kompakte Fernkampf-Silhouette
- `Vehicle` – Fahrzeuge, mechanische Dreiviertelansicht
- `Infantry` – Miliz/Tank-Soldaten, bewusst breit, schwer und gepanzert

Alle Tiers nutzen einen festen 1024×1024-RGBA-Rahmen und dieselbe Dreiviertelpräsentation. T1–T10 zeigen eine kumulative visuelle Entwicklung. Die Assets liegen absichtlich außerhalb von `Codebereich/Client/Assets/Resources`, bis Pivot, Laufzeitmaßstab und tatsächliche Loader-IDs im Unity-Test freigegeben sind.

Erzeugung:

```powershell
& 'C:\Users\Gstv\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe' art/production/units-v1/generate_units.py
```

`output/report.json` markiert `runtimeReady` und `artApproved` bis zur Unity-Abnahme als `false`.
