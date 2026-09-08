// Phase 1: Konkurrenzschutz der Transaktionsschicht (optimistische CAS-Writes + Retry) auf
// geteilten Weltebenen: Weltboss, PvP-Doppelangriff, Ressourcenknoten, Trainings-Kosten, Auftrags-Idempotenz.
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { loadGame, memoryStorage, registered, NOW } = require('./helpers.cjs');

function player(game) {
  const s = game.newPlayer(NOW);
  s.shieldUntil = 0;
  return s;
}
function bossOnly(batch) { return batch.some(w => w.collection === 'world' && w.key === 'boss'); }

test('concurrent boss attacks apply each hit exactly once (no lost update)', () => {
  const g = loadGame();
  const alice = player(g), bob = player(g);
  alice.troops = { Infantry: 250 }; bob.troops = { Infantry: 250 };
  const nk = memoryStorage({ alice, bob });
  const rpc = registered(g, nk);
  let bobRep;
  nk.beforeWrite = () => { bobRep = rpc('boss_attack', 'bob'); };
  const aliceRep = rpc('boss_attack', 'alice');
  assert.equal(aliceRep.bossReport.killed, false);
  assert.equal(bobRep.bossReport.killed, false);
  const boss = nk.row('world', 'boss').value;
  assert.equal(boss.level, 1);
  assert.equal(boss.hp, Math.max(0, 50000 - aliceRep.bossReport.damage - bobRep.bossReport.damage));
  const bossBatches = nk.batches.filter(bossOnly);
  assert.equal(bossBatches.length, 2);
});

test('a killing boss race respawns once per kill and never stores negative hp', () => {
  const g = loadGame();
  const alice = player(g), bob = player(g);
  alice.troops = { Infantry: 20000 }; bob.troops = { Infantry: 20000 };
  const nk = memoryStorage({ alice, bob });
  const rpc = registered(g, nk);
  let bobRep;
  nk.beforeWrite = () => { bobRep = rpc('boss_attack', 'bob'); };
  const aliceRep = rpc('boss_attack', 'alice');
  assert.equal(aliceRep.bossReport.killed, true);
  assert.equal(bobRep.bossReport.killed, true);
  assert.equal(aliceRep.bossReport.bonus > 0, true);
  assert.equal(bobRep.bossReport.bonus > 0, true);
  const boss = nk.row('world', 'boss').value;
  assert.equal(boss.level, 3);
  assert.equal(boss.hp, Math.round(50000 * Math.pow(1.6, 2)));
  const bossBatches = nk.batches.filter(bossOnly);
  assert.equal(bossBatches.length, 2);
});

test('a double-tapped operation attacks the boss only once', () => {
  const g = loadGame();
  const s = player(g); s.troops = { Infantry: 250 };
  const nk = memoryStorage({ alice: s });
  const rpc = registered(g, nk);
  const request = { _operationId: 'boss-tap-0001' };
  let inner;
  nk.beforeWrite = () => { inner = rpc('boss_attack', 'alice', request); };
  const outer = rpc('boss_attack', 'alice', request);
  assert.deepEqual(outer, inner);
  assert.equal(nk.row('world', 'boss').value.hp, 50000 - outer.bossReport.damage);
});

test('two raid attempts on the same defender loot only once and the shield blocks the loser', () => {
  const g = loadGame();
  const carol = player(g), dave = player(g), bob = player(g);
  carol.troops = { Infantry: 1000 }; dave.troops = { Infantry: 1000 };
  bob.resources.food = 5000;
  const nk = memoryStorage({ carol, dave, bob });
  const rpc = registered(g, nk);
  let daveRep;
  nk.beforeWrite = () => { daveRep = rpc('attack_player', 'dave', { userId: 'bob' }); };
  const carolRep = rpc('attack_player', 'carol', { userId: 'bob' });
  assert.equal(daveRep.pvpReport.win, true);
  assert.ok(daveRep.pvpReport.loot.food > 0);
  assert.equal(carolRep.error, 'Ziel steht unter Frieden-Schild.');
  const bobStore = nk.player('bob'), carolStore = nk.player('carol'), daveStore = nk.player('dave');
  assert.equal(bobStore.resources.food, 5000 - daveRep.pvpReport.loot.food);
  assert.equal(carolStore.energy, 100);
  assert.equal(carolStore.lastBattle, null);
  assert.equal(daveStore.energy, 80);
  assert.equal(bobStore.shieldUntil, NOW + 1800);
  assert.equal(nk.batches.length, 1);
  assert.equal(nk.batches[0].filter(w => w.collection === 'base').length, 2);
});

test('two players racing the same world node reserve it exactly once', () => {
  const g = loadGame();
  const carol = player(g), dave = player(g);
  carol.troops = { Infantry: 10000 }; dave.troops = { Infantry: 10000 };
  const nk = memoryStorage({ carol, dave });
  const rpc = registered(g, nk);
  const node = rpc('world_map', 'carol').resources[0];
  let daveRep;
  nk.beforeWrite = () => { daveRep = rpc('gather_resource', 'dave', { nodeId: node.id, fraction: 1 }); };
  const carolRep = rpc('gather_resource', 'carol', { nodeId: node.id, fraction: 1 });
  assert.equal(daveRep.expedition.gatherAmount, node.remaining);
  assert.equal(carolRep.error, 'Dieses Ressourcenfeld ist erschöpft.');
  const stored = nk.row('world_resources', node.id).value;
  assert.equal(stored.remaining, 0);
  assert.equal(nk.player('carol').expedition, null);
  assert.equal(nk.player('dave').expedition.gatherAmount, node.remaining);
});

test('racing different train orders cannot spend the same resources twice', () => {
  const g = loadGame();
  const make = () => {
    const s = g.newPlayer(NOW);
    s.resources.food = 1000;
    s.buildings = [{ type: 'Headquarters', level: 1, finishUnix: 0, i: 0, j: 0 }, { type: 'Barracks', level: 1, finishUnix: 0, i: 0, j: 0 }];
    return s;
  };
  const controlNk = memoryStorage({ alice: make() });
  registered(g, controlNk)('train', 'alice', { type: 'Infantry', count: 10 });
  const controlFood = controlNk.player('alice').resources.food;

  const nk = memoryStorage({ alice: make() });
  const rpc = registered(g, nk);
  const first = { type: 'Infantry', count: 10, _operationId: 'train-race-a002' };
  const second = { type: 'Infantry', count: 10, _operationId: 'train-race-b002' };
  let innerErr = null;
  nk.beforeWrite = () => { innerErr = rpc('train', 'alice', second).error; };
  const outer = rpc('train', 'alice', first);
  assert.equal(outer.error, 'Ausbildung bereits aktiv.');
  assert.equal(innerErr, undefined);
  assert.equal(nk.player('alice').resources.food, controlFood);
  assert.equal(nk.player('alice').training.count, 10);
});

test('racing identical train orders applies one training and returns one result', () => {
  const g = loadGame();
  const make = () => {
    const s = g.newPlayer(NOW);
    s.resources.food = 1000;
    s.buildings = [{ type: 'Headquarters', level: 1, finishUnix: 0, i: 0, j: 0 }, { type: 'Barracks', level: 1, finishUnix: 0, i: 0, j: 0 }];
    return s;
  };
  const controlNk = memoryStorage({ alice: make() });
  registered(g, controlNk)('train', 'alice', { type: 'Infantry', count: 10 });
  const controlFood = controlNk.player('alice').resources.food;
  const controlRevision = controlNk.player('alice').revision;

  const nk = memoryStorage({ alice: make() });
  const rpc = registered(g, nk);
  const request = { type: 'Infantry', count: 10, _operationId: 'train-race-long-0001' };
  let inner;
  nk.beforeWrite = () => { inner = rpc('train', 'alice', request); };
  const outer = rpc('train', 'alice', request);
  assert.deepEqual(outer, inner);
  const stored = nk.player('alice');
  assert.equal(stored.resources.food, controlFood);
  assert.equal(stored.training.count, 10);
  assert.equal(stored.revision, controlRevision);
});