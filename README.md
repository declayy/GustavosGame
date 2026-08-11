# GustavosGame

Free-to-play **Zombie-Endzeit 4X-Strategie-MMO** fürs Handy (Android/iOS) mit Server-autoritativem Backend.
Genre-Referenz: *Last Empire War Z* — **keine Kopie**, eigenes Spiel, eigenes Balancing.

## Monetarisierung: 100% ohne Echtgeld

**Es gibt keinen Echtgeld-Shop.** Alles, was in vergleichbaren Spielen Geld kostet
(Beschleuniger, Rohstoffpakete, Truhen, Helden, VIP, Schilde, Gold), verdient man hier über
**Event-Tokens** und tauscht es im **Event-Basar** ein. Das Event-System rotiert **täglich im
Wochenzyklus** — jeder Wochentag hat ein Thema, das eine Aktivität mit doppelten Tokens belohnt:

| Tag | Thema | Bonus |
|-----|-------|-------|
| Mo | Bauwut | Gebäude-Ausbau ×2 Tokens |
| Di | Rüstungstag | Truppen-Training ×2 |
| Mi | Denkfabrik | Forschung ×2 |
| Do | Jagdtag | Zombie-Horden ×2 |
| Fr | Sammeltag | **alle** Aktivitäten +50% |
| Sa | Kriegstag | PvP-Siege ×2 |
| So | Heldentag | Helden-Aktionen ×2 |

Dazu: **Event-Basar** (6 rotierende Angebote + Grundversorgung + 1 wöchentlicher Premium-Slot,
alles deterministisch aus dem Datum abgeleitet), **Daily-Login** (7-Tage-Zyklus), **Tages- &
Hauptquests**, **Wochenziel**. Die Rotation braucht keinen Scheduler und ist voll testbar.

## Architektur

| Teil | Tech | Status |
|------|------|--------|
| **Backend** (`Codebereich/GustavosGame.Server`) | .NET 10, ASP.NET Core Minimal API, SQLite | ✅ v0.2.0 – alle Kernsysteme laufen & getestet |
| **Shared** (`Codebereich/GustavosGame.Shared`) | .NET 10 Library (Modelle, DTOs, Balance, Event-Config) | ✅ |
| **Client** (`Codebereich/Client`) | Unity (C#) — Mobile | ⏳ nächster großer Schritt (braucht Unity-Editor) |

Der Server ist **autoritativ**: Rohstoffe, Bau-/Trainings-/Heil-/Forschungs-Timer und Boni werden
serverseitig aus Zeitstempeln hochgerechnet (`GameService.Accrue`). Die `Shared`-Library ist
engine-unabhängig, damit der Unity-Client denselben C#-Source für Modelle, Balance und Boni-Mathe
nutzt (keine Doppelpflege, kein Client-Cheating).

## Spielsysteme (v0.2.0)

- **Wirtschaft:** 5 Rohstoffe, 11 Gebäude (HQ gated alle), Produktion mit Lagerkapazität
- **Militär:** 3 Truppen (Stein-Schere-Papier), Kaserne-Kapazität, Verwundete + **Lazarett-Heilung**
- **Forschung:** 14 Techs in 3 Zweigen (Wirtschaft/Militär/Verteidigung), Labor-gated
- **Helden:** 4 Helden mit passiven Boni, Rekrutierung über Splitter (Events)
- **VIP:** 15 Stufen, Punkte nur über Login/Events — nie kaufbar
- **Items & Inventar:** Beschleuniger, Rohstoffpakete, Boosts, Schilde, Truhen (mit Zufallsloot)
- **Buffs:** zeitlich begrenzte Produktions-/Trainings-/Marsch-/Kampf-Boosts
- **PvE:** Angriff auf Zombie-Horden (skalierend), Verluste teils nur verwundet
- **PvP:** Angriff auf andere Spieler, Plünderung (Lager schützt), **Schutzschilde**
- **Allianzen:** gründen/beitreten/verlassen, Ränge, Allianz-Hilfe (Timer-Verkürzung), Ranking
- **Chat:** Welt- und Allianz-Kanal
- **Karte:** Basis-Koordinaten (Grundlage für PvP-Nachbarschaft)
- **Ranglisten:** Machtpunkte-Leaderboard mit Allianz-Tag

Balancing liegt zentral in `GustavosGame.Shared/GameConfig.cs`, `Catalogs.cs` und `EventConfig.cs`.

## Server starten

```bash
cd Codebereich
dotnet build GustavosGame.slnx
cd GustavosGame.Server
dotnet run                 # http://localhost:5000
# optional: GAME_DB=pfad.db  ASPNETCORE_URLS=http://localhost:5099
```

## API-Überblick

Auth via Header `Authorization: Bearer <token>`.

| Bereich | Endpunkte |
|---------|-----------|
| Auth | `POST /register`, `POST /login` |
| Basis | `GET /state`, `POST /upgrade`, `POST /train`, `POST /heal`, `POST /research`, `POST /speedup` |
| Items/Helden | `POST /useitem`, `POST /hero` |
| Kampf | `POST /attack` (PvE), `POST /pvp` |
| Events (F2P) | `POST /dailylogin`, `GET /basar`, `POST /basar/buy`, `GET /quests`, `POST /quests/claim`, `POST /quests/weekly` |
| Allianz | `GET /alliance`, `GET /alliance/list`, `POST /alliance/{create,join,leave,help}` |
| Chat | `GET /chat?channel=world\|alliance`, `POST /chat/send` |
| Rang | `GET /leaderboard` |

## Roadmap

1. **Unity-Client** — Basis-Ansicht, Timer-UI, Event-Basar-Screen, Store-Builds (Android/iOS)
2. **Karte/Weltkarte** ausbauen — Rohstofffelder, Monster-Kacheln, Marschzeiten sichtbar
3. **Allianz-Tiefe** — gemeinsame Forschung, Allianz-Events, Rallies (koordinierte Angriffe)
4. **Echtzeit** — WebSocket-Push für Chat & Angriffs-Alarme
5. **Härtung** — pro-Spieler-Locks statt globalem Lock, Rate-Limiting, HTTPS/Deploy, Anti-Cheat-Feintuning
6. **Live-Ops** — saisonale Event-Themen & Basar-Inhalte erweitern
