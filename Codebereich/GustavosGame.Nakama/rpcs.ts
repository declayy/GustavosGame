// ── Spiel-RPCs: Zustand laden, bauen, ausbauen (server-autoritativ, Nakama-Storage) ──

const STORAGE_COLLECTION = "base";
const STORAGE_KEY = "state";

function loadState(nk: nkruntime.Nakama, userId: string, nowUnix: number): PlayerState {
    const objs = nk.storageRead([{ collection: STORAGE_COLLECTION, key: STORAGE_KEY, userId: userId }]);
    let s: PlayerState;
    if (objs.length > 0) {
        s = objs[0].value as unknown as PlayerState;
    } else {
        s = newPlayer(nowUnix);
    }
    accrue(s, nowUnix);
    return s;
}

function saveState(nk: nkruntime.Nakama, userId: string, s: PlayerState): void {
    nk.storageWrite([{
        collection: STORAGE_COLLECTION,
        key: STORAGE_KEY,
        userId: userId,
        value: s as unknown as { [key: string]: any },
        permissionRead: 1,   // nur Eigentümer liest
        permissionWrite: 0,  // Client darf nicht schreiben (nur Server)
    }]);
}

function stateView(s: PlayerState): any {
    const morale = s.morale === undefined ? 50 : s.morale;
    const buildings = s.buildings.map(function (b, idx) {
        const def = BUILDINGS[b.type];
        const maxed = b.level >= def.maxLevel;
        return {
            id: idx,
            type: b.type,
            name: def.name,
            level: b.level,
            maxLevel: def.maxLevel,
            i: b.i, j: b.j,
            w: def.footprint[0], h: def.footprint[1],
            isResource: def.multiple,
            productionPerHour: Math.round(productionPerHour(b.type, b.level)),
            productionNext: maxed ? 0 : Math.round(productionPerHour(b.type, b.level + 1)),   // LEWZ-Vorschau: Produktion der nächsten Stufe
            finishUnix: b.finishUnix,
            nextCost: maxed ? emptyRes() : upgradeCost(b.type, b.level + 1),
            nextSeconds: maxed ? 0 : upgradeSeconds(b.type, b.level + 1),
        };
    });
    const hq = hqLevel(s);
    const buildable = Object.keys(BUILDINGS).filter(function (type) { return type !== "Wall"; }).map(function (type) {   // Mauer ist die Außenmauer, nicht platzierbar
        const def = BUILDINGS[type];
        let count = 0;
        for (let k = 0; k < s.buildings.length; k++) if (s.buildings[k].type === type) count++;
        return {
            type: type,
            name: def.name,
            desc: def.desc,
            w: def.footprint[0], h: def.footprint[1],
            unlockHq: def.unlockHq,
            multiple: def.multiple,
            cost: upgradeCost(type, 1),
            seconds: upgradeSeconds(type, 1),
            unlocked: hq >= def.unlockHq,
            alreadyBuilt: !def.multiple && count > 0,
            count: count,
            limit: def.multiple ? resourceLimit(hq) : 1,
        };
    });
    const bl = levelOf(s, "Barracks");
    const cap = effectiveTrainCap(s, bl);
    const trainable = Object.keys(TROOP_CLASSES).map(function (cls) {
        const c = TROOP_CLASSES[cls];
        const blvl = levelOf(s, c.building);
        const tier = maxTroopTier(blvl);                 // 0 = Gebäude fehlt
        const key = troopKey(cls, Math.max(1, tier));
        const d = troopDef(key)!;
        const promo = promotableForClass(s, cls);
        const tiers: any[] = [];
        for (let t = 1; t <= TROOP_MAX_TIER; t++) {
            const tk = troopKey(cls, t); const dd = troopDef(tk)!;
            tiers.push({ tier: t, unlocked: t <= tier, costPerUnit: trainCost(tk, 1), secondsPerUnit: dd.secondsPerUnit, atk: dd.atk, def: dd.def, hp: dd.hp, carry: dd.carry });
        }
        return {
            type: cls, key: key, name: c.name, tier: tier, maxTier: TROOP_MAX_TIER, desc: c.desc,
            building: c.building, buildingLevel: blvl, unlocked: tier > 0, trainCap: effectiveTrainCap(s, blvl),
            costPerUnit: trainCost(key, 1), secondsPerUnit: d.secondsPerUnit,
            atk: d.atk, def: d.def, hp: d.hp, power: d.power, carry: d.carry,
            promotable: promo.count, promoteCost: promo.cost, tiers: tiers,
        };
    });
    const af = armyForce(s, s.troops || {}, s.lastTickUnix);
    const armyOff = Math.round(af.offense), armyHp = Math.round(af.health), armyMight = battleMight(af.offense, af.health);
    const zlist: any[] = [];
    for (let lv = 1; lv <= 12; lv++) {
        const z = zombieForce(lv);
        zlist.push({ level: lv, offense: z.offense, health: z.health, loot: zombieLoot(lv), might: zombieMight(lv), count: zombieCount(lv), elite: isEliteNest(lv) });
    }

    const lab2 = levelOf(s, "ResearchLab");
    const researchList = Object.keys(RESEARCH).map(function (id) {
        const d = RESEARCH[id];
        const cur = (s.research && s.research[id]) || 0;
        const maxed = cur >= d.maxLevel;
        return {
            id: id, name: d.name, category: d.category, desc: d.desc,
            level: cur, maxLevel: d.maxLevel, unlockLab: d.unlockLab, unlocked: lab2 >= d.unlockLab,
            nextCost: maxed ? emptyRes() : researchCost(id, cur + 1),
            nextSeconds: maxed ? 0 : researchSeconds(id, cur + 1),
            doctrine: DOCTRINES.indexOf(id) >= 0, locked: otherDoctrineChosen(s, id),   // S8: Doktrin-Exklusivität
        };
    });
    let researchView: any = null;
    if (s.researching) {
        const rd = RESEARCH[s.researching.id];
        const rcur = (s.research && s.research[s.researching.id]) || 0;
        researchView = { id: s.researching.id, name: rd ? rd.name : s.researching.id, finishUnix: s.researching.finishUnix, totalSeconds: rd ? researchSeconds(s.researching.id, rcur + 1) : 0 };
    }

    let training: any = null;
    if (s.training) {
        const tdef = troopDef(s.training.type);
        training = {
            type: s.training.type, name: tdef ? tdef.name : s.training.type,
            count: s.training.count, finishUnix: s.training.finishUnix,
            totalSeconds: tdef ? tdef.secondsPerUnit * s.training.count : 0,
        };
    }
    return {
        resources: s.resources,
        revision: Number((s as any).revision) || 0,
        storageCapacity: storageCap(warehouseLevel(s)),
        resourceBuildingLimit: resourceLimit(hq),
        power: power(s),
        troopPower: troopPower(s),
        population: Math.round(s.population || 0),
        colonyCap: colonyCap(s),
        morale: Math.round(morale),
        moraleProdBonus: moraleProdMult(morale) - 1,
        serverTimeUnix: s.lastTickUnix,
        plot: { x0: PLOT_X0, y0: PLOT_Y0, w: PLOT_W, h: PLOT_H },
        buildings: buildings,
        buildable: buildable,
        troops: s.troops,
        wounded: s.wounded,
        training: training,
        trainable: trainable,
        barracksLevel: bl,
        trainingCapacity: cap,
        hospitalLevel: levelOf(s, "Hospital"),
        hospitalCapacity: effectiveHospitalCap(s),
        army: { offense: armyOff, health: armyHp, might: armyMight },
        buildQueueSlots: buildQueueSlots(vipLevel(s.vipPoints || 0)),
        buildQueueUsed: activeBuilds(s),
        zombies: zlist,
        zombieMatchup: matchupMultDist(s.troops || {}, DIST_ZOMBIE),           // D1: Konter-Faktor gegen Zombie-Horden
        campaignMatchup: matchupMultDist(s.troops || {}, DIST_BASE_GARRISON),  // D1: Konter-Faktor gegen NPC-Basen/Kampagne
        counterTriangle: { Shooter: "Infantry", Infantry: "Vehicle", Vehicle: "Shooter", adv: MATCH_ADV - 1, dis: 1 - MATCH_DIS },
        campaign: (function () {
            const chIdx = (s.campaign && s.campaign.chapter) || 0;
            const hq = hqLevel(s);
            return {
                chapter: chIdx, total: CAMPAIGN.length, allDone: chIdx >= CAMPAIGN.length,
                energyCost: CAMPAIGN_ENERGY,
                chapters: CAMPAIGN.map(function (c, i) {
                    const fac = FACTIONS[c.faction];
                    return {
                        id: c.id, index: i, faction: c.faction, factionName: fac.name, look: fac.look,
                        bossLevel: c.bossLevel, unlockHq: c.unlockHq, reward: c.reward, story: c.story,
                        might: campaignBossMight(c),
                        done: i < chIdx, current: i === chIdx,
                        attackable: i === chIdx && hq >= c.unlockHq,
                        lockedByHq: i === chIdx && hq < c.unlockHq,
                    };
                }),
            };
        })(),
        incomingRaid: s.incomingRaid ? { faction: s.incomingRaid.faction, factionName: (FACTIONS[s.incomingRaid.faction] || { name: "?" }).name, level: s.incomingRaid.level, arriveUnix: s.incomingRaid.arriveUnix, might: raidMight(s.incomingRaid.faction, s.incomingRaid.level) } : null,
        story: (function () {
            const idx = s.storyQuest || 0;
            const q = storyQuestDef(idx);
            return {
                index: idx, total: STORY_QUESTS.length, allDone: idx >= STORY_QUESTS.length,
                current: q ? { id: q.id, npc: q.npc, title: q.title, desc: q.desc, reward: q.reward, text: q.text, done: q.check(s) } : null,
            };
        })(),
        npcs: NPCS.map(function (n) { return { id: n.id, name: n.name, building: n.building, role: n.role, greet: n.greet, hasDialogue: !!DIALOGUES[n.id] }; }),
        cityEvent: (function () {
            if (!s.cityEvent) return null;
            const def = cityEventDef(s.cityEvent.id);
            if (!def) return null;
            return { id: def.id, title: def.title, prompt: def.prompt, spawnedUnix: s.cityEvent.spawnedUnix, choices: def.choices.map(function (c, i) { return { index: i, label: c.label }; }) };
        })(),
        explore: EXPLORE_SPOTS.map(function (sp) {
            const last = (s.explored && s.explored[sp.id]) || 0;
            const ready = (s.lastTickUnix - last) >= sp.cooldown;
            return { id: sp.id, name: sp.name, prompt: sp.prompt, cooldown: sp.cooldown, reward: sp.reward, unlockHq: sp.unlockHq, unlocked: hqLevel(s) >= sp.unlockHq, ready: ready, readyUnix: ready ? 0 : last + sp.cooldown };
        }),
        expedition: s.expedition ? { nodeId: s.expedition.nodeId || null, level: s.expedition.level, phase: s.expedition.phase, army: s.expedition.army, arriveUnix: s.expedition.arriveUnix, returnUnix: s.expedition.returnUnix, mode: s.expedition.mode || "combat", resType: s.expedition.resType || null, gatherAmount: s.expedition.gatherAmount || 0 } : null,
        lastBattle: s.lastBattle || null,
        reports: s.reports || [],
        tokens: s.tokens || 0,
        vipPoints: s.vipPoints || 0,
        vipLevel: vipLevel(s.vipPoints || 0),
        energy: Math.floor(s.energy || 0),
        maxEnergy: maxEnergy(vipLevel(s.vipPoints || 0)),
        attackEnergyCost: ATTACK_ENERGY_COST,
        vipNext: vipNextThreshold(s.vipPoints || 0),
        vipProdBonus: vipProdBonus(vipLevel(s.vipPoints || 0)),
        vipTroopBonus: vipTroopBonus(vipLevel(s.vipPoints || 0)),
        vipSpeedBonus: vipSpeedBonus(vipLevel(s.vipPoints || 0)),
        vipLootBonus: vipLootBonus(vipLevel(s.vipPoints || 0)),
        vipChestAvailable: (s.lastVipChestDay || 0) < Math.floor(s.lastTickUnix / 86400),
        vipChestReward: vipChestReward(vipLevel(s.vipPoints || 0)),
        name: s.name || "",
        reinforcements: (function () {
            const r = s.reinforcements || {}; const arr: any[] = [];
            for (const fid in r) { let c = 0; for (const tp in r[fid].troops) c += r[fid].troops[tp]; if (c > 0) arr.push({ name: r[fid].name || "Verbündeter", count: c }); }
            return arr;
        })(),
        shieldUntil: s.shieldUntil || 0,
        shieldActive: (s.shieldUntil || 0) > s.lastTickUnix,
        shieldOptions: SHIELD_OPTIONS,
        wallLevel: s.wallLevel || 1,
        wallFinishUnix: s.wallFinishUnix || 0,
        wallNextCost: (s.wallLevel || 1) >= BUILDINGS["Wall"].maxLevel ? emptyRes() : upgradeCost("Wall", (s.wallLevel || 1) + 1),
        wallNextSeconds: (s.wallLevel || 1) >= BUILDINGS["Wall"].maxLevel ? 0 : upgradeSeconds("Wall", (s.wallLevel || 1) + 1),
        wallMight: wallMight(s.wallLevel || 1),
        rookieActive: rookieActive(s, s.lastTickUnix),
        rookieUntil: (s.createdUnix || 0) > 0 ? s.createdUnix + ROOKIE_DURATION : 0,
        traps: s.traps || 0,
        maxTraps: maxTraps(s.wallLevel || 1),
        trapCost: { food: 0, wood: TRAP_COST.wood || 0, steel: TRAP_COST.steel || 0, fuel: 0, gold: 0 },
        allianceActive: s.inAlliance || false,
        allianceProdBonus: allianceProdBonus(s),
        allianceSpeedBonus: allianceBuildSpeed(s),
        allianceLevel: s.allianceLevel || 0,
        allianceTechBonus: allianceTechBonus(s.allianceLevel || 0),
        freeSkipSeconds: vipFreeSkipSeconds(vipLevel(s.vipPoints || 0)),
        speedupMinutes: s.speedupMinutes || 0,
        speedups: { general: s.speedupMinutes || 0, build: s.speedupBuild || 0, research: s.speedupResearch || 0, train: s.speedupTrain || 0, heal: s.speedupHeal || 0 },
        heroes: Object.keys(HEROES).map(function (id) {
            const h = HEROES[id]; const st = (s.heroes && s.heroes[id]) || { owned: false, buffUntil: 0, cooldownUntil: 0 };
            const lv = st.level || 1;
            const atMax = lv >= HERO_MAX_LEVEL;
            return { id: id, name: h.name, classes: h.classes, cost: h.cost, desc: h.desc, abilityName: h.abilityName, abilityDesc: h.abilityDesc, owned: st.owned, buffUntil: st.buffUntil, cooldownUntil: st.cooldownUntil, level: lv, maxLevel: HERO_MAX_LEVEL, upgradeCost: atMax ? 0 : heroUpgradeCost(id, lv + 1), levelBonus: heroLevelMult(lv), gear: st.equip || {}, skillTier: st.skillTier || 0, skills: heroSkillDefs(id).map(function (sk) { return { id: sk.id, tier: sk.tier, name: sk.name, reqLevel: sk.reqLevel, cost: sk.cost, unlocked: (st.skillTier || 0) >= sk.tier }; }) };
        }),
        heroShards: s.heroShards || 0,
        heroGear: Object.keys(HERO_GEAR).map(function (gid) { const g = HERO_GEAR[gid]; return { id: gid, name: g.name, slot: g.slot, atk: g.atk, tough: g.tough, cost: g.cost }; }),
        bazaar: (function () {
            const today = Math.floor(s.lastTickUnix / 86400);
            const bb = (s.bazaarDay === today && s.bazaarBought) ? s.bazaarBought : {};
            return todaysOffers(new Date(s.lastTickUnix * 1000).getUTCDay()).map(function (o) {
                return { id: o.id, name: o.name, cost: o.cost, reward: o.reward, troops: o.troops, desc: o.desc, limit: o.limit, remaining: Math.max(0, o.limit - (bb[o.id] || 0)) };
            });
        })(),
        dailyAvailable: (s.lastDailyDay || 0) < Math.floor(s.lastTickUnix / 86400),
        dailyStreak: s.dailyStreak || 0,
        dailyNext: dailyReward((s.lastDailyDay || 0) === Math.floor(s.lastTickUnix / 86400) - 1 ? (s.dailyStreak || 0) + 1 : 1),
        zombieKills: s.zombieKills || 0,
        quests: QUESTS.map(function (q) { return { id: q.id, desc: q.desc, done: q.check(s), claimed: (s.questsClaimed || []).indexOf(q.id) >= 0, reward: q.reward }; }),
        dailyQuests: (function () {
            const arr = DAILY_QUESTS.map(function (q) { const prog = (s.daily && (s.daily as any)[q.field]) || 0; return { id: q.id, desc: q.desc, progress: Math.min(prog, q.need), need: q.need, done: prog >= q.need, claimed: (s.daily && s.daily.claimed.indexOf(q.id) >= 0) || false, reward: q.reward }; });
            const bc = dailyBaseClaimed(s);
            arr.push({ id: "dq_bonus", desc: DAILY_ALL_BONUS.desc, progress: bc, need: DAILY_BASE_IDS.length, done: bc >= DAILY_BASE_IDS.length, claimed: (s.daily && s.daily.claimed.indexOf("dq_bonus") >= 0) || false, reward: DAILY_ALL_BONUS.reward });
            return arr;
        })(),
        event: (function () {
            const ev = s.event || { slot: -1, points: 0, claimed: [], daySlot: -1, dayPoints: 0, dayClaimed: [] };
            const slot = ev.slot;
            const et = activeEventType(slot);
            const nextEt = activeEventType(slot + 1);
            return {
                id: et.id, name: et.name, desc: et.desc, spKind: et.spKind,
                points: ev.points, endUnix: (slot + 1) * EVENT_SLOT_SECONDS,
                milestones: EVENT_MILESTONES.map(function (m, i) { return { points: m.points, sp: m.sp, tokens: m.tokens, vip: m.vip, reached: ev.claimed.indexOf(i) >= 0 }; }),
                next: { id: nextEt.id, name: nextEt.name },
                daily: {
                    points: ev.dayPoints,
                    endUnix: (Math.floor(s.lastTickUnix / 86400) + 1) * 86400,
                    milestones: DAILY_CHALLENGE_MILESTONES.map(function (m, i) { return { points: m.points, sp: m.sp, tokens: m.tokens, vip: m.vip, reached: ev.dayClaimed.indexOf(i) >= 0 }; }),
                },
            };
        })(),
        items: Object.keys(ITEMS).map(function (id) {
            const d = ITEMS[id];
            return { id: id, name: d.name, desc: d.desc, kind: d.kind, count: (s.items && s.items[id]) || 0 };
        }).filter(function (it) { return it.count > 0; }),
        labLevel: lab2,
        research: s.research || {},
        researching: researchView,
        researchable: researchList,
        bonuses: {
            prodFood: researchBonus(s, "prod_food"), prodAll: researchBonus(s, "prod_all"),
            atk: researchBonus(s, "atk"), def: researchBonus(s, "def"),
            vsZombie: researchBonus(s, "vs_zombie"), gather: researchBonus(s, "gather"),
            march: researchBonus(s, "march"), trainSpeed: researchBonus(s, "train_speed"), hospital: researchBonus(s, "hospital"),
            loot: researchBonus(s, "loot"), wallDef: researchBonus(s, "wall_def"), energyRegen: researchBonus(s, "energy_regen"),
        },
    };
}

function nowSec(): number { return Math.floor(Date.now() / 1000); }

function rpcGetState(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId;
    if (!userId) throw Error("Auth nötig.");
    const s = loadState(nk, userId, nowSec());
    const _gid = myGroupId(nk, userId);   // Mitgliedsstatus + Allianz-Level autoritativ aktualisieren
    s.inAlliance = !!_gid;
    s.allianceLevel = _gid ? allianceTechLevel(readAllianceData(nk, _gid).techPoints) : 0;
    saveState(nk, userId, s);
    const lbName = s.name || ctx.username || userId;
    try { nk.leaderboardRecordWrite("power", userId, lbName, power(s), 0, {}); } catch (e) { /* optional */ }
    try { nk.leaderboardRecordWrite("kills", userId, lbName, s.zombieKills || 0, 0, {}); } catch (e) { /* optional */ }
    return JSON.stringify(stateView(s));
}

function rpcSetName(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doSetName(s, req.name);
    saveState(nk, userId, s);
    if (!err) {
        // Alten Eintrag löschen und neu schreiben, damit der neue Name sicher übernommen wird
        // (der „best"-Operator würde bei gleichem Score den Usernamen nicht aktualisieren).
        const nm = s.name || ctx.username || userId;
        try { nk.leaderboardRecordDelete("power", userId); } catch (e) { }
        try { nk.leaderboardRecordWrite("power", userId, nm, power(s), 0, {}); } catch (e) { }
        try { nk.leaderboardRecordDelete("kills", userId); } catch (e) { }
        try { nk.leaderboardRecordWrite("kills", userId, nm, s.zombieKills || 0, 0, {}); } catch (e) { }
    }
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doSetName(s: PlayerState, name: string): string | null {
    const n = ("" + (name || "")).trim();
    if (n.length < 3) return "Name zu kurz (min. 3 Zeichen).";
    if (n.length > 16) return "Name zu lang (max. 16 Zeichen).";
    s.name = n;
    return null;
}

// ── S5: Erkundungsort durchsuchen (Cooldown- + HQ-geprüft) → Belohnung ──
function rpcExploreClaim(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const spot = exploreSpotDef(req.spot);
    if (!spot) return JSON.stringify({ error: "Unbekannter Ort." });
    if (hqLevel(s) < spot.unlockHq) return JSON.stringify({ error: "Kommandozentrale Level " + spot.unlockHq + " nötig." });
    const now = s.lastTickUnix;
    const last = (s.explored && s.explored[spot.id]) || 0;
    if (now - last < spot.cooldown) return JSON.stringify({ error: "Ort erst kürzlich durchsucht." });
    grantQuestReward(s, spot.reward);
    if (!s.explored) s.explored = {};
    s.explored[spot.id] = now;
    s.lastBattle = { mode: "explore", spot: spot.id, name: spot.name, reward: spot.reward, at: now };
    pushReport(s, s.lastBattle);
    saveState(nk, userId, s);
    return JSON.stringify(stateView(s));
}

// ── S4: Stadt-Event-Option wählen → Outcome anwenden, Event auflösen ──
function rpcCityEventChoose(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    if (!s.cityEvent) return JSON.stringify({ error: "Kein aktives Ereignis." });
    const def = cityEventDef(s.cityEvent.id);
    if (!def) { s.cityEvent = null; s.lastCityEventUnix = s.lastTickUnix; saveState(nk, userId, s); return JSON.stringify(stateView(s)); }
    const ci = parseInt(req.choice, 10);
    if (isNaN(ci) || ci < 0 || ci >= def.choices.length) return JSON.stringify({ error: "Ungültige Wahl." });
    const err = applyCityOutcome(s, def.choices[ci].outcome);
    if (err) return JSON.stringify({ error: err });
    s.cityEvent = null; s.lastCityEventUnix = s.lastTickUnix;
    saveState(nk, userId, s);
    return JSON.stringify(stateView(s));
}

// ── S3: aktuelle Story-Quest abholen (wenn erfüllt) → nächste freischalten ──
function rpcStoryClaim(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const s = loadState(nk, userId, nowSec());
    const idx = s.storyQuest || 0;
    const q = storyQuestDef(idx);
    if (!q) return JSON.stringify({ error: "Story bereits abgeschlossen." });
    if (!q.check(s)) return JSON.stringify({ error: "Aufgabe noch nicht erfüllt." });
    grantQuestReward(s, q.reward);
    s.storyQuest = idx + 1;
    saveState(nk, userId, s);
    return JSON.stringify(stateView(s));
}

// ── D3: Dialog starten (Startknoten des NPCs, Bedingungen server-seitig gefiltert) ──
function rpcDialogueGet(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    saveState(nk, userId, s);   // accrue-Fortschritt sichern
    const v = dialogueView(s, req.npc, "start");
    if (!v) return JSON.stringify({ error: "Dieser NPC hat nichts zu besprechen." });
    return JSON.stringify(v);
}

// ── D3: Dialog-Option wählen → Folgeknoten ODER Aktion (open:*/reward:*/end) ──
function rpcDialogueChoose(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const node = dialogueNode(req.npc, req.node);
    if (!node) return JSON.stringify({ error: "Unbekannter Dialogknoten." });
    const oi = parseInt(req.option, 10);
    if (isNaN(oi) || oi < 0 || oi >= node.options.length) return JSON.stringify({ error: "Ungültige Option." });
    const opt = node.options[oi];
    if (opt.cond && !opt.cond(s)) return JSON.stringify({ error: "Option nicht verfügbar." });
    if (opt.action) {
        if (opt.action.indexOf("reward:") === 0) {
            const rid = opt.action.substring(7);
            const rdef = DIALOGUE_REWARDS[rid];
            if (!rdef) return JSON.stringify({ error: "Unbekannte Belohnung." });
            if (s.dialogueFlags[rid]) return JSON.stringify({ error: "Bereits erhalten." });
            s.dialogueFlags[rid] = true;
            if (rdef.morale) s.morale = Math.max(0, Math.min(100, (s.morale === undefined ? 50 : s.morale) + rdef.morale));
            grantQuestReward(s, rdef);
            saveState(nk, userId, s);
            return JSON.stringify({ action: "end", rewarded: rid, state: stateView(s) });
        }
        saveState(nk, userId, s);
        return JSON.stringify({ action: opt.action });   // open:<panel> | end → Client handhabt
    }
    saveState(nk, userId, s);
    const v = dialogueView(s, req.npc, opt.next || "start");
    if (!v) return JSON.stringify({ error: "Dialog-Ende." });
    return JSON.stringify(v);
}

// ── D2: nächsten Helden-Skill freischalten (kostet Splitter, braucht Helden-Level) ──
function rpcHeroSkill(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const h = HEROES[req.hero]; if (!h) return JSON.stringify({ error: "Unbekannter Held." });
    const st = s.heroes && s.heroes[req.hero];
    if (!st || !st.owned) return JSON.stringify({ error: "Held noch nicht rekrutiert." });
    const cur = st.skillTier || 0;
    const defs = heroSkillDefs(req.hero);
    if (cur >= defs.length) return JSON.stringify({ error: "Alle Fähigkeiten bereits freigeschaltet." });
    const next = defs[cur];
    if ((st.level || 1) < next.reqLevel) return JSON.stringify({ error: "Held muss Stufe " + next.reqLevel + " erreichen." });
    if ((s.heroShards || 0) < next.cost) return JSON.stringify({ error: "Nicht genug Helden-Splitter." });
    s.heroShards = (s.heroShards || 0) - next.cost;
    st.skillTier = cur + 1;
    saveState(nk, userId, s);
    return JSON.stringify(stateView(s));
}

// ── S7: Helden-Ausrüstung craften/anlegen (kostet Tokens) ──
function rpcHeroEquip(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const h = HEROES[req.hero]; if (!h) return JSON.stringify({ error: "Unbekannter Held." });
    const st = s.heroes && s.heroes[req.hero];
    if (!st || !st.owned) return JSON.stringify({ error: "Held noch nicht rekrutiert." });
    const g = HERO_GEAR[req.gear]; if (!g) return JSON.stringify({ error: "Unbekannte Ausrüstung." });
    if ((s.tokens || 0) < g.cost) return JSON.stringify({ error: "Nicht genug Tokens." });
    s.tokens = (s.tokens || 0) - g.cost;
    if (!st.equip) st.equip = {};
    st.equip[g.slot] = req.gear;   // ersetzt evtl. vorhandenes Teil desselben Slots
    saveState(nk, userId, s);
    return JSON.stringify(stateView(s));
}

// ── S2: Kampagnen-Boss angreifen (immer das aktuelle Kapitel) ──
function rpcCampaignAttack(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const s = loadState(nk, userId, nowSec());
    const now = s.lastTickUnix;
    const idx = (s.campaign && s.campaign.chapter) || 0;
    const ch = campaignChapterDef(idx);
    if (!ch) return JSON.stringify({ error: "Kampagne bereits abgeschlossen." });
    if (hqLevel(s) < ch.unlockHq) return JSON.stringify({ error: "Kommandozentrale Level " + ch.unlockHq + " nötig." });
    if ((s.energy || 0) < CAMPAIGN_ENERGY) return JSON.stringify({ error: "Nicht genug Energie." });
    let total = 0; for (const tp in s.troops) total += s.troops[tp] || 0;
    if (total <= 0) return JSON.stringify({ error: "Keine Truppen für den Angriff." });

    const fac = FACTIONS[ch.faction];
    s.energy = (s.energy || 0) - CAMPAIGN_ENERGY;
    const army: { [t: string]: number } = {}; for (const tp in s.troops) if (s.troops[tp] > 0) army[tp] = s.troops[tp];
    const rep = resolveBattle(s, army, ch.bossLevel, now, "base", fac.statMult);

    // Verluste: Überlebende bleiben aktiv, Verwundete ins Lazarett (bis Kapazität), Rest gefallen.
    for (const tp in s.troops) s.troops[tp] = rep.survivors[tp] || 0;
    const hcap = effectiveHospitalCap(s);
    let woundedNow = 0; for (const tp in s.wounded) woundedNow += s.wounded[tp] || 0;
    let space = Math.max(0, hcap - woundedNow);
    for (const tp in rep.wounded) { let w = rep.wounded[tp]; if (w > space) w = space; space -= w; s.wounded[tp] = (s.wounded[tp] || 0) + w; }

    let scaledLoot = emptyRes();
    if (rep.win) {
        const vm = fac.lootMult * (1 + vipLootBonus(vipLevel(s.vipPoints)) + researchBonus(s, "loot"));
        scaledLoot = { food: Math.round(rep.loot.food * vm), wood: Math.round(rep.loot.wood * vm), steel: Math.round(rep.loot.steel * vm), fuel: Math.round(rep.loot.fuel * vm), gold: Math.round((rep.loot.gold || 0) * vm) };
        s.resources.food += scaledLoot.food; s.resources.wood += scaledLoot.wood; s.resources.steel += scaledLoot.steel; s.resources.fuel += scaledLoot.fuel; s.resources.gold += scaledLoot.gold;
        grantQuestReward(s, ch.reward);             // Tokens/Speedup/VIP/Items/Rohstoffe des Kapitels
        s.campaign.chapter = idx + 1;               // nächstes Kapitel freischalten
        addEvent(s, "raid", ch.bossLevel, 0, now);  // Event-/Tages-Challenge-Fortschritt
    }
    const report = { mode: "campaign", chapter: ch.id, faction: ch.faction, factionName: fac.name, win: rep.win, level: ch.bossLevel, dead: rep.dead, woundedTotal: rep.woundedTotal, loot: scaledLoot, reward: rep.win ? ch.reward : null, at: now };
    s.lastBattle = report; pushReport(s, report);
    saveState(nk, userId, s);
    return JSON.stringify(stateView(s));
}

function rpcLeaderboard(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const board = (req.board === "kills") ? "kills" : "power";
    let top: any[] = [];
    let me: any = null;
    try {
        const res = nk.leaderboardRecordsList(board, [], 20);
        top = (res.records || []).map(function (r) {
            return { rank: r.rank, username: r.username, score: r.score, me: r.ownerId === userId, userId: r.ownerId };   // userId zum Anvisieren (PvP)
        });
        for (let i = 0; i < top.length; i++) if (top[i].me) me = { rank: top[i].rank, score: top[i].score };   // korrekter Rang aus Top-Liste
        if (!me) {   // außerhalb der Top 20: Owner-Query (Rang ggf. approximativ)
            const own = nk.leaderboardRecordsList(board, [userId], 1);
            const rec = (own.ownerRecords && own.ownerRecords.length ? own.ownerRecords[0] : null);
            if (rec) me = { rank: rec.rank, score: rec.score };
        }
    } catch (e) { /* leer, falls noch keine Einträge */ }
    return JSON.stringify({ board: board, top: top, me: me });
}

function rpcUpgrade(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId;
    if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doUpgrade(s, req.buildingId);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doUpgrade(s: PlayerState, id: number): string | null {
    if (id === undefined || id < 0 || id >= s.buildings.length) return "Gebäude existiert nicht.";
    const b = s.buildings[id];
    if (b.finishUnix > 0) return "Baut bereits.";
    const def = BUILDINGS[b.type];
    if (b.level >= def.maxLevel) return "Maximales Level erreicht.";
    if (b.type !== "Headquarters" && b.level >= hqLevel(s)) return "Kommandozentrale zuerst ausbauen.";
    if (activeBuilds(s) >= buildQueueSlots(vipLevel(s.vipPoints))) return "Alle Bauschlangen belegt (VIP 5 schaltet eine zweite frei).";
    const target = b.level + 1;
    const cost = upgradeCost(b.type, target);
    if (!covers(s.resources, cost)) return "Nicht genug Rohstoffe.";
    subtractRes(s.resources, cost);
    b.finishUnix = s.lastTickUnix + Math.round(upgradeSeconds(b.type, target) * (1 - vipSpeedBonus(vipLevel(s.vipPoints))) * (1 - allianceBuildSpeed(s)) * (1 - rookieSpeedBonus(s, s.lastTickUnix)));
    return null;
}

function rpcUpgradeWall(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const s = loadState(nk, userId, nowSec());
    const err = doUpgradeWall(s);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

// Außenmauer ausbauen (getimt, belegt eine Bauschlange – wie ein Gebäude).
function doUpgradeWall(s: PlayerState): string | null {
    const lvl = s.wallLevel || 1;
    if ((s.wallFinishUnix || 0) > 0) return "Mauer wird bereits ausgebaut.";
    if (lvl >= BUILDINGS["Wall"].maxLevel) return "Maximales Mauer-Level erreicht.";
    if (lvl >= hqLevel(s)) return "Kommandozentrale zuerst ausbauen.";
    if (activeBuilds(s) >= buildQueueSlots(vipLevel(s.vipPoints))) return "Alle Bauschlangen belegt (VIP 5 schaltet eine zweite frei).";
    const cost = upgradeCost("Wall", lvl + 1);
    if (!covers(s.resources, cost)) return "Nicht genug Rohstoffe.";
    subtractRes(s.resources, cost);
    s.wallFinishUnix = s.lastTickUnix + Math.round(upgradeSeconds("Wall", lvl + 1) * (1 - vipSpeedBonus(vipLevel(s.vipPoints))) * (1 - allianceBuildSpeed(s)) * (1 - rookieSpeedBonus(s, s.lastTickUnix)));
    return null;
}

function rpcTrain(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId;
    if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doTrain(s, req.type, req.count, req.tier);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doTrain(s: PlayerState, type: string, count: number, tier?: number): string | null {
    const cls = troopClassOf(type);   // Client schickt die Klasse (Infantry/Shooter/Vehicle)
    const c = TROOP_CLASSES[cls];
    if (!c) return "Unbekannte Einheit.";
    const blvl = levelOf(s, c.building);
    if (blvl <= 0) return "Baue zuerst " + BUILDINGS[c.building].name + ".";
    const maxT = maxTroopTier(blvl);
    let useT = maxT;
    if (typeof tier === "number" && tier >= 1 && tier <= maxT) useT = Math.floor(tier);   // gewähltes Tier (falls freigeschaltet)
    const key = troopKey(cls, useT);
    const def = troopDef(key)!;
    if (s.training) return "Ausbildung bereits aktiv.";
    count = Math.floor(count);
    if (count <= 0) return "Ungültige Anzahl.";
    const cap = effectiveTrainCap(s, blvl);
    if (count > cap) return "Höchstens " + cap + " pro Charge.";
    const cost = trainCost(key, count);
    if (!covers(s.resources, cost)) return "Nicht genug Rohstoffe.";
    subtractRes(s.resources, cost);
    s.training = { type: key, count: count, finishUnix: s.lastTickUnix + Math.round(def.secondsPerUnit * count * (1 - vipSpeedBonus(vipLevel(s.vipPoints))) * (1 - researchBonus(s, "train_speed")) * (1 - allianceBuildSpeed(s)) * (1 - rookieSpeedBonus(s, s.lastTickUnix)) * (1 - houseTrainSpeed(s))) };   // Drillmethoden + Allianz + Neuling-Boost + Wohnhäuser
    if (s.daily) s.daily.trains++;   // Tagesmission
    return null;
}

// Beförderbare Truppen einer Klasse (Tier < Max) + Aufwertungskosten (Delta zum Ziel-Tier).
function promotableForClass(s: PlayerState, cls: string): { count: number; cost: ResBundle; targetTier: number; moving: { [k: string]: number } } {
    const c = TROOP_CLASSES[cls];
    const target = c ? maxTroopTier(levelOf(s, c.building)) : 0;
    const cost = emptyRes(); const moving: { [k: string]: number } = {}; let count = 0;
    if (c && target > 0) {
        const targetCost = troopDef(troopKey(cls, target))!.costPerUnit;
        for (const tp in s.troops) {
            if (troopClassOf(tp) !== cls || troopTierOf(tp) >= target || s.troops[tp] <= 0) continue;
            const n = s.troops[tp]; const oc = troopDef(tp)!.costPerUnit;
            cost.food += Math.max(0, targetCost.food - oc.food) * n;
            cost.wood += Math.max(0, targetCost.wood - oc.wood) * n;
            cost.steel += Math.max(0, targetCost.steel - oc.steel) * n;
            cost.fuel += Math.max(0, targetCost.fuel - oc.fuel) * n;
            moving[tp] = n; count += n;
        }
    }
    return { count: count, cost: cost, targetTier: target, moving: moving };
}

function rpcPromoteTroops(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doPromoteTroops(s, req.cls);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

// Alle niedrigeren Tier-Truppen einer Klasse auf das aktuelle Max-Tier hochstufen (Delta-Kosten, sofort).
function doPromoteTroops(s: PlayerState, cls: string): string | null {
    if (!TROOP_CLASSES[cls]) return "Unbekannte Klasse.";
    const info = promotableForClass(s, cls);
    if (info.targetTier <= 0) return "Baue zuerst das passende Gebäude.";
    if (info.count <= 0) return "Keine beförderbaren Truppen.";
    if (!covers(s.resources, info.cost)) return "Nicht genug Rohstoffe zum Befördern.";
    subtractRes(s.resources, info.cost);
    for (const tp in info.moving) s.troops[tp] -= info.moving[tp];
    const targetKey = troopKey(cls, info.targetTier);
    s.troops[targetKey] = (s.troops[targetKey] || 0) + info.count;
    return null;
}

function rpcAttack(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId;
    if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doDispatch(s, req.level, req.target, req.fraction, req.classes);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

// Marsch-Zusammenstellung: Anteil (0<f≤1) der Heimtruppen auswählen (bewahrt Komposition, Rest bleibt als Garnison).
// Zieht die gewählten Truppen aus s.troops ab und gibt die Marsch-Armee zurück (null = keine Truppen gewählt).
function selectMarchArmy(s: PlayerState, fraction?: number, classes?: string[]): { [t: string]: number } | null {
    let f = (typeof fraction === "number" && fraction > 0 && fraction <= 1) ? fraction : 1;
    const useClass = classes && classes.length > 0 && classes.length < 3;   // nur filtern, wenn eine echte Teilauswahl
    const army: { [t: string]: number } = {}; let total = 0;
    for (const tp in s.troops) {
        if (useClass && (classes as string[]).indexOf(troopClassOf(tp)) < 0) continue;   // nur gewählte Klassen
        let n = f >= 1 ? s.troops[tp] : Math.round(s.troops[tp] * f);
        if (n > s.troops[tp]) n = s.troops[tp];
        if (n > 0) { army[tp] = n; total += n; }
    }
    if (total <= 0) return null;
    for (const tp in army) s.troops[tp] -= army[tp];
    return army;
}

// Armee losschicken: Kampf bei Ankunft. target: "zombie" (Standard) | "base" (NPC-Raid). fraction = Marschanteil, classes = Truppenauswahl.
function doDispatch(s: PlayerState, level: number, target?: string, fraction?: number, classes?: string[]): string | null {
    level = Math.floor(level) || 1;
    if (level < 1) level = 1;
    if (s.expedition) return "Deine Armee ist bereits unterwegs.";
    if ((s.energy || 0) < ATTACK_ENERGY_COST) return "Nicht genug Energie (" + ATTACK_ENERGY_COST + " nötig, regeneriert über Zeit).";
    let total = 0;
    for (const tp in s.troops) total += s.troops[tp];
    if (total <= 0) return "Keine Truppen – bilde zuerst welche aus.";
    const army = selectMarchArmy(s, fraction, classes);
    if (!army) return "Keine passenden Truppen für den Marsch gewählt.";
    s.energy -= ATTACK_ENERGY_COST;
    const m = Math.round(marchSeconds(level) * (1 - heroMarchBonus(s, s.lastTickUnix)) * (1 - researchBonus(s, "march")));   // Zombie-Jäger + Marschbefehl-Forschung
    s.expedition = { level: level, army: army, departUnix: s.lastTickUnix, arriveUnix: s.lastTickUnix + m, returnUnix: s.lastTickUnix + 2 * m, phase: "outbound", report: null, mode: "combat", target: target === "base" ? "base" : "zombie" };
    return null;
}

function rpcGather(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = gatherWorldResource(nk, userId, s, req.nodeId, req.fraction);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

// Truppen zum Ressourcenfeld schicken: marschieren, sammeln (Tragkapazität), verlustfrei zurück. fraction = Marschanteil.
function doGather(s: PlayerState, resKey: string, tier: number, fraction?: number): string | null {
    if (s.expedition) return "Deine Armee ist bereits unterwegs.";
    if (["food", "wood", "steel", "fuel"].indexOf(resKey) < 0) return "Unbekannte Ressource.";
    let total = 0;
    for (const tp in s.troops) total += s.troops[tp];
    if (total <= 0) return "Keine Truppen – bilde zuerst welche aus.";
    tier = Math.max(1, Math.floor(tier) || 1);
    const army = selectMarchArmy(s, fraction);
    if (!army) return "Keine Truppen für den Marsch gewählt.";
    let cap = 0;
    for (const tp in army) cap += carryCapacity(tp) * army[tp];
    const amount = Math.round(cap * (1 + tier * 0.2) * (1 + researchBonus(s, "gather")));   // Tragkraft-Forschung
    const m = Math.round(marchSeconds(tier * 2) * (1 - heroMarchBonus(s, s.lastTickUnix)) * (1 - researchBonus(s, "march")));
    const gTime = gatherSeconds(amount);   // proportional zur Menge (Raten-Deckel)
    s.expedition = { mode: "gather", resType: resKey, gatherAmount: amount, level: tier, army: army, departUnix: s.lastTickUnix, arriveUnix: s.lastTickUnix + m, returnUnix: s.lastTickUnix + 2 * m + gTime, phase: "outbound", report: null };
    return null;
}

function rpcHeroRecruit(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doHeroRecruit(s, req.id);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doHeroRecruit(s: PlayerState, id: string): string | null {
    const h = HEROES[id]; if (!h) return "Unbekannter Held.";
    if (!s.heroes[id]) s.heroes[id] = { owned: false, buffUntil: 0, cooldownUntil: 0, level: 1 };
    if (s.heroes[id].owned) return "Bereits rekrutiert.";
    if ((s.tokens || 0) < h.cost) return "Nicht genug Tokens (" + h.cost + " nötig).";
    s.tokens -= h.cost;
    s.heroes[id].owned = true;
    s.heroes[id].level = 1;
    return null;
}

function rpcHeroUpgrade(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doHeroUpgrade(s, req.id);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doHeroUpgrade(s: PlayerState, id: string): string | null {
    const h = HEROES[id]; if (!h) return "Unbekannter Held.";
    const st = s.heroes[id];
    if (!st || !st.owned) return "Held nicht rekrutiert.";
    const cur = st.level || 1;
    if (cur >= HERO_MAX_LEVEL) return "Maximale Stufe erreicht.";
    const cost = heroUpgradeCost(id, cur + 1);
    if ((s.tokens || 0) < cost) return "Nicht genug Tokens (" + cost + " nötig).";
    s.tokens -= cost;
    st.level = cur + 1;
    return null;
}

function rpcHeroAbility(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doHeroAbility(s, req.id);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doHeroAbility(s: PlayerState, id: string): string | null {
    const h = HEROES[id]; if (!h) return "Unbekannter Held.";
    const st = s.heroes[id];
    if (!st || !st.owned) return "Held nicht rekrutiert.";
    const now = s.lastTickUnix;
    if (st.cooldownUntil > now) return "Fähigkeit lädt noch.";
    st.buffUntil = now + HERO_ABILITY_SECONDS;
    st.cooldownUntil = now + HERO_COOLDOWN_SECONDS;
    return null;
}

function rpcSpeedup(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId;
    if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doSpeedup(s, req.kind, req.id);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

// Beschleunigt Bau / Ausbildung / Forschung / Expedition: gratis unter 5 min, sonst Tokens.
function doSpeedup(s: PlayerState, kind: string, id: number): string | null {
    const now = s.lastTickUnix;
    let finish = 0;
    if (kind === "build") {
        if (id === undefined || id < 0 || id >= s.buildings.length) return "Gebäude existiert nicht.";
        finish = s.buildings[id].finishUnix;
    } else if (kind === "train") {
        finish = s.training ? s.training.finishUnix : 0;
    } else if (kind === "research") {
        finish = s.researching ? s.researching.finishUnix : 0;
    } else if (kind === "wall") {
        finish = s.wallFinishUnix || 0;
    } else if (kind === "expedition") {
        if (!s.expedition) return "Keine Expedition unterwegs.";
        finish = s.expedition.phase === "outbound" ? s.expedition.arriveUnix : s.expedition.returnUnix;
    } else return "Unbekannt.";
    if (finish <= 0) return "Nichts zu beschleunigen.";
    const rem = finish - now;
    if (rem <= 0) return "Schon fertig.";
    const freeSkip = vipFreeSkipSeconds(vipLevel(s.vipPoints));
    let complete = false;
    if (rem <= freeSkip) {
        complete = true;   // innerhalb des Gratis-Fensters
    } else {
        const remMin = Math.ceil(rem / 60);
        // Kategorie-Topf je Aufgabe (LEWZ-artig) – Expedition nutzt nur General.
        const catKey = kind === "build" ? "speedupBuild" : kind === "train" ? "speedupTrain" : kind === "research" ? "speedupResearch" : "";
        const catHave = catKey ? ((s as any)[catKey] || 0) : 0;
        const genHave = s.speedupMinutes || 0;
        const totalMin = catHave + genHave;
        if (totalMin >= remMin) {                                   // reicht ohne Tokens: erst Kategorie, dann General
            let need = remMin;
            const useCat = Math.min(catHave, need); if (catKey) (s as any)[catKey] = catHave - useCat; need -= useCat;
            s.speedupMinutes = genHave - need;
            complete = true;
        } else if ((s.tokens || 0) >= remMin - totalMin) {          // Kategorie + General + Tokens
            if (catKey) (s as any)[catKey] = 0;
            s.speedupMinutes = 0;
            s.tokens -= (remMin - totalMin);
            complete = true;
        } else if (totalMin > 0) {                                  // TEIL: alle passenden Minuten anwenden, Timer läuft weiter
            const shift = totalMin * 60;
            if (catKey) (s as any)[catKey] = 0;
            s.speedupMinutes = 0;
            if (kind === "build") s.buildings[id].finishUnix -= shift;
            else if (kind === "train") s.training!.finishUnix -= shift;
            else if (kind === "research") s.researching!.finishUnix -= shift;
            else if (kind === "wall") s.wallFinishUnix -= shift;
            else { s.expedition!.arriveUnix -= shift; s.expedition!.returnUnix -= shift; }
            return null;
        } else return "Keine passenden Speedups oder Tokens vorhanden.";
    }

    if (complete) {
        if (kind === "build") s.buildings[id].finishUnix = now - 1;
        else if (kind === "train") s.training!.finishUnix = now - 1;
        else if (kind === "research") s.researching!.finishUnix = now - 1;
        else if (kind === "wall") s.wallFinishUnix = now - 1;
        else if (kind === "expedition") { s.expedition!.arriveUnix = now - 1; s.expedition!.returnUnix = now - 1; }
    }

    accrue(s, s.lastTickUnix);   // sofort abschließen
    return null;
}

function rpcUseItem(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = useItem(s, req.id);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function rpcHeal(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId;
    if (!userId) throw Error("Auth nötig.");
    const s = loadState(nk, userId, nowSec());
    const err = doHeal(s);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

// Alle Verwundeten für 50 % der Ausbildungskosten heilen (zurück in die Truppen).
function doHeal(s: PlayerState): string | null {
    let any = false, food = 0, wood = 0, steel = 0, fuel = 0;
    for (const tp in s.wounded) {
        const n = s.wounded[tp]; if (n <= 0) continue;
        any = true;
        const c = trainCost(tp, n);
        food += c.food * 0.5; wood += c.wood * 0.5; steel += c.steel * 0.5; fuel += c.fuel * 0.5;
    }
    if (!any) return "Keine Verwundeten.";
    const cost = { food: Math.round(food), wood: Math.round(wood), steel: Math.round(steel), fuel: Math.round(fuel), gold: 0 };
    if (!covers(s.resources, cost)) return "Nicht genug Rohstoffe zum Heilen.";
    subtractRes(s.resources, cost);
    for (const tp in s.wounded) { s.troops[tp] = (s.troops[tp] || 0) + s.wounded[tp]; s.wounded[tp] = 0; }
    return null;
}

function rpcResearch(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId;
    if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doResearch(s, req.id);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doResearch(s: PlayerState, id: string): string | null {
    const def = RESEARCH[id];
    if (!def) return "Unbekannte Forschung.";
    const lab = levelOf(s, "ResearchLab");
    if (lab <= 0) return "Baue zuerst ein Labor (ab HQ 6).";
    if (lab < def.unlockLab) return "Labor auf Level " + def.unlockLab + " ausbauen.";
    if (s.researching) return "Labor forscht bereits.";
    const cur = (s.research && s.research[id]) || 0;
    if (cur >= def.maxLevel) return "Maximale Stufe erreicht.";
    if (otherDoctrineChosen(s, id)) return "Du hast bereits eine andere Doktrin gewählt (unwiderruflich).";   // S8
    const target = cur + 1;
    const cost = researchCost(id, target);
    if (!covers(s.resources, cost)) return "Nicht genug Rohstoffe.";
    subtractRes(s.resources, cost);
    s.researching = { id: id, finishUnix: s.lastTickUnix + researchSeconds(id, target) };
    return null;
}

function rpcClaimDaily(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const s = loadState(nk, userId, nowSec());
    const err = doClaimDaily(s);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doClaimDaily(s: PlayerState): string | null {
    const today = Math.floor(s.lastTickUnix / 86400);
    if ((s.lastDailyDay || 0) >= today) return "Tagesbonus heute schon abgeholt.";
    s.dailyStreak = ((s.lastDailyDay || 0) === today - 1) ? (s.dailyStreak || 0) + 1 : 1;
    s.lastDailyDay = today;
    const r = dailyReward(s.dailyStreak);
    s.tokens = (s.tokens || 0) + r.tokens;
    s.resources.food += r.food; s.resources.wood += r.wood; s.resources.steel += r.steel; s.resources.fuel += r.fuel;
    if (r.speedup) s.speedupMinutes = (s.speedupMinutes || 0) + r.speedup;   // Tag-7-Meilenstein
    s.vipPoints = (s.vipPoints || 0) + 50 + s.dailyStreak * 10;   // VIP-Punkte aus dem Tagesevent
    return null;
}

function rpcClaimVipChest(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const s = loadState(nk, userId, nowSec());
    const err = doClaimVipChest(s);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doClaimVipChest(s: PlayerState): string | null {
    const today = Math.floor(s.lastTickUnix / 86400);
    if ((s.lastVipChestDay || 0) >= today) return "VIP-Tagestruhe heute schon geöffnet.";
    s.lastVipChestDay = today;
    const r = vipChestReward(vipLevel(s.vipPoints));
    s.tokens = (s.tokens || 0) + r.tokens;
    s.speedupMinutes = (s.speedupMinutes || 0) + r.speedup;
    s.resources.food += r.food; s.resources.wood += r.wood; s.resources.steel += r.steel; s.resources.fuel += r.fuel;
    return null;
}

function rpcQuestClaim(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doQuestClaim(s, req.id);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doQuestClaim(s: PlayerState, id: string): string | null {
    let q: any = null;
    for (let i = 0; i < QUESTS.length; i++) if (QUESTS[i].id === id) q = QUESTS[i];
    if (!q) return "Unbekannte Aufgabe.";
    if (!s.questsClaimed) s.questsClaimed = [];
    if (s.questsClaimed.indexOf(id) >= 0) return "Bereits abgeholt.";
    if (!q.check(s)) return "Aufgabe noch nicht erfüllt.";
    grantQuestReward(s, q.reward);
    s.questsClaimed.push(id);
    return null;
}

function rpcDailyQuestClaim(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doDailyQuestClaim(s, req.id);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doDailyQuestClaim(s: PlayerState, id: string): string | null {
    if (id === "dq_bonus") {
        if (!s.daily) return "Nicht verfügbar.";
        if (s.daily.claimed.indexOf("dq_bonus") >= 0) return "Heute bereits abgeholt.";
        if (dailyBaseClaimed(s) < DAILY_BASE_IDS.length) return "Erst alle Tagesmissionen abholen.";
        grantQuestReward(s, DAILY_ALL_BONUS.reward);
        s.daily.claimed.push("dq_bonus");
        return null;
    }
    let q: any = null;
    for (let i = 0; i < DAILY_QUESTS.length; i++) if (DAILY_QUESTS[i].id === id) q = DAILY_QUESTS[i];
    if (!q) return "Unbekannte Tagesmission.";
    if (!s.daily) return "Nicht verfügbar.";
    if (s.daily.claimed.indexOf(id) >= 0) return "Heute bereits abgeholt.";
    const prog = (s.daily as any)[q.field] || 0;
    if (prog < q.need) return "Noch nicht erfüllt (" + prog + "/" + q.need + ").";
    grantQuestReward(s, q.reward);
    s.daily.claimed.push(id);
    return null;
}

function rpcBazaarBuy(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId;
    if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doBuy(s, req.id);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doBuy(s: PlayerState, offerId: string): string | null {
    const dow = new Date(s.lastTickUnix * 1000).getUTCDay();
    const offers = todaysOffers(dow);
    let offer: BazaarOffer | null = null;
    for (let i = 0; i < offers.length; i++) if (offers[i].id === offerId) offer = offers[i];
    if (!offer) return "Angebot heute nicht verfügbar.";
    const today = Math.floor(s.lastTickUnix / 86400);
    if (s.bazaarDay !== today) { s.bazaarBought = {}; s.bazaarDay = today; }   // täglicher Vorrat-Reset
    const bought = s.bazaarBought[offerId] || 0;
    if (bought >= offer.limit) return "Heute ausverkauft (Limit " + offer.limit + "/Tag).";
    if ((s.tokens || 0) < offer.cost) return "Nicht genug Event-Tokens.";
    s.tokens -= offer.cost;
    const r = offer.reward;
    s.resources.food += r.food || 0; s.resources.wood += r.wood || 0;
    s.resources.steel += r.steel || 0; s.resources.fuel += r.fuel || 0; s.resources.gold += r.gold || 0;
    if (offer.troops) for (const t in offer.troops) s.troops[t] = (s.troops[t] || 0) + offer.troops[t];
    s.bazaarBought[offerId] = bought + 1;
    return null;
}

// ── Allianzen (Nakama Groups) ──
// Gemeinsame Allianz-Daten (Tech-Punkte) in einem system-owned Storage-Objekt (nur Server schreibt).
const ALLIANCE_OWNER = "00000000-0000-0000-0000-000000000000";
function readAllianceData(nk: nkruntime.Nakama, gid: string): any {
    const objs = nk.storageRead([{ collection: "alliance", key: gid, userId: ALLIANCE_OWNER }]);
    if (objs.length && objs[0].value) return objs[0].value;
    return { techPoints: 0 };
}
function writeAllianceData(nk: nkruntime.Nakama, gid: string, data: any): void {
    nk.storageWrite([{ collection: "alliance", key: gid, userId: ALLIANCE_OWNER, value: data, permissionRead: 2, permissionWrite: 0 }]);
}

function rpcAllianceDonate(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const gid = myGroupId(nk, userId);
    if (!gid) return JSON.stringify({ error: "Du bist in keiner Allianz." });
    const s = loadState(nk, userId, nowSec());
    if (!covers(s.resources, ALLIANCE_DONATE_COST)) return JSON.stringify({ error: "Nicht genug Rohstoffe (5000 Nahrung + 5000 Material)." });
    subtractRes(s.resources, ALLIANCE_DONATE_COST);
    const data = readAllianceData(nk, gid);
    data.techPoints = (data.techPoints || 0) + ALLIANCE_DONATE_POINTS;
    writeAllianceData(nk, gid, data);
    s.allianceLevel = allianceTechLevel(data.techPoints);
    saveState(nk, userId, s);
    return JSON.stringify(stateView(s));
}

function myGroupId(nk: nkruntime.Nakama, userId: string): string | null {
    let cursor: string | undefined;
    do {
        const res = nk.userGroupsList(userId, 100, undefined, cursor);
        const groups = res.userGroups || [];
        for (let i = 0; i < groups.length; i++) {
            const member = groups[i];
            if (typeof member.state === "number" && member.state >= 0 && member.state <= 2 && member.group) return member.group.id;
        }
        cursor = res.cursor;
    } while (cursor);
    return null;
}

function rpcAllianceCreate(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const name = ("" + (req.name || "")).trim();
    if (name.length < 3) return JSON.stringify({ error: "Name zu kurz (min. 3 Zeichen)." });
    if (myGroupId(nk, userId)) return JSON.stringify({ error: "Du bist bereits in einer Allianz." });
    try {
        const g = nk.groupCreate(userId, name, userId, "de", "Überlebenden-Allianz", null, true, {}, 100);
        return JSON.stringify({ ok: true, group: { id: g.id, name: g.name, members: g.edgeCount, maxCount: g.maxCount } });
    } catch (e) { return JSON.stringify({ error: "Erstellen fehlgeschlagen: " + (e as Error).message }); }
}

function rpcAllianceList(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const res = nk.groupsList(undefined, undefined, true, undefined, 20);
    const groups = (res.groups || []).map(function (g) { return { id: g.id, name: g.name, members: g.edgeCount, maxCount: g.maxCount }; });
    return JSON.stringify({ groups: groups, myGroupId: myGroupId(nk, userId) });
}

function rpcAllianceJoin(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const username = ctx.username || userId;
    const req = JSON.parse(payload || "{}");
    if (!req.groupId) return JSON.stringify({ error: "Keine Allianz gewählt." });
    if (myGroupId(nk, userId)) return JSON.stringify({ error: "Du bist bereits in einer Allianz." });
    try { nk.groupUserJoin(req.groupId, userId, username); return JSON.stringify({ ok: true }); }
    catch (e) { return JSON.stringify({ error: "Beitritt fehlgeschlagen: " + (e as Error).message }); }
}

function rpcAllianceLeave(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const username = ctx.username || userId;
    const gid = myGroupId(nk, userId);
    if (!gid) return JSON.stringify({ error: "Du bist in keiner Allianz." });
    try { nk.groupUserLeave(gid, userId, username); return JSON.stringify({ ok: true }); }
    catch (e) { return JSON.stringify({ error: "Verlassen fehlgeschlagen: " + (e as Error).message }); }
}

function rpcAllianceHelp(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const targetId = req.userId;
    if (!targetId) return JSON.stringify({ error: "Kein Ziel gewählt." });
    if (targetId === userId) return JSON.stringify({ error: "Du kannst dir nicht selbst helfen." });
    const myGid = myGroupId(nk, userId);
    if (!myGid) return JSON.stringify({ error: "Du bist in keiner Allianz." });
    if (myGroupId(nk, targetId) !== myGid) return JSON.stringify({ error: "Nicht in deiner Allianz." });
    const s = loadState(nk, targetId, nowSec());
    let helped = false;
    for (let i = 0; i < s.buildings.length; i++) {
        const b = s.buildings[i];
        if (b.finishUnix > s.lastTickUnix && (b.helps || 0) < HELP_MAX_PER_BUILD) {
            b.finishUnix = Math.max(s.lastTickUnix - 1, b.finishUnix - HELP_SECONDS);   // 2 min schneller (ggf. sofort fertig)
            b.helps = (b.helps || 0) + 1;
            helped = true;
            break;
        }
    }
    if (!helped) return JSON.stringify({ error: "Keine hilfebedürftige Baustelle." });
    saveState(nk, targetId, s);
    return JSON.stringify({ ok: true });
}

// LEWZ-QoL: mit einem Tap jedem Verbündeten bei EINER Baustelle helfen.
function rpcAllianceHelpAll(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const myGid = myGroupId(nk, userId);
    if (!myGid) return JSON.stringify({ error: "Du bist in keiner Allianz." });
    const gus = acceptedGroupUsers(nk, myGid);
    const now = nowSec();
    let helped = 0;
    for (let i = 0; i < gus.length; i++) {
        const tid = gus[i].user.userId;
        if (tid === userId) continue;
        const s = loadState(nk, tid, now);
        let did = false;
        for (let k = 0; k < s.buildings.length; k++) {
            const b = s.buildings[k];
            if (b.finishUnix > s.lastTickUnix && (b.helps || 0) < HELP_MAX_PER_BUILD) {
                b.finishUnix = Math.max(s.lastTickUnix - 1, b.finishUnix - HELP_SECONDS);
                b.helps = (b.helps || 0) + 1; did = true; break;
            }
        }
        if (did) { saveState(nk, tid, s); helped++; }
    }
    return JSON.stringify({ ok: true, helped: helped });
}

function rpcAllianceInfo(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const gid = myGroupId(nk, userId);
    if (!gid) return JSON.stringify({ inAlliance: false });
    const g = nk.groupsGetId([gid])[0];
    const gus = acceptedGroupUsers(nk, gid);
    // Anzeigenamen + hilfebedürftige Baustellen der Mitglieder gebündelt lesen (ein storageRead statt N).
    const nameById: { [id: string]: string } = {};
    const buildById: { [id: string]: any } = {};
    const myReinfById: { [id: string]: number } = {};   // wie viele MEINER Truppen bei diesem Mitglied stationiert sind
    const reads = gus.map(function (gu) { return { collection: STORAGE_COLLECTION, key: STORAGE_KEY, userId: gu.user.userId }; });
    if (reads.length) {
        const objs = nk.storageRead(reads);
        const now = nowSec();
        for (let i = 0; i < objs.length; i++) {
            const v: any = objs[i].value;
            if (v && v.name) nameById[objs[i].userId] = v.name;
            if (v && v.buildings) for (let k = 0; k < v.buildings.length; k++) {
                const b = v.buildings[k];
                if (b.finishUnix > now && (b.helps || 0) < HELP_MAX_PER_BUILD) { buildById[objs[i].userId] = { type: b.type, remaining: b.finishUnix - now, helps: b.helps || 0 }; break; }
            }
            if (v && v.reinforcements && v.reinforcements[userId]) { let c = 0; const tr = v.reinforcements[userId].troops || {}; for (const tp in tr) c += tr[tp]; if (c > 0) myReinfById[objs[i].userId] = c; }
        }
    }
    const members = gus.map(function (gu) {
        const uid = gu.user.userId; const bi = buildById[uid];
        return { userId: uid, username: nameById[uid] || gu.user.username, state: gu.state, self: uid === userId, hasBuild: !!bi, buildType: bi ? bi.type : null, buildRemaining: bi ? bi.remaining : 0, myReinforcement: myReinfById[uid] || 0 };
    });
    const adata = readAllianceData(nk, gid);
    const tech = { points: adata.techPoints || 0, level: allianceTechLevel(adata.techPoints || 0), next: allianceTechNext(adata.techPoints || 0), bonus: allianceTechBonus(allianceTechLevel(adata.techPoints || 0)) };
    return JSON.stringify({ inAlliance: true, group: { id: g.id, name: g.name, description: g.description, members: g.edgeCount, maxCount: g.maxCount }, memberList: members, tech: tech });
}

// ── Weltboss (geteiltes Ziel im system-owned Storage) ──
function spawnBoss(level: number, now: number): any {
    const mx = worldBossMaxHp(level);
    return { level: level, hp: mx, maxHp: mx, spawnUnix: now, topDamage: 0, topName: "" };
}
function readWorldBoss(nk: nkruntime.Nakama, now: number): any {
    const objs = nk.storageRead([{ collection: "world", key: "boss", userId: ALLIANCE_OWNER }]);
    let b: any = objs.length && objs[0].value ? objs[0].value : null;
    if (!b || (b.hp || 0) <= 0) b = spawnBoss(b ? (b.level || 1) : 1, now);
    return b;
}
function writeWorldBoss(nk: nkruntime.Nakama, b: any): void {
    nk.storageWrite([{ collection: "world", key: "boss", userId: ALLIANCE_OWNER, value: b, permissionRead: 2, permissionWrite: 0 }]);
}

function rpcBossInfo(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const now = nowSec();
    const b = readWorldBoss(nk, now);
    const s = loadState(nk, userId, now);
    const af = armyForce(s, s.troops || {}, now);
    return JSON.stringify({ level: b.level, hp: b.hp, maxHp: b.maxHp, topDamage: b.topDamage || 0, topName: b.topName || "", myMight: battleMight(af.offense, af.health), energy: Math.floor(s.energy || 0), energyCost: WORLD_BOSS_ENERGY });
}

function rpcBossAttack(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const now = nowSec();
    const s = loadState(nk, userId, now);
    if ((s.energy || 0) < WORLD_BOSS_ENERGY) { saveState(nk, userId, s); return JSON.stringify({ error: "Nicht genug Energie (" + WORLD_BOSS_ENERGY + " nötig)." }); }
    let homeTroops = 0; for (const tp in s.troops) homeTroops += s.troops[tp];
    if (homeTroops <= 0) { saveState(nk, userId, s); return JSON.stringify({ error: "Keine Truppen zuhause." }); }

    const b = readWorldBoss(nk, now);
    const af = armyForce(s, s.troops, now);
    const damage = battleMight(af.offense, af.health);
    b.hp -= damage; if (b.hp < 0) b.hp = 0;
    if (damage > (b.topDamage || 0)) { b.topDamage = damage; b.topName = s.name || ctx.username || "Überlebender"; }

    const rew = worldBossReward(damage, b.maxHp);
    s.tokens = (s.tokens || 0) + rew.tokens;
    s.speedupMinutes = (s.speedupMinutes || 0) + rew.speedup;
    s.vipPoints = (s.vipPoints || 0) + rew.vip;
    addEvent(s, "kill", b.level, 0, now);   // zählt für Fokus-/Tages-Challenge

    // Boss schlägt zurück (leichte, mit Boss-Level steigende Verluste).
    const homeArmy: { [t: string]: number } = {}; for (const tp in s.troops) homeArmy[tp] = s.troops[tp];
    applyBattleLossesInPlace(s, homeArmy, worldBossRetaliation(b.level));
    s.energy -= WORLD_BOSS_ENERGY;

    let killed = false, bonus = 0;
    if (b.hp <= 0) { killed = true; bonus = 30 + b.level * 5; s.tokens += bonus; }
    const newBoss = killed ? spawnBoss(b.level + 1, now) : b;
    writeWorldBoss(nk, newBoss);
    saveState(nk, userId, s);

    const view: any = stateView(s);
    view.bossReport = { damage: damage, killed: killed, bonus: bonus, reward: rew, level: b.level, bossHp: newBoss.hp, bossMaxHp: newBoss.maxHp, bossLevel: newBoss.level };
    return JSON.stringify(view);
}

// ── PvP: Spieler scouten + angreifen + Frieden-Schild ──
function rpcScout(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const targetId = req.userId;
    if (!targetId) return JSON.stringify({ error: "Kein Ziel." });
    if (targetId === userId) return JSON.stringify({ error: "Das ist deine eigene Basis." });
    const now = nowSec();
    const d = loadState(nk, targetId, now);   // liest + rechnet hoch (kein Save)
    const wallLv = d.wallLevel || 1;
    const wall = wallDefenseForce(wallLv);
    const df = armyForce(d, d.troops || {}, now, "pvp");
    const wallBonus = 1 + researchBonus(d, "wall_def");
    let reinfOff = 0, reinfHealth = 0;
    const reinf = d.reinforcements || {};
    for (const fid in reinf) {
        const rf = armyForce(d, reinf[fid].troops || {}, now, "pvp");
        reinfOff += rf.offense; reinfHealth += rf.health;
    }
    const fortify = 1 + wallFortifyPct(wallLv) * wallBonus;
    const prot = warehouseProtect(levelOf(d, "Warehouse"));
    let lootable = 0; const keys = ["food", "wood", "steel", "fuel"];
    for (let i = 0; i < keys.length; i++) lootable += Math.max(0, (d.resources as any)[keys[i]] - prot);
    return JSON.stringify({
        ok: true, userId: targetId, name: d.name || "", power: power(d), troopPower: troopPower(d),
        troops: d.troops, wallLevel: wallLv, wallMight: wallMight(wallLv),
        defMight: battleMight(df.offense + reinfOff + wall.offense * wallBonus,
            (df.health + reinfHealth) * fortify + wall.health * wallBonus),
        shieldActive: (d.shieldUntil || 0) > now, shieldUntil: d.shieldUntil || 0, lootable: lootable,
    });
}

function rpcAttackPlayer(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const targetId = req.userId;
    const now = nowSec();
    const s = loadState(nk, userId, now);
    if (!targetId) return JSON.stringify({ error: "Kein Ziel." });
    if (targetId === userId) return JSON.stringify({ error: "Du kannst dich nicht selbst angreifen." });
    if ((s.energy || 0) < PVP_ATTACK_ENERGY) { saveState(nk, userId, s); return JSON.stringify({ error: "Nicht genug Energie (" + PVP_ATTACK_ENERGY + " nötig)." }); }
    let homeTroops = 0; for (const tp in s.troops) homeTroops += s.troops[tp];
    if (homeTroops <= 0) { saveState(nk, userId, s); return JSON.stringify({ error: "Keine Truppen zuhause – bilde welche aus." }); }
    const myGid = myGroupId(nk, userId);
    if (myGid && myGroupId(nk, targetId) === myGid) return JSON.stringify({ error: "Verbündete kann man nicht angreifen." });

    const def = loadState(nk, targetId, now);
    if ((def.shieldUntil || 0) > now) return JSON.stringify({ error: "Ziel steht unter Frieden-Schild." });

    s.energy -= PVP_ATTACK_ENERGY;
    if ((s.shieldUntil || 0) > now) s.shieldUntil = 0;   // Angreifen bricht den eigenen Schild
    const rep = resolvePvp(s, def, now);
    // VIP nur bei Sieg gegen ECHTE Verteidigung (Truppen/Mauer/Verstärkung) – kein Farmen leerer Alt-Basen.
    if (rep.attWin && rep.defMight > 0) s.vipPoints = (s.vipPoints || 0) + 20;

    const lootTotal = rep.loot.food + rep.loot.wood + rep.loot.steel + rep.loot.fuel;
    // Community-freundlich: Wer geplündert wird, bekommt 30 min Auto-Schutz gegen Chain-Farming.
    if (rep.attWin && lootTotal > 0) def.shieldUntil = Math.max(def.shieldUntil || 0, now + AUTO_SHIELD_AFTER_RAID_SECONDS);

    const attName = s.name || ctx.username || userId;
    s.lastBattle = { mode: "pvp", win: rep.attWin, defenderName: def.name || "Überlebender", loot: rep.loot, dead: rep.attDead, woundedTotal: rep.attWounded, trapKills: rep.trapKills, attMight: rep.attMight, defMight: rep.defMight, wallLevel: rep.wallLevel, at: now };
    def.lastBattle = { mode: "pvp_defense", win: !rep.attWin, attackerName: attName, attackerId: userId, looted: rep.loot, dead: rep.defDead, woundedTotal: rep.defWounded, trapKills: rep.trapKills, at: now };
    pushReport(s, s.lastBattle);
    pushReport(def, def.lastBattle);

    saveState(nk, targetId, def);
    saveState(nk, userId, s);
    const view = stateView(s);
    (view as any).pvpReport = s.lastBattle;
    return JSON.stringify(view);
}

function rpcActivateShield(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doActivateShield(s, req.hours);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function rpcBuildTraps(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doBuildTraps(s, req.count);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doBuildTraps(s: PlayerState, count: number): string | null {
    count = Math.floor(count) || 0; if (count <= 0) return "Ungültige Anzahl.";
    const wallLv = s.wallLevel || 1;
    const cap = maxTraps(wallLv);
    if (cap <= 0) return "Baue zuerst eine Mauer, um Fallen zu stellen.";
    if ((s.traps || 0) + count > cap) return "Fallen-Limit erreicht (max " + cap + " bei Mauer " + wallLv + ").";
    const cost: ResBundle = { food: 0, wood: (TRAP_COST.wood || 0) * count, steel: (TRAP_COST.steel || 0) * count, fuel: 0, gold: 0 };
    if (!covers(s.resources, cost)) return "Nicht genug Rohstoffe.";
    subtractRes(s.resources, cost);
    s.traps = (s.traps || 0) + count;
    return null;
}

function doActivateShield(s: PlayerState, hours: number): string | null {
    let opt: any = null;
    for (let i = 0; i < SHIELD_OPTIONS.length; i++) if (SHIELD_OPTIONS[i].hours === hours) opt = SHIELD_OPTIONS[i];
    if (!opt) return "Ungültige Schild-Dauer.";
    if ((s.tokens || 0) < opt.cost) return "Nicht genug Tokens (" + opt.cost + " nötig).";
    s.tokens -= opt.cost;
    const now = s.lastTickUnix;
    const base = (s.shieldUntil || 0) > now ? s.shieldUntil : now;   // verlängert einen aktiven Schild
    s.shieldUntil = base + opt.hours * 3600;
    return null;
}

// ── Allianz-Verstärkung: Truppen zu Verbündeten stationieren (Mitverteidigung) + Rückruf ──
function rpcReinforce(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const targetId = req.userId;
    if (!targetId) return JSON.stringify({ error: "Kein Ziel." });
    if (targetId === userId) return JSON.stringify({ error: "Das ist deine eigene Basis." });
    const myGid = myGroupId(nk, userId);
    if (!myGid || myGroupId(nk, targetId) !== myGid) return JSON.stringify({ error: "Nur Verbündete kann man verstärken." });
    const now = nowSec();
    const s = loadState(nk, userId, now);
    let home = 0; for (const tp in s.troops) home += s.troops[tp];
    if (home <= 0) { saveState(nk, userId, s); return JSON.stringify({ error: "Keine Truppen zuhause." }); }
    const army = selectMarchArmy(s, req.fraction);   // zieht Anteil aus s.troops
    if (!army) { saveState(nk, userId, s); return JSON.stringify({ error: "Keine Truppen gewählt." }); }
    const def = loadState(nk, targetId, now);
    if (!def.reinforcements) def.reinforcements = {};
    const name = s.name || ctx.username || userId;
    const slot = def.reinforcements[userId] || { name: name, troops: {} };
    slot.name = name;
    for (const tp in army) slot.troops[tp] = (slot.troops[tp] || 0) + army[tp];
    def.reinforcements[userId] = slot;
    saveState(nk, targetId, def);
    saveState(nk, userId, s);
    return JSON.stringify(stateView(s));
}

function rpcRecallReinforcement(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const allyId = req.userId;
    if (!allyId) return JSON.stringify({ error: "Kein Ziel." });
    const now = nowSec();
    const ally = loadState(nk, allyId, now);
    const slot = ally.reinforcements ? ally.reinforcements[userId] : null;
    let count = 0; if (slot) for (const tp in slot.troops) count += slot.troops[tp];
    if (!slot || count <= 0) return JSON.stringify({ error: "Dort sind keine Truppen von dir stationiert." });
    const s = loadState(nk, userId, now);
    for (const tp in slot.troops) s.troops[tp] = (s.troops[tp] || 0) + slot.troops[tp];
    delete ally.reinforcements[userId];
    saveState(nk, allyId, ally);
    saveState(nk, userId, s);
    return JSON.stringify(stateView(s));
}

function rpcConstruct(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId;
    if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doConstruct(s, req.type, req.i, req.j);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function overlapsAny(s: PlayerState, i: number, j: number, w: number, h: number): boolean {
    for (let k = 0; k < s.buildings.length; k++) {
        const b = s.buildings[k];
        const bf = BUILDINGS[b.type].footprint;
        if (i < b.i + bf[0] && i + w > b.i && j < b.j + bf[1] && j + h > b.j) return true;
    }
    return false;
}

function rpcMove(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId; if (!userId) throw Error("Auth nötig.");
    const req = JSON.parse(payload || "{}");
    const s = loadState(nk, userId, nowSec());
    const err = doMove(s, req.buildingId, req.i, req.j);
    saveState(nk, userId, s);
    return JSON.stringify(err ? { error: err } : stateView(s));
}

function doMove(s: PlayerState, id: number, i: number, j: number): string | null {
    if (id === undefined || id < 0 || id >= s.buildings.length) return "Gebäude existiert nicht.";
    const b = s.buildings[id];
    const def = BUILDINGS[b.type];
    const w = def.footprint[0], h = def.footprint[1];
    i = i || 0; j = j || 0;
    if (!inPlot(i, j, w, h)) return "Passt nicht in die Basis.";
    for (let k = 0; k < s.buildings.length; k++) {
        if (k === id) continue;
        const o = s.buildings[k]; const of = BUILDINGS[o.type].footprint;
        if (i < o.i + of[0] && i + w > o.i && j < o.j + of[1] && j + h > o.j) return "Kachel ist belegt.";
    }
    b.i = i; b.j = j;
    return null;
}

function doConstruct(s: PlayerState, type: string, i: number, j: number): string | null {
    const def = BUILDINGS[type];
    if (!def) return "Unbekanntes Gebäude.";
    if (type === "Headquarters") return "Die Kommandozentrale gibt es nur einmal.";
    const hq = hqLevel(s);
    if (hq < def.unlockHq) return "Erst Kommandozentrale auf Level " + def.unlockHq + " ausbauen.";

    let count = 0;
    for (let k = 0; k < s.buildings.length; k++) if (s.buildings[k].type === type) count++;
    if (def.multiple) {
        if (count >= resourceLimit(hq)) return "Limit erreicht – Kommandozentrale ausbauen.";
    } else if (count > 0) {
        return "Dieses Gebäude gibt es bereits.";
    }
    if (activeBuilds(s) >= buildQueueSlots(vipLevel(s.vipPoints))) return "Alle Bauschlangen belegt (VIP 5 schaltet eine zweite frei).";

    const w = def.footprint[0], h = def.footprint[1];
    i = i || 0; j = j || 0;
    if (!inPlot(i, j, w, h)) return "Passt nicht in die Basis.";
    if (overlapsAny(s, i, j, w, h)) return "Kachel ist belegt.";

    const cost = upgradeCost(type, 1);
    if (!covers(s.resources, cost)) return "Nicht genug Rohstoffe.";
    subtractRes(s.resources, cost);
    s.buildings.push({ type: type, level: 0, finishUnix: s.lastTickUnix + Math.round(upgradeSeconds(type, 1) * (1 - vipSpeedBonus(vipLevel(s.vipPoints))) * (1 - allianceBuildSpeed(s)) * (1 - rookieSpeedBonus(s, s.lastTickUnix))), i: i, j: j });
    return null;
}
