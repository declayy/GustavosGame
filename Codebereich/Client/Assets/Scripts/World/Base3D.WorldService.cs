using System;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace GustavosGame.Client
{
    public partial class Base3D
    {
        bool _worldLoading;
        float _nextWorldRefresh;
        JObject _worldSnapshot;
        Vector3 _ownWorldPosition;

        async void RefreshWorldMap()
        {
            if (_destroyed || !_online || _worldRoot == null || _worldLoading) return;
            _worldLoading = true;
            _nextWorldRefresh = Time.unscaledTime + 15f;
            try
            {
                var reply = await _network.RpcAsync("world_map");
                if (_destroyed) return;
                var map = JObject.Parse(reply.Payload);
                if (map["error"] != null) { _status = (string)map["error"]; return; }
                if (JToken.DeepEquals(_worldSnapshot?["bases"], map["bases"]) && JToken.DeepEquals(_worldSnapshot?["resources"], map["resources"])) return;
                bool first = _worldSnapshot == null;
                _worldSnapshot = map;
                string selectedId = _worldSel?.NodeId ?? _worldSel?.UserId;
                for (int i = _worldNodes.Count - 1; i >= 0; i--)
                {
                    var old = _worldNodes[i];
                    if (old == null) { _worldNodes.RemoveAt(i); continue; }
                    if (old.Type == WorldNode.Kind.Resource || old.Type == WorldNode.Kind.Player || old.Type == WorldNode.Kind.YourBase)
                    {
                        old.gameObject.SetActive(false);
                        Destroy(old.gameObject); _worldNodes.RemoveAt(i);
                        if (_worldSel == old) _worldSel = null;
                    }
                }
                foreach (var entry in map["bases"] ?? new JArray())
                {
                    var position = new Vector3((float)entry["x"], 0, (float)entry["y"]);
                    bool self = (bool?)entry["self"] ?? false;
                    MakeSpaceForServerNode(position, 9f);
                    MakeWorldBase(position, (string)entry["name"] ?? "Kommandant", Hex(self ? "2f8f8a" : "6a5a44"), self ? WorldNode.Kind.YourBase : WorldNode.Kind.Player, 0, 2f);
                    var node = _worldNodes[_worldNodes.Count - 1];
                    node.UserId = (string)entry["userId"]; node.Power = (long?)entry["power"] ?? 0;
                    if (self) _ownWorldPosition = position;
                    if (selectedId == node.UserId) _worldSel = node;
                }
                foreach (var entry in map["resources"] ?? new JArray())
                {
                    int resourceType = (int)entry["resType"];
                    if (resourceType < 0 || resourceType >= ResKeys.Length) continue;
                    var position = new Vector3((float)entry["x"], 0, (float)entry["y"]);
                    MakeSpaceForServerNode(position, 5f);
                    MakeResourceField(position, (int)entry["tier"], resourceType, 1f);
                    var node = _worldNodes[_worldNodes.Count - 1];
                    node.NodeId = (string)entry["id"]; node.Remaining = (long)entry["remaining"]; node.Available = (bool)entry["available"];
                    node.Label += " · " + node.Remaining + (node.Available ? "" : " (belegt/erschöpft)");
                    if (selectedId == node.NodeId) _worldSel = node;
                    if (_serverState?["expedition"] is JObject expedition && (string)expedition["nodeId"] == node.NodeId) _expTargetPos = position;
                }
                if (first && _worldMode) { _pivot = _ownWorldPosition; UpdateCamera(); }
            }
            catch (OperationCanceledException) { }
            catch (Exception error) { if (!_destroyed) _status = "Weltkarte: " + error.Message; }
            finally { _worldLoading = false; }
        }

        void MakeSpaceForServerNode(Vector3 position, float radius)
        {
            for (int i = _worldNodes.Count - 1; i >= 0; i--)
            {
                var node = _worldNodes[i];
                if (node == null || (node.Type != WorldNode.Kind.Npc && node.Type != WorldNode.Kind.Zombie)) continue;
                if (Vector3.Distance(node.transform.position, position) >= radius) continue;
                if (_worldSel == node) _worldSel = null;
                node.gameObject.SetActive(false); Destroy(node.gameObject); _worldNodes.RemoveAt(i);
            }
        }
    }
}
