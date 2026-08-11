using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GustavosGame.Client
{
    /// <summary>
    /// Apocalypse Rising – In-Base-Ansicht (IMGUI-Prototyp im Last-Empire-Stil).
    /// Basis von schräg oben mit antippbaren Gebäuden + HUD (Rohstoffe, Events, Basar,
    /// WELT-Umschalter). Leeres GameObject -> dieses Script anhängen -> Play.
    /// Später ersetzt durch echte uGUI/2D-Grafik; die Open-World-Ansicht folgt separat.
    /// </summary>
    public class GameClient : MonoBehaviour
    {
        [Tooltip("Backend-Adresse. Im Editor localhost; auf dem Handy die öffentliche Server-IP.")]
        public string ServerUrl = "http://localhost:5099";
        public string PlayerName = "Gustavo";
        public string Password = "test123";

        GameApi _api;
        StateResponse _state;
        List<BasarOffer> _basar;
        string _status = "Willkommen bei Apocalypse Rising. Gründe deine Basis.";
        bool _busy;

        // Overlay: null | building | event | basar | research | heroes | items | quests | alliance
        string _panel;
        int _selId = -1;   // gewähltes Gebäude (Index/Id)
        Vector2 _scroll;

        QuestsResponse _quests;
        List<AllianceSummary> _alliances;
        AllianceView _myAlliance;
        string _allyName = "Survivors";
        string _allyTag = "SURV";

        // Design-Canvas (Hochformat), wird auf den Bildschirm skaliert.
        const float CW = 1080f, CH = 1920f;

        void Awake() { _api = new GameApi(ServerUrl); }

        // ── Basis-Layout: ZWEI ZONEN (wie Last Empire War Z) ─────────────────────
        // Links (innerhalb der Mauer): Funktionsgebäude, je einmalig.
        // Rechts (hinter der Mauer): Ressourcengebäude, mehrfach (per HQ-Level limitiert).
        static readonly Dictionary<string, Vector2> FuncPos = new Dictionary<string, Vector2>
        {
            { "Headquarters", new Vector2(-120,   20) },
            { "ResearchLab",  new Vector2(-310, -120) },
            { "Barracks",     new Vector2(-310,  150) },
            { "Hospital",     new Vector2(-120, -190) },
            { "Warehouse",    new Vector2(-120,  230) },
            { "Embassy",      new Vector2(-440,   20) },
            { "Wall",         new Vector2(  40,   20) },   // Mauer = Trennung der Zonen
        };
        // Ressourcengebäude im Iso-Raster rechts; i = laufender Index unter den Ressourcen.
        static Vector2 ResPos(int i)
        {
            int col = i % 3, row = i / 3;
            return new Vector2(200 + (col + row) * 120, 30 + (col - row) * 72);
        }
        static readonly Dictionary<string, string> ShortName = new Dictionary<string, string>
        {
            {"Headquarters","HQ"},{"ResearchLab","Labor"},{"Barracks","Kaserne"},{"Hospital","Lazarett"},
            {"Warehouse","Lager"},{"Embassy","Botschaft"},{"Wall","Mauer"},{"Farm","Farm"},
            {"Sawmill","Sägewerk"},{"SteelMill","Stahlwerk"},{"Refinery","Raffinerie"},
        };

        const float CenterX = 540f, BaseCenterY = 1000f, SpriteScale = 0.62f;
        // Plattform-Sprite (BasePlatform.png): Größe + Oberflächen-Zentrum
        const float PlatW = 1600f, PlatH = 1120f, PlatCx = 800f, PlatCy = 480f;

        Vector2 _pan = Vector2.zero;     // Verschiebung der Basis (Drag)
        bool _dragging, _downInBase;
        Vector2 _downPos, _lastPos;

        // Drag-to-Pan (Projekt nutzt alten Input Manager -> Input.* funktioniert)
        void Update()
        {
            if (_api == null || !_api.IsLoggedIn || _state == null || _panel != null) { _dragging = false; return; }
            float s = Mathf.Min(Screen.width / CW, Screen.height / CH);
            float ox = (Screen.width - CW * s) * 0.5f, oy = (Screen.height - CH * s) * 0.5f;
            Vector2 cm = new Vector2((Input.mousePosition.x - ox) / s, (Screen.height - Input.mousePosition.y - oy) / s);
            if (Input.GetMouseButtonDown(0)) { _downPos = cm; _lastPos = cm; _dragging = false; _downInBase = InBase(cm); }
            else if (Input.GetMouseButton(0) && _downInBase)
            {
                if ((cm - _downPos).magnitude > 14f) _dragging = true;
                if (_dragging) { _pan += cm - _lastPos; _pan.x = Mathf.Clamp(_pan.x, -640, 640); _pan.y = Mathf.Clamp(_pan.y, -420, 420); }
                _lastPos = cm;
            }
        }
        static bool InBase(Vector2 c) => c.y > 270 && c.y < 1600 && c.x > 170 && c.x < CW - 170;

        // Sprite-Cache (Resources/Sprites/<Type>.png)
        readonly Dictionary<string, Texture2D> _sprites = new Dictionary<string, Texture2D>();
        Texture2D Sprite(string type)
        {
            if (_sprites.TryGetValue(type, out var t)) return t;
            t = UnityEngine.Resources.Load<Texture2D>("Sprites/" + type);
            _sprites[type] = t;
            return t;
        }

        // ── API-Aktionen ─────────────────────────────────────────────────────────
        void Register() { _busy = true; _status = "Gründe Basis..."; StartCoroutine(_api.Register(PlayerName, Password, a => { _status = "Willkommen, " + a.Name + "!"; Refresh(); }, Err)); }
        void Login() { _busy = true; _status = "Logge ein..."; StartCoroutine(_api.Login(PlayerName, Password, a => { _status = "Willkommen zurück, " + a.Name + "."; Refresh(); }, Err)); }
        void Refresh() { _busy = true; StartCoroutine(_api.GetState(s => { _state = s; _busy = false; }, Err)); }
        void Upgrade(int id) { _busy = true; StartCoroutine(_api.Upgrade(id, s => { _state = s; _busy = false; _status = "Ausbau gestartet."; }, Err)); }
        void Construct(string type) { _busy = true; StartCoroutine(_api.Construct(type, s => { _state = s; _busy = false; _status = "Neubau gestartet."; }, Err)); }
        void Train(string t, int n) { _busy = true; StartCoroutine(_api.Train(t, n, s => { _state = s; _busy = false; _status = n + "x " + t + " in Ausbildung."; }, Err)); }
        void Speedup(string k) { _busy = true; StartCoroutine(_api.Speedup(k, s => { _state = s; _busy = false; _status = "Beschleuniger genutzt."; }, Err)); }
        void Heal() { _busy = true; StartCoroutine(_api.Heal(s => { _state = s; _busy = false; _status = "Heilung gestartet."; }, Err)); }
        void Attack(int l) { _busy = true; _status = "Angriff läuft..."; StartCoroutine(_api.Attack(l, r => { _state = r.State; _busy = false; _status = r.Battle.Log; }, Err)); }
        void DailyLogin() { _busy = true; StartCoroutine(_api.DailyLogin(r => { _busy = false; _status = r.Message; Refresh(); }, Err)); }
        void OpenBasar() { _busy = true; StartCoroutine(_api.GetBasar(b => { _basar = b; _panel = "basar"; _busy = false; }, Err)); }
        void Buy(int slot) { _busy = true; StartCoroutine(_api.BuyBasar(slot, m => { _status = m; StartCoroutine(_api.GetBasar(b => { _basar = b; }, _ => { })); Refresh(); }, Err)); }

        void DoResearch(string tech) { _busy = true; StartCoroutine(_api.Research(tech, s => { _state = s; _busy = false; _status = "Forschung gestartet."; }, Err)); }
        void DoHero(string hero) { _busy = true; StartCoroutine(_api.Hero(hero, s => { _state = s; _busy = false; _status = "Heldensplitter eingesetzt."; }, Err)); }
        void DoUseItem(string item) { _busy = true; StartCoroutine(_api.UseItem(item, 1, s => { _state = s; _busy = false; _status = "Benutzt: " + item; }, Err)); }

        void OpenQuests() { _busy = true; StartCoroutine(_api.GetQuests(q => { _quests = q; _panel = "quests"; _busy = false; }, Err)); }
        void RefreshQuests() { StartCoroutine(_api.GetQuests(q => { _quests = q; }, _ => { })); }
        void ClaimQuest(string scope, int index) { _busy = true; StartCoroutine(_api.ClaimQuest(scope, index, r => { _busy = false; _status = r.Message; RefreshQuests(); Refresh(); }, Err)); }

        void OpenAlliance()
        {
            _busy = true;
            if (!string.IsNullOrEmpty(_state != null ? _state.AllianceId : null))
                StartCoroutine(_api.GetMyAlliance(a => { _myAlliance = a; _panel = "alliance"; _busy = false; }, Err));
            else
                StartCoroutine(_api.GetAlliances(l => { _alliances = l; _myAlliance = null; _panel = "alliance"; _busy = false; }, Err));
        }
        void AllianceCreate() { _busy = true; StartCoroutine(_api.AllianceCreate(_allyName, _allyTag, m => { _busy = false; _status = m; Refresh(); StartCoroutine(_api.GetMyAlliance(a => { _myAlliance = a; _panel = "alliance"; }, _ => { })); }, Err)); }
        void AllianceJoin(string id) { _busy = true; StartCoroutine(_api.AllianceJoin(id, s => { _state = s; _busy = false; _status = "Allianz beigetreten."; OpenAlliance(); }, Err)); }
        void AllianceLeave() { _busy = true; StartCoroutine(_api.AllianceLeave(s => { _state = s; _myAlliance = null; _busy = false; _status = "Allianz verlassen."; OpenAlliance(); }, Err)); }

        void Err(string e) { _busy = false; _status = "Fehler: " + e; }

        BuildingView Find(string type)
        {
            if (_state == null || _state.Buildings == null) return null;
            foreach (var b in _state.Buildings) if (b.Type == type) return b;
            return null;
        }

        // ── Styles / Texturen ─────────────────────────────────────────────────────
        static readonly Color Sky = new Color32(30, 34, 40, 255);
        static readonly Color Ground = new Color32(38, 40, 30, 255);
        static readonly Color Bar = new Color32(20, 23, 20, 245);
        static readonly Color Panel = new Color32(30, 35, 30, 252);
        static readonly Color Dim = new Color(0, 0, 0, 0.6f);
        static readonly Color Accent = new Color32(96, 128, 74, 255);
        static readonly Color AccentHi = new Color32(122, 160, 96, 255);
        static readonly Color Danger = new Color32(158, 74, 56, 255);
        static readonly Color Ghost = new Color32(52, 58, 50, 255);
        static readonly Color Gold = new Color32(224, 188, 90, 255);
        static readonly Color TextC = new Color32(228, 228, 216, 255);
        static readonly Color Muted = new Color32(150, 156, 142, 255);

        bool _ready;
        Texture2D _tSky, _tGround, _tBar, _tPanel, _tDim, _tBtn, _tBtnHi, _tDanger, _tGhost, _tWhite, _tInput;
        GUIStyle _title, _h, _lbl, _small, _chip, _btn, _btnD, _btnG, _bld, _input, _statusS;

        Texture2D T(Color c) { var t = new Texture2D(1, 1); t.SetPixel(0, 0, c); t.Apply(); t.hideFlags = HideFlags.HideAndDontSave; return t; }

        void EnsureStyles()
        {
            if (_ready) return; _ready = true;
            _tSky = T(Sky); _tGround = T(Ground); _tBar = T(Bar); _tPanel = T(Panel); _tDim = T(Dim);
            _tBtn = T(Accent); _tBtnHi = T(AccentHi); _tDanger = T(Danger); _tGhost = T(Ghost);
            _tWhite = T(Color.white); _tInput = T(new Color32(14, 16, 14, 255));
            var f = GUI.skin.font;

            _title = S(42, FontStyle.Bold, Gold, TextAnchor.MiddleLeft, f);
            _h = S(30, FontStyle.Bold, TextC, TextAnchor.MiddleLeft, f);
            _lbl = S(24, FontStyle.Normal, TextC, TextAnchor.MiddleLeft, f); _lbl.wordWrap = true;
            _small = S(20, FontStyle.Normal, Muted, TextAnchor.MiddleLeft, f); _small.wordWrap = true;
            _chip = S(24, FontStyle.Bold, TextC, TextAnchor.MiddleCenter, f); _chip.richText = true;
            _statusS = S(20, FontStyle.Normal, Gold, TextAnchor.MiddleLeft, f); _statusS.richText = true; _statusS.wordWrap = true;
            _statusS.normal.background = _tBar; _statusS.padding = new RectOffset(16, 16, 8, 8);

            _btn = Button(_tBtn, _tBtnHi, Color.white, f);
            _btnD = Button(_tDanger, _tBtnHi, Color.white, f);
            _btnG = Button(_tGhost, _tBtnHi, TextC, f);
            _bld = S(24, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter, f); _bld.wordWrap = true; _bld.richText = true;
            _bld.normal.background = _tWhite; // wird per GUI.backgroundColor eingefärbt
            _input = S(24, FontStyle.Normal, TextC, TextAnchor.MiddleLeft, f);
            _input.normal.background = _tInput; _input.padding = new RectOffset(12, 12, 8, 8);
        }
        GUIStyle S(int size, FontStyle st, Color c, TextAnchor a, Font f)
        { var g = new GUIStyle { fontSize = size, fontStyle = st, alignment = a, font = f, richText = true }; g.normal.textColor = c; return g; }
        GUIStyle Button(Texture2D bg, Texture2D hi, Color txt, Font f)
        {
            var g = S(24, FontStyle.Bold, txt, TextAnchor.MiddleCenter, f);
            g.normal.background = bg; g.hover.background = hi; g.active.background = hi;
            g.hover.textColor = txt; g.active.textColor = txt; g.padding = new RectOffset(6, 6, 6, 6);
            return g;
        }

        // ── Render ────────────────────────────────────────────────────────────────
        void OnGUI()
        {
            if (_api == null) _api = new GameApi(ServerUrl);   // Fallback, falls Awake nicht lief
            EnsureStyles();
            float s = Mathf.Min(Screen.width / CW, Screen.height / CH);
            float ox = (Screen.width - CW * s) * 0.5f;
            float oy = (Screen.height - CH * s) * 0.5f;
            GUI.matrix = Matrix4x4.TRS(new Vector3(ox, oy, 0), Quaternion.identity, new Vector3(s, s, 1));

            if (!_api.IsLoggedIn) { DrawLogin(); return; }
            if (_state == null) { GUI.DrawTexture(new Rect(0, 0, CW, CH), _tGround); Lbl(new Rect(60, 900, 960, 60), "Lade Basis vom Server...", _h); return; }

            DrawBaseScene();
            DrawHud();
            if (_panel == "building") DrawBuildingPanel();
            else if (_panel == "event") DrawEventPanel();
            else if (_panel == "basar") DrawBasarPanel();
            else if (_panel == "research") DrawResearchPanel();
            else if (_panel == "heroes") DrawHeroesPanel();
            else if (_panel == "items") DrawItemsPanel();
            else if (_panel == "quests") DrawQuestsPanel();
            else if (_panel == "alliance") DrawAlliancePanel();
        }

        void DrawLogin()
        {
            GUI.DrawTexture(new Rect(0, 0, CW, CH), _tGround);
            GUI.DrawTexture(new Rect(0, 0, CW, 520), _tSky);
            Lbl(new Rect(70, 220, 940, 70), "APOCALYPSE <color=#e0bc5a>RISING</color>", _title);
            Lbl(new Rect(74, 300, 940, 40), "Überlebe. Baue. Erobere.", _small);

            Box(new Rect(70, 700, 940, 620), _tPanel);
            Lbl(new Rect(110, 740, 860, 50), "Basis-Zugang", _h);
            Lbl(new Rect(110, 800, 860, 34), "Verbunden mit " + ServerUrl, _small);
            Lbl(new Rect(110, 860, 220, 60), "Name", _lbl);
            PlayerName = GUI.TextField(new Rect(330, 860, 640, 62), PlayerName, _input);
            Lbl(new Rect(110, 950, 220, 60), "Passwort", _lbl);
            Password = GUI.TextField(new Rect(330, 950, 640, 62), Password, _input);

            GUI.enabled = !_busy;
            if (GUI.Button(new Rect(110, 1060, 500, 90), "BASIS GRÜNDEN", _btn)) Register();
            if (GUI.Button(new Rect(630, 1060, 340, 90), "Einloggen", _btnG)) Login();
            GUI.enabled = true;
            Lbl(new Rect(110, 1170, 860, 40), "<i>Neu hier? Zuerst BASIS GRÜNDEN antippen.</i>", _small);
            Lbl(new Rect(70, 1360, 940, 60), _status, _statusS);
        }

        struct Placed { public BuildingView B; public int Id; public float Cx, Cy; }
        static string Short(string type) => ShortName.TryGetValue(type, out var s) ? s : type;

        void DrawBaseScene()
        {
            // Himmel + Ödland-Boden + große Gras-Terrasse als (verschiebbarer) Untergrund
            GUI.DrawTexture(new Rect(0, 0, CW, 820), _tSky);
            GUI.DrawTexture(new Rect(0, 760, CW, CH - 760), _tGround);
            var platform = Sprite("BasePlatform");
            if (platform != null)
                GUI.DrawTexture(new Rect(CenterX + _pan.x - PlatCx, BaseCenterY + _pan.y - PlatCy, PlatW, PlatH),
                    platform, ScaleMode.StretchToFill, true);

            // Platzieren: Funktionsgebäude links (feste Position), Ressourcen rechts (Iso-Raster).
            var placed = new List<Placed>();
            int resIdx = 0;
            for (int id = 0; id < _state.Buildings.Count; id++)
            {
                var b = _state.Buildings[id];
                Vector2 off;
                if (b.IsResource) { off = ResPos(resIdx); resIdx++; }
                else if (!FuncPos.TryGetValue(b.Type, out off)) continue;
                placed.Add(new Placed { B = b, Id = id, Cx = CenterX + off.x + _pan.x, Cy = BaseCenterY + off.y + _pan.y });
            }
            placed.Sort((a, c) => a.Cy.CompareTo(c.Cy));   // hinten zuerst zeichnen

            float sw = 256 * SpriteScale, sh = 340 * SpriteScale;
            float offX = 128 * SpriteScale, offY = 310 * SpriteScale;   // Bodenkontakt im Sprite
            foreach (var pl in placed)
            {
                var b = pl.B; float cx = pl.Cx, cy = pl.Cy;
                var tex = Sprite(b.Type);
                bool upgrading = b.UpgradeFinishUnix.HasValue;

                var drawRect = new Rect(cx - offX, cy - offY, sw, sh);
                if (tex != null)
                {
                    if (upgrading) GUI.color = new Color(1f, 0.94f, 0.72f, 1f);
                    GUI.DrawTexture(drawRect, tex, ScaleMode.StretchToFill, true);
                    GUI.color = Color.white;
                }
                else
                {
                    GUI.backgroundColor = Gold;
                    GUI.Box(new Rect(cx - 80, cy - 130, 160, 130), Short(b.Type), _bld);
                    GUI.backgroundColor = Color.white;
                }

                var hit = new Rect(cx - 74, cy - 150, 148, 180);
                if (GUI.Button(hit, "", GUIStyle.none) && !_dragging) { _selId = pl.Id; _panel = "building"; }

                if (upgrading)
                    Lbl(new Rect(cx - 90, cy + 2, 180, 30),
                        "<color=#e0bc5a>" + Left(b.UpgradeFinishUnix.Value) + "s</color>", Center(_small));
                else
                    Lbl(new Rect(cx - 90, cy + 2, 180, 30),
                        "<b>" + Short(b.Type) + "</b> <color=#e0bc5a>Lv" + b.Level + "</color>", Center(_small));
            }
        }

        void DrawHud()
        {
            var r = _state.Resources;
            // Rohstoffleiste oben
            GUI.DrawTexture(new Rect(0, 0, CW, 96), _tBar);
            float x = 16; float w = 208;
            Chip(x + 0 * w, 16, w, "Nahrung", r.Food, "#8fc878");
            Chip(x + 1 * w, 16, w, "Material", r.Wood, "#be9664");
            Chip(x + 2 * w, 16, w, "Stahl", r.Steel, "#a5afb9");
            Chip(x + 3 * w, 16, w, "Treibstoff", r.Fuel, "#d29650");
            Chip(x + 4 * w, 16, w, "Gold", r.Gold, "#e0bc5a");

            // Spieler + Macht
            Box(new Rect(16, 108, 420, 96), _tBar);
            Lbl(new Rect(32, 116, 400, 40), "<b>" + _state.Name + "</b>", _lbl);
            Lbl(new Rect(32, 158, 400, 36), "Macht " + _state.Power + "   ·   VIP " + _state.Vip.Level, _small);

            // Status-Toast
            Lbl(new Rect(16, 214, CW - 32, 52), _status, _statusS);

            // Linke Seiten-Buttons
            SideButton(16, 320, "EVENT", () => _panel = "event", _btn);
            SideButton(16, 460, "QUESTS", OpenQuests, _btnG);
            SideButton(16, 600, "POST", () => _status = "Postfach folgt.", _btnG);

            // Rechte Seiten-Buttons
            float rx = CW - 156;
            SideButton(rx, 320, "BASAR", OpenBasar, _btn);
            SideButton(rx, 460, "ALLIANZ", OpenAlliance, _btnG);
            SideButton(rx, 600, "HELDEN", () => _panel = "heroes", _btnG);
            SideButton(rx, 740, "ITEMS", () => _panel = "items", _btnG);

            // Event-Kurzinfo (Banner unten über der Leiste)
            var ev = _state.Event;
            Box(new Rect(16, 1600, CW - 32, 150), _tBar);
            Lbl(new Rect(32, 1610, CW - 64, 40), "<b><color=#e0bc5a>Heute:</color> " + ev.ThemeName + "</b>   ·   Tokens " + ev.Tokens, _lbl);
            Lbl(new Rect(32, 1656, CW - 64, 34), ev.ThemeDescription, _small);
            GUI.enabled = !_busy;
            if (ev.DailyLoginAvailable) { if (GUI.Button(new Rect(CW - 320, 1610, 288, 76), "Daily-Login", _btn)) DailyLogin(); }
            GUI.enabled = true;

            // Untere Leiste
            GUI.DrawTexture(new Rect(0, 1770, CW, 150), _tBar);
            GUI.enabled = !_busy;
            if (GUI.Button(new Rect(16, 1786, 300, 118), "WELT", _btnG)) _status = "Open-World-Ansicht folgt als Nächstes.";
            if (GUI.Button(new Rect(330, 1786, 420, 118), "Aktualisieren", _btnG)) Refresh();
            if (GUI.Button(new Rect(764, 1786, 300, 118), "HORDE\nangreifen", _btnD)) Attack(1);
            GUI.enabled = true;
        }

        void DrawBuildingPanel()
        {
            var b = (_selId >= 0 && _selId < _state.Buildings.Count) ? _state.Buildings[_selId] : null;
            if (b == null) { _panel = null; return; }
            GUI.DrawTexture(new Rect(0, 0, CW, CH), _tDim);
            Box(new Rect(40, 1080, CW - 80, 760), _tPanel);
            Lbl(new Rect(80, 1110, 700, 50), "<b>" + b.Name + "</b>  <color=#e0bc5a>Lv " + b.Level + "/" + b.MaxLevel + "</color>", _h);
            if (GUI.Button(new Rect(CW - 200, 1110, 120, 60), "X", _btnG)) _panel = null;

            float y = 1190;
            if (b.ProductionPerHour > 0) { Lbl(new Rect(80, y, 900, 40), "Produktion: " + b.ProductionPerHour.ToString("0") + " / Stunde", _lbl); y += 54; }

            if (b.UpgradeFinishUnix.HasValue)
            {
                Lbl(new Rect(80, y, 900, 40), "<color=#e0bc5a>Ausbau läuft: " + Left(b.UpgradeFinishUnix.Value) + "s</color>", _lbl); y += 60;
                GUI.enabled = !_busy;
                if (GUI.Button(new Rect(80, y, 440, 90), "Beschleunigen", _btn)) Speedup("build:" + _selId);
                GUI.enabled = true; y += 110;
            }
            else if (b.Level < b.MaxLevel)
            {
                var c = b.NextUpgradeCost;
                Lbl(new Rect(80, y, 900, 40), "Ausbau auf Lv " + (b.Level + 1) + " · " + Cost(c) + " · " + b.NextUpgradeSeconds + "s", _small); y += 56;
                GUI.enabled = !_busy && b.CanAffordUpgrade;
                if (GUI.Button(new Rect(80, y, 600, 96), b.CanAffordUpgrade ? "AUSBAUEN" : "Rohstoffe fehlen", _btn)) Upgrade(_selId);
                GUI.enabled = true; y += 116;
            }
            else { Lbl(new Rect(80, y, 900, 40), "Maximale Stufe erreicht.", _small); y += 56; }

            // Spezial-Aktionen je Gebäude
            GUI.enabled = !_busy;
            if (b.Type == "Barracks")
            {
                Lbl(new Rect(80, y, 900, 40), "Truppen ausbilden:", _lbl); y += 54;
                if (GUI.Button(new Rect(80, y, 280, 90), "5x Infanterie", _btn)) Train("Infantry", 5);
                if (GUI.Button(new Rect(380, y, 280, 90), "5x Schützen", _btn)) Train("Shooter", 5);
                if (GUI.Button(new Rect(680, y, 280, 90), "3x Fahrzeuge", _btn)) Train("Vehicle", 3);
            }
            else if (b.Type == "Hospital")
            {
                Lbl(new Rect(80, y, 900, 40), "Verwundete: " + Dict(_state.WoundedTroops), _lbl); y += 54;
                if (GUI.Button(new Rect(80, y, 400, 90), "Alle heilen", _btn)) Heal();
            }
            else if (b.Type == "ResearchLab")
            {
                if (GUI.Button(new Rect(80, y, 400, 90), "Forschung öffnen", _btn)) { _panel = "research"; }
            }
            else if (b.Type == "Embassy")
            {
                if (GUI.Button(new Rect(80, y, 400, 90), "Allianz öffnen", _btn)) OpenAlliance();
            }
            else if (b.IsResource)
            {
                int count = 0; foreach (var bb in _state.Buildings) if (bb.Type == b.Type) count++;
                int limit = _state.ResourceBuildingLimit;
                Lbl(new Rect(80, y, 900, 40), Short(b.Type) + ": " + count + "/" + limit + " gebaut (Limit per HQ-Level)", _lbl); y += 54;
                GUI.enabled = !_busy && count < limit;
                if (GUI.Button(new Rect(80, y, 520, 90), count < limit ? "Weiteres " + Short(b.Type) + " bauen" : "Limit erreicht – HQ ausbauen", _btn)) Construct(b.Type);
                GUI.enabled = true;
            }
            GUI.enabled = true;
        }

        void DrawEventPanel()
        {
            var ev = _state.Event;
            GUI.DrawTexture(new Rect(0, 0, CW, CH), _tDim);
            Box(new Rect(40, 300, CW - 80, 900), _tPanel);
            Lbl(new Rect(80, 330, 700, 50), "Events", _h);
            if (GUI.Button(new Rect(CW - 200, 330, 120, 60), "X", _btnG)) _panel = null;
            Lbl(new Rect(80, 410, 900, 44), "<b><color=#e0bc5a>" + ev.ThemeName + "</color></b>", _h);
            Lbl(new Rect(80, 466, 900, 60), ev.ThemeDescription, _lbl);
            Lbl(new Rect(80, 560, 900, 40), "Event-Tokens: <b>" + ev.Tokens + "</b>", _lbl);
            Lbl(new Rect(80, 610, 900, 40), "Login-Streak: " + ev.LoginStreak + " Tage", _lbl);
            Lbl(new Rect(80, 660, 900, 40), "Wochenziel: " + ev.WeeklyProgress + " / " + ev.WeeklyGoal + " Siege", _lbl);
            GUI.enabled = !_busy;
            if (ev.DailyLoginAvailable) { if (GUI.Button(new Rect(80, 740, 500, 96), "Daily-Login abholen", _btn)) DailyLogin(); }
            else Lbl(new Rect(80, 760, 900, 40), "Daily-Login heute bereits abgeholt.", _small);
            if (GUI.Button(new Rect(80, 870, 500, 96), "ZUM EVENT-BASAR", _btn)) OpenBasar();
            GUI.enabled = true;
        }

        void DrawBasarPanel()
        {
            GUI.DrawTexture(new Rect(0, 0, CW, CH), _tDim);
            Box(new Rect(40, 200, CW - 80, 1500), _tPanel);
            Lbl(new Rect(80, 230, 800, 50), "Event-Basar", _h);
            if (GUI.Button(new Rect(CW - 200, 230, 120, 60), "X", _btnG)) _panel = null;
            Lbl(new Rect(80, 300, 920, 40), "Alles gegen verdiente Tokens – kein Echtgeld. Wechselt täglich.", _small);
            Lbl(new Rect(80, 348, 920, 40), "Deine Tokens: <b><color=#e0bc5a>" + _state.Event.Tokens + "</color></b>", _lbl);

            var view = new Rect(60, 410, CW - 120, 1230);
            int n = _basar != null ? _basar.Count : 0;
            var content = new Rect(0, 0, view.width - 24, n * 150 + 10);
            _scroll = GUI.BeginScrollView(view, _scroll, content);
            for (int i = 0; i < n; i++)
            {
                var o = _basar[i];
                float y = i * 150;
                Box(new Rect(0, y, content.width, 138), _tBar);
                Lbl(new Rect(20, y + 16, content.width - 240, 40), "<b>" + o.Quantity + "x " + o.Name + "</b>", _lbl);
                Lbl(new Rect(20, y + 64, content.width - 240, 36), "<color=#e0bc5a>" + o.TokenCost + " Tokens</color>   ·   heute " + o.BoughtToday + "/" + o.DailyLimit, _small);
                GUI.enabled = !_busy && o.CanAfford;
                if (GUI.Button(new Rect(content.width - 210, y + 26, 190, 86), o.CanAfford ? "Kaufen" : "—", _btn)) Buy(o.SlotIndex);
                GUI.enabled = true;
            }
            GUI.EndScrollView();
        }

        void DrawResearchPanel()
        {
            GUI.DrawTexture(new Rect(0, 0, CW, CH), _tDim);
            Box(new Rect(40, 200, CW - 80, 1500), _tPanel);
            Lbl(new Rect(80, 230, 800, 50), "Forschung", _h);
            if (GUI.Button(new Rect(CW - 200, 230, 120, 60), "X", _btnG)) _panel = null;

            var list = _state.Research;
            var view = new Rect(60, 320, CW - 120, 1340);
            int n = list != null ? list.Count : 0;
            var content = new Rect(0, 0, view.width - 24, n * 160 + 10);
            _scroll = GUI.BeginScrollView(view, _scroll, content);
            for (int i = 0; i < n; i++)
            {
                var r = list[i]; float y = i * 160;
                Box(new Rect(0, y, content.width, 148), _tBar);
                Lbl(new Rect(20, y + 12, content.width - 40, 36), "<b>" + r.Name + "</b>  <color=#8fc878>" + r.Branch + "</color>", _lbl);
                Lbl(new Rect(20, y + 54, content.width - 240, 34), "Stufe " + r.Level + "/" + r.MaxLevel, _small);
                string sub; bool can = false;
                if (r.ActiveFinishUnix.HasValue) sub = "<color=#e0bc5a>läuft: " + Left(r.ActiveFinishUnix.Value) + "s</color>";
                else if (!r.Unlocked) sub = "gesperrt (Labor ausbauen)";
                else if (r.Level >= r.MaxLevel) sub = "max";
                else { sub = Cost(r.NextCost) + " · " + r.NextSeconds + "s"; can = r.CanAfford; }
                Lbl(new Rect(20, y + 92, content.width - 240, 40), sub, _small);
                GUI.enabled = !_busy && can;
                if (GUI.Button(new Rect(content.width - 200, y + 40, 190, 74), "Erforschen", _btn)) DoResearch(r.Type);
                GUI.enabled = true;
            }
            GUI.EndScrollView();
        }

        void DrawHeroesPanel()
        {
            GUI.DrawTexture(new Rect(0, 0, CW, CH), _tDim);
            Box(new Rect(40, 200, CW - 80, 1500), _tPanel);
            Lbl(new Rect(80, 230, 800, 50), "Helden", _h);
            if (GUI.Button(new Rect(CW - 200, 230, 120, 60), "X", _btnG)) _panel = null;
            Lbl(new Rect(80, 300, 900, 36), "Splitter aus Truhen/Events einsetzen, um Helden zu rekrutieren & aufzusteigen.", _small);

            var list = _state.Heroes;
            var view = new Rect(60, 360, CW - 120, 1300);
            int n = list != null ? list.Count : 0;
            var content = new Rect(0, 0, view.width - 24, n * 180 + 10);
            _scroll = GUI.BeginScrollView(view, _scroll, content);
            for (int i = 0; i < n; i++)
            {
                var hgo = list[i]; float y = i * 180;
                Box(new Rect(0, y, content.width, 168), _tBar);
                Lbl(new Rect(20, y + 12, content.width - 40, 36), "<b>" + hgo.Name + "</b>  <color=#e0bc5a>Lv " + hgo.Level + "/" + hgo.MaxLevel + "</color>", _lbl);
                Lbl(new Rect(20, y + 54, content.width - 240, 34), hgo.Description, _small);
                Lbl(new Rect(20, y + 92, content.width - 240, 34), "Splitter " + hgo.Shards + "/" + hgo.ShardsToNext + "   ·   Bonus +" + (hgo.TotalBonus * 100).ToString("0") + "%", _small);
                GUI.enabled = !_busy;
                if (GUI.Button(new Rect(content.width - 210, y + 46, 200, 78), "Splitter setzen", _btn)) DoHero(hgo.Type);
                GUI.enabled = true;
            }
            GUI.EndScrollView();
        }

        void DrawItemsPanel()
        {
            GUI.DrawTexture(new Rect(0, 0, CW, CH), _tDim);
            Box(new Rect(40, 200, CW - 80, 1500), _tPanel);
            Lbl(new Rect(80, 230, 800, 50), "Inventar", _h);
            if (GUI.Button(new Rect(CW - 200, 230, 120, 60), "X", _btnG)) _panel = null;

            var list = _state.Inventory;
            var view = new Rect(60, 320, CW - 120, 1340);
            int n = list != null ? list.Count : 0;
            if (n == 0) Lbl(new Rect(80, 340, 800, 40), "Inventar ist leer. Truhen im Basar & über Events holen.", _small);
            var content = new Rect(0, 0, view.width - 24, n * 120 + 10);
            _scroll = GUI.BeginScrollView(view, _scroll, content);
            for (int i = 0; i < n; i++)
            {
                var it = list[i]; float y = i * 120;
                Box(new Rect(0, y, content.width, 108), _tBar);
                Lbl(new Rect(20, y + 32, content.width - 240, 40), "<b>" + it.Count + "x</b>  " + it.Name, _lbl);
                GUI.enabled = !_busy;
                if (GUI.Button(new Rect(content.width - 200, y + 18, 190, 72), "Benutzen", _btn)) DoUseItem(it.Item);
                GUI.enabled = true;
            }
            GUI.EndScrollView();
        }

        void DrawQuestsPanel()
        {
            GUI.DrawTexture(new Rect(0, 0, CW, CH), _tDim);
            Box(new Rect(40, 200, CW - 80, 1500), _tPanel);
            Lbl(new Rect(80, 230, 800, 50), "Quests", _h);
            if (GUI.Button(new Rect(CW - 200, 230, 120, 60), "X", _btnG)) _panel = null;
            if (_quests == null) { Lbl(new Rect(80, 320, 800, 40), "Lade Quests...", _small); return; }
            Lbl(new Rect(80, 300, 900, 36), "Wochenziel: " + _quests.WeeklyProgress + " / " + _quests.WeeklyGoal + " Siege", _lbl);

            var view = new Rect(60, 360, CW - 120, 1300);
            int nd = _quests.Daily != null ? _quests.Daily.Count : 0;
            int nm = _quests.Main != null ? _quests.Main.Count : 0;
            var content = new Rect(0, 0, view.width - 24, (nd + nm) * 150 + 120);
            _scroll = GUI.BeginScrollView(view, _scroll, content);
            float yy = 0;
            Lbl(new Rect(10, yy, 800, 40), "<b>Tagesquests</b>", _lbl); yy += 50;
            yy = QuestRows(_quests.Daily, "daily", content.width, yy);
            yy += 20;
            Lbl(new Rect(10, yy, 800, 40), "<b>Hauptquests</b>", _lbl); yy += 50;
            yy = QuestRows(_quests.Main, "main", content.width, yy);
            GUI.EndScrollView();
        }

        float QuestRows(List<QuestView> qs, string scope, float w, float yy)
        {
            if (qs == null) return yy;
            for (int i = 0; i < qs.Count; i++)
            {
                var q = qs[i];
                Box(new Rect(0, yy, w, 138), _tBar);
                Lbl(new Rect(20, yy + 12, w - 240, 40), q.Description, _lbl);
                Lbl(new Rect(20, yy + 58, w - 240, 34), q.Progress + "/" + q.Target + "   ·   " + q.RewardText, _small);
                bool can = !q.Claimed && q.Progress >= q.Target;
                GUI.enabled = !_busy && can;
                if (GUI.Button(new Rect(w - 200, yy + 26, 190, 86), q.Claimed ? "erledigt" : "Abholen", _btn)) ClaimQuest(scope, q.Index);
                GUI.enabled = true;
                yy += 150;
            }
            return yy;
        }

        void DrawAlliancePanel()
        {
            GUI.DrawTexture(new Rect(0, 0, CW, CH), _tDim);
            Box(new Rect(40, 200, CW - 80, 1500), _tPanel);
            Lbl(new Rect(80, 230, 800, 50), "Allianz", _h);
            if (GUI.Button(new Rect(CW - 200, 230, 120, 60), "X", _btnG)) _panel = null;

            if (_myAlliance != null)
            {
                var a = _myAlliance;
                Lbl(new Rect(80, 310, 900, 44), "<b>[" + a.Tag + "] " + a.Name + "</b>", _lbl);
                Lbl(new Rect(80, 360, 900, 36), "Anführer: " + a.LeaderName + "   ·   Mitglieder: " + a.MemberCount + "   ·   Macht: " + a.TotalPower, _small);
                var view = new Rect(60, 420, CW - 120, 1130);
                int n = a.Members != null ? a.Members.Count : 0;
                var content = new Rect(0, 0, view.width - 24, n * 90 + 10);
                _scroll = GUI.BeginScrollView(view, _scroll, content);
                for (int i = 0; i < n; i++)
                {
                    var m = a.Members[i]; float y = i * 90;
                    Box(new Rect(0, y, content.width, 80), _tBar);
                    Lbl(new Rect(20, y + 22, content.width - 40, 36), "<b>" + m.Name + "</b>  <color=#8fc878>" + m.Rank + "</color>   ·   Macht " + m.Power, _lbl);
                }
                GUI.EndScrollView();
                GUI.enabled = !_busy;
                if (GUI.Button(new Rect(80, 1580, 400, 90), "Allianz verlassen", _btnD)) AllianceLeave();
                GUI.enabled = true;
            }
            else
            {
                Lbl(new Rect(80, 300, 900, 36), "Gründe eine Allianz (1000 Material, 500 Stahl, 50 Gold) oder tritt einer bei.", _small);
                Lbl(new Rect(80, 356, 160, 56), "Name", _lbl);
                _allyName = GUI.TextField(new Rect(250, 356, 400, 58), _allyName, _input);
                Lbl(new Rect(680, 356, 90, 56), "Tag", _lbl);
                _allyTag = GUI.TextField(new Rect(780, 356, 190, 58), _allyTag, _input);
                GUI.enabled = !_busy;
                if (GUI.Button(new Rect(80, 430, 400, 84), "Allianz gründen", _btn)) AllianceCreate();
                GUI.enabled = true;

                Lbl(new Rect(80, 540, 800, 40), "<b>Allianzen</b>", _lbl);
                var view = new Rect(60, 590, CW - 120, 1060);
                int n = _alliances != null ? _alliances.Count : 0;
                var content = new Rect(0, 0, view.width - 24, n * 110 + 10);
                _scroll = GUI.BeginScrollView(view, _scroll, content);
                for (int i = 0; i < n; i++)
                {
                    var s = _alliances[i]; float y = i * 110;
                    Box(new Rect(0, y, content.width, 98), _tBar);
                    Lbl(new Rect(20, y + 26, content.width - 240, 40), "<b>[" + s.Tag + "] " + s.Name + "</b>   ·   " + s.MemberCount + " Mitgl.   ·   Macht " + s.TotalPower, _lbl);
                    GUI.enabled = !_busy;
                    if (GUI.Button(new Rect(content.width - 200, y + 14, 190, 72), "Beitreten", _btn)) AllianceJoin(s.Id);
                    GUI.enabled = true;
                }
                GUI.EndScrollView();
            }
        }

        // ── kleine Helfer ─────────────────────────────────────────────────────────
        void Chip(float x, float y, float w, string name, double val, string hex)
            => GUI.Label(new Rect(x, y, w, 64), "<color=" + hex + "><size=18>" + name + "</size></color>\n<b>" + val.ToString("0") + "</b>", Center(_chip));
        void SideButton(float x, float y, string t, System.Action onClick, GUIStyle st)
        { GUI.enabled = !_busy; if (GUI.Button(new Rect(x, y, 140, 120), t, st)) onClick(); GUI.enabled = true; }

        void Lbl(Rect r, string t, GUIStyle st) => GUI.Label(r, t, st);
        void Box(Rect r, Texture2D t) => GUI.DrawTexture(r, t);
        GUIStyle _centerCache;
        GUIStyle Center(GUIStyle s) { var g = new GUIStyle(s); g.alignment = TextAnchor.MiddleCenter; return g; }

        static string Cost(Resources c)
        {
            var sb = new StringBuilder();
            if (c == null) return "";
            if (c.Food > 0) sb.Append("Nahrung ").Append(c.Food.ToString("0")).Append(" ");
            if (c.Wood > 0) sb.Append("Material ").Append(c.Wood.ToString("0")).Append(" ");
            if (c.Steel > 0) sb.Append("Stahl ").Append(c.Steel.ToString("0")).Append(" ");
            if (c.Fuel > 0) sb.Append("Treibstoff ").Append(c.Fuel.ToString("0")).Append(" ");
            if (c.Gold > 0) sb.Append("Gold ").Append(c.Gold.ToString("0"));
            return sb.ToString().Trim();
        }
        static string Dict(Dictionary<string, int> d)
        {
            if (d == null || d.Count == 0) return "–";
            var sb = new StringBuilder();
            foreach (var kv in d) { if (sb.Length > 0) sb.Append(", "); sb.Append(kv.Value).Append("x ").Append(kv.Key); }
            return sb.ToString();
        }
        long Left(long finishUnix)
        {
            long now = _state != null ? _state.ServerTimeUnix : System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long l = finishUnix - now; return l > 0 ? l : 0;
        }
    }
}
