# Apocalypse Rising — MVP-Definition & Stil-Guide

> Die letzten zwei Bausteine des Plans: **ein scharfes erstes Ziel (MVP)** und ein **einheitlicher Look**.

---

# TEIL 1 — MVP (Vertical Slice): das erste Ziel

**Vision (ein Satz):** *Der Spieler loggt ein, sieht seine schöne 3D-Endzeit-Basis, baut & rüstet Gebäude aus,
produziert Rohstoffe, bildet Truppen aus und schlägt eine Zombiewelle — alles flüssig und hochwertig.*

Das ist **noch nicht das ganze Spiel** — es ist der kleinste **spielbare, schöne, komplette Kern-Loop**,
an dem wir Spaß & Optik beweisen. Danach verbreitern wir zu „In-Base 100 %".

## Im MVP drin
- **Login:** Device-Login über Nakama (kein Passwort-Frust).
- **3D-Basis:** hübsche Iso-3D-Ansicht, Umgebung, Gebäude kachel-exakt platziert, flüssiges Pan/Zoom.
- **Gebäude (Kern):** HQ (4×4), Kaserne, Lazarett, Lager, Labor, + Ressourcen (Farm/Sägewerk/Stahlwerk/Raffinerie, 2×2).
- **Antippen → Gebäude-Panel:** Ausbauen (Kosten + Timer), Ressourcengebäude „weiteres bauen" (HQ-Limit).
- **Produktion:** Rohstoffe laufen über Zeit hoch (auch offline), sichtbar in der Rohstoffleiste.
- **Truppen:** in der Kaserne ausbilden (Timer).
- **Kampf (PvE):** Zombiewelle angreifen → befriedigendes Ergebnis (Sieg/Verluste/Beute).
- **Progression:** HQ ausbauen schaltet höhere Level & mehr Ressourcengebäude frei.
- **HUD:** Rohstoffleiste, Spieler/Macht, Gebäude-Panel — sauber (uGUI).
- **Politik & Feedback:** Bau-Timer über Gebäuden, Auswahl-Ring, Toasts, weiche Übergänge, 3D-Licht/Schatten.

## NICHT im MVP (kommt danach, In-Base 100 %)
Forschungs-Tiefe, Helden, VIP, Items/Truhen, Events/Basar, Quests, PvP, Allianzen, Chat, Türme/Radar, Tag/Nacht,
volle Lokalisierung (Struktur ja, Übersetzungen später).

## Definition of Done (Abnahme MVP)
- [ ] Einloggen funktioniert (Nakama).
- [ ] Basis lädt echte Spieler-Daten, sieht **hochwertig** aus (3D, Licht).
- [ ] Bauen/Ausbauen/Weiteres-bauen funktioniert mit Timern.
- [ ] Rohstoffe produzieren & werden angezeigt (inkl. Offline-Hochrechnung).
- [ ] Truppen ausbilden funktioniert.
- [ ] Zombiewelle-Kampf funktioniert mit klarem Feedback.
- [ ] Alles flüssig (Pan/Zoom), keine Platzhalter-Hässlichkeiten, kein sichtbarer Fehler.
- [ ] Vom Nutzer per Test/Screenshot abgenommen.

## Danach → „In-Base 100 %"
Auf dem MVP aufbauend: Forschung, Helden, VIP, Items, Events/Basar, Quests, Türme, Tag/Nacht, Lokalisierung,
Politur → dann erst Außen-Ansicht → dann Events-Ausbau.

---

# TEIL 2 — Visueller Stil-Guide (verbindlich)

**Leitbild:** *Stylisiertes Low-Poly-3D mit moderner Beleuchtung* — sauber, lesbar, mobil-freundlich, aber durch
Licht/Schatten/Atmosphäre **premium** wirkend. Endzeit-Überlebenden-Basis: verwitterter Beton, Rost, zurückkehrendes
Grün, improvisierte Bauten — **nicht** zu düster, immer gut lesbar (LEWZ-Lesbarkeit + moderner Look).

## Kamera & Perspektive
- Orthografisch, **Iso-Winkel 2:1** (Rotation **X 30°, Y 45°**) — passt exakt zum 2:1-Kachelraster.
- Zoom über Ortho-Size; sanftes Pan (Cinemachine). Optional leichte Höhen-Staffelung der Basis-Terrasse.

## Palette (Rollen-Farben, fest)
| Rolle | Farbe |
|-------|-------|
| Boden/Erde | `#4a4a32` · zurückkehrendes Grün `#5a6b3a` |
| Verwitterter Beton | `#8a8a80` |
| Kern / HQ (Gold-Tan) | `#c9a45a` |
| Ressourcen (erdig) | Farm-Grün `#6f9a4a` · Holz-Braun `#8a6a44` · Stahl-Grau `#9aa4ad` · Öl-Oliv/Rost `#7a6a4a` |
| Militär | Warnrot `#a83b2e` · Oliv `#55613a` |
| Tech (Labor) | Blau-Violett `#5a5a9a` |
| Support | Lazarett Weiß+Rot · Lager Blaugrau `#4a6f8f` · Botschaft Türkis `#3a8f8a` |
| Premium (Gold) | `#e0bc5a` |
| UI dunkel (Panels) | `#1a1d1a` ~92 % |
| Text | `#e4e4d8` |

→ **Gebäude sind farb-kodiert nach Funktion** — der Spieler erkennt sie sofort an der Farbe.

## Beleuchtung & Stimmung (URP)
- Warmes gerichtetes Sonnenlicht + weiche Schatten. Leichter Dunst/Staub für Endzeit-Atmosphäre.
- Dezenter **Bloom** auf Fenstern/Lichtern → premium. (Tag/Nacht-Zyklus: nach MVP.)

## Gebäude-Regeln
- Alle im **gleichen Iso-Winkel & Licht**, auf **1 Zelle = 1×1 Einheit** normiert, exakt auf Footprint skaliert.
- **Klare Silhouette** + kleines Erkennungsmerkmal je Typ (Kreuz=Lazarett, Schornstein=Stahl, Schüssel=Labor, Fahne=HQ …).
- **Level-Progression sichtbar:** höhere Level = mehr Stockwerke/Details/Anbauten + kleines Level-Badge.

## UI-Stil
- Halbtransparente dunkle Panels mit Metall-/Rost-Kante, **Gold-Akzente**, klare Icons (Kenney UI Pack).
- Runde, taktile Buttons; gut lesbare Typo; konsistente Icon-Sprache für Rohstoffe/Aktionen.

## FX & Animation
- Auswahl-Ring (leuchtend), Bau-fertig-Puff, Rohstoff-Sammel-Popup, Rauch aus aktiven Gebäuden,
  kleine Idle-Animationen (Fahnen wehen, Rauch). Weiche Tweens (DOTween).

## Umgebung
- Basis-Terrasse **verschmilzt** an den Rändern in Ruinen/Ödland; ferne Trümmer-Skyline (leichter Parallax);
  Straßen/Schutt rundherum. Keine hart schwebende Platte.

## Asset-Quellen & Konsistenzregeln (alles CC0)
- **Start:** Kenney CC0-3D-Kits (City/Buildings/Towers) — einheitlich, gratis, sofort.
- **Später/einzigartig:** Meshy (CC0-3D) + Blender-Feinschliff für Landmarken (z. B. HQ).
- **Regeln:** ein Iso-Winkel, eine Lichtsetzung, eine Palette, Grid-normierte Maße — alles muss nebeneinander passen.

---

**Damit ist der Plan vollständig:** Layout, Design, Gebäude, Level, Ressourcen, UI, Tech-Architektur (3D + Nakama),
Workflow, MVP-Ziel und Stil-Guide. **Bereit zum Bauen.**
