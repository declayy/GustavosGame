const test = require('node:test');
const assert = require('node:assert/strict');
const { loadGame, clone } = require('./helpers.cjs');
const NOW = 1000000;
const building = (type, level, finishUnix = 0) => ({ type, level, finishUnix, i: 0, j: 0 });
function player(game, now = NOW) {
  const s = game.newPlayer(now);
  s.createdUnix = 0;
  s.resources = { food: 0, wood: 0, steel: 0, fuel: 0, gold: 0 };
  s.buildings = [building('Farm', 1)];
  return s;
}
function close(actual, expected, label = '') {
  assert.ok(Math.abs(actual - expected) < 1e-8, `${label}: expected ${expected}, got ${actual}`);
}
function sameEconomy(a, b) {
  for (const key of Object.keys(a.resources)) close(a.resources[key], b.resources[key], key);
  for (const key of ['population', 'morale', 'energy']) close(a[key], b[key], key);
  for (const key of ['buildings', 'research', 'troops', 'wounded', 'tokens', 'vipPoints', 'event', 'daily', 'cityEvent', 'incomingRaid', 'lastRaidUnix', 'lastBattle', 'reports', 'wallLevel']) {
    assert.deepEqual(clone(a[key]), clone(b[key]), key);
  }
}

test('initial construction produces nothing before its exact completion', () => {
  const g = loadGame(), s = player(g);
  s.buildings[0] = building('Farm', 0, NOW + 3600);
  g.accrue(s, NOW + 3600);
  assert.equal(s.resources.food, 0);
  assert.equal(s.buildings[0].level, 1);
  g.accrue(s, NOW + 7200);
  close(s.resources.food, 120);
});

test('upgrade production uses the old level until completion independent of polling', () => {
  const g = loadGame(), offline = player(g);
  offline.buildings[0].finishUnix = NOW + 1800;
  const polled = clone(offline);
  g.accrue(offline, NOW + 3600);
  for (const t of [1799, 1800, 3600]) g.accrue(polled, NOW + t);
  close(offline.resources.food, 133.2);
  sameEconomy(offline, polled);
});

test('production research applies only after completion', () => {
  const g = loadGame(), s = player(g);
  s.researching = { id: 'econ_food', finishUnix: NOW + 1800 };
  g.accrue(s, NOW + 3600);
  close(s.resources.food, 123);
});

test('energy regeneration research applies only after completion', () => {
  const g = loadGame(), s = player(g);
  s.energy = 0;
  s.researching = { id: 'econ_energy', finishUnix: NOW + 900 };
  g.accrue(s, NOW + 1800);
  close(s.energy, 20.4);
});

test('rookie bonus expires at its timestamp rather than the polling timestamp', () => {
  const g = loadGame(), s = player(g);
  s.createdUnix = NOW + 1800 - g.ROOKIE_DURATION;
  // Top-level ES5 const declarations are global in the compiled runtime.
  assert.ok(s.createdUnix > 0);
  g.accrue(s, NOW + 3600);
  close(s.resources.food, 150);
});

test('a future creation timestamp cannot grant rookie production before creation', () => {
  const g = loadGame(), s = player(g);
  s.createdUnix = NOW + 1800;
  g.accrue(s, NOW + 3600);
  close(s.resources.food, 150);
});

test('city morale rewards preserve an existing zero rather than resetting to 50', () => {
  const g = loadGame(), s = player(g);
  s.morale = 0;
  assert.equal(g.applyCityOutcome(s, { morale: 5 }), null);
  assert.equal(s.morale, 5);
});

test('a defeated colony at zero morale does not gain morale from the raid penalty', () => {
  const g = loadGame(), s = player(g);
  s.morale = 0;
  g.resolveIncomingRaid(s, { faction: 'marauders', level: 10 }, NOW);
  assert.equal(s.lastBattle.win, false);
  assert.equal(s.morale, 0);
});

test('completion rewards stay in their original event slot across offline rollover', () => {
  const g = loadGame(), offline = player(g, 10790);
  offline.buildings = [building('House', 11, 10810)];
  const polled = clone(offline);
  g.accrue(offline, 21610);
  for (const t of [10810, 21600, 21610]) g.accrue(polled, t);
  assert.equal(offline.tokens, 30); // 41 build points earned during the build event.
  assert.equal(offline.speedupBuild, 20);
  assert.equal(offline.event.points, 0);
  sameEconomy(offline, polled);
});

test('return before UTC midnight earns the old daily mission, not the new day', () => {
  const g = loadGame(), offline = player(g, 86300);
  offline.expedition = { mode: 'gather', resType: 'wood', gatherAmount: 500, level: 1, army: { Infantry: 5 }, departUnix: 86200, arriveUnix: 86310, returnUnix: 86390, phase: 'outbound', report: null };
  const polled = clone(offline);
  g.accrue(offline, 86500);
  for (const t of [86310, 86390, 86400, 86500]) g.accrue(polled, t);
  assert.equal(offline.daily.gathers, 0);
  assert.equal(offline.daily.day, 1);
  assert.equal(offline.resources.wood, 500);
  assert.equal(offline.event.dayPoints, 0);
  sameEconomy(offline, polled);
});

test('population follows elapsed time rather than the number of polls', () => {
  const g = loadGame(), offline = player(g);
  offline.buildings.push(building('House', 1));
  const polled = clone(offline);
  g.accrue(offline, NOW + 3600);
  for (let t = 100; t <= 3600; t += 100) g.accrue(polled, NOW + t);
  close(offline.population, 10 * (1 - Math.exp(-0.1)));
  sameEconomy(offline, polled);
});

test('morale and its production bonus are integrated through partially supplied colony growth', () => {
  const g = loadGame(), offline = player(g);
  offline.buildings.push(building('House', 4, NOW + 1901));
  offline.population = 3;
  offline.morale = 35;
  offline.resources.food = 10;
  let polled = clone(offline);
  g.accrue(offline, NOW + 21600);
  for (let t = 137; t < 21600; t += 137) { g.accrue(polled, NOW + t); polled = clone(polled); }
  g.accrue(polled, NOW + 21600);
  sameEconomy(offline, polled);
});

test('a full colony approaches supplied morale exponentially and integrates production', () => {
  const g = loadGame(), s = player(g);
  s.buildings.push(building('House', 1));
  s.population = 10;
  s.resources.food = 1000;
  g.accrue(s, NOW + 3600);
  close(s.morale, 90 - 40 * Math.exp(-0.2));
  close(s.resources.food, 1000 + 120 * (1 + 0.003 * (40 - 40 * (1 - Math.exp(-0.2)) / 0.2)));
});

test('persisted colony sampling notices food spent by an RPC between polls', () => {
  const g = loadGame(), s = player(g);
  s.buildings = [building('House', 1), building('Sawmill', 1)];
  s.population = 10; s.resources.food = 1000;
  g.accrue(s, NOW + 10); // A stable, fully supplied sample is now persisted.
  const morale = s.morale;
  s.resources.food = 0;
  g.accrue(s, NOW + 3610);
  close(s.morale, 25 + (morale - 25) * Math.exp(-0.2));
});

test('a synthetic 1970 save reaches the correct food-limited equilibrium without per-minute history replay', () => {
  const g = loadGame();
  g.oldSave = player(g, 0);
  g.oldSave.buildings.push(building('House', 50));
  g.oldSave.population = 5; g.oldSave.resources.food = 10;
  require('node:vm').runInContext('accrue(oldSave, 1700000000)', g, { timeout: 2000 });
  assert.equal(g.oldSave.population, 500);
  assert.equal(g.oldSave.resources.food, 2150);
  assert.equal(g.oldSave.morale, 31);
});

test('missing timestamps migrate at the current time and invalid request times cannot poison saves', () => {
  const g = loadGame(), s = player(g);
  delete s.lastTickUnix;
  g.accrue(s, NOW);
  assert.equal(s.lastTickUnix, NOW);
  assert.equal(s.resources.food, 0);
  for (const t of [NaN, Infinity, -Infinity]) assert.throws(() => g.accrue(s, t), /Invalid accrual timestamp/);
  assert.equal(s.lastTickUnix, NOW);
});

test('warehouse expansion cannot recover production previously lost to a full warehouse', () => {
  const g = loadGame(), s = player(g);
  s.resources.food = 2140;
  s.buildings.push(building('Warehouse', 0, NOW + 1800));
  g.accrue(s, NOW + 3600);
  close(s.resources.food, 2210); // Old cap 2150, followed by half an hour of production.
  s.resources.food = 9000;
  g.accrue(s, NOW + 7200);
  assert.equal(s.resources.food, 9000); // Loot above cap remains intact.
});

test('backwards time never rewinds the accrual cursor or duplicates production', () => {
  const g = loadGame(), s = player(g);
  g.accrue(s, NOW - 600);
  assert.equal(s.lastTickUnix, NOW);
  assert.equal(s.resources.food, 0);
  g.accrue(s, NOW + 3600);
  close(s.resources.food, 120);
});

test('old state migration preserves an in-progress perimeter wall upgrade and resources', () => {
  const g = loadGame(), s = player(g);
  delete s.wallLevel; delete s.wallFinishUnix; delete s.createdUnix;
  delete s.population; delete s.morale; delete s.research; delete s.heroes;
  s.buildings.push(building('Wall', 3, NOW + 1800));
  s.resources.gold = 9876;
  g.accrue(s, NOW);
  assert.equal(s.wallLevel, 3);
  assert.equal(s.wallFinishUnix, NOW + 1800);
  assert.equal(s.resources.gold, 9876);
  assert.equal(s.createdUnix, 0);
  assert.ok(!s.buildings.some(b => b.type === 'Wall'));
  g.accrue(s, NOW + 1800);
  assert.equal(s.wallLevel, 4);
});

test('expedition combat uses arrival-time buffs even when polled after expiry', () => {
  const g = loadGame(), offline = player(g);
  offline.heroes.schnitter = { owned: true, level: 1, skillTier: 0, buffUntil: NOW + 100, cooldownUntil: 0 };
  offline.expedition = { level: 8, army: { Infantry: 100 }, departUnix: NOW, arriveUnix: NOW + 50, returnUnix: NOW + 200, phase: 'outbound', report: null, mode: 'combat', target: 'zombie' };
  const polled = clone(offline);
  g.accrue(offline, NOW + 300);
  for (const t of [50, 100, 200, 300]) g.accrue(polled, NOW + t);
  sameEconomy(offline, polled);
});

test('repeated incoming raids keep identical arrival times and losses offline or polled', () => {
  const g = loadGame(), offline = player(g);
  offline.campaign.chapter = 1;
  offline.lastRaidUnix = NOW - 14400;
  offline.troops = { Infantry: 100 };
  const polled = clone(offline);
  g.accrue(offline, NOW + 20000);
  for (let t = 1000; t <= 20000; t += 1000) g.accrue(polled, NOW + t);
  assert.equal(offline.reports.length, 2);
  assert.equal(offline.reports[0].at, NOW + 18000);
  sameEconomy(offline, polled);
});

function addZombieBonuses(s) {
  s.research.mil_vs_zombie = 10;
  s.heroes.schnitter = { owned: true, level: 3, skillTier: 2, buffUntil: NOW + 1000, cooldownUntil: 0 };
}

test('zombie research and hero bonuses affect zombies and bosses only', () => {
  const g = loadGame(), plain = player(g), boosted = clone(plain), army = { Infantry: 100 };
  addZombieBonuses(boosted);
  for (const target of ['pvp', 'base']) assert.deepEqual(clone(g.armyForce(boosted, army, NOW, target)), clone(g.armyForce(plain, army, NOW, target)));
  for (const target of ['zombie', 'boss']) assert.ok(g.armyForce(boosted, army, NOW, target).offense > g.armyForce(plain, army, NOW, target).offense);
});

test('PvP attacker, defender and reinforcements ignore zombie-only bonuses', () => {
  const g = loadGame(), attacker = player(g), defender = player(g);
  attacker.troops = { Infantry: 100 }; defender.troops = { Infantry: 50 };
  defender.reinforcements = { ally: { name: 'ally', troops: { Infantry: 25 } } };
  const baseline = g.resolvePvp(clone(attacker), clone(defender), NOW);
  addZombieBonuses(attacker); addZombieBonuses(defender);
  assert.deepEqual(clone(g.resolvePvp(attacker, defender, NOW)), clone(baseline));
});

test('NPC base combat and incoming faction raids ignore zombie-only bonuses', () => {
  const g = loadGame(), plain = player(g), boosted = clone(plain);
  plain.troops = { Infantry: 100 }; boosted.troops = { Infantry: 100 };
  addZombieBonuses(boosted);
  assert.deepEqual(clone(g.resolveBattle(boosted, boosted.troops, 3, NOW, 'base')), clone(g.resolveBattle(plain, plain.troops, 3, NOW, 'base')));
  const raid = { faction: 'marauders', level: 3 };
  g.resolveIncomingRaid(plain, raid, NOW); g.resolveIncomingRaid(boosted, raid, NOW);
  assert.deepEqual(clone(boosted.lastBattle), clone(plain.lastBattle));
});
