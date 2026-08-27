using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Nakama;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace GustavosGame.Client
{
    public enum GameConnectionState { Disconnected, Connecting, Connected, Error, Disposed }

    // One owner per scene. Never replaces an existing device identity or automatically retries a mutation.
    public sealed class NakamaGameService : IDisposable
    {
        const string IdentityKey = "apoc_device_id";
        const string CreationPendingKey = "apoc_device_creation_pending";
        readonly IClient client;
        readonly string deviceId;
        readonly MutationJournal journal;
        readonly SerialRequestQueue requests = new SerialRequestQueue();
        readonly HashSet<string> inFlightMutations = new HashSet<string>();
        readonly RetryConfiguration noRetries = new RetryConfiguration(0, 0);
        ISession session;
        ISocket socket;
        bool mayCreate, disposed;
        public GameConnectionState State { get; private set; }
        public string LastError { get; private set; }
        public int PendingRequests { get; private set; }
        public CancellationToken Lifetime => requests.Token;
        public ISocket Socket => socket;
        public bool HasPendingMutation => journal.Pending != null;

        public NakamaGameService(NakamaConnectionSettings settings)
        {
            var endpoint = settings.Endpoint();
            client = new Nakama.Client(endpoint.Scheme, endpoint.Host, endpoint.Port, settings.ServerKey, HttpRequestAdapter.WithGzip(), false);
            client.GlobalRetryConfiguration = noRetries;
            deviceId = DeviceIdentity.GetOrCreate(PlayerPrefs.GetString(IdentityKey, ""), () => Guid.NewGuid().ToString("D"), id =>
            {
                PlayerPrefs.SetString(IdentityKey, id);
                PlayerPrefs.SetInt(CreationPendingKey, 1);
                PlayerPrefs.Save();
            });
            mayCreate = PlayerPrefs.GetInt(CreationPendingKey, 0) == 1;
            string pendingKey = "apoc_pending_action:" + deviceId + ":" + Uri.EscapeDataString(settings.Endpoint().AbsoluteUri);
            journal = new MutationJournal(PlayerPrefs.GetString(pendingKey, ""), value => { PlayerPrefs.SetString(pendingKey, value); PlayerPrefs.Save(); });
        }

        async Task EnsureSession(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (session != null && !session.HasExpired(DateTime.UtcNow.AddMinutes(5))) return;
            State = GameConnectionState.Connecting;
            if (session != null && !session.IsRefreshExpired)
                session = await client.SessionRefreshAsync(session, canceller: token);
            else
                session = await client.AuthenticateDeviceAsync(deviceId, create: mayCreate, canceller: token);
            token.ThrowIfCancellationRequested();
            mayCreate = false;
            PlayerPrefs.SetInt(CreationPendingKey, 0);
            PlayerPrefs.Save();
            State = GameConnectionState.Connected;
            LastError = null;
        }

        public async Task<IApiRpc> RpcAsync(string rpc, string json = "{}")
        {
            Lifetime.ThrowIfCancellationRequested();
            bool mutation = !RequestPolicy.IsReadOnly(rpc);
            var payload = string.IsNullOrWhiteSpace(json) ? new JObject() : JObject.Parse(json);
            string fingerprint = rpc + ":" + payload.ToString(Formatting.None);
            if (mutation && !inFlightMutations.Add(fingerprint))
                throw new InvalidOperationException("Dieser Auftrag läuft bereits.");
            PendingRequests++;
            try
            {
                string body = payload.ToString(Formatting.None);
                if (mutation) body = journal.Begin(rpc, fingerprint, id => { payload["_operationId"] = id; return payload.ToString(Formatting.None); }).Payload;
                var result = await requests.Run(async token =>
                {
                    await EnsureSession(token);
                    var reply = await client.RpcAsync(session, rpc, body, noRetries, token);
                    token.ThrowIfCancellationRequested();
                    State = GameConnectionState.Connected;
                    LastError = null;
                    return reply;
                });
                JObject.Parse(result.Payload); // malformed responses are unconfirmed, so keep the durable outbox.
                if (mutation) journal.Complete();
                return result;
            }
            catch (OperationCanceledException) when (Lifetime.IsCancellationRequested) { throw; }
            catch (Exception error)
            {
                State = GameConnectionState.Error;
                LastError = mutation
                    ? "Auftrag nicht bestätigt; vor erneutem Auslösen den Spielstand aktualisieren. " + error.Message
                    : error.Message;
                throw new InvalidOperationException(LastError, error);
            }
            finally { PendingRequests--; if (mutation) inFlightMutations.Remove(fingerprint); }
        }

        public Task<IApiRpc> RetryPendingAsync()
        {
            if (journal.Pending == null) throw new InvalidOperationException("Kein unbestätigter Auftrag.");
            var payload = JObject.Parse(journal.Pending.Payload);
            payload.Remove("_operationId");
            return RpcAsync(journal.Pending.Rpc, payload.ToString(Formatting.None));
        }

        int chatGeneration;
        public Task<ISocket> ConnectChatAsync() => requests.Run(async token =>
        {
            int generation = chatGeneration;
            await EnsureSession(token);
            if (socket != null && socket.IsConnected) return socket;
            if (socket != null) await socket.CloseAsync();
            token.ThrowIfCancellationRequested();
            var candidate = client.NewSocket();
            socket = candidate;
            await candidate.ConnectAsync(session);
            if (token.IsCancellationRequested || generation != chatGeneration)
            {
                await candidate.CloseAsync();
                throw new OperationCanceledException("Chat-Verbindung wurde beendet.", token);
            }
            return candidate;
        });

        public async Task DisconnectChatAsync()
        {
            chatGeneration++;
            var old = socket;
            socket = null;
            if (old != null) await old.CloseAsync();
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            requests.Dispose();
            State = GameConnectionState.Disposed;
            CloseSocket();
        }

        async void CloseSocket()
        {
            try { await DisconnectChatAsync(); }
            catch (Exception error) { Debug.LogWarning("Chat-Abbau: " + error.Message); }
        }
    }
}
