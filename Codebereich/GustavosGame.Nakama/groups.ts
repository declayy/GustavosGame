// Native Nakama group membership is outside Storage transactions. Persist the
// intended transition first, serialize per account, and reconcile its exact target.
interface GroupMembership { group?: nkruntime.Group; state?: number; }
function groupMemberships(nk: nkruntime.Nakama, userId: string): GroupMembership[] {
    const result: GroupMembership[] = [];
    let cursor: string | undefined;
    do {
        const page = nk.userGroupsList(userId, 100, undefined, cursor);
        const entries = page.userGroups || [];
        for (let i = 0; i < entries.length; i++) if (entries[i].group && typeof entries[i].state === "number" && entries[i].state! <= 3) result.push(entries[i]);
        cursor = page.cursor;
    } while (cursor && result.length < 1000);
    return result;
}

function durableGroupOperation(method: string, ctx: nkruntime.Context, nk: nkruntime.Nakama, request: any): string {
    const userId = ctx.userId!, operationId = request._operationId;
    if (!operationId) invalidRequest("Für Allianz-Aktionen ist eine Auftrags-ID erforderlich. Bitte den Client aktualisieren.");
    delete request._operationId;
    const fingerprint = canonicalRequest(request);
    const receiptKey = {collection: "operations", key: operationId, userId: userId};
    function receipt(): string | null {
        const rows = nk.storageRead([receiptKey]);
        if (!rows.length) return null;
        if (rows[0].value.method !== method || rows[0].value.request !== fingerprint) invalidRequest("Auftrags-ID wurde bereits anders verwendet.");
        return String(rows[0].value.response);
    }
    const completed = receipt();
    if (completed !== null) return completed;
    const lockKey = {collection: "group_transitions", key: "pending", userId: userId};
    let row = nk.storageRead([lockKey])[0];
    let intent: any = row && row.value;
    if (intent && intent.busy) {
        if (intent.operationId !== operationId || intent.method !== method || intent.request !== fingerprint)
            throw {code: 9, message: "Eine Allianz-Aktion ist noch unbestätigt. Bitte den ursprünglichen Auftrag wiederholen."};
    } else {
        const memberships = groupMemberships(nk, userId);
        const current = memberships.length ? memberships[0].group! : null;
        let target = "", name = "";
        if (method === "alliance_leave") {
            if (!current) return JSON.stringify({error: "Du bist in keiner Allianz."});
            target = current.id;
        } else if (method === "alliance_join") {
            if (current) return JSON.stringify({error: "Du bist bereits in einer Allianz oder hast einen offenen Antrag."});
            if (typeof request.groupId !== "string" || !request.groupId) invalidRequest("Keine Allianz gewählt.");
            target = request.groupId;
        } else {
            name = typeof request.name === "string" ? request.name.trim() : "";
            if (name.length < 3 || name.length > 32) invalidRequest("Allianzname: 3 bis 32 Zeichen.");
            if (current) return JSON.stringify({error: "Du bist bereits in einer Allianz oder hast einen offenen Antrag."});
        }
        intent = {busy: true, operationId: operationId, method: method, request: fingerprint,
            target: target, name: name, createdUnix: nowSec()};
        try {
            nk.storageWrite([{collection: lockKey.collection, key: lockKey.key, userId: userId, value: intent,
                version: row ? row.version : "*", permissionRead: 0, permissionWrite: 0}]);
        } catch (_) {
            throw {code: 10, message: "Allianz-Aktion wurde gleichzeitig geändert. Bitte denselben Auftrag wiederholen."};
        }
        row = nk.storageRead([lockKey])[0];
    }
    function reconcile(): any | null {
        const members = groupMemberships(nk, userId);
        if (method === "alliance_leave") {
            for (let i = 0; i < members.length; i++) if (members[i].group!.id === intent.target) return null;
            return {ok: true};
        }
        for (let i = 0; i < members.length; i++) {
            const member = members[i], group = member.group!;
            if (method === "alliance_join" && group.id === intent.target) return {ok: true, pending: member.state === 3};
            if (method === "alliance_create" && group.name === intent.name && member.state === 0)
                return {ok: true, group: {id: group.id, name: group.name, members: group.edgeCount, maxCount: group.maxCount}};
        }
        return null;
    }
    let result = reconcile();
    if (result === null) {
        try {
            if (method === "alliance_leave") nk.groupUserLeave(intent.target, userId, ctx.username || userId);
            else if (method === "alliance_join") nk.groupUserJoin(intent.target, userId, ctx.username || userId);
            else nk.groupCreate(userId, intent.name, userId, "de", "Überlebenden-Allianz", null, true, {}, 100);
        } catch (error) {
            result = reconcile();
            if (result === null) {
                // Known validation/not-found/conflict failures do not commit membership.
                // Unknown transport/database errors remain recoverable intents, never a new target.
                const code = Number((error as any).code);
                const message = String((error as any).message || error).toLowerCase();
                if (code === 3 || code === 5 || code === 6 || code === 7 || /group (not found|is full|name.*already)|group.*already exists/.test(message))
                    result = {error: "Allianz-Aktion abgelehnt: " + String((error as any).message || error)};
                else throw {code: 14, message: "Allianz-Aktion nicht bestätigt. Bitte denselben Auftrag wiederholen."};
            }
        }
        if (result === null) result = reconcile();
        if (result === null) throw {code: 14, message: "Allianz-Status noch nicht bestätigt. Bitte denselben Auftrag wiederholen."};
    }
    const response = JSON.stringify(result);
    try {
        nk.storageWrite([
            {collection: lockKey.collection, key: lockKey.key, userId: userId,
                value: {busy: false, operationId: operationId}, version: row.version, permissionRead: 0, permissionWrite: 0},
            {collection: receiptKey.collection, key: receiptKey.key, userId: userId,
                value: {method: method, request: fingerprint, response: response, createdUnix: nowSec()},
                version: "*", permissionRead: 0, permissionWrite: 0}
        ]);
    } catch (error) {
        const replay = receipt();
        if (replay !== null) return replay;
        throw error;
    }
    return response;
}
