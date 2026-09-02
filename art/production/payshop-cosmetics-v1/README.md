# Payshop-Kosmetik v1

24 visuelle Referenzkarten aus sechs Kategorien (`elite`, `mythic`, `neon`, `industrial`, `seasonal`, `event`) für Building, Unit, Base und Champion. Jede Karte besitzt eine stabile `contentId` und ist im Manifest als `gameplayNeutral` markiert.

Dieses Paket enthält bewusst keine Preis-, Währungs-, Freischaltungs- oder Statdaten. `runtimeReady` und `artApproved` bleiben bis zur separaten Freigabe `false`.

```powershell
python generate_cosmetics.py
python review.py
python -m unittest -v test_review.py
```
