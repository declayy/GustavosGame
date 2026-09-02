# Buildings v4 – Wall-Geometriepass

Dieser Durchlauf ist ein isolierter Kandidat für die vier schwächsten
Gebäudefamilien: `Wall_straight`, `Wall_corner`, `Wall_gate` und `Wall_tower`,
jeweils T5–T10. Die Originale unter
`Codebereich/Client/Assets/Resources/Apocalypse/Buildings` wurden nicht
überschrieben.

## Was geändert wurde

- echte native Geometrie im bestehenden festen Iso-Kameramodell
- lesbare Merlons und Bastionskappen statt einer glatten Box
- eingelassene Panzerplatten, Befestigungsdetails und Dienstleuchten
- T8–T10 mit Signal-Kabeln, Antennen und zusätzlichen Kronenelementen
- identischer Weltmaßstab, 1024² RGBA, Ground-Pivot und Alpha-Vertrag

## Status

`report.json` bestätigt 24 vollständige Kandidaten. `runtimeInstalled` bleibt
bewusst `false`: Der Gesamt-Audit misst weiterhin 0 S-Assets, und es gibt noch
keinen Unity-Laufzeitscreenshot. Erst nach Sichtprüfung in Unity und einem
erneuten Gesamt-Audit darf dieser Pass in den aktiven Ressourcenpfad.

Die portable Blender-Quelle ist reproduzierbar über:

```powershell
F:\GitHub\GustavosCompanion\.tools\blender\blender-4.5.10-windows-x64\blender.exe --background --factory-startup --python-exit-code 1 --python art/production/buildings-v4/upgrade_and_render.py -- --tiers 5 6 7 8 9 10 --only Wall_straight Wall_corner Wall_gate Wall_tower --samples 24
```
