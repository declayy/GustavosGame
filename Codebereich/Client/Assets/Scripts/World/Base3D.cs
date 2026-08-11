using System.Collections.Generic;
using System.Threading.Tasks;
using Nakama;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GustavosGame.Client
{
    /// <summary>
    /// PHASE 0 / Track A — echtes 3D-Fundament (Platzhalter).
    /// Orthografische Iso-Kamera (30°/45°), 30×16-Zellraster, Gebäude als kachel-EXAKTE
    /// Quader (Footprint w×h Zellen). Farb-kodiert nach Stil-Guide.
    /// Testszene: neue leere Szene -> leeres GameObject -> dieses Script -> Play.
    /// Später: echte CC0-3D-Modelle statt Quader; alles Übrige bleibt gleich.
    /// </summary>
    public class Base3D : MonoBehaviour
    {
        [Header("Grid")]
        public int GridW = 70;
        public int GridD = 26;

        [Header("Kamera / Zoom")]
        public float StartSize = 22f;
        public float MinSize = 5f;
        public float MaxSize = 60f;
        public float ZoomSpeed = 12f;

        Camera _cam;
        Light _sun;
        float _sunBaseIntensity = 0.55f;
        float _flash;                 // Blitz-Bildschirm-Aufhellung (0..1), klingt ab
        ParticleSystem _rain;
        Vector3 _lastMouse, _downMouse;
        bool _drag, _moved;

        // Kamera-Pivot-Modell (für Pan + Drehen)
        Vector3 _pivot;
        float _yaw = -45f;
        const float CamPitch = 30f, CamDist = 90f, RotSpeed = 4f;

        // Interaktion
        BuildingTag _selected;
        GameObject _marker;
        string _status = "Tippe ein Gebäude an – oder eine leere Kachel zum Bauen.";
        bool _buildMenu;
        int _bi, _bj;

        // Nakama-Anbindung
        IClient _client;
        ISession _session;
        ISocket _socket;
        IChannel _worldChannel, _allianceChannel;
        readonly List<string> _chatWorld = new List<string>();
        readonly List<string> _chatAlliance = new List<string>();
        readonly object _chatLock = new object();
        public string[] ChatLines(bool alliance) { lock (_chatLock) { return (alliance ? _chatAlliance : _chatWorld).ToArray(); } }
        public bool ChatConnected => _socket != null && _socket.IsConnected;
        public bool AllianceChatReady => _allianceChannel != null;
        bool _online;
        bool _refreshing;       // läuft gerade ein Auto-Refresh (Bau fertig)?
        bool _hadExp;           // war letzte Aktualisierung eine Expedition aktiv? (für Rückkehr-Bericht)
        JObject _serverState;   // letzter Server-Snapshot (für HUD-Rohstoffe/Limit/Macht)
        HashSet<string> _unlocked;   // bereits freigeschaltete Typen (für Tutorial-Ankündigung)

        // Basis-Grenzen (aus echten Gebäuden) für Innenhof, Mauerring & Bau-Grid
        int _baseX0, _baseX1, _baseZ0, _baseZ1;
        Transform _gridRoot;
        Transform _envRoot;   // Wurzel für Boden/Mauer/Trümmer/Grid – bei Umbau komplett neu

        // Basis-Layout: Typ, Zelle (i,j) = Ecke, Footprint (w,h). Ressourcen 2×2, HQ 4×4.
        struct Lot { public string Type; public int I, J, W, H; }
        static Lot L(string t, int i, int j, int w, int h) => new Lot { Type = t, I = i, J = j, W = w, H = h };
        // Nur Offline-Fallback – online kommt die echte Basis vom Server (Onboarding-Start).
        static readonly Lot[] Layout =
        {
            L("Headquarters", 17, 11, 4, 4),
            L("Farm",         12, 12, 2, 2),
            L("Sawmill",      12, 15, 2, 2),
        };

        static readonly Dictionary<string, string> Col = new Dictionary<string, string>
        {
            {"Headquarters","c9a45a"}, {"ResearchLab","5a5a9a"}, {"Barracks","55613a"},
            {"ShootingRange","6a5a3a"}, {"VehicleDepot","4a5560"},
            {"Hospital","dcdcd2"}, {"Warehouse","4a6f8f"}, {"Embassy","3a8f8a"},
            {"Wall","8a8a80"}, {"Farm","6f9a4a"}, {"Sawmill","8a6a44"},
            {"SteelMill","9aa4ad"}, {"Refinery","7a6a4a"}, {"House","8a7458"},
        };

        static float Height(string t)
        {
            if (t == "Headquarters") return 2.8f;
            if (t == "Wall") return 0.9f;
            if (t == "Farm" || t == "Sawmill" || t == "SteelMill" || t == "Refinery") return 1.2f;
            return 1.9f;
        }

        void Start()
        {
            // Modernes UI garantiert aktiv – hängt sich selbst an (kein Editor-Schritt nötig).
            if (GetComponent<ModernUI>() == null) gameObject.AddComponent<ModernUI>();

            // Kamera
            _cam = Camera.main;
            if (_cam == null) _cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            _cam.orthographic = true;
            _cam.clearFlags = CameraClearFlags.SolidColor;
            _cam.backgroundColor = Hex("1a1f26");   // düsterer Sturm-Abendhimmel

            // Kamera auf die TATSÄCHLICHE Basis fokussieren (nicht aufs leere Grid-Zentrum).
            float minI = 9999f, maxI = -9999f, minJ = 9999f, maxJ = -9999f;
            foreach (var lot in Layout)
            {
                minI = Mathf.Min(minI, lot.I); maxI = Mathf.Max(maxI, lot.I + lot.W);
                minJ = Mathf.Min(minJ, lot.J); maxJ = Mathf.Max(maxJ, lot.J + lot.H);
            }
            _pivot = new Vector3((minI + maxI) / 2f, 0f, (minJ + maxJ) / 2f);
            _cam.orthographicSize = Mathf.Clamp(Mathf.Max(maxI - minI, maxJ - minJ) * 0.85f, MinSize, MaxSize);
            UpdateCamera();

            // Sonne (bestehendes Directional Light konfigurieren oder erzeugen) + weiche Schatten
            var sun = Object.FindAnyObjectByType<Light>();
            if (sun == null || sun.type != LightType.Directional)
                sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = Hex("8496ad");   // kaltes Sturmlicht (Mondlicht durch Wolken), etwas heller
            sun.intensity = 0.95f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(58f, -30f, 0f);
            _sun = sun;
            _sunBaseIntensity = sun.intensity;

            // Kühles Füll-Licht – hebt die Gebäude aus dem Schwarz.
            var fill = new GameObject("FillLight").AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = Hex("5a6e88");
            fill.intensity = 0.5f;
            fill.shadows = LightShadows.None;
            fill.transform.rotation = Quaternion.Euler(24f, 150f, 0f);

            // Atmosphäre: kühles Umgebungslicht + Abendnebel (düster, aber gut lesbar).
            RenderSettings.ambientLight = new Color(0.46f, 0.49f, 0.55f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = Hex("3c4450");   // kalter Sturm-Nebel
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 90f;
            RenderSettings.fogEndDistance = 340f;

            QualitySettings.shadowDistance = 170f;
            try { SetupSky(); } catch (System.Exception e) { Debug.LogWarning("Sky: " + e.Message); }
            try { SetupPostProcessing(); } catch (System.Exception e) { Debug.LogWarning("PostFX: " + e.Message); }
            try { SetupRain(); } catch (System.Exception e) { Debug.LogWarning("Rain: " + e.Message); }
            StartCoroutine(LightningLoop());

            _baseRoot = new GameObject("Base").transform;   // Wurzel für alles Basis-bezogene (Env + Gebäude)

            // Umgebung (Boden/Mauer/Grid) wird NACH dem Laden aus den echten Gebäuden gebaut,
            // damit der Mauerring immer exakt um die tatsächliche Basis passt.
            ConnectAndLoad();   // verbindet mit Nakama & lädt echte Basis (Fallback: lokal)
        }

        // Prozeduraler Himmel (Built-in RP): echter Horizont-Verlauf + Sonne statt Volltonfarbe.
        void SetupSky()
        {
            var sh = Shader.Find("Skybox/Procedural");
            if (sh == null) return;
            var sky = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
            sky.SetFloat("_SunSize", 0.05f);                // Sonne kaum sichtbar hinter Wolken
            sky.SetFloat("_AtmosphereThickness", 2.1f);     // dicker Sturm-Dunst
            sky.SetColor("_SkyTint", Hex("444d5b"));        // kalt-graublauer Sturmhimmel
            sky.SetColor("_GroundColor", Hex("2a2f36"));    // totes Erdreich
            sky.SetFloat("_Exposure", 0.68f);               // düsterer Abend, aber lesbar
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            RenderSettings.sun = _sun;
            DynamicGI.UpdateEnvironment();
            _cam.clearFlags = CameraClearFlags.Skybox;
        }

        // Cineastisches URP-Post-Processing: Bloom (leuchtende Emission!), Color-Grading, Vignette, SMAA.
        void SetupPostProcessing()
        {
            var camData = _cam.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null) camData = _cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            camData.antialiasingQuality = AntialiasingQuality.High;

            var vgo = new GameObject("PostFX");
            var vol = vgo.AddComponent<Volume>();
            vol.isGlobal = true; vol.priority = 10f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            vol.sharedProfile = profile;

            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.value = 1.25f; bloom.intensity.overrideState = true;
            bloom.threshold.value = 0.82f; bloom.threshold.overrideState = true;   // erleuchtete Fenster glühen im Dunkel
            bloom.scatter.value = 0.78f; bloom.scatter.overrideState = true;
            bloom.tint.value = new Color(0.82f, 0.9f, 1f); bloom.tint.overrideState = true;   // kaltes Glühen

            var ca = profile.Add<ColorAdjustments>(true);
            ca.postExposure.value = 0.08f; ca.postExposure.overrideState = true;   // düster, aber nicht zu dunkel
            ca.contrast.value = 16f; ca.contrast.overrideState = true;
            ca.saturation.value = -14f; ca.saturation.overrideState = true;   // entsättigt = ausgebleichtes Wasteland
            ca.colorFilter.value = new Color(0.80f, 0.86f, 0.98f); ca.colorFilter.overrideState = true;   // kalter blaugrauer Sturm-Tint

            var vig = profile.Add<Vignette>(true);
            vig.intensity.value = 0.38f; vig.intensity.overrideState = true;
            vig.smoothness.value = 0.55f; vig.smoothness.overrideState = true;
            vig.color.value = new Color(0.02f, 0.03f, 0.05f); vig.color.overrideState = true;

            var tone = profile.Add<Tonemapping>(true);
            tone.mode.value = TonemappingMode.Neutral; tone.mode.overrideState = true;
        }

        // ── Regen: an die Kamera geheftetes Partikelsystem (fällt schräg, kurze Streifen) ──
        void SetupRain()
        {
            var go = new GameObject("Rain");
            go.transform.SetParent(_cam.transform, false);
            go.transform.localPosition = new Vector3(0f, 26f, 34f);   // vor/über der Kamera
            go.transform.localRotation = Quaternion.Euler(8f, 0f, 0f);

            _rain = go.AddComponent<ParticleSystem>();
            var main = _rain.main;
            main.startLifetime = 1.1f;
            main.startSpeed = 46f;
            main.startSize = 0.05f;
            main.startColor = new Color(0.72f, 0.80f, 0.90f, 0.28f);   // dezenter (weniger deckend)
            main.maxParticles = 1100;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 1.1f;

            var emission = _rain.emission; emission.rateOverTime = 420f;   // deutlich weniger Regen (verdeckt nicht mehr alles)
            var shape = _rain.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(120f, 1f, 90f);
            // Regen fällt nach unten und leicht schräg (Sturm)
            var vel = _rain.velocityOverLifetime;
            vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-4f);
            vel.y = new ParticleSystem.MinMaxCurve(-42f);
            // Regentropfen als vertikale Streifen strecken
            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.renderMode = ParticleSystemRenderMode.Stretch;
            rend.velocityScale = 0.10f;
            rend.lengthScale = 2.4f;
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
            if (sh != null)
            {
                var mat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
                mat.color = new Color(0.78f, 0.86f, 0.96f, 0.5f);
                rend.material = mat;
            }
            _rain.Play();
        }

        // ── Blitz: alle paar Sekunden kurzes Aufleuchten (Licht-Puls + Bildschirm-Flash) ──
        System.Collections.IEnumerator LightningLoop()
        {
            var wait = new WaitForSeconds(0.02f);
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(4.5f, 9.5f));
                // Doppelblitz-Charakteristik: kurzer Flacker, dann heller Hauptblitz
                int bolts = Random.value < 0.4f ? 2 : 1;
                for (int b = 0; b < bolts; b++)
                {
                    float peak = Random.Range(0.5f, 1f);
                    // Aufblitzen
                    for (float t = 0f; t < 1f; t += 0.34f)
                    {
                        _flash = peak * t;
                        if (_sun != null) _sun.intensity = _sunBaseIntensity + peak * 2.6f * t;
                        yield return wait;
                    }
                    // Abklingen
                    for (float t = 1f; t > 0f; t -= 0.12f)
                    {
                        _flash = peak * t;
                        if (_sun != null) _sun.intensity = _sunBaseIntensity + peak * 2.6f * t;
                        yield return wait;
                    }
                    _flash = 0f;
                    if (_sun != null) _sun.intensity = _sunBaseIntensity;
                    if (b == 0 && bolts > 1) yield return new WaitForSeconds(0.09f);
                }
            }
        }

        // ── Nakama: verbinden, authentifizieren, Zustand laden (mit Wiederholung) ──
        async void ConnectAndLoad()
        {
            if (_client == null) _client = new Nakama.Client("http", "127.0.0.1", 7350, "defaultkey");
            string deviceId = PlayerPrefs.GetString("apoc_device_id", "");
            if (string.IsNullOrEmpty(deviceId))
            {
                deviceId = System.Guid.NewGuid().ToString();
                PlayerPrefs.SetString("apoc_device_id", deviceId);
            }
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    _status = "Verbinde mit Server … (Versuch " + attempt + "/3)";
                    _session = await _client.AuthenticateDeviceAsync(deviceId);
                    var rpc = await _client.RpcAsync(_session, "get_state", "");
                    _online = true;
                    ApplyState(rpc.Payload, -1);
                    _status = "Verbunden (Nakama). Tippe ein Gebäude an.";
                    ConnectChat();
                    return;
                }
                catch (System.Exception e)
                {
                    _online = false;
                    Debug.LogWarning("Nakama-Verbindung fehlgeschlagen (Versuch " + attempt + "): " + e.Message);
                    _status = "Verbindung fehlgeschlagen (Versuch " + attempt + "/3) …";
                    await Task.Delay(1200);
                }
            }
            // Nach 3 Fehlversuchen: klarer Offline-Testmodus (Bauten OHNE Timer!).
            _status = "OFFLINE – Server nicht erreichbar. Oben 'Neu verbinden'. (Testmodus: Bauten ohne Timer)";
            ClearBuildings();
            foreach (var lot in Layout) BuildBuilding(lot, 1);
            RebuildEnvironment();
        }

        // ── Chat (Nakama Realtime-Channels): Welt-Raum + Allianz-Gruppenkanal ──
        async void ConnectChat()
        {
            try
            {
                if (_socket == null)
                {
                    _socket = _client.NewSocket();
                    _socket.ReceivedChannelMessage += OnChatMessage;
                    await _socket.ConnectAsync(_session);
                }
                _worldChannel = await _socket.JoinChatAsync("welt", ChannelType.Room, true, false);
                JoinAllianceChat();
            }
            catch (System.Exception e) { Debug.LogWarning("Chat-Verbindung: " + e.Message); }
        }

        public async void JoinAllianceChat()
        {
            try
            {
                if (_socket == null || !_socket.IsConnected) return;
                string gid = _allianceInfo != null && _allianceInfo["group"] != null && _allianceInfo["group"]["id"] != null ? (string)_allianceInfo["group"]["id"] : null;
                if (string.IsNullOrEmpty(gid)) return;
                _allianceChannel = await _socket.JoinChatAsync(gid, ChannelType.Group, true, false);
            }
            catch (System.Exception e) { Debug.LogWarning("Allianz-Chat: " + e.Message); }
        }

        void OnChatMessage(IApiChannelMessage m)
        {
            try
            {
                string text;
                try { var jo = JObject.Parse(m.Content); text = jo["text"] != null ? (string)jo["text"] : m.Content; }
                catch { text = m.Content; }
                string line = (m.Username ?? "?") + "|~|" + text;   // Username|~|Text -> Client rendert Avatar+Name+Text
                bool alliance = _allianceChannel != null && m.ChannelId == _allianceChannel.Id;
                lock (_chatLock)
                {
                    var list = alliance ? _chatAlliance : _chatWorld;
                    list.Add(line);
                    if (list.Count > 80) list.RemoveAt(0);
                }
            }
            catch (System.Exception e) { Debug.LogWarning("Chat-Empfang: " + e.Message); }
        }

        public async void SendChat(string text, bool alliance)
        {
            try
            {
                if (_socket == null || !_socket.IsConnected) { _status = "Chat nicht verbunden."; return; }
                var ch = alliance ? _allianceChannel : _worldChannel;
                if (ch == null) { _status = alliance ? "Kein Allianz-Chat (erst beitreten)." : "Welt-Chat nicht bereit."; return; }
                string clean = (text ?? "").Replace("\\", "").Replace("\"", "'").Replace("\n", " ").Trim();
                if (clean.Length == 0) return;
                if (clean.Length > 200) clean = clean.Substring(0, 200);
                await _socket.WriteChatMessageAsync(ch.Id, "{\"text\":\"" + clean + "\"}");
            }
            catch (System.Exception e) { _status = "Chat senden: " + e.Message; }
        }

        void ClearBuildings()
        {
            _billboards.Clear();
            foreach (var t in FindObjectsByType<BuildingTag>(FindObjectsInactive.Include))
            {
                if (t.Visual != null) Destroy(t.Visual);
                Destroy(t.gameObject);
            }
            _tags.Clear();
            _selected = null;
            if (_marker != null) _marker.SetActive(false);
        }

        // Baut die Basis aus dem Server-Snapshot; optional ein Gebäude (ServerId) wieder auswählen.
        void ApplyState(string json, int reselectId)
        {
            var state = JObject.Parse(json);
            if (state["error"] != null) { _status = (string)state["error"]; return; }
            _serverState = state;
            AnnounceUnlocks(state);
            bool nowExp = state["expedition"] != null && state["expedition"].Type != JTokenType.Null;
            if (_hadExp && !nowExp && state["lastBattle"] != null && state["lastBattle"].Type != JTokenType.Null)
            {
                var b = state["lastBattle"];
                bool win = (bool)b["win"];
                int vg = b["vipGained"] != null && b["vipGained"].Type != JTokenType.Null ? (int)b["vipGained"] : 0;
                int sg = b["speedupGained"] != null && b["speedupGained"].Type != JTokenType.Null ? (int)b["speedupGained"] : 0;
                _status = (win ? "Sieg" : "Niederlage") + " gegen Zombie L" + (int)b["level"]
                        + " — " + (int)b["dead"] + " tot, " + (int)b["woundedTotal"] + " verwundet"
                        + (win ? ", Beute + Tokens, +" + vg + " VIP, +" + sg + " min Speedup." : ".");
            }
            _hadExp = nowExp;
            ClearBuildings();
            foreach (var b in state["buildings"])
            {
                var lot = new Lot
                {
                    Type = (string)b["type"],
                    I = (int)b["i"], J = (int)b["j"],
                    W = (int)b["w"], H = (int)b["h"]
                };
                var tag = BuildBuilding(lot, (int)b["level"]);
                tag.ServerId = (int)b["id"];
                tag.MaxLevel = (int)b["maxLevel"];
                tag.FinishUnix = (long)b["finishUnix"];
                tag.BuildSeconds = (int)b["nextSeconds"];
            }
            RebuildEnvironment();
            if (reselectId >= 0)
                foreach (var t in _tags)
                    if (t != null && t.ServerId == reselectId) { Select(t); break; }
        }

        void FocusOnBuildings()
        {
            // Die ganze Festung rahmen (Innenhof + Mauerring), nicht nur die Gebäude.
            var pivot = new Vector3((_baseX0 + _baseX1) / 2f, 0f, (_baseZ0 + _baseZ1) / 2f);
            float span = Mathf.Max(_baseX1 - _baseX0, _baseZ1 - _baseZ0);
            float size = Mathf.Clamp(span * 0.46f, MinSize, MaxSize);
            if (_worldMode) { _savedPivot = pivot; _savedSize = size; return; }   // Weltkamera nicht anfassen
            _pivot = pivot; _cam.orthographicSize = size; UpdateCamera();
        }

        async void UpgradeOnline(int serverId)
        {
            try
            {
                var rpc = await _client.RpcAsync(_session, "upgrade", "{\"buildingId\":" + serverId + "}");
                ApplyState(rpc.Payload, serverId);
                if (_selected != null) StartCoroutine(LevelUpFx(FxPos(_selected)));   // Effekt beim Ausbau
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void UpgradeWallOnline()
        {
            try { var rpc = await _client.RpcAsync(_session, "upgrade_wall", "{}"); var jo = JObject.Parse(rpc.Payload); if (jo["error"] != null) _status = (string)jo["error"]; ApplyState(rpc.Payload, -1); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        static int SkipCost(long remaining) => remaining <= 300 ? 0 : (int)System.Math.Ceiling(remaining / 60.0);

        // VIP-Free-Skip + gesammelte Speedup-Minuten berücksichtigen.
        string SkipLabel(long remaining)
        {
            int freeSkip = (_serverState != null && _serverState["freeSkipSeconds"] != null) ? (int)_serverState["freeSkipSeconds"] : 300;
            if (remaining <= freeSkip) return "<color=#8fd46a>gratis</color>";
            int needMin = (int)System.Math.Ceiling(remaining / 60.0);
            int sm = (_serverState != null && _serverState["speedupMinutes"] != null) ? (int)_serverState["speedupMinutes"] : 0;
            return sm >= needMin ? "<color=#7fd0ff>Speedup " + needMin + " min</color>" : "<color=#c8a0ff>◆ " + needMin + "</color>";
        }

        // LEWZ-UX: welche Speedups stehen für diese laufende Aufgabe bereit (Kategorie + General) + Token-Rest.
        string SpeedupHint(string kind, long remaining)
        {
            int freeSkip = (_serverState != null && _serverState["freeSkipSeconds"] != null) ? (int)_serverState["freeSkipSeconds"] : 300;
            if (remaining <= freeSkip) return "<color=#8fd46a>◆ Gratis fertigstellen (unter " + (freeSkip / 60) + " min)</color>";
            int needMin = (int)System.Math.Ceiling(remaining / 60.0);
            int cat = 0, gen = 0, tok = 0;
            if (_serverState != null)
            {
                var sp = _serverState["speedups"];
                if (sp != null) { string k = kind == "build" ? "build" : kind == "train" ? "train" : kind == "research" ? "research" : kind == "heal" ? "heal" : "general"; if (sp[k] != null) cat = (int)sp[k]; if (sp["general"] != null) gen = (int)sp["general"]; }
                if (_serverState["tokens"] != null) tok = (int)_serverState["tokens"];
            }
            string catLabel = kind == "build" ? "Bau" : kind == "train" ? "Ausbildung" : kind == "research" ? "Forschung" : kind == "heal" ? "Heilung" : "General";
            int avail = cat + gen;
            int tokNeed = System.Math.Max(0, needMin - avail);
            string tail = tokNeed > 0
                ? (tok >= tokNeed ? "   ·   Rest <color=#c8a0ff>" + tokNeed + " Token</color>" : "   ·   <color=#e0857a>fehlt " + (tokNeed - tok) + " Token</color>")
                : "   ·   <color=#8fd46a>reicht!</color>";
            return "Braucht " + needMin + " min  →  <color=#e0bc5a>" + catLabel + " " + cat + "</color> + <color=#7fd0ff>General " + gen + "</color>" + tail;
        }

        async void SpeedupOnline(string kind, int id)
        {
            try { var rpc = await _client.RpcAsync(_session, "speedup", "{\"kind\":\"" + kind + "\",\"id\":" + id + "}"); ApplyState(rpc.Payload, _selected != null ? _selected.ServerId : -1); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void HeroActionOnline(string rpc, string id)
        {
            try { var r = await _client.RpcAsync(_session, rpc, "{\"id\":\"" + id + "\"}"); var jo = JObject.Parse(r.Payload); if (jo["error"] != null) _status = (string)jo["error"]; ApplyState(r.Payload, _selected != null ? _selected.ServerId : -1); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void MoveOnline(int serverId, int i, int j)
        {
            try { var rpc = await _client.RpcAsync(_session, "move", "{\"buildingId\":" + serverId + ",\"i\":" + i + ",\"j\":" + j + "}"); ApplyState(rpc.Payload, serverId); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void ConstructOnline(string type, int i, int j)
        {
            try { var rpc = await _client.RpcAsync(_session, "construct", "{\"type\":\"" + type + "\",\"i\":" + i + ",\"j\":" + j + "}"); ApplyState(rpc.Payload, -1); _buildMenu = false; }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void TrainOnline(string type, int count, int tier = 0)
        {
            try
            {
                string tp = tier > 0 ? ",\"tier\":" + tier : "";
                var rpc = await _client.RpcAsync(_session, "train", "{\"type\":\"" + type + "\",\"count\":" + count + tp + "}");
                ApplyState(rpc.Payload, _selected != null ? _selected.ServerId : -1);
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        static readonly string[] ResKeys = { "food", "wood", "steel", "fuel" };

        async void GatherOnline(int resType, int tier)
        {
            try
            {
                _expTargetPos = _worldSel != null ? _worldSel.transform.position : Vector3.zero;
                var rpc = await _client.RpcAsync(_session, "gather_resource", "{\"resType\":\"" + ResKeys[resType] + "\",\"tier\":" + tier + ",\"fraction\":" + FracStr() + "}");
                var jo = JObject.Parse(rpc.Payload);
                if (jo["error"] != null) { _status = (string)jo["error"]; return; }
                ApplyState(rpc.Payload, _selected != null ? _selected.ServerId : -1);
                _status = "Truppen sammeln " + ResFieldName[resType] + " …";
                _worldSel = null;
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void AttackOnline(int level, string target = "zombie")
        {
            try
            {
                _expTargetPos = _worldSel != null ? _worldSel.transform.position : FindZombiePos(level);
                var rpc = await _client.RpcAsync(_session, "attack_zombie", "{\"level\":" + level + ",\"target\":\"" + target + "\",\"fraction\":" + FracStr() + ",\"classes\":" + ClassesPayload() + "}");
                var jo = JObject.Parse(rpc.Payload);
                if (jo["error"] != null) { _status = (string)jo["error"]; return; }
                ApplyState(rpc.Payload, _selected != null ? _selected.ServerId : -1);
                _status = target == "base" ? ("Armee raidet Überlebenden-Basis L" + level + " …") : ("Armee marschiert zu Zombie-Nest L" + level + " …");
                _combatMenu = false; _worldSel = null;
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void HealOnline()
        {
            try
            {
                var rpc = await _client.RpcAsync(_session, "heal", "");
                ApplyState(rpc.Payload, _selected != null ? _selected.ServerId : -1);
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void BuyOnline(string id)
        {
            try
            {
                var rpc = await _client.RpcAsync(_session, "bazaar_buy", "{\"id\":\"" + id + "\"}");
                ApplyState(rpc.Payload, _selected != null ? _selected.ServerId : -1);
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void ResearchOnline(string id)
        {
            try
            {
                var rpc = await _client.RpcAsync(_session, "research", "{\"id\":\"" + id + "\"}");
                ApplyState(rpc.Payload, _selected != null ? _selected.ServerId : -1);
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        static string Esc(string s) => (s ?? "").Replace("\\", "").Replace("\"", "");

        async void ClaimDailyOnline()
        {
            try
            {
                var rpc = await _client.RpcAsync(_session, "claim_daily", "");
                ApplyState(rpc.Payload, _selected != null ? _selected.ServerId : -1);
                _status = "Tagesbonus abgeholt!";
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void AllianceRefresh()
        {
            try
            {
                var i = await _client.RpcAsync(_session, "alliance_info", "");
                _allianceInfo = JObject.Parse(i.Payload);
                var l = await _client.RpcAsync(_session, "alliance_list", "");
                _allianceListData = JObject.Parse(l.Payload);
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }

        async void AllianceCreate()
        {
            try
            {
                var r = await _client.RpcAsync(_session, "alliance_create", "{\"name\":\"" + Esc(_allianceName) + "\"}");
                var jo = JObject.Parse(r.Payload);
                _status = jo["error"] != null ? (string)jo["error"] : "Allianz gegründet.";
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
            AllianceRefresh();
        }

        async void AllianceJoin(string gid)
        {
            try
            {
                var r = await _client.RpcAsync(_session, "alliance_join", "{\"groupId\":\"" + gid + "\"}");
                var jo = JObject.Parse(r.Payload);
                _status = jo["error"] != null ? (string)jo["error"] : "Allianz beigetreten.";
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
            AllianceRefresh();
        }

        async void AllianceLeave()
        {
            try
            {
                var r = await _client.RpcAsync(_session, "alliance_leave", "");
                var jo = JObject.Parse(r.Payload);
                _status = jo["error"] != null ? (string)jo["error"] : "Allianz verlassen.";
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
            AllianceRefresh();
        }

        static long UtcNow() => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        // Tutorial: neu freigeschaltete Gebäude ankündigen (beim ersten Laden nur Baseline setzen).
        void AnnounceUnlocks(JObject state)
        {
            if (state["buildable"] == null) return;
            var now = new HashSet<string>();
            foreach (var b in state["buildable"]) if ((bool)b["unlocked"]) now.Add((string)b["type"]);
            if (_unlocked != null)
                foreach (var b in state["buildable"])
                {
                    string t = (string)b["type"];
                    if (t != "Headquarters" && (bool)b["unlocked"] && !_unlocked.Contains(t))
                        _status = "Neu freigeschaltet: " + (string)b["name"] + " – " + (string)b["desc"];
                }
            _unlocked = now;
        }

        // Ein laufender Bau ist fällig? -> Zustand neu vom Server holen (Level steigt, Effekt spielt).
        bool AnyBuildDue()
        {
            long now = UtcNow();
            foreach (var t in _tags)
                if (t.FinishUnix > 0 && t.FinishUnix <= now) return true;
            if (_serverState != null && _serverState["training"] != null && _serverState["training"].Type != JTokenType.Null)
            {
                long f = (long)_serverState["training"]["finishUnix"];
                if (f > 0 && f <= now) return true;   // Ausbildung fertig -> nachladen
            }
            if (_serverState != null && _serverState["researching"] != null && _serverState["researching"].Type != JTokenType.Null)
            {
                long f = (long)_serverState["researching"]["finishUnix"];
                if (f > 0 && f <= now) return true;   // Forschung fertig -> nachladen
            }
            var exp = _serverState != null ? _serverState["expedition"] : null;
            if (exp != null && exp.Type != JTokenType.Null)
            {
                string ph = (string)exp["phase"];
                long due = ph == "outbound" ? (long)exp["arriveUnix"] : (long)exp["returnUnix"];
                if (due <= now) return true;   // Ankunft/Rückkehr -> nachladen
            }
            return false;
        }

        async void RefreshState()
        {
            if (_refreshing || !_online) return;
            _refreshing = true;
            long now = UtcNow();
            var done = new List<Vector3>();
            foreach (var t in _tags)
                if (t.FinishUnix > 0 && t.FinishUnix <= now) done.Add(FxPos(t));
            try
            {
                var rpc = await _client.RpcAsync(_session, "get_state", "");
                int keep = _selected != null ? _selected.ServerId : -1;
                ApplyState(rpc.Payload, keep);
                foreach (var p in done) StartCoroutine(LevelUpFx(p));   // Fertigstellungs-Effekt
            }
            catch (System.Exception e) { _status = "Refresh-Fehler: " + e.Message; }
            _refreshing = false;
        }

        int _lastBX0 = int.MinValue, _lastBX1, _lastBZ0, _lastBZ1;

        // Umgebung nur neu bauen, wenn sich die Basis-Grenzen ändern (spart Ruckler, Kamera bleibt).
        void RebuildEnvironment()
        {
            bool first = _envRoot == null;
            ComputeBaseBounds();
            if (!first && _baseX0 == _lastBX0 && _baseX1 == _lastBX1 && _baseZ0 == _lastBZ0 && _baseZ1 == _lastBZ1)
                return;
            _lastBX0 = _baseX0; _lastBX1 = _baseX1; _lastBZ0 = _baseZ0; _lastBZ1 = _baseZ1;

            if (_envRoot != null) Destroy(_envRoot.gameObject);
            _envRoot = new GameObject("Environment").transform;
            if (_baseRoot != null) _envRoot.SetParent(_baseRoot, false);
            BuildGround();
            BuildRoads();
            BuildPerimeter();
            BuildEnvironment();
            BuildProps();
            BuildGrid();
            if (!_worldMode) FocusOnBuildings();
        }

        // Basis-Rechteck = festes Server-Plot (viele Bau-Kacheln); Mauer knapp außerhalb.
        void ComputeBaseBounds()
        {
            if (_serverState != null && _serverState["plot"] != null)
            {
                var p = _serverState["plot"];
                int x0 = (int)p["x0"], y0 = (int)p["y0"], w = (int)p["w"], h = (int)p["h"];
                _baseX0 = x0 - 1; _baseX1 = x0 + w + 1;
                _baseZ0 = y0 - 1; _baseZ1 = y0 + h + 1;
                return;
            }
            // Fallback (offline): aus den platzierten Gebäuden + Rand.
            int minI = 9999, maxI = -9999, minJ = 9999, maxJ = -9999;
            foreach (var t in _tags)
            {
                minI = Mathf.Min(minI, t.I); maxI = Mathf.Max(maxI, t.I + t.W);
                minJ = Mathf.Min(minJ, t.J); maxJ = Mathf.Max(maxJ, t.J + t.H);
            }
            if (maxI < minI) { minI = 2; maxI = 36; minJ = 2; maxJ = 24; }
            const int margin = 4;
            _baseX0 = minI - margin; _baseX1 = maxI + margin;
            _baseZ0 = minJ - margin; _baseZ1 = maxJ + margin;
        }

        // Einfacher Quader-Helfer: Mittelpunkt (cx,cz), Grundfläche sx×sz, Höhe h ab baseY.
        GameObject Box(Transform parent, float cx, float cz, float sx, float sz, float h, Color c, float baseY = 0f)
        {
            var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(b.GetComponent<Collider>());
            b.transform.SetParent(parent, false);
            b.transform.localScale = new Vector3(sx, h, sz);
            b.transform.position = new Vector3(cx, baseY + h / 2f, cz);
            SetColor(b, c);
            return b;
        }

        // Marker: dieses Objekt ist die Außenmauer (Klick wählt die Mauer zum Ausbauen).
        class WallHandle : MonoBehaviour { }
        void AddWallCollider(GameObject go) { if (go != null && go.GetComponent<Collider>() == null) go.AddComponent<BoxCollider>(); }
        int WallLevel() { return _serverState != null && _serverState["wallLevel"] != null ? (int)_serverState["wallLevel"] : 1; }
        bool _wallSelected;   // Außenmauer ausgewählt (kein Gebäude – eigenes Panel)
        // Liegt der Bodenpunkt nahe am Perimeter-Ring (Außenmauer)? Toleranz M deckt auch Klicks knapp außerhalb ab.
        bool NearPerimeter(float x, float z)
        {
            const float M = 3.2f;
            float x0 = _baseX0, x1 = _baseX1, z0 = _baseZ0, z1 = _baseZ1;
            bool inZ = z >= z0 - M && z <= z1 + M, inX = x >= x0 - M && x <= x1 + M;
            bool nearVert = inZ && (Mathf.Abs(x - x0) <= M || Mathf.Abs(x - x1) <= M);
            bool nearHorz = inX && (Mathf.Abs(z - z0) <= M || Mathf.Abs(z - z1) <= M);
            return nearVert || nearHorz;
        }

        static void EnsureTextures()
        {
            // Wasteland-Palette: totes Olivgras + staubige Erde (statt grellem Grün) – passt zum düster-apokalyptischen Ton.
            if (_grassTex == null) _grassTex = NoiseTex(64, Hex("5a5e3a"), Hex("6b6d44"), 3);
            if (_dirtTex == null) _dirtTex = NoiseTex(64, Hex("5f553b"), Hex("6e6142"), 7);
        }

        void BuildGround()
        {
            EnsureTextures();
            float cw = _baseX1 - _baseX0, cd = _baseZ1 - _baseZ0;
            float cx = (_baseX0 + _baseX1) / 2f, cz = (_baseZ0 + _baseZ1) / 2f;

            // Außenwelt: sehr große, dunkle Ebene, die im Nebel verschwindet – die Basis „sitzt" in einem
            // endlosen toten Ödland (verschmilzt via Fog mit dem Horizont, LEWZ-artiger Hintergrund).
            var outer = GameObject.CreatePrimitive(PrimitiveType.Cube);
            outer.name = "OuterWorld"; Destroy(outer.GetComponent<Collider>());
            outer.transform.SetParent(_envRoot, false);
            outer.transform.localScale = new Vector3(cw + 320f, 0.2f, cd + 320f);
            outer.transform.position = new Vector3(cx, -0.62f, cz);
            ApplyTex(outer, _dirtTex, (cw + 320f) / 10f, (cd + 320f) / 10f);
            SetColor(outer, Hex("2b2822"));   // dunkles totes Erdreich, geht in den Sturm-Nebel über

            // Ödland-Saum mit Erd-Textur.
            var waste = GameObject.CreatePrimitive(PrimitiveType.Cube);
            waste.name = "Wasteland"; Destroy(waste.GetComponent<Collider>());
            waste.transform.SetParent(_envRoot, false);
            waste.transform.localScale = new Vector3(cw + 26f, 0.3f, cd + 26f);
            waste.transform.position = new Vector3(cx, -0.45f, cz);
            ApplyTex(waste, _dirtTex, (cw + 26f) / 6f, (cd + 26f) / 6f);

            // Innenhof mit Gras-Textur – trägt den Collider fürs Bauen.
            var yard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            yard.name = "Courtyard";
            yard.transform.SetParent(_envRoot, false);
            yard.transform.localScale = new Vector3(cw, 0.4f, cd);
            yard.transform.position = new Vector3(cx, -0.2f, cz);
            ApplyTex(yard, _grassTex, cw / 5f, cd / 5f);
        }

        // Geschlossene Festungsmauer mit Zinnenkappe, vier Ecktürmen und einem Tor (Süd-Kante).
        void BuildPerimeter()
        {
            var root = new GameObject("Perimeter").transform;
            root.SetParent(_envRoot, false);
            root.gameObject.AddComponent<WallHandle>();   // Klick auf die Mauer wählt sie zum Ausbauen
            float x0 = _baseX0, x1 = _baseX1, z0 = _baseZ0, z1 = _baseZ1;
            float w = x1 - x0, d = z1 - z0, cx = (x0 + x1) / 2f, cz = (z0 + z1) / 2f;
            int wallLvl = WallLevel();
            float H = 1.7f + 0.09f * Mathf.Min(24, Mathf.Max(0, wallLvl - 1)), T = 0.55f + 0.012f * Mathf.Min(24, wallLvl - 1), gate = 5f;   // höhere Stufe = höhere/dickere Mauer
            Color wall = Hex("6b6f5c"), cap = Hex("4b4e3c"), twr = Hex("585c46");

            // Mauerläufe: Nord (voll), Süd (mit Tor-Lücke), West & Ost. Colliders für Klick-Auswahl.
            AddWallCollider(Box(root, cx, z1, w + T, T, H, wall));
            float seg = (w - gate) / 2f;
            AddWallCollider(Box(root, x0 + seg / 2f, z0, seg, T, H, wall));
            AddWallCollider(Box(root, x1 - seg / 2f, z0, seg, T, H, wall));
            AddWallCollider(Box(root, x0, cz, T, d, H, wall));
            AddWallCollider(Box(root, x1, cz, T, d, H, wall));

            // Zinnenkappe auf allen Mauerläufen.
            Box(root, cx, z1, w + T + 0.1f, T + 0.1f, 0.22f, cap, H);
            Box(root, x0 + seg / 2f, z0, seg, T + 0.1f, 0.22f, cap, H);
            Box(root, x1 - seg / 2f, z0, seg, T + 0.1f, 0.22f, cap, H);
            Box(root, x0, cz, T + 0.1f, d, 0.22f, cap, H);
            Box(root, x1, cz, T + 0.1f, d, 0.22f, cap, H);

            // Zinnen (Merlons) obenauf – jede zweite „Lücke" bleibt frei.
            float mtop = H + 0.22f;
            for (float x = x0 + 0.6f; x <= x1 - 0.6f; x += 1.5f) Box(root, x, z1, 0.55f, T + 0.14f, 0.34f, cap, mtop);
            for (float x = x0 + 0.6f; x <= cx - gate / 2f - 0.4f; x += 1.5f) Box(root, x, z0, 0.55f, T + 0.14f, 0.34f, cap, mtop);
            for (float x = cx + gate / 2f + 0.4f; x <= x1 - 0.6f; x += 1.5f) Box(root, x, z0, 0.55f, T + 0.14f, 0.34f, cap, mtop);
            for (float z = z0 + 0.6f; z <= z1 - 0.6f; z += 1.5f) { Box(root, x0, z, T + 0.14f, 0.55f, 0.34f, cap, mtop); Box(root, x1, z, T + 0.14f, 0.55f, 0.34f, cap, mtop); }

            // Innerer Wehrgang (Steg) entlang der Mauern.
            Color walk = Hex("50543f");
            Box(root, cx, z1 - 0.45f, w, 0.5f, 0.12f, walk, H - 0.15f);
            Box(root, cx, z0 + 0.45f, w, 0.5f, 0.12f, walk, H - 0.15f);
            Box(root, x0 + 0.45f, cz, 0.5f, d, 0.12f, walk, H - 0.15f);
            Box(root, x1 - 0.45f, cz, 0.5f, d, 0.12f, walk, H - 0.15f);

            // Ecktürme: Körper, Steinband, leuchtende Fenster, Kappe, Dach, Fahne.
            const float TH = 2.7f, TS = 1.6f;
            Color roofc = Hex("3a3d30"), flagc = Hex("c8502e"), pole = Hex("2a2c22"), win = Hex("ffcf7a"), band = Hex("4b4e3c");
            foreach (var c in new[] { new Vector2(x0, z0), new Vector2(x1, z0), new Vector2(x0, z1), new Vector2(x1, z1) })
            {
                Box(root, c.x, c.y, TS, TS, TH, twr);
                Box(root, c.x, c.y, TS + 0.06f, TS + 0.06f, 0.22f, band, TH * 0.35f);            // Steinband
                Glow(Box(root, c.x, c.y, TS + 0.04f, TS + 0.04f, 0.26f, win, TH * 0.62f), win, 1.5f);  // leuchtende Fenster
                Box(root, c.x, c.y, TS + 0.25f, TS + 0.25f, 0.3f, cap, TH - 0.1f);
                Box(root, c.x, c.y, TS * 0.82f, TS * 0.82f, 0.5f, roofc, TH + 0.2f);             // Dachaufbau
                Box(root, c.x, c.y, 0.09f, 0.09f, 1.4f, pole, TH + 0.7f);                        // Fahnenmast
                Glow(Box(root, c.x + 0.36f, c.y, 0.62f, 0.04f, 0.42f, flagc, TH + 1.55f), flagc, 1f);   // Fahne
            }

            // Torpfeiler + Sturz + herabhängendes Banner.
            Box(root, cx - gate / 2f, z0, 1f, 1f, TH * 0.85f, twr);
            Box(root, cx + gate / 2f, z0, 1f, 1f, TH * 0.85f, twr);
            Box(root, cx, z0, gate + 1.4f, T + 0.3f, 0.4f, cap, TH * 0.85f);
            Box(root, cx, z0 - 0.12f, gate * 0.62f, 0.05f, 0.85f, flagc, TH * 0.85f - 0.85f);   // Banner
        }

        // Innerer Ring-Weg entlang der Mauer + Tor-Zufahrt – gliedert den Innenhof.
        void BuildRoads()
        {
            Color road = Hex("6b6c52");
            float x0 = _baseX0 + 1.2f, x1 = _baseX1 - 1.2f, z0 = _baseZ0 + 1.2f, z1 = _baseZ1 - 1.2f;
            float mx = (x0 + x1) / 2f, mz = (z0 + z1) / 2f;
            RoadStrip(mx, z0, x1 - x0, 1.5f, road);   // Süd
            RoadStrip(mx, z1, x1 - x0, 1.5f, road);   // Nord
            RoadStrip(x0, mz, 1.5f, z1 - z0, road);   // West
            RoadStrip(x1, mz, 1.5f, z1 - z0, road);   // Ost
            // Tor-Zufahrt: vom Süd-Tor in den Ring.
            RoadStrip((_baseX0 + _baseX1) / 2f, (_baseZ0 + z0) / 2f, 2f, z0 - _baseZ0 + 1.5f, road);
        }

        void RoadStrip(float cx, float cz, float sx, float sz, Color c)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Cube);
            q.name = "Road"; Destroy(q.GetComponent<Collider>());
            q.transform.SetParent(_envRoot, false);
            q.transform.localScale = new Vector3(sx, 0.06f, sz);
            q.transform.position = new Vector3(cx, 0.01f, cz);   // knapp über dem Hof
            SetColor(q, c);
        }

        // Deko-Props am Tor-Platz: parkender Truck, Fässer, Kistenstapel – die Basis „lebt".
        void BuildProps()
        {
            var root = new GameObject("Props").transform;
            root.SetParent(_envRoot, false);
            float cx = (_baseX0 + _baseX1) / 2f, gz = _baseZ0 + 2.6f;
            MakeTruck(root, new Vector3(cx - 3.5f, 0f, gz + 1.3f), 18f);
            Color[] bcol = { Hex("8a4a3a"), Hex("4a6a8a"), Hex("6a7a4a") };
            for (int k = 0; k < 6; k++)
                MakeBarrel(root, new Vector3(cx + 2.6f + (k % 3) * 0.72f, 0f, gz + (k / 3) * 0.72f), bcol[k % 3]);
            MakeCrate(root, new Vector3(cx + 5f, 0f, gz + 2.2f));
        }

        void MakeTruck(Transform p, Vector3 pos, float rotY)
        {
            var t = new GameObject("Truck").transform;
            t.SetParent(p, false);
            t.SetPositionAndRotation(pos, Quaternion.Euler(0f, rotY, 0f));
            var bed = Kid(t, new Vector3(0f, 0.45f, -0.3f), new Vector3(1.1f, 0.7f, 2.2f), Hex("5a6247"), PrimitiveType.Cube);
            var cab = Kid(t, new Vector3(0f, 0.6f, 1.2f), new Vector3(1.1f, 0.9f, 0.9f), Hex("4a5240"), PrimitiveType.Cube);
            foreach (var wp in new[] { new Vector3(0.6f, 0.25f, 0.9f), new Vector3(-0.6f, 0.25f, 0.9f), new Vector3(0.6f, 0.25f, -0.9f), new Vector3(-0.6f, 0.25f, -0.9f) })
            {
                var wheel = Kid(t, wp, new Vector3(0.5f, 0.12f, 0.5f), Hex("222222"), PrimitiveType.Cylinder);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
        }

        GameObject Kid(Transform parent, Vector3 localPos, Vector3 scale, Color c, PrimitiveType prim)
        {
            var g = GameObject.CreatePrimitive(prim);
            Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(parent, false);
            g.transform.localPosition = localPos;
            g.transform.localScale = scale;
            SetColor(g, c);
            return g;
        }

        void MakeBarrel(Transform p, Vector3 pos, Color c)
        {
            var b = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(b.GetComponent<Collider>());
            b.transform.SetParent(p, false);
            b.transform.position = pos + Vector3.up * 0.35f;
            b.transform.localScale = new Vector3(0.5f, 0.35f, 0.5f);
            SetColor(b, c);
        }

        void MakeCrate(Transform p, Vector3 pos)
        {
            WoodBox(p, new Vector3(pos.x, 0f, pos.z), 0.75f);
            WoodBox(p, new Vector3(pos.x + 0.5f, 0f, pos.z + 0.3f), 0.6f);
            WoodBox(p, new Vector3(pos.x + 0.05f, 0.75f, pos.z + 0.05f), 0.62f);   // gestapelt
        }

        // Holzkiste mit dunklem Rahmen (Boden/Deckel/Ecken) – deutlich schöner als nackter Würfel.
        void WoodBox(Transform p, Vector3 pos, float s)
        {
            Color wood = Hex("8a6338"), frame = Hex("5a4326");
            Box(p, pos.x, pos.z, s, s, s, wood, pos.y);
            Box(p, pos.x, pos.z, s + 0.05f, s + 0.05f, 0.09f, frame, pos.y);                 // Bodenrahmen
            Box(p, pos.x, pos.z, s + 0.05f, s + 0.05f, 0.09f, frame, pos.y + s - 0.09f);      // Deckelrahmen
            Box(p, pos.x, pos.z, s + 0.05f, 0.09f, s, frame, pos.y);                          // Seitenband
            Box(p, pos.x, pos.z, 0.09f, s + 0.05f, s, frame, pos.y);                          // Seitenband quer
        }

        void MakeDebris(Transform parent, Vector3 pos, System.Random rng)
        {
            int t = rng.Next(3);
            if (t == 0) MakeBarrel(parent, pos, Hex(rng.Next(2) == 0 ? "7a4a3a" : "45677a"));
            else if (t == 1)
            {
                float s = 0.6f + (float)rng.NextDouble() * 0.8f;
                var b = Box(parent, pos.x, pos.z, s, s, s * 0.5f, Hex("8f8d84"));
                b.transform.rotation = Quaternion.Euler((float)rng.NextDouble() * 18f, (float)rng.NextDouble() * 360f, (float)rng.NextDouble() * 18f);
                Box(parent, pos.x + 0.2f, pos.z + 0.1f, s * 0.5f, s * 0.5f, s * 0.4f, Hex("7c766c"));
            }
            else WoodBox(parent, pos, 0.7f);
        }

        void BuildEnvironment()
        {
            // Trümmer im Ödland-Ring rund um die Festung (Innenhof/Mauer bleiben frei).
            var rng = new System.Random(7);
            var parent = new GameObject("Rubble").transform;
            parent.SetParent(_envRoot, false);
            float x0 = _baseX0, x1 = _baseX1, z0 = _baseZ0, z1 = _baseZ1;
            int placed = 0, tries = 0;
            while (placed < 14 && tries < 600)
            {
                tries++;
                float x = x0 - 9f + (float)rng.NextDouble() * (x1 - x0 + 18f);
                float z = z0 - 9f + (float)rng.NextDouble() * (z1 - z0 + 18f);
                if (x > x0 - 1.2f && x < x1 + 1.2f && z > z0 - 1.2f && z < z1 + 1.2f) continue;
                MakeDebris(parent, new Vector3(x, 0f, z), rng);
                placed++;
            }

            // Bäume rund um die Basis (Farbe & Leben).
            var trees = new GameObject("Trees").transform; trees.SetParent(_envRoot, false);
            var trng = new System.Random(21);
            int tp = 0, tt = 0;
            while (tp < 12 && tt < 400)
            {
                tt++;
                float x = x0 - 8f + (float)trng.NextDouble() * (x1 - x0 + 16f);
                float z = z0 - 8f + (float)trng.NextDouble() * (z1 - z0 + 16f);
                if (x > x0 - 1f && x < x1 + 1f && z > z0 - 1f && z < z1 + 1f) continue;
                MakeTree(trees, new Vector3(x, 0f, z), 0.8f + (float)trng.NextDouble() * 0.7f);
                tp++;
            }

            // Animierte Grashalme über den ganzen Hof + Saum.
            var grass = new GameObject("Grass").transform; grass.SetParent(_envRoot, false);
            MakeGrass(grass, x0 - 5f, x1 + 5f, z0 - 5f, z1 + 5f, 150, new System.Random(33));
        }

        void MakeTree(Transform parent, Vector3 pos, float scale)
        {
            // Tote, verkohlte Bäume – kahle Silhouetten passend zum apokalyptischen Sturm (kein Grün mehr).
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(trunk.GetComponent<Collider>());
            trunk.transform.SetParent(parent, false);
            trunk.transform.position = pos + Vector3.up * 0.9f * scale;
            trunk.transform.localScale = new Vector3(0.13f * scale, 0.95f * scale, 0.13f * scale);
            // leichte Neigung – kein Baum steht im Sturm mehr gerade
            trunk.transform.rotation = Quaternion.Euler((Mathf.Abs(pos.x * 7f) % 8f) - 4f, 0f, (Mathf.Abs(pos.z * 5f) % 8f) - 4f);
            Color bark = Hex("2f2820");
            SetColor(trunk, bark);
            Blob(parent, pos + Vector3.up * 0.1f * scale, 0.34f * scale, Hex("241f19"));   // Wurzelanlauf

            // Kahle Äste (dünne, geneigte Zylinder) statt Laub.
            int branches = 3 + (int)(Mathf.Abs(pos.x + pos.z) % 3f);
            for (int b = 0; b < branches; b++)
            {
                float ang = b * (Mathf.PI * 2f / branches) + (Mathf.Abs(pos.x) % 1f);
                float bh = (1.2f + b * 0.28f) * scale;
                var br = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(br.GetComponent<Collider>());
                br.transform.SetParent(parent, false);
                br.transform.position = pos + new Vector3(Mathf.Cos(ang) * 0.35f * scale, bh, Mathf.Sin(ang) * 0.35f * scale);
                br.transform.rotation = Quaternion.Euler(50f, ang * Mathf.Rad2Deg, 0f);
                br.transform.localScale = new Vector3(0.06f * scale, 0.45f * scale, 0.06f * scale);
                SetColor(br, bark);
            }
        }

        void Blob(Transform parent, Vector3 pos, float size, Color c)
        {
            var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(s.GetComponent<Collider>());
            s.transform.SetParent(parent, false);
            s.transform.position = pos;
            s.transform.localScale = new Vector3(size, size * 0.85f, size);
            SetColor(s, c);
        }

        // Bau-Grid nur über dem Innenhof; standardmäßig versteckt, nur im Baumodus sichtbar.
        void BuildGrid()
        {
            _gridRoot = new GameObject("Grid").transform;
            _gridRoot.SetParent(_envRoot, false);
            var lineCol = Hex("6a6b50");
            float x0 = _baseX0, x1 = _baseX1, z0 = _baseZ0, z1 = _baseZ1;
            float cx = (x0 + x1) / 2f, cz = (z0 + z1) / 2f, w = x1 - x0, d = z1 - z0;
            for (int i = (int)x0; i <= (int)x1; i++) MakeLine(new Vector3(i, 0.03f, cz), new Vector3(0.04f, 0.02f, d), lineCol);
            for (int j = (int)z0; j <= (int)z1; j++) MakeLine(new Vector3(cx, 0.03f, j), new Vector3(w, 0.02f, 0.04f), lineCol);
            _gridRoot.gameObject.SetActive(false);
        }

        void MakeLine(Vector3 pos, Vector3 scale, Color c)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Cube);
            q.name = "GridLine";
            Destroy(q.GetComponent<Collider>());
            if (_gridRoot != null) q.transform.SetParent(_gridRoot, false);
            q.transform.position = pos;
            q.transform.localScale = scale;
            SetColor(q, c);
        }

        // Zuordnung Gebäudetyp -> Kenney-Modell (Resources/Buildings/...). Null = prozedural.
        // Modell-Leiter je Gebäudetyp: Baustufe alle 5 Level -> anderes/größeres Modell (visuelles Upgrade).
        static readonly Dictionary<string, string[]> ModelLadder = new Dictionary<string, string[]>
        {
            {"Headquarters", new[]{"Buildings/Commercial/building-a","Buildings/Commercial/building-h","Buildings/Commercial/building-skyscraper-c"}},
            {"ResearchLab",  new[]{"Buildings/Commercial/building-e","Buildings/Commercial/building-k","Buildings/Commercial/building-skyscraper-a"}},
            {"Hospital",     new[]{"Buildings/Commercial/building-c","Buildings/Commercial/building-i","Buildings/Commercial/building-m"}},
            {"Embassy",      new[]{"Buildings/Commercial/building-g","Buildings/Commercial/building-l","Buildings/Commercial/building-skyscraper-b"}},
            {"Barracks",     new[]{"Buildings/Industrial/building-h","Buildings/Industrial/building-o","Buildings/Industrial/building-s"}},
            {"ShootingRange",new[]{"Buildings/Industrial/building-b","Buildings/Industrial/building-g","Buildings/Industrial/building-n"}},
            {"VehicleDepot", new[]{"Buildings/Industrial/building-d","Buildings/Industrial/building-r","Buildings/Industrial/building-t"}},
            {"Warehouse",    new[]{"Buildings/Industrial/building-a","Buildings/Industrial/building-k","Buildings/Industrial/building-r"}},
            {"Farm",         new[]{"Buildings/Industrial/building-c","Buildings/Industrial/building-i","Buildings/Industrial/building-p"}},
            {"Sawmill",      new[]{"Buildings/Industrial/building-e","Buildings/Industrial/building-l","Buildings/Industrial/building-q"}},
            {"SteelMill",    new[]{"Buildings/Industrial/building-j","Buildings/Industrial/building-n","Buildings/Industrial/building-t"}},
            {"Refinery",     new[]{"Buildings/Industrial/building-m","Buildings/Industrial/building-d","Buildings/Industrial/building-f"}},
        };

        BuildingTag BuildBuilding(Lot lot, int level = 1)
        {
            // Tag + Klick-Hitbox über dem Footprint.
            var hb = new GameObject("B_" + lot.Type);
            hb.transform.position = new Vector3(lot.I + lot.W / 2f, 1.4f, lot.J + lot.H / 2f);
            var tag = hb.AddComponent<BuildingTag>();
            tag.Type = lot.Type; tag.I = lot.I; tag.J = lot.J; tag.W = lot.W; tag.H = lot.H; tag.Level = level; tag.Rot = 0;
            if (_baseRoot != null) hb.transform.SetParent(_baseRoot, true);   // zum Ausblenden im Weltmodus
            // Mauer: reiner Logik-Tag (auswählbar/ausbaubar), kein Körper – die Perimeter-Mauer stellt sie dar.
            if (lot.Type == "Wall") { _tags.Add(tag); return tag; }
            var bc = hb.AddComponent<BoxCollider>();
            bc.size = new Vector3(lot.W * 0.95f, 3.2f, lot.H * 0.95f);
            tag.Visual = BuildVisual(lot, tag.Level, tag.Rot);
            if (tag.Visual != null) tag.Visual.transform.SetParent(hb.transform, true);
            // Level-Flagge in der stets gleichen Ecke (vorne-links im Iso-Blick).
            Color banner = Hex(Col.TryGetValue(lot.Type, out var bh) ? bh : "c9a45a");
            tag.FlagAnchor = MakeLevelFlag(hb.transform, new Vector3(lot.I + 0.5f, 0f, lot.J + 0.5f), banner, 1.7f);
            _tags.Add(tag);
            return tag;
        }

        // Kleine Flagge (Mast + Banner) als Level-Marker – der Anker ist die Banner-Mitte (dort steht das Level).
        Vector3 MakeLevelFlag(Transform parent, Vector3 corner, Color banner, float height)
        {
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(pole.GetComponent<Collider>());
            pole.transform.SetParent(parent, false);
            pole.transform.position = corner + Vector3.up * height / 2f;
            pole.transform.localScale = new Vector3(0.05f, height / 2f, 0.05f);
            SetColor(pole, Hex("23251d"));
            var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(b.GetComponent<Collider>());
            b.transform.SetParent(parent, false);
            Vector3 bc = corner + new Vector3(0.24f, height - 0.22f, 0f);
            b.transform.position = bc;
            b.transform.localScale = new Vector3(0.46f, 0.34f, 0.03f);
            Glow(b, banner, 1.2f);
            return bc;   // Banner-Mitte = Anker fürs Level-Chip
        }

        int Tier(int level) => (level - 1) / 3;   // neue Baustufe alle 3 Level (Cadence später tunebar)

        string ModelForTier(string type, int level)
        {
            if (!ModelLadder.TryGetValue(type, out var ladder)) return null;
            return ladder[Mathf.Clamp(Tier(level), 0, ladder.Length - 1)];
        }

        // 2D-Gemälde-Sprites (Resources/Buildings2D), aber FEST im Iso-Winkel verankert (kein Billboard-Dreheffekt).
        // Die soliden v2-Sprites (mit Sockel + Box-Schattierung) wirken so wie viereckige Gebäude statt Karten.
        public static bool Use2DBuildings = true;
        readonly List<Transform> _billboards = new List<Transform>();
        // Volles Kamera-Billboard: die Sprite-Karte steht SENKRECHT ZUR BLICKRICHTUNG (nicht welt-senkrecht),
        // damit das in Iso vorgezeichnete Gebäude 1:1 ohne Höhen-Stauchung erscheint (30°-Kamera-Foreshortening).
        static readonly Quaternion IsoFacing = ComputeIsoFacing();
        static Quaternion ComputeIsoFacing()
        {
            var rot = Quaternion.Euler(CamPitch, -45f, 0f);     // Standard-Kameraorientierung
            Vector3 f = rot * Vector3.forward, u = rot * Vector3.up;
            return Quaternion.LookRotation(-f, u);              // Karte zeigt zur Kamera, gekippt = kein Stauchen
        }

        GameObject BuildSpriteVisual(Lot lot, int level)
        {
            var root = new GameObject(lot.Type + "_2d");
            // Fast lot-füllende dunkle Asphaltplatte (0.99) – benachbarte Lots grenzen aneinander → wirkt wie ein
            // gepflasterter Basis-Distrikt statt isolierter grauer Pads. Der Sockel ist zusätzlich ins Sprite gebacken.
            Box(root.transform, lot.I + lot.W / 2f, lot.J + lot.H / 2f, lot.W * 0.99f, lot.H * 0.99f, 0.05f, Hex("34372f"));
            var go = new GameObject("sprite"); go.transform.SetParent(root.transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Sprites.Building(lot.Type, level);   // Optik ändert sich pro Level
            // Gebäude füllt die eigene Kachel (Faktor 1.0), ohne in Nachbarn überzulaufen.
            float scale = (lot.W * 1.0f) / 2f * GrowScale(level);
            go.transform.localScale = Vector3.one * scale;
            go.transform.position = new Vector3(lot.I + lot.W / 2f, 0.1f, lot.J + lot.H / 2f);
            // FEST im Standard-Iso-Winkel ausrichten (kein Per-Frame-Billboard) → wirkt wie ein solides Gebäude,
            // das im Boden steht, statt wie eine sich drehende Karte. Winkel = Standard-Kamerablick (yaw -45°).
            go.transform.rotation = IsoFacing;
            // Iso-Tiefensortierung: näher zur Kamera = weiter vorne zeichnen (sonst überlappt ein hinteres
            // Gebäude ein vorderes). Sortierung nach der Boden-Position entlang der Kamera-Blickrichtung.
            Vector3 camF = _cam != null ? _cam.transform.forward : (Quaternion.Euler(CamPitch, _yaw, 0f) * Vector3.forward);
            sr.sortingOrder = Mathf.RoundToInt(-Vector3.Dot(go.transform.position, camF) * 50f);
            return root;
        }

        void BillboardSprites()
        {
            if (_billboards.Count == 0 || _cam == null) return;
            for (int i = _billboards.Count - 1; i >= 0; i--)
            {
                var t = _billboards[i]; if (t == null) { _billboards.RemoveAt(i); continue; }
                Vector3 dir = t.position - _cam.transform.position; dir.y = 0f;
                if (dir.sqrMagnitude > 0.001f) t.rotation = Quaternion.LookRotation(dir);   // Standee zur Kamera drehen
            }
        }

        GameObject BuildVisual(Lot lot, int level, int rot)
        {
            if (lot.Type == "Wall") return null;   // Mauer = Außenmauer/Perimeter, kein platziertes Gebäude
            if (Use2DBuildings) return BuildSpriteVisual(lot, level);
            // Neutraler Root (Scale 1) – Modell + Deko hängen darunter, damit Props korrekt groß bleiben.
            var root = new GameObject(lot.Type + "_vis");
            // Fundament über die volle Kachelfläche – gibt kleinen Früh-Level-Gebäuden Halt.
            const float foundH = 0.2f;
            Box(root.transform, lot.I + lot.W / 2f, lot.J + lot.H / 2f, lot.W * 0.96f, lot.H * 0.96f, foundH, Hex("6a6144"));

            var path = ModelForTier(lot.Type, level);
            var model = path != null ? UnityEngine.Resources.Load<GameObject>(path) : null;
            var body = model != null ? PlaceModel(lot, model, rot, level, foundH) : BuildProcedural(lot, level, foundH);
            body.transform.SetParent(root.transform, true);   // Weltpose des Modells behalten
            if (!IsResourceType(lot.Type)) AddTierProps(root, lot, level);   // Deko-Aufwertung alle 3 Level
            return root;
        }

        static bool IsResourceType(string t) => t == "Farm" || t == "Sawmill" || t == "SteelMill" || t == "Refinery";

        // Gebäude wachsen mit dem Level, bleiben aber immer kachelfüllend (keine winzigen Früh-Level-Gebäude mehr).
        static float GrowScale(int level) => Mathf.Lerp(0.92f, 1.0f, Mathf.Clamp01((level - 1) / 29f));

        Vector3 FxPos(BuildingTag t) => new Vector3(t.I + t.W / 2f, 0f, t.J + t.H / 2f);

        // Deko wächst alle 3 Level (Tier 0..9). Ressourcengebäude bleiben schlicht.
        void AddTierProps(GameObject vis, Lot lot, int level)
        {
            int tier = Tier(level);
            var t = vis.transform;
            float x0 = lot.I + 0.35f, x1 = lot.I + lot.W - 0.35f;
            float z0 = lot.J + 0.35f, z1 = lot.J + lot.H - 0.35f;
            var corners = new[] { new Vector3(x0, 0f, z0), new Vector3(x1, 0f, z0), new Vector3(x0, 0f, z1), new Vector3(x1, 0f, z1) };
            Color sand = Hex("6b6047"), metal = Hex("3a3d34"), glow = Hex("ffe08a"), flag = Hex("c8502e");
            Color accent = Hex("36c9c0");   // moderner Teal-Akzent

            // Leuchtende Fundament-Plattform – Helligkeit wächst mit dem Level (zeigt Entwicklung).
            float lit = Mathf.Clamp01((level - 1) / 29f);
            Glow(Box(t, lot.I + lot.W / 2f, lot.J + lot.H / 2f, lot.W * 0.9f, lot.H * 0.9f, 0.06f, accent, 0.2f), accent, 0.5f + lit * 2.4f);

            if (tier < 1) return;   // Level 1–3: sonst schlicht

            // Tier 1+: Sandsack-Stapel an den Ecken (Anzahl & Höhe wachsen mit Tier).
            int stacks = Mathf.Min(tier, 4);
            for (int c = 0; c < stacks; c++)
                Prop(t, corners[c], new Vector3(0.5f, 0.3f + 0.05f * tier, 0.5f), sand);

            // Tier 2+: Eck-Antenne mit leuchtender Spitze.
            if (tier >= 2)
            {
                Prop(t, new Vector3(x1, 0f, z1), new Vector3(0.08f, 1f + 0.25f * tier, 0.08f), metal);
                Glow(Prop(t, new Vector3(x1, 1f + 0.25f * tier, z1), new Vector3(0.14f, 0.14f, 0.14f), accent), accent, 3f);
            }

            // Tier 3+: Flutlicht mit echt leuchtendem Kopf.
            if (tier >= 3)
            {
                Prop(t, new Vector3(x0, 0f, z1), new Vector3(0.1f, 1.4f, 0.1f), metal);
                Glow(Prop(t, new Vector3(x0, 1.4f, z1), new Vector3(0.3f, 0.24f, 0.3f), glow), glow, 3.2f);
            }

            // Tier 5+: zweites Flutlicht.
            if (tier >= 5)
            {
                Prop(t, new Vector3(x1, 0f, z0), new Vector3(0.1f, 1.6f, 0.1f), metal);
                Glow(Prop(t, new Vector3(x1, 1.6f, z0), new Vector3(0.3f, 0.24f, 0.3f), glow), glow, 3.2f);
            }

            // Tier 7+: Fahne am höchsten Mast.
            if (tier >= 7) Prop(t, new Vector3(x1 + 0.16f, 1f + 0.25f * tier, z1), new Vector3(0.5f, 0.32f, 0.03f), flag);
        }

        GameObject Prop(Transform parent, Vector3 basePos, Vector3 size, Color c)
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(p.GetComponent<Collider>());
            p.transform.SetParent(parent, true);
            p.transform.position = new Vector3(basePos.x, basePos.y + size.y / 2f, basePos.z);
            p.transform.localScale = size;
            SetColor(p, c);
            return p;
        }

        // Kurzer Ausbau-Effekt: expandierender Ring + Lichtblitz am Gebäude.
        System.Collections.IEnumerator LevelUpFx(Vector3 center)
        {
            var go = new GameObject("LevelUpFx");
            go.transform.position = center + Vector3.up * 1.6f;
            var light = go.AddComponent<Light>();
            light.color = Hex("ffe08a"); light.range = 10f; light.intensity = 7f;

            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(ring.GetComponent<Collider>());
            ring.transform.position = center + Vector3.up * 0.15f;
            Glow(ring, Hex("ffe08a"), 2.5f);

            const float dur = 0.7f;
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float k = t / dur;
                float s = 0.6f + k * 4.5f;
                ring.transform.localScale = new Vector3(s, 0.03f * (1f - k), s);   // wächst & wird flacher
                light.intensity = 7f * (1f - k);
                yield return null;
            }
            Destroy(ring); Destroy(go);
        }

        static Lot LotOf(BuildingTag t) => new Lot { Type = t.Type, I = t.I, J = t.J, W = t.W, H = t.H };

        // Level-Upgrade: erhöht Level; bei neuer Baustufe wird das Modell getauscht.
        void Upgrade(BuildingTag tag)
        {
            int oldTier = Tier(tag.Level);
            tag.Level++;
            bool stufe = Tier(tag.Level) != oldTier;
            if (tag.Type != "Wall")   // jedes Level neu bauen -> Größe wächst sichtbar
            {
                if (tag.Visual != null) Destroy(tag.Visual);
                tag.Visual = BuildVisual(LotOf(tag), tag.Level, tag.Rot);
                tag.Visual.transform.SetParent(tag.transform, true);
            }
            _status = Name(tag.Type) + " auf Level " + tag.Level + (stufe ? " – neue Baustufe!" : "");
            StartCoroutine(LevelUpFx(FxPos(tag)));   // Effekt beim Ausbau
        }

        // Gebäude um 90° drehen.
        void Rotate(BuildingTag tag)
        {
            if (tag.Type == "Wall") return;   // Außenmauer dreht nicht
            tag.Rot = (tag.Rot + 1) % 4;
            if (tag.Visual != null) Destroy(tag.Visual);
            tag.Visual = BuildVisual(LotOf(tag), tag.Level, tag.Rot);
            if (tag.Visual != null) tag.Visual.transform.SetParent(tag.transform, true);
            _status = Name(tag.Type) + " gedreht (" + (tag.Rot * 90) + "°).";
        }

        GameObject BuildWall(Lot lot)
        {
            bool alongZ = lot.H >= lot.W;                 // lange Achse
            int count = alongZ ? lot.H : lot.W;
            float len = count;
            float cx = lot.I + lot.W / 2f, cz = lot.J + lot.H / 2f;
            const float wallH = 0.95f, thick = 0.4f;
            var col = Hex("8a8a80"); var dark = Hex("6a6a60");
            var root = new GameObject("Wall").transform;

            // Durchgehende Betonmauer (mit Collider fürs spätere Antippen).
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(wall.GetComponent<Collider>());
            wall.transform.SetParent(root, false);
            wall.transform.position = new Vector3(cx, wallH / 2f, cz);
            wall.transform.localScale = alongZ ? new Vector3(thick, wallH, len) : new Vector3(len, wallH, thick);
            SetColor(wall, col);

            // Zinnen obendrauf (jede zweite Zelle).
            for (int n = 0; n < count; n += 2)
            {
                var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(c.GetComponent<Collider>());
                c.transform.SetParent(root, false);
                float px = lot.I + (alongZ ? 0.5f : n + 0.5f);
                float pz = lot.J + (alongZ ? n + 0.5f : 0.5f);
                c.transform.position = new Vector3(px, wallH + 0.12f, pz);
                c.transform.localScale = alongZ ? new Vector3(thick + 0.1f, 0.24f, 0.5f) : new Vector3(0.5f, 0.24f, thick + 0.1f);
                SetColor(c, dark);
            }
            return root.gameObject;
        }

        GameObject PlaceModel(Lot lot, GameObject model, int rot, int level, float baseY)
        {
            var inst = Instantiate(model);
            inst.name = lot.Type;
            inst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, rot * 90f, 0f));
            inst.transform.localScale = Vector3.one;

            // Auf Footprint normieren, dann mit dem Level wachsen lassen.
            Bounds b = ModelBounds(inst);
            float s = Mathf.Min(lot.W * 0.9f / Mathf.Max(0.001f, b.size.x),
                                lot.H * 0.9f / Mathf.Max(0.001f, b.size.z));
            inst.transform.localScale = Vector3.one * s * GrowScale(level);

            // Auf Zellmitte setzen, Boden aufs Fundament (baseY).
            b = ModelBounds(inst);
            float cx = lot.I + lot.W / 2f, cz = lot.J + lot.H / 2f;
            inst.transform.position = new Vector3(cx - b.center.x, baseY - b.min.y, cz - b.center.z);
            return inst;
        }

        static Bounds ModelBounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.one);
            var b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            return b;
        }

        // Detailliertes 3D-Box-Gebäude: viereckiger Körper, Fenster-Leuchtbänder pro Etage,
        // Eck-Pilaster, Eingang und ein typspezifischer Aufbau (jedes Gebäude ein eigener Look).
        // Höhe wächst mit dem Level (mehr Etagen); Grundfläche füllt immer die Kachel.
        GameObject BuildProcedural(Lot lot, int level, float baseY)
        {
            var (col, trim, hmul) = BuildingStyle(lot.Type);
            Color baseCol = col;
            Color roofCol = new Color(baseCol.r * 0.55f, baseCol.g * 0.55f, baseCol.b * 0.6f, 1f);
            int floors = Mathf.Clamp(2 + level / 4, 2, 11);
            float floorH = 0.34f;
            float h = floors * floorH * hmul;
            float w = lot.W * 0.9f, d = lot.H * 0.9f;

            var root = new GameObject(lot.Type);
            root.transform.position = new Vector3(lot.I + lot.W / 2f, baseY, lot.J + lot.H / 2f);

            // Sockelband (dunkel) + Hauptkörper + Dach mit Überstand.
            Part(root, PrimitiveType.Cube, new Vector3(0, 0.12f, 0), new Vector3(w + 0.06f, 0.24f, d + 0.06f), Hex("2c2f28"), false);
            Part(root, PrimitiveType.Cube, new Vector3(0, h / 2f + 0.2f, 0), new Vector3(w, h, d), baseCol, true);   // Hitbox
            Part(root, PrimitiveType.Cube, new Vector3(0, h + 0.2f + 0.07f, 0), new Vector3(w + 0.14f, 0.16f, d + 0.14f), roofCol, false);

            // Eck-Pilaster (Trim) – geben dem Körper Struktur.
            float px = w / 2f - 0.04f, pz = d / 2f - 0.04f;
            foreach (var s in new[] { new Vector2(px, pz), new Vector2(-px, pz), new Vector2(px, -pz), new Vector2(-px, -pz) })
                Part(root, PrimitiveType.Cube, new Vector3(s.x, h / 2f + 0.2f, s.y), new Vector3(0.12f, h, 0.12f), trim * 0.7f, false);

            // Fenster-Leuchtbänder pro Etage auf allen vier Seiten (warmes Glühen im Regen).
            Color warm = Hex("ffcf82");
            for (int f = 0; f < floors; f++)
            {
                float wy = 0.2f + 0.18f + f * floorH;
                if (wy > h + 0.1f) break;
                float inten = ((f + level) % 5 == 0) ? 0.6f : 2.2f;   // ein paar dunkle Etagen
                float bw = w * 0.78f, bd = d * 0.78f, t = 0.14f, pr = 0.03f;
                Glow(Part2(root, new Vector3(0, wy, d / 2f + pr), new Vector3(bw, t, 0.03f), warm), warm, inten);
                Glow(Part2(root, new Vector3(0, wy, -d / 2f - pr), new Vector3(bw, t, 0.03f), warm), warm, inten);
                Glow(Part2(root, new Vector3(w / 2f + pr, wy, 0), new Vector3(0.03f, t, bd), warm), warm, inten);
                Glow(Part2(root, new Vector3(-w / 2f - pr, wy, 0), new Vector3(0.03f, t, bd), warm), warm, inten);
            }

            // Eingang (dunkle Nische + Trim-Sturz) an der Vorderseite.
            Part(root, PrimitiveType.Cube, new Vector3(0, 0.45f, d / 2f + 0.02f), new Vector3(Mathf.Min(0.9f, w * 0.35f), 0.7f, 0.06f), Hex("15140f"), false);
            Part(root, PrimitiveType.Cube, new Vector3(0, 0.82f, d / 2f + 0.03f), new Vector3(Mathf.Min(1.0f, w * 0.4f), 0.1f, 0.08f), trim, false);

            // Typspezifischer Aufbau (jedes Gebäude ein eigener, thematischer Look).
            BuildTypeStructure(root, lot.Type, w, d, h + 0.2f, baseCol, trim, level);
            return root;
        }

        // Variante von Part ohne Collider, gibt das GameObject zurück (für Glow).
        GameObject Part2(GameObject parent, Vector3 localPos, Vector3 localScale, Color c)
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(p.GetComponent<Collider>());
            p.transform.SetParent(parent.transform, false);
            p.transform.localPosition = localPos; p.transform.localScale = localScale;
            SetColor(p, c);
            return p;
        }

        // Farbe, Trim-Akzent und Höhen-Multiplikator je Typ (Silhouetten-Vielfalt).
        (Color, Color, float) BuildingStyle(string type)
        {
            Color c = Hex(Col.TryGetValue(type, out var hex) ? hex : "888888");
            switch (type)
            {
                case "Headquarters": return (Hex("6b7288"), Hex("e8a24a"), 1.35f);
                case "ResearchLab": return (Hex("46688e"), Hex("5ac8eb"), 1.1f);
                case "Hospital": return (Hex("9ca0a6"), Hex("d24640"), 1.0f);
                case "Barracks": return (Hex("6c6448"), Hex("b49646"), 0.95f);
                case "ShootingRange": return (Hex("64604a"), Hex("dc5046"), 0.9f);
                case "VehicleDepot": return (Hex("505a6a"), Hex("78aad2"), 0.8f);
                case "Warehouse": return (Hex("7e623c"), Hex("c89650"), 0.75f);
                case "Farm": return (Hex("5e7842"), Hex("96be5a"), 0.85f);
                case "Sawmill": return (Hex("74563a"), Hex("b48250"), 0.9f);
                case "SteelMill": return (Hex("626874"), Hex("ff9646"), 1.05f);
                case "Refinery": return (Hex("74604a"), Hex("dca050"), 0.95f);
                case "Embassy": return (Hex("746484"), Hex("be96e6"), 1.1f);
                case "House": return (Hex("8a7458"), Hex("d8b070"), 0.7f);
                default: return (c, Hex("c9a45a"), 1.0f);
            }
        }

        void Part(GameObject parent, PrimitiveType prim, Vector3 localPos, Vector3 localScale, Color c, bool keepCollider)
        {
            var p = GameObject.CreatePrimitive(prim);
            if (!keepCollider) Destroy(p.GetComponent<Collider>());
            p.transform.SetParent(parent.transform, false);
            p.transform.localPosition = localPos;
            p.transform.localScale = localScale;
            SetColor(p, c);
        }

        // Prim ohne Collider, gibt GameObject zurück (für Glow / beliebige Primitive).
        GameObject PartG(GameObject parent, PrimitiveType prim, Vector3 pos, Vector3 scale, Color c)
        {
            var p = GameObject.CreatePrimitive(prim);
            Destroy(p.GetComponent<Collider>());
            p.transform.SetParent(parent.transform, false);
            p.transform.localPosition = pos; p.transform.localScale = scale;
            SetColor(p, c);
            return p;
        }

        // Typspezifischer Aufbau – gibt jedem Gebäude einen eigenen, thematischen Look.
        void BuildTypeStructure(GameObject root, string type, float w, float d, float top, Color baseCol, Color trim, int level)
        {
            Color metal = Hex("50545c"), dark = Hex("23231e"), glowW = Hex("ffe0a0");
            switch (type)
            {
                case "Headquarters":   // Kommandoturm-Setback + Mast + Fahne + Signalfeuer
                    PartG(root, PrimitiveType.Cube, new Vector3(0, top + 0.35f, 0), new Vector3(w * 0.5f, 0.7f, d * 0.5f), baseCol);
                    PartG(root, PrimitiveType.Cube, new Vector3(0, top + 0.78f, 0), new Vector3(w * 0.3f, 0.3f, d * 0.3f), baseCol * 0.85f);
                    PartG(root, PrimitiveType.Cylinder, new Vector3(w * 0.18f, top + 1.4f, 0), new Vector3(0.05f, 0.7f, 0.05f), metal);
                    PartG(root, PrimitiveType.Cube, new Vector3(w * 0.28f, top + 1.75f, 0), new Vector3(0.35f, 0.22f, 0.03f), trim);
                    Glow(PartG(root, PrimitiveType.Sphere, new Vector3(0, top + 1.1f, 0), new Vector3(0.18f, 0.18f, 0.18f), trim), trim, 4f);
                    break;
                case "ResearchLab":   // Kuppel + Satellitenschüssel + Sensor
                    Glow(PartG(root, PrimitiveType.Sphere, new Vector3(0, top + 0.2f, 0), new Vector3(w * 0.5f, w * 0.5f, w * 0.5f), Hex("cfd6dd")), trim, 0.6f);
                    PartG(root, PrimitiveType.Cylinder, new Vector3(w * 0.28f, top + 0.35f, d * 0.2f), new Vector3(0.4f, 0.04f, 0.4f), Hex("d0d4d8"));
                    PartG(root, PrimitiveType.Cylinder, new Vector3(-w * 0.28f, top + 0.25f, -d * 0.2f), new Vector3(0.05f, 0.35f, 0.05f), metal);
                    Glow(PartG(root, PrimitiveType.Sphere, new Vector3(-w * 0.28f, top + 0.6f, -d * 0.2f), new Vector3(0.12f, 0.12f, 0.12f), Hex("7ad0ff")), Hex("7ad0ff"), 3.5f);
                    break;
                case "Hospital":   // Rotes Kreuz + Helikopter-Ring
                    PartG(root, PrimitiveType.Cube, new Vector3(0, top + 0.12f, 0), new Vector3(0.7f, 0.14f, 0.24f), Hex("d24640"));
                    PartG(root, PrimitiveType.Cube, new Vector3(0, top + 0.12f, 0), new Vector3(0.24f, 0.14f, 0.7f), Hex("d24640"));
                    Glow(PartG(root, PrimitiveType.Cylinder, new Vector3(0, top + 0.04f, 0), new Vector3(w * 0.6f, 0.02f, d * 0.6f), Hex("cfd6dd")), Hex("cfd6dd"), 0.4f);
                    break;
                case "Barracks":   // Zinnen ringsum + Wachturm + Fahne
                    for (float x = -w / 2f + 0.15f; x <= w / 2f - 0.15f; x += 0.4f)
                    { PartG(root, PrimitiveType.Cube, new Vector3(x, top + 0.12f, d / 2f - 0.05f), new Vector3(0.2f, 0.24f, 0.12f), baseCol * 0.8f);
                      PartG(root, PrimitiveType.Cube, new Vector3(x, top + 0.12f, -d / 2f + 0.05f), new Vector3(0.2f, 0.24f, 0.12f), baseCol * 0.8f); }
                    PartG(root, PrimitiveType.Cube, new Vector3(w * 0.3f, top + 0.5f, d * 0.3f), new Vector3(0.5f, 1f, 0.5f), baseCol);
                    PartG(root, PrimitiveType.Cube, new Vector3(w * 0.3f + 0.3f, top + 0.95f, d * 0.3f), new Vector3(0.4f, 0.24f, 0.03f), trim);
                    break;
                case "ShootingRange":   // Große Zielscheibe auf dem Dach
                    PartG(root, PrimitiveType.Cylinder, new Vector3(0, top + 0.5f, 0), new Vector3(0.9f, 0.05f, 0.9f), Hex("d8d8dc")).transform.localRotation = Quaternion.Euler(90, 0, 0);
                    Glow(PartG(root, PrimitiveType.Cylinder, new Vector3(0, top + 0.5f, 0.03f), new Vector3(0.3f, 0.06f, 0.3f), trim), trim, 2f).transform.localRotation = Quaternion.Euler(90, 0, 0);
                    break;
                case "VehicleDepot":   // Garagentore vorne + Dachlüfter
                    for (int g = -1; g <= 1; g++)
                        PartG(root, PrimitiveType.Cube, new Vector3(g * w * 0.28f, 0.5f, d / 2f + 0.03f), new Vector3(w * 0.22f, 0.85f, 0.05f), Hex("34383e"));
                    PartG(root, PrimitiveType.Cylinder, new Vector3(0, top + 0.18f, 0), new Vector3(0.5f, 0.04f, 0.5f), metal);
                    break;
                case "Warehouse":   // Gestapelte Container auf dem Dach
                    Color[] cc = { Hex("b4783c"), Hex("6f9a56"), Hex("5a7aa0"), Hex("a85040") };
                    for (int i = 0; i < 4; i++)
                        PartG(root, PrimitiveType.Cube, new Vector3((i % 2 == 0 ? -1 : 1) * w * 0.22f, top + 0.18f + (i / 2) * 0.34f, (i < 2 ? -1 : 1) * d * 0.18f), new Vector3(w * 0.34f, 0.3f, d * 0.28f), cc[i]);
                    break;
                case "Farm":   // Silo + Windrad
                    PartG(root, PrimitiveType.Cylinder, new Vector3(-w * 0.32f, top * 0.5f + 0.3f, -d * 0.28f), new Vector3(0.5f, top * 0.5f + 0.3f, 0.5f), Hex("b0987a"));
                    PartG(root, PrimitiveType.Sphere, new Vector3(-w * 0.32f, top + 0.45f, -d * 0.28f), new Vector3(0.5f, 0.3f, 0.5f), Hex("b0987a"));
                    var hub = PartG(root, PrimitiveType.Cylinder, new Vector3(w * 0.3f, top + 0.4f, d * 0.3f), new Vector3(0.06f, 0.06f, 0.06f), metal);
                    for (int b = 0; b < 3; b++)
                    { var bl = PartG(root, PrimitiveType.Cube, new Vector3(w * 0.3f, top + 0.4f, d * 0.3f), new Vector3(0.05f, 0.5f, 0.05f), Hex("d8d8dc"));
                      bl.transform.RotateAround(hub.transform.position, Vector3.forward, b * 120f); }
                    break;
                case "Sawmill":   // Kreissägeblatt + Baumstämme
                    Glow(PartG(root, PrimitiveType.Cylinder, new Vector3(0, top + 0.5f, 0), new Vector3(0.85f, 0.04f, 0.85f), Hex("c8ccd0")), Hex("c8ccd0"), 0.3f).transform.localRotation = Quaternion.Euler(90, 0, 0);
                    for (int l = 0; l < 3; l++)
                        PartG(root, PrimitiveType.Cylinder, new Vector3(-w * 0.3f, 0.35f + l * 0.16f, d * 0.3f), new Vector3(0.14f, 0.4f, 0.14f), Hex("6a4a30")).transform.localRotation = Quaternion.Euler(0, 0, 90);
                    break;
                case "SteelMill":   // Zwei Schlote mit glühenden Öffnungen
                    foreach (var off in new[] { -0.28f, 0.12f })
                    { PartG(root, PrimitiveType.Cylinder, new Vector3(w * off, top + 0.6f, d * 0.2f), new Vector3(0.28f, 0.6f, 0.28f), Hex("64686e"));
                      Glow(PartG(root, PrimitiveType.Cylinder, new Vector3(w * off, top + 1.18f, d * 0.2f), new Vector3(0.24f, 0.05f, 0.24f), Hex("ff8a3c")), Hex("ff8a3c"), 3.5f); }
                    break;
                case "Refinery":   // Tanks + Rohr
                    PartG(root, PrimitiveType.Cylinder, new Vector3(-w * 0.28f, top + 0.35f, 0), new Vector3(0.6f, 0.35f, 0.6f), Hex("9a8a6a"));
                    PartG(root, PrimitiveType.Cylinder, new Vector3(w * 0.28f, top + 0.28f, d * 0.2f), new Vector3(0.5f, 0.28f, 0.5f), Hex("8a7a5a"));
                    PartG(root, PrimitiveType.Cube, new Vector3(0, top + 0.3f, -d * 0.2f), new Vector3(w * 0.5f, 0.06f, 0.06f), metal);
                    break;
                case "Embassy":   // Kuppel + zwei Fahnen
                    PartG(root, PrimitiveType.Sphere, new Vector3(0, top + 0.15f, 0), new Vector3(w * 0.5f, w * 0.45f, d * 0.5f), trim * 0.85f);
                    foreach (var sx in new[] { -w * 0.35f, w * 0.35f })
                    { PartG(root, PrimitiveType.Cylinder, new Vector3(sx, top + 0.4f, 0), new Vector3(0.04f, 0.4f, 0.04f), metal);
                      PartG(root, PrimitiveType.Cube, new Vector3(sx + 0.2f, top + 0.7f, 0), new Vector3(0.3f, 0.2f, 0.03f), trim); }
                    break;
                case "House":   // Wohnhaus: Giebeldach-Andeutung + Schornstein + warmes Glühen
                    PartG(root, PrimitiveType.Cube, new Vector3(0, top + 0.18f, 0), new Vector3(w + 0.1f, 0.3f, d + 0.1f), Hex("5a4030")).transform.localRotation = Quaternion.Euler(0, 0, 0);
                    PartG(root, PrimitiveType.Cube, new Vector3(w * 0.3f, top + 0.5f, d * 0.3f), new Vector3(0.18f, 0.4f, 0.18f), Hex("3a3028"));
                    Glow(PartG(root, PrimitiveType.Cube, new Vector3(0, 0.6f, d / 2f + 0.03f), new Vector3(0.3f, 0.4f, 0.05f), glowW), glowW, 2.5f);
                    break;
            }
        }

        // ── Pan & Zoom ───────────────────────────────────────────────────────────
        void Update()
        {
            if (_cam == null) return;
            bool showGrid = _buildMenu || _moveMode;
            if (_gridRoot != null && _gridRoot.gameObject.activeSelf != showGrid)
                _gridRoot.gameObject.SetActive(showGrid);   // Grid beim Bauen/Verschieben zeigen
            AnimateGrass();   // Grashalme im Wind
            BillboardSprites();   // 2D-Gebäude-Standees zur Kamera drehen
            UpdateMarch();    // Marsch-Visualisierung auf der Weltkarte
            if (_online && !_refreshing && AnyBuildDue()) RefreshState();   // fertige Bauten live nachladen
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.0001f)
            {
                _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize - scroll * ZoomSpeed, MinSize, _worldMode ? WorldMaxSize : MaxSize);
                UpdateCamera();
            }

            // Drehen: rechte Maustaste ziehen (frei) oder Q/E (90°-Schritte).
            if (Input.GetMouseButton(1)) { _yaw += Input.GetAxis("Mouse X") * RotSpeed; UpdateCamera(); }
            if (Input.GetKeyDown(KeyCode.Q)) { _yaw -= 45f; UpdateCamera(); }
            if (Input.GetKeyDown(KeyCode.E)) { _yaw += 45f; UpdateCamera(); }

            // Pan (linke Maustaste ziehen) bewegt das Pivot; kurzes Tippen = Auswahl.
            if (Input.GetMouseButtonDown(0)) { _lastMouse = Input.mousePosition; _downMouse = Input.mousePosition; _moved = false; }
            else if (Input.GetMouseButton(0))
            {
                Vector3 d = Input.mousePosition - _lastMouse;
                _lastMouse = Input.mousePosition;
                if ((Input.mousePosition - _downMouse).magnitude > 8f) _moved = true;
                if (_moved)
                {
                    float wpp = (2f * _cam.orthographicSize) / Screen.height;
                    _pivot += (-_cam.transform.right * d.x - _cam.transform.up * d.y) * wpp;
                    UpdateCamera();
                }
            }
            else if (Input.GetMouseButtonUp(0) && !_moved) TrySelect();
        }

        void UpdateCamera()
        {
            var rot = Quaternion.Euler(CamPitch, _yaw, 0f);
            _cam.transform.SetPositionAndRotation(_pivot - rot * Vector3.forward * CamDist, rot);
        }

        void TrySelect()
        {
            if (UiModalOpen) return;      // offenes ModernUI-Modal fängt den Klick (kein Welt-Klick dahinter)
            if (MouseOverUI()) return;    // Klicks auf HUD/Panels nicht als Welt-Klick werten
            var ray = _cam.ScreenPointToRay(Input.mousePosition);

            if (_worldMode)
            {
                if (Physics.Raycast(ray, out var wh, 800f))
                {
                    var node = wh.collider.GetComponentInParent<WorldNode>();
                    if (node != null) { _worldSel = node; _status = node.Label + " ausgewählt."; return; }
                }
                _worldSel = null;
                return;
            }

            // Footprint-genaue Auswahl: Bodenkachel unter dem Cursor (Schnitt mit y=0-Ebene) bestimmt das Gebäude.
            // So greift man nie das hohe Gebäude „davor" fehl. Fallback: Collider (für hohe Türme über leerem Grund).
            int gi = int.MinValue, gj = int.MinValue;
            float gx = 0f, gz = 0f;
            if (Mathf.Abs(ray.direction.y) > 0.0001f)
            {
                float t = -ray.origin.y / ray.direction.y;
                if (t > 0f) { Vector3 g = ray.origin + ray.direction * t; gx = g.x; gz = g.z; gi = Mathf.FloorToInt(g.x); gj = Mathf.FloorToInt(g.z); }
            }

            // Verschiebemodus: Zielkachel antippen -> Gebäude umsetzen.
            if (_moveMode && _moveTag != null)
            {
                if (gi != int.MinValue) { if (_online) MoveOnline(_moveTag.ServerId, gi, gj); _moveMode = false; _moveTag = null; return; }
            }

            // 1) Gebäude auf der geklickten Bodenkachel (footprint-genau).
            if (gi != int.MinValue)
            {
                var occ = BuildingAt(gi, gj);
                if (occ != null) { CloseAllPopups(); Select(occ); return; }
            }
            // 1b) Klick auf/nahe die Außenmauer (Perimeter-Ring) → Mauer-Panel öffnen (geometrisch, robust).
            if (gi != int.MinValue && NearPerimeter(gx, gz))
            {
                CloseAllPopups(); _wallSelected = true; _selected = null;
                if (_marker != null) _marker.SetActive(false);
                return;
            }
            // 2) Fallback: hoher Gebäudekörper über leerem Grund dahinter → Collider. Auch: Klick auf die Außenmauer.
            if (Physics.Raycast(ray, out var hit, 500f))
            {
                if (hit.collider.GetComponentInParent<WallHandle>() != null)
                {
                    CloseAllPopups(); _wallSelected = true; _selected = null;
                    if (_marker != null) _marker.SetActive(false);
                    return;
                }
                var tag = hit.collider.GetComponentInParent<BuildingTag>();
                if (tag != null) { CloseAllPopups(); Select(tag); return; }
            }
            // 3) Klick ins Leere.
            if (AnyPopupOpen()) { CloseAllPopups(); return; }
            if (gi != int.MinValue && gi >= 0 && gi < GridW && gj >= 0 && gj < GridD)
            {
                _bi = gi; _bj = gj; _buildMenu = true; _selected = null;
                if (_marker != null) _marker.SetActive(false);
                _status = "Kachel (" + gi + "," + gj + ") – wähle ein Gebäude.";
                return;
            }
            CloseAllPopups();
        }

        BuildingTag BuildingAt(int i, int j)
        {
            foreach (var tg in _tags)
                if (i >= tg.I && i < tg.I + tg.W && j >= tg.J && j < tg.J + tg.H) return tg;
            return null;
        }

        bool AnyPopupOpen() => _selected != null || _wallSelected || _buildMenu || _combatMenu || _bazaar || _allianceMenu || _heroMenu;

        void CloseAllPopups()
        {
            _selected = null; _wallSelected = false; _buildMenu = false; _combatMenu = false; _bazaar = false; _allianceMenu = false; _heroMenu = false;
            _moveMode = false; _moveTag = null;
            if (_marker != null) _marker.SetActive(false);
        }

        // True, wenn die Maus über einem IMGUI-Element liegt (dann kein Welt-Klick).
        bool MouseOverUI()
        {
            var m = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);  // GUI-Koord (oben-links)
            if (m.y < 44f) return true;   // obere Leiste
            if (_selected != null && new Rect(Screen.width - 420, Screen.height - 376, 400, 356).Contains(m)) return true;
            if (_wallSelected && _wallRect.Contains(m)) return true;
            if (_buildMenu && _buildMenuRect.Contains(m)) return true;
            if (_selected != null && IsTroopBuilding(_selected.Type) && _barracksRect.Contains(m)) return true;
            if (_selected != null && _selected.Type == "Hospital" && _hospitalRect.Contains(m)) return true;
            if (_selected != null && _selected.Type == "ResearchLab" && _labRect.Contains(m)) return true;
            if (_combatMenu && _combatRect.Contains(m)) return true;
            if (_worldMode && _worldSel != null && _worldActionRect.Contains(m)) return true;
            if (_bazaar && _bazaarRect.Contains(m)) return true;
            if (_allianceMenu && _allianceRect.Contains(m)) return true;
            if (_heroMenu && _heroRect.Contains(m)) return true;
            if (m.y < 104f) return true;         // obere HUD-Leiste (Rohstoffe/Status)
            if (m.y > Screen.height - 70f) return true;   // untere Button-Leiste
            return false;
        }

        static readonly string[] Buildable = { "Farm", "Sawmill", "SteelMill", "Refinery" };

        void TryPlace(string type, int i, int j)
        {
            if (_online) { ConstructOnline(type, i, j); return; }   // Server prüft Limit/Kosten
            int w = 2, h = 2;   // Ressourcengebäude 2×2
            if (i < 0 || j < 0 || i + w > GridW || j + h > GridD) { _status = "Passt nicht (außerhalb)."; return; }
            foreach (var t in _tags)
                if (i < t.I + t.W && i + w > t.I && j < t.J + t.H && j + h > t.J) { _status = "Kachel belegt."; return; }
            BuildBuilding(new Lot { Type = type, I = i, J = j, W = w, H = h });
            _status = Name(type) + " gebaut auf (" + i + "," + j + ").";
            _buildMenu = false;
        }

        void Select(BuildingTag tag)
        {
            _selected = tag;
            _status = tag.Type + " ausgewählt.";
            if (_marker == null)
            {
                _marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(_marker.GetComponent<Collider>());
                _marker.name = "Selection";
                Glow(_marker, Hex("36c9c0"), 2.2f);   // moderner Teal-Auswahlglow
            }
            _marker.SetActive(true);
            _marker.transform.position = new Vector3(tag.I + tag.W / 2f, 0.06f, tag.J + tag.H / 2f);
            _marker.transform.localScale = new Vector3(tag.W + 0.25f, 0.1f, tag.H + 0.25f);
        }

        // ── HUD (IMGUI-Platzhalter, echte Daten später via Nakama) ───────────────
        [System.NonSerialized] GUIStyle _lbl, _btn, _plateLbl, _plateTime, _small, _hud, _chip;
        Rect _buildMenuRect, _combatRect, _hospitalRect, _bazaarRect, _labRect, _allianceRect, _worldActionRect, _heroRect;
        bool _combatMenu, _bazaar, _allianceMenu, _heroMenu;
        JObject _allianceInfo, _allianceListData;
        string _allianceName = "";

        // ── Öffentliche Hooks für die neue UI-Toolkit-Oberfläche (ModernUI) ──
        public bool HasModernNav;                    // ModernUI übernimmt die untere Navigation
        public bool HasModernHud;                    // ModernUI übernimmt die obere Rohstoffleiste
        public bool UiModalOpen;                     // ModernUI meldet, ob ein Modal offen ist (dann OnGUI-Overlays aus)
        public bool HasModernBuildPanel;             // ModernUI übernimmt das Gebäude-Detailpanel (IMGUI aus)
        // ── API fürs moderne Gebäude-Panel (UITK) ──
        public BuildingTag SelTag => _selected;
        public JToken SelServer() => SelectedServer();
        public string DisplayName(string t) => Name(t);
        public int SelTier(int level) => Tier(level);
        public long ServerNow() => UtcNow();
        public void UpgradeSelected() { if (_selected != null && _online) UpgradeOnline(_selected.ServerId); }
        public void SpeedupSelectedBuild() { if (_selected != null) SpeedupOnline("build", _selected.ServerId); }
        public void RotateSelected() { if (_selected != null) Rotate(_selected); }
        public bool IsMovingSelected => _moveMode && _moveTag == _selected;
        public void ToggleMoveSelected() { if (_selected == null) return; if (IsMovingSelected) { _moveMode = false; _moveTag = null; } else if (_online) { _moveMode = true; _moveTag = _selected; _status = "Verschieben: Zielkachel antippen."; } }
        public void DeselectBuilding() { _selected = null; if (_marker != null) _marker.SetActive(false); }
        public int SpeedupBuildPool() { var sp = _serverState != null ? _serverState["speedups"] : null; return sp != null && sp["build"] != null ? (int)sp["build"] : 0; }
        public int SpeedupGeneralPool() { var sp = _serverState != null ? _serverState["speedups"] : null; return sp != null && sp["general"] != null ? (int)sp["general"] : 0; }
        public int TokenCount() { return _serverState != null && _serverState["tokens"] != null ? (int)_serverState["tokens"] : 0; }
        public int FreeSkipSeconds() { return _serverState != null && _serverState["freeSkipSeconds"] != null ? (int)_serverState["freeSkipSeconds"] : 300; }
        public bool IsTroopBuildingType(string t) => IsTroopBuilding(t);
        public void TrainUnit(string type, int count, int tier) => TrainOnline(type, count, tier);
        public void SpeedupTrain() => SpeedupOnline("train", -1);
        public int SpeedupTrainPool() { var sp = _serverState != null ? _serverState["speedups"] : null; return sp != null && sp["train"] != null ? (int)sp["train"] : 0; }
        public void StartResearch(string id) => ResearchOnline(id);
        public void SpeedupResearch() => SpeedupOnline("research", -1);
        public int SpeedupResearchPool() { var sp = _serverState != null ? _serverState["speedups"] : null; return sp != null && sp["research"] != null ? (int)sp["research"] : 0; }
        public JObject ServerState => _serverState;
        public bool IsOnline => _online;
        public bool InWorldMode => _worldMode;
        public bool DailyAvailable => _serverState != null && _serverState["dailyAvailable"] != null && (bool)_serverState["dailyAvailable"];
        public void NavAlliance() { _allianceMenu = !_allianceMenu; if (_allianceMenu) AllianceRefresh(); }
        public void NavHeroes() { _heroMenu = !_heroMenu; }
        public void NavBazaar() { _bazaar = !_bazaar; }
        public void NavCombat() { _combatMenu = !_combatMenu; }
        public void NavWorld() { EnterWorld(); }
        public void NavExitWorld() { ExitWorld(); }
        public void NavClaimDaily() { ClaimDailyOnline(); }
        public void HeroRecruit(string id) => HeroActionOnline("hero_recruit", id);
        public void HeroAbility(string id) => HeroActionOnline("hero_ability", id);
        public void QuestClaim(string id) => HeroActionOnline("quest_claim", id);   // gleiche {"id":...}-Nutzlast
        public void HeroUpgrade(string id) => HeroActionOnline("hero_upgrade", id);
        public void BazaarBuy(string id) => HeroActionOnline("bazaar_buy", id);   // gleiche {"id":...}-Nutzlast
        public void AttackZombie(int level) => AttackOnline(level);   // startet Expedition + Marsch-Visualisierung
        public float MarchFraction = 1f;   // Marschanteil (0.25/0.5/0.75/1) – gesetzt vom Combat-Modal
        public bool SendInfantry = true, SendShooter = true, SendVehicle = true;   // Truppenklassen-Auswahl für den Marsch
        string FracStr() { return MarchFraction.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture); }
        string ClassesPayload()
        {
            var l = new System.Collections.Generic.List<string>();
            if (SendInfantry) l.Add("\"Infantry\"");
            if (SendShooter) l.Add("\"Shooter\"");
            if (SendVehicle) l.Add("\"Vehicle\"");
            return "[" + string.Join(",", l) + "]";
        }
        public void DailyQuestClaim(string id) => HeroActionOnline("daily_quest_claim", id);
        public void UseItem(string id) => HeroActionOnline("use_item", id);   // gleiche {"id":...}-Nutzlast
        public void PromoteTroops(string cls) { PromoteTroopsAsync(cls); }
        async void PromoteTroopsAsync(string cls)
        {
            try { var r = await _client.RpcAsync(_session, "promote_troops", "{\"cls\":\"" + cls + "\"}"); var jo = JObject.Parse(r.Payload); if (jo["error"] != null) _status = (string)jo["error"]; ApplyState(r.Payload, _selected != null ? _selected.ServerId : -1); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        public JObject BossData => _bossData;
        JObject _bossData;
        public void BossRefresh() { BossInfoAsync(); }
        async void BossInfoAsync()
        {
            try { var r = await _client.RpcAsync(_session, "boss_info", "{}"); _bossData = JObject.Parse(r.Payload); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        public void BossAttack() { BossAttackAsync(); }
        async void BossAttackAsync()
        {
            try
            {
                var r = await _client.RpcAsync(_session, "boss_attack", "{}");
                var jo = JObject.Parse(r.Payload);
                if (jo["error"] != null) { _status = (string)jo["error"]; return; }
                ApplyState(r.Payload, _selected != null ? _selected.ServerId : -1);
                var rep = jo["bossReport"];
                if (rep != null) _status = "Weltboss: " + (int)rep["damage"] + " Schaden" + ((bool)rep["killed"] ? "  –  BOSS BESIEGT! (+" + (int)rep["bonus"] + " Tokens)" : "");
                BossRefresh();
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        public void Reinforce(string userId, float fraction) { ReinforceAsync(userId, fraction); }
        public void RecallReinforcement(string userId) { RecallReinforcementAsync(userId); }
        async void ReinforceAsync(string userId, float fraction)
        {
            try { var r = await _client.RpcAsync(_session, "reinforce", "{\"userId\":\"" + userId + "\",\"fraction\":" + fraction.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + "}"); var jo = JObject.Parse(r.Payload); if (jo["error"] != null) _status = (string)jo["error"]; else { ApplyState(r.Payload, _selected != null ? _selected.ServerId : -1); _status = "Truppen zum Verbündeten entsandt."; } AllianceRefresh(); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        async void RecallReinforcementAsync(string userId)
        {
            try { var r = await _client.RpcAsync(_session, "recall_reinforcement", "{\"userId\":\"" + userId + "\"}"); var jo = JObject.Parse(r.Payload); if (jo["error"] != null) _status = (string)jo["error"]; else { ApplyState(r.Payload, _selected != null ? _selected.ServerId : -1); _status = "Verstärkung zurückgerufen."; } AllianceRefresh(); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        public void ClaimVipChest() => HeroActionOnline("claim_vip_chest", "");   // Nutzlast egal
        public void BuildTraps(int count) { BuildTrapsAsync(count); }
        async void BuildTrapsAsync(int count)
        {
            try { var r = await _client.RpcAsync(_session, "build_traps", "{\"count\":" + count + "}"); var jo = JObject.Parse(r.Payload); if (jo["error"] != null) _status = (string)jo["error"]; ApplyState(r.Payload, _selected != null ? _selected.ServerId : -1); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        public void ActivateShield(int hours) { ActivateShieldAsync(hours); }
        public void AttackPlayer(string userId) { AttackPlayerAsync(userId); }
        public void ScoutPlayer(string userId) { ScoutPlayerAsync(userId); }
        public JObject ScoutResult => _scoutResult;
        JObject _scoutResult;
        async void ActivateShieldAsync(int hours)
        {
            try { var r = await _client.RpcAsync(_session, "activate_shield", "{\"hours\":" + hours + "}"); var jo = JObject.Parse(r.Payload); if (jo["error"] != null) _status = (string)jo["error"]; ApplyState(r.Payload, _selected != null ? _selected.ServerId : -1); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        async void AttackPlayerAsync(string userId)
        {
            try { var r = await _client.RpcAsync(_session, "attack_player", "{\"userId\":\"" + userId + "\"}"); var jo = JObject.Parse(r.Payload); if (jo["error"] != null) { _status = (string)jo["error"]; return; } ApplyState(r.Payload, _selected != null ? _selected.ServerId : -1); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        async void ScoutPlayerAsync(string userId)
        {
            try { var r = await _client.RpcAsync(_session, "scout_player", "{\"userId\":\"" + userId + "\"}"); _scoutResult = JObject.Parse(r.Payload); if (_scoutResult["error"] != null) _status = (string)_scoutResult["error"]; }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        public JObject AllianceInfoData => _allianceInfo;
        public JObject AllianceListRows => _allianceListData;
        public void AllianceRefreshNow() => AllianceRefresh();
        public void AllianceCreateNow(string name) { _allianceName = name; AllianceCreate(); }
        public void AllianceJoinNow(string gid) => AllianceJoin(gid);
        public void AllianceLeaveNow() => AllianceLeave();
        public void AllianceDonate() => AllianceDonateAsync();
        async void AllianceDonateAsync()
        {
            try
            {
                var r = await _client.RpcAsync(_session, "alliance_donate", "");
                var jo = JObject.Parse(r.Payload);
                if (jo["error"] != null) _status = (string)jo["error"];
                else ApplyState(r.Payload, _selected != null ? _selected.ServerId : -1);
                AllianceRefresh();
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        public void AllianceHelpAll() => AllianceHelpAllAsync();
        async void AllianceHelpAllAsync()
        {
            try
            {
                var r = await _client.RpcAsync(_session, "alliance_help_all", "{}");
                var jo = JObject.Parse(r.Payload);
                _status = jo["error"] != null ? (string)jo["error"] : ("Allen geholfen (" + (int)jo["helped"] + " Verbündeten)!");
                AllianceRefresh();
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        public void AllianceHelp(string uid) => AllianceHelpAsync(uid);
        async void AllianceHelpAsync(string uid)
        {
            try
            {
                var r = await _client.RpcAsync(_session, "alliance_help", "{\"userId\":\"" + uid + "\"}");
                var jo = JObject.Parse(r.Payload);
                _status = jo["error"] != null ? (string)jo["error"] : "Allianz-Hilfe gesendet!";
                AllianceRefresh();
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        JObject _leaderboard;
        public JObject LeaderboardData => _leaderboard;
        public void LeaderboardRefresh(string board) => LeaderboardRefreshAsync(board);
        async void LeaderboardRefreshAsync(string board)
        {
            try { var r = await _client.RpcAsync(_session, "leaderboard", "{\"board\":\"" + board + "\"}"); _leaderboard = JObject.Parse(r.Payload); }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        public void SetName(string name) => SetNameAsync(name);
        async void SetNameAsync(string name)
        {
            try
            {
                var r = await _client.RpcAsync(_session, "set_name", "{\"name\":\"" + Esc(name) + "\"}");
                var jo = JObject.Parse(r.Payload);
                if (jo["error"] != null) _status = (string)jo["error"];
                else { ApplyState(r.Payload, _selected != null ? _selected.ServerId : -1); LeaderboardRefresh("power"); }
            }
            catch (System.Exception e) { _status = "Fehler: " + e.Message; }
        }
        public static long NowUnix() => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        // 3D-Welt (LEWZ-Stil): dieselbe Iso-Welt, nur größer; Basen sind Gebäude drauf.
        Transform _baseRoot;    // alles zur Basis (Env + Gebäude) – zum Ausblenden im Weltmodus
        Transform _worldRoot;   // die Weltkarte
        bool _worldMode;
        WorldNode _worldSel;
        bool _moveMode; BuildingTag _moveTag;   // Gebäude verschieben
        Vector3 _expTargetPos;                   // Weltposition des angegriffenen Ziels
        Transform _marchRoot; LineRenderer _marchLine;
        readonly List<Transform> _marchUnits = new List<Transform>();
        static Texture2D _grassTex, _dirtTex;
        readonly List<BuildingTag> _tags = new List<BuildingTag>();   // Cache statt FindObjectsByType je Frame
        readonly List<WorldNode> _worldNodes = new List<WorldNode>();
        // ── Weltkarte als Kachelraster: Bases = 2×2 Kacheln, nichts überlappt ──
        const float WTILE = 3.5f;        // Kantenlänge einer Weltkachel – klein (LEWZ-Dichte)
        const int WTR = 48;              // Kachel-Radius (Tiles von -WTR..WTR) – 96×96 dichtes Raster
        readonly HashSet<long> _wocc = new HashSet<long>();   // belegte Kacheln
        readonly List<Transform> _blades = new List<Transform>();
        readonly List<float> _bladePhase = new List<float>();
        readonly List<float> _bladeYaw = new List<float>();
        Vector3 _savedPivot; float _savedSize, _savedYaw;
        const float WorldMaxSize = 270f;   // erlaubt Rauszoomen bis zum Rand der großen Karte
        void OnGUI()
        {
            // Blitz-Aufhellung über die ganze Szene (kalt-weiß), klingt in Update ab.
            if (_flash > 0.001f)
            {
                var prev = GUI.color;
                GUI.color = new Color(0.75f, 0.82f, 0.95f, Mathf.Clamp01(_flash) * 0.5f);
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = prev;
            }
            if (_lbl == null)
            {
                int R = 12, SZ = 48;
                // Düster-apokalyptisch: Ruß-schwarze Platte, dunkler Stahl-Button, Ember-Hover.
                var panelTex = RoundRectTex(SZ, R, new Color(0.043f, 0.05f, 0.06f, 0.985f));
                var btnTex = RoundRectTex(SZ, R, new Color(0.10f, 0.115f, 0.135f, 0.99f));
                var btnHover = RoundRectTex(SZ, R, new Color(0.72f, 0.42f, 0.14f, 1f));    // Ember-Akzent
                var btnActive = RoundRectTex(SZ, R, new Color(0.55f, 0.31f, 0.09f, 1f));
                var slice = new RectOffset(R, R, R, R);

                GUI.skin.box.normal.background = panelTex;
                GUI.skin.box.border = slice;

                _lbl = new GUIStyle(GUI.skin.label) { fontSize = 24, richText = true };
                _lbl.normal.textColor = Hex("ede4d8");   // Asche-Weiß

                _btn = new GUIStyle(GUI.skin.button) { fontSize = 20, richText = true, alignment = TextAnchor.MiddleCenter };
                _btn.normal.background = btnTex; _btn.hover.background = btnHover; _btn.active.background = btnActive;
                _btn.focused.background = btnTex; _btn.onNormal.background = btnActive;
                _btn.normal.textColor = Hex("d8cebf"); _btn.hover.textColor = Hex("140a02"); _btn.active.textColor = Hex("140a02");
                _btn.border = slice; _btn.padding = new RectOffset(12, 12, 9, 9);

                _plateLbl = new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                _plateLbl.normal.textColor = Color.white;
                _plateTime = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleCenter };
                _plateTime.normal.textColor = Hex("cfe89a");
                _small = new GUIStyle(GUI.skin.label) { fontSize = 15, richText = true };
                _small.normal.textColor = Hex("9a9082");   // vergilbtes Grau
                _hud = new GUIStyle(GUI.skin.label) { fontSize = 22, richText = true, alignment = TextAnchor.MiddleLeft };
                _hud.normal.textColor = Hex("ede4d8");
                _chip = new GUIStyle(GUI.skin.label) { fontSize = 15, richText = true, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                _chip.normal.textColor = Color.white;
            }

            // Schwebende Gebäude-Nameplates zuerst (Panels liegen darüber).
            DrawNameplates();

            // Rohstoffleiste oben (Panel + große, klare Werte) – nur wenn ModernUI sie nicht übernimmt.
            if (!HasModernHud)
            {
                GUI.Box(new Rect(8, 6, Screen.width - 16, 48), GUIContent.none);
                GUI.Label(new Rect(24, 6, Screen.width - 48, 48), ResLine(), _hud);
                string troops = TroopLine();
                if (troops.Length > 0)
                {
                    GUI.Box(new Rect(8, 60, Screen.width - 16, 34), GUIContent.none);
                    GUI.Label(new Rect(24, 60, Screen.width - 48, 34), troops, _small);
                }
                GUI.Label(new Rect(24, troops.Length > 0 ? 98 : 60, Screen.width - 48, 26), "<color=#9aa4b0>" + _status + "</color>", _small);
            }
            string expL = ExpeditionLine();
            if (expL.Length > 0)
            {
                float ew = 580f, ex = Screen.width / 2f - ew / 2f;
                GUI.Box(new Rect(ex, 126, ew, 36), GUIContent.none);
                GUI.Label(new Rect(ex + 12, 128, ew - 150, 32), expL, _chip);
                var e = _serverState["expedition"];
                string ph = (string)e["phase"];
                long due = ph == "outbound" ? (long)e["arriveUnix"] : (long)e["returnUnix"];
                long rem = due - UtcNow(); if (rem < 0) rem = 0;
                if (GUI.Button(new Rect(ex + ew - 150, 130, 138, 28), "Fertig " + SkipLabel(rem), _btn))
                    SpeedupOnline("expedition", -1);
            }
            // Aktions-Buttonleiste unten mittig.
            float bw = 190f, bh = 42f, gap = 10f, by = Screen.height - bh - 14f;
            if (_worldMode)
            {
                if (GUI.Button(new Rect(Screen.width / 2f - bw / 2f, by, bw, bh), "Zur Basis", _btn)) ExitWorld();
            }
            else if (_online && !HasModernNav)
            {
                string[] labels = { _allianceMenu ? "Allianz schließen" : "Allianz", _heroMenu ? "Helden schließen" : "Helden", _bazaar ? "Bazaar schließen" : "Event-Bazaar", "Weltkarte", _combatMenu ? "Kampf schließen" : "Zombies angreifen" };
                float total = 5 * bw + 4 * gap, bx = Screen.width / 2f - total / 2f;
                if (GUI.Button(new Rect(bx, by, bw, bh), labels[0], _btn)) { _allianceMenu = !_allianceMenu; if (_allianceMenu) AllianceRefresh(); }
                if (GUI.Button(new Rect(bx + (bw + gap), by, bw, bh), labels[1], _btn)) _heroMenu = !_heroMenu;
                if (GUI.Button(new Rect(bx + 2 * (bw + gap), by, bw, bh), labels[2], _btn)) _bazaar = !_bazaar;
                if (GUI.Button(new Rect(bx + 3 * (bw + gap), by, bw, bh), labels[3], _btn)) EnterWorld();
                if (GUI.Button(new Rect(bx + 4 * (bw + gap), by, bw, bh), labels[4], _btn)) _combatMenu = !_combatMenu;
                if (_serverState != null && _serverState["dailyAvailable"] != null && (bool)_serverState["dailyAvailable"])
                    if (GUI.Button(new Rect(Screen.width / 2f - 150f, by - bh - 8f, 300f, bh), "◆ Tagesbonus abholen (Streak " + (int)_serverState["dailyStreak"] + ")", _btn))
                        ClaimDailyOnline();
            }
            if (!_online && GUI.Button(new Rect(Screen.width / 2f - bw / 2f, by, bw, bh), "OFFLINE – Neu verbinden", _btn))
                ConnectAndLoad();

            // Gebäude-Panel bei Auswahl (IMGUI – nur wenn ModernUI es nicht übernimmt).
            if (_selected != null && !HasModernBuildPanel)
            {
                long now = UtcNow();
                var sb = SelectedServer();
                float w = 400, h = 356, x = Screen.width - w - 20, y = Screen.height - h - 20;
                GUI.Box(new Rect(x, y, w, h), GUIContent.none);
                GUI.Label(new Rect(x + 18, y + 12, w - 36, 30), "<b>" + Name(_selected.Type) + "</b>   <color=#e0bc5a>Lv " + _selected.Level + (_selected.Level >= _selected.MaxLevel ? " (MAX)" : "") + "</color>", _lbl);
                GUI.Label(new Rect(x + 18, y + 46, w - 36, 26), "<color=#aaa>Footprint " + _selected.W + "×" + _selected.H + "  ·  Baustufe " + (Tier(_selected.Level) + 1) + "/10</color>", _lbl);
                if (sb != null && _selected.Level < _selected.MaxLevel && _selected.FinishUnix <= now)
                {
                    GUI.Label(new Rect(x + 18, y + 74, w - 36, 26), CostStr(sb["nextCost"]) + "  <color=#888>·</color>  " + TimeStr((int)sb["nextSeconds"]), _lbl);
                    // LEWZ-Vorschau: Produktion aktuell → nächste Stufe (nur Ressourcengebäude).
                    int prodNow = sb["productionPerHour"] != null ? (int)sb["productionPerHour"] : 0;
                    int prodNext = sb["productionNext"] != null ? (int)sb["productionNext"] : 0;
                    if (prodNext > prodNow)
                        GUI.Label(new Rect(x + 18, y + 92, w - 36, 20), "<color=#9a9>Produktion</color> " + prodNow + "/h  <color=#8fd46a>→ " + prodNext + "/h</color>", _small);
                }

                var brect = new Rect(x + 18, y + 108, w - 36, 46);
                if (_selected.FinishUnix > now)
                {
                    long rem = _selected.FinishUnix - now;
                    // LEWZ-UX: laufender Bau → verfügbare Speedups + Mengen + Token-Rest anzeigen.
                    GUI.Label(new Rect(x + 18, y + 74, w - 36, 26), SpeedupHint("build", rem), _lbl);
                    if (GUI.Button(brect, "Fertigstellen  " + SkipLabel(rem) + "   ·   " + TimeStr(rem), _btn))
                        SpeedupOnline("build", _selected.ServerId);
                }
                else if (_selected.Level >= _selected.MaxLevel)
                    GUI.Box(brect, "Maximales Level erreicht", _btn);
                else if (GUI.Button(brect, "Ausbauen (Lv " + _selected.Level + " → " + (_selected.Level + 1) + ")", _btn))
                {
                    if (_online) UpgradeOnline(_selected.ServerId);
                    else _status = "Offline – kein echtes Spiel. Verbinde dich mit dem Server (oben 'Neu verbinden'), um mit Timern & Balancing zu bauen.";
                }

                if (_selected.Type != "Wall")   // Außenmauer: nicht drehen/verschieben
                {
                    if (GUI.Button(new Rect(x + 18, y + 162, w - 36, 44), "Drehen (90°)", _btn))
                        Rotate(_selected);
                    bool moving = _moveMode && _moveTag == _selected;
                    if (GUI.Button(new Rect(x + 18, y + 212, w - 36, 44), moving ? "Verschieben abbrechen" : "Verschieben", _btn))
                    {
                        if (moving) { _moveMode = false; _moveTag = null; }
                        else if (_online) { _moveMode = true; _moveTag = _selected; _status = "Verschieben: Zielkachel antippen."; }
                    }
                }
                if (GUI.Button(new Rect(x + 18, y + 266, w - 36, 44), "Schließen", _btn))
                { _selected = null; _moveMode = false; _moveTag = null; if (_marker != null) _marker.SetActive(false); }
            }

            // Truppen-Ausbildungspanel (links), wenn ein Truppengebäude ausgewählt ist.
            if (_selected != null && _serverState != null && IsTroopBuilding(_selected.Type) && !HasModernBuildPanel) DrawTrainPanel(_selected.Type);
            // Lazarett-Panel (Heilen), wenn Lazarett ausgewählt.
            if (_selected != null && _selected.Type == "Hospital" && _serverState != null) DrawHospitalPanel();
            // Labor-Panel (Forschung) – nur im Alt-IMGUI-Modus; im UITK-Modus übernimmt das moderne Forschungsfenster.
            if (_selected != null && _selected.Type == "ResearchLab" && _serverState != null && !HasModernBuildPanel) DrawLabPanel();
            // Zombie-Kampf-Panel (global über HUD-Button).
            if (_combatMenu && _serverState != null) DrawCombatPanel();
            // Weltkarte-Overlay.
            if (_worldMode) DrawWorldOverlay();
            // Event-Bazaar-Overlay.
            if (_bazaar && _serverState != null) DrawBazaarPanel();
            // Allianz-Overlay.
            if (_allianceMenu && _serverState != null) DrawAlliancePanel();
            // Helden-Overlay.
            if (_heroMenu && _serverState != null) DrawHeroPanel();

            // Baumenü (leere Kachel angetippt).
            if (_buildMenu) DrawBuildMenu();

            // Außenmauer-Panel.
            if (_wallSelected && _serverState != null) DrawWallPanel();
        }

        Rect _wallRect;
        void DrawWallPanel()
        {
            long now = UtcNow();
            int lvl = WallLevel();
            long finish = _serverState["wallFinishUnix"] != null ? (long)_serverState["wallFinishUnix"] : 0;
            int might = _serverState["wallMight"] != null ? (int)_serverState["wallMight"] : 0;
            int maxTr = _serverState["maxTraps"] != null ? (int)_serverState["maxTraps"] : 0;
            float w = 400, h = 220, x = Screen.width - w - 20, y = Screen.height - h - 20;
            _wallRect = new Rect(x, y, w, h);
            GUI.Box(_wallRect, GUIContent.none);
            int fortifyPct = Mathf.RoundToInt(Mathf.Min(0.5f, 0.015f * lvl) * 100f);   // spiegelt wallFortifyPct() im Server
            GUI.Label(new Rect(x + 18, y + 12, w - 36, 30), "<b>Außenmauer</b>   <color=#e0bc5a>Lv " + lvl + "</color>", _lbl);
            GUI.Label(new Rect(x + 18, y + 48, w - 36, 22), "<color=#9a9>Türme <b>" + might + "</b> · <color=#7fd0a0>+" + fortifyPct + "% Garnison-Zähigkeit</color> · Fallen-Limit " + maxTr + "</color>", _small);

            var brect = new Rect(x + 18, y + 82, w - 36, 46);
            if (finish > now)
            {
                long rem = finish - now;
                GUI.Label(new Rect(x + 18, y + 74, w - 36, 20), SpeedupHint("wall", rem), _small);
                if (GUI.Button(new Rect(x + 18, y + 96, w - 36, 44), "Fertigstellen  " + SkipLabel(rem) + "   ·   " + TimeStr(rem), _btn)) SpeedupOnline("wall", -1);
            }
            else
            {
                var nc = _serverState["wallNextCost"]; int ns = _serverState["wallNextSeconds"] != null ? (int)_serverState["wallNextSeconds"] : 0;
                if (ns > 0)
                {
                    GUI.Label(new Rect(x + 18, y + 74, w - 36, 22), CostStr(nc) + "  <color=#888>·</color>  " + TimeStr(ns), _lbl);
                    if (GUI.Button(brect, "Mauer ausbauen (Lv " + lvl + " → " + (lvl + 1) + ")", _btn)) UpgradeWallOnline();
                }
                else GUI.Box(brect, "Maximales Mauer-Level", _btn);
            }
            if (GUI.Button(new Rect(x + 18, y + h - 52, w - 36, 40), "Schließen", _btn)) _wallSelected = false;
        }

        string TroopLine()
        {
            if (_serverState == null || _serverState["troops"] == null) return "";
            var t = _serverState["troops"];
            return "<color=#d9a24a>Truppen</color>  Miliz " + (int)t["Infantry"]
                 + "    Schützen " + (int)t["Shooter"] + "    Fahrzeug " + (int)t["Vehicle"]
                 + "    <color=#888>·</color>    <color=#e0857a>Truppenmacht</color> " + (int)_serverState["troopPower"]
                 + "    <color=#888>·</color>    <color=#c8a0ff>★ VIP " + (int)_serverState["vipLevel"] + "</color> <size=12>(" + (int)_serverState["vipPoints"] + "/" + (int)_serverState["vipNext"] + ")</size>"
                 + "    <color=#7fd0ff>Speedup " + (int)_serverState["speedupMinutes"] + " min Speedup</color>";
        }

        bool ExpeditionActive()
        {
            var e = _serverState != null ? _serverState["expedition"] : null;
            return e != null && e.Type != JTokenType.Null;
        }

        int ZombieMightForLevel(int lv)
        {
            if (_serverState == null || _serverState["zombies"] == null) return 0;
            foreach (var z in _serverState["zombies"]) if ((int)z["level"] == lv) return (int)z["might"];
            return 0;
        }
        // NPC-Basis-Macht (spiegelt Server: 2 Phasen – Garnison 14n/70n + Befestigung 6n/120n, n=8·1.4^(lv-1)).
        int NpcBaseMightForLevel(int lv)
        {
            double n = System.Math.Round(8 * System.Math.Pow(1.4, lv - 1));
            double garr = System.Math.Sqrt(14 * n * 70 * n);
            double fort = System.Math.Sqrt(6 * n * 120 * n);
            return (int)System.Math.Round(garr + fort);
        }

        string ExpeditionLine()
        {
            if (!ExpeditionActive()) return "";
            var e = _serverState["expedition"];
            long now = UtcNow();
            string ph = (string)e["phase"];
            long due = ph == "outbound" ? (long)e["arriveUnix"] : (long)e["returnUnix"];
            long rem = due - now; if (rem < 0) rem = 0;
            string what = ph == "outbound" ? "Anmarsch zu Nest L" + (int)e["level"] : "Rückkehr von L" + (int)e["level"];
            return "<color=#e0857a>X Armee unterwegs</color>   " + what + "   ·   " + TimeStr(rem);
        }

        void DrawHeroPanel()
        {
            var heroes = _serverState["heroes"]; if (heroes == null) return;
            int tokens = (int)_serverState["tokens"];
            long now = UtcNow();
            float w = 580, x = Screen.width / 2f - w / 2f, y = 88, rowH = 66;
            int rows = 0; foreach (var _ in heroes) rows++;
            float h = 88f + rows * rowH;
            _heroRect = new Rect(x, y, w, h);
            GUI.Box(_heroRect, GUIContent.none);
            GUI.Label(new Rect(x + 16, y + 12, w - 32, 26), "<b>Helden</b>   <color=#c8a0ff>◆ " + tokens + "</color>   <color=#aaa>· kleine Klassen-Boni + 10-min-Fähigkeit</color>", _lbl);
            float yy = y + 48;
            foreach (var hro in heroes)
            {
                string id = (string)hro["id"], name = (string)hro["name"];
                var clsList = new List<string>(); foreach (var c in hro["classes"]) clsList.Add((string)c);
                bool owned = (bool)hro["owned"]; int cost = (int)hro["cost"];
                GUI.Label(new Rect(x + 16, yy, w - 210, 24), "<b>" + name + "</b>   <color=#9ad>" + string.Join(" / ", clsList) + "</color>", _lbl);
                var ar = new Rect(x + w - 196, yy + 2, 180, 40);
                if (!owned)
                {
                    if (tokens >= cost) { if (GUI.Button(ar, "Rekrutieren  ◆" + cost, _btn)) HeroActionOnline("hero_recruit", id); }
                    else GUI.Box(ar, "◆" + cost + "  (zu wenig)", _btn);
                }
                else
                {
                    long bu = (long)hro["buffUntil"], cu = (long)hro["cooldownUntil"];
                    if (bu > now) GUI.Box(ar, "<color=#8fd46a>Aktiv " + TimeStr(bu - now) + "</color>", _btn);
                    else if (cu > now) GUI.Box(ar, "Bereit in " + TimeStr(cu - now), _btn);
                    else if (GUI.Button(ar, (string)hro["abilityName"] + " einsetzen", _btn)) HeroActionOnline("hero_ability", id);
                }
                GUI.Label(new Rect(x + 16, yy + 26, w - 210, 18), "<color=#9a9>" + (string)hro["desc"] + "</color>", _small);
                GUI.Label(new Rect(x + 16, yy + 44, w - 210, 18), "<color=#7fb3d8>" + (string)hro["abilityName"] + ": " + (string)hro["abilityDesc"] + "</color>", _small);
                yy += rowH;
            }
        }

        void DrawAlliancePanel()
        {
            float w = 460, x = Screen.width / 2f - w / 2f, y = 96;
            bool inAlly = _allianceInfo != null && (bool)_allianceInfo["inAlliance"];
            if (inAlly)
            {
                var g = _allianceInfo["group"]; var members = _allianceInfo["memberList"];
                int rows = 0; if (members != null) foreach (var _ in members) rows++;
                float h = 130f + rows * 24f + 52f;
                _allianceRect = new Rect(x, y, w, h);
                GUI.Box(_allianceRect, GUIContent.none);
                GUI.Label(new Rect(x + 16, y + 12, w - 32, 26), "<b>Allianz: " + (string)g["name"] + "</b>", _lbl);
                GUI.Label(new Rect(x + 16, y + 44, w - 32, 22), "<color=#aaa>" + (int)g["members"] + "/" + (int)g["maxCount"] + " Mitglieder</color>", _small);
                float yy = y + 72;
                if (members != null) foreach (var m in members)
                { GUI.Label(new Rect(x + 22, yy, w - 40, 22), "• " + (string)m["username"] + ((int)m["state"] == 0 ? "   <color=#e0bc5a>(Anführer)</color>" : ""), _small); yy += 24f; }
                if (GUI.Button(new Rect(x + 16, yy + 10, w - 32, 40), "Allianz verlassen", _btn)) AllianceLeave();
            }
            else
            {
                var list = _allianceListData != null ? _allianceListData["groups"] : null;
                int rows = 0; if (list != null) foreach (var _ in list) rows++;
                float h = 150f + Mathf.Max(rows, 1) * 44f;
                _allianceRect = new Rect(x, y, w, h);
                GUI.Box(_allianceRect, GUIContent.none);
                GUI.Label(new Rect(x + 16, y + 12, w - 32, 26), "<b>Allianz gründen oder beitreten</b>", _lbl);
                GUI.Label(new Rect(x + 16, y + 48, 60, 26), "Name:", _small);
                _allianceName = GUI.TextField(new Rect(x + 72, y + 44, w - 232, 28), _allianceName ?? "", 24);
                if (GUI.Button(new Rect(x + w - 150, y + 44, 134, 28), "Gründen", _btn)) AllianceCreate();
                GUI.Label(new Rect(x + 16, y + 82, w - 32, 20), "<color=#aaa>Offene Allianzen:</color>", _small);
                float yy = y + 106;
                if (list != null) foreach (var gg in list)
                {
                    if (GUI.Button(new Rect(x + 16, yy, w - 32, 38), "Beitreten: " + (string)gg["name"] + "   (" + (int)gg["members"] + "/" + (int)gg["maxCount"] + ")", _btn))
                        AllianceJoin((string)gg["id"]);
                    yy += 44f;
                }
                if (list == null || rows == 0) GUI.Label(new Rect(x + 16, yy, w - 32, 22), "<color=#888>Noch keine Allianzen — gründe die erste!</color>", _small);
            }
        }

        void DrawLabPanel()
        {
            var list = _serverState["researchable"]; if (list == null) return;
            int lab = (int)_serverState["labLevel"];
            var researching = _serverState["researching"];
            bool busy = researching != null && researching.Type != JTokenType.Null;
            var bon = _serverState["bonuses"];
            long now = UtcNow();

            int rows = 0; foreach (var _ in list) rows++;
            float w = 460, x = 20, y = 108, rowH = 58;
            float h = 120f + rows * rowH + (busy ? 84f : 0f);
            _labRect = new Rect(x, y, w, h);
            GUI.Box(_labRect, GUIContent.none);
            GUI.Label(new Rect(x + 16, y + 12, w - 32, 26), "<b>Labor</b>  Lv " + lab, _lbl);
            GUI.Label(new Rect(x + 16, y + 44, w - 32, 20), "<color=#9c9>Boni: Nahrung +" + Pct(bon["prodFood"]) + " · Prod +" + Pct(bon["prodAll"]) + " · ATK +" + Pct(bon["atk"]) + " · DEF +" + Pct(bon["def"]) + "</color>", _small);

            float yy = y + 70;
            if (busy)
            {
                long f = (long)researching["finishUnix"]; int total = (int)researching["totalSeconds"];
                long rem = f - now; if (rem < 0) rem = 0;
                float frac = total > 0 ? Mathf.Clamp01(1f - (float)rem / total) : 1f;
                GUI.Label(new Rect(x + 16, yy, w - 32, 20), "Forscht: " + (string)researching["name"] + "  —  " + TimeStr(rem), _small);
                var bar = new Rect(x + 16, yy + 22, w - 32, 8);
                GUI.color = new Color(1f, 1f, 1f, 0.16f); GUI.DrawTexture(bar, Texture2D.whiteTexture);
                GUI.color = Hex("6fcf6a"); GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * frac, bar.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
                if (GUI.Button(new Rect(x + 16, yy + 32, w - 32, 28), "Fertigstellen  " + SkipLabel(rem), _btn)) SpeedupOnline("research", -1);
                yy += 68;
            }

            foreach (var r in list)
            {
                string id = (string)r["id"], name = (string)r["name"];
                int lv = (int)r["level"], max = (int)r["maxLevel"], ul = (int)r["unlockLab"];
                bool unlocked = (bool)r["unlocked"], maxed = lv >= max;
                var rr = new Rect(x + 16, yy, w - 32, 40);
                if (!unlocked) GUI.Box(rr, "[gesperrt] " + name + "  — ab Labor " + ul, _btn);
                else if (maxed) GUI.Box(rr, name + "  Lv " + lv + "/" + max + " (MAX)", _btn);
                else if (busy) GUI.Box(rr, name + "  Lv " + lv + "  — Labor beschäftigt", _btn);
                else if (GUI.Button(rr, "Erforschen " + name + " Lv" + (lv + 1) + "   " + CostStr(r["nextCost"]) + " · " + TimeStr((int)r["nextSeconds"]), _btn))
                    ResearchOnline(id);
                GUI.Label(new Rect(x + 22, yy + 39, w - 40, 16), "<color=#9a9>" + (string)r["desc"] + "</color>", _small);
                yy += rowH;
            }
        }

        static string Pct(JToken v) => Mathf.RoundToInt((float)(double)v * 100f) + "%";

        void DrawBazaarPanel()
        {
            var offers = _serverState["bazaar"]; if (offers == null) return;
            int tokens = (int)_serverState["tokens"];
            float w = 480, x = Screen.width / 2f - w / 2f, y = 96, rowH = 52;
            int rows = 0; foreach (var _ in offers) rows++;
            float h = 92f + rows * rowH;
            _bazaarRect = new Rect(x, y, w, h);
            GUI.Box(_bazaarRect, GUIContent.none);
            GUI.Label(new Rect(x + 16, y + 12, w - 32, 26), "<b>Event-Bazaar</b>   <color=#c8a0ff>◆ " + tokens + " Tokens</color>   <color=#aaa>· täglich neu, kein Echtgeld</color>", _lbl);
            float yy = y + 48;
            foreach (var o in offers)
            {
                string id = (string)o["id"], name = (string)o["name"], desc = (string)o["desc"];
                int cost = (int)o["cost"];
                var rr = new Rect(x + 16, yy, w - 32, 40);
                if (tokens >= cost)
                { if (GUI.Button(rr, name + "    ◆ " + cost + " Tokens", _btn)) BuyOnline(id); }
                else
                    GUI.Box(rr, name + "    ◆ " + cost + " Tokens  (zu wenig)", _btn);
                GUI.Label(new Rect(x + 22, yy + 39, w - 40, 16), "<color=#9a9>" + desc + "</color>", _small);
                yy += rowH;
            }
        }

        // ── 3D-Weltkarte (LEWZ-Stil): dieselbe Iso-Welt, nur groß; Basen sind Gebäude drauf ──
        void EnterWorld()
        {
            if (_worldRoot == null) BuildWorld();
            _worldMode = true;
            _selected = null; if (_marker != null) _marker.SetActive(false);
            _combatMenu = _bazaar = _allianceMenu = _buildMenu = false; _worldSel = null;
            _savedPivot = _pivot; _savedSize = _cam.orthographicSize; _savedYaw = _yaw;
            if (_baseRoot != null) _baseRoot.gameObject.SetActive(false);
            _worldRoot.gameObject.SetActive(true);
            _pivot = Vector3.zero; _cam.orthographicSize = 34f; UpdateCamera();   // Start nah an der eigenen Basis (Mitte)
            _status = "Weltkarte – tippe ein Zombie-Nest an. Unten 'Zur Basis'.";
        }

        void ExitWorld()
        {
            _worldMode = false; _worldSel = null;
            if (_worldRoot != null) _worldRoot.gameObject.SetActive(false);
            if (_baseRoot != null) _baseRoot.gameObject.SetActive(true);
            _pivot = _savedPivot; _cam.orthographicSize = _savedSize; _yaw = _savedYaw; UpdateCamera();
            _status = "Zurück in der Basis.";
        }

        void BuildWorld()
        {
            _worldRoot = new GameObject("World").transform;
            const float S = 360f;   // Bodenfläche deckt die Kachelwelt (±WTR·WTILE ≈ ±168) ab
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "WorldGround"; Destroy(ground.GetComponent<Collider>());
            ground.transform.SetParent(_worldRoot, false);
            EnsureTextures();
            ground.transform.localScale = new Vector3(S, 0.4f, S);
            ground.transform.position = new Vector3(0f, -0.2f, 0f);
            ApplyTex(ground, _grassTex, S / 7f, S / 7f);
            var lineCol = Hex("55603f");
            for (int g = -WTR; g <= WTR + 1; g++)   // Kachelgitter (Boundaries bei g*WTILE)
            {
                MakeWorldLine(new Vector3(g * WTILE, 0.02f, 0f), new Vector3(0.08f, 0.02f, S), lineCol);
                MakeWorldLine(new Vector3(0f, 0.02f, g * WTILE), new Vector3(S, 0.02f, 0.08f), lineCol);
            }
            var rng = new System.Random(4242);
            _wocc.Clear();
            WMark(-1, -1, 2, 2);   // eigene Basis belegt die 2×2-Mitte
            MakeWorldBase(new Vector3(0f, 0f, 0f), "Deine Basis", Hex("2f8f8a"), WorldNode.Kind.YourBase, 0, WTILE * 2f * 0.82f / 4f);
            for (int k = 0; k < 320; k++) if (WorldPlace(rng, 2, 2, out var p, out var sc)) MakeWorldBase(p, "Überlebende", Hex("6a5a44"), WorldNode.Kind.Npc, 1 + rng.Next(20), sc);
            for (int k = 0; k < 380; k++) if (WorldPlace(rng, 1, 1, out var p, out var sc)) MakeZombieNest(p, 1 + rng.Next(8), sc);
            for (int rt = 0; rt < 4; rt++)
                for (int k = 0; k < 45; k++) if (WorldPlace(rng, 1, 1, out var p, out var sc)) MakeResourceField(p, 1 + rng.Next(3), rt, sc);
            var wgrass = new GameObject("WorldGrass").transform; wgrass.SetParent(_worldRoot, false);
            MakeGrass(wgrass, -S / 2f + 6f, S / 2f - 6f, -S / 2f + 6f, S / 2f - 6f, 400, new System.Random(88));
            _worldRoot.gameObject.SetActive(false);
        }

        // ── Kachel-Belegung (verhindert Überlappungen; snappt aufs Raster) ──
        static long WKey(int ti, int tj) => ((long)(ti + 1000)) * 100000L + (tj + 1000);
        bool WFree(int ti, int tj, int fw, int fh)
        {
            for (int a = 0; a < fw; a++) for (int b = 0; b < fh; b++) if (_wocc.Contains(WKey(ti + a, tj + b))) return false;
            return true;
        }
        void WMark(int ti, int tj, int fw, int fh)
        {
            for (int a = 0; a < fw; a++) for (int b = 0; b < fh; b++) _wocc.Add(WKey(ti + a, tj + b));
        }
        // Sucht einen freien fw×fh-Kachelblock, belegt ihn und liefert die Weltmitte + Skalierung fürs Footprint.
        bool WorldPlace(System.Random rng, int fw, int fh, out Vector3 center, out float scale)
        {
            for (int t = 0; t < 300; t++)
            {
                int ti = rng.Next(-WTR, WTR - fw + 1);
                int tj = rng.Next(-WTR, WTR - fh + 1);
                if (Mathf.Abs(ti + fw * 0.5f) < 1.5f && Mathf.Abs(tj + fh * 0.5f) < 1.5f) continue;   // Mitte für die eigene Basis frei
                if (!WFree(ti, tj, fw, fh)) continue;
                WMark(ti, tj, fw, fh);
                center = new Vector3((ti + fw * 0.5f) * WTILE, 0f, (tj + fh * 0.5f) * WTILE);
                scale = fw * WTILE * 0.82f / 4f;   // Footprint-füllende Skalierung (Basis-Visual ~4f)
                return true;
            }
            center = Vector3.zero; scale = 1f; return false;
        }

        Vector3 FindZombiePos(int level)
        {
            foreach (var n in _worldNodes) if (n != null && n.Type == WorldNode.Kind.Zombie && n.Level == level) return n.transform.position;
            foreach (var n in _worldNodes) if (n != null && n.Type == WorldNode.Kind.Zombie) return n.transform.position;
            return new Vector3(32f, 0f, 32f);
        }

        void BuildMarchVisual()
        {
            _marchRoot = new GameObject("March").transform;
            _marchRoot.SetParent(_worldRoot, false);
            var lgo = new GameObject("MarchLine"); lgo.transform.SetParent(_marchRoot, false);
            _marchLine = lgo.AddComponent<LineRenderer>();
            var sh = Shader.Find("Sprites/Default"); if (sh == null) sh = Shader.Find("Unlit/Color");
            _marchLine.material = new Material(sh);
            _marchLine.widthMultiplier = 0.35f;
            _marchLine.numCapVertices = 4;
            _marchLine.startColor = _marchLine.endColor = Hex("36c9c0");
            _marchLine.positionCount = 2;
            _marchUnits.Clear();
            for (int i = 0; i < 6; i++)
            {
                var u = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                Destroy(u.GetComponent<Collider>());
                u.transform.SetParent(_marchRoot, false);
                u.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                SetColor(u, Hex("d8e0ea"));
                _marchUnits.Add(u.transform);
            }
        }

        // Zeichnet während einer Expedition eine Linie Basis→Ziel und lässt Einheiten zeitsynchron laufen.
        void UpdateMarch()
        {
            var exp = _serverState != null ? _serverState["expedition"] : null;
            bool active = _worldMode && exp != null && exp.Type != JTokenType.Null;
            if (!active) { if (_marchRoot != null) { Destroy(_marchRoot.gameObject); _marchRoot = null; } return; }
            if (_worldRoot == null) return;
            if (_expTargetPos == Vector3.zero) _expTargetPos = FindZombiePos((int)exp["level"]);
            if (_marchRoot == null) BuildMarchVisual();

            Vector3 baseP = new Vector3(0f, 0.6f, 0f);
            Vector3 tgt = new Vector3(_expTargetPos.x, 0.6f, _expTargetPos.z);
            _marchLine.SetPosition(0, baseP);
            _marchLine.SetPosition(1, tgt);

            long now = UtcNow();
            long arrive = (long)exp["arriveUnix"], ret = (long)exp["returnUnix"];
            long march = System.Math.Max(1, ret - arrive);
            string ph = (string)exp["phase"];
            Vector3 from, to; float t;
            if (ph == "outbound") { long depart = arrive - march; t = Mathf.Clamp01((now - depart) / (float)march); from = baseP; to = tgt; }
            else { t = Mathf.Clamp01((now - arrive) / (float)march); from = tgt; to = baseP; }

            Vector3 dir = tgt - baseP; dir.y = 0f; dir = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.forward;
            Vector3 perp = Vector3.Cross(dir, Vector3.up);
            for (int i = 0; i < _marchUnits.Count; i++)
            {
                float tt = Mathf.Clamp01(t - i * 0.03f);
                _marchUnits[i].position = Vector3.Lerp(from, to, tt) + perp * ((i - 2.5f) * 0.5f);
                _marchUnits[i].rotation = Quaternion.LookRotation(ph == "outbound" ? dir : -dir);
            }
        }

        void MakeWorldLine(Vector3 pos, Vector3 scale, Color c)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(q.GetComponent<Collider>()); q.transform.SetParent(_worldRoot, false);
            q.transform.position = pos; q.transform.localScale = scale; SetColor(q, c);
        }

        // Eine Basis auf der Weltkarte = kleines befestigtes Gebäude (klickbar).
        void MakeWorldBase(Vector3 pos, string label, Color col, WorldNode.Kind kind, int level, float scale = 1f)
        {
            var root = new GameObject("W_" + kind).transform;
            root.SetParent(_worldRoot, false); root.position = pos; root.localScale = Vector3.one * scale;
            Kid(root, new Vector3(0f, 0.15f, 0f), new Vector3(4f, 0.3f, 4f), Hex("454b38"), PrimitiveType.Cube);
            Color wall = Hex("5a5f48");
            Kid(root, new Vector3(0f, 0.5f, 1.9f), new Vector3(4f, 1f, 0.25f), wall, PrimitiveType.Cube);
            Kid(root, new Vector3(0f, 0.5f, -1.9f), new Vector3(4f, 1f, 0.25f), wall, PrimitiveType.Cube);
            Kid(root, new Vector3(1.9f, 0.5f, 0f), new Vector3(0.25f, 1f, 4f), wall, PrimitiveType.Cube);
            Kid(root, new Vector3(-1.9f, 0.5f, 0f), new Vector3(0.25f, 1f, 4f), wall, PrimitiveType.Cube);
            Kid(root, new Vector3(0f, 1.1f, 0f), new Vector3(2f, 1.8f, 2f), col, PrimitiveType.Cube);
            Kid(root, new Vector3(0f, 2.1f, 0f), new Vector3(1.1f, 0.6f, 1.1f), col, PrimitiveType.Cube);
            Kid(root, new Vector3(1.3f, 1.4f, 1.3f), new Vector3(0.08f, 2.8f, 0.08f), Hex("2a2c22"), PrimitiveType.Cube);
            Color beacon = kind == WorldNode.Kind.YourBase ? Hex("36c9c0") : Hex("e0a24a");
            Glow(Kid(root, new Vector3(1.3f, 2.9f, 1.3f), new Vector3(0.22f, 0.22f, 0.22f), beacon, PrimitiveType.Sphere), beacon, 3f);   // Leuchtbake
            Kid(root, new Vector3(1.65f, 2.5f, 1.3f), new Vector3(0.6f, 0.4f, 0.04f), kind == WorldNode.Kind.YourBase ? Hex("3a8f8a") : Hex("8a5a44"), PrimitiveType.Cube);
            // erleuchtete Fenster
            Glow(Kid(root, new Vector3(0f, 1.1f, 1.01f), new Vector3(1.6f, 0.9f, 0.04f), Hex("ffd98a"), PrimitiveType.Cube), Hex("ffd98a"), 1.6f);
            AddNode(root, kind, level, label, new Vector3(4.5f, 3.5f, 4.5f));
        }

        void MakeZombieNest(Vector3 pos, int level, float scale = 1f)
        {
            var root = new GameObject("W_Zombie").transform;
            root.SetParent(_worldRoot, false); root.position = pos; root.localScale = Vector3.one * scale;
            Kid(root, new Vector3(0f, 0.4f, 0f), new Vector3(3f, 0.8f, 3f), Hex("3a2f2a"), PrimitiveType.Cube);
            Kid(root, new Vector3(0f, 1.1f, 0f), new Vector3(1.6f, 1.4f, 1.6f), Hex("5a2f2f"), PrimitiveType.Cube);
            for (int s = 0; s < 4; s++)
            {
                float a = s * 1.57f;
                var spike = Kid(root, new Vector3(Mathf.Cos(a) * 0.9f, 1.4f, Mathf.Sin(a) * 0.9f), new Vector3(0.18f, 1.2f, 0.18f), Hex("2a1f1a"), PrimitiveType.Cube);
                spike.transform.localRotation = Quaternion.Euler(20f, a * Mathf.Rad2Deg, 0f);
            }
            Glow(Kid(root, new Vector3(0f, 1.9f, 0f), new Vector3(0.5f, 0.5f, 0.5f), Hex("ff4a32"), PrimitiveType.Sphere), Hex("ff4a32"), 3f);
            var zl = new GameObject("ZLight"); zl.transform.SetParent(root, false); zl.transform.localPosition = new Vector3(0f, 1.9f, 0f);
            var zli = zl.AddComponent<Light>(); zli.color = Hex("ff5a3a"); zli.range = 6f; zli.intensity = 2.2f;
            AddNode(root, WorldNode.Kind.Zombie, level, "Zombie-Nest", new Vector3(3.4f, 3f, 3.4f));
        }

        static readonly string[] ResFieldName = { "Nahrung", "Material", "Stahl", "Treibstoff" };

        // resType: 0 Nahrung (Getreide), 1 Material (Baumstämme), 2 Stahl (Erzkristalle), 3 Treibstoff (Öl-Fässer).
        void MakeResourceField(Vector3 pos, int tier, int resType, float scale = 1f)
        {
            var root = new GameObject("W_Res_" + ResFieldName[resType]).transform;
            root.SetParent(_worldRoot, false); root.position = pos; root.localScale = Vector3.one * scale;
            Color ground = resType == 0 ? Hex("4a6a30") : resType == 1 ? Hex("5a5230") : resType == 2 ? Hex("47525c") : Hex("52463a");
            Kid(root, new Vector3(0f, 0.1f, 0f), new Vector3(3.6f, 0.2f, 3.6f), ground, PrimitiveType.Cube);
            var rng = new System.Random(tier * 11 + resType * 7 + 1);
            for (int s = 0; s < 7; s++)
            {
                float x = ((float)rng.NextDouble() - 0.5f) * 2.6f, z = ((float)rng.NextDouble() - 0.5f) * 2.6f;
                if (resType == 0)   // Getreidebüschel
                    Kid(root, new Vector3(x, 0.5f, z), new Vector3(0.16f, 0.8f, 0.16f), Hex("c9b34a"), PrimitiveType.Cube);
                else if (resType == 1)   // Baumstämme (liegend)
                {
                    var log = Kid(root, new Vector3(x, 0.22f, z), new Vector3(0.9f, 0.28f, 0.28f), Hex("6a4a30"), PrimitiveType.Cylinder);
                    log.transform.localRotation = Quaternion.Euler(0f, (float)rng.NextDouble() * 180f, 90f);
                }
                else if (resType == 2)   // Erzkristalle
                {
                    var cr = Kid(root, new Vector3(x, 0.5f, z), new Vector3(0.3f, 0.9f, 0.3f), Hex("9fb4c4"), PrimitiveType.Cube);
                    cr.transform.localRotation = Quaternion.Euler(15f, (float)rng.NextDouble() * 90f, 15f);
                    Glow(cr, Hex("bcd4e4"), 0.6f);
                }
                else   // Öl-Fässer
                    MakeBarrel(root, new Vector3(x, 0.2f, z), Hex("c86a2e"));
            }
            AddNode(root, WorldNode.Kind.Resource, tier, "Feld: " + ResFieldName[resType], new Vector3(3.8f, 2f, 3.8f));
            root.GetComponent<WorldNode>().ResType = resType;
        }

        void AddNode(Transform root, WorldNode.Kind kind, int level, string label, Vector3 colSize)
        {
            var bc = root.gameObject.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, colSize.y / 2f, 0f);
            bc.size = colSize;
            var n = root.gameObject.AddComponent<WorldNode>();
            n.Type = kind; n.Level = level; n.Label = label;
            _worldNodes.Add(n);
            n.Anchor = root.position + Vector3.up * (colSize.y * 0.92f);   // Name über dem Spot
            Color banner = kind == WorldNode.Kind.Zombie ? Hex("ff4a32")
                         : kind == WorldNode.Kind.Resource ? Hex("5fbf4a")
                         : kind == WorldNode.Kind.YourBase ? Hex("36c9c0") : Hex("e0a24a");
            Vector3 corner = root.position + new Vector3(-1.7f, 0f, -1.7f);   // stets gleiche Ecke
            n.FlagAnchor = MakeLevelFlag(root, corner, banner, 2.2f);
        }

        // Schwebende Labels + Aktionspanel im Weltmodus.
        void DrawWorldOverlay()
        {
            foreach (var n in _worldNodes)
            {
                if (n == null || UiModalOpen) continue;   // bei offenem Panel keine schwebenden Labels (kein Durchbluten)
                // Typ-Name über dem Spot.
                Vector3 sp = _cam.WorldToScreenPoint(n.Anchor);
                if (sp.z > 0f)
                {
                    float cx = sp.x, cy = Screen.height - sp.y;
                    string col = n.Type == WorldNode.Kind.YourBase ? "8fe0dc" : n.Type == WorldNode.Kind.Zombie ? "ff9a8a" : n.Type == WorldNode.Kind.Resource ? "aee08a" : "e6cfa0";
                    var r = new Rect(cx - 80f, cy - 20f, 160f, 22f);
                    GUI.color = new Color(0f, 0f, 0f, 0.5f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
                    GUI.Label(r, "<color=#" + col + ">" + n.Label + "</color>", _plateLbl);
                }
                // Level/Tier auf der Eck-Flagge – SCHWARZ auf heller Plakette.
                if (n.Level > 0)
                {
                    Vector3 fp = _cam.WorldToScreenPoint(n.FlagAnchor);
                    if (fp.z > 0f)
                    {
                        string pre = n.Type == WorldNode.Kind.Resource ? "T" : n.Type == WorldNode.Kind.Zombie ? "L" : "";
                        DrawFlagNum(fp.x, Screen.height - fp.y - 18f, pre + n.Level);
                    }
                }
            }
            if (_worldSel != null)
            {
                float w = 380, x = Screen.width / 2f - w / 2f, y = Screen.height - 240;
                _worldActionRect = new Rect(x, y, w, 120);
                GUI.Box(_worldActionRect, GUIContent.none);
                GUI.Label(new Rect(x + 16, y + 12, w - 32, 26), "<b>" + _worldSel.Label + "</b>", _lbl);
                if (_worldSel.Type == WorldNode.Kind.Zombie)
                {
                    int armyMight = (int)_serverState["army"]["might"];
                    int nestMight = ZombieMightForLevel(_worldSel.Level);
                    bool strong = armyMight >= nestMight;
                    GUI.Label(new Rect(x + 16, y + 40, w - 32, 22), "Deine Stärke <b>" + armyMight + "</b>  vs  Nest <b>" + nestMight + "</b>   " + (strong ? "<color=#8fd46a>stark genug</color>" : "<color=#e0857a>zu schwach?</color>"), _small);
                    if (ExpeditionActive())
                        GUI.Box(new Rect(x + 16, y + 66, w - 32, 40), "Armee unterwegs …", _btn);
                    else if (GUI.Button(new Rect(x + 16, y + 66, w - 32, 40), "Armee entsenden", _btn))
                        AttackOnline(_worldSel.Level);
                }
                else if (_worldSel.Type == WorldNode.Kind.YourBase)
                {
                    if (GUI.Button(new Rect(x + 16, y + 46, w - 32, 40), "Zur Basis", _btn)) ExitWorld();
                }
                else if (_worldSel.Type == WorldNode.Kind.Resource)
                {
                    GUI.Label(new Rect(x + 16, y + 40, w - 32, 22), "<color=#9a9>Truppen sammeln (Fahrzeuge tragen am meisten). Tier " + _worldSel.Level + "</color>", _small);
                    if (ExpeditionActive())
                        GUI.Box(new Rect(x + 16, y + 66, w - 32, 40), "Armee unterwegs …", _btn);
                    else if (GUI.Button(new Rect(x + 16, y + 66, w - 32, 40), "Truppen sammeln schicken", _btn))
                        GatherOnline(_worldSel.ResType, _worldSel.Level);
                }
                else if (_worldSel.Type == WorldNode.Kind.Npc)
                {
                    int armyMight = (int)_serverState["army"]["might"];
                    int baseMight = NpcBaseMightForLevel(_worldSel.Level);
                    bool strong = armyMight >= baseMight;
                    GUI.Label(new Rect(x + 16, y + 40, w - 32, 22), "Deine Stärke <b>" + armyMight + "</b>  vs  Basis <b>" + baseMight + "</b>   " + (strong ? "<color=#8fd46a>stark genug</color>" : "<color=#e0857a>zu schwach?</color>"), _small);
                    if (ExpeditionActive())
                        GUI.Box(new Rect(x + 16, y + 66, w - 32, 40), "Armee unterwegs …", _btn);
                    else if (GUI.Button(new Rect(x + 16, y + 66, w - 32, 40), "Basis raiden (Beute + Gold)", _btn))
                        AttackOnline(_worldSel.Level, "base");
                }
                else
                    GUI.Label(new Rect(x + 16, y + 50, w - 32, 40), "<color=#9a9>Späherbericht.</color>", _small);
            }
        }

        void DrawCombatPanel()
        {
            var zl = _serverState["zombies"]; if (zl == null) return;
            var army = _serverState["army"];
            float w = 480, x = Screen.width / 2f - w / 2f, y = 96, rowH = 44;
            int rows = 0; foreach (var _ in zl) rows++;
            float h = 92f + rows * rowH;
            _combatRect = new Rect(x, y, w, h);
            GUI.Box(_combatRect, GUIContent.none);
            int armyMight = (int)army["might"];
            GUI.Label(new Rect(x + 16, y + 12, w - 32, 26), "<b>Zombie-Nester angreifen</b>   <color=#aaa>· Deine Stärke</color> <b>" + armyMight + "</b>", _lbl);
            float yy = y + 48;
            foreach (var z in zl)
            {
                int lv = (int)z["level"], cnt = (int)z["count"], mgt = (int)z["might"];
                bool strong = armyMight >= mgt;
                var rr = new Rect(x + 16, yy, w - 32, 38);
                string info = "L" + lv + "   " + cnt + " Tanks · Stärke " + mgt + "   " + (strong ? "<color=#8fd46a>✓</color>" : "<color=#e0857a>✗</color>") + "   Beute " + CostStr(z["loot"]);
                if (ExpeditionActive())
                    GUI.Box(rr, "L" + lv + "  — Armee unterwegs", _btn);
                else if (GUI.Button(rr, info, _btn))
                    AttackOnline(lv);
                yy += rowH;
            }
        }

        void DrawHospitalPanel()
        {
            var wnd = _serverState["wounded"]; if (wnd == null) return;
            int inf = (int)wnd["Infantry"], sho = (int)wnd["Shooter"], veh = (int)wnd["Vehicle"];
            int total = inf + sho + veh, cap = (int)_serverState["hospitalCapacity"];
            float w = 400, x = 20, y = 108;
            _hospitalRect = new Rect(x, y, w, 150);
            GUI.Box(_hospitalRect, GUIContent.none);
            GUI.Label(new Rect(x + 16, y + 12, w - 32, 26), "<b>Lazarett</b>   <color=#aaa>· " + total + "/" + cap + " Verwundete</color>", _lbl);
            GUI.Label(new Rect(x + 16, y + 46, w - 32, 22), "Miliz " + inf + "    Schützen " + sho + "    Fahrzeug " + veh, _small);
            if (total > 0)
            { if (GUI.Button(new Rect(x + 16, y + 78, w - 32, 44), "Alle heilen (50 % der Ausbildungskosten)", _btn)) HealOnline(); }
            else
                GUI.Box(new Rect(x + 16, y + 78, w - 32, 44), "Keine Verwundeten", _btn);
        }

        Rect _barracksRect;
        float _trainFrac = 1f;   // gewählte Ausbildungsmenge (Anteil der Kapazität)
        int _trainTier = 0;      // gewähltes Tier (0 = Max/aktuell)
        static bool IsTroopBuilding(string t) => t == "Barracks" || t == "ShootingRange" || t == "VehicleDepot";

        void DrawTrainPanel(string buildingType)
        {
            var trainable = _serverState["trainable"];
            if (trainable == null) return;
            // Passenden Truppen-Eintrag zu diesem Gebäude finden.
            JToken tk = null;
            foreach (var t in trainable) if ((string)t["building"] == buildingType) { tk = t; break; }
            if (tk == null) return;

            var training = _serverState["training"];
            bool busy = training != null && training.Type != JTokenType.Null;
            long now = UtcNow();

            bool unlocked = (bool)tk["unlocked"];
            int blvl = (int)tk["buildingLevel"], tier = (int)tk["tier"], maxTier = (int)tk["maxTier"];
            int cap = (int)tk["trainCap"];
            int atk = (int)tk["atk"], df = (int)tk["def"], hp = (int)tk["hp"], carry = (int)tk["carry"];
            string name = (string)tk["name"], type = (string)tk["type"];
            int promotable = tk["promotable"] != null ? (int)tk["promotable"] : 0;

            float w = 460, x = 20, y = 108;
            float h = 50f + (busy ? 74f : 0f) + (unlocked ? 226f + (promotable > 0 ? 44f : 0f) : 52f);
            _barracksRect = new Rect(x, y, w, h);
            GUI.Box(_barracksRect, GUIContent.none);
            GUI.Label(new Rect(x + 16, y + 12, w - 32, 26), "<b>" + Name(buildingType) + "</b>  Lv " + blvl + "   <color=#aaa>· Kapazität " + cap + "/Charge</color>", _lbl);

            float yy = y + 46;
            if (busy)
            {
                long f = (long)training["finishUnix"]; int total = (int)training["totalSeconds"];
                long rem = f - now; if (rem < 0) rem = 0;
                float frac = total > 0 ? Mathf.Clamp01(1f - (float)rem / total) : 1f;
                GUI.Label(new Rect(x + 16, yy, w - 32, 20), "Bildet aus: " + (string)training["name"] + " ×" + (int)training["count"] + "  —  " + TimeStr(rem), _small);
                var bar = new Rect(x + 16, yy + 22, w - 32, 8);
                GUI.color = new Color(1f, 1f, 1f, 0.16f); GUI.DrawTexture(bar, Texture2D.whiteTexture);
                GUI.color = Hex("6fcf6a"); GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * frac, bar.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
                if (GUI.Button(new Rect(x + 16, yy + 32, w - 32, 28), "Fertigstellen  " + SkipLabel(rem), _btn)) SpeedupOnline("train", -1);
                yy += 74;
            }

            if (!unlocked)
            {
                GUI.Box(new Rect(x + 16, yy, w - 32, 44), "[gesperrt] " + Name(buildingType) + " bauen/leveln, um " + name + " freizuschalten.", _btn);
                return;
            }

            // Effektiv gewähltes Tier (Standard = aktuelles Max). tiers[] liefert Freischalt-Status + Werte je Tier.
            var tiers = tk["tiers"];
            int selTier = (_trainTier >= 1 && _trainTier <= tier) ? _trainTier : tier;
            JToken td = null; if (tiers != null) foreach (var t in tiers) if ((int)t["tier"] == selTier) { td = t; break; }
            int sAtk = td != null ? (int)td["atk"] : atk, sDef = td != null ? (int)td["def"] : df, sHp = td != null ? (int)td["hp"] : hp, sCarry = td != null ? (int)td["carry"] : carry;
            JToken sCost = td != null ? td["costPerUnit"] : tk["costPerUnit"];

            GUI.Label(new Rect(x + 16, yy, w - 32, 20), "<b>" + name + " T" + selTier + "</b>   <color=#9a9>freigeschaltet bis T" + tier + "/" + maxTier + " · nächster Tier alle 3 Level</color>", _small);

            // Tier-Reihe T1–T10 (freigeschaltete wählbar, gesperrte ausgegraut).
            float tw = (w - 32 - 9 * 4) / 10f;
            for (int t = 1; t <= 10; t++)
            {
                var trect = new Rect(x + 16 + (t - 1) * (tw + 4), yy + 24, tw, 28);
                bool ok = t <= tier;
                if (t == selTier) GUI.Label(trect, "<b><color=#e0bc5a>T" + t + "</color></b>", _chip);
                else if (ok) { if (GUI.Button(trect, "T" + t, _btn)) _trainTier = t; }
                else GUI.Label(trect, "<color=#5a5a52>T" + t + "</color>", _chip);
            }

            GUI.Label(new Rect(x + 16, yy + 58, w - 32, 18), "<color=#9a9>ATK " + sAtk + " · DEF " + sDef + " · HP " + sHp + " · Traglast " + sCarry + " · " + CostStr(sCost) + "/Stk</color>", _small);

            // Mengenauswahl (¼ / ½ / ¾ / Max der Kapazität).
            GUI.Label(new Rect(x + 16, yy + 80, 60, 22), "<color=#9a9>Menge</color>", _small);
            float[] fr = { 0.25f, 0.5f, 0.75f, 1f };
            float qw = (w - 32 - 3 * 6) / 4f;
            for (int k = 0; k < 4; k++)
            {
                var qrect = new Rect(x + 16 + k * (qw + 6), yy + 100, qw, 30);
                bool sel = Mathf.Abs(_trainFrac - fr[k]) < 0.01f;
                string ql = (fr[k] >= 1f ? "Max" : Mathf.Max(1, Mathf.RoundToInt(cap * fr[k])).ToString());
                if (GUI.Button(qrect, sel ? "<b><color=#e0bc5a>" + ql + "</color></b>" : ql, _btn)) _trainFrac = fr[k];
            }
            int qty = Mathf.Clamp(Mathf.RoundToInt(cap * _trainFrac), 1, cap);
            var rr = new Rect(x + 16, yy + 136, w - 32, 42);
            if (busy) GUI.Box(rr, name + "  — Gebäude beschäftigt", _btn);
            else if (GUI.Button(rr, "Ausbilden ×" + qty + "   (" + name + " T" + selTier + ")", _btn)) TrainOnline(type, qty, selTier);

            // Beförderung: ältere Truppen dieser Klasse auf das aktuelle Max-Tier hochstufen (Delta-Kosten).
            if (promotable > 0)
            {
                var pr = new Rect(x + 16, yy + 184, w - 32, 34);
                if (GUI.Button(pr, "+ " + promotable + " Truppen auf T" + tier + " befördern   " + CostStr(tk["promoteCost"]), _btn))
                    PromoteTroops(type);
            }
        }

        void DrawBuildMenu()
        {
            float mw = 440, mx = Screen.width / 2f - mw / 2f, my = 70;
            // Online: Server-Liste (freigeschaltete Gebäude + Tutorial). Offline: einfache Ressourcen-Liste.
            var list = (_serverState != null) ? _serverState["buildable"] : null;
            if (list == null)
            {
                float ow = 320, ox = Screen.width / 2f - 160, oy = Screen.height / 2f - 150;
                _buildMenuRect = new Rect(ox, oy, ow, 300);
                GUI.Box(_buildMenuRect, GUIContent.none);
                GUI.Label(new Rect(ox + 16, oy + 12, ow - 32, 28), "<b>Bauen auf (" + _bi + "," + _bj + ")</b>", _lbl);
                for (int k = 0; k < Buildable.Length; k++)
                    if (GUI.Button(new Rect(ox + 16, oy + 50 + k * 48, ow - 32, 42), Name(Buildable[k]) + "  (2×2)", _btn))
                        TryPlace(Buildable[k], _bi, _bj);
                if (GUI.Button(new Rect(ox + 16, oy + 50 + Buildable.Length * 48, ow - 32, 40), "Abbrechen", _btn))
                    _buildMenu = false;
                return;
            }

            int rows = 0;
            foreach (var b in list) if ((string)b["type"] != "Headquarters") rows++;
            float rowH = 52f, mh = 52f + rows * rowH + 50f;
            _buildMenuRect = new Rect(mx, my, mw, mh);
            GUI.Box(_buildMenuRect, GUIContent.none);
            GUI.Label(new Rect(mx + 16, my + 12, mw - 32, 28), "<b>Bauen auf Kachel (" + _bi + "," + _bj + ")</b>", _lbl);

            float y = my + 48;
            foreach (var b in list)
            {
                string type = (string)b["type"];
                if (type == "Headquarters") continue;
                string name = (string)b["name"];
                int w = (int)b["w"], h = (int)b["h"], unlockHq = (int)b["unlockHq"];
                bool unlocked = (bool)b["unlocked"], built = (bool)b["alreadyBuilt"], multiple = (bool)b["multiple"];
                int count = (int)b["count"], limit = (int)b["limit"];
                bool atLimit = multiple && count >= limit;
                var rr = new Rect(mx + 16, y, mw - 32, 42);

                if (built)
                    GUI.Box(rr, name + "  " + w + "×" + h + "   — bereits gebaut", _btn);
                else if (!unlocked)
                    GUI.Box(rr, "[gesperrt]  " + name + "   — ab HQ " + unlockHq, _btn);
                else if (atLimit)
                    GUI.Box(rr, name + "   — Limit " + count + "/" + limit + " (HQ ausbauen)", _btn);
                else if (GUI.Button(rr, name + "  " + w + "×" + h + "    " + CostStr(b["cost"]) + " · " + TimeStr((int)b["seconds"]), _btn))
                { ConstructOnline(type, _bi, _bj); }

                GUI.Label(new Rect(mx + 22, y + 40, mw - 40, 16), "<color=#9a9>" + (string)b["desc"] + "</color>", _small);
                y += rowH;
            }
            if (GUI.Button(new Rect(mx + 16, y + 4, mw - 32, 38), "Abbrechen", _btn))
                _buildMenu = false;
        }

        static string Name(string t) => t switch
        {
            "Headquarters" => "Kommandozentrale",
            "ResearchLab" => "Labor",
            "Barracks" => "Kaserne",
            "ShootingRange" => "Schießstand",
            "VehicleDepot" => "Fahrzeugdepot",
            "Hospital" => "Lazarett",
            "Warehouse" => "Lager",
            "Embassy" => "Botschaft",
            "Wall" => "Mauer",
            "Farm" => "Farm",
            "Sawmill" => "Sägewerk",
            "SteelMill" => "Stahlwerk",
            "Refinery" => "Raffinerie",
            "House" => "Wohnhaus",
            _ => t
        };

        string ResLine()
        {
            if (_online && _serverState != null)
            {
                var r = _serverState["resources"];
                return Seg("Nahrung", "8fd46a", r["food"]) + Seg("Material", "c8a06a", r["wood"])
                     + Seg("Stahl", "aab4bd", r["steel"]) + Seg("Treibstoff", "d9a24a", r["fuel"])
                     + Seg("Gold", "e6c74e", r["gold"])
                     + "<size=20><color=#c8a0ff>◆</color></size> <b>" + (int)_serverState["tokens"] + "</b> <size=14><color=#9aa4b0>Tokens</color></size>"
                     + "   <color=#3a4150>|</color>   <size=20><color=#e0857a>X</color></size> <b>" + (int)_serverState["power"] + "</b> <size=14><color=#9aa4b0>Macht</color></size>";
            }
            return "<color=#9aa4b0>verbinde mit Server …</color>";
        }

        static string Seg(string label, string hex, JToken val)
            => "<size=22><color=#" + hex + ">●</color></size> <b>" + ((double)val).ToString("0") + "</b> <size=14><color=#9aa4b0>" + label + "</color></size>    ";

        JToken SelectedServer()
        {
            if (_serverState == null || _selected == null) return null;
            foreach (var b in _serverState["buildings"]) if ((int)b["id"] == _selected.ServerId) return b;
            return null;
        }

        static string CostStr(JToken c)
        {
            string s = "";
            s += Cost1("Nahrung", "8fd46a", c["food"]); s += Cost1("Material", "c8a06a", c["wood"]);
            s += Cost1("Stahl", "aab4bd", c["steel"]); s += Cost1("Treibstoff", "d9a24a", c["fuel"]);
            s += Cost1("Gold", "e6c74e", c["gold"]);
            return s.Length == 0 ? "—" : s.TrimEnd();
        }

        static string Cost1(string label, string hex, JToken val)
        {
            int v = (int)val;
            return v <= 0 ? "" : "<color=#" + hex + ">●</color>" + v + " ";
        }

        static string TimeStr(long s)
        {
            if (s >= 3600) return (s / 3600) + "h " + ((s % 3600) / 60) + "m";
            if (s >= 60) return (s / 60) + "m " + (s % 60).ToString("00") + "s";
            return s + "s";
        }

        // Level-Zahl direkt auf der Flagge; bei Bau grünes Zielniveau + Mini-Fortschrittsbalken.
        // Level-Zahl direkt auf dem (hellen) Flaggen-Banner: schwarze Ziffer, skaliert mit Zoom (wie das 3D-Objekt).
        void DrawFlagNum(float cx, float cy, string txt)
        {
            int fs = Mathf.Clamp(Mathf.RoundToInt(0.21f * Screen.height / Mathf.Max(1f, _cam.orthographicSize)), 7, 42);
            var lr = new Rect(cx - 32f, cy - fs, 64f, fs * 2f);
            GUI.Label(lr, "<size=" + fs + "><b><color=#141414>" + txt + "</color></b></size>", _plateLbl);
        }

        void DrawNameplates()
        {
            if (_worldMode || UiModalOpen) return;   // im Weltmodus / bei offenem Panel keine Basis-Chips
            long now = UtcNow();
            foreach (var t in _tags)
            {
                if (t == null || t.Type == "Wall") continue;
                Vector3 sp = _cam.WorldToScreenPoint(t.FlagAnchor);
                if (sp.z <= 0f) continue;
                float cx = sp.x, cy = Screen.height - sp.y;
                bool building = t.FinishUnix > now;

                DrawFlagNum(cx, cy, building ? (t.Level + 1).ToString() : t.Level.ToString());

                if (building)
                {
                    long rem = t.FinishUnix - now; if (rem < 0) rem = 0;
                    float frac = t.BuildSeconds > 0 ? Mathf.Clamp01(1f - (float)rem / t.BuildSeconds) : 1f;
                    var bar = new Rect(cx - 24f, cy + 14f, 48f, 6f);
                    GUI.color = new Color(0f, 0f, 0f, 0.5f); GUI.DrawTexture(bar, Texture2D.whiteTexture);
                    GUI.color = Hex("6fcf6a"); GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * frac, bar.height), Texture2D.whiteTexture);
                    GUI.color = Color.white;
                }
            }
        }

        // ── Helfer ───────────────────────────────────────────────────────────────
        static void SetColor(GameObject go, Color c)
        {
            var m = go.GetComponent<Renderer>().material;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }

        // Prozedurale, gekachelte Boden-Textur (leichte Fleckung – wirkt wie Gras/Erde).
        static Texture2D NoiseTex(int size, Color a, Color b, int seed)
        {
            var t = new Texture2D(size, size) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Repeat };
            float off = seed * 0.37f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.18f + off, y * 0.18f + off);
                    float n2 = Mathf.PerlinNoise(x * 0.6f + off, y * 0.6f + off) * 0.35f;
                    t.SetPixel(x, y, Color.Lerp(a, b, Mathf.Clamp01(n * 0.7f + n2)));
                }
            t.Apply();
            return t;
        }

        static void ApplyTex(GameObject go, Texture2D tex, float tx, float ty)
        {
            var m = go.GetComponent<Renderer>().material;
            m.mainTexture = tex; m.mainTextureScale = new Vector2(tx, ty);
            if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", tex); m.SetTextureScale("_BaseMap", new Vector2(tx, ty)); }
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
            if (m.HasProperty("_Color")) m.SetColor("_Color", Color.white);
        }

        // Animierte Grashalme: streut dünne Halme, die im Wind schwanken (Update).
        void MakeGrass(Transform parent, float x0, float x1, float z0, float z1, int count, System.Random rng)
        {
            for (int k = 0; k < count; k++)
            {
                float x = Mathf.Lerp(x0, x1, (float)rng.NextDouble());
                float z = Mathf.Lerp(z0, z1, (float)rng.NextDouble());
                float h = 0.28f + (float)rng.NextDouble() * 0.28f;
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(b.GetComponent<Collider>());
                b.transform.SetParent(parent, false);
                b.transform.position = new Vector3(x, h / 2f, z);
                b.transform.localScale = new Vector3(0.05f, h, 0.02f);
                float yaw = (float)rng.NextDouble() * 360f;
                b.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                SetColor(b, Hex(rng.Next(2) == 0 ? "5c5e38" : "6e6a40"));   // vertrocknete Halme (Wasteland)
                _blades.Add(b.transform); _bladePhase.Add((float)rng.NextDouble() * 6.28f); _bladeYaw.Add(yaw);
            }
        }

        void AnimateGrass()
        {
            float t = Time.time;
            for (int k = _blades.Count - 1; k >= 0; k--)
            {
                var tr = _blades[k];
                if (tr == null) { _blades.RemoveAt(k); _bladePhase.RemoveAt(k); _bladeYaw.RemoveAt(k); continue; }
                float sway = Mathf.Sin(t * 1.6f + _bladePhase[k]) * 8f;
                tr.localRotation = Quaternion.Euler(sway, _bladeYaw[k], 0f);
            }
        }

        // Abgerundetes Rechteck als 9-slice-Textur (modernes UI).
        static Texture2D RoundRectTex(int size, int radius, Color fill)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            t.hideFlags = HideFlags.HideAndDontSave;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float a = fill.a;
                    int dx = Mathf.Min(x, size - 1 - x), dy = Mathf.Min(y, size - 1 - y);
                    if (dx < radius && dy < radius)
                    {
                        float d = Mathf.Sqrt((radius - dx) * (radius - dx) + (radius - dy) * (radius - dy));
                        a = fill.a * Mathf.Clamp01(radius - d + 0.5f);
                    }
                    t.SetPixel(x, y, new Color(fill.r, fill.g, fill.b, a));
                }
            t.wrapMode = TextureWrapMode.Clamp; t.filterMode = FilterMode.Bilinear; t.Apply();
            return t;
        }

        // Emissiver Glow (moderner Look) – Objekt leuchtet in Farbe c mit gegebener Stärke.
        static GameObject Glow(GameObject go, Color c, float intensity)
        {
            var m = go.GetComponent<Renderer>().material;
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c * intensity);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            return go;
        }

        static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }
    }
}
