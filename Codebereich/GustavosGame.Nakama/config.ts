// ── Balance-Konfiguration (portiert aus .NET GameConfig + SYSTEMS_DESIGN) ──
// Bundled global (kein import/export) – outFile-Konkatenation wie im Nakama-Template.

type ResBundle = { food: number; wood: number; steel: number; fuel: number; gold: number };

interface BuildingDef {
    name: string;
    maxLevel: number;
    produces: keyof ResBundle | null;
    baseProducePerHour: number;
    baseCost: Partial<ResBundle>;
    baseBuildSeconds: number;
    footprint: [number, number];
    multiple: boolean;   // Ressourcengebäude mehrfach baubar
    unlockHq: number;    // ab diesem HQ-Level baubar (LEWZ-Onboarding)
    desc: string;        // Tutorial-Erklärung wofür das Gebäude ist
}

const COST_GROWTH = 1.28;
// Zeit-Wachstum je Baustufe. 1.46 streckt die Vollmaximierung auf ~5 Jahre (LEWZ-Vision „ohne Speedups"):
// Frühspiel bleibt knackig (L2≈1,5 min, L10≈30 min), Spätspiel wird eine echte Wand (L25≈6 Tage, L30≈40 Tage/Stufe).
// Speedups (aktiv verdient über Zombies + Event-Rotation) verkürzen das – der Wettbewerb läuft über Aktivität + Strategie.
const TIME_GROWTH = 1.46;
// Produktion wächst schnell genug, dass Rohstoffgebäude-Upgrades sich lohnen (Amortisation ~ Bauzeit statt Wochen).
// Vorher 1.18: Spät-Upgrades amortisierten erst nach ~46 Tagen (rückwärts). 1.22 → ~15 Tage bei L30.
const PROD_GROWTH = 1.22;

// Festes Bau-Plot (Kachelbereich innerhalb der Mauer) – Client & Server identisch.
const PLOT_X0 = 2, PLOT_Y0 = 2, PLOT_W = 34, PLOT_H = 22;

const BUILDINGS: { [type: string]: BuildingDef } = {
    Headquarters: { name: "Kommandozentrale", maxLevel: 30, produces: null, baseProducePerHour: 0, baseCost: { food: 500, wood: 800, steel: 200 }, baseBuildSeconds: 60, footprint: [4, 4], multiple: false, unlockHq: 1, desc: "Das Herz deiner Basis. Ihr Level begrenzt alle anderen Gebäude und schaltet Neues frei." },
    Farm: { name: "Farm", maxLevel: 30, produces: "food", baseProducePerHour: 120, baseCost: { wood: 100 }, baseBuildSeconds: 30, footprint: [2, 2], multiple: true, unlockHq: 1, desc: "Produziert Nahrung – hält deine Überlebenden am Leben." },
    Sawmill: { name: "Sägewerk", maxLevel: 30, produces: "wood", baseProducePerHour: 100, baseCost: { food: 100 }, baseBuildSeconds: 30, footprint: [2, 2], multiple: true, unlockHq: 1, desc: "Produziert Material (Holz) – der Grundstoff zum Bauen." },
    Warehouse: { name: "Lager", maxLevel: 30, produces: null, baseProducePerHour: 0, baseCost: { wood: 300, steel: 100 }, baseBuildSeconds: 45, footprint: [3, 3], multiple: false, unlockHq: 2, desc: "Schützt einen Teil deiner Rohstoffe vor Plünderung." },
    SteelMill: { name: "Stahlwerk", maxLevel: 30, produces: "steel", baseProducePerHour: 60, baseCost: { food: 150, wood: 150 }, baseBuildSeconds: 45, footprint: [2, 2], multiple: true, unlockHq: 2, desc: "Produziert Stahl – nötig für höhere Ausbaustufen." },
    Refinery: { name: "Raffinerie", maxLevel: 30, produces: "fuel", baseProducePerHour: 40, baseCost: { wood: 200, steel: 100 }, baseBuildSeconds: 60, footprint: [2, 2], multiple: true, unlockHq: 3, desc: "Produziert Treibstoff – treibt Fahrzeuge und Märsche an." },
    Barracks: { name: "Kaserne", maxLevel: 30, produces: null, baseProducePerHour: 0, baseCost: { food: 200, wood: 300, steel: 100 }, baseBuildSeconds: 60, footprint: [3, 3], multiple: false, unlockHq: 3, desc: "Bildet Miliz aus (T1–T10, je 3 Level ein Tier)." },
    ShootingRange: { name: "Schützenstand", maxLevel: 30, produces: null, baseProducePerHour: 0, baseCost: { food: 250, wood: 300, steel: 200 }, baseBuildSeconds: 75, footprint: [3, 3], multiple: false, unlockHq: 5, desc: "Bildet Schützen aus (T1–T10, je 3 Level ein Tier)." },
    VehicleDepot: { name: "Fahrzeughalle", maxLevel: 30, produces: null, baseProducePerHour: 0, baseCost: { food: 350, wood: 400, steel: 350, fuel: 150 }, baseBuildSeconds: 100, footprint: [3, 3], multiple: false, unlockHq: 8, desc: "Bildet Fahrzeuge aus (T1–T10, je 3 Level ein Tier)." },
    Hospital: { name: "Lazarett", maxLevel: 30, produces: null, baseProducePerHour: 0, baseCost: { food: 200, wood: 200, steel: 150 }, baseBuildSeconds: 60, footprint: [3, 3], multiple: false, unlockHq: 4, desc: "Heilt verwundete Truppen, statt sie zu verlieren." },
    Wall: { name: "Mauer", maxLevel: 30, produces: null, baseProducePerHour: 0, baseCost: { wood: 400, steel: 300 }, baseBuildSeconds: 90, footprint: [1, 1], multiple: false, unlockHq: 1, desc: "Die Außenmauer deiner Basis – verstärke sie für mehr Verteidigung (Türme + Fallen-Kapazität)." },
    ResearchLab: { name: "Labor", maxLevel: 30, produces: null, baseProducePerHour: 0, baseCost: { food: 300, wood: 400, steel: 250 }, baseBuildSeconds: 90, footprint: [3, 3], multiple: false, unlockHq: 6, desc: "Erforscht Technologien für Wirtschaft, Militär und Verteidigung." },
    Embassy: { name: "Botschaft", maxLevel: 30, produces: null, baseProducePerHour: 0, baseCost: { food: 250, wood: 350, steel: 150 }, baseBuildSeconds: 75, footprint: [2, 3], multiple: false, unlockHq: 7, desc: "Ermöglicht Allianz-Beitritt und Verstärkungen durch Verbündete." },
    House: { name: "Wohnhaus", maxLevel: 30, produces: null, baseProducePerHour: 0, baseCost: { wood: 200, steel: 80 }, baseBuildSeconds: 45, footprint: [2, 2], multiple: true, unlockHq: 2, desc: "Beherbergt Überlebende: erhöht die Ausbildungskapazität ALLER Truppengebäude und senkt die Ausbildungszeit. Mehrfach baubar." },
};

function emptyRes(): ResBundle { return { food: 0, wood: 0, steel: 0, fuel: 0, gold: 0 }; }

// ── Wachstums-Quests (LEWZ-Missionen): Bedingung live aus dem Spielzustand geprüft ──
function totalTroops(s: PlayerState): number { let t = 0; for (const tp in s.troops) t += s.troops[tp]; return t; }
function anyHeroOwned(s: PlayerState): boolean { for (const id in HEROES) if (s.heroes[id] && s.heroes[id].owned) return true; return false; }
function researchDoneCount(s: PlayerState): number { let c = 0; if (s.research) for (const id in s.research) if (s.research[id] > 0) c++; return c; }

const QUESTS: any[] = [
    { id: "hq2", desc: "Kommandozentrale auf Level 2", check: function (s: PlayerState) { return hqLevel(s) >= 2; }, reward: { tokens: 8, food: 1500 } },
    { id: "train20", desc: "Insgesamt 20 Truppen ausbilden", check: function (s: PlayerState) { return totalTroops(s) >= 20; }, reward: { tokens: 8, speedup: 5 } },
    { id: "build8", desc: "8 Gebäude besitzen", check: function (s: PlayerState) { return s.buildings.length >= 8; }, reward: { tokens: 10, wood: 2500, spBuild: 30 } },
    { id: "kill5", desc: "5 Zombie-Nester besiegen", check: function (s: PlayerState) { return (s.zombieKills || 0) >= 5; }, reward: { tokens: 12, speedup: 10, items: { crate_steel: 1 } } },
    { id: "vip2", desc: "VIP Level 2 erreichen", check: function (s: PlayerState) { return vipLevel(s.vipPoints) >= 2; }, reward: { tokens: 15, vip: 100 } },
    { id: "hero1", desc: "Ersten Helden rekrutieren", check: function (s: PlayerState) { return anyHeroOwned(s); }, reward: { tokens: 12 } },
    { id: "research1", desc: "Erste Forschung abschließen", check: function (s: PlayerState) { return researchDoneCount(s) >= 1; }, reward: { tokens: 12, steel: 2000, spResearch: 30 } },
    { id: "hq6", desc: "Kommandozentrale auf Level 6", check: function (s: PlayerState) { return hqLevel(s) >= 6; }, reward: { tokens: 25, steel: 4000, speedup: 20, items: { crate_food: 1, crate_wood: 1, sp_build: 1 } } },
];

// Tägliche Missionen (LEWZ-artig, Zähler in s.daily, Reset pro Tag)
const DAILY_QUESTS: any[] = [
    { id: "dq_kill", desc: "3 Zombie-Nester besiegen", need: 3, field: "kills", reward: { tokens: 10 } },
    { id: "dq_gather", desc: "3× Rohstoffe sammeln", need: 3, field: "gathers", reward: { tokens: 8, speedup: 5 } },
    { id: "dq_train", desc: "Truppen ausbilden", need: 1, field: "trains", reward: { tokens: 6, spTrain: 10 } },
];
const DAILY_BASE_IDS = ["dq_kill", "dq_gather", "dq_train"];
const DAILY_ALL_BONUS = { id: "dq_bonus", desc: "Alle Tagesmissionen abschließen", reward: { tokens: 20, speedup: 15, items: { crate_food: 1, sp_general: 1 } } };
function dailyBaseClaimed(s: PlayerState): number {
    let c = 0; if (s.daily) for (let i = 0; i < DAILY_BASE_IDS.length; i++) if (s.daily.claimed.indexOf(DAILY_BASE_IDS[i]) >= 0) c++;
    return c;
}

function grantQuestReward(s: PlayerState, r: any): void {
    if (r.tokens) s.tokens = (s.tokens || 0) + r.tokens;
    if (r.speedup) s.speedupMinutes = (s.speedupMinutes || 0) + r.speedup;   // General
    if (r.spBuild) s.speedupBuild = (s.speedupBuild || 0) + r.spBuild;
    if (r.spResearch) s.speedupResearch = (s.speedupResearch || 0) + r.spResearch;
    if (r.spTrain) s.speedupTrain = (s.speedupTrain || 0) + r.spTrain;
    if (r.spHeal) s.speedupHeal = (s.speedupHeal || 0) + r.spHeal;
    if (r.vip) s.vipPoints = (s.vipPoints || 0) + r.vip;
    if (r.food) s.resources.food += r.food;
    if (r.wood) s.resources.wood += r.wood;
    if (r.steel) s.resources.steel += r.steel;
    if (r.fuel) s.resources.fuel += r.fuel;
    if (r.gold) s.resources.gold += r.gold;
    if (r.shards) s.heroShards = (s.heroShards || 0) + r.shards;   // D2: Helden-Splitter
    if (r.items) for (const id in r.items) grantItem(s, id, r.items[id]);
}

function upgradeCost(type: string, targetLevel: number): ResBundle {
    const b = BUILDINGS[type].baseCost;
    const f = Math.pow(COST_GROWTH, targetLevel - 1) * (1 + 0.02 * targetLevel * targetLevel);
    return {
        food: Math.round((b.food || 0) * f),
        wood: Math.round((b.wood || 0) * f),
        steel: Math.round((b.steel || 0) * f),
        fuel: Math.round((b.fuel || 0) * f),
        gold: Math.round((b.gold || 0) * f),
    };
}

function upgradeSeconds(type: string, targetLevel: number): number {
    return Math.round(BUILDINGS[type].baseBuildSeconds * Math.pow(TIME_GROWTH, targetLevel - 1));
}

function productionPerHour(type: string, level: number): number {
    const def = BUILDINGS[type];
    if (!def.produces || level <= 0) return 0;
    return def.baseProducePerHour * Math.pow(PROD_GROWTH, level - 1);
}

function storageCap(warehouseLevel: number): number {
    // Quadratisch fürs frühe/mittlere Spiel + Exponentialterm, damit die Kapazität die
    // exponentiell wachsenden Baukosten im Endgame einholt (sonst wären Top-Upgrades unmöglich zu lagern).
    return Math.round(2000 + 3000 * warehouseLevel * warehouseLevel + 150 * Math.pow(1.5, warehouseLevel));
}

function resourceLimit(hqLevel: number): number {
    return Math.min(6, 1 + Math.floor(hqLevel / 2));
}

function inPlot(i: number, j: number, w: number, h: number): boolean {
    return i >= PLOT_X0 && j >= PLOT_Y0 && i + w <= PLOT_X0 + PLOT_W && j + h <= PLOT_Y0 + PLOT_H;
}

// ── Truppen (Kaserne bildet aus; Stats für den Kampf) ──
interface TroopDef {
    name: string; cls: string; tier: number; building: string;
    unlockBarracks: number;      // Alt-Feld (Kompatibilität)
    costPerUnit: ResBundle;
    secondsPerUnit: number;
    power: number; carry: number;
    atk: number; def: number; hp: number;
    desc: string;
}

// 3 Truppenklassen – jede mit eigenem Ausbildungsgebäude und T1–T10 (alle 3 Gebäude-Level ein Tier).
const TROOP_CLASSES: { [cls: string]: { name: string; building: string; carry: number; desc: string; atk: number; def: number; hp: number; power: number; cost: Partial<ResBundle>; seconds: number } } = {
    Infantry: { name: "Miliz", building: "Barracks", carry: 40, desc: "Billiger Tank: beste Zähigkeit pro Rohstoff – fängt an der Front die Verluste ab.", atk: 5, def: 4, hp: 12, power: 2, cost: { food: 18, wood: 10 }, seconds: 5 },
    Shooter: { name: "Schützen", building: "ShootingRange", carry: 30, desc: "Glaskanone: bester Angriff pro Rohstoff – rohe Feuerkraft, wenig Panzerung.", atk: 22, def: 4, hp: 12, power: 6, cost: { food: 28, wood: 18, steel: 8 }, seconds: 8 },
    Vehicle: { name: "Fahrzeug", building: "VehicleDepot", carry: 250, desc: "Premium-Elite: höchste Stats & Traglast pro Einheit (weniger Micro), dafür rohstoff-ineffizient.", atk: 30, def: 20, hp: 60, power: 14, cost: { food: 55, wood: 45, steel: 60, fuel: 35 }, seconds: 24 },
};
const TROOP_MAX_TIER = 10;
// Tier-Ökonomie: Stats wachsen SCHNELLER als Kosten → höhere Tiers sind effizienter (echte Progressions-Belohnung
// fürs Hochleveln der Gebäude). Zeit wächst mit, damit High-Tier nicht spam-bar ist. (Vorher rückwärts: 1.30/1.45.)
const TIER_STAT = 1.42, TIER_COST = 1.32, TIER_TIME = 1.34;   // je Tier: Stats ×1.42, Kosten ×1.32, Zeit ×1.34

function troopClassOf(key: string): string { let i = key.length; while (i > 0 && key.charAt(i - 1) >= "0" && key.charAt(i - 1) <= "9") i--; return key.substring(0, i); }
function troopTierOf(key: string): number { let i = key.length; while (i > 0 && key.charAt(i - 1) >= "0" && key.charAt(i - 1) <= "9") i--; return i < key.length ? parseInt(key.substring(i), 10) : 1; }
function troopKey(cls: string, tier: number): string { return tier <= 1 ? cls : cls + tier; }   // T1 = „Infantry" (rückwärtskompatibel)
function maxTroopTier(buildingLevel: number): number { return buildingLevel <= 0 ? 0 : Math.min(TROOP_MAX_TIER, Math.floor((buildingLevel - 1) / 3) + 1); }

function troopDef(key: string): TroopDef | null {
    const cls = troopClassOf(key), tier = troopTierOf(key), c = TROOP_CLASSES[cls];
    if (!c) return null;
    const sm = Math.pow(TIER_STAT, tier - 1), cm = Math.pow(TIER_COST, tier - 1), tm = Math.pow(TIER_TIME, tier - 1);
    return {
        name: c.name + " T" + tier, cls: cls, tier: tier, building: c.building, unlockBarracks: 1,
        atk: Math.max(1, Math.round(c.atk * sm)), def: Math.max(1, Math.round(c.def * sm)), hp: Math.max(1, Math.round(c.hp * sm)),
        power: Math.max(1, Math.round(c.power * sm)), carry: Math.round(c.carry * sm), secondsPerUnit: Math.max(1, Math.round(c.seconds * tm)),
        costPerUnit: { food: Math.round((c.cost.food || 0) * cm), wood: Math.round((c.cost.wood || 0) * cm), steel: Math.round((c.cost.steel || 0) * cm), fuel: Math.round((c.cost.fuel || 0) * cm), gold: 0 },
        desc: c.desc,
    };
}

function trainingCapacity(barracksLevel: number): number { return 10 + barracksLevel * 5; }
// ── Wohnhäuser (LEWZ-artig): mehrfach baubar, erhöhen die Ausbildungskapazität aller Truppengebäude
// und senken die Ausbildungszeit. Boni skalieren mit der Summe aller Haus-Level. ──
function houseLevelSum(s: PlayerState): number {
    let n = 0; for (let i = 0; i < s.buildings.length; i++) if (s.buildings[i].type === "House") n += s.buildings[i].level;
    return n;
}
function houseTrainCap(s: PlayerState): number { return houseLevelSum(s) * 3; }                      // +3 Kapazität je Haus-Level
function houseTrainSpeed(s: PlayerState): number { return Math.min(0.4, houseLevelSum(s) * 0.015); }  // −1,5% Ausbildungszeit je Haus-Level, max −40%
// Effektive Ausbildungskapazität eines Truppengebäudes inkl. Wohnhaus-Bonus.
function effectiveTrainCap(s: PlayerState, buildingLevel: number): number { return trainingCapacity(buildingLevel) + houseTrainCap(s); }

// ── S1: Kolonie / Bevölkerung / Moral (lebende Basis) ──
// ADDITIV & nur-Bonus: Moral senkt NIE unter die Baseline (keine LEWZ-Aufweichung). Man VERDIENT den Bonus,
// indem man die Kolonie ernährt. Bevölkerung = sichtbare Überlebende, wächst zur Betten-Kapazität (Wohnhäuser).
const COLONY_PER_HOUSE_LEVEL = 10;   // Betten je Wohnhaus-Level (Summe aller Haus-Level × 10)
function colonyCap(s: PlayerState): number { return houseLevelSum(s) * COLONY_PER_HOUSE_LEVEL; }
// Moral-Ziel folgt der Versorgung: gut genährt (Nahrungsvorrat ≥ Bevölkerung×50) → hoch, hungernd → niedrig.
function moraleTarget(s: PlayerState, population: number): number {
    if (population <= 0) return 50;                 // keine Kolonie → neutral
    const need = population * 50;
    if (s.resources.food >= need) return 90;
    if (s.resources.food <= 0) return 25;
    return 25 + Math.round(65 * (s.resources.food / need));
}
// Nur-Bonus: Moral > 50 gibt bis +15% Produktion/Ausbildung; Moral ≤ 50 = ×1.0 (kein Malus).
function moraleProdMult(morale: number): number { return 1 + Math.max(0, morale - 50) / 100 * 0.30; }
function carryCapacity(type: string): number { const d = troopDef(type); return d ? d.carry : 0; }
const GATHER_RATE = 8;   // Rohstoffe je Sekunde Sammelzeit → große Ladungen dauern proportional lange (Raten-Deckel)
function gatherSeconds(amount: number): number { return Math.max(60, Math.round(amount / GATHER_RATE)); }

// ── Kampf (PvE Zombie-Nester) ──
// Zombie = einheitliche TANK-Einheit: viel Zähigkeit, wenig Schaden (wird wie ein Verteidiger-Spieler gerechnet).
const ZOMBIE_UNIT = { atk: 5, def: 20, hp: 50 };
function zombieCount(level: number): number { return Math.round(6 * Math.pow(1.35, level - 1)); }   // Nest-Größe
function zombieForce(level: number): { offense: number; health: number } {
    const n = zombieCount(level);
    return { offense: ZOMBIE_UNIT.atk * n, health: (ZOMBIE_UNIT.hp + 2 * ZOMBIE_UNIT.def) * n };
}

// „Macht/Stärke" = exakt der Kampf-Entscheider: Sieg ⇔ Angriff·Leben ≥ Gegner-Angriff·Leben.
// √(Angriff·Leben) hält die Zahlen handlich UND ist monoton – die ✓/✗-Vorhersage stimmt damit 1:1 mit dem echten Ausgang.
function battleMight(offense: number, health: number): number { return Math.round(Math.sqrt(Math.max(0, offense * health))); }
function zombieMight(level: number): number { const z = zombieForce(level); return battleMight(z.offense, z.health); }

// ── S6: Konter-Dreieck (taktische Tiefe) ──
// Schützen > Miliz > Fahrzeug > Schützen. Wirkt als Offense-Multiplikator gegen ein Gegner-Klassenprofil.
// Zombie-Horde = "Infantry"-Profil (Tank) → Schützen im Vorteil, Fahrzeuge im Nachteil.
// NPC-Basen/Kampagne = "mixed" → neutral (Balance dort unverändert).
const COUNTER: { [cls: string]: string } = { Shooter: "Infantry", Infantry: "Vehicle", Vehicle: "Shooter" };
const MATCH_ADV = 1.15, MATCH_DIS = 0.87;
// D1: Gegner-Klassenverteilungen (Offense-Anteile) – gelten für JEDE Kampfart, damit das Dreieck überall greift.
const DIST_ZOMBIE: { [c: string]: number } = { Infantry: 1 };                                          // Horde = Tank-Profil
const DIST_BASE_GARRISON: { [c: string]: number } = { Infantry: 0.4, Shooter: 0.35, Vehicle: 0.25 };   // gemischte Garnison
const DIST_NEUTRAL: { [c: string]: number } = {};                                                      // Strukturen/Befestigung → neutral (mult 1)
// Klassen-Verteilung (nach Offense) aus echten Truppenzahlen – für PvP-/Verteidiger-Kompositionen.
function armyClassDist(army: { [t: string]: number }): { [c: string]: number } {
    const d: { [c: string]: number } = {};
    for (const tp in army) { const def = troopDef(tp); if (!def) continue; d[def.cls] = (d[def.cls] || 0) + def.atk * army[tp]; }
    return d;
}
// Kern: Konter-Multiplikator aus ZWEI Klassenverteilungen (meine gegen gegnerische).
function distMatchup(myDist: { [c: string]: number }, enemyDist: { [c: string]: number }): number {
    let mw = 0; for (const c in myDist) mw += myDist[c] || 0;
    let ew = 0; for (const e in enemyDist) ew += enemyDist[e] || 0;
    if (mw <= 0 || ew <= 0) return 1;
    let mult = 0;
    for (const c in myDist) {
        let f = 0;
        for (const e in enemyDist) {
            const w = (enemyDist[e] || 0) / ew;
            let m = 1;
            if (COUNTER[c] === e) m = MATCH_ADV;          // meine Klasse c kontert Gegnerklasse e
            else if (COUNTER[e] === c) m = MATCH_DIS;     // Gegnerklasse e kontert meine Klasse c
            f += w * m;
        }
        mult += ((myDist[c] || 0) / mw) * f;
    }
    return mult;
}
// Armee (Truppenzahlen) gegen Gegner-Verteilung – Offense-gewichtet.
function matchupMultDist(army: { [t: string]: number }, enemyDist: { [c: string]: number }): number {
    return distMatchup(armyClassDist(army), enemyDist);
}
// Rückwärtskompatibler Einzelklassen-Helfer.
function matchupMult(army: { [t: string]: number }, enemyClass: string): number {
    if (!enemyClass || enemyClass === "mixed") return 1;
    const d: { [c: string]: number } = {}; d[enemyClass] = 1;
    return matchupMultDist(army, d);
}

// ── NPC-Überlebenden-Basen (Raid-Ziele auf der Weltkarte) ──
// Echte Basis mit Garnison: stärker als ein Zombie-Nest gleicher Stufe, dafür lohnendere Plünder-Beute (Anreiz).
function npcBaseGarrison(level: number): number { return Math.round(8 * Math.pow(1.4, level - 1)); }
function npcBaseForce(level: number): { offense: number; health: number } {
    const n = npcBaseGarrison(level);
    return { offense: 14 * n, health: 70 * n };   // gemischte Verteidiger
}
// Befestigung/Türme der Basis = 2. Kampfphase: viel Leben, wenig Angriff (Verteidigungsstrukturen).
// Überlebende aus Phase 1 müssen das noch brechen → Raids belohnen überwältigende Kraft + Tanks.
function npcBaseFortification(level: number): { offense: number; health: number } {
    const n = npcBaseGarrison(level);
    return { offense: 6 * n, health: 120 * n };
}
// Macht = konservative Summe beider Phasen (Garnison + Befestigung), damit „stark genug?" nicht zu optimistisch ist.
function npcBaseMight(level: number): number {
    const g = npcBaseForce(level), f = npcBaseFortification(level);
    return battleMight(g.offense, g.health) + battleMight(f.offense, f.health);
}
function npcBaseLoot(level: number): ResBundle {
    const n = npcBaseGarrison(level);
    // Plündern gibt gemischte Rohstoffe + etwas Gold – moderat (Wirtschaft bleibt knapp), aber lohnender als Zombies.
    return { food: 20 * n, wood: 20 * n, steel: 8 * n, fuel: 4 * n, gold: Math.round(3 * n) };
}

// ── S2: PvE-Kampagne + Fraktionen (Solo-Motor) ──
// ADDITIV: eigener PvE-Track über die bestehende Kampf-Auflösung (resolveBattle mit Fraktions-Multiplikator).
// Ändert das getunte Nester-/Basis-Balancing nicht.
const CAMPAIGN_ENERGY = 20;   // Energie je Boss-Angriff (härter als normales PvE)
interface FactionDef { name: string; statMult: number; lootMult: number; look: string; }
const FACTIONS: { [id: string]: FactionDef } = {
    marauders: { name: "Marodeure", statMult: 1.0, lootMult: 1.2, look: "Schrott & Wracks, rostrot" },
    cult: { name: "Aschekult", statMult: 1.35, lootMult: 1.4, look: "Kerzen & Symbole, giftgrün-violett" },
    junta: { name: "Stahl-Junta", statMult: 1.8, lootMult: 1.7, look: "Panzerplatten & Stahl, warnrot" },
};
interface CampaignChapter { id: string; faction: string; bossLevel: number; unlockHq: number; reward: any; story: string; }
const CAMPAIGN: CampaignChapter[] = [
    { id: "c1", faction: "marauders", bossLevel: 2, unlockHq: 2, reward: { tokens: 15, food: 2000, shards: 10, items: { crate_food: 1 } }, story: "Marodeure plündern die Vororte. Vertreib ihren Anführer." },
    { id: "c2", faction: "marauders", bossLevel: 4, unlockHq: 3, reward: { tokens: 20, speedup: 15, wood: 3000, shards: 15 }, story: "Ihr Lager wächst. Zerschlag den Marodeur-Konvoi." },
    { id: "c3", faction: "cult", bossLevel: 6, unlockHq: 4, reward: { tokens: 30, steel: 3000, shards: 20, items: { crate_steel: 1 } }, story: "Der Aschekult sammelt sich an den Ruinen. Brich ihren Schrein." },
    { id: "c4", faction: "cult", bossLevel: 8, unlockHq: 6, reward: { tokens: 40, speedup: 30, vip: 200, shards: 30 }, story: "Ihr Hohepriester hetzt Zombies auf dich. Beende es." },
    { id: "c5", faction: "junta", bossLevel: 10, unlockHq: 8, reward: { tokens: 60, items: { sp_general: 1 }, vip: 300, shards: 45 }, story: "Die Stahl-Junta beansprucht die Region. Durchbrich ihre Festung." },
    { id: "c6", faction: "junta", bossLevel: 12, unlockHq: 10, reward: { tokens: 100, speedup: 60, vip: 500, shards: 70 }, story: "Der General selbst. Besiege ihn – und die Region ist frei." },
];
function campaignChapterDef(idx: number): CampaignChapter | null { return idx >= 0 && idx < CAMPAIGN.length ? CAMPAIGN[idx] : null; }
function campaignBossMight(ch: CampaignChapter): number { return Math.round(npcBaseMight(ch.bossLevel) * FACTIONS[ch.faction].statMult); }

// ── S9: Fraktions-Raids auf die Basis (spielbare Verteidigung) ──
// ADDITIV. Nach Kampagnenstart schickt eine Fraktion periodisch einen Raid MIT Vorwarnzeit – der Spieler
// bereitet sich vor (Fallen stellen, Helden-Fähigkeit zünden). Nutzt Mauer/Fallen/Lazarett als echte Verteidigung.
const RAID_INTERVAL = 14400;   // frühestens alle 4 h ein Raid
const RAID_WARNING = 1800;     // 30 min Vorwarnzeit
function raidFactionFor(s: PlayerState): string { const ch = (s.campaign && s.campaign.chapter) || 0; if (ch >= 4) return "junta"; if (ch >= 2) return "cult"; return "marauders"; }
function raidLevelFor(s: PlayerState): number { return Math.max(1, Math.min(10, hqLevel(s) - 1)); }
function raidMight(faction: string, level: number): number { const b = npcBaseForce(level); return Math.round(battleMight(b.offense, b.health) * FACTIONS[faction].statMult); }

// ── S3: Story-Quests + NPC-Roster (Walkaround-Gespräche) ──
// ADDITIV. Lineare Story-Kette (nur das aktuelle Kapitel ist aktiv); Bedingung live aus dem Zustand geprüft.
interface StoryQuest { id: string; npc: string; title: string; desc: string; check: (s: PlayerState) => boolean; reward: any; text: string; }
const STORY_QUESTS: StoryQuest[] = [
    { id: "s1", npc: "reyes", title: "Erste Befehle", desc: "Bau die Kommandozentrale auf Level 2.", check: function (s) { return hqLevel(s) >= 2; }, reward: { tokens: 10, food: 1000 }, text: "Kommandant, wenn wir überleben wollen, muss die Zentrale wachsen. Fang dort an." },
    { id: "s2", npc: "stein", title: "Eine Streitmacht", desc: "Bilde insgesamt 20 Truppen aus.", check: function (s) { return totalTroops(s) >= 20; }, reward: { tokens: 10, speedup: 5 }, text: "Ohne Soldaten sind wir Beute. Gib mir 20 Mann, dann reden wir weiter." },
    { id: "s3", npc: "grim", title: "Sichere die Mauer", desc: "Bring die Außenmauer auf Level 3.", check: function (s) { return (s.wallLevel || 1) >= 3; }, reward: { tokens: 12, wood: 1500 }, text: "Die Mauer hält, was draußen bleiben soll. Verstärk sie, bevor es dunkel wird." },
    { id: "s4", npc: "reyes", title: "Vertreib die Marodeure", desc: "Schließe Kampagnen-Kapitel 1 ab.", check: function (s) { return !!(s.campaign && s.campaign.chapter >= 1); }, reward: { tokens: 20, vip: 100 }, text: "Marodeure plündern die Vororte. Zeig ihnen, dass diese Region uns gehört." },
    { id: "s5", npc: "okonkwo", title: "Wissen ist Macht", desc: "Schließe eine Forschung ab.", check: function (s) { return researchDoneCount(s) >= 1; }, reward: { tokens: 15, steel: 2000 }, text: "Im Labor liegt unsere Zukunft. Erforsch etwas – irgendetwas – und wir wachsen schneller." },
    { id: "s6", npc: "halden", title: "Rettet die Verwundeten", desc: "Errichte ein Lazarett (Kommandozentrale Level 4).", check: function (s) { return levelOf(s, "Hospital") >= 1; }, reward: { tokens: 15 }, text: "Jeder Gefallene ist einer zu viel. Gib mir ein Lazarett und ich hole sie zurück." },
    { id: "s7", npc: "reyes", title: "Der Aschekult", desc: "Schließe Kampagnen-Kapitel 3 ab.", check: function (s) { return !!(s.campaign && s.campaign.chapter >= 3); }, reward: { tokens: 40, speedup: 30, vip: 200 }, text: "Der Aschekult ruft die Toten. Brich ihren Schrein, bevor sie uns überrennen." },
    { id: "s8", npc: "reyes", title: "Freiheit", desc: "Schließe die gesamte Kampagne ab.", check: function (s) { return !!(s.campaign && s.campaign.chapter >= CAMPAIGN.length); }, reward: { tokens: 150, speedup: 60, vip: 500 }, text: "Nur noch die Junta steht zwischen uns und einer freien Region. Beende es, Kommandant." },
];
function storyQuestDef(idx: number): StoryQuest | null { return idx >= 0 && idx < STORY_QUESTS.length ? STORY_QUESTS[idx] : null; }

// Verwalter-NPCs je Gebäude (Walkaround: ansprechen → Gebäude-UI). Statische Roster-Daten für den Client.
interface NpcDef { id: string; name: string; building: string; role: string; greet: string; }
const NPCS: NpcDef[] = [
    { id: "reyes", name: "Adjutant Reyes", building: "Headquarters", role: "Deine rechte Hand", greet: "Kommandant. Die Basis erwartet deine Befehle." },
    { id: "mara", name: "Bäuerin Mara", building: "Farm", role: "Versorgung", greet: "Die Felder tragen, solange wir sie pflegen. Was brauchst du?" },
    { id: "kord", name: "Holzfäller Kord", building: "Sawmill", role: "Material", greet: "Holz haben wir. Sag, was gebaut werden soll." },
    { id: "vulk", name: "Schmied Vulk", building: "SteelMill", role: "Stahl", greet: "Das Feuer brennt. Stahl gibt's, wenn du ihn willst." },
    { id: "sol", name: "Ingenieurin Sol", building: "Refinery", role: "Treibstoff", greet: "Die Tanks laufen. Treibstoff für deine Märsche?" },
    { id: "bux", name: "Quartiermeister Bux", building: "Warehouse", role: "Lager", greet: "Alles gezählt und gesichert. Was möchtest du einlagern?" },
    { id: "stein", name: "Drillmeister Stein", building: "Barracks", role: "Ausbildung Miliz", greet: "Aufrecht stehen! Wie viele Rekruten soll ich schleifen?" },
    { id: "vega_npc", name: "Ausbilderin Vega", building: "ShootingRange", role: "Ausbildung Schützen", greet: "Ruhig zielen, sauber treffen. Bereit für Schützen?" },
    { id: "diesel_npc", name: "Mechaniker Diesel", building: "VehicleDepot", role: "Ausbildung Fahrzeuge", greet: "Öl an den Händen, Motor am Laufen. Was rollt heute vom Band?" },
    { id: "halden", name: "Dr. Halden", building: "Hospital", role: "Heilung", greet: "Bring mir die Verwundeten, ich bring sie zurück." },
    { id: "okonkwo", name: "Prof. Okonkwo", building: "ResearchLab", role: "Forschung", greet: "Neugier hält uns am Leben. Was erforschen wir?" },
    { id: "yuki", name: "Gesandte Yuki", building: "Embassy", role: "Allianz", greet: "Zusammen steht man länger. Suchst du Verbündete?" },
    { id: "toma", name: "Verwalter Toma", building: "House", role: "Bevölkerung", greet: "Die Leute haben ein Dach – dafür danken sie mit Arbeit." },
    { id: "grim", name: "Torwache Grim", building: "Wall", role: "Verteidigung", greet: "Keiner kommt rein, den ich nicht durchlasse. Mauer, Fallen – oder raus aufs Feld?" },
];

// ── D3: NPC-Dialogbäume (mehrstufige Gespräche) ──
// ADDITIV & datengetrieben. Jeder NPC hat Knoten; Optionen führen zu Folgeknoten oder lösen eine AKTION aus
// (öffnet UI im Client / gibt einmalige Belohnung). Bedingungen blenden Optionen server-autoritativ aus.
// Aktionen: open:<panel> (Client öffnet UI) | reward:<einmal-id> (Server vergibt 1×) | end (Gespräch zu).
interface DialogueOption { label: string; next?: string; action?: string; cond?: (s: PlayerState) => boolean; }
interface DialogueNode { id: string; text: string; options: DialogueOption[]; }
const DIALOGUES: { [npc: string]: DialogueNode[] } = {
    reyes: [
        { id: "start", text: "Kommandant. Die Basis erwartet deine Befehle.", options: [
            { label: "Lagebericht?", next: "report" },
            { label: "Zentrale ausbauen", action: "open:building" },
            { label: "Zur Kampagne", action: "open:campaign", cond: function (s) { return hqLevel(s) >= 2; } },
            { label: "Bis später.", action: "end" },
        ] },
        { id: "report", text: "Die Mauern halten. Aber die Fraktionen da draußen werden dreister – die Kampagne wartet.", options: [
            { label: "Was empfiehlst du?", next: "advice" },
            { label: "Verstanden.", action: "end" },
        ] },
        { id: "advice", text: "Erst die Wirtschaft, dann die Armee, dann schlag zu. Und vergiss die Forschung nicht.", options: [
            { label: "Danke.", action: "end" },
        ] },
    ],
    stein: [
        { id: "start", text: "Aufrecht stehen! Was brauchst du?", options: [
            { label: "Truppen ausbilden", action: "open:train" },
            { label: "Wie kämpfe ich richtig?", next: "tactics" },
            { label: "Weitermachen!", action: "end" },
        ] },
        { id: "tactics", text: "Merk dir das Dreieck: Schützen zerlegen Horden. Miliz stoppt Fahrzeuge. Fahrzeuge überrollen Schützen.", options: [
            { label: "Und gegen Basen?", next: "bases" },
            { label: "Verstanden.", action: "end" },
        ] },
        { id: "bases", text: "Basen haben gemischte Garnisonen und Mauern dahinter. Nimm Tanks für die Front und genug Feuerkraft – und rechne mit zwei Wellen.", options: [
            { label: "Danke, Drillmeister.", action: "end" },
        ] },
    ],
    halden: [
        { id: "start", text: "Bring mir die Verwundeten, ich bring sie zurück.", options: [
            { label: "Verwundete heilen", action: "open:heal" },
            { label: "Wie steht es um die Leute?", next: "colony" },
            { label: "Bis später.", action: "end" },
        ] },
        { id: "colony", text: "Die Moral hängt am Essen. Volle Vorräte, volle Herzen – dann arbeiten alle schneller.", options: [
            { label: "Ich kümmere mich.", action: "end" },
        ] },
    ],
    grim: [
        { id: "start", text: "Keiner kommt rein, den ich nicht durchlasse.", options: [
            { label: "Mauer verstärken", action: "open:wall" },
            { label: "Fallen stellen", action: "open:traps" },
            { label: "Droht ein Angriff?", next: "threat" },
            { label: "Weiter so.", action: "end" },
        ] },
        { id: "threat", text: "Sobald du dich mit den Fraktionen anlegst, kommen sie. Du kriegst eine Vorwarnung – nutz sie: Fallen, Truppen, Heldenfähigkeit.", options: [
            { label: "Verstanden.", action: "end" },
        ] },
    ],
    okonkwo: [
        { id: "start", text: "Neugier hält uns am Leben. Was erforschen wir?", options: [
            { label: "Forschung öffnen", action: "open:research" },
            { label: "Was ist eine Doktrin?", next: "doctrine" },
            { label: "Bis später.", action: "end" },
        ] },
        { id: "doctrine", text: "Eine unwiderrufliche Spezialisierung: Offensive, Verteidigung oder Logistik. Wähl weise – es gibt kein Zurück.", options: [
            { label: "Verstanden.", action: "end" },
        ] },
    ],
    toma: [
        { id: "start", text: "Die Leute haben ein Dach – dafür danken sie mit Arbeit.", options: [
            { label: "Wie geht es allen?", next: "mood" },
            { label: "Bis später.", action: "end" },
        ] },
        { id: "mood", text: "Bau Wohnhäuser, halt die Vorräte voll – dann wächst die Gemeinschaft und alles läuft schneller.", options: [
            { label: "Eine Kleinigkeit für die Kinder.", next: "gift", cond: function (s) { return !(s.dialogueFlags && s.dialogueFlags["toma_gift"]); } },
            { label: "Gut zu wissen.", action: "end" },
        ] },
        { id: "gift", text: "Das… bedeutet ihnen viel, Kommandant. Die Leute werden davon erzählen.", options: [
            { label: "[Geschenk übergeben]", action: "reward:toma_gift" },
        ] },
    ],
};
// Einmalige Dialog-Belohnungen (per Flag gesperrt).
const DIALOGUE_REWARDS: { [id: string]: any } = {
    toma_gift: { morale: 8, tokens: 3 },
};
function dialogueNode(npc: string, nodeId: string): DialogueNode | null {
    const nodes = DIALOGUES[npc]; if (!nodes) return null;
    for (let i = 0; i < nodes.length; i++) if (nodes[i].id === nodeId) return nodes[i];
    return null;
}
// Sichtbare Optionen eines Knotens (Bedingungen server-seitig geprüft).
function dialogueView(s: PlayerState, npc: string, nodeId: string): any {
    const node = dialogueNode(npc, nodeId); if (!node) return null;
    const opts: any[] = [];
    for (let i = 0; i < node.options.length; i++) {
        const o = node.options[i];
        if (o.cond && !o.cond(s)) continue;
        opts.push({ index: i, label: o.label, action: o.action || null });
    }
    return { npc: npc, node: node.id, text: node.text, options: opts };
}

// ── S4: Stadt-Events (belebte Welt) ──
// ADDITIV. Ein Ereignis spawnt periodisch; der Spieler wählt eine Option → Outcome (Loot/Moral/Truppen/Handel).
const CITY_EVENT_INTERVAL = 1800;   // frühestens alle 30 min ein neues Ereignis
interface CityChoice { label: string; outcome: any; }
interface CityEventDef { id: string; weight: number; title: string; prompt: string; choices: CityChoice[]; }
const CITY_EVENTS: CityEventDef[] = [
    { id: "survivor", weight: 3, title: "Überlebender am Tor", prompt: "Ein erschöpfter Überlebender bittet um Einlass.", choices: [
        { label: "Aufnehmen (+5 Bevölkerung, +5 Moral)", outcome: { population: 5, morale: 5 } },
        { label: "Wegschicken", outcome: {} },
    ] },
    { id: "trader", weight: 3, title: "Wandernder Händler", prompt: "Ein Händler tauscht Stahl gegen Nahrung.", choices: [
        { label: "Handeln (−1000 Nahrung → +600 Stahl)", outcome: { cost: { food: 1000 }, steel: 600 } },
        { label: "Ablehnen", outcome: {} },
    ] },
    { id: "cache", weight: 2, title: "Verstecktes Depot", prompt: "Späher melden ein Depot in den Ruinen.", choices: [
        { label: "Plündern (+1500 Material, +400 Treibstoff, +3 Token)", outcome: { wood: 1500, fuel: 400, tokens: 3 } },
        { label: "Zu riskant", outcome: {} },
    ] },
    { id: "saboteur", weight: 2, title: "Saboteur", prompt: "Jemand wollte das Lager anzünden.", choices: [
        { label: "Jagen (−3 Miliz, +8 Token, +3 Moral)", outcome: { troops: { Infantry: -3 }, tokens: 8, morale: 3 } },
        { label: "Wachen verstärken", outcome: { morale: -2 } },
    ] },
    { id: "recruits", weight: 2, title: "Freiwillige", prompt: "Eine Gruppe will für dich kämpfen.", choices: [
        { label: "Einziehen (+10 Miliz)", outcome: { troops: { Infantry: 10 } } },
        { label: "Abweisen", outcome: {} },
    ] },
    { id: "festival", weight: 1, title: "Lagerfeuer-Abend", prompt: "Die Leute wollen feiern.", choices: [
        { label: "Erlauben (−500 Nahrung, +10 Moral)", outcome: { cost: { food: 500 }, morale: 10 } },
        { label: "Keine Zeit", outcome: {} },
    ] },
];
function cityEventDef(id: string): CityEventDef | null { for (let i = 0; i < CITY_EVENTS.length; i++) if (CITY_EVENTS[i].id === id) return CITY_EVENTS[i]; return null; }
// Deterministische, gewichtete Auswahl aus dem Zeit-Slot (jeder Aufruf im selben Slot → gleiches Ereignis).
function pickCityEvent(slot: number): string {
    let total = 0; for (let i = 0; i < CITY_EVENTS.length; i++) total += CITY_EVENTS[i].weight;
    let h = ((slot * 2654435761) >>> 0) % total;
    for (let i = 0; i < CITY_EVENTS.length; i++) { if (h < CITY_EVENTS[i].weight) return CITY_EVENTS[i].id; h -= CITY_EVENTS[i].weight; }
    return CITY_EVENTS[0].id;
}
// Outcome eines gewählten Stadt-Events anwenden. Gibt Fehlertext zurück, wenn Kosten nicht gedeckt sind.
function applyCityOutcome(s: PlayerState, o: any): string | null {
    if (o.cost) { for (const k in o.cost) if (((s.resources as any)[k] || 0) < o.cost[k]) return "Nicht genug Rohstoffe."; for (const k in o.cost) (s.resources as any)[k] -= o.cost[k]; }
    const keys = ["food", "wood", "steel", "fuel", "gold"];
    for (let i = 0; i < keys.length; i++) if (o[keys[i]]) (s.resources as any)[keys[i]] += o[keys[i]];
    if (o.tokens) s.tokens = (s.tokens || 0) + o.tokens;
    if (o.speedup) s.speedupMinutes = (s.speedupMinutes || 0) + o.speedup;
    if (o.vip) s.vipPoints = (s.vipPoints || 0) + o.vip;
    if (o.morale) s.morale = Math.max(0, Math.min(100, (s.morale === undefined ? 50 : s.morale) + o.morale));
    if (o.population) s.population = Math.max(0, (s.population || 0) + o.population);
    if (o.troops) for (const tp in o.troops) s.troops[tp] = Math.max(0, (s.troops[tp] || 0) + o.troops[tp]);
    return null;
}

// ── S5: Erkundungs-Loot (Walkaround-Belohnung) ──
// ADDITIV. Ruinen-Hotspots in/um die Stadt; je Ort ein Cooldown + Belohnung. HQ-gestaffelt.
interface ExploreSpot { id: string; name: string; prompt: string; cooldown: number; unlockHq: number; reward: any; }
const EXPLORE_SPOTS: ExploreSpot[] = [
    { id: "collapsed_mall", name: "Eingestürztes Kaufhaus", prompt: "Zwischen den Trümmern liegt vielleicht noch Verwertbares.", cooldown: 3600, unlockHq: 1, reward: { food: 800, wood: 800 } },
    { id: "hospital_ruin", name: "Klinik-Ruine", prompt: "Medizin und Vorräte zwischen den Betten.", cooldown: 7200, unlockHq: 4, reward: { food: 1000, items: { crate_food: 1 } } },
    { id: "gas_station", name: "Alte Tankstelle", prompt: "In den Tanks könnte ein Rest Treibstoff sein.", cooldown: 5400, unlockHq: 3, reward: { fuel: 500, tokens: 2 } },
    { id: "army_depot", name: "Verlassenes Militärdepot", prompt: "Ein altes Depot – Stahl und Ausrüstung.", cooldown: 7200, unlockHq: 5, reward: { steel: 1200, tokens: 4 } },
    { id: "bank_vault", name: "Verschütteter Tresorraum", prompt: "Ein Banktresor – vielleicht noch Gold darin.", cooldown: 14400, unlockHq: 6, reward: { gold: 200, tokens: 6 } },
];
function exploreSpotDef(id: string): ExploreSpot | null { for (let i = 0; i < EXPLORE_SPOTS.length; i++) if (EXPLORE_SPOTS[i].id === id) return EXPLORE_SPOTS[i]; return null; }
const ELITE_NEST_LEVEL = 9;   // ab hier Endgame-Elite-Nester
function isEliteNest(level: number): boolean { return level >= ELITE_NEST_LEVEL; }
function eliteTokenMult(level: number): number { return isEliteNest(level) ? 1.5 : 1; }   // Elite: +50% Tokens
// Bauschlangen (Zeit-Wall): standardmäßig genau EINE gleichzeitige Baustelle – VIP-Meilensteine schalten weitere frei (LEWZ-artig).
function buildQueueSlots(vipLv: number): number { return vipLv >= 8 ? 3 : (vipLv >= 5 ? 2 : 1); }
// Loot skaliert mit der Nest-Größe (Risk/Reward) – gedeckelt durch das Energie-System.
function zombieLoot(level: number): ResBundle {
    const n = zombieCount(level);
    // Höhere Nester geben anteilig mehr der KNAPPEN Rohstoffe (Stahl/Treibstoff) – wie LEWZ: bessere Zonen, seltenere Beute.
    // Nahrung/Holz bleiben linear (früher Bedarf); Stahl/Treibstoff skalieren zusätzlich mit dem Nest-Level (später Bedarf).
    const t = 1 + (level - 1) * 0.15;
    // Wie LEWZ: Zombie-Beute ist ein SUPPLEMENT, kein Haupteinkommen. Sammeln/Produktion sind primär.
    // Deutlich reduziert (~1/4), damit die Wirtschaft Druck behält und nicht in Minuten flutet.
    return { food: 12 * n, wood: 12 * n, steel: Math.round(4 * n * t), fuel: Math.round(2 * n * t), gold: 0 };
}

// ── PvP (Spieler gegen Spieler – der 4X-Kern; aktiviert die Mauer als Verteidigung) ──
const PVP_ATTACK_ENERGY = 20;               // teurer als PvE (10)
const STARTER_SHIELD_SECONDS = 3 * 86400;   // 3 Tage Anfängerschutz (LEWZ „Beginner's Protection")
// Neuling-Boost (community-freundlich, gratis): erste 7 Tage starkes Onboarding + Aufhol-Hilfe, ohne das Endgame anzutasten.
const ROOKIE_DURATION = 7 * 86400;
function rookieActive(s: PlayerState, now: number): boolean { return (s.createdUnix || 0) > 0 && now >= s.createdUnix && (now - s.createdUnix) < ROOKIE_DURATION; }
function rookieProdBonus(s: PlayerState, now: number): number { return rookieActive(s, now) ? 0.5 : 0; }   // +50% Produktion
function rookieSpeedBonus(s: PlayerState, now: number): number { return rookieActive(s, now) ? 0.3 : 0; }   // -30% Bau-/Ausbildungszeit
const AUTO_SHIELD_AFTER_RAID_SECONDS = 1800;   // 30 min Auto-Schutz nach Plünderung – verhindert Chain-Farming (besser als LEWZ)
const SHIELD_OPTIONS = [                     // Frieden-Schilde: NUR mit verdienten Tokens (kein Echtgeld)
    { hours: 8, cost: 20 }, { hours: 24, cost: 50 }, { hours: 72, cost: 120 },
];
// Mauer-Türme: viel Leben, moderater Angriff – hohe Mauer macht deine Basis teuer zu knacken.
// Das ist die FLACHE Turm-Komponente (verteidigt auch eine leere Basis).
function wallDefenseForce(level: number): { offense: number; health: number } {
    if (level <= 0) return { offense: 0, health: 0 };
    return { offense: 6 * level * level, health: 80 * level * level };
}
function wallMight(level: number): number { const w = wallDefenseForce(level); return battleMight(w.offense, w.health); }
// Fortifikation: die Mauer verstärkt ZUSÄTZLICH die Zähigkeit der Garnison, die sie schützt (LEWZ-artige „Wall-Protection").
// Dadurch bleibt die Mauer immer relevant – sie skaliert per Konstruktion mit der verteidigten Armee, statt von
// exponentiell wachsenden Truppen überschwemmt zu werden. Gedeckelt, damit ein stärkerer Angreifer weiter gewinnt.
function wallFortifyPct(level: number): number { return level <= 0 ? 0 : Math.min(0.5, 0.015 * level); }   // +1,5% Garnison-Zähigkeit je Stufe, max +50%
// Lager schützt eine Menge je Rohstoff vor Plünderung (wächst mit Level; Überschuss ist beutbar).
function warehouseProtect(level: number): number { return Math.round(2000 + 5000 * level * level); }
// Fallen: einmalige Verteidigungsschicht – dezimieren den Angreifer VOR dem Kampf (auch bei dessen Sieg), werden verbraucht.
const TRAP_COST: Partial<ResBundle> = { wood: 200, steel: 150 };
function maxTraps(wallLevel: number): number { return wallLevel * 20; }   // Mauer nötig, um Fallen zu stellen

// ── Angriffs-Energie (wie LEWZ Ausdauer): deckelt Loot-Farming ──
const MAX_ENERGY_BASE = 100;
const ENERGY_REGEN_SECONDS = 90;   // 1 Energie je 90 s (~2,5 h für volle Leiste)
const ATTACK_ENERGY_COST = 10;     // je Angriff
function maxEnergy(vipLevel: number): number { return MAX_ENERGY_BASE + vipLevel * 10; }   // VIP: +10 Max je Level
function hospitalCapacity(hospitalLevel: number): number {
    return hospitalLevel > 0 ? 20 + 30 * hospitalLevel : 0;
}

// Marschzeit je Richtung (Sekunden) – härtere Nester liegen weiter weg.
function marchSeconds(level: number): number { return 20 + level * 8; }

// Beschleunigen (wie LEWZ): Timer <= 5 min gratis überspringen, sonst 1 Token je angefangener Minute.
const FREE_SKIP_SECONDS = 300;
function speedupTokenCost(remainingSeconds: number): number { return remainingSeconds <= FREE_SKIP_SECONDS ? 0 : Math.ceil(remainingSeconds / 60); }

// ── VIP (levelbar durch VIP-Punkte; permanente Boni wie LEWZ) ──
const VIP_THRESHOLDS = [0, 100, 300, 700, 1500, 3000, 6000, 12000, 24000, 48000, 100000];   // Level 0..10
function vipLevel(points: number): number {
    let lv = 0;
    for (let i = 1; i < VIP_THRESHOLDS.length; i++) if ((points || 0) >= VIP_THRESHOLDS[i]) lv = i;
    return lv;
}
function vipNextThreshold(points: number): number {
    const lv = vipLevel(points);
    return lv + 1 < VIP_THRESHOLDS.length ? VIP_THRESHOLDS[lv + 1] : VIP_THRESHOLDS[VIP_THRESHOLDS.length - 1];
}
function vipProdBonus(level: number): number { return level * 0.02; }          // +2% Produktion je VIP-Level
function vipTroopBonus(level: number): number { return level * 0.015; }         // +1,5% Truppen atk/def je VIP-Level
function vipFreeSkipSeconds(level: number): number { return FREE_SKIP_SECONDS + level * 60; }   // +1 min Gratis-Skip je Level
function vipSpeedBonus(level: number): number { return Math.min(0.30, level * 0.02); }          // −2% Bau-/Ausbildungszeit je Level, max −30%
function vipLootBonus(level: number): number { return level * 0.03; }           // +3% Beute/Tokens/Speedups je VIP-Level
// VIP-Tagestruhe (LEWZ-artig; VIP wird verdient, nicht gekauft → fair). Skaliert mit VIP-Level.
function vipChestReward(vipLv: number): { tokens: number; speedup: number; food: number; wood: number; steel: number; fuel: number } {
    return { tokens: 5 + vipLv * 3, speedup: vipLv * 5, food: 500 * (vipLv + 1), wood: 500 * (vipLv + 1), steel: 150 * (vipLv + 1), fuel: 60 * (vipLv + 1) };
}
// Allianz-Mitgliedschaftsbonus (Community-Anreiz): +10% Produktion, −5% Bau-/Ausbildungszeit.
const ALLIANCE_PROD_BONUS = 0.10;
const ALLIANCE_SPEED_BONUS = 0.05;
function allianceProdBonus(s: PlayerState): number { return s.inAlliance ? ALLIANCE_PROD_BONUS : 0; }
function allianceBuildSpeed(s: PlayerState): number { return s.inAlliance ? ALLIANCE_SPEED_BONUS : 0; }
const HELP_SECONDS = 120;          // je Allianz-Hilfe wird der Bau-Timer um 2 min verkürzt (LEWZ-Kooperation)
const HELP_MAX_PER_BUILD = 20;     // maximal 20 Hilfen je Bau
// Allianz-Forschung: Mitglieder spenden Rohstoffe → Allianz-Level → Produktionsbonus für ALLE Mitglieder.
const ALLIANCE_DONATE_COST: ResBundle = { food: 5000, wood: 5000, steel: 0, fuel: 0, gold: 0 };
const ALLIANCE_DONATE_POINTS = 100;
function allianceTechLevel(points: number): number { return Math.min(20, Math.floor((points || 0) / 500)); }   // 500 Punkte je Stufe, max 20
function allianceTechNext(points: number): number { return (allianceTechLevel(points) + 1) * 500; }
function allianceTechBonus(level: number): number { return level * 0.015; }   // +1,5% Produktion je Allianz-Stufe (für alle)

// Zombie-Kill-Belohnungen (abhängig vom Nest-Level).
function vipPointsForKill(level: number): number { return level * 6; }                          // VIP-Fortschritt aus Kills etwas gestreckt
function speedupMinutesForKill(level: number): number { return Math.max(1, Math.round(level * 0.5)); }   // Speedups aus Kills stark reduziert (kein Timer-Aushebeln)
function shardsForKill(level: number): number { return isEliteNest(level) ? Math.round(2 + (level - ELITE_NEST_LEVEL)) : 0; }   // D2: Splitter nur aus Elite-Nestern

// ── Weltboss (geteiltes Community-Ziel; Schadens-Rennen, skaliert mit Boss-Level) ──
const WORLD_BOSS_ENERGY = 15;
function worldBossMaxHp(level: number): number { return Math.round(50000 * Math.pow(1.6, level - 1)); }
function worldBossRetaliation(level: number): number { return Math.min(0.4, 0.05 + level * 0.01); }   // Armee-Verlustanteil pro Angriff
// Belohnung pro Angriff = anteilig am getroffenen Boss-HP (Schadens-Rennen; keine Offline-Verteilung nötig).
function worldBossReward(damage: number, maxHp: number): { tokens: number; speedup: number; vip: number } {
    const pct = Math.min(1, damage / Math.max(1, maxHp));
    return { tokens: Math.round(pct * 40) + 1, speedup: Math.round(pct * 60), vip: Math.round(pct * 200) + 5 };
}

// ── Helden/Offiziere (kleine Klassen-Boni + je eine 10-min-Fähigkeit) ──
const HERO_ABILITY_SECONDS = 600;    // 10-Minuten-Buff
const HERO_COOLDOWN_SECONDS = 3600;  // 1 h Abklingzeit
const HERO_MAX_LEVEL = 10;           // Helden-Sterne (LEWZ-artig)
function heroLevelMult(level: number): number { return 1 + (Math.max(1, level) - 1) * 0.15; }   // Stufe 1 = ×1,0 … Stufe 10 = ×2,35 auf den Passiv-Bonus
function heroUpgradeCost(id: string, targetLevel: number): number { return Math.round(HEROES[id].cost * 0.4 * targetLevel); }   // Tokens

// atk/tough = kleine Multiplikatoren je Truppenklasse; vsZombie = extra gegen Nester; march = Anmarsch-Rabatt.
const HEROES: { [id: string]: any } = {
    bastion: {
        name: "Bastion", classes: ["Miliz"], cost: 200,
        desc: "Panzert die Miliz: +4% Angriff, +6% Zähigkeit.",
        atk: { Infantry: 0.04 }, tough: { Infantry: 0.06 },
        abilityName: "Schildwall", abilityDesc: "10 min: +10% Miliz-Zähigkeit.",
        ability: { tough: { Infantry: 0.10 } },
    },
    vega: {
        name: "Vega", classes: ["Schützen"], cost: 200,
        desc: "Scharfschützin: +6% Schützen-Angriff.",
        atk: { Shooter: 0.06 }, tough: {},
        abilityName: "Präzision", abilityDesc: "10 min: +10% Schützen-Angriff.",
        ability: { atk: { Shooter: 0.10 } },
    },
    diesel: {
        name: "Diesel", classes: ["Fahrzeuge"], cost: 250,
        desc: "Mechaniker: +5% Fahrzeug-Angriff & -Zähigkeit (Schaden/Leben/Panzerung).",
        atk: { Vehicle: 0.05 }, tough: { Vehicle: 0.05 },
        abilityName: "Überladung", abilityDesc: "10 min: +8% Fahrzeug-Angriff & -Zähigkeit.",
        ability: { atk: { Vehicle: 0.08 }, tough: { Vehicle: 0.08 } },
    },
    falke: {
        name: "Falke", classes: ["Schützen", "Fahrzeuge"], cost: 300,
        desc: "Mobile Feuerkraft: +3% Angriff für Schützen & Fahrzeuge.",
        atk: { Shooter: 0.03, Vehicle: 0.03 }, tough: {},
        abilityName: "Blitzangriff", abilityDesc: "10 min: +6% Angriff für Schützen & Fahrzeuge.",
        ability: { atk: { Shooter: 0.06, Vehicle: 0.06 } },
    },
    wall: {
        name: "Wall", classes: ["Miliz", "Schützen"], cost: 300,
        desc: "Formationsführer: +3% Zähigkeit für Miliz & Schützen.",
        atk: { Shooter: 0.02 }, tough: { Infantry: 0.03, Shooter: 0.03 },
        abilityName: "Formation", abilityDesc: "10 min: +6% Zähigkeit für Miliz & Schützen.",
        ability: { tough: { Infantry: 0.06, Shooter: 0.06 } },
    },
    kolben: {
        name: "Kolben", classes: ["Miliz", "Fahrzeuge"], cost: 300,
        desc: "Brecher: +3% Fahrzeug-Angriff, +3% Miliz-/Fahrzeug-Zähigkeit.",
        atk: { Vehicle: 0.03 }, tough: { Infantry: 0.03, Vehicle: 0.03 },
        abilityName: "Rammbock", abilityDesc: "10 min: +6% Fahrzeug-Angriff & +6% Miliz-Zähigkeit.",
        ability: { atk: { Vehicle: 0.06 }, tough: { Infantry: 0.06 } },
    },
    schnitter: {
        name: "Schnitter", classes: ["Zombie-Jäger"], cost: 400,
        desc: "Zombie-Spezialist: +5% gegen Nester, -10% Anmarschzeit.",
        atk: {}, tough: {}, vsZombie: 0.05, march: 0.10,
        abilityName: "Kopfgeld", abilityDesc: "10 min: +10% gegen Zombies, -25% Anmarsch.",
        ability: { vsZombie: 0.10, march: 0.25 },
    },
};

function addHeroEffect(atk: any, tough: any, src: any, mult?: number): void {
    const m = mult === undefined ? 1 : mult;
    if (src.atk) for (const k in src.atk) atk[k] = (atk[k] || 0) + src.atk[k] * m;
    if (src.tough) for (const k in src.tough) tough[k] = (tough[k] || 0) + src.tough[k] * m;
}

// ── S7: Helden-Ausrüstung (dauerhafte Klassen-Boni, mit Tokens craftbar) ──
// ADDITIV. 3 Slots je Held (weapon/armor/relic); Bonus wirkt auf die Klassen, die der Held ohnehin verstärkt.
interface HeroGearDef { name: string; slot: string; atk: number; tough: number; cost: number; }
const HERO_GEAR: { [id: string]: HeroGearDef } = {
    scope: { name: "Zielfernrohr", slot: "weapon", atk: 0.04, tough: 0, cost: 100 },
    barrel: { name: "Verstärkter Lauf", slot: "weapon", atk: 0.06, tough: 0, cost: 220 },
    vest: { name: "Schutzweste", slot: "armor", atk: 0, tough: 0.04, cost: 100 },
    plating: { name: "Schwere Panzerung", slot: "armor", atk: 0, tough: 0.06, cost: 220 },
    relic_edge: { name: "Relikt: Klinge", slot: "relic", atk: 0.05, tough: 0.02, cost: 320 },
    relic_ward: { name: "Relikt: Bollwerk", slot: "relic", atk: 0.02, tough: 0.05, cost: 320 },
};
// Die Klassen, die ein Held beeinflusst (Schnittmenge aus seinen atk/tough-Boni) – dorthin wirkt die Ausrüstung.
function heroClassKeys(h: any): string[] {
    const set: { [k: string]: boolean } = {};
    if (h.atk) for (const k in h.atk) set[k] = true;
    if (h.tough) for (const k in h.tough) set[k] = true;
    const out: string[] = []; for (const k in set) out.push(k); return out;
}

// ── D2: Helden-Skill-Bäume (mit Helden-Splittern freischaltbar) ──
// Je Held 3 Fähigkeiten in fester Reihenfolge; verstärken seine eigenen Klassen-Boni (datengetrieben abgeleitet).
const HERO_SKILL_TIERS = [
    { n: "I", reqLevel: 2, cost: 20, f: 0.5 },
    { n: "II", reqLevel: 5, cost: 55, f: 0.8 },
    { n: "III", reqLevel: 8, cost: 130, f: 1.25 },
];
function heroSkillDefs(id: string): any[] {
    const h = HEROES[id]; if (!h) return [];
    return HERO_SKILL_TIERS.map(function (t, i) {
        const eff: any = { atk: {}, tough: {}, vsZombie: 0, march: 0 };
        if (h.atk) for (const k in h.atk) eff.atk[k] = h.atk[k] * t.f;
        if (h.tough) for (const k in h.tough) eff.tough[k] = h.tough[k] * t.f;
        if (h.vsZombie) eff.vsZombie = h.vsZombie * t.f;
        if (h.march) eff.march = h.march * t.f;
        return { id: id + "_s" + (i + 1), tier: i + 1, name: h.name + " – Fähigkeit " + t.n, reqLevel: t.reqLevel, cost: t.cost, effect: eff };
    });
}

function heroCombatBonus(s: PlayerState, now: number): any {
    const atk: any = { Infantry: 0, Shooter: 0, Vehicle: 0 };
    const tough: any = { Infantry: 0, Shooter: 0, Vehicle: 0 };
    let vsZombie = 0;
    const hs = s.heroes || {};
    for (const id in HEROES) {
        const st = hs[id];
        if (!st || !st.owned) continue;
        const h = HEROES[id];
        const lvMult = heroLevelMult(st.level || 1);   // Passiv-Bonus skaliert mit Helden-Stufe
        addHeroEffect(atk, tough, h, lvMult);
        vsZombie += (h.vsZombie || 0) * lvMult;
        if (st.buffUntil && st.buffUntil > now && h.ability) {   // Fähigkeit bleibt fix (Burst)
            addHeroEffect(atk, tough, h.ability);
            vsZombie += h.ability.vsZombie || 0;
        }
        // S7: ausgerüstete Gegenstände → dauerhafte Boni auf die Klassen des Helden
        const eq = st.equip || {};
        const ks = heroClassKeys(h);
        for (const slot in eq) {
            const g = HERO_GEAR[eq[slot]]; if (!g) continue;
            for (let ci = 0; ci < ks.length; ci++) { atk[ks[ci]] = (atk[ks[ci]] || 0) + g.atk; tough[ks[ci]] = (tough[ks[ci]] || 0) + g.tough; }
        }
        // D2: freigeschaltete Skills (verstärken die Klassen-Boni des Helden)
        const stTier = st.skillTier || 0;
        if (stTier > 0) {
            const sk = heroSkillDefs(id);
            for (let si = 0; si < stTier && si < sk.length; si++) {
                const e = sk[si].effect;
                for (const k in e.atk) atk[k] = (atk[k] || 0) + e.atk[k];
                for (const k in e.tough) tough[k] = (tough[k] || 0) + e.tough[k];
                vsZombie += e.vsZombie || 0;
            }
        }
    }
    return { atk: atk, tough: tough, vsZombie: vsZombie };
}

function heroMarchBonus(s: PlayerState, now: number): number {
    let m = 0;
    const hs = s.heroes || {};
    for (const id in HEROES) {
        const st = hs[id];
        if (!st || !st.owned) continue;
        const h = HEROES[id];
        m += (h.march || 0) * heroLevelMult(st.level || 1);
        if (st.buffUntil && st.buffUntil > now && h.ability) m += h.ability.march || 0;
        const stTier = st.skillTier || 0;   // D2: Skill-Marschboni
        if (stTier > 0) { const sk = heroSkillDefs(id); for (let si = 0; si < stTier && si < sk.length; si++) m += sk[si].effect.march || 0; }
    }
    return Math.min(0.6, m);
}

// ── Event-Bazaar (Fair-to-Play: Tokens statt Echtgeld, täglich rotierend) ──
interface BazaarOffer {
    id: string; name: string; cost: number;   // Kosten in Event-Tokens
    reward: Partial<ResBundle>;
    troops: { [t: string]: number } | null;
    day: number;   // Wochentag 0-6 (0=So); -1 = täglich verfügbar
    limit: number; // maximale Käufe pro Tag (LEWZ-artiger Vorrat)
    desc: string;
}

const BAZAAR: BazaarOffer[] = [
    { id: "daily_food", name: "Nahrungspaket", cost: 4, reward: { food: 5000 }, troops: null, day: -1, limit: 3, desc: "+5000 Nahrung" },
    { id: "daily_wood", name: "Materialpaket", cost: 4, reward: { wood: 5000 }, troops: null, day: -1, limit: 3, desc: "+5000 Material" },
    { id: "steel_pack", name: "Stahlpaket", cost: 8, reward: { steel: 2500 }, troops: null, day: 1, limit: 2, desc: "+2500 Stahl" },
    { id: "fuel_pack", name: "Treibstoffpaket", cost: 8, reward: { fuel: 1500 }, troops: null, day: 2, limit: 2, desc: "+1500 Treibstoff" },
    { id: "militia_pack", name: "Miliz-Trupp", cost: 10, reward: {}, troops: { Infantry: 25 }, day: 3, limit: 2, desc: "+25 Miliz" },
    { id: "shooter_pack", name: "Schützen-Trupp", cost: 16, reward: {}, troops: { Shooter: 15 }, day: 4, limit: 2, desc: "+15 Schützen" },
    { id: "gold_pack", name: "Goldbeutel", cost: 12, reward: { gold: 500 }, troops: null, day: 5, limit: 1, desc: "+500 Gold" },
    { id: "mega_res", name: "Großes Rohstoffpaket", cost: 20, reward: { food: 8000, wood: 8000, steel: 3000, fuel: 1500 }, troops: null, day: 6, limit: 1, desc: "Alles auf einmal" },
    { id: "vehicle_pack", name: "Fahrzeug-Trupp", cost: 30, reward: {}, troops: { Vehicle: 8 }, day: 0, limit: 1, desc: "+8 Fahrzeuge" },
];

function todaysOffers(dow: number): BazaarOffer[] {
    return BAZAAR.filter(function (o) { return o.day === -1 || o.day === dow; });
}

// Täglicher Login-Bonus (steigt leicht mit der Streak).
// 7-Tage-Login-Kalender wie LEWZ: Belohnung steigt Tag 1→7, Tag 7 ist ein Meilenstein (Speedup),
// danach wiederholt sich der Zyklus – jede abgeschlossene Woche skaliert alles zusätzlich hoch (Langzeit-Bindung).
function dailyReward(streak: number): { tokens: number; food: number; wood: number; steel: number; fuel: number; speedup: number; day: number } {
    const s = Math.max(1, streak);
    const day = ((s - 1) % 7) + 1;          // Wochentag im 7-Tage-Zyklus (1..7)
    const week = Math.floor((s - 1) / 7);   // abgeschlossene Wochen (0,1,2,…)
    const scale = 1 + week * 0.5;           // jede weitere Woche +50%
    return {
        tokens: Math.round((4 + day * 2) * scale),     // Tag 1 = 6 … Tag 7 = 18 (×Wochenfaktor)
        food: Math.round(700 * day * scale),
        wood: Math.round(700 * day * scale),
        steel: Math.round(200 * day * scale),
        fuel: Math.round(70 * day * scale),
        speedup: day === 7 ? 30 + week * 15 : 0,       // Tag-7-Meilenstein: Speedup-Minuten
        day: day,
    };
}

// ── Event-Rotation (aktives Verdienen von Speedups – Kern der „5-Jahre ohne Speedup"-Vision) ──
// Deterministisch aus der Uhrzeit: alle 3 h rotiert ein Fokus-Event, das genau EINE Aktivität belohnt.
// Zusätzlich läuft eine Tages-Challenge, die JEDE Aktivität zählt → „sei aktiver als die anderen".
// Speedups gibt es NUR hier + durch Zombies/Raids – niemals durch Echtgeld.
const EVENT_SLOT_SECONDS = 10800;   // 3 Stunden je Fokus-Event

interface EventType { id: string; name: string; desc: string; action: string; spKind: string; }
const EVENT_TYPES: EventType[] = [
    { id: "zombie", name: "Zombie-Ansturm", desc: "Besiege Zombie-Nester", action: "kill", spKind: "train" },
    { id: "build", name: "Baurausch", desc: "Stelle Gebäude-Ausbauten fertig", action: "build", spKind: "build" },
    { id: "train", name: "Waffenschmiede", desc: "Bilde Truppen aus", action: "train", spKind: "train" },
    { id: "gather", name: "Sammelfieber", desc: "Sammle Rohstoffe auf der Karte", action: "gather", spKind: "build" },
    { id: "research", name: "Forschungsdrang", desc: "Schließe Forschungen ab", action: "research", spKind: "research" },
    { id: "raid", name: "Plündertour", desc: "Raide Überlebenden-Basen", action: "raid", spKind: "train" },
];
// „Zufällige", aber deterministische Rotation (jeder Spieler sieht dasselbe aktive Event).
function activeEventType(slot: number): EventType {
    const h = ((slot * 2654435761) >>> 0) % EVENT_TYPES.length;
    return EVENT_TYPES[h];
}
// Fokus-Event-Meilensteine (in 3 h aktiv erreichbar). sp → Kategorie-Topf des Events (spKind).
const EVENT_MILESTONES: { points: number; sp: number; tokens: number; vip: number }[] = [
    { points: 40, sp: 20, tokens: 5, vip: 0 },
    { points: 100, sp: 45, tokens: 10, vip: 60 },
    { points: 200, sp: 90, tokens: 20, vip: 150 },
];
// Tages-Challenge (zählt ALLE Aktivität; sp → General-Topf). Braucht anhaltende Aktivität über den Tag.
const DAILY_CHALLENGE_MILESTONES: { points: number; sp: number; tokens: number; vip: number }[] = [
    { points: 150, sp: 30, tokens: 8, vip: 50 },
    { points: 400, sp: 70, tokens: 15, vip: 120 },
    { points: 800, sp: 150, tokens: 30, vip: 300 },
];
// Punkte-Wert einer Aktion (gemeinsam für Fokus- + Tages-Challenge).
// Pro Aktion gedeckelt (EVENT_MAG_CAP), damit „über den Tag aktiv sein" zählt – nicht eine einzelne Riesen-Aktion.
const EVENT_MAG_CAP = 50;
function eventMagnitude(action: string, a: number, b: number): number {
    let m = 0;
    if (action === "kill") m = 3 + a * 2;        // a = Nest-Level
    else if (action === "raid") m = 4 + a * 2;   // a = Basis-Level
    else if (action === "build") m = 5 + a * 3;  // a = neues Gebäude-Level
    else if (action === "train") m = a;          // a = ausgebildete Anzahl
    else if (action === "gather") m = Math.round(a / 400);   // a = gesammelte Menge
    else if (action === "research") m = 15 + a * 5;   // a = neue Forschungsstufe
    return Math.min(EVENT_MAG_CAP, m);
}
function grantEventSp(s: PlayerState, mins: number, kind: string): void {
    if (!mins) return;
    if (kind === "build") s.speedupBuild = (s.speedupBuild || 0) + mins;
    else if (kind === "train") s.speedupTrain = (s.speedupTrain || 0) + mins;
    else if (kind === "research") s.speedupResearch = (s.speedupResearch || 0) + mins;
    else if (kind === "heal") s.speedupHeal = (s.speedupHeal || 0) + mins;
    else s.speedupMinutes = (s.speedupMinutes || 0) + mins;
}
function ensureEvent(s: PlayerState, now: number): void {
    if (!s.event) s.event = { slot: -1, points: 0, claimed: [], daySlot: -1, dayPoints: 0, dayClaimed: [] };
    const slot = Math.floor(now / EVENT_SLOT_SECONDS);
    if (s.event.slot !== slot) { s.event.slot = slot; s.event.points = 0; s.event.claimed = []; }
    const day = Math.floor(now / 86400);
    if (s.event.daySlot !== day) { s.event.daySlot = day; s.event.dayPoints = 0; s.event.dayClaimed = []; }
}
// Aktivität verbuchen: erhöht Fokus-Event (falls Aktion passt) + Tages-Challenge, vergibt fällige Belohnungen.
function addEvent(s: PlayerState, action: string, a: number, b: number, now: number): void {
    ensureEvent(s, now);
    const mag = eventMagnitude(action, a, b);
    if (mag <= 0) return;
    const et = activeEventType(s.event.slot);
    if (et.action === action) s.event.points += mag;
    s.event.dayPoints += mag;
    for (let i = 0; i < EVENT_MILESTONES.length; i++) {
        const ms = EVENT_MILESTONES[i];
        if (s.event.points >= ms.points && s.event.claimed.indexOf(i) < 0) {
            s.event.claimed.push(i);
            grantEventSp(s, ms.sp, et.spKind);
            s.tokens = (s.tokens || 0) + ms.tokens;
            s.vipPoints = (s.vipPoints || 0) + ms.vip;
        }
    }
    for (let i = 0; i < DAILY_CHALLENGE_MILESTONES.length; i++) {
        const ms = DAILY_CHALLENGE_MILESTONES[i];
        if (s.event.dayPoints >= ms.points && s.event.dayClaimed.indexOf(i) < 0) {
            s.event.dayClaimed.push(i);
            s.speedupMinutes = (s.speedupMinutes || 0) + ms.sp;   // General
            s.tokens = (s.tokens || 0) + ms.tokens;
            s.vipPoints = (s.vipPoints || 0) + ms.vip;
        }
    }
}

// ── Inventar-Gegenstände (auf Vorrat, aktiv einsetzbar – LEWZ-Taschen-Prinzip) ──
// Kisten schützen Rohstoffe vor Plünderung (man öffnet sie erst bei Bedarf) und puffern Lager-Überlauf.
// Speedup-Packs wandern gezielt in den passenden Topf, wenn der Spieler sie einsetzt.
interface ItemDef { name: string; desc: string; kind: string; res?: keyof ResBundle; amount?: number; spKind?: string; minutes?: number; }
const ITEMS: { [id: string]: ItemDef } = {
    crate_food: { name: "Nahrungskiste", desc: "+8.000 Nahrung", kind: "res", res: "food", amount: 8000 },
    crate_wood: { name: "Materialkiste", desc: "+8.000 Material", kind: "res", res: "wood", amount: 8000 },
    crate_steel: { name: "Stahlkiste", desc: "+3.000 Stahl", kind: "res", res: "steel", amount: 3000 },
    crate_fuel: { name: "Treibstoffkiste", desc: "+1.500 Treibstoff", kind: "res", res: "fuel", amount: 1500 },
    sp_general: { name: "Speedup 60 min", desc: "+60 min General-Speedup", kind: "sp", spKind: "general", minutes: 60 },
    sp_build: { name: "Bau-Speedup 60 min", desc: "+60 min Bau-Speedup", kind: "sp", spKind: "build", minutes: 60 },
    sp_train: { name: "Ausbildungs-Speedup 60 min", desc: "+60 min Ausbildungs-Speedup", kind: "sp", spKind: "train", minutes: 60 },
};
function grantItem(s: PlayerState, id: string, n: number): void { if (!s.items) s.items = {}; s.items[id] = (s.items[id] || 0) + n; }
function useItem(s: PlayerState, id: string): string | null {
    const def = ITEMS[id]; if (!def) return "Unbekannter Gegenstand.";
    if (!s.items || (s.items[id] || 0) <= 0) return "Nicht im Inventar.";
    if (def.kind === "res" && def.res) s.resources[def.res] += def.amount || 0;
    else if (def.kind === "sp") grantEventSp(s, def.minutes || 0, def.spKind || "general");
    else return "Gegenstand nicht einsetzbar.";
    s.items[id] -= 1;
    return null;
}

// ── Forschung (Labor gibt dauerhafte Boni; LEWZ-Techbaum) ──
interface ResearchDef {
    name: string; category: string; maxLevel: number;
    baseCost: Partial<ResBundle>; baseSeconds: number;
    unlockLab: number; effect: string; perLevel: number; desc: string;
}

const RESEARCH: { [id: string]: ResearchDef } = {
    econ_food: { name: "Landwirtschaft", category: "Wirtschaft", maxLevel: 10, baseCost: { food: 300, wood: 400 }, baseSeconds: 120, unlockLab: 1, effect: "prod_food", perLevel: 0.05, desc: "+5% Nahrungsproduktion je Stufe" },
    econ_all: { name: "Logistik", category: "Wirtschaft", maxLevel: 10, baseCost: { wood: 500, steel: 200 }, baseSeconds: 180, unlockLab: 3, effect: "prod_all", perLevel: 0.03, desc: "+3% gesamte Produktion je Stufe" },
    mil_atk: { name: "Waffenkunde", category: "Militär", maxLevel: 10, baseCost: { food: 400, steel: 300 }, baseSeconds: 180, unlockLab: 2, effect: "atk", perLevel: 0.04, desc: "+4% Truppen-Angriff je Stufe" },
    mil_def: { name: "Panzerung", category: "Militär", maxLevel: 10, baseCost: { wood: 400, steel: 400 }, baseSeconds: 180, unlockLab: 2, effect: "def", perLevel: 0.04, desc: "+4% Truppen-Zähigkeit je Stufe" },
    mil_vs_zombie: { name: "Zombie-Taktik", category: "Militär", maxLevel: 10, baseCost: { food: 500, steel: 350 }, baseSeconds: 240, unlockLab: 4, effect: "vs_zombie", perLevel: 0.05, desc: "+5% Angriff UND Zähigkeit gegen Zombies je Stufe" },
    econ_gather: { name: "Tragkraft", category: "Wirtschaft", maxLevel: 10, baseCost: { wood: 450, steel: 250 }, baseSeconds: 200, unlockLab: 3, effect: "gather", perLevel: 0.06, desc: "+6% Sammelausbeute je Stufe" },
    econ_train: { name: "Drillmethoden", category: "Wirtschaft", maxLevel: 10, baseCost: { food: 350, wood: 350 }, baseSeconds: 150, unlockLab: 2, effect: "train_speed", perLevel: 0.03, desc: "−3% Ausbildungszeit je Stufe" },
    mil_march: { name: "Marschbefehl", category: "Militär", maxLevel: 10, baseCost: { food: 300, fuel: 200 }, baseSeconds: 160, unlockLab: 3, effect: "march", perLevel: 0.03, desc: "−3% Marschzeit je Stufe" },
    def_hospital: { name: "Feldlazarett", category: "Verteidigung", maxLevel: 10, baseCost: { wood: 400, steel: 300 }, baseSeconds: 200, unlockLab: 4, effect: "hospital", perLevel: 0.08, desc: "+8% Lazarett-Kapazität je Stufe" },
    mil_loot: { name: "Plünderung", category: "Militär", maxLevel: 10, baseCost: { food: 450, steel: 300 }, baseSeconds: 220, unlockLab: 3, effect: "loot", perLevel: 0.05, desc: "+5% Beute aus Kämpfen (PvE & PvP) je Stufe" },
    def_wall: { name: "Festungsbau", category: "Verteidigung", maxLevel: 10, baseCost: { wood: 500, steel: 400 }, baseSeconds: 240, unlockLab: 5, effect: "wall_def", perLevel: 0.06, desc: "+6% Mauer-Verteidigung je Stufe" },
    econ_energy: { name: "Ausdauertraining", category: "Wirtschaft", maxLevel: 10, baseCost: { food: 400, wood: 300 }, baseSeconds: 200, unlockLab: 4, effect: "energy_regen", perLevel: 0.04, desc: "+4% Energie-Regeneration je Stufe" },
    // ── S8: Doktrinen – EINE unwiderrufliche Wahl (Build-Identität). Nutzen bestehende Effekt-Keys. ──
    doctrine_offense: { name: "Doktrin: Offensive", category: "Doktrin", maxLevel: 1, baseCost: { food: 6000, steel: 4000 }, baseSeconds: 3600, unlockLab: 5, effect: "atk", perLevel: 0.15, desc: "Endgültige Wahl: +15% Truppen-Angriff (schließt die anderen Doktrinen aus)" },
    doctrine_defense: { name: "Doktrin: Verteidigung", category: "Doktrin", maxLevel: 1, baseCost: { wood: 6000, steel: 4000 }, baseSeconds: 3600, unlockLab: 5, effect: "def", perLevel: 0.15, desc: "Endgültige Wahl: +15% Truppen-Zähigkeit (schließt die anderen Doktrinen aus)" },
    doctrine_logistics: { name: "Doktrin: Logistik", category: "Doktrin", maxLevel: 1, baseCost: { food: 5000, wood: 5000 }, baseSeconds: 3600, unlockLab: 5, effect: "prod_all", perLevel: 0.12, desc: "Endgültige Wahl: +12% gesamte Produktion (schließt die anderen Doktrinen aus)" },
};
// S8: Doktrin-Gruppe – ist eine gewählt, sind die anderen gesperrt (unwiderruflich).
const DOCTRINES = ["doctrine_offense", "doctrine_defense", "doctrine_logistics"];
function otherDoctrineChosen(s: PlayerState, id: string): boolean {
    if (DOCTRINES.indexOf(id) < 0) return false;
    for (let i = 0; i < DOCTRINES.length; i++) { const d = DOCTRINES[i]; if (d !== id && ((s.research && s.research[d]) || 0) > 0) return true; }
    return false;
}

function researchCost(id: string, targetLevel: number): ResBundle {
    const b = RESEARCH[id].baseCost;
    const f = Math.pow(1.3, targetLevel - 1);
    return {
        food: Math.round((b.food || 0) * f), wood: Math.round((b.wood || 0) * f),
        steel: Math.round((b.steel || 0) * f), fuel: Math.round((b.fuel || 0) * f), gold: Math.round((b.gold || 0) * f),
    };
}
// Forschung ist ein mehrwöchiger Parallel-Track (permanente Boni): base ×3, Wachstum 1.55.
// So ist Forschung eine echte strategische Investition statt in Stunden „durchgeklickt".
const RESEARCH_TIME_MULT = 3;
function researchSeconds(id: string, targetLevel: number): number {
    return Math.round(RESEARCH[id].baseSeconds * RESEARCH_TIME_MULT * Math.pow(1.55, targetLevel - 1));
}
function researchBonus(s: PlayerState, key: string): number {
    let b = 0;
    for (const id in RESEARCH) {
        const d = RESEARCH[id];
        if (d.effect === key) { const lv = (s.research && s.research[id]) || 0; b += lv * d.perLevel; }
    }
    return b;
}

// Kosten pro Einheit × Anzahl.
function trainCost(type: string, count: number): ResBundle {
    const d = troopDef(type); const c = d ? d.costPerUnit : emptyRes();
    return {
        food: (c.food || 0) * count, wood: (c.wood || 0) * count, steel: (c.steel || 0) * count,
        fuel: (c.fuel || 0) * count, gold: (c.gold || 0) * count,
    };
}

function covers(res: ResBundle, cost: ResBundle): boolean {
    return res.food >= cost.food && res.wood >= cost.wood && res.steel >= cost.steel && res.fuel >= cost.fuel && res.gold >= cost.gold;
}

function subtractRes(res: ResBundle, cost: ResBundle): void {
    res.food -= cost.food; res.wood -= cost.wood; res.steel -= cost.steel; res.fuel -= cost.fuel; res.gold -= cost.gold;
}
