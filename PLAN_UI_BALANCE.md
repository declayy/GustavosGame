# Apocalypse Rising — UI-Neubau & Balancing (4-Step-Plan)

Professionelle Analyse & Zielbild. Steps 1–3 hier dokumentiert; Step 4 (Marsch-Visualisierung) ist implementiert.

---

## Step 1 — Was LEWZ (noch) besser macht

Ehrliche Lückenliste gegen den aktuellen Stand:

**Kern-Systeme**
- **Helden mit echten Skilltrees + Sternenstufen** — bei uns nur kleine Passiv-Boni + 1 Fähigkeit. LEWZ: mehrere Skills je Held, Ausrüstung, Aufstieg über Fragmente.
- **VIP mit vielen Stufen + täglicher VIP-Truhe** — wir haben Stufen 0–10, aber keine VIP-Shop/Truhen-Ökonomie.
- **Allianz-Tiefe** — Geschenke aus Mitglieds-Fortschritt, **Bauhilfe** (Timer −), Rally-Angriffe, Territorium/Festungen, Allianz-Wissenschaft, Allianz-Shop. Wir: nur Beitritt/Mitglieder.
- **Event-Kalender** — täglich/wöchentlich rotierende Events mit Punktewertung, Ranglisten, Meilenstein-Belohnungen. Wir: nur Bazaar + Tagesbonus.
- **Forschung als breiter Baum** — Wirtschaft/Militär/Verteidigung mit vielen Ästen & Voraussetzungen. Wir: 4 Techs.
- **Truppen-Promotion (Tiers T1–T10)** + Truppen-Konter (Stein-Schere-Papier). Wir: 3 Tiers, kein Konter.

**Meta & Retention**
- **Quest-/Wachstums-Missionen** (geführtes Onboarding mit Belohnungen), **Achievements**, **Daily-Quest-Board**.
- **Schild/Frieden** (Schutz nach Angriff), **Scouten** vor Angriff.
- **Server-vs-Server / Königreich**, **Chat**, **Ranglisten**.
- **Ressourcenfelder sammeln** (Truppen abstellen), **Monster-Hunt mit Energie**.
- **City-/Skin-Kosmetik**, **Sound/Musik**, **Push-Benachrichtigungen**.

**Was wir bewusst WEGLASSEN** (die „übertriebenen" Sachen): kein Echtgeld/Pay-to-Win, keine Lootboxen mit Geld, keine aggressiven Timer-Fallen, kein Gacha-Zwang. Alles über **Event-Tokens** verdienbar.

---

## Step 2 — Neues UI-System (Zielbild)

**Technik:** Unity **UI Toolkit** (retained-mode, USS/UXML = Unitys XAML/CSS) — direkt an eurem WPF-Design-System orientiert. IMGUI wird vollständig ersetzt.

**Design-Tokens (aus GustavosClothes):** BgDeep #0A0A0F → BgCard #1A1A26, Primary #7C3AED, Secondary #06B6D4, Accent #A78BFA, Text #F1F0FF/#9B99C4, Status Success/Error/Warning, Radius 6–12, SemiBold/Bold 14–20, Brand-Gradient Violett→Cyan.

**Komponenten-Bibliothek** (einmal gebaut, überall genutzt):
- **Pill** (Rohstoff/Stat: Punkt + fetter Wert + Label) — im HUD ✅.
- **NavButton** (Karte + farbiger Punkt + Hover→Primary) — Bottom-Nav ✅.
- **Card / Modal** (Panel mit Titelzeile, Content, Footer-Buttons), **Sheet** (von unten).
- **PrimaryButton / GhostButton / IconButton** mit Hover/Active/Disabled.
- **Chip / Tag**, **ProgressBar** (Bau/Ausbildung/Forschung/Marsch), **Badge** (Level/VIP), **Tab-Leiste**, **Toast** (Kampfbericht/Freischaltung), **ListRow**.

**Screen-für-Screen-Redesign:**
- **HUD oben:** Rohstoff-Pills + VIP/Speedup/Macht rechts (✅), Status als Toast statt Textzeile.
- **Gebäude-Modal:** großer Titel + Level-Badge, Kosten als Chips, ProgressBar + „Fertigstellen"-Button, Aktionen (Ausbauen/Verschieben/Info) als Button-Reihe.
- **Helden-Screen:** Grid aus Helden-**Cards** (Portrait-Platzhalter, Klassen-Chips, Passiv, Fähigkeit-Button mit Cooldown-Ring).
- **Weltkarte-HUD:** Ziel-Card unten (Gegnerwerte, „Armee entsenden"), Marsch-Status oben.
- **Bazaar/Allianz/Kampf/Forschung:** einheitliche Card-Listen mit Chips & Progress.

**Interaktion:** durchgehende Hover-/Press-States, sanfte Transitions (USS `transition`), Toasts für Feedback, konsistente Abstände (8-pt-Grid). **Mobile-first:** `ScaleWithScreenSize`, große Touch-Ziele (min. 48px), Bottom-Sheets statt Ecken-Panels.

---

## Step 3 — Balancing-Reflexion (langer, sauber verzahnter Grind)

**Philosophie:** bewusst **langwierig** wie LEWZ — Fortschritt über Wochen/Monate, aber immer mit sichtbarem nächsten Schritt. Entscheidend ist die **Verzahnung** dreier Kurven, damit nie „zu schnell" oder „tote Wand".

**Aktuelle Kurven (server, config.ts):**
- Kosten `C(L)=Basis·1.28^(L−1)·(1+0.02·L²)`
- Zeit `T(L)=Basis·1.35^(L−1)`
- Produktion `P(L)=Basis·1.18^(L−1)`

**Ist-Analyse (HQ, Basis 60 s):** Einzel-Bauzeiten 10→14 min, 20→5 h, 25→22 h, 30→4 d. **Kumuliert Lv1–30 ≈ 16 Tage reine Bauzeit** pro Gebäude-Linie. Bei ~11 Gebäuden + Forschung + Truppen ergibt das einen **Mehrmonats-Grind** — genau gewünscht.

**Verzahnung (warum es „passt"):**
- Kosten (×1.28^L·quadratisch) wachsen **schneller** als Produktion (×1.18^L) → man muss zunehmend **sammeln/plündern**, statt nur zu warten → natürliche Verlangsamung ohne harte Wand.
- Zeit (×1.35^L) ist die steilste Kurve → späte Level sind **Zeit-Sinks** (Prestige), früh **schnell** (Onboarding).
- **HQ als Gate**: alle Gebäude ≤ HQ-Level → verhindert Skippen, hält die Kurven synchron.

**Vorgeschlagene Feintuning-Leitplanken:**
- Frühe Level (1–8) **schnell** halten (Sekunden–Minuten) fürs Tutorial-Gefühl.
- Mid (9–18) im **Minuten–Stunden**-Bereich (aktive Session-Loops).
- Late (19–30) **Stunden–Tage** (Speedups/VIP/Allianz-Hilfe werden relevant → Fair-to-Play-Ökonomie greift).
- **Speedup-Ökonomie** als Ventil: Free-Skip (VIP-skaliert) + Zombie-Kill-Speedups halten den Grind **erträglich ohne Echtgeld**.

**Forschung (Ausbau nach LEWZ-Vorbild):** aus 4 Techs → **3 Bäume** (Wirtschaft/Militär/Verteidigung) mit je 6–8 Techs, Voraussetzungen (Tech B braucht Tech A Lv5), Kurve wie Bau. Effekte klein pro Stufe (2–5 %), aber viele Stufen → langer sinnvoller Grind.

**Helden (Ausbau):** Boni bleiben **klein** (dein Wunsch), aber Tiefe über **Sternenstufen** (Fragmente aus Events/Kills) und **2–3 Skills je Held** statt 1. Fähigkeiten moderat, 10-min-Buff, 1 h Cooldown (steht bereits).

**VIP-Pacing:** Punkte aus Daily (50 + Streak) + Zombie-Kills (Level·10). Schwellen 100→100k über 10 Stufen → VIP 10 ist **Monatsziel**. Boni klein & permanent (Prod/Truppen/Free-Skip).

---

## Step 4 — Marsch-Visualisierung ✅ (implementiert)

Beim Angriff wird auf der **Weltkarte** eine **Linie** von der eigenen Basis (Kartenzentrum) zum Ziel-Nest gezeichnet, und **Einheiten laufen** entlang — **zeitsynchron** zum Server-Timer (Anmarsch hin, nach dem Kampf zurück). Ankunft der Einheiten = Ende der Anmarschzeit.

## Umsetzungs-Reihenfolge (empfohlen)
1. UI-Toolkit-Komponentenbibliothek fertig (Cards/Modals/Chips/Progress/Toasts) → alle Panels portieren, IMGUI raus.
2. Forschungs-Bäume + Helden-Sternenstufen (Balancing-Tiefe).
3. Allianz-Tiefe (Geschenke/Bauhilfe) + Event-Kalender.
4. Truppen-Konter + Tiers T4–T7. 5. Modelle/Assets verschönern (kohärentes Stylized-Pack).
