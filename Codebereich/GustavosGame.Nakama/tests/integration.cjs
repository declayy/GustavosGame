// Live contract test for a fresh Nakama/PostgreSQL stack.
// It only creates random synthetic device accounts and never touches a known account.
const assert = require('node:assert/strict');
const crypto = require('node:crypto');

const base = process.env.NAKAMA_URL || 'http://127.0.0.1:7350';
const key = process.env.NAKAMA_SERVER_KEY || 'defaultkey';
const unique = () => crypto.randomUUID();

async function responseBody(response) {
  const text = await response.text();
  let value;
  try { value = text ? JSON.parse(text) : {}; } catch (_) { value = { raw: text }; }
  if (!response.ok) throw new Error(`${response.status} ${response.statusText}: ${text.slice(0, 500)}`);
  return value;
}

async function authenticate(device) {
  const url = `${base}/v2/account/authenticate/device?create=true&username=ci_${device.slice(0, 12)}`;
  const response = await fetch(url, {
    method: 'POST',
    headers: { authorization: `Basic ${Buffer.from(`${key}:`).toString('base64')}`, 'content-type': 'application/json' },
    body: JSON.stringify({ id: device }),
  });
  const account = await responseBody(response);
  assert.ok(account.token, 'device authentication must return a session token');
  return account;
}

async function rpc(session, id, payload = {}) {
  const response = await fetch(`${base}/v2/rpc/${encodeURIComponent(id)}`, {
    method: 'POST',
    headers: { authorization: `Bearer ${session.token}`, 'content-type': 'application/json' },
    // Nakama's client RPC contract wraps the JSON payload in a JSON string.
    body: JSON.stringify(JSON.stringify(payload)),
  });
  const envelope = await responseBody(response);
  assert.equal(typeof envelope.payload, 'string', `${id} must return a payload envelope`);
  return JSON.parse(envelope.payload);
}

async function main() {
  const health = await fetch(`${base}/healthcheck`);
  assert.equal(health.status, 200, 'Nakama healthcheck must be reachable');

  const alice = await authenticate(unique());
  const bob = await authenticate(unique());
  const first = await rpc(alice, 'get_state');
  assert.equal(first.name, 'Überlebender');
  assert.equal(typeof first.revision, 'number');

  const operationId = `daily-${unique()}`;
  const [dailyA, dailyB] = await Promise.all([
    rpc(alice, 'claim_daily', { _operationId: operationId }),
    rpc(alice, 'claim_daily', { _operationId: operationId }),
  ]);
  assert.deepEqual(dailyA, dailyB, 'a retried mutation must return the exact same response');
  const afterDaily = await rpc(alice, 'get_state');
  assert.equal(afterDaily.tokens, first.tokens + 100, 'daily reward must be applied once');
  assert.equal(afterDaily.revision, first.revision + 1, 'daily reward must advance state once');

  const [mapAlice, mapBob] = await Promise.all([rpc(alice, 'world_map'), rpc(bob, 'world_map')]);
  assert.equal(mapAlice.resources.length, 64, 'world map must expose the fixed resource catalog');
  assert.equal(mapAlice.bases.length, 2, 'both synthetic players must share one persistent region');
  const positions = new Map(mapAlice.bases.map((base) => [base.userId, `${base.x}:${base.y}`]));
  assert.equal(new Set(positions.values()).size, 2, 'synthetic players need distinct world positions');
  assert.equal(mapBob.bases.find((entry) => entry.self).userId, bob.userId);

  const allianceName = `CI ${unique().slice(0, 20)}`;
  const created = await rpc(alice, 'alliance_create', { name: allianceName, _operationId: `create-${unique()}` });
  assert.ok(created.ok && created.group && created.group.id, 'alliance creation must return a group');
  const joined = await rpc(bob, 'alliance_join', { groupId: created.group.id, _operationId: `join-${unique()}` });
  assert.equal(joined.ok, true, 'second synthetic player must be able to join the new alliance');
  const info = await rpc(alice, 'alliance_info');
  assert.equal(info.ok, true);
  assert.ok(info.memberList.some((member) => member.userId === bob.userId), 'alliance info must include the joined player');

  // A direct client storage write is not needed by the game and must be rejected by Nakama permissions.
  const direct = await fetch(`${base}/v2/storage`, {
    method: 'PUT',
    headers: { authorization: `Bearer ${alice.token}`, 'content-type': 'application/json' },
    body: JSON.stringify({ objects: [{ collection: 'base', key: 'state', userId: alice.userId, value: '{}' }] }),
  });
  assert.ok(direct.status >= 400, 'private game state must not be client-writable');

  console.log(`Nakama integration passed for synthetic users ${alice.userId} and ${bob.userId}`);
}

main().catch((error) => {
  console.error(error && error.stack ? error.stack : error);
  process.exitCode = 1;
});
