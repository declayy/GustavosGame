using System;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace GustavosGame.Client
{
    public partial class Base3D
    {
        public async Task<JObject> ProgressionRequest(string rpc, JObject payload = null)
        {
            if (_destroyed || !_online) { _status = "Bitte zuerst mit dem Server verbinden."; return null; }
            try
            {
                var reply = await _network.RpcAsync(rpc, (payload ?? new JObject()).ToString());
                if (_destroyed) return null;
                var data = JObject.Parse(reply.Payload);
                if (data["error"] != null) { _status = (string)data["error"]; return null; }
                var state = data["state"] as JObject ?? (data["buildings"] is JArray ? data : null);
                if (state != null) ApplyState(state.ToString(), _selected != null ? _selected.ServerId : -1);
                _status = "Aktion bestätigt.";
                return data;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception error) { if (!_destroyed) _status = error.Message; return null; }
        }

        public Task<JObject> CampaignAttack() => ProgressionRequest("campaign_attack");
        public Task<JObject> StoryClaim() => ProgressionRequest("story_claim");
        public Task<JObject> CityEventChoose(int choice) => ProgressionRequest("city_event_choose", new JObject { ["choice"] = choice });
        public Task<JObject> ExploreClaim(string spot) => ProgressionRequest("explore_claim", new JObject { ["spot"] = spot });
        public Task<JObject> HeroEquip(string hero, string gear) => ProgressionRequest("hero_equip", new JObject { ["hero"] = hero, ["gear"] = gear });
        public Task<JObject> HeroSkill(string hero) => ProgressionRequest("hero_skill", new JObject { ["hero"] = hero });
        public Task<JObject> DialogueGet(string npc) => ProgressionRequest("dialogue_get", new JObject { ["npc"] = npc });
        public Task<JObject> DialogueChoose(string npc, string node, int option) => ProgressionRequest("dialogue_choose", new JObject { ["npc"] = npc, ["node"] = node, ["option"] = option });

        public void OpenBuildingPanel(string action)
        {
            if (_worldMode) ExitWorld();
            CloseAllPopups();
            if (action == "wall" || action == "traps") { _wallSelected = true; return; }
            foreach (var tag in _tags)
            {
                bool matches = action == "building" ? tag.Type == "Headquarters" : action == "heal" ? tag.Type == "Hospital" : IsTroopBuilding(tag.Type);
                if (matches) { Select(tag); return; }
            }
            _status = "Das benötigte Gebäude ist noch nicht gebaut.";
        }
    }
}
