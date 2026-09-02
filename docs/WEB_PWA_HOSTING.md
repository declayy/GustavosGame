# Web/PWA-Hosting für Apocalypse Rising

## Empfehlung für den Start

Für den aktuellen Projektstand ist ein kleiner x86-VPS bei **Hetzner Cloud**
die passendste erste Produktionsumgebung. Im EU-Rechenzentrum genügt für eine
geschlossene Alpha zunächst ein Shared-Server mit 4 vCPU und 8 GB RAM (z. B.
die aktuell angebotene CX33-Klasse); bei echten Spielern wird nach Messwerten
auf eine dedizierte CPU-Klasse skaliert. Die aktuelle Preistabelle und die
Abrechnung nach Stunden stehen beim Anbieter: <https://www.hetzner.com/cloud/>.

Cloudflare kann kostenlos als DNS und DDoS-/TLS-Vorderseite dienen. Für den
Unity-WebGL-Client sollte die erste Version trotzdem vom VPS kommen: Cloudflare
Pages hat im Free-Plan eine Grenze von 25 MiB pro einzelner Datei, während eine
Unity-WebGL-`*.wasm`- oder Daten-Datei darüber liegen kann. Pages bleibt eine
gute Option für eine separate Landingpage; die Limits sind dokumentiert unter
<https://developers.cloudflare.com/pages/platform/limits/>.

## Zieltopologie

```text
play.<domain>  ── HTTPS ── Caddy ── /srv/gustavosgame/web (Unity WebGL + PWA)
api.<domain>   ── HTTPS/WSS ─ Caddy ─ 127.0.0.1:7350 (Nakama)
                                      └─ PostgreSQL im privaten Docker-Netz
SSH-Tunnel ───────────────────────── 127.0.0.1:7351 (Nakama-Konsole)
```

Die Compose-Vorlage liegt in
`Codebereich/GustavosGame.Nakama/deploy/compose.production.example.yml` und
bindet Nakama bereits nur an Loopback. Die Datei
`Codebereich/GustavosGame.Nakama/deploy/Caddyfile.example` ist der passende
Reverse-Proxy. Öffentliche Firewall-Ports sind nur 80, 443 und SSH; 7350,
7351 und PostgreSQL bleiben geschlossen.

## Was auf dem VPS eingerichtet wird

1. Ubuntu LTS, Docker Engine/Compose Plugin, automatische Sicherheitsupdates,
   Firewall und ein eigener unprivilegierter Operator.
2. Der Produktions-Compose-Stack mit einem persistenten PostgreSQL-Volume.
   Die Werte aus `.env.example` werden als echte Secrets auf dem Server erzeugt
   und niemals in Git eingecheckt.
3. Caddy mit den beiden echten Hostnamen. Caddy holt und erneuert TLS-Zertifikate
   automatisch.
4. Der Unity-WebGL-Build wird lokal/CI gebaut und nur als fertige statische
   Dateien nach `/srv/gustavosgame/web` hochgeladen. Der VPS muss Unity nicht
   installieren.
5. Tägliche PostgreSQL-Dumps plus VPS-Snapshot oder extern verschlüsselte
   Sicherung. Ein Docker-Volume allein ist kein Backup.

## PWA und Login/Lizenz

Unity 6 enthält ein PWA-Webtemplate mit Manifest und Service Worker. Eine
installierbare PWA braucht HTTPS, Manifest-Name, 192-/512-Pixel-Icons,
`start_url` und `display: standalone`; auf iOS gibt es keinen automatischen
Installationsdialog, dort wird „Zum Home-Bildschirm“ verwendet. Quellen:
<https://docs.unity3d.com/cn/6000.0/Manual/web-templates-intro.html> und
<https://web.dev/articles/install-criteria>.

Der aktive Client verwendet Nakama-Device-Authentication und speichert
`apoc_device_id` in `PlayerPrefs`. Ein Browser erhält deshalb zunächst eine
eigene Geräteidentität. Vor einem öffentlichen Web-Start muss ein bewusstes
Account-Linking bzw. Login/Restore-Verfahren ergänzt werden; sonst kann ein
Spieler nicht automatisch sein Android-/Desktopkonto im Browser öffnen.
Die Lizenzprüfung bleibt serverseitig. Es werden keine Desktop-Geräte- oder
Lizenzdateien kopiert und kein Login-Fallback deaktiviert.

Die Nakama-Verbindungsressource muss für die Veröffentlichung auf
`https://api.<domain>:443` und den öffentlichen Nakama-Client-Key zeigen. Der
Admin-Key, Console-Key, Session-Schlüssel und das PostgreSQL-Passwort gehören
ausschließlich in den Server-Secret-Store.

Das aktive Unity-Webtemplate liegt unter
`Codebereich/Client/Assets/WebGLTemplates/ApocalypsePWA`. Die Projektsettings
verwenden es bereits automatisch und aktivieren gehashte WebGL-Dateinamen. Nach
dem Unity-WebGL-Build müssen `index.html`, `manifest.webmanifest`,
`service-worker.js`, `TemplateData/` und `Build/` gemeinsam nach
`/srv/gustavosgame/web` übertragen werden. `StreamingAssets/` wird ebenfalls
mit übertragen, falls der Build diesen Ordner erzeugt.

## Kosten- und Skalierungsentscheidung

Für die erste Phase reicht ein VPS plus Domain. Erst bei messbarer Last werden
CDN/R2 für große WebGL-Dateien, ein separater Datenbankserver, Monitoring und
ein zweiter Nakama-Knoten ergänzt. So bleibt dieselbe Web-Adresse später für
PWA, native Unity-Builds und die Store-Version erhalten.
