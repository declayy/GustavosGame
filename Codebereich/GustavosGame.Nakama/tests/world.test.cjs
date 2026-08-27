const {test}=require('node:test');
const assert=require('node:assert/strict');
const {loadGame,memoryStorage,registered,NOW}=require('./helpers.cjs');

test('players see the same persistent and distinct positions after runtime reload',()=>{
  const g=loadGame(),nk=memoryStorage({alice:g.newPlayer(NOW),bob:g.newPlayer(NOW)}),rpc=registered(g,nk);
  rpc('world_map','alice');const b=rpc('world_map','bob');
  const a=registered(loadGame(),nk)('world_map','alice');
  assert.equal(a.bases.length,2);
  const positions=x=>x.bases.map(p=>[p.userId,p.x,p.y]).sort();
  assert.deepEqual(positions(a),positions(b));
  assert.notDeepEqual(positions(a)[0].slice(1),positions(a)[1].slice(1));
  assert.equal(a.bases.filter(p=>p.self).length,1);
});

test('world map loads the fixed resource catalog in one storage read',()=>{
  const g=loadGame(), nk=memoryStorage({alice:g.newPlayer(NOW)}), rpc=registered(g,nk);
  nk.reads.length=0; rpc('world_map','alice');
  const resourceReads=nk.reads.filter(batch=>batch.some(r=>r.collection==='world_resources'));
  assert.equal(resourceReads.length,1);
  assert.equal(resourceReads[0].length,64);
});

test('concurrent first world-map registrations allocate distinct slots',()=>{
  const g=loadGame(), nk=memoryStorage({alice:g.newPlayer(NOW),bob:g.newPlayer(NOW)}), rpc=registered(g,nk);
  let raced=false;
  nk.beforeWrite=()=>{ if(!raced){ raced=true; rpc('world_map','bob'); } };
  const map=rpc('world_map','alice');
  assert.equal(map.bases.length,2);
  assert.equal(new Set(map.bases.map(p=>p.x+':'+p.y)).size,2);
});

test('shared resources are reserved with the army and cannot be gathered twice',()=>{
  const g=loadGame(),a=g.newPlayer(NOW),b=g.newPlayer(NOW);a.troops={Infantry:10000};b.troops={Infantry:10000};
  const nk=memoryStorage({alice:a,bob:b}),rpc=registered(g,nk);
  const node=rpc('world_map','alice').resources[0];
  const first=rpc('gather_resource','alice',{nodeId:node.id,fraction:1,_operationId:'resource-operation-001'});
  assert.equal(first.expedition.gatherAmount,node.remaining);
  const second=rpc('gather_resource','bob',{nodeId:node.id,fraction:1});
  assert.ok(second.error);
  assert.equal(nk.player('bob').troops.Infantry,10000);
  const view=rpc('world_map','bob').resources.find(n=>n.id===node.id);
  assert.equal(view.remaining,0);assert.equal(view.available,false);
  assert.ok(nk.batches.some(batch=>batch.some(w=>w.collection==='world_resources')&&batch.some(w=>w.collection==='base')));
});

test('a shared-world gather returns the reserved amount and original troops once',()=>{
  const g=loadGame(),s=g.newPlayer(NOW);s.troops={Infantry:5};s.buildings=[];s.resources.food=0;
  const nk=memoryStorage({alice:s}),rpc=registered(g,nk),node=rpc('world_map','alice').resources[0];
  const sent=rpc('gather_resource','alice',{nodeId:node.id,fraction:1});
  const amount=sent.expedition.gatherAmount;
  assert.ok(amount>0);assert.equal(sent.expedition.nodeId,node.id);
  g.nowSec=()=>sent.expedition.returnUnix;
  const returned=rpc('get_state','alice');
  assert.equal(returned.troops.Infantry,5);assert.equal(returned.resources.food,amount);
  assert.equal(returned.expedition,null);
  assert.equal(rpc('get_state','alice').resources.food,amount);
});

test('node IDs and server-defined tiers cannot be forged to produce unlimited loot',()=>{
  const g=loadGame(),s=g.newPlayer(NOW);s.troops={Infantry:20};
  const nk=memoryStorage({alice:s}),rpc=registered(g,nk);
  assert.ok(rpc('gather_resource','alice',{resType:'food',tier:999999}).error);
  assert.ok(rpc('gather_resource','alice',{nodeId:'not-a-real-node'}).error);
  assert.equal(nk.player('alice').troops.Infantry,20);
});

test('a storage failure leaves both resource reserve and expedition unchanged',()=>{
  const g=loadGame(),s=g.newPlayer(NOW);s.troops={Infantry:20};
  const nk=memoryStorage({alice:s}),rpc=registered(g,nk),node=rpc('world_map','alice').resources[0];
  nk.failWrite=true;
  assert.throws(()=>rpc('gather_resource','alice',{nodeId:node.id}),/disk unavailable/);
  nk.failWrite=false;
  assert.equal(rpc('world_map','alice').resources[0].remaining,node.remaining);
  assert.equal(nk.player('alice').expedition,null);
});
