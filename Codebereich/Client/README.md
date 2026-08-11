# Apocalypse Rising – Unity-Client

Mobile-Client (Android/iOS) für **Apocalypse Rising**. Aktueller Stand: vollständige
**In-Base-Ansicht** im Last-Empire-War-Z-Stil (radiales Layout ums HQ, isometrische
Sprites, komplettes HUD). Rendert per IMGUI (kein EventSystem/Input-System nötig →
Antippen funktioniert überall). Echte uGUI/2D-Grafik folgt später; Open-World-Ansicht ist
der nächste große Schritt.

## Was drin ist

- **Isometrische Basis** – 11 Gebäude als Sprites, radial ums HQ, antippbar
- **Gebäude-Panel** – Ausbauen / Beschleunigen; Kaserne→Truppen, Lazarett→Heilen,
  Labor→Forschung, Botschaft→Allianz
- **HUD** – Rohstoffleiste, Spieler/Macht/VIP, Event-Banner, untere Leiste (WELT/Refresh/Horde)
- **Panels** – Event, Event-Basar, Forschung, Helden, Inventar, Quests, Allianz
- Alles läuft server-autoritativ gegen das .NET-Backend.

## Dateien (das kommt in Unity)

```
Assets/
  Scripts/Net/Dtos.cs          # Client-Datenmodelle (spiegeln Server-JSON)
  Scripts/Net/GameApi.cs       # HTTP-Client (UnityWebRequest + Newtonsoft)
  Scripts/UI/GameClient.cs     # In-Base-Ansicht + HUD + alle Panels
  Resources/Sprites/*.png      # 11 Gebäude-Sprites + Bodenkachel
```

## Frisch in Unity einrichten (~5 Min)

1. **Projekt öffnen** (Unity 6): den `Client`-Ordner via Unity Hub „Add project from disk"
   öffnen – oder den kompletten `Assets`-Ordner in dein Projekt kopieren.
2. **Newtonsoft installieren** (einmalig): Window → Package Manager → „+" →
   *Add package by name…* → `com.unity.nuget.newtonsoft-json` → Add.
3. **Backend starten** (separates Terminal):
   ```
   cd D:\GHub\GustavosGame\Codebereich\GustavosGame.Server
   dotnet run
   ```
   (Für Handy: `ASPNETCORE_URLS=http://0.0.0.0:5099 dotnet run`)
4. **Szene:** leeres GameObject (GameObject → Create Empty) → Script `GameClient`
   anhängen (Add Component → „GameClient") → im Inspector `Server Url` setzen
   (Editor: `http://localhost:5099`).
5. **Game-Tab** möglichst auf **Hochformat** stellen (Auflösungs-Dropdown → „+" →
   Fixed 1080×1920). Dann **▶ Play** → **Basis gründen** bzw. **Einloggen**.

## Handy (Android, von Windows)

- Backend mit `ASPNETCORE_URLS=http://0.0.0.0:5099` starten, Firewall-Port 5099 frei.
- `Server Url` = **LAN-IP deines PCs** (z.B. `http://192.168.x.x:5099`), nicht localhost.
- Edit → Project Settings → Player → *Allow downloads over HTTP* = „Always allowed".
- File → Build Settings → Android → Switch Platform → Build (.apk) / Build App Bundle (.aab).
- iOS braucht einen Mac mit Xcode.

## Nächste Schritte

1. In-Base optisch verfeinern (Sprite-Stil, Bau-Timer-Balken, Türme/Radar ab HQ7).
2. **Staaten-Karte** (scrollbares Raster, Basen/Rohstofffelder/Zombie-Kacheln, Märsche).
3. **Welt-Karte** (States).
4. Umstieg IMGUI → echtes uGUI/2D, Token speichern (PlayerPrefs), WebSocket-Echtzeit.
