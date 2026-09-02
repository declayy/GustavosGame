# Buildings v5 – Familienpass

Dieser isolierte Pass überarbeitet die sechs Reihen mit der schwächsten
Lesbarkeit im Kontaktbild: Farm, Sawmill, Warehouse, SteelMill, Refinery und
Hospital. Er erzeugt T5–T10 als native Blender-Geometrie im unveränderten
Iso-Kameramodell. Die 36 Kandidaten werden nicht automatisch installiert.

## Familien-Landmarken

- **Farm:** Gewächshaus-Service-Rückgrat, Bewässerungsverteiler und Wasserturm
- **Sawmill:** sichtbares Sägeblatt, Nabe und Zuführtisch
- **Warehouse:** Laderampe, Dock-Leuchten und T10-Signal-Mast
- **SteelMill:** Gießkontrollbucht, Hitze-Schlitze, Schmelzschiene und Abgas-Krone
- **Refinery:** zwei Lagertanks, Transferleitung, Druckleuchten und Fackelmast
- **Hospital:** Notfall-Überdachung, Bucht-Leuchten und T9/T10-Helipad

Jede Ergänzung bleibt innerhalb des vorhandenen Footprints. Der Blender-Lauf
bricht bei einer Überschreitung automatisch ab; Alpha, 1024²-Auflösung,
Weltmaßstab und Ground-Pivot bleiben unverändert.

## Freigabestatus

`report.json` bestätigt 36 vollständige Kandidaten. `runtimeInstalled` und
`runtimeVerified` bleiben `false`, da der Gesamtaudit weiterhin kein S-Rating
für die Reihe meldet und der Unity-Laufzeittest noch fehlt.

Reproduktion:

```powershell
F:\GitHub\GustavosCompanion\.tools\blender\blender-4.5.10-windows-x64\blender.exe --background --factory-startup --python-exit-code 1 --python art/production/buildings-v5/upgrade_and_render.py -- --tiers 5 6 7 8 9 10 --only Farm Sawmill Warehouse SteelMill Refinery Hospital --samples 12
```
