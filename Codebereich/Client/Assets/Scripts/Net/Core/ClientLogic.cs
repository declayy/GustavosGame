using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GustavosGame.Client
{
    public static class DeviceIdentity
    {
        public static string GetOrCreate(string stored, Func<string> create, Action<string> persist)
        {
            if (!string.IsNullOrEmpty(stored)) return stored;
            var identity = create();
            if (string.IsNullOrEmpty(identity)) throw new InvalidOperationException("Geräte-ID fehlt.");
            persist(identity);
            return identity;
        }
    }

    public sealed class StateRevisionGate
    {
        long? accepted;
        public bool TryAccept(long? revision)
        {
            if (accepted.HasValue && (!revision.HasValue || revision.Value < accepted.Value)) return false;
            accepted = revision;
            return true;
        }
    }

    public static class ClientTimers
    {
        public static bool IsDue(long finishUnix, long nowUnix) => finishUnix > 0 && finishUnix <= nowUnix;
    }

    // Ownership lasts until every pointer is released; moving off a UI control never transfers it.
    public sealed class GestureOwnership
    {
        bool active, blocked, moved;
        public bool CanMove => active && !blocked;
        public void Begin(bool overUi) { active = true; blocked = overUi; moved = false; }
        public void AddPointer(bool overUi) { blocked |= overUi; moved = true; }
        public void Move(float distance) { moved |= distance > 8f; }
        public bool End() { bool select = active && !blocked && !moved; active = false; return select; }
        public void Cancel() { active = false; blocked = true; }
    }

    public static class RequestPolicy
    {
        static readonly HashSet<string> Reads = new HashSet<string>(StringComparer.Ordinal)
        { "get_state", "world_map", "alliance_info", "alliance_list", "leaderboard", "boss_info", "dialogue_get", "healthcheck" };
        public static bool IsReadOnly(string rpc) => Reads.Contains(rpc);
    }

    public sealed class PendingMutation
    {
        public string Rpc { get; internal set; }
        public string Fingerprint { get; internal set; }
        public string OperationId { get; internal set; }
        public string Payload { get; internal set; }
    }

    // Small durable outbox. No credentials are stored; payload is the exact game RPC body.
    public sealed class MutationJournal
    {
        readonly Action<string> persist;
        public PendingMutation Pending { get; private set; }
        static string Encode(string text) => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(text));
        static string Decode(string text) => System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(text));
        public MutationJournal(string saved, Action<string> persist)
        {
            this.persist = persist;
            if (string.IsNullOrEmpty(saved)) return;
            var parts = saved.Split('\n');
            if (parts.Length != 5 || parts[0] != "v1" || !Guid.TryParse(parts[2], out _))
                throw new InvalidOperationException("Gespeicherter Auftrag ist ungültig; nicht automatisch gelöscht. Wiederherstellung erforderlich.");
            Pending = new PendingMutation { Rpc = parts[1], OperationId = parts[2], Payload = Decode(parts[3]), Fingerprint = Decode(parts[4]) };
        }
        public PendingMutation Begin(string rpc, string fingerprint, Func<string, string> makePayload)
        {
            if (Pending != null)
            {
                if (Pending.Rpc != rpc || Pending.Fingerprint != fingerprint)
                    throw new InvalidOperationException("Zuerst den unbestätigten Auftrag wiederholen oder den Support zur Klärung kontaktieren.");
                return Pending;
            }
            string operationId = Guid.NewGuid().ToString("D");
            var next = new PendingMutation { Rpc = rpc, Fingerprint = fingerprint, OperationId = operationId, Payload = makePayload(operationId) };
            persist("v1\n" + next.Rpc + "\n" + operationId + "\n" + Encode(next.Payload) + "\n" + Encode(fingerprint));
            Pending = next;
            return next;
        }
        public void Complete() { persist(""); Pending = null; }
    }

    public sealed class SerialRequestQueue : IDisposable
    {
        readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        readonly CancellationTokenSource lifetime = new CancellationTokenSource();
        public CancellationToken Token => lifetime.Token;
        public async Task<T> Run<T>(Func<CancellationToken, Task<T>> operation)
        {
            var token = lifetime.Token;
            token.ThrowIfCancellationRequested();
            await gate.WaitAsync(token);
            try
            {
                token.ThrowIfCancellationRequested();
                var result = await operation(token);
                // SDK transports without cancellation can finish after scene unload. Never publish that result.
                token.ThrowIfCancellationRequested();
                return result;
            }
            finally { gate.Release(); }
        }
        public void Dispose() { lifetime.Cancel(); }
    }
}
