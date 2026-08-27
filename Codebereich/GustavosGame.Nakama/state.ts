// ── Spieler-Zustand + Zeit-Hochrechnung (portiert aus .NET PlayerState/GameService) ──

interface Building {
    type: string;
    level: number;
    finishUnix: number;   // 0 = fertig, sonst UTC-Sekunden der Fertigstellung
    i: number;
    j: number;
    helps?: number;       // erhaltene Allianz-Hilfen auf diesen Bau
}

interface Training {
    type: string;
    count: number;
    finishUnix: number;
}

interface PlayerState {
    revision?: number;
    resources: ResBundle;
    lastTickUnix: number;
    buildings: Building[];
    troops: { [type: string]: number };
    wounded: { [type: string]: number };
    training: Training | null;
    tokens: number;   // Event-Tokens (Bazaar-Währung)
    research: { [id: string]: number };
    researching: { id: string; finishUnix: number } | null;
    lastDailyDay: number;   // UTC-Tagesnummer der letzten Tagesbonus-Abholung
    dailyStreak: number;
    expedition: Expedition | null;   // laufender Marsch (Kampf auf der Weltkarte)
    lastBattle: any | null;          // letzter Kampfbericht (für die Rückkehr-Anzeige)
    vipPoints: number;               // VIP-Fortschritt (aus Events + Zombie-Kills)
    speedupMinutes: number;          // GENERAL-Speedups (für jede Aufgabe), in Minuten
    speedupBuild: number;            // nur Bau
    speedupResearch: number;         // nur Forschung
    speedupTrain: number;            // nur Ausbildung
    speedupHeal: number;             // nur Heilung (Lazarett)
    heroes: { [id: string]: any };   // { owned, buffUntil, cooldownUntil } je Held
    energy: number;                  // Angriffs-Energie (float, regeneriert über Zeit)
    zombieKills: number;             // besiegte Nester (für Quests)
    questsClaimed: string[];         // abgeholte Quest-IDs
    bazaarBought: { [id: string]: number };   // heutige Bazaar-Käufe je Angebot
    bazaarDay: number;               // UTC-Tag, für den bazaarBought gilt
    daily: { day: number; kills: number; gathers: number; trains: number; claimed: string[] };   // tägliche Missionen
    inAlliance: boolean;             // Mitglied einer Allianz? (aktualisiert in rpcGetState) → Community-Bonus
    allianceLevel: number;           // Allianz-Forschungslevel (aus rpcGetState) → Produktionsbonus für alle
    name: string;                    // wählbarer Anzeigename (Rangliste/Allianz); "" = Auto-Username
    event: EventProgress;            // Fokus-Event (3h) + Tages-Challenge (Speedups aktiv verdienen)
    items: { [id: string]: number }; // Inventar: einsetzbare Gegenstände (Kisten, Speedup-Packs)
    shieldUntil: number;             // Frieden-Schild bis (UTC-Sek.); Anfängerschutz + Token-Schilde
    reinforcements: { [fromUserId: string]: { name: string; troops: { [type: string]: number } } };   // von Verbündeten stationierte Verteidiger
    traps: number;                   // gestellte Fallen (Verteidigungsschicht, einmalig)
    createdUnix: number;             // Kontoerstellung (für Neuling-Boost)
    lastVipChestDay: number;         // UTC-Tag der letzten VIP-Tagestruhe
    reports: any[];                  // Berichte-Historie (Kämpfe/Raids/Sammeln/Verteidigung), neueste zuerst
    wallLevel: number;               // Außenmauer-Level (kein Gebäude – der Perimeter der Basis)
    wallFinishUnix: number;          // laufender Mauer-Ausbau (0 = fertig)
    population: number;              // S1: sichtbare Überlebenden-Bevölkerung (wächst zur Betten-Kapazität)
    morale: number;                  // S1: Kolonie-Moral 0–100 (nur Bonus, nie Malus)
    campaign: { chapter: number };   // S2: aktueller Kampagnen-Fortschritt (Anzahl besiegter Kapitel)
    storyQuest: number;              // S3: Index der aktuellen Story-Quest (lineare Kette)
    cityEvent: { id: string; spawnedUnix: number } | null;   // S4: aktuelles Stadt-Event
    lastCityEventUnix: number;       // S4: Zeitpunkt des letzten aufgelösten Events (Kadenz)
    explored: { [spotId: string]: number };   // S5: letzter Durchsuch-Zeitpunkt je Erkundungsort
    incomingRaid: { faction: string; level: number; arriveUnix: number } | null;   // S9: anrollender Fraktions-Raid
    lastRaidUnix: number;            // S9: letzter aufgelöster Raid (Kadenz)
    heroShards: number;              // D2: Helden-Splitter (Skill-Währung, aus Kampagne + Elite-Nestern)
    dialogueFlags: { [id: string]: boolean };   // D3: verbrauchte Einmal-Dialogbelohnungen
    // Persisted sample for the current UTC minute. Expected values detect RPC changes between accruals.
    colonyStep?: { untilUnix: number; target: number; food: number; population: number; morale: number; capacity: number };
}

interface EventProgress {
    slot: number;         // aktueller 3h-Slot (floor(now/EVENT_SLOT_SECONDS))
    points: number;       // Fortschritt im Fokus-Event
    claimed: number[];    // bereits vergebene Fokus-Meilensteine
    daySlot: number;      // aktueller Tag (floor(now/86400))
    dayPoints: number;    // Fortschritt Tages-Challenge
    dayClaimed: number[]; // bereits vergebene Tages-Meilensteine
}

interface Expedition {
    nodeId?: string;       // optional shared-world reservation; legacy expeditions remain valid
    level: number;
    army: { [type: string]: number };
    departUnix: number;
    arriveUnix: number;
    returnUnix: number;
    phase: string;   // "outbound" | "returning"
    report: any | null;
    mode?: string;         // "combat" (Standard) | "gather"
    target?: string;       // "zombie" (Standard) | "base" (NPC-Raid)
    resType?: string;      // bei gather: food/wood/steel/fuel
    gatherAmount?: number;
}

function newPlayer(nowUnix: number): PlayerState {
    // LEWZ-Onboarding: Start mit nur 3 Gebäuden – der Rest wird per HQ-Level freigeschaltet & selbst gebaut.
    const b: Building[] = [
        { type: "Headquarters", level: 1, finishUnix: 0, i: 17, j: 11 },
        { type: "Farm", level: 1, finishUnix: 0, i: 12, j: 12 },
        { type: "Sawmill", level: 1, finishUnix: 0, i: 12, j: 15 },
    ];
    return {
        resources: { food: 1500, wood: 1500, steel: 600, fuel: 300, gold: 100 },
        lastTickUnix: nowUnix, buildings: b,
        troops: { Infantry: 0, Shooter: 0, Vehicle: 0 },
        wounded: { Infantry: 0, Shooter: 0, Vehicle: 0 }, training: null,
        tokens: 25, research: {}, researching: null,
        lastDailyDay: 0, dailyStreak: 0, expedition: null, lastBattle: null,
        vipPoints: 0, speedupMinutes: 0, speedupBuild: 0, speedupResearch: 0, speedupTrain: 0, speedupHeal: 0, heroes: {}, energy: MAX_ENERGY_BASE,
        zombieKills: 0, questsClaimed: [],
        bazaarBought: {}, bazaarDay: 0,
        daily: { day: 0, kills: 0, gathers: 0, trains: 0, claimed: [] },
        inAlliance: false, allianceLevel: 0, name: "",
        event: { slot: -1, points: 0, claimed: [], daySlot: -1, dayPoints: 0, dayClaimed: [] },
        items: {},
        shieldUntil: nowUnix + STARTER_SHIELD_SECONDS,   // 3 Tage Anfängerschutz
        reinforcements: {},
        traps: 0,
        createdUnix: nowUnix,
        lastVipChestDay: 0,
        reports: [],
        wallLevel: 1,
        wallFinishUnix: 0,
        population: 0,
        morale: 50,
        campaign: { chapter: 0 },
        storyQuest: 0,
        cityEvent: null,
        lastCityEventUnix: 0,
        explored: {},
        incomingRaid: null,
        lastRaidUnix: 0,
        heroShards: 0,
        dialogueFlags: {},
    };
}

// Bericht in die Historie schieben (neueste zuerst, gedeckelt).
function pushReport(s: PlayerState, rep: any): void {
    if (!s.reports) s.reports = [];
    s.reports.unshift(rep);
    if (s.reports.length > 15) s.reports.length = 15;
}

// Effektive Kampfkraft einer Armee INKL. aller Boni (Helden/Forschung/VIP).
// Gemeinsame Quelle für Kampf-Auflösung UND Anzeige – so können Vorhersage und Ergebnis nie auseinanderlaufen.
type CombatTarget = "zombie" | "base" | "pvp" | "boss";
function armyForce(s: PlayerState, army: { [t: string]: number }, now: number, target: CombatTarget = "zombie"): { offense: number; health: number } {
    const hb = heroCombatBonus(s, now);
    const zombie = target === "zombie" || target === "boss";
    const heroVsZombie = zombie ? hb.vsZombie : 0;
    let ao = 0, ah = 0;
    for (const tp in army) {
        const d = troopDef(tp); if (!d) continue; const n = army[tp]; const cls = d.cls;   // Held-Boni gelten je Klasse
        ao += d.atk * n * (1 + (hb.atk[cls] || 0) + heroVsZombie);
        ah += (d.hp + 2 * d.def) * n * (1 + (hb.tough[cls] || 0) + heroVsZombie);
    }
    const vip = vipLevel(s.vipPoints);
    const vsZ = zombie ? researchBonus(s, "vs_zombie") : 0;
    ao *= 1 + researchBonus(s, "atk") + vsZ + vipTroopBonus(vip);
    ah *= 1 + researchBonus(s, "def") + vsZ + vipTroopBonus(vip);
    return { offense: ao, health: ah };
}

// Front-line-Verlustverteilung für EINE Phase: Miliz (Tank) fängt zuerst ab, dann Fahrzeuge, dann Schützen
// (Glaskanonen bleiben hinten geschützt). Macht die Truppen-Komposition strategisch – Tanks retten die Feuerkraft.
function frontlineCasualties(army: { [t: string]: number }, frac: number): { [t: string]: number } {
    let totalArmy = 0; for (const tp in army) totalArmy += army[tp];
    let remaining = Math.min(totalArmy, Math.round(frac * totalArmy));
    const casByType: { [t: string]: number } = {};
    const frontOrder = ["Infantry", "Vehicle", "Shooter"];
    for (let oi = 0; oi < frontOrder.length && remaining > 0; oi++) {
        const cls = frontOrder[oi];
        let clsUnits = 0; const types: string[] = [];
        for (const tp in army) { if (troopClassOf(tp) === cls && army[tp] > 0) { clsUnits += army[tp]; types.push(tp); } }
        if (clsUnits <= 0) continue;
        const take = Math.min(remaining, clsUnits);
        remaining -= take;
        let assigned = 0;
        for (let ti = 0; ti < types.length; ti++) {
            const tp = types[ti];
            let share = ti === types.length - 1 ? (take - assigned) : Math.round(take * army[tp] / clsUnits);
            if (share < 0) share = 0; if (share > army[tp]) share = army[tp];
            casByType[tp] = (casByType[tp] || 0) + share; assigned += share;
        }
    }
    return casByType;
}

// Kampf-Auflösung (deterministisch), phasenbasiert. target: "zombie" (Standard, 1 Phase) | "base" (NPC-Raid: Garnison + Befestigung).
function resolveBattle(s: PlayerState, armyIn: { [t: string]: number }, level: number, now: number, target?: string, statMult?: number): any {
    const isBase = target === "base";
    const sm = statMult && statMult > 0 ? statMult : 1;   // S2: Fraktions-Multiplikator (1 = normales PvE, unverändert)
    let phases = isBase ? [npcBaseForce(level), npcBaseFortification(level)] : [zombieForce(level)];
    if (sm !== 1) phases = phases.map(function (p) { return { offense: p.offense * sm, health: p.health * sm }; });
    const phaseDists = isBase ? [DIST_BASE_GARRISON, DIST_NEUTRAL] : [DIST_ZOMBIE];   // D1: Konter je Phase (Garnison gemischt, Befestigung neutral, Horde = Tank)
    const army: { [t: string]: number } = {}; for (const tp in armyIn) army[tp] = armyIn[tp];   // Arbeitskopie (Überlebende ziehen weiter)
    const wounded: { [t: string]: number } = {};
    let dead = 0, woundedTotal = 0, win = true;
    for (let p = 0; p < phases.length; p++) {
        const f = armyForce(s, army, now, isBase ? "base" : "zombie");   // Kraft der ÜBERLEBENDEN je Phase neu berechnen
        const enemy = phases[p];
        const effOff = f.offense * matchupMultDist(army, phaseDists[p]);   // D1: Konter-Dreieck (alle PvE-Kampfarten)
        const phWin = effOff * f.health >= enemy.offense * enemy.health;
        let dmg = phWin ? enemy.offense * (enemy.health / Math.max(1, effOff)) : f.health;
        let frac = Math.min(1, dmg / Math.max(1, f.health));
        if (!phWin) frac = Math.max(frac, 0.9);
        const woundedFrac = phWin ? 0.6 : 0.5;   // PvE-freundlich: mehr (heilbare) Verwundete statt Dauerverluste; Lazarett-Cap deckelt die Rettung
        const cas = frontlineCasualties(army, frac);
        for (const tp in army) {
            const c = Math.min(army[tp], cas[tp] || 0);
            const w = Math.round(c * woundedFrac);
            army[tp] -= c;
            wounded[tp] = (wounded[tp] || 0) + w;
            dead += c - w; woundedTotal += w;
        }
        if (!phWin) { win = false; break; }   // Phase verloren → Abbruch, kein Loot
    }
    const loot = win ? (isBase ? npcBaseLoot(level) : zombieLoot(level)) : emptyRes();
    return { win: win, level: level, target: isBase ? "base" : "zombie", survivors: army, wounded: wounded, dead: dead, woundedTotal: woundedTotal, loot: loot };
}

// Verluste einer Seite anwenden: Tote raus, Verwundete ins eigene Lazarett (bis Kapazität), Rest gefallen.
function applyBattleLossesInPlace(s: PlayerState, army: { [t: string]: number }, frac: number): { dead: number; wounded: number } {
    const cas = frontlineCasualties(army, frac);
    const woundedFrac = 0.5;
    const hcap = effectiveHospitalCap(s);
    let woundedNow = 0; for (const tp in s.wounded) woundedNow += s.wounded[tp];
    let space = Math.max(0, hcap - woundedNow);
    let dead = 0, woundedTotal = 0;
    for (const tp in army) {
        const c = Math.min(army[tp], cas[tp] || 0);
        let w = Math.round(c * woundedFrac);
        if (w > space) w = space; space -= w;
        s.troops[tp] = (s.troops[tp] || 0) - c;         // Tote + Verwundete verlassen die aktive Truppe
        s.wounded[tp] = (s.wounded[tp] || 0) + w;       // Verwundete heilbar (Lazarett-Cap)
        dead += c - w; woundedTotal += w;
    }
    return { dead: dead, wounded: woundedTotal };
}

// PvP-Auflösung (Sofort-Modell): Angreifer-Heimtruppen vs Verteidiger-Heimtruppen + Mauer-Türme.
// Beide Seiten erleiden Verluste; bei Sieg plündert der Angreifer ungeschützte Rohstoffe (Tragkraft-gedeckelt).
function resolvePvp(att: PlayerState, def: PlayerState, now: number): any {
    const attArmy: { [t: string]: number } = {}; for (const tp in att.troops) if (att.troops[tp] > 0) attArmy[tp] = att.troops[tp];
    const defArmy: { [t: string]: number } = {}; for (const tp in def.troops) if (def.troops[tp] > 0) defArmy[tp] = def.troops[tp];

    // Fallen-Vorphase: verbrauchen sich, töten Angreifer-Truppen VOR dem Kampf (Front-line-Verteilung).
    let trapKills = 0;
    let attTotal = 0; for (const tp in attArmy) attTotal += attArmy[tp];
    const traps = def.traps || 0;
    if (traps > 0 && attTotal > 0) {
        const used = Math.min(traps, attTotal);
        const cas = frontlineCasualties(attArmy, used / attTotal);
        for (const tp in attArmy) { const c = Math.min(attArmy[tp], cas[tp] || 0); attArmy[tp] -= c; att.troops[tp] -= c; trapKills += c; }
        def.traps = traps - used;   // verbraucht
    }

    const attF = armyForce(att, attArmy, now, "pvp");
    const defTroop = armyForce(def, defArmy, now, "pvp");
    // D1: Konter-Dreieck im PvP – Offense jeder Seite gegen die Truppen-Komposition der Gegenseite skaliert.
    const attMatch = matchupMultDist(attArmy, armyClassDist(defArmy));
    const defMatch = matchupMultDist(defArmy, armyClassDist(attArmy));
    const attF2 = { offense: attF.offense * attMatch, health: attF.health };
    const wallLv = def.wallLevel || 1;
    const wall = wallDefenseForce(wallLv);
    const wallBonus = 1 + researchBonus(def, "wall_def");   // Festungsbau-Forschung stärkt die Mauer
    // Verbündeten-Verstärkungen verteidigen mit (unter dem Kommando des Verteidigers).
    const reinf = def.reinforcements || {};
    let reinfOff = 0, reinfHealth = 0;
    for (const fid in reinf) { const rf = armyForce(def, reinf[fid].troops || {}, now, "pvp"); reinfOff += rf.offense; reinfHealth += rf.health; }
    // Fortifikation: die Mauer macht die verteidigenden Truppen zäher (skaliert mit der Garnison, nicht flach).
    // Festungsbau-Forschung (wallBonus) verstärkt auch diese Prozentschicht.
    const fortify = 1 + wallFortifyPct(wallLv) * wallBonus;
    const defF = {
        offense: defTroop.offense * defMatch + reinfOff + wall.offense * wallBonus,
        health: (defTroop.health + reinfHealth) * fortify + wall.health * wallBonus,
    };
    const attWin = attF2.offense * attF2.health >= defF.offense * defF.health;

    function fracFor(myF: { offense: number; health: number }, enemyF: { offense: number; health: number }, iWon: boolean): number {
        let dmg = iWon ? enemyF.offense * (enemyF.health / Math.max(1, myF.offense)) : myF.health;
        let frac = Math.min(1, dmg / Math.max(1, myF.health));
        if (!iWon) frac = Math.max(frac, 0.9);
        return frac;
    }
    const attLoss = applyBattleLossesInPlace(att, attArmy, fracFor(attF2, defF, attWin));
    const defFrac = fracFor(defF, attF2, !attWin);
    const defLoss = applyBattleLossesInPlace(def, defArmy, defFrac);
    // Verstärkungen tragen dieselbe Verlustquote (reine Verluste, kein Lazarett; Survivor bleiben stationiert/rückrufbar).
    for (const fid in reinf) {
        const cas = frontlineCasualties(reinf[fid].troops || {}, defFrac);
        for (const tp in reinf[fid].troops) { const c = Math.min(reinf[fid].troops[tp], cas[tp] || 0); reinf[fid].troops[tp] -= c; }
    }

    const loot = emptyRes();
    if (attWin) {
        let carry = 0; for (const tp in att.troops) carry += carryCapacity(tp) * att.troops[tp];   // Überlebende tragen die Beute
        carry = Math.round(carry * (1 + researchBonus(att, "loot")));   // Plünderungs-Forschung erhöht die Ausbeute
        const prot = warehouseProtect(levelOf(def, "Warehouse"));
        const keys = ["food", "wood", "steel", "fuel"];
        const steal: { [k: string]: number } = {}; let totalSteal = 0;
        for (let i = 0; i < keys.length; i++) { const k = keys[i]; const v = Math.max(0, (def.resources as any)[k] - prot); steal[k] = v; totalSteal += v; }
        const ratio = totalSteal > 0 ? Math.min(1, carry / totalSteal) : 0;
        for (let i = 0; i < keys.length; i++) { const k = keys[i]; const take = Math.round(steal[k] * ratio); (loot as any)[k] = take; (def.resources as any)[k] -= take; (att.resources as any)[k] += take; }
    }
    return {
        attWin: attWin, loot: loot, wallLevel: wallLv, trapKills: trapKills,
        attMight: battleMight(attF2.offense, attF2.health), defMight: battleMight(defF.offense, defF.health),
        attDead: attLoss.dead, attWounded: attLoss.wounded, defDead: defLoss.dead, defWounded: defLoss.wounded,
    };
}

// S9: anrollenden Fraktions-Raid auflösen (NPC-Angreifer vs. eigene Truppen + Mauer + Fallen + Fortifikation).
function resolveIncomingRaid(s: PlayerState, raid: any, now: number): void {
    const fac = FACTIONS[raid.faction];
    const base = npcBaseForce(raid.level);
    let attOff = base.offense * fac.statMult, attHealth = base.health * fac.statMult;
    // Fallen-Vorphase (verbraucht): je Falle −1% Angreiferkraft, max −50%.
    const traps = s.traps || 0; let trapKill = 0;
    if (traps > 0) { const f = Math.min(0.5, traps * 0.01); attOff *= (1 - f); attHealth *= (1 - f); trapKill = Math.round(traps); s.traps = 0; }
    // Verteidiger: eigene Truppen + Mauer-Türme + Fortifikation.
    const defArmy: { [t: string]: number } = {}; for (const tp in s.troops) if (s.troops[tp] > 0) defArmy[tp] = s.troops[tp];
    const dt = armyForce(s, defArmy, now, "base");
    const wallLv = s.wallLevel || 1; const wall = wallDefenseForce(wallLv);
    const wallBonus = 1 + researchBonus(s, "wall_def");
    const fortify = 1 + wallFortifyPct(wallLv) * wallBonus;
    // D1: Konter-Dreieck – Spielertruppen gegen Garnisons-Profil und Angreifer gegen Spieler-Komposition.
    const defMatch = matchupMultDist(defArmy, DIST_BASE_GARRISON);
    const attMatch = distMatchup(DIST_BASE_GARRISON, armyClassDist(defArmy));
    attOff *= attMatch;
    const defOff = dt.offense * defMatch + wall.offense * wallBonus;
    const defHealth = dt.health * fortify + wall.health * wallBonus;
    const defWin = defOff * defHealth >= attOff * attHealth;
    const frac = defWin ? Math.min(1, (attOff * (attHealth / Math.max(1, defOff))) / Math.max(1, defHealth)) : 0.9;
    const loss = applyBattleLossesInPlace(s, defArmy, frac);
    const looted = emptyRes();
    if (!defWin) {
        // Verloren: Fraktion plündert ungeschützte Rohstoffe (Lager schützt), Moral sinkt.
        const prot = warehouseProtect(levelOf(s, "Warehouse"));
        const carry = attOff * 0.5;
        const keys = ["food", "wood", "steel", "fuel"]; let totalSteal = 0; const steal: { [k: string]: number } = {};
        for (let i = 0; i < keys.length; i++) { const k = keys[i]; const v = Math.max(0, (s.resources as any)[k] - prot); steal[k] = v; totalSteal += v; }
        const ratio = totalSteal > 0 ? Math.min(1, carry / totalSteal) : 0;
        for (let i = 0; i < keys.length; i++) { const k = keys[i]; const t = Math.round(steal[k] * ratio); (looted as any)[k] = t; (s.resources as any)[k] -= t; }
        s.morale = Math.max(0, (s.morale === undefined ? 50 : s.morale) - 8);
    } else {
        // Abgewehrt: kleine Belohnung + Moralschub.
        s.tokens = (s.tokens || 0) + 5; s.morale = Math.min(100, (s.morale === undefined ? 50 : s.morale) + 5);
    }
    const report = { mode: "defense", faction: raid.faction, factionName: fac.name, win: defWin, level: raid.level, dead: loss.dead, woundedTotal: loss.wounded, trapKills: trapKill, looted: looted, at: now };
    s.lastBattle = report; pushReport(s, report);
}

// Rückkehr einer Sammel-Expedition: alle Truppen verlustfrei zurück + gesammelte Rohstoffe.
function applyGatherReturn(s: PlayerState, e: Expedition): void {
    for (const tp in e.army) s.troops[tp] = (s.troops[tp] || 0) + e.army[tp];
    const rt = e.resType as keyof ResBundle;
    s.resources[rt] += (e.gatherAmount || 0);
    if (s.daily) s.daily.gathers++;   // Tagesmission
    addEvent(s, "gather", e.gatherAmount || 0, 0, e.returnUnix);   // Event: Rohstoffe gesammelt
    s.lastBattle = { mode: "gather", resType: e.resType, amount: e.gatherAmount || 0, win: true, level: 0, dead: 0, woundedTotal: 0, at: e.returnUnix };
    pushReport(s, s.lastBattle);
}

// Rückkehr der Expedition: Überlebende zurück, Verwundete ins Lazarett (bis Kapazität), Beute + Tokens.
function applyExpeditionReturn(s: PlayerState, e: Expedition): void {
    const r = e.report;
    for (const tp in r.survivors) s.troops[tp] = (s.troops[tp] || 0) + r.survivors[tp];
    const hcap = effectiveHospitalCap(s);
    let woundedNow = 0; for (const tp in s.wounded) woundedNow += s.wounded[tp];
    let space = Math.max(0, hcap - woundedNow);
    for (const tp in r.wounded) { let w = r.wounded[tp]; if (w > space) w = space; space -= w; s.wounded[tp] = (s.wounded[tp] || 0) + w; }
    if (r.win) {
        const vm = 1 + vipLootBonus(vipLevel(s.vipPoints)) + researchBonus(s, "loot");   // VIP + Plünderungs-Forschung steigern Beute
        r.loot = { food: Math.round(r.loot.food * vm), wood: Math.round(r.loot.wood * vm), steel: Math.round(r.loot.steel * vm), fuel: Math.round(r.loot.fuel * vm), gold: Math.round((r.loot.gold || 0) * vm) };
        s.resources.food += r.loot.food; s.resources.wood += r.loot.wood; s.resources.steel += r.loot.steel; s.resources.fuel += r.loot.fuel; s.resources.gold += r.loot.gold;
        const tokenGain = Math.round(e.level * vm * eliteTokenMult(e.level));   // Elite-Nester geben mehr Tokens
        s.tokens = (s.tokens || 0) + tokenGain;
        s.vipPoints = (s.vipPoints || 0) + vipPointsForKill(e.level);
        const speedGain = Math.round(speedupMinutesForKill(e.level) * vm);
        s.speedupMinutes = (s.speedupMinutes || 0) + speedGain;
        r.vipGained = vipPointsForKill(e.level);
        r.speedupGained = speedGain;
        r.tokenGained = tokenGain;
        if (r.target !== "base") { const sh = shardsForKill(e.level); if (sh > 0) { s.heroShards = (s.heroShards || 0) + sh; r.shardsGained = sh; } }   // D2: Elite-Splitter
        if (r.target !== "base") {                   // NPC-Raids zählen nicht als Zombie-Kill
            s.zombieKills = (s.zombieKills || 0) + 1;   // für Quests
            if (s.daily) s.daily.kills++;               // Tagesmission
            addEvent(s, "kill", e.level, 0, e.returnUnix);   // Event: Zombie-Nest besiegt
        } else {
            addEvent(s, "raid", e.level, 0, e.returnUnix);   // Event: Basis geraidet
        }
    }
    r.at = e.returnUnix;   // Zeitstempel → Client erkennt neuen Bericht
    s.lastBattle = r;
    pushReport(s, r);
}

function levelOf(s: PlayerState, type: string): number {
    for (let i = 0; i < s.buildings.length; i++) if (s.buildings[i].type === type) return s.buildings[i].level;
    return 0;
}
function hqLevel(s: PlayerState): number { return levelOf(s, "Headquarters"); }
function activeBuilds(s: PlayerState): number { let c = 0; for (let k = 0; k < s.buildings.length; k++) if (s.buildings[k].finishUnix > 0) c++; if ((s.wallFinishUnix || 0) > 0) c++; return c; }
// Lazarett-Kapazität inkl. Feldlazarett-Forschung – gemeinsame Quelle für Rückkehr-Logik UND Anzeige.
function effectiveHospitalCap(s: PlayerState): number { return Math.round(hospitalCapacity(levelOf(s, "Hospital")) * (1 + researchBonus(s, "hospital"))); }
function warehouseLevel(s: PlayerState): number { return levelOf(s, "Warehouse"); }

// Schema migration does not grant elapsed-time rewards or move calendar windows.
function migratePlayerState(s: PlayerState): void {
    if (!s.troops) s.troops = { Infantry: 0, Shooter: 0, Vehicle: 0 };   // Migration alter Stände
    if (!s.wounded) s.wounded = { Infantry: 0, Shooter: 0, Vehicle: 0 };
    if (s.training === undefined) s.training = null;
    if (s.tokens === undefined) s.tokens = 0;
    if (!s.research) s.research = {};
    if (s.researching === undefined) s.researching = null;
    if (s.lastDailyDay === undefined) s.lastDailyDay = 0;
    if (s.dailyStreak === undefined) s.dailyStreak = 0;
    if (s.expedition === undefined) s.expedition = null;
    if (s.lastBattle === undefined) s.lastBattle = null;
    if (s.vipPoints === undefined) s.vipPoints = 0;
    if (s.speedupMinutes === undefined) s.speedupMinutes = 0;
    if (s.speedupBuild === undefined) s.speedupBuild = 0;
    if (s.speedupResearch === undefined) s.speedupResearch = 0;
    if (s.speedupTrain === undefined) s.speedupTrain = 0;
    if (s.speedupHeal === undefined) s.speedupHeal = 0;
    if (!s.heroes) s.heroes = {};
    for (const hid in HEROES) if (!s.heroes[hid]) s.heroes[hid] = { owned: false, buffUntil: 0, cooldownUntil: 0, level: 1 };
    for (const hid in s.heroes) if (s.heroes[hid] && s.heroes[hid].owned && !s.heroes[hid].level) s.heroes[hid].level = 1;   // Migration
    if (s.energy === undefined) s.energy = MAX_ENERGY_BASE;
    if (s.zombieKills === undefined) s.zombieKills = 0;
    if (!s.questsClaimed) s.questsClaimed = [];
    if (!s.bazaarBought) s.bazaarBought = {};
    if (s.bazaarDay === undefined) s.bazaarDay = 0;
    if (s.inAlliance === undefined) s.inAlliance = false;
    if (s.allianceLevel === undefined) s.allianceLevel = 0;
    if (s.name === undefined) s.name = "";
    if (!s.items) s.items = {};
    if (s.shieldUntil === undefined) s.shieldUntil = 0;   // Bestandsspieler: kein rückwirkender Schild
    if (!s.reinforcements) s.reinforcements = {};
    if (s.traps === undefined) s.traps = 0;
    if (s.createdUnix === undefined) s.createdUnix = 0;   // Bestandsspieler: kein rückwirkender Neuling-Boost
    if (s.lastVipChestDay === undefined) s.lastVipChestDay = 0;
    if (!s.reports) s.reports = [];
    // Migration: Mauer ist jetzt ein Level-Feld (Perimeter), KEIN Gebäude. Altes Wall-Gebäude → wallLevel, dann entfernen.
    if (s.wallLevel === undefined) {
        let lvl = 1, finish = s.wallFinishUnix || 0; const keep: Building[] = [];
        for (let i = 0; i < s.buildings.length; i++) {
            const b = s.buildings[i];
            if (b.type === "Wall") {
                lvl = Math.max(lvl, b.level);
                if (b.finishUnix > 0 && (!finish || b.finishUnix < finish)) finish = b.finishUnix;
            } else keep.push(b);
        }
        s.buildings = keep; s.wallLevel = lvl; s.wallFinishUnix = finish;
    }
    if (s.wallFinishUnix === undefined) s.wallFinishUnix = 0;
    if (s.population === undefined) s.population = 0;   // S1: Kolonie
    if (s.morale === undefined) s.morale = 50;
    if (!s.campaign) s.campaign = { chapter: 0 };       // S2: Kampagne
    if (s.storyQuest === undefined) s.storyQuest = 0;   // S3: Story
    if (s.cityEvent === undefined) s.cityEvent = null;  // S4: Stadt-Events
    if (s.lastCityEventUnix === undefined) s.lastCityEventUnix = 0;
    if (!s.explored) s.explored = {};                   // S5: Erkundung
    if (s.incomingRaid === undefined) s.incomingRaid = null;   // S9: Raids
    if (s.lastRaidUnix === undefined) s.lastRaidUnix = 0;
    if (s.heroShards === undefined) s.heroShards = 0;   // D2: Splitter
    if (!s.dialogueFlags) s.dialogueFlags = {};         // D3: Dialoge
    for (const hid in s.heroes) if (s.heroes[hid] && s.heroes[hid].skillTier === undefined) s.heroes[hid].skillTier = 0;
}

function ensureAccrualCalendar(s: PlayerState, nowUnix: number): void {
    const day = Math.floor(nowUnix / 86400);
    if (!s.daily || s.daily.day !== day) s.daily = { day: day, kills: 0, gathers: 0, trains: 0, claimed: [] };
    ensureEvent(s, nowUnix);
}

// Same-timestamp order: completions, expedition arrival/return, raid, then future scheduling.
// Legacy overdue jobs are completed at the saved cursor; previously credited history is never replayed.
function applyDueEvents(s: PlayerState, nowUnix: number): void {
    ensureAccrualCalendar(s, nowUnix);
    let changed = false;
    if (s.wallFinishUnix > 0 && s.wallFinishUnix <= nowUnix) {
        s.wallLevel += 1; s.wallFinishUnix = 0; addEvent(s, "build", s.wallLevel, 0, nowUnix); changed = true;
    }
    if (s.researching && s.researching.finishUnix <= nowUnix) {
        s.research[s.researching.id] = (s.research[s.researching.id] || 0) + 1;
        addEvent(s, "research", s.research[s.researching.id], 0, nowUnix);
        s.researching = null; changed = true;
    }
    for (let i = 0; i < s.buildings.length; i++) {
        const b = s.buildings[i];
        if (b.finishUnix > 0 && b.finishUnix <= nowUnix) {
            b.level += 1;
            b.finishUnix = 0;
            addEvent(s, "build", b.level, 0, nowUnix); changed = true;
        }
    }
    if (s.training && s.training.finishUnix <= nowUnix) {
        s.troops[s.training.type] = (s.troops[s.training.type] || 0) + s.training.count;
        addEvent(s, "train", s.training.count, 0, nowUnix);
        s.training = null; changed = true;
    }
    if (s.expedition) {
        const e = s.expedition;
        if (e.phase === "outbound" && e.arriveUnix <= nowUnix) {
            if (e.mode !== "gather") e.report = resolveBattle(s, e.army, e.level, nowUnix, e.target);
            e.phase = "returning"; changed = true;
        }
        if (e.phase === "returning" && e.returnUnix <= nowUnix) {
            // Normalize only legacy overdue return times so calendar progress cannot rewind.
            if (e.returnUnix < nowUnix) e.returnUnix = nowUnix;
            if (e.mode === "gather") applyGatherReturn(s, e); else applyExpeditionReturn(s, e);
            s.expedition = null; changed = true;
        }
    }
    if (s.incomingRaid && s.incomingRaid.arriveUnix <= nowUnix) {
        resolveIncomingRaid(s, s.incomingRaid, nowUnix); s.lastRaidUnix = nowUnix; s.incomingRaid = null; changed = true;
    }
    if (!s.cityEvent && nowUnix >= s.lastCityEventUnix + CITY_EVENT_INTERVAL) {
        s.cityEvent = { id: pickCityEvent(Math.floor(nowUnix / CITY_EVENT_INTERVAL)), spawnedUnix: nowUnix };
    }
    if (!s.incomingRaid && s.campaign.chapter >= 1 && nowUnix >= s.lastRaidUnix + RAID_INTERVAL) {
        s.incomingRaid = { faction: raidFactionFor(s), level: raidLevelFor(s), arriveUnix: nowUnix + RAID_WARNING };
    }
    if (changed) delete s.colonyStep;
}

function nextAccrualEvent(s: PlayerState, from: number, end: number): number {
    let next = end;
    function include(t: number): void { if (t > from && t < next) next = t; }
    include(s.wallFinishUnix);
    for (let i = 0; i < s.buildings.length; i++) include(s.buildings[i].finishUnix);
    if (s.researching) include(s.researching.finishUnix);
    if (s.training) include(s.training.finishUnix);
    if (s.createdUnix > 0) { include(s.createdUnix); include(s.createdUnix + ROOKIE_DURATION); }
    if (s.expedition) include(s.expedition.phase === "outbound" ? s.expedition.arriveUnix : s.expedition.returnUnix);
    if (s.incomingRaid) include(s.incomingRaid.arriveUnix);
    else if (s.campaign.chapter >= 1) include(s.lastRaidUnix + RAID_INTERVAL);
    if (!s.cityEvent) include(s.lastCityEventUnix + CITY_EVENT_INTERVAL);
    return next;
}

// Integral of max(morale(t)-50, 0), where morale approaches its sampled target exponentially.
function moraleBonusHours(morale: number, target: number, hours: number): number {
    const end = target + (morale - target) * Math.exp(-0.2 * hours);
    if (morale <= 50 && end <= 50) return 0;
    let a = 0, b = hours;
    if ((morale < 50 && end > 50) || (morale > 50 && end < 50)) {
        const crossing = -Math.log((50 - target) / (morale - target)) / 0.2;
        if (morale < 50) a = crossing; else b = crossing;
    }
    return Math.max(0, (target - 50) * (b - a) + (morale - target) * (Math.exp(-0.2 * a) - Math.exp(-0.2 * b)) / 0.2);
}

// Food feedback is sampled on UTC minutes, never on client polls. Between samples the
// population/morale solution and the production integral are exact. A stable target skips
// the minute grid entirely (including old saves dating back to 1970).
function advanceEconomy(s: PlayerState, from: number, to: number): void {
    const capacity = colonyCap(s), storage = storageCap(warehouseLevel(s));
    const rates = emptyRes();
    const mul = 1 + researchBonus(s, "prod_all") + vipProdBonus(vipLevel(s.vipPoints)) + allianceProdBonus(s) + allianceTechBonus(s.allianceLevel || 0) + rookieProdBonus(s, from);
    for (let i = 0; i < s.buildings.length; i++) {
        const b = s.buildings[i], def = BUILDINGS[b.type];
        if (!def || !def.produces || b.level <= 0) continue;
        rates[def.produces] += productionPerHour(b.type, b.level) * mul * (def.produces === "food" ? 1 + researchBonus(s, "prod_food") : 1);
    }
    s.energy = Math.min(maxEnergy(vipLevel(s.vipPoints)), s.energy + (to - from) / ENERGY_REGEN_SECONDS * (1 + researchBonus(s, "energy_regen")));
    while (from < to) {
        let step = s.colonyStep;
        if (!step || (step.untilUnix > 0 && step.untilUnix <= from) || step.food !== s.resources.food || step.population !== s.population || step.morale !== s.morale || step.capacity !== capacity) {
            s.population = Math.max(0, Math.min(capacity, s.population));
            s.morale = Math.max(0, Math.min(100, s.morale));
            const target = moraleTarget(s, s.population);
            const fixedFood = rates.food === 0 || s.resources.food >= storage;
            const stable = capacity === 0 || (s.population > 0 && s.resources.food >= capacity * 50) || (fixedFood && target === moraleTarget(s, capacity));
            step = { untilUnix: stable ? 0 : (Math.floor(from / 60) + 1) * 60, target: target, food: s.resources.food, population: s.population, morale: s.morale, capacity: capacity };
            s.colonyStep = step;
        }
        const end = step.untilUnix > 0 ? Math.min(to, step.untilUnix) : to;
        const hours = (end - from) / 3600;
        const productiveHours = hours + 0.003 * moraleBonusHours(s.morale, step.target, hours);
        s.population = capacity + (s.population - capacity) * Math.exp(-0.1 * hours);
        s.morale = step.target + (s.morale - step.target) * Math.exp(-0.2 * hours);
        const keys: (keyof ResBundle)[] = ["food", "wood", "steel", "fuel", "gold"];
        for (let i = 0; i < keys.length; i++) {
            const key = keys[i], current = s.resources[key];
            if (current < storage) s.resources[key] = Math.min(storage, current + rates[key] * productiveHours);
        }
        step.food = s.resources.food; step.population = s.population; step.morale = s.morale;
        from = end;
    }
}

// Advance [saved time, now) using old rates, then apply the events at each boundary.
function accrue(s: PlayerState, nowUnix: number): void {
    if (!isFinite(nowUnix)) throw Error("Invalid accrual timestamp.");
    if (typeof s.lastTickUnix !== "number" || !isFinite(s.lastTickUnix)) s.lastTickUnix = nowUnix;
    const end = Math.max(s.lastTickUnix, nowUnix);
    migratePlayerState(s);
    let cursor = s.lastTickUnix;
    applyDueEvents(s, cursor);
    while (cursor < end) {
        const next = nextAccrualEvent(s, cursor, end);
        advanceEconomy(s, cursor, next);
        cursor = next;
        s.lastTickUnix = cursor;
        applyDueEvents(s, cursor);
    }
}

function power(s: PlayerState): number {
    let p = 0;
    for (let i = 0; i < s.buildings.length; i++) p += s.buildings[i].level * 10;
    if (s.troops) for (const tp in s.troops) { const def = troopDef(tp); if (def) p += s.troops[tp] * def.power; }
    return p;
}

function troopPower(s: PlayerState): number {
    let p = 0;
    if (s.troops) for (const tp in s.troops) { const def = troopDef(tp); if (def) p += s.troops[tp] * def.power; }
    return p;
}
