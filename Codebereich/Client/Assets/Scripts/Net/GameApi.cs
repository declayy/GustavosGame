using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using UnityEngine.Networking;

namespace GustavosGame.Client
{
    /// <summary>
    /// Dünner HTTP-Client zum GustavosGame-Backend. Coroutine-basiert – aus einem
    /// MonoBehaviour via StartCoroutine(api.Xxx(...)) aufrufen. Verwendet Newtonsoft
    /// (Package "com.unity.nuget.newtonsoft-json") fürs JSON.
    /// </summary>
    public class GameApi
    {
        public string BaseUrl;
        public string Token;

        static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            NullValueHandling = NullValueHandling.Ignore
        };

        public GameApi(string baseUrl)
        {
            BaseUrl = baseUrl.TrimEnd('/');
        }

        public bool IsLoggedIn { get { return !string.IsNullOrEmpty(Token); } }

        // ── Auth ──────────────────────────────────────────────────────────────
        public IEnumerator Register(string name, string password, Action<AuthResponse> ok, Action<string> err)
        {
            return Send<AuthResponse>("POST", "/register", new { name, password }, false, a => { Token = a.Token; ok(a); }, err);
        }

        public IEnumerator Login(string name, string password, Action<AuthResponse> ok, Action<string> err)
        {
            return Send<AuthResponse>("POST", "/login", new { name, password }, false, a => { Token = a.Token; ok(a); }, err);
        }

        // ── Basis / Aktionen ──────────────────────────────────────────────────
        public IEnumerator GetState(Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("GET", "/state", null, true, ok, err);
        }

        public IEnumerator Upgrade(int buildingId, Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("POST", "/upgrade", new { buildingId }, true, ok, err);
        }

        public IEnumerator Construct(string building, Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("POST", "/construct", new { building }, true, ok, err);
        }

        public IEnumerator Train(string troop, int count, Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("POST", "/train", new { troop, count }, true, ok, err);
        }

        public IEnumerator Speedup(string kind, Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("POST", "/speedup", new { kind }, true, ok, err);
        }

        public IEnumerator Attack(int hordeLevel, Action<AttackResult> ok, Action<string> err)
        {
            return Send<AttackResult>("POST", "/attack", new { hordeLevel }, true, ok, err);
        }

        public IEnumerator Heal(Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("POST", "/heal", new { troops = (object)null }, true, ok, err);
        }

        public IEnumerator Research(string tech, Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("POST", "/research", new { tech }, true, ok, err);
        }

        public IEnumerator Hero(string hero, Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("POST", "/hero", new { hero }, true, ok, err);
        }

        public IEnumerator UseItem(string item, int count, Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("POST", "/useitem", new { item, count }, true, ok, err);
        }

        // ── Quests ────────────────────────────────────────────────────────────
        public IEnumerator GetQuests(Action<QuestsResponse> ok, Action<string> err)
        {
            return Send<QuestsResponse>("GET", "/quests", null, true, ok, err);
        }

        public IEnumerator ClaimQuest(string scope, int index, Action<RewardResponse> ok, Action<string> err)
        {
            return Send<RewardResponse>("POST", "/quests/claim", new { scope, index }, true, ok, err);
        }

        // ── Allianz ───────────────────────────────────────────────────────────
        public IEnumerator GetAlliances(Action<List<AllianceSummary>> ok, Action<string> err)
        {
            return Send<List<AllianceSummary>>("GET", "/alliance/list", null, true, ok, err);
        }

        public IEnumerator GetMyAlliance(Action<AllianceView> ok, Action<string> err)
        {
            return Send<AllianceView>("GET", "/alliance", null, true, ok, err);
        }

        public IEnumerator AllianceCreate(string name, string tag, Action<string> ok, Action<string> err)
        {
            return Send<RewardResponse>("POST", "/alliance/create", new { name, tag }, true,
                r => ok(r != null ? r.Message : "Allianz gegründet."), err);
        }

        public IEnumerator AllianceJoin(string allianceId, Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("POST", "/alliance/join", new { allianceId }, true, ok, err);
        }

        public IEnumerator AllianceLeave(Action<StateResponse> ok, Action<string> err)
        {
            return Send<StateResponse>("POST", "/alliance/leave", new { }, true, ok, err);
        }

        // ── Events / F2P ──────────────────────────────────────────────────────
        public IEnumerator DailyLogin(Action<RewardResponse> ok, Action<string> err)
        {
            return Send<RewardResponse>("POST", "/dailylogin", new { }, true, ok, err);
        }

        public IEnumerator GetBasar(Action<List<BasarOffer>> ok, Action<string> err)
        {
            return Send<List<BasarOffer>>("GET", "/basar", null, true, ok, err);
        }

        public IEnumerator BuyBasar(int slotIndex, Action<string> ok, Action<string> err)
        {
            return Send<RewardResponse>("POST", "/basar/buy", new { slotIndex }, true,
                r => ok(r != null ? r.Message : "Gekauft."), err);
        }

        // ── Kern-Coroutine ────────────────────────────────────────────────────
        IEnumerator Send<T>(string method, string path, object body, bool auth, Action<T> onOk, Action<string> onErr)
        {
            UnityWebRequest req = new UnityWebRequest(BaseUrl + path, method);
            req.downloadHandler = new DownloadHandlerBuffer();
            if (body != null)
            {
                string json = JsonConvert.SerializeObject(body, JsonSettings);
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
                req.SetRequestHeader("Content-Type", "application/json");
            }
            if (auth && IsLoggedIn) req.SetRequestHeader("Authorization", "Bearer " + Token);

            yield return req.SendWebRequest();

            string text = req.downloadHandler != null ? req.downloadHandler.text : "";
            bool success = req.result == UnityWebRequest.Result.Success;
            req.Dispose();

            if (!success)
            {
                onErr(ExtractError(text) ?? "Verbindungsfehler.");
                yield break;
            }
            T value = default(T);
            if (!string.IsNullOrEmpty(text))
            {
                try { value = JsonConvert.DeserializeObject<T>(text); }
                catch (Exception e) { onErr("Antwort nicht lesbar: " + e.Message); yield break; }
            }
            onOk(value);
        }

        static string ExtractError(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            try
            {
                ErrorResponse e = JsonConvert.DeserializeObject<ErrorResponse>(text);
                return e != null && !string.IsNullOrEmpty(e.Error) ? e.Error : null;
            }
            catch { return null; }
        }
    }
}
