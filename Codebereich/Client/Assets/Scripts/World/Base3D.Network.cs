using System;
using System.Threading.Tasks;
using Nakama;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace GustavosGame.Client
{
    public partial class Base3D
    {
        readonly StateRevisionGate _revisionGate = new StateRevisionGate();
        bool _destroyed, _connecting, _joiningChat, _joiningAlliance, _paused;
        int _chatGeneration;
        string _chatGroupId;
        NakamaConnectionSettings _runtimeConnectionSettings;
        float _nextStateRefresh, _periodicRefresh;
        public int StateVersion { get; private set; }
        public string ConnectionStatus => _network == null ? "Nicht verbunden" : _network.State.ToString();
        public string StatusMessage => _status;
        public bool RequestPending => _network != null && _network.PendingRequests > 0;
        public bool HasPendingAction => _network != null && _network.HasPendingMutation;

        public async void RetryPendingAction()
        {
            if (_destroyed || _network == null || RequestPending) return;
            try
            {
                var reply = await _network.RetryPendingAsync();
                var response = JObject.Parse(reply.Payload);
                _status = (string)response["error"] ?? "Auftrag bestätigt; Zustand wird aktualisiert.";
                var current = await _network.RpcAsync("get_state");
                if (_destroyed) return;
                _online = true; ApplyState(current.Payload, _selected != null ? _selected.ServerId : -1);
                AllianceRefresh();
                if (_worldMode) RefreshWorldMap();
            }
            catch (OperationCanceledException) { }
            catch (Exception error) { if (!_destroyed) _status = error.Message; }
        }

        public void Reconnect() => ConnectAndLoad();

        async void ConnectAndLoad()
        {
            if (_destroyed || _connecting) return;
            _connecting = true;
            try
            {
                if (_network == null)
                {
                    var settings = connectionSettings != null ? connectionSettings : Resources.Load<NakamaConnectionSettings>("NakamaConnection");
                    if (settings == null) settings = _runtimeConnectionSettings = ScriptableObject.CreateInstance<NakamaConnectionSettings>();
                    _network = new NakamaGameService(settings);
                }
                _status = "Verbinde mit Server …";
                var reply = await _network.RpcAsync("get_state");
                if (_destroyed) return;
                _online = true;
                ApplyState(reply.Payload, -1);
                _periodicRefresh = Time.unscaledTime + 15f;
                _status = "Verbunden. Tippe ein Gebäude an.";
                if (!_paused) ConnectChat();
                if (_worldMode) RefreshWorldMap();
            }
            catch (OperationCanceledException) { }
            catch (Exception error)
            {
                if (_destroyed) return;
                _online = false;
                _status = "Offline – " + error.Message + " · Neu verbinden verfügbar; Geräte-ID bleibt erhalten.";
                // Show the existing scene only. Never clear a loaded online base or silently create another identity.
                if (_serverState == null && _tags.Count == 0)
                {
                    foreach (var lot in Layout) BuildBuilding(lot, 1);
                    RebuildEnvironment();
                }
            }
            finally { _connecting = false; }
        }

        async void ConnectChat()
        {
            if (_destroyed || _paused || _network == null || _joiningChat) return;
            _joiningChat = true;
            int generation = _chatGeneration;
            try
            {
                if (_socket != null) _socket.ReceivedChannelMessage -= OnChatMessage;
                _socket = await _network.ConnectChatAsync();
                if (_destroyed || generation != _chatGeneration) return;
                _socket.ReceivedChannelMessage += OnChatMessage;
                _worldChannel = await _socket.JoinChatAsync("welt", ChannelType.Room, true, false);
                if (_destroyed || generation != _chatGeneration) return;
                JoinAllianceChat();
            }
            catch (OperationCanceledException) { }
            catch (Exception error) { if (!_destroyed) _status = "Chat-Verbindung: " + error.Message; }
            finally { _joiningChat = false; }
        }

        public async void JoinAllianceChat()
        {
            if (_destroyed || _joiningAlliance || _socket == null || !_socket.IsConnected) return;
            _joiningAlliance = true;
            try
            {
                string groupId = _allianceInfo?["group"] is JObject group ? (string)group["id"] : null;
                if (groupId == _chatGroupId && _allianceChannel != null) return;
                var previous = _allianceChannel;
                _allianceChannel = null; _chatGroupId = null;
                if (previous != null) await _socket.LeaveChatAsync(previous.Id);
                if (_destroyed || string.IsNullOrEmpty(groupId)) return;
                _allianceChannel = await _socket.JoinChatAsync(groupId, ChannelType.Group, true, false);
                if (_destroyed) return;
                _chatGroupId = groupId;
                lock (_chatLock) _chatAlliance.Clear();
            }
            catch (Exception error) { if (!_destroyed) _status = "Allianz-Chat: " + error.Message; }
            finally { _joiningAlliance = false; }
        }

        void OnChatMessage(IApiChannelMessage message)
        {
            if (_destroyed) return;
            try
            {
                if (message.ChannelId != _worldChannel?.Id && message.ChannelId != _allianceChannel?.Id) return;
                var content = JObject.Parse(message.Content);
                string text = (string)content["text"];
                if (string.IsNullOrWhiteSpace(text)) return;
                string line = (message.Username ?? "?") + "|~|" + text;
                lock (_chatLock)
                {
                    var list = message.ChannelId == _allianceChannel?.Id ? _chatAlliance : _chatWorld;
                    list.Add(line);
                    if (list.Count > 80) list.RemoveAt(0);
                }
            }
            catch (Exception error) { Debug.LogWarning("Chat-Empfang: " + error.Message); }
        }

        public async Task<bool> SendChatAsync(string text, bool alliance)
        {
            try
            {
                if (_destroyed || !ChatConnected) { _status = "Chat nicht verbunden."; return false; }
                var channel = alliance ? _allianceChannel : _worldChannel;
                if (channel == null) { _status = "Chat-Kanal nicht bereit."; return false; }
                string clean = (text ?? "").Trim();
                if (clean.Length == 0) return false;
                if (clean.Length > 200) clean = clean.Substring(0, 200);
                await _socket.WriteChatMessageAsync(channel.Id, new JObject { ["text"] = clean }.ToString());
                return !_destroyed;
            }
            catch (Exception error) { if (!_destroyed) _status = "Chat senden: " + error.Message; return false; }
        }

        public async void SendChat(string text, bool alliance) { await SendChatAsync(text, alliance); }

        async void OnApplicationPause(bool paused)
        {
            _paused = paused;
            _chatGeneration++;
            if (_destroyed || _network == null) return;
            if (paused)
            {
                if (_socket != null) _socket.ReceivedChannelMessage -= OnChatMessage;
                _worldChannel = _allianceChannel = null; _chatGroupId = null;
                _socket = null;
                try { await _network.DisconnectChatAsync(); } catch (Exception error) { Debug.LogWarning(error.Message); }
            }
            else ConnectAndLoad();
        }

        void OnDestroy()
        {
            _destroyed = true;
            _online = false;
            if (_socket != null) _socket.ReceivedChannelMessage -= OnChatMessage;
            _worldChannel = _allianceChannel = null;
            _network?.Dispose();
            StopAllCoroutines();
            if (_runtimeConnectionSettings != null) Destroy(_runtimeConnectionSettings);
            if (_baseRoot != null) Destroy(_baseRoot.gameObject);
            if (_worldRoot != null) Destroy(_worldRoot.gameObject);
        }
    }
}
