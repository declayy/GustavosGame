# Champions v1

Diese Reihe bildet den bestehenden Champion-Roster aus `GustavosGame.Nakama/config.ts` ab:
`bastion`, `vega`, `diesel`, `falke`, `wall`, `kolben` und `schnitter`.

Pro Champion werden ein UI-Portrait und eine kanonische Idle-Ganzkörperansicht erzeugt. Die IDs sind aus dem vorhandenen Code übernommen. Das Paket liegt absichtlich außerhalb der aktiven Unity-Resources; `runtimeReady` und `artApproved` bleiben bis zur visuellen und technischen Abnahme `false`.

Erzeugung und Prüfung:

```powershell
python generate_champions.py
python review.py
python -m unittest -v test_review.py
```
