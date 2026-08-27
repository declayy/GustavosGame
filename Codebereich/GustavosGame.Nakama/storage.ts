// Request-scoped optimistic transactions. No global mutable player state.
type GameRpc = (ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string) => string;
interface SnapshotEntry { request: nkruntime.StorageReadRequest; object: nkruntime.StorageObject | null; }

function storageObjectId(r: {collection: string; key: string; userId?: string}): string {
    return r.collection + "/" + r.key + "/" + (r.userId || "00000000-0000-0000-0000-000000000000");
}
function jsonCopy<T>(value: T): T { return JSON.parse(JSON.stringify(value)); }
function invalidRequest(message: string): never { throw { code: 3, message: message }; }

function checkedPayload(payload: string): any {
    if (payload && payload.length > 16384) invalidRequest("Anfrage zu groß.");
    let parsed: any;
    try { parsed = JSON.parse(payload || "{}"); } catch (_) { return invalidRequest("Ungültiges JSON."); }
    if (!parsed || typeof parsed !== "object" || Array.isArray(parsed)) invalidRequest("Ein JSON-Objekt wird erwartet.");
    function check(value: any, depth: number): void {
        if (depth > 8) invalidRequest("Anfrage zu tief verschachtelt.");
        if (typeof value === "number" && !isFinite(value)) invalidRequest("Ungültige Zahl.");
        if (typeof value === "string" && (value === "prototype" || Object.prototype.hasOwnProperty.call(Object.prototype, value))) invalidRequest("Ungültiger Bezeichner.");
        if (value && typeof value === "object") for (const key in value) {
            if (!Object.prototype.hasOwnProperty.call(value, key)) continue;
            if (key === "__proto__" || key === "prototype" || key === "constructor") invalidRequest("Ungültiges Feld.");
            check(value[key], depth + 1);
        }
    }
    check(parsed, 0);
    return parsed;
}

// Sorting keys makes retries insensitive to JSON property order.
function canonicalRequest(value: any): string {
    if (value === null || typeof value !== "object") return JSON.stringify(value);
    if (Array.isArray(value)) return "[" + value.map(canonicalRequest).join(",") + "]";
    return "{" + Object.keys(value).sort().map(function (k) { return JSON.stringify(k) + ":" + canonicalRequest(value[k]); }).join(",") + "}";
}

function transactionalRpc(name: string, handler: GameRpc): GameRpc {
    return function (ctx, logger, nk, payload): string {
        if (name === "healthcheck") return handler(ctx, logger, nk, payload);
        if (!ctx.userId) throw { code: 16, message: "Anmeldung erforderlich." };
        const request = checkedPayload(payload);
        const operationId = request._operationId;
        if (operationId !== undefined && (typeof operationId !== "string" || !/^[A-Za-z0-9_-]{8,80}$/.test(operationId))) invalidRequest("Ungültige Auftrags-ID.");
        if (name === "alliance_create" || name === "alliance_join" || name === "alliance_leave") return durableGroupOperation(name, ctx, nk, request);
        delete request._operationId;
        const fingerprint = canonicalRequest(request);
        // Receipts contain no credentials. Keep them until the operator's retention job runs.
        const receiptKey: nkruntime.StorageReadRequest = { collection: "operations", key: operationId || "unused", userId: ctx.userId };

        for (let attempt = 0; attempt < 4; attempt++) {
            const snapshots: { [id: string]: SnapshotEntry } = Object.create(null);
            const staged: { [id: string]: nkruntime.StorageWriteRequest } = Object.create(null);
            const afterCommit: (() => void)[] = [];
            let externalEffect = false;
            const tx = Object.create(nk) as nkruntime.Nakama;

            tx.storageRead = function (requests): nkruntime.StorageObject[] {
                const missing: nkruntime.StorageReadRequest[] = [];
                for (let i = 0; i < requests.length; i++) {
                    const id = storageObjectId(requests[i]);
                    if (!snapshots[id]) {
                        snapshots[id] = { request: jsonCopy(requests[i]), object: null };
                        missing.push(requests[i]);
                    }
                }
                if (missing.length) {
                    const found = nk.storageRead(missing);
                    for (let i = 0; i < found.length; i++) snapshots[storageObjectId(found[i])].object = jsonCopy(found[i]);
                }
                const result: nkruntime.StorageObject[] = [];
                for (let i = 0; i < requests.length; i++) {
                    const id = storageObjectId(requests[i]);
                    const write = staged[id];
                    if (write) result.push(jsonCopy(write) as nkruntime.StorageObject);
                    else if (snapshots[id].object) result.push(jsonCopy(snapshots[id].object!));
                }
                return result;
            };
            tx.storageWrite = function (writes): nkruntime.StorageWriteAck[] {
                tx.storageRead(writes.map(function (w) { return { collection: w.collection, key: w.key, userId: w.userId || "00000000-0000-0000-0000-000000000000" }; }));
                return writes.map(function (write) {
                    const id = storageObjectId(write), initial = snapshots[id].object;
                    // A player is versioned once per operation, even if several helpers save it.
                    if (write.collection === "base" && write.key === "state") {
                        write.value.revision = ((initial && Number(initial.value.revision)) || 0) + 1;
                    }
                    staged[id] = jsonCopy(write);
                    staged[id].version = initial ? initial.version : "*";
                    return { collection: write.collection, key: write.key, userId: write.userId || "", version: staged[id].version! };
                });
            };
            // Leaderboards are derived data, never publish an uncommitted economy change.
            tx.leaderboardRecordWrite = function (): any {
                const args = Array.prototype.slice.call(arguments);
                afterCommit.push(function () { (nk.leaderboardRecordWrite as any).apply(nk, args); });
            };
            tx.leaderboardRecordDelete = function (): any {
                const args = Array.prototype.slice.call(arguments);
                afterCommit.push(function () { (nk.leaderboardRecordDelete as any).apply(nk, args); });
            };
            ["groupCreate", "groupUserJoin", "groupUserLeave"].forEach(function (method) {
                (tx as any)[method] = function (): any {
                    externalEffect = true;
                    return (nk as any)[method].apply(nk, arguments);
                };
            });

            if (operationId) {
                const found = tx.storageRead([receiptKey]);
                if (found.length) {
                    const receipt = found[0].value;
                    if (receipt.method !== name || receipt.request !== fingerprint) invalidRequest("Auftrags-ID wurde bereits für eine andere Anfrage verwendet.");
                    return String(receipt.response);
                }
            }
            const result = handler(ctx, logger, tx, JSON.stringify(request));
            if (operationId) tx.storageWrite([{
                collection: receiptKey.collection, key: receiptKey.key, userId: ctx.userId,
                value: { method: name, request: fingerprint, response: result, createdUnix: nowSec() },
                permissionRead: 0, permissionWrite: 0,
            }]);

            const writes: nkruntime.StorageWriteRequest[] = Object.keys(staged).map(function (id) { return staged[id]; });
            if (writes.length) {
                // Read dependencies also participate in CAS so cross-player checks cannot use stale data.
                for (const id in snapshots) {
                    const snap = snapshots[id], obj = snap.object;
                    if (!staged[id] && obj) writes.push({ collection: obj.collection, key: obj.key, userId: obj.userId,
                        value: obj.value, version: obj.version, permissionRead: obj.permissionRead, permissionWrite: obj.permissionWrite });
                }
                try { nk.storageWrite(writes); }
                catch (error) {
                    const message = String((error as any).message || error).toLowerCase();
                    const rejected = message.indexOf("storage write rejected") >= 0 || message.indexOf("version check") >= 0;
                    if (!externalEffect && rejected && attempt < 3) {
                        const ids = Object.keys(snapshots);
                        const fresh = nk.storageRead(ids.map(function (id) { return snapshots[id].request; }));
                        const versions: { [id: string]: string } = Object.create(null);
                        for (let i = 0; i < fresh.length; i++) versions[storageObjectId(fresh[i])] = fresh[i].version;
                        let changed = false;
                        for (let i = 0; i < ids.length; i++) {
                            const old = snapshots[ids[i]].object;
                            if ((old ? old.version : undefined) !== versions[ids[i]]) changed = true;
                        }
                        if (changed) continue;
                    }
                    throw error;
                }
            }
            for (let i = 0; i < afterCommit.length; i++) {
                try { afterCommit[i](); } catch (_) { logger.warn("Derived leaderboard update failed after committed RPC %s", name); }
            }
            return result;
        }
        throw { code: 10, message: "Spielstand wurde gleichzeitig geändert. Bitte erneut versuchen." };
    };
}

function acceptedGroupUsers(nk: nkruntime.Nakama, groupId: string): nkruntime.GroupUser[] {
    const result: nkruntime.GroupUser[] = [];
    let cursor: string | undefined;
    do {
        const page = nk.groupUsersList(groupId, 100, undefined, cursor);
        const users = page.groupUsers || [];
        for (let i = 0; i < users.length; i++) {
            const member = users[i];
            if (typeof member.state === "number" && member.state >= 0 && member.state <= 2) result.push(member);
        }
        cursor = page.cursor;
    } while (cursor && result.length < 1000);
    return result;
}
