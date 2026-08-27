const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const clone = x => x === undefined ? undefined : JSON.parse(JSON.stringify(x));
const NOW = 1700000000;
function loadGame() {
  const context = vm.createContext({ nkruntime: { SortOrder: { DESCENDING: 'desc' }, Operator: { BEST: 'best' } } });
  vm.runInContext(fs.readFileSync(path.resolve(__dirname, '../build/index.js'), 'utf8'), context);
  context.nowSec = () => NOW;
  return context;
}
function memoryStorage(players = {}) {
  const rows = new Map(); let serial = 0;
  const key = r => [r.collection, r.key, r.userId || '00000000-0000-0000-0000-000000000000'].join('/');
  const nk = {
    batches: [], reads: [], beforeWrite: null, failWrite: false,
    storageRead(requests) { nk.reads.push(clone(requests)); return requests.map(r => clone(rows.get(key(r)))).filter(Boolean); },
    storageWrite(requests) {
      if (nk.beforeWrite) { const callback = nk.beforeWrite; nk.beforeWrite = null; callback(); }
      if (nk.failWrite) throw Error('disk unavailable');
      for (const r of requests) {
        const old = rows.get(key(r));
        if ((r.version === '*' && old) || (r.version && r.version !== '*' && (!old || old.version !== r.version))) {
          throw Object.assign(Error('Storage write rejected - version check failed.'), { code: 3 });
        }
      }
      nk.batches.push(clone(requests));
      return requests.map(r => {
        const row = { ...clone(r), version: String(++serial), createTime: NOW, updateTime: NOW };
        rows.set(key(r), row);
        return { collection: r.collection, key: r.key, userId: r.userId, version: row.version };
      });
    },
    storageList(userId, owner, collection, limit, cursor) {
      const found = [...rows.values()].filter(r => r.collection === collection && (owner == null || r.userId === owner));
      const start = Number(cursor || 0); return { objects: clone(found.slice(start, start + limit)), cursor: start + limit < found.length ? String(start + limit) : '' };
    },
    storageDelete(requests) { for (const r of requests) rows.delete(key(r)); },
    leaderboardCreate() {}, leaderboardRecordWrite() {}, leaderboardRecordDelete() {},
    userGroupsList() { return { userGroups: [] }; },
    groupsGetId() { return []; },
    groupUsersList() { return { groupUsers: [] }; },
    accountGetId(userId) { return { user: { userId, username: userId } }; },
    player(userId) { return clone(rows.get(key({collection: 'base', key: 'state', userId}))?.value); },
    row(collection, id, owner = '00000000-0000-0000-0000-000000000000') { return clone(rows.get(key({collection, key: id, userId: owner}))); },
  };
  for (const [userId, value] of Object.entries(players)) nk.storageWrite([{collection: 'base', key: 'state', userId, value, permissionRead: 1, permissionWrite: 0}]);
  nk.batches.length = 0;
  return nk;
}
function registered(game, nk) {
  const handlers = {};
  const hooks = {};
  const logger = { info() {}, warn() {}, error() {}, debug() {} };
  const initializer = { registerRpc(name, fn) { handlers[name] = fn; } };
  for (const hook of ['registerBeforeCreateGroup','registerBeforeUpdateGroup','registerBeforeDeleteGroup','registerBeforeJoinGroup','registerBeforeLeaveGroup','registerBeforeAddGroupUsers','registerBeforeBanGroupUsers','registerBeforeKickGroupUsers','registerBeforePromoteGroupUsers','registerBeforeDemoteGroupUsers']) initializer[hook] = fn => { hooks[hook] = fn; };
  game.InitModule({}, logger, nk, initializer);
  const call = (name, userId, payload = {}) => JSON.parse(handlers[name]({userId, username: userId}, logger, nk, JSON.stringify(payload)));
  call.hooks = hooks;
  return call;
}
module.exports = { loadGame, memoryStorage, registered, clone, NOW };
