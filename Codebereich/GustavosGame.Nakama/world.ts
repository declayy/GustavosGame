// Persistent starting region; publish only public identity and coordinates.
const WORLD_OWNER = "00000000-0000-0000-0000-000000000000";
interface WorldPosition { userId: string; x: number; y: number; }
interface ResourceNode { id: string; x: number; y: number; resType: number; tier: number; remaining: number; refillUnix: number; }

function ensureWorldPosition(nk: nkruntime.Nakama, userId: string): WorldPosition {
    const saved = nk.storageRead([{collection: "world_positions", key: "position", userId: userId}]);
    if (saved.length) return saved[0].value as unknown as WorldPosition;
    const slots = nk.storageRead([{collection: "world", key: "region-1", userId: WORLD_OWNER}]);
    const registry: {players: WorldPosition[]} = slots.length ? slots[0].value as any : {players: []};
    if (registry.players.length >= 625) throw {code: 8, message: "Diese Startregion ist voll. Bitte den Betreiber kontaktieren."};
    const index = registry.players.length;
    const position = {userId: userId, x: ((index % 25) - 12) * 12, y: (Math.floor(index / 25) - 12) * 12};
    registry.players.push(position);
    nk.storageWrite([
        {collection: "world", key: "region-1", userId: WORLD_OWNER, value: registry, permissionRead: 0, permissionWrite: 0},
        {collection: "world_positions", key: "position", userId: userId, value: position, permissionRead: 1, permissionWrite: 0}
    ]);
    return position;
}
function resourceTemplate(id: string): ResourceNode | null {
    if (typeof id !== "string" || !/^resource-(0|[1-9][0-9]?)$/.test(id)) return null;
    const index = Number(id.substring(9));
    if (index >= 64) return null;
    const tier = 1 + Math.floor(index / 4) % 3;
    return {id: id, x: (index % 8) * 36 - 126, y: Math.floor(index / 8) * 36 - 126,
        resType: index % 4, tier: tier, remaining: 1000 * tier, refillUnix: 0};
}
function resourceAt(nk: nkruntime.Nakama, id: string, now: number, prefetched?: { [id: string]: nkruntime.StorageObject }): ResourceNode | null {
    const template = resourceTemplate(id);
    if (!template) return null;
    const rows = prefetched && prefetched[id] ? [prefetched[id]] : nk.storageRead([{collection: "world_resources", key: id, userId: WORLD_OWNER}]);
    if (!rows.length) return template;
    const node = rows[0].value as unknown as ResourceNode;
    if (node.remaining <= 0 && node.refillUnix > 0 && node.refillUnix <= now) return template;
    return node;
}
function rpcWorldMap(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
    const userId = ctx.userId!;
    ensureWorldPosition(nk, userId);
    const registry = nk.storageRead([{collection: "world", key: "region-1", userId: WORLD_OWNER}])[0].value as any;
    const positions = registry.players as WorldPosition[];
    const states = nk.storageRead(positions.map(function (p) { return {collection: STORAGE_COLLECTION, key: STORAGE_KEY, userId: p.userId}; }));
    const byId: {[id: string]: PlayerState} = Object.create(null);
    for (let i = 0; i < states.length; i++) byId[states[i].userId] = states[i].value as unknown as PlayerState;
    const now = nowSec(), resources: any[] = [], resourceRows = nk.storageRead((function () {
        const requests: nkruntime.StorageReadRequest[] = [];
        for (let i = 0; i < 64; i++) requests.push({collection: "world_resources", key: "resource-" + i, userId: WORLD_OWNER});
        return requests;
    })()), prefetched: { [id: string]: nkruntime.StorageObject } = Object.create(null);
    for (let i = 0; i < resourceRows.length; i++) prefetched[resourceRows[i].key] = resourceRows[i];
    for (let i = 0; i < 64; i++) {
        const node = resourceAt(nk, "resource-" + i, now, prefetched)!;
        resources.push({id: node.id, x: node.x, y: node.y, resType: node.resType, tier: node.tier,
            remaining: node.remaining, available: node.remaining > 0, refillUnix: node.refillUnix});
    }
    return JSON.stringify({region: "region-1", now: now, bases: positions.map(function (p) {
        const state = byId[p.userId];
        return {userId: p.userId, name: state && state.name || "Überlebender", x: p.x, y: p.y,
            power: state ? power(state) : 0, self: p.userId === userId};
    }), resources: resources});
}
function gatherWorldResource(nk: nkruntime.Nakama, userId: string, s: PlayerState, nodeId: string, fraction?: number): string | null {
    const now = s.lastTickUnix;
    const node = resourceAt(nk, nodeId, now);
    if (!node) return "Wähle ein gültiges Ressourcenfeld auf der Weltkarte.";
    if (node.remaining <= 0) return "Dieses Ressourcenfeld ist erschöpft.";
    if (fraction !== undefined && (typeof fraction !== "number" || !isFinite(fraction) || fraction <= 0 || fraction > 1)) return "Ungültiger Truppenanteil.";
    const position = ensureWorldPosition(nk, userId);
    const err = doGather(s, ["food", "wood", "steel", "fuel"][node.resType], node.tier, fraction);
    if (err) return err;
    const expedition = s.expedition!;
    expedition.nodeId = node.id;
    expedition.gatherAmount = Math.min(node.remaining, expedition.gatherAmount || 0);
    const dx = node.x - position.x, dy = node.y - position.y;
    const speed = (1 - heroMarchBonus(s, now)) * (1 - researchBonus(s, "march"));
    const travel = Math.max(1, Math.round((20 + Math.sqrt(dx * dx + dy * dy) * 0.5) * speed));
    expedition.arriveUnix = now + travel;
    expedition.returnUnix = now + 2 * travel + gatherSeconds(expedition.gatherAmount);
    node.remaining -= expedition.gatherAmount;
    // Refill only after the last reserved expedition can return.
    node.refillUnix = Math.max(node.refillUnix || 0, expedition.returnUnix + 900);
    nk.storageWrite([{collection: "world_resources", key: node.id, userId: WORLD_OWNER,
        value: node as any, permissionRead: 0, permissionWrite: 0}]);
    return null;
}
