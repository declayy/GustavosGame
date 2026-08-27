const { test } = require('node:test');
const assert = require('node:assert/strict');
const { loadGame, memoryStorage, registered, NOW } = require('./helpers.cjs');

test('a racing resource write does not restore spent tokens', () => {
  const game = loadGame(), s = game.newPlayer(NOW);
  s.tokens = 100;
  const nk = memoryStorage({alice: s});
  const rpc = registered(game, nk);
  nk.beforeWrite = () => {
    const other = nk.player('alice'); other.tokens -= 10;
    nk.storageWrite([{collection:'base',key:'state',userId:'alice',value:other}]);
  };
  rpc('get_state','alice');
  assert.equal(nk.player('alice').tokens, 90);
});

test('reinforcement saves both players in one atomic commit', () => {
  const game = loadGame(), a = game.newPlayer(NOW), b = game.newPlayer(NOW);
  a.troops = {Infantry:100};
  const nk = memoryStorage({alice:a,bob:b});
  nk.userGroupsList = () => ({userGroups:[{group:{id:'alliance'},state:2}]});
  const rpc = registered(game,nk);
  rpc('reinforce','alice',{userId:'bob',fraction:0.5});
  assert.equal(nk.player('alice').troops.Infantry,50);
  assert.equal(nk.player('bob').reinforcements.alice.troops.Infantry,50);
  assert.equal(nk.batches.length,1);
  assert.equal(nk.batches[0].filter(w=>w.collection==='base').length,2);
});

test('storage outage neither duplicates troops nor retries a failed disk', () => {
  const game=loadGame(),a=game.newPlayer(NOW),b=game.newPlayer(NOW); a.troops={Infantry:100};
  const nk=memoryStorage({alice:a,bob:b}); nk.userGroupsList=()=>({userGroups:[{group:{id:'alliance'},state:2}]});
  const rpc=registered(game,nk);nk.failWrite=true;
  assert.throws(()=>rpc('reinforce','alice',{userId:'bob',fraction:0.5}),/disk unavailable/);
  assert.equal(nk.player('alice').troops.Infantry,100);
  assert.equal(Object.keys(nk.player('bob').reinforcements).length,0);
});

test('retrying the same reinforcement operation returns its result without another transfer',()=>{
  const game=loadGame(),a=game.newPlayer(NOW),b=game.newPlayer(NOW);a.troops={Infantry:100};
  const nk=memoryStorage({alice:a,bob:b});nk.userGroupsList=()=>({userGroups:[{group:{id:'alliance'},state:2}]});
  const rpc=registered(game,nk),request={userId:'bob',fraction:0.5,_operationId:'audit-operation-0001'};
  const first=rpc('reinforce','alice',request), second=rpc('reinforce','alice',request);
  assert.deepEqual(second,first);
  assert.equal(nk.player('alice').troops.Infantry,50);
  assert.equal(nk.player('bob').reinforcements.alice.troops.Infantry,50);
});

test('reusing an operation ID with different parameters is rejected',()=>{
  const game=loadGame(),s=game.newPlayer(NOW),nk=memoryStorage({alice:s}),rpc=registered(game,nk);
  rpc('set_name','alice',{name:'FirstName',_operationId:'audit-operation-0002'});
  assert.throws(()=>rpc('set_name','alice',{name:'SecondName',_operationId:'audit-operation-0002'}));
  assert.equal(nk.player('alice').name,'FirstName');
});

test('pending alliance applicants cannot send reinforcement',()=>{
  const game=loadGame(),a=game.newPlayer(NOW),b=game.newPlayer(NOW);a.troops={Infantry:100};
  const nk=memoryStorage({alice:a,bob:b});nk.userGroupsList=(id)=>({userGroups:[{group:{id:'alliance'},state:id==='alice'?3:2}]});
  const rpc=registered(game,nk); const result=rpc('reinforce','alice',{userId:'bob',fraction:0.5});
  assert.ok(result.error);assert.equal(nk.player('alice').troops.Infantry,100);
});

test('state revisions increase and malformed payloads cannot mutate state',()=>{
  const game=loadGame(),s=game.newPlayer(NOW),nk=memoryStorage({alice:s}),rpc=registered(game,nk);
  const a=rpc('get_state','alice'),b=rpc('set_name','alice',{name:'Survivor'});
  assert.ok(Number.isInteger(a.revision)&&b.revision>a.revision);
  assert.throws(()=>rpc('hero_recruit','alice',{id:'__proto__'}));
  assert.equal(nk.player('alice').name,'Survivor');
});

test('inherited catalog names cannot corrupt resource values',()=>{
  const game=loadGame(),s=game.newPlayer(NOW),nk=memoryStorage({alice:s}),rpc=registered(game,nk);
  assert.throws(()=>rpc('hero_recruit','alice',{id:'toString'}));
  assert.equal(nk.player('alice').tokens,25);
});

test('generic client group endpoints cannot bypass durable alliance operations',()=>{
  const g=loadGame(), nk=memoryStorage({alice:g.newPlayer(NOW)}), rpc=registered(g,nk);
  assert.equal(typeof rpc.hooks.registerBeforeJoinGroup, 'function');
  assert.throws(()=>rpc.hooks.registerBeforeJoinGroup({userId:'alice'}), error => error && error.code === 7 && /Allianzaktionen/.test(error.message));
  assert.doesNotThrow(()=>rpc.hooks.registerBeforeJoinGroup({}), 'server-side module calls remain allowed');
});

test('state views preserve zero morale and scout previews include wall research',()=>{
  const g=loadGame(), alice=g.newPlayer(NOW), bob=g.newPlayer(NOW);
  bob.morale=0; bob.wallLevel=1; bob.research={};
  const nk=memoryStorage({alice,bob}), rpc=registered(g,nk);
  assert.equal(rpc('get_state','bob').morale, 0);
  assert.equal(rpc('get_state','bob').moraleProdBonus, 0);
  const base=rpc('scout_player','alice',{userId:'bob'}).defMight;
  const fortifiedBob=g.newPlayer(NOW); fortifiedBob.morale=0; fortifiedBob.wallLevel=5; fortifiedBob.research={def_wall:10};
  const fortifiedRpc=registered(g,memoryStorage({alice,bob:fortifiedBob}));
  const fortified=fortifiedRpc('scout_player','alice',{userId:'bob'}).defMight;
  assert.ok(fortified>base);
});

test('concurrent alliance transitions cannot join two groups',()=>{
  const game=loadGame(),nk=memoryStorage({alice:game.newPlayer(NOW)}),memberships=[];
  nk.userGroupsList=()=>({userGroups:memberships.map(id=>({state:2,group:{id}}))});
  const rpc=registered(game,nk);let raced=false;
  nk.groupUserJoin=(id)=>{
    if(!raced){raced=true;try{rpc('alliance_join','alice',{groupId:'group-b',_operationId:'join-operation-b'});}catch{}}
    memberships.push(id);
  };
  rpc('alliance_join','alice',{groupId:'group-a',_operationId:'join-operation-a'});
  assert.deepEqual(memberships,['group-a']);
});

test('an interrupted leave is bound to its original group when retried',()=>{
  const game=loadGame(),nk=memoryStorage({alice:game.newPlayer(NOW)});let current='group-a';const left=[];
  nk.userGroupsList=()=>({userGroups:current?[{state:2,group:{id:current}}]:[]});
  nk.groupUserLeave=(id)=>{left.push(id);current=null;nk.failWrite=true;};
  const rpc=registered(game,nk),request={_operationId:'leave-operation-a'};
  assert.throws(()=>rpc('alliance_leave','alice',request),/disk unavailable/);
  nk.failWrite=false;current='group-b';
  rpc('alliance_leave','alice',request);
  assert.deepEqual(left,['group-a']);assert.equal(current,'group-b');
});
