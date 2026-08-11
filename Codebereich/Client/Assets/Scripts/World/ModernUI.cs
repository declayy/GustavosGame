using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace GustavosGame.Client
{
    /// <summary>
    /// Moderne Oberfläche mit Unity UI Toolkit – Design-System aus GustavosClothes (Violett/Cyan-Dark).
    /// Phase 1: gestylte Bottom-Navigation. Erwartet eine UIDocument-Komponente am selben GameObject
    /// (mit zugewiesenem PanelSettings-Asset). Ohne UIDocument passiert nichts – IMGUI bleibt aktiv.
    /// </summary>
    [RequireComponent(typeof(Base3D))]
    public class ModernUI : MonoBehaviour
    {
        // Design-System „Wasteland" – düster-apokalyptisch: fast-schwarze Ebenen, hoher Kontrast, Ember/Alarm-Akzente.
        static Color Bg0 => C("060709", 0.94f);      // tiefste Ebene (Ruß-Schwarz)
        static Color BgCard => C("14181D", 0.98f);   // dunkler Chip (Zeilen/Pills)
        static Color BgPanel => C("0E1013", 0.99f);  // fast schwarze Panel-Platte
        static Color Border => C("C9895A", 0.18f);   // rostiger Rand (Ember-getönt)
        static Color RimStrong => C("E8873A", 0.5f); // Ember-Rand für Aktion/Hervorhebung
        static Color Primary => C("E8873A");         // Ember-Orange = Aktion (Buttons)
        static Color Accent => C("E8873A");          // Akzent = Ember
        static Color TextPrimary => C("EDE4D8");     // Knochen-/Asche-Weiß
        static Color TextMuted => C("8A8074");       // vergilbtes Grau-Braun
        static Color Hazard => C("E8873A");          // Warn-Ember
        static Color Toxic => C("9FD13A");           // radioaktiv-Grün = Energie/Erfolg
        static Color Info => C("5FA8C4");            // kaltes Stahl-Blau = Info/Beute
        static Color Danger => C("E0442E");          // Blut-/Alarm-Rot = Gefahr/Verlust
        static Color DarkInk => C("140A02");         // dunkler Text auf Ember-Buttons

        Base3D _game;
        UIDocument _doc;
        Label _pFood, _pWood, _pSteel, _pFuel, _pGold, _pToken, _pPower, _pVip, _pSpeed, _pEnergy, _pQueue, _status;
        VisualElement _overlay;
        Button _dailyBtn;
        Label _pName;
        bool _heroOpen;
        bool _questOpen;
        bool _vipOpen;
        bool _bazaarOpen;
        bool _combatOpen;
        bool _allianceOpen;
        bool _lbOpen;
        bool _eventOpen;
        bool _invOpen;
        bool _bossOpen;
        bool _chatOpen;
        bool _chatAlliance;
        string _chatDraft = "";
        bool _reportsOpen;
        bool _researchOpen;
        VisualElement _navFlyout;   // aufklappendes Untermenü über der Hub-Leiste
        string _navHub;             // aktuell geöffneter Hub (null = zu)
        VisualElement _buildPanel;  // nicht-modales Gebäude-Detailpanel
        VisualElement _pCard;       // Spieler-Profilkarte (HUD oben links)
        Image _pAvatar;
        Label _pMight;              // Macht-Zeile in der HUD-Karte
        Label _pCardVip;            // VIP-Badge in der HUD-Karte
        bool _profileOpen;
        BuildingTag _lastSelTag;
        float _buildRefreshT;
        float _trainFrac = 1f;      // Ausbildungsmenge (Anteil Kapazität)
        int _trainTier = 0;         // gewähltes Tier (0 = Max)
        bool _namePrompted;
        bool _battleInit;
        long _lastBattleAt;
        float _refreshT;
        float _allyRebuildAt;
        string _allyDraft = "";
        string _nameDraft = "";
        string _lbBoard = "power";

        [SerializeField] PanelSettings panelSettings;   // optional; sonst zur Laufzeit erzeugt

        void Start()
        {
            _game = GetComponent<Base3D>();
            _doc = GetComponent<UIDocument>();
            if (_doc == null) _doc = gameObject.AddComponent<UIDocument>();   // UIDocument selbst anhängen
            if (_doc.panelSettings == null)
            {
                // PanelSettings komplett zur Laufzeit – Theme aus Resources, damit kein Editor-Schritt nötig ist.
                var ps = panelSettings != null ? panelSettings : ScriptableObject.CreateInstance<PanelSettings>();
                if (ps.themeStyleSheet == null) ps.themeStyleSheet = UnityEngine.Resources.Load<ThemeStyleSheet>("UnityDefaultRuntimeTheme");
                ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
                ps.referenceResolution = new Vector2Int(940, 1670);   // kleinere Referenz → UI ~15% größer (Buttons/Text)
                ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
                ps.match = 1f;                                          // an die Höhe matchen (hochkant)
                ps.sortingOrder = 100;
                _doc.panelSettings = ps;
            }
            if (_doc.panelSettings == null || _doc.panelSettings.themeStyleSheet == null)
            {
                Debug.LogWarning("ModernUI: PanelSettings/Theme fehlt – IMGUI bleibt aktiv.");
                return;
            }
            _game.HasModernNav = true;
            _game.HasModernHud = true;
            _game.HasModernBuildPanel = true;
            Build();
        }

        void Update()
        {
            if (_doc == null || _game == null || _pFood == null) return;
            _game.UiModalOpen = _overlay != null || (_navFlyout != null && _navFlyout.style.display == DisplayStyle.Flex);   // OnGUI-Overlays bei offenem Panel aussetzen
            SyncBuildPanel();
            var st = _game.ServerState;
            if (st == null || st["resources"] == null) return;
            var r = st["resources"];
            _pFood.text = Fmt((double)r["food"]);
            _pWood.text = Fmt((double)r["wood"]);
            _pSteel.text = Fmt((double)r["steel"]);
            _pFuel.text = Fmt((double)r["fuel"]);
            _pGold.text = Fmt((double)r["gold"]);
            _pToken.text = st["tokens"] != null ? Fmt((int)st["tokens"]) : "0";
            _pPower.text = st["power"] != null ? Fmt((int)st["power"]) : "0";
            _pVip.text = st["vipLevel"] != null ? ((int)st["vipLevel"]).ToString() : "0";
            _pSpeed.text = st["speedupMinutes"] != null ? (int)st["speedupMinutes"] + "m" : "0m";
            _pEnergy.text = st["energy"] != null ? (int)st["energy"] + "/" + (int)st["maxEnergy"] : "0";
            _pQueue.text = st["buildQueueSlots"] != null ? (int)st["buildQueueUsed"] + "/" + (int)st["buildQueueSlots"] : "0/1";
            if (_pCard != null)
            {
                string pn = st["name"] != null ? (string)st["name"] : "";
                if (string.IsNullOrEmpty(pn)) { _pCard.style.display = DisplayStyle.None; }
                else {
                    _pName.text = pn;
                    string tag = "own:" + Avatars.OwnIndex(pn);
                    if (_pAvatar.image == null || _pAvatar.userData as string != tag) { _pAvatar.image = Avatars.Own(pn); _pAvatar.userData = tag; }
                    if (_pMight != null) _pMight.text = Fmt(Ji(st, "power"));
                    if (_pCardVip != null) _pCardVip.text = "VIP " + Ji(st, "vipLevel");
                    _pCard.style.display = DisplayStyle.Flex;
                }
            }
            if (_dailyBtn != null)
            {
                bool avail = _game.DailyAvailable;
                _dailyBtn.style.display = avail ? DisplayStyle.Flex : DisplayStyle.None;
                var dn = st["dailyNext"];
                if (avail && dn != null)
                {
                    int day = dn["day"] != null ? (int)dn["day"] : 1;
                    int tk = dn["tokens"] != null ? (int)dn["tokens"] : 0;
                    _dailyBtn.text = "◆ Tagesbonus  ·  Tag " + day + "/7  ·  +" + tk + (day == 7 ? "  (Meilenstein!)" : "");
                }
            }

            // Erst-Login: einmalig zur Namenswahl auffordern, wenn noch kein Name gesetzt ist.
            if (!_namePrompted && _overlay == null && (st["name"] == null || string.IsNullOrEmpty((string)st["name"])))
            {
                _namePrompted = true;
                _nameDraft = "";
                ShowNamePrompt();
            }

            // Neuer Kampf-/Sammelbericht? -> automatisch anzeigen (wie LEWZ nach Rückkehr des Marschs)
            var lb = st["lastBattle"];
            if (lb != null && lb["at"] != null)
            {
                long at = (long)lb["at"];
                if (!_battleInit) { _battleInit = true; _lastBattleAt = at; }
                else if (at != _lastBattleAt) { _lastBattleAt = at; ShowBattleReport(lb); }
            }

            if (_heroOpen) { _refreshT += Time.deltaTime; if (_refreshT > 0.5f) { _refreshT = 0f; BuildHeroModal(); } }
            else if (_questOpen) { _refreshT += Time.deltaTime; if (_refreshT > 0.5f) { _refreshT = 0f; BuildQuestModal(); } }
            else if (_vipOpen) { _refreshT += Time.deltaTime; if (_refreshT > 0.5f) { _refreshT = 0f; BuildVipModal(); } }
            else if (_bazaarOpen) { _refreshT += Time.deltaTime; if (_refreshT > 0.5f) { _refreshT = 0f; BuildBazaarModal(); } }
            else if (_combatOpen) { _refreshT += Time.deltaTime; if (_refreshT > 0.5f) { _refreshT = 0f; BuildCombatModal(); } }
            else if (_eventOpen) { _refreshT += Time.deltaTime; if (_refreshT > 0.5f) { _refreshT = 0f; BuildEventModal(); } }
            else if (_invOpen) { _refreshT += Time.deltaTime; if (_refreshT > 0.5f) { _refreshT = 0f; BuildInventoryModal(); } }
            else if (_researchOpen) { _refreshT += Time.deltaTime; if (_refreshT > 0.5f) { _refreshT = 0f; BuildResearchModal(); } }
            if (_bossOpen && _allyRebuildAt > 0f && Time.time >= _allyRebuildAt) { _allyRebuildAt = 0f; BuildBossModal(); }
            if (_chatOpen) { _refreshT += Time.deltaTime; if (_refreshT > 1f) { _refreshT = 0f; BuildChatModal(); } }   // neue Nachrichten einholen (Eingabe bleibt via _chatDraft)
            // Allianz: KEIN Dauer-Refresh (würde das Textfeld beim Tippen zurücksetzen) – nur ein verzögerter
            // Rebuild, um die asynchron geladene Liste/Info einzufangen.
            if (_allianceOpen && _allyRebuildAt > 0f && Time.time >= _allyRebuildAt) { _allyRebuildAt = 0f; BuildAllianceModal(); }
            if (_lbOpen && _allyRebuildAt > 0f && Time.time >= _allyRebuildAt) { _allyRebuildAt = 0f; BuildLeaderboardModal(); }
        }

        // ── Modale (UI Toolkit) – immer nur eines offen ──
        void ToggleHero()
        {
            bool open = !_heroOpen;
            CloseModal();
            _heroOpen = open;
            if (_heroOpen) BuildHeroModal();
        }

        void ToggleQuest()
        {
            bool open = !_questOpen;
            CloseModal();
            _questOpen = open;
            if (_questOpen) BuildQuestModal();
        }

        void ToggleVip()
        {
            bool open = !_vipOpen;
            CloseModal();
            _vipOpen = open;
            if (_vipOpen) BuildVipModal();
        }

        void ToggleBazaar()
        {
            bool open = !_bazaarOpen;
            CloseModal();
            _bazaarOpen = open;
            if (_bazaarOpen) BuildBazaarModal();
        }

        void ToggleCombat()
        {
            bool open = !_combatOpen;
            CloseModal();
            _combatOpen = open;
            if (_combatOpen) BuildCombatModal();
        }

        void ToggleAlliance()
        {
            bool open = !_allianceOpen;
            CloseModal();
            _allianceOpen = open;
            if (_allianceOpen) { _game.AllianceRefreshNow(); _allyRebuildAt = Time.time + 0.7f; BuildAllianceModal(); }
        }

        void ToggleEvent()
        {
            bool open = !_eventOpen;
            CloseModal();
            _eventOpen = open;
            if (_eventOpen) BuildEventModal();
        }

        void ToggleInventory()
        {
            bool open = !_invOpen;
            CloseModal();
            _invOpen = open;
            if (_invOpen) BuildInventoryModal();
        }

        void ToggleResearch()
        {
            bool open = !_researchOpen;
            CloseModal();
            _researchOpen = open;
            if (_researchOpen) BuildResearchModal();
        }

        void ToggleBoss()
        {
            bool open = !_bossOpen;
            CloseModal();
            _bossOpen = open;
            if (_bossOpen) { _game.BossRefresh(); _allyRebuildAt = Time.time + 0.6f; BuildBossModal(); }
        }

        void ToggleProfile()
        {
            bool open = !_profileOpen;
            CloseModal();
            _profileOpen = open;
            if (_profileOpen) BuildProfileModal();
        }

        void BuildProfileModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style; cs.width = 460; SetBg(cs, GPanel); SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.borderTopColor = C("C9895A", 0.3f);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 22; cs.paddingBottom = 22;
            _overlay.Add(card);

            var st = _game.ServerState;
            string pn = st != null && st["name"] != null ? (string)st["name"] : "Kommandant";

            var top = Row(); top.style.alignItems = Align.Center; top.style.marginBottom = 16;
            var av = AvatarImg(Avatars.Own(pn), 88); av.style.marginRight = 16; top.Add(av);
            var info = new VisualElement(); info.style.flexGrow = 1;
            var nm = new Label(pn); nm.style.color = TextPrimary; nm.style.fontSize = 24; nm.style.unityFontStyleAndWeight = FontStyle.Bold; info.Add(nm);
            var role = new Label("Kommandant"); role.style.color = Accent; role.style.fontSize = 13; role.style.marginTop = 2; info.Add(role);
            top.Add(info);
            var closeB = new VisualElement(); closeB.style.flexShrink = 0; closeB.Add(MakeButton("Schließen", CloseModal, false)); top.Add(closeB);
            card.Add(top);

            card.Add(PerkRow("Macht", Ji(st, "power").ToString("N0")));
            card.Add(PerkRow("Truppenmacht", Ji(st, "troopPower").ToString("N0")));
            card.Add(PerkRow("VIP-Rang", "VIP " + Ji(st, "vipLevel")));
            card.Add(PerkRow("Zombie-Kills", Ji(st, "zombieKills").ToString()));
            card.Add(PerkRow("Basis-Verteidigung (Mauer)", "Lv " + Ji(st, "wallLevel") + "  ·  Macht " + Ji(st, "wallMight")));
            bool inAlly = st != null && st["allianceActive"] != null && (bool)st["allianceActive"];
            card.Add(PerkRow("Allianz", inAlly ? "Mitglied" : "Keine"));

            // ── Avatar-Auswahl: 8 wählbare Kommandanten-Portraits ──
            var pickTitle = new Label("PORTRÄT WÄHLEN");
            pickTitle.style.color = TextMuted; pickTitle.style.fontSize = 12; pickTitle.style.unityFontStyleAndWeight = FontStyle.Bold;
            pickTitle.style.letterSpacing = 1.5f; pickTitle.style.marginTop = 16; pickTitle.style.marginBottom = 8; card.Add(pickTitle);

            int cur = Avatars.OwnIndex(pn);
            var grid = new VisualElement(); grid.style.flexDirection = FlexDirection.Row; grid.style.flexWrap = Wrap.Wrap;
            grid.style.justifyContent = Justify.SpaceBetween; card.Add(grid);
            for (int i = 0; i < Avatars.PlayerVariantCount; i++)
            {
                int idx = i;
                var cell = new VisualElement();
                cell.style.width = 92; cell.style.height = 92; cell.style.marginBottom = 8;
                cell.style.alignItems = Align.Center; cell.style.justifyContent = Justify.Center;
                SetRadius(cell.style, 12);
                bool sel = idx == cur;
                cell.style.backgroundColor = sel ? C("C9895A", 0.18f) : C("000000", 0.22f);
                SetBorder(cell.style, sel ? 2 : 1, sel ? Accent : Border);
                var img = AvatarImg(Avatars.PlayerVariant(idx), 74); cell.Add(img);
                cell.RegisterCallback<ClickEvent>(_ => { Avatars.SetOwnIndex(idx); RefreshOwnAvatar(pn); BuildProfileModal(); });
                grid.Add(cell);
            }
            // Grid mit 4 Spalten: Platzhalter, damit letzte Reihe links bündig bleibt
            for (int f = 0; f < 4; f++) { var sp = new VisualElement(); sp.style.width = 92; sp.style.height = 0; grid.Add(sp); }
        }

        // Eigenes Avatar-Bild überall aktualisieren, nachdem eine neue Variante gewählt wurde.
        void RefreshOwnAvatar(string pn)
        {
            if (_pAvatar != null) { _pAvatar.image = Avatars.Own(pn); _pAvatar.userData = "own:" + Avatars.OwnIndex(pn); }
        }

        void ToggleChat()
        {
            bool open = !_chatOpen;
            CloseModal();
            _chatOpen = open;
            if (_chatOpen) { _game.JoinAllianceChat(); BuildChatModal(); }
        }

        void ToggleReports()
        {
            bool open = !_reportsOpen;
            CloseModal();
            _reportsOpen = open;
            if (_reportsOpen) BuildReportsModal();
        }

        void ToggleLeaderboard()
        {
            bool open = !_lbOpen;
            CloseModal();
            _lbOpen = open;
            if (_lbOpen)
            {
                _nameDraft = _game.ServerState != null && _game.ServerState["name"] != null ? (string)_game.ServerState["name"] : "";
                _game.LeaderboardRefresh(_lbBoard); _allyRebuildAt = Time.time + 0.6f; BuildLeaderboardModal();
            }
        }

        void CloseModal()
        {
            _heroOpen = false;
            _questOpen = false;
            _vipOpen = false;
            _bazaarOpen = false;
            _combatOpen = false;
            _allianceOpen = false;
            _lbOpen = false;
            _eventOpen = false;
            _invOpen = false;
            _bossOpen = false;
            _chatOpen = false;
            _reportsOpen = false;
            _researchOpen = false;
            _profileOpen = false;
            if (_navFlyout != null) { _navFlyout.style.display = DisplayStyle.None; _navHub = null; }
            if (_overlay != null) { _overlay.RemoveFromHierarchy(); _overlay = null; }
        }

        void BuildHeroModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 680; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 14;
            var title = new Label("Helden"); title.style.color = TextPrimary; title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.Add(title);
            var sub = new Label("kleine Klassen-Boni + 10-min-Fähigkeit"); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginLeft = 12; header.Add(sub);
            var sp = new VisualElement(); sp.style.flexGrow = 1; header.Add(sp);
            int tokens = _game.ServerState != null && _game.ServerState["tokens"] != null ? (int)_game.ServerState["tokens"] : 0;
            var tk = new Label("◆ " + tokens); tk.style.color = Accent; tk.style.fontSize = 18; tk.style.unityFontStyleAndWeight = FontStyle.Bold; tk.style.marginRight = 14; header.Add(tk);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);
            var heroes = _game.ServerState != null ? _game.ServerState["heroes"] : null;
            if (heroes != null) foreach (var h in heroes) scroll.Add(HeroRow(h));
        }

        VisualElement HeroRow(JToken h)
        {
            long now = Base3D.NowUnix();
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            rs.backgroundColor = BgCard; SetRadius(rs, 12); SetBorder(rs, 1, Border);
            rs.paddingLeft = 16; rs.paddingRight = 16; rs.paddingTop = 12; rs.paddingBottom = 12; rs.marginBottom = 10;

            var av = AvatarImg(Avatars.Hero((string)h["id"]), 64); av.style.marginRight = 14; row.Add(av);
            var left = new VisualElement(); left.style.flexGrow = 1;
            var nameRow = Row(); nameRow.style.alignItems = Align.Center;
            var nm = new Label((string)h["name"]); nm.style.color = TextPrimary; nm.style.fontSize = 19; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.marginRight = 10; nameRow.Add(nm);
            foreach (var c in h["classes"]) nameRow.Add(Chip((string)c));
            left.Add(nameRow);
            // Level als Sternprogression (LEWZ) statt Text-Chip.
            if (h["owned"] != null && (bool)h["owned"])
            {
                var pips = LevelPips((int)h["level"], (int)h["maxLevel"], C("E8C860")); pips.style.marginTop = 5; left.Add(pips);
            }
            var desc = new Label((string)h["desc"]); desc.style.color = C("8B95A0"); desc.style.fontSize = 13; desc.style.marginTop = 5; desc.style.whiteSpace = WhiteSpace.Normal; left.Add(desc);
            var ab = new Label((string)h["abilityName"] + ": " + (string)h["abilityDesc"]); ab.style.color = C("63B4D4"); ab.style.fontSize = 13; ab.style.marginTop = 2; ab.style.whiteSpace = WhiteSpace.Normal; left.Add(ab);
            row.Add(left);

            bool owned = (bool)h["owned"]; int cost = (int)h["cost"]; string id = (string)h["id"];
            VisualElement action;
            if (!owned) action = MakeButton("Rekrutieren  ◆" + cost, () => { _game.HeroRecruit(id); BuildHeroModal(); }, true);
            else
            {
                long bu = (long)h["buffUntil"], cu = (long)h["cooldownUntil"];
                VisualElement abil;
                if (bu > now) abil = MakeTag("Aktiv " + Mmss(bu - now), C("A7E051"));
                else if (cu > now) abil = MakeTag("Bereit " + Mmss(cu - now), C("8B95A0"));
                else abil = MakeButton((string)h["abilityName"], () => { _game.HeroAbility(id); BuildHeroModal(); }, true);
                var col = new VisualElement(); col.style.flexDirection = FlexDirection.Column;
                col.Add(abil);
                int lv = (int)h["level"], mx = (int)h["maxLevel"];
                if (lv < mx) { int uc = (int)h["upgradeCost"]; var up = MakeButton("Aufwerten  ◆" + uc, () => { _game.HeroUpgrade(id); BuildHeroModal(); }, false); up.style.marginTop = 6; col.Add(up); }
                else { var mxt = MakeTag("Max. Stufe", Hazard); mxt.style.marginTop = 6; col.Add(mxt); }
                action = col;
            }
            action.style.marginLeft = 12; action.style.minWidth = 190;
            row.Add(action);
            return row;
        }

        // ── Aufgaben-Modal (Wachstums-Quests) ──
        void BuildQuestModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 680; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 14;
            var title = new Label("Aufgaben"); title.style.color = TextPrimary; title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.Add(title);
            var sub = new Label("Meilensteine – Belohnungen für deinen Aufbau"); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginLeft = 12; header.Add(sub);
            var sp = new VisualElement(); sp.style.flexGrow = 1; header.Add(sp);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);
            var dailies = _game.ServerState != null ? _game.ServerState["dailyQuests"] : null;
            if (dailies != null)
            {
                scroll.Add(SectionLabel("Tägliche Missionen  ·  Reset um Mitternacht"));
                foreach (var dq in dailies) scroll.Add(DailyQuestRow(dq));
                scroll.Add(SectionLabel("Wachstum"));
            }
            var quests = _game.ServerState != null ? _game.ServerState["quests"] : null;
            if (quests != null) foreach (var q in quests) scroll.Add(QuestRow(q));
        }

        Label SectionLabel(string text)
        {
            var l = new Label(text);
            l.style.color = Hazard; l.style.fontSize = 13; l.style.unityFontStyleAndWeight = FontStyle.Bold;
            l.style.marginTop = 6; l.style.marginBottom = 8;
            return l;
        }

        void BuildEventModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 680; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 14;
            var title = new Label("Events & Challenges"); title.style.color = TextPrimary; title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold; header.Add(title);
            var sub = new Label("Speedups aktiv verdienen – kein Echtgeld"); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginLeft = 12; header.Add(sub);
            var spc = new VisualElement(); spc.style.flexGrow = 1; header.Add(spc);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            var ev = _game.ServerState != null ? _game.ServerState["event"] : null;
            if (ev == null) { card.Add(new Label("Lade …")); return; }
            long nowU = _game.ServerState["serverTimeUnix"] != null ? (long)_game.ServerState["serverTimeUnix"] : 0;

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);

            scroll.Add(SectionLabel("Fokus-Event  ·  alle 3 Stunden neu"));
            scroll.Add(EventBlock((string)ev["name"], (string)ev["desc"], SpKindLabel((string)ev["spKind"]), Ji(ev, "points"), ev["milestones"], (long)ev["endUnix"] - nowU));
            if (ev["next"] != null && ev["next"]["name"] != null)
            {
                var nx = new Label("Danach:  " + (string)ev["next"]["name"]); nx.style.color = C("8B95A0"); nx.style.fontSize = 12; nx.style.marginBottom = 14; scroll.Add(nx);
            }

            var daily = ev["daily"];
            if (daily != null)
            {
                scroll.Add(SectionLabel("Tages-Challenge  ·  zählt JEDE Aktivität"));
                scroll.Add(EventBlock("Aktiv-Bonus des Tages", "Je aktiver du heute spielst, desto mehr Speedups", "General-Speedups", Ji(daily, "points"), daily["milestones"], (long)daily["endUnix"] - nowU));
            }
        }

        VisualElement EventBlock(string name, string desc, string spLabel, int points, JToken milestones, long remSec)
        {
            var block = new VisualElement();
            var bs = block.style;
            bs.backgroundColor = BgCard; SetRadius(bs, 12); SetBorder(bs, 1, Border);
            bs.paddingLeft = 16; bs.paddingRight = 16; bs.paddingTop = 14; bs.paddingBottom = 14; bs.marginBottom = 12;

            var top = Row(); top.style.alignItems = Align.Center;
            var nm = new Label(name); nm.style.color = TextPrimary; nm.style.fontSize = 19; nm.style.unityFontStyleAndWeight = FontStyle.Bold; top.Add(nm);
            var gp = new VisualElement(); gp.style.flexGrow = 1; top.Add(gp);
            top.Add(MakeTag(FmtDur(remSec), Hazard));
            block.Add(top);

            var d = new Label(desc); d.style.color = C("8B95A0"); d.style.fontSize = 13; d.style.marginTop = 3; d.style.whiteSpace = WhiteSpace.Normal; block.Add(d);
            var rk = new Label("Belohnt:  " + spLabel + "     Fortschritt:  " + points + " Punkte"); rk.style.color = C("63B4D4"); rk.style.fontSize = 13; rk.style.marginTop = 6; block.Add(rk);

            int maxPts = 1;
            if (milestones != null) foreach (var m in milestones) { int mp = Ji(m, "points"); if (mp > maxPts) maxPts = mp; }
            var track = new VisualElement(); var ts = track.style; ts.height = 10; ts.marginTop = 10; ts.marginBottom = 8; SetRadius(ts, 5); ts.backgroundColor = C("0E1114");
            var fill = new VisualElement(); var fs = fill.style; fs.height = 10; SetRadius(fs, 5); fs.backgroundColor = Hazard;
            fs.width = Length.Percent(Mathf.Clamp01((float)points / maxPts) * 100f);
            track.Add(fill); block.Add(track);

            if (milestones != null) foreach (var m in milestones)
            {
                var mr = Row(); mr.style.alignItems = Align.Center; mr.style.marginTop = 4;
                bool reached = m["reached"] != null && (bool)m["reached"];
                var lab = new Label((reached ? "" : "•  ") + Ji(m, "points") + " Punkte"); lab.style.color = reached ? C("A7E051") : TextPrimary; lab.style.fontSize = 13; lab.style.minWidth = 120; mr.Add(lab);
                string extra = (Ji(m, "tokens") > 0 ? "   +" + Ji(m, "tokens") + " Tokens" : "") + (Ji(m, "vip") > 0 ? "   +" + Ji(m, "vip") + " VIP" : "");
                var rew = new Label("+" + Ji(m, "sp") + " min Speedup" + extra); rew.style.color = reached ? C("A7E051") : C("8B95A0"); rew.style.fontSize = 13; mr.Add(rew);
                block.Add(mr);
            }
            return block;
        }

        string SpKindLabel(string k)
        {
            switch (k) { case "build": return "Bau-Speedups"; case "train": return "Ausbildungs-Speedups"; case "research": return "Forschungs-Speedups"; case "heal": return "Heil-Speedups"; default: return "General-Speedups"; }
        }

        string FmtDur(long sec)
        {
            if (sec < 0) sec = 0;
            long h = sec / 3600, m = (sec % 3600) / 60;
            return h > 0 ? ("noch " + h + "h " + m + "m") : ("noch " + m + "m");
        }

        void BuildInventoryModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 680; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 14;
            var title = new Label("Inventar"); title.style.color = TextPrimary; title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold; header.Add(title);
            var sub = new Label("Vorräte & einsetzbare Gegenstände"); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginLeft = 12; header.Add(sub);
            var spc = new VisualElement(); spc.style.flexGrow = 1; header.Add(spc);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);

            // Speedup-Töpfe (automatisch beim Beschleunigen verbraucht – erst Kategorie, dann General).
            var sp = _game.ServerState != null ? _game.ServerState["speedups"] : null;
            scroll.Add(SectionLabel("Speedup-Vorräte  ·  automatisch beim Beschleunigen genutzt"));
            var pools = Row(); pools.style.flexWrap = Wrap.Wrap; pools.style.marginBottom = 10;
            pools.Add(SpPoolTag("General", sp != null ? Ji(sp, "general") : 0));
            pools.Add(SpPoolTag("Bau", sp != null ? Ji(sp, "build") : 0));
            pools.Add(SpPoolTag("Ausbildung", sp != null ? Ji(sp, "train") : 0));
            pools.Add(SpPoolTag("Forschung", sp != null ? Ji(sp, "research") : 0));
            pools.Add(SpPoolTag("Heilung", sp != null ? Ji(sp, "heal") : 0));
            scroll.Add(pools);

            // Einsetzbare Gegenstände.
            scroll.Add(SectionLabel("Gegenstände  ·  einsetzen, wann du willst"));
            var items = _game.ServerState != null ? _game.ServerState["items"] : null;
            bool any = false;
            if (items != null) foreach (var it in items) { any = true; scroll.Add(ItemRow(it)); }
            if (!any)
            {
                var empty = new Label("Noch keine Gegenstände – verdiene sie über Aufgaben, Tages-Challenge und Events."); empty.style.color = C("8B95A0"); empty.style.fontSize = 14; empty.style.whiteSpace = WhiteSpace.Normal; empty.style.marginTop = 4; scroll.Add(empty);
            }
        }

        // ── Forschungsfenster (UITK-Migration des alten IMGUI-Labor-Panels) ──
        void BuildResearchModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 700; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel); SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var st = _game.ServerState;
            int lab = st != null ? Ji(st, "labLevel") : 0;

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 6;
            var title = new Label("Forschung"); title.style.color = C("63B4D4"); title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold; header.Add(title);
            var sub = new Label("Labor Lv " + lab + "  ·  dauerhafte Boni"); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginLeft = 12; header.Add(sub);
            var spc = new VisualElement(); spc.style.flexGrow = 1; header.Add(spc);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            // Aktueller Bonus-Überblick als Stat-Kacheln.
            var bon = st != null ? st["bonuses"] : null;
            if (bon != null)
            {
                var bgrid = new VisualElement(); bgrid.style.flexDirection = FlexDirection.Row; bgrid.style.flexWrap = Wrap.Wrap; bgrid.style.marginBottom = 6;
                bgrid.Add(StatChip("PROD", "+" + PctD(bon["prodAll"]) + "%", C("7BC96F")));
                bgrid.Add(StatChip("NAHRUNG", "+" + PctD(bon["prodFood"]) + "%", C("A7E051")));
                bgrid.Add(StatChip("ANGRIFF", "+" + PctD(bon["atk"]) + "%", C("E4573A")));
                bgrid.Add(StatChip("PANZER", "+" + PctD(bon["def"]) + "%", C("63B4D4")));
                card.Add(bgrid);
            }

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);

            // Laufende Forschung (Fortschrittsbalken + Fertigstellen).
            var researching = st != null ? st["researching"] : null;
            bool busy = researching != null && researching.Type != JTokenType.Null;
            if (busy)
            {
                long now = _game.ServerNow();
                long fin = (long)researching["finishUnix"]; int total = Ji(researching, "totalSeconds");
                long rem = System.Math.Max(0, fin - now);
                float frac = total > 0 ? Mathf.Clamp01(1f - (float)rem / total) : 1f;
                var block = new VisualElement(); block.style.backgroundColor = C("000000", 0.28f); SetRadius(block.style, 12); SetBorder(block.style, 1, C("63B4D4", 0.35f));
                block.style.paddingLeft = 14; block.style.paddingRight = 14; block.style.paddingTop = 12; block.style.paddingBottom = 12; block.style.marginBottom = 12;
                var hl = new Label("Forscht: " + (string)researching["name"] + "  ·  " + FmtDur(rem)); hl.style.color = TextPrimary; hl.style.fontSize = 15; hl.style.unityFontStyleAndWeight = FontStyle.Bold; block.Add(hl);
                var track = new VisualElement(); track.style.height = 10; SetRadius(track.style, 5); track.style.backgroundColor = C("0E1114"); track.style.marginTop = 8; track.style.marginBottom = 10;
                var fill = new VisualElement(); fill.style.height = 10; SetRadius(fill.style, 5); fill.style.backgroundColor = C("63B4D4"); fill.style.width = Length.Percent(frac * 100f); track.Add(fill); block.Add(track);
                var fin2 = MakeButton("Fertigstellen  ·  " + FmtDur(rem), () => { _game.SpeedupResearch(); }, true); fin2.style.height = 42; block.Add(fin2);
                scroll.Add(block);
            }

            // Techs nach Kategorie gruppiert (aus der id abgeleitet).
            var list = st != null ? st["researchable"] : null;
            if (list == null) { scroll.Add(InfoLabel("Lade Forschung …")); return; }
            string[] cats = { "econ", "mil", "def" };
            string[] catLabels = { "Wirtschaft", "Militär", "Verteidigung" };
            Color[] catColors = { C("7BC96F"), C("E4573A"), C("63B4D4") };
            for (int ci = 0; ci < cats.Length; ci++)
            {
                bool first = true;
                foreach (var r in list)
                {
                    if (ResearchCategory((string)r["id"]) != cats[ci]) continue;
                    if (first) { scroll.Add(SectionLabel(catLabels[ci])); first = false; }
                    scroll.Add(ResearchRow(r, busy, catColors[ci]));
                }
            }
        }

        static string ResearchCategory(string id)
        {
            if (string.IsNullOrEmpty(id)) return "econ";
            if (id.StartsWith("mil")) return "mil";
            if (id.StartsWith("def")) return "def";
            return "econ";
        }
        static string PctD(JToken v) { double d = v != null ? (double)v : 0; return Mathf.RoundToInt((float)d * 100f).ToString(); }

        VisualElement ResearchRow(JToken r, bool labBusy, Color accent)
        {
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            rs.backgroundColor = BgCard; SetRadius(rs, 12); SetBorder(rs, 1, Border);
            rs.borderLeftWidth = 3; rs.borderLeftColor = new Color(accent.r, accent.g, accent.b, 0.6f);
            rs.paddingLeft = 14; rs.paddingRight = 16; rs.paddingTop = 12; rs.paddingBottom = 12; rs.marginBottom = 8;

            string id = (string)r["id"], name = (string)r["name"];
            int lv = Ji(r, "level"), max = Ji(r, "maxLevel"), ul = Ji(r, "unlockLab");
            bool unlocked = r["unlocked"] != null && (bool)r["unlocked"], maxed = lv >= max;

            var left = new VisualElement(); left.style.flexGrow = 1;
            var nameRow = Row(); nameRow.style.alignItems = Align.Center;
            var nm = new Label(name); nm.style.color = TextPrimary; nm.style.fontSize = 16; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.marginRight = 10; nameRow.Add(nm);
            nameRow.Add(LevelPips(lv, max, accent));
            left.Add(nameRow);
            var desc = new Label((string)r["desc"]); desc.style.color = C("8B95A0"); desc.style.fontSize = 12; desc.style.marginTop = 4; desc.style.whiteSpace = WhiteSpace.Normal; left.Add(desc);
            if (unlocked && !maxed)
            {
                var cost = new Label(FormatCost(r["nextCost"]) + "   ·   " + FmtDur(Ji(r, "nextSeconds"))); cost.style.color = C("63B4D4"); cost.style.fontSize = 12; cost.style.marginTop = 4; cost.style.whiteSpace = WhiteSpace.Normal; left.Add(cost);
            }
            row.Add(left);

            VisualElement action;
            if (!unlocked) action = MakeTag("Ab Labor " + ul, C("8B95A0"));
            else if (maxed) action = MakeTag("MAX", Hazard);
            else if (labBusy) action = MakeTag("Labor beschäftigt", C("8B95A0"));
            else action = MakeButton("Erforschen  Lv " + (lv + 1), () => { _game.StartResearch(id); BuildResearchModal(); }, true);
            action.style.marginLeft = 12; action.style.minWidth = 150;
            row.Add(action);
            return row;
        }

        void BuildBossModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 620; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 14;
            int bLvl = _game.BossData != null ? Ji(_game.BossData, "level") : 1;
            var bav = AvatarImg(Avatars.Enemy(Mathf.Max(1, bLvl), true), 48); bav.style.marginRight = 12; header.Add(bav);
            var title = new Label("Weltboss"); title.style.color = C("E4573A"); title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold; header.Add(title);
            var sub = new Label("Gemeinsames Ziel – jeder Treffer zählt & belohnt"); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginLeft = 12; header.Add(sub);
            var spc = new VisualElement(); spc.style.flexGrow = 1; header.Add(spc);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            var b = _game.BossData;
            if (b == null || b["level"] == null) { card.Add(InfoLabel("Lade Weltboss …")); return; }
            int lvl = Ji(b, "level"), hp = Ji(b, "hp"), maxHp = Ji(b, "maxHp");
            int myMight = Ji(b, "myMight"), energy = Ji(b, "energy"), cost = Ji(b, "energyCost");

            card.Add(PerkRow("Boss-Stufe", lvl.ToString()));
            var hpLabel = new Label("Leben  " + hp.ToString("N0") + " / " + maxHp.ToString("N0")); hpLabel.style.color = TextPrimary; hpLabel.style.fontSize = 15; hpLabel.style.marginTop = 10; hpLabel.style.marginBottom = 6; card.Add(hpLabel);
            var track = new VisualElement(); var ts = track.style; ts.height = 16; SetRadius(ts, 8); ts.backgroundColor = C("0E1114"); ts.marginBottom = 12;
            var fill = new VisualElement(); var fs = fill.style; fs.height = 16; SetRadius(fs, 8); fs.backgroundColor = C("E4573A");
            fs.width = Length.Percent(maxHp > 0 ? Mathf.Clamp01((float)hp / maxHp) * 100f : 0f); track.Add(fill); card.Add(track);

            if (b["topName"] != null && !string.IsNullOrEmpty((string)b["topName"]))
                card.Add(PerkRow("Höchster Treffer", Ji(b, "topDamage").ToString("N0") + "  ·  " + (string)b["topName"]));
            card.Add(PerkRow("Deine Macht (= Schaden/Treffer)", myMight.ToString("N0")));
            card.Add(PerkRow("Energie", energy + " / Kosten " + cost));

            var attackRow = Row(); attackRow.style.marginTop = 14; attackRow.style.justifyContent = Justify.Center;
            if (energy < cost) attackRow.Add(MakeTag("Nicht genug Energie", C("E4573A")));
            else if (myMight <= 0) attackRow.Add(MakeTag("Keine Truppen zuhause", C("8B95A0")));
            else { var atk = MakeButton("Angreifen  (-" + cost + " Energie)", () => { _game.BossAttack(); _allyRebuildAt = Time.time + 0.5f; }, true); atk.style.minWidth = 260; attackRow.Add(atk); }
            card.Add(attackRow);
        }

        void BuildChatModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 620; cs.height = Length.Percent(80);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 12;
            var title = new Label("Chat"); title.style.color = C("A7E051"); title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold; header.Add(title);
            var conn = new Label(_game.ChatConnected ? "verbunden" : "offline"); conn.style.color = _game.ChatConnected ? C("A7E051") : C("E4573A"); conn.style.fontSize = 12; conn.style.marginLeft = 12; header.Add(conn);
            var sp = new VisualElement(); sp.style.flexGrow = 1; header.Add(sp);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            var tabs = Row(); tabs.style.marginBottom = 10;
            var tw = MakeButton("Welt", () => { _chatAlliance = false; BuildChatModal(); }, !_chatAlliance); tw.style.marginRight = 8; tabs.Add(tw);
            tabs.Add(MakeButton("Allianz", () => { _chatAlliance = true; _game.JoinAllianceChat(); BuildChatModal(); }, _chatAlliance));
            card.Add(tabs);

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; scroll.style.marginBottom = 10; card.Add(scroll);
            if (_chatAlliance && !_game.AllianceChatReady)
                scroll.Add(InfoLabel("Tritt einer Allianz bei, um den Allianz-Chat zu nutzen."));
            else
            {
                var lines = _game.ChatLines(_chatAlliance);
                if (lines.Length == 0) scroll.Add(InfoLabel(_chatAlliance ? "Noch keine Allianz-Nachrichten." : "Noch keine Welt-Nachrichten. Sei der Erste!"));
                else foreach (var ln in lines)
                {
                    int sep = ln.IndexOf("|~|");
                    string user = sep >= 0 ? ln.Substring(0, sep) : "?";
                    string text = sep >= 0 ? ln.Substring(sep + 3) : ln;
                    var mrow = Row(); mrow.style.alignItems = Align.FlexStart; mrow.style.marginBottom = 8;
                    var mav = AvatarImg(Avatars.Player(user), 32); mav.style.marginRight = 10; mav.style.marginTop = 1; mrow.Add(mav);
                    var body = new VisualElement(); body.style.flexGrow = 1;
                    var un = new Label(user); un.style.color = Accent; un.style.fontSize = 13; un.style.unityFontStyleAndWeight = FontStyle.Bold; body.Add(un);
                    var tx = new Label(text); tx.style.color = TextPrimary; tx.style.fontSize = 14; tx.style.whiteSpace = WhiteSpace.Normal; body.Add(tx);
                    mrow.Add(body); scroll.Add(mrow);
                }
            }

            var inputRow = Row(); inputRow.style.alignItems = Align.Center;
            var tf = new TextField(); tf.value = _chatDraft; tf.RegisterValueChangedCallback(e => _chatDraft = e.newValue);
            tf.style.flexGrow = 1; tf.style.marginRight = 10; tf.style.height = 40; inputRow.Add(tf);
            bool canSend = _game.ChatConnected && (!_chatAlliance || _game.AllianceChatReady);
            var send = MakeButton("Senden", () => { if (!string.IsNullOrEmpty(_chatDraft)) { _game.SendChat(_chatDraft, _chatAlliance); _chatDraft = ""; _refreshT = 1.1f; } }, canSend);
            inputRow.Add(send);
            card.Add(inputRow);
        }

        VisualElement SpPoolTag(string label, int minutes)
        {
            bool has = minutes > 0;
            var t = new VisualElement();
            var s = t.style;
            s.flexDirection = FlexDirection.Row; s.alignItems = Align.Center;
            s.backgroundColor = C("000000", 0.28f); SetRadius(s, 11); SetBorder(s, 1, has ? C("63B4D4", 0.35f) : Border);
            s.borderTopColor = has ? C("63B4D4", 0.5f) : Border;
            s.paddingLeft = 8; s.paddingRight = 12; s.paddingTop = 7; s.paddingBottom = 7; s.marginRight = 8; s.marginBottom = 8;
            var ic = new Image { image = Icons.Get("speedup") }; ic.style.width = 22; ic.style.height = 22; ic.style.marginRight = 8; ic.style.opacity = has ? 1f : 0.4f; t.Add(ic);
            var col = new VisualElement();
            var l = new Label(label); l.style.color = C("8B95A0"); l.style.fontSize = 11; l.style.unityFontStyleAndWeight = FontStyle.Bold; col.Add(l);
            var v = new Label(minutes + " min"); v.style.color = has ? C("63B4D4") : C("6A6A62"); v.style.fontSize = 15; v.style.unityFontStyleAndWeight = FontStyle.Bold; col.Add(v);
            t.Add(col);
            return t;
        }

        // Passendes Icon je Gegenstand (aus der ID abgeleitet).
        string IconForItem(string id)
        {
            if (string.IsNullOrEmpty(id)) return "token";
            string s = id.ToLowerInvariant();
            if (s.Contains("speed") || s.Contains("skip")) return "speedup";
            if (s.Contains("shield") || s.Contains("schild")) return "vip";
            if (s.Contains("energy") || s.Contains("energie")) return "energy";
            if (s.Contains("food") || s.Contains("nahrung")) return "food";
            if (s.Contains("wood") || s.Contains("material")) return "wood";
            if (s.Contains("steel") || s.Contains("stahl")) return "steel";
            if (s.Contains("fuel") || s.Contains("treib")) return "fuel";
            if (s.Contains("gold")) return "gold";
            if (s.Contains("might") || s.Contains("macht") || s.Contains("boost")) return "might";
            return "token";
        }

        VisualElement ItemRow(JToken it)
        {
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            rs.backgroundColor = BgCard; SetRadius(rs, 12); SetBorder(rs, 1, Border);
            rs.paddingLeft = 16; rs.paddingRight = 16; rs.paddingTop = 12; rs.paddingBottom = 12; rs.marginBottom = 10;

            string id = (string)it["id"];
            int count = Ji(it, "count");

            // Führendes Icon-Tile mit Count-Badge (LEWZ-Item-Slot).
            var slot = new VisualElement();
            slot.style.width = 52; slot.style.height = 52; SetRadius(slot.style, 11); slot.style.marginRight = 14; slot.style.flexShrink = 0;
            slot.style.alignItems = Align.Center; slot.style.justifyContent = Justify.Center;
            slot.style.backgroundColor = C("0A0B0D", 0.9f); SetBorder(slot.style, 2, C("E8B978", 0.55f)); slot.style.borderTopColor = C("E8B978", 0.7f);
            var iic = new Image { image = Icons.Get(IconForItem(id)) }; iic.style.width = 34; iic.style.height = 34; slot.Add(iic);
            var badge = new Label("×" + count); badge.style.position = Position.Absolute; badge.style.bottom = -6; badge.style.right = -6;
            badge.style.color = DarkInk; badge.style.fontSize = 11; badge.style.unityFontStyleAndWeight = FontStyle.Bold;
            SetBg(badge.style, GPrimary); SetRadius(badge.style, 8); badge.style.paddingLeft = 6; badge.style.paddingRight = 6; badge.style.paddingTop = 1; badge.style.paddingBottom = 1;
            SetBorder(badge.style, 1, C("FFD68C", 0.7f)); slot.Add(badge);
            row.Add(slot);

            var left = new VisualElement(); left.style.flexGrow = 1;
            var nameRow = Row(); nameRow.style.alignItems = Align.Center;
            var nm = new Label((string)it["name"]); nm.style.color = TextPrimary; nm.style.fontSize = 17; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.marginRight = 10; nameRow.Add(nm);
            left.Add(nameRow);
            var d = new Label((string)it["desc"]); d.style.color = C("63B4D4"); d.style.fontSize = 13; d.style.marginTop = 5; d.style.whiteSpace = WhiteSpace.Normal; left.Add(d);
            row.Add(left);

            var use = MakeButton("Benutzen", () => { _game.UseItem(id); BuildInventoryModal(); }, true);
            use.style.marginLeft = 12; use.style.minWidth = 150;
            row.Add(use);
            return row;
        }

        VisualElement DailyQuestRow(JToken q)
        {
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            rs.backgroundColor = BgCard; SetRadius(rs, 12); SetBorder(rs, 1, Border);
            rs.paddingLeft = 16; rs.paddingRight = 16; rs.paddingTop = 12; rs.paddingBottom = 12; rs.marginBottom = 10;

            int prog = Ji(q, "progress"), need = Ji(q, "need");
            bool done = q["done"] != null && (bool)q["done"];
            bool claimed = q["claimed"] != null && (bool)q["claimed"];
            string id = (string)q["id"];

            var left = new VisualElement(); left.style.flexGrow = 1;
            var nameRow = Row(); nameRow.style.alignItems = Align.Center;
            var nm = new Label((string)q["desc"]); nm.style.color = TextPrimary; nm.style.fontSize = 17; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.marginRight = 10; nameRow.Add(nm);
            nameRow.Add(Chip(prog + "/" + need));
            left.Add(nameRow);
            var rew = new Label("Belohnung:  " + FormatReward(q["reward"])); rew.style.color = C("63B4D4"); rew.style.fontSize = 13; rew.style.marginTop = 5; rew.style.whiteSpace = WhiteSpace.Normal; left.Add(rew);
            row.Add(left);

            VisualElement action;
            if (claimed) action = MakeTag("Abgeholt", C("8B95A0"));
            else if (done) action = MakeButton("Abholen", () => { _game.DailyQuestClaim(id); BuildQuestModal(); }, true);
            else action = MakeTag(prog + "/" + need, Hazard);
            action.style.marginLeft = 12; action.style.minWidth = 150;
            row.Add(action);
            return row;
        }

        VisualElement QuestRow(JToken q)
        {
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            rs.backgroundColor = BgCard; SetRadius(rs, 12); SetBorder(rs, 1, Border);
            rs.paddingLeft = 16; rs.paddingRight = 16; rs.paddingTop = 12; rs.paddingBottom = 12; rs.marginBottom = 10;

            var left = new VisualElement(); left.style.flexGrow = 1;
            var nm = new Label((string)q["desc"]); nm.style.color = TextPrimary; nm.style.fontSize = 18; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.whiteSpace = WhiteSpace.Normal; left.Add(nm);
            var rew = new Label("Belohnung:  " + FormatReward(q["reward"])); rew.style.color = C("63B4D4"); rew.style.fontSize = 13; rew.style.marginTop = 5; rew.style.whiteSpace = WhiteSpace.Normal; left.Add(rew);
            row.Add(left);

            bool done = q["done"] != null && (bool)q["done"];
            bool claimed = q["claimed"] != null && (bool)q["claimed"];
            string id = (string)q["id"];
            VisualElement action;
            if (claimed) action = MakeTag("Abgeholt", C("8B95A0"));
            else if (done) action = MakeButton("Abholen", () => { _game.QuestClaim(id); BuildQuestModal(); }, true);
            else action = MakeTag("Offen", Hazard);
            action.style.marginLeft = 12; action.style.minWidth = 150;
            row.Add(action);
            return row;
        }

        string FormatReward(JToken r)
        {
            if (r == null || r.Type != JTokenType.Object) return "";
            var parts = new System.Collections.Generic.List<string>();
            foreach (JProperty p in ((JObject)r).Properties())
            {
                // Gegenstände sind ein Objekt { id: anzahl } – nicht als int behandeln.
                if (p.Value != null && p.Value.Type == JTokenType.Object)
                {
                    foreach (JProperty ip in ((JObject)p.Value).Properties())
                        parts.Add((int)ip.Value + "× " + ItemName(ip.Name));
                    continue;
                }
                string lbl;
                switch (p.Name)
                {
                    case "tokens": lbl = "◆ Tokens"; break;
                    case "food": lbl = "Nahrung"; break;
                    case "wood": lbl = "Material"; break;
                    case "steel": lbl = "Stahl"; break;
                    case "fuel": lbl = "Treibstoff"; break;
                    case "speedup": lbl = "Speedup-Min"; break;
                    case "spBuild": lbl = "Bau-Speedup"; break;
                    case "spTrain": lbl = "Ausbild.-Speedup"; break;
                    case "spResearch": lbl = "Forsch.-Speedup"; break;
                    case "vip": lbl = "VIP-Punkte"; break;
                    default: lbl = p.Name; break;
                }
                parts.Add((int)p.Value + " " + lbl);
            }
            return string.Join("   ·   ", parts);
        }

        string ItemName(string id)
        {
            switch (id)
            {
                case "crate_food": return "Nahrungskiste";
                case "crate_wood": return "Materialkiste";
                case "crate_steel": return "Stahlkiste";
                case "crate_fuel": return "Treibstoffkiste";
                case "sp_general": return "Speedup 60m";
                case "sp_build": return "Bau-Speedup 60m";
                case "sp_train": return "Ausbild.-Speedup 60m";
                default: return id;
            }
        }

        // ── Kampf-/Sammelbericht (erscheint automatisch nach Rückkehr) ──
        void ShowBattleReport(JToken lb)
        {
            CloseModal();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 520; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            string mode = lb["mode"] != null ? (string)lb["mode"] : "";
            bool gather = mode == "gather";
            bool pvpAtk = mode == "pvp";
            bool pvpDef = mode == "pvp_defense";
            bool win = lb["win"] != null && (bool)lb["win"];

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 14;
            string titleTxt = gather ? "Sammeln abgeschlossen"
                : pvpAtk ? (win ? "Raid erfolgreich!" : "Raid gescheitert")
                : pvpDef ? (win ? "Basis verteidigt!" : "Basis geplündert!")
                : (win ? "Sieg!" : "Niederlage");
            var title = new Label(titleTxt);
            title.style.color = gather ? Accent : (win ? C("A7E051") : C("E4573A"));
            title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.Add(title);
            string subTxt = pvpAtk ? ("gegen " + (lb["defenderName"] != null ? (string)lb["defenderName"] : "Überlebender"))
                : pvpDef ? ("Angreifer: " + (lb["attackerName"] != null ? (string)lb["attackerName"] : "Unbekannt"))
                : (!gather ? "Nest Stufe " + Ji(lb, "level") : "");
            if (subTxt != "") { var sub = new Label(subTxt); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginLeft = 12; header.Add(sub); }
            var sp = new VisualElement(); sp.style.flexGrow = 1; header.Add(sp);
            if (pvpDef && lb["attackerId"] != null)
            {
                string atkId = (string)lb["attackerId"];
                var rev = MakeButton("Vergelten", () => { _game.AttackPlayer(atkId); CloseModal(); }, false);
                rev.style.marginRight = 8; header.Add(rev);
            }
            header.Add(MakeButton("OK", CloseModal, true));
            card.Add(header);

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);
            if (gather)
            {
                scroll.Add(PerkRow("Gesammelt", Ji(lb, "amount") + " " + ResName((string)lb["resType"])));
            }
            else
            {
                if (win)
                {
                    var loot = lb["loot"];
                    if (loot != null)
                    {
                        if (Ji(loot, "food") > 0) scroll.Add(PerkRow("Nahrung", "+" + Ji(loot, "food")));
                        if (Ji(loot, "wood") > 0) scroll.Add(PerkRow("Material", "+" + Ji(loot, "wood")));
                        if (Ji(loot, "steel") > 0) scroll.Add(PerkRow("Stahl", "+" + Ji(loot, "steel")));
                        if (Ji(loot, "fuel") > 0) scroll.Add(PerkRow("Treibstoff", "+" + Ji(loot, "fuel")));
                    }
                    if (Ji(lb, "tokenGained") > 0) scroll.Add(PerkRow("Event-Tokens", "◆ +" + Ji(lb, "tokenGained")));
                    if (Ji(lb, "vipGained") > 0) scroll.Add(PerkRow("VIP-Punkte", "+" + Ji(lb, "vipGained")));
                    if (Ji(lb, "speedupGained") > 0) scroll.Add(PerkRow("Speedup", "+" + Ji(lb, "speedupGained") + " min"));
                }
                if ((pvpAtk || pvpDef) && Ji(lb, "trapKills") > 0)
                    scroll.Add(PerkRow(pvpDef ? "Fallen dezimierten Angreifer" : "Durch Fallen verloren", Ji(lb, "trapKills").ToString()));
                if (pvpDef)
                {
                    var looted = lb["looted"];
                    if (looted != null && (Ji(looted, "food") + Ji(looted, "wood") + Ji(looted, "steel") + Ji(looted, "fuel")) > 0)
                    {
                        if (Ji(looted, "food") > 0) scroll.Add(PerkRow("Nahrung geraubt", "-" + Ji(looted, "food")));
                        if (Ji(looted, "wood") > 0) scroll.Add(PerkRow("Material geraubt", "-" + Ji(looted, "wood")));
                        if (Ji(looted, "steel") > 0) scroll.Add(PerkRow("Stahl geraubt", "-" + Ji(looted, "steel")));
                        if (Ji(looted, "fuel") > 0) scroll.Add(PerkRow("Treibstoff geraubt", "-" + Ji(looted, "fuel")));
                    }
                }
                scroll.Add(PerkRow("Gefallen", Ji(lb, "dead").ToString()));
                scroll.Add(PerkRow("Verwundet (Lazarett)", Ji(lb, "woundedTotal").ToString()));
            }
        }

        void BuildReportsModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 620; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 12;
            var title = new Label("Berichte"); title.style.color = Info; title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold; header.Add(title);
            var sub = new Label("Deine letzten Kämpfe, Raids & Verteidigungen"); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginLeft = 12; header.Add(sub);
            var spc = new VisualElement(); spc.style.flexGrow = 1; header.Add(spc);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            var reports = _game.ServerState != null ? _game.ServerState["reports"] : null;
            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);
            if (reports == null || !reports.HasValues) { scroll.Add(InfoLabel("Noch keine Berichte – schick deine Armee los.")); return; }
            foreach (var r in reports) scroll.Add(ReportRow(r));
        }

        VisualElement ReportRow(JToken r)
        {
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            SetBg(rs, GSteel); SetRadius(rs, 10); SetBorder(rs, 1, Border);
            rs.paddingLeft = 14; rs.paddingRight = 14; rs.paddingTop = 10; rs.paddingBottom = 10; rs.marginBottom = 8;

            string mode = r["mode"] != null ? (string)r["mode"] : "";
            bool win = r["win"] != null && (bool)r["win"];
            string kind = mode == "gather" ? "Sammeln"
                : mode == "pvp" ? "Angriff auf " + (r["defenderName"] != null ? (string)r["defenderName"] : "Spieler")
                : mode == "pvp_defense" ? "Verteidigung ggü. " + (r["attackerName"] != null ? (string)r["attackerName"] : "Spieler")
                : (r["target"] != null && (string)r["target"] == "base") ? "Basis-Raid L" + Ji(r, "level")
                : "Zombie-Nest L" + Ji(r, "level");
            var dot = new VisualElement(); dot.style.width = 10; dot.style.height = 10; dot.style.marginRight = 10; SetRadius(dot.style, 5);
            dot.style.backgroundColor = mode == "gather" ? Info : (win ? Toxic : Danger); row.Add(dot);
            var nm = new Label(kind); nm.style.color = TextPrimary; nm.style.fontSize = 15; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.flexGrow = 1; row.Add(nm);
            var res = new Label(mode == "gather" ? "eingesammelt" : (win ? "Sieg" : "Niederlage")); res.style.color = mode == "gather" ? Info : (win ? Toxic : Danger); res.style.fontSize = 13; res.style.marginRight = 10; row.Add(res);
            var det = MakeButton("Details", () => { ShowBattleReport(r); }, false); det.style.minWidth = 92; row.Add(det);
            return row;
        }

        int Ji(JToken t, string k) { return t != null && t[k] != null ? (int)t[k] : 0; }

        string ResName(string k)
        {
            switch (k) { case "food": return "Nahrung"; case "wood": return "Material"; case "steel": return "Stahl"; case "fuel": return "Treibstoff"; default: return k; }
        }

        // ── Namens-Aufforderung beim Erst-Login (Personalisierung) ──
        void ShowNamePrompt()
        {
            CloseModal();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("08090B", 0.82f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 460;
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Hazard);
            cs.paddingLeft = 26; cs.paddingRight = 26; cs.paddingTop = 24; cs.paddingBottom = 24;
            _overlay.Add(card);

            var title = new Label("Willkommen, Überlebender!"); title.style.color = Hazard; title.style.fontSize = 22; title.style.unityFontStyleAndWeight = FontStyle.Bold; card.Add(title);
            var sub = new Label("Wie sollen dich die anderen Kommandanten nennen?"); sub.style.color = C("8B95A0"); sub.style.fontSize = 14; sub.style.marginTop = 6; sub.style.marginBottom = 16; sub.style.whiteSpace = WhiteSpace.Normal; card.Add(sub);

            var tf = new TextField(); tf.value = _nameDraft; tf.RegisterValueChangedCallback(e => _nameDraft = e.newValue);
            tf.style.height = 42; tf.style.marginBottom = 18; card.Add(tf);

            var btnRow = Row(); btnRow.style.justifyContent = Justify.FlexEnd;
            var later = MakeButton("Später", CloseModal, false); later.style.marginRight = 10; btnRow.Add(later);
            btnRow.Add(MakeButton("Bestätigen", () => { _game.SetName(_nameDraft); CloseModal(); }, true));
            card.Add(btnRow);
        }

        // ── Rangliste-Modal (Macht-Ranking, wie LEWZ) ──
        void BuildLeaderboardModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 520; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 12;
            var title = new Label("Rangliste"); title.style.color = C("E4573A"); title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.Add(title);
            var subh = new Label("Mächtigste Überlebende"); subh.style.color = C("8B95A0"); subh.style.fontSize = 13; subh.style.marginLeft = 12; header.Add(subh);
            var sp = new VisualElement(); sp.style.flexGrow = 1; header.Add(sp);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            // Reiter: Macht / Zombie-Kills
            var tabs = Row(); tabs.style.marginBottom = 12;
            var tPow = MakeButton("Macht", () => { _lbBoard = "power"; _game.LeaderboardRefresh("power"); _allyRebuildAt = Time.time + 0.5f; BuildLeaderboardModal(); }, _lbBoard == "power"); tPow.style.marginRight = 8; tabs.Add(tPow);
            tabs.Add(MakeButton("Zombie-Kills", () => { _lbBoard = "kills"; _game.LeaderboardRefresh("kills"); _allyRebuildAt = Time.time + 0.5f; BuildLeaderboardModal(); }, _lbBoard == "kills"));
            card.Add(tabs);

            // Namens-Editor (Personalisierung)
            var nameRow = Row(); nameRow.style.alignItems = Align.Center; nameRow.style.marginBottom = 12;
            var nlab = new Label("Dein Name:"); nlab.style.color = C("8B95A0"); nlab.style.fontSize = 14; nlab.style.marginRight = 10; nameRow.Add(nlab);
            var ntf = new TextField(); ntf.value = _nameDraft; ntf.RegisterValueChangedCallback(e => _nameDraft = e.newValue);
            ntf.style.flexGrow = 1; ntf.style.marginRight = 10; ntf.style.height = 38; nameRow.Add(ntf);
            nameRow.Add(MakeButton("Speichern", () => { _game.SetName(_nameDraft); _allyRebuildAt = Time.time + 0.8f; }, true));
            card.Add(nameRow);

            // Frieden-Schild (community-freundlich: Schutz nur mit verdienten Tokens).
            var st = _game.ServerState;
            if (st != null)
            {
                bool shieldActive = st["shieldActive"] != null && (bool)st["shieldActive"];
                long shieldUntil = st["shieldUntil"] != null ? (long)st["shieldUntil"] : 0;
                long nowU = st["serverTimeUnix"] != null ? (long)st["serverTimeUnix"] : 0;
                var shieldRow = Row(); shieldRow.style.alignItems = Align.Center; shieldRow.style.flexWrap = Wrap.Wrap; shieldRow.style.marginBottom = 12;
                var slab = new Label(shieldActive ? ("Schutz Schild aktiv – " + FmtDur(shieldUntil - nowU)) : "Schutz Kein Schild – deine Basis ist angreifbar");
                slab.style.color = shieldActive ? C("A7E051") : C("E4573A"); slab.style.fontSize = 14; slab.style.unityFontStyleAndWeight = FontStyle.Bold; slab.style.marginRight = 12; shieldRow.Add(slab);
                var opts = st["shieldOptions"];
                if (opts != null) foreach (var op in opts)
                {
                    int hrs = Ji(op, "hours"), cost = Ji(op, "cost");
                    var b = MakeButton(hrs + "h (◆" + cost + ")", () => { _game.ActivateShield(hrs); _allyRebuildAt = Time.time + 0.5f; }, false);
                    b.style.marginRight = 6; b.style.marginBottom = 4; shieldRow.Add(b);
                }
                card.Add(shieldRow);

                // Fallen: dezimieren Angreifer vor dem Kampf (braucht Mauer).
                int traps = Ji(st, "traps"), maxTr = Ji(st, "maxTraps");
                var trapRow = Row(); trapRow.style.alignItems = Align.Center; trapRow.style.flexWrap = Wrap.Wrap; trapRow.style.marginBottom = 12;
                var tlab = new Label("Fallen Fallen  " + traps + " / " + maxTr); tlab.style.color = C("F2A93B"); tlab.style.fontSize = 14; tlab.style.unityFontStyleAndWeight = FontStyle.Bold; tlab.style.marginRight = 12; trapRow.Add(tlab);
                if (maxTr <= 0) { var hint = new Label("(Mauer bauen, um Fallen zu stellen)"); hint.style.color = C("8B95A0"); hint.style.fontSize = 12; trapRow.Add(hint); }
                else
                {
                    string tc = st["trapCost"] != null ? (Ji(st["trapCost"], "wood") + " Holz+" + Ji(st["trapCost"], "steel") + " Stahl") : "";
                    int[] amounts = { 10, 25 };
                    foreach (var a in amounts)
                    {
                        var b = MakeButton("+" + a + " (" + tc + "/Stk)", () => { _game.BuildTraps(a); _allyRebuildAt = Time.time + 0.5f; }, false);
                        b.style.marginRight = 6; b.style.marginBottom = 4; trapRow.Add(b);
                    }
                }
                card.Add(trapRow);
            }

            var data = _game.LeaderboardData;
            if (data == null) { card.Add(InfoLabel("Lade Rangliste …")); return; }
            var top = data["top"];
            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);
            if (top == null || !top.HasValues) scroll.Add(InfoLabel("Noch keine Einträge."));
            else foreach (var r in top) scroll.Add(LeaderboardRow(r));

            var me = data["me"];
            if (me != null && me.Type != JTokenType.Null)
                card.Add(PerkRow("Dein Rang", "#" + Ji(me, "rank") + "   ·   " + (_lbBoard == "kills" ? "Kills " : "Macht ") + Ji(me, "score")));
        }

        VisualElement LeaderboardRow(JToken r)
        {
            bool me = r["me"] != null && (bool)r["me"];
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            rs.backgroundColor = me ? C("2E2A18", 0.9f) : BgCard; SetRadius(rs, 10); SetBorder(rs, 1, me ? Accent : Border);
            rs.paddingLeft = 14; rs.paddingRight = 16; rs.paddingTop = 10; rs.paddingBottom = 10; rs.marginBottom = 8;
            int rank = Ji(r, "rank");
            row.Add(RankBadge(rank));
            var pav = AvatarImg(me ? Avatars.Own((string)r["username"]) : Avatars.Player((string)r["username"]), 40); pav.style.marginRight = 12; row.Add(pav);
            var nm = new Label((string)r["username"] + (me ? "  (Du)" : "")); nm.style.color = TextPrimary; nm.style.fontSize = 16; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.flexGrow = 1; row.Add(nm);
            string unit = _lbBoard == "kills" ? "Kills " : "Macht ";
            var sc = new Label(unit + Fmt(Ji(r, "score"))); sc.style.color = C("E4573A"); sc.style.fontSize = 15; sc.style.unityFontStyleAndWeight = FontStyle.Bold; sc.style.marginRight = 10; row.Add(sc);

            // PvP: fremde Spieler scouten / angreifen (userId aus der Rangliste).
            string uid = r["userId"] != null ? (string)r["userId"] : null;
            if (!me && !string.IsNullOrEmpty(uid))
            {
                var sBtn = MakeButton("Scout", () => { _game.ScoutPlayer(uid); _allyRebuildAt = Time.time + 0.6f; }, false);
                sBtn.style.marginRight = 6; sBtn.style.minWidth = 78; row.Add(sBtn);
                var aBtn = MakeButton("Angreifen", () => { _game.AttackPlayer(uid); CloseModal(); }, true);
                aBtn.style.minWidth = 108; row.Add(aBtn);
            }

            // Scout-Ergebnis unter der Zeile anzeigen, falls dieser Spieler zuletzt gescoutet wurde.
            var scout = _game.ScoutResult;
            if (!me && scout != null && scout["userId"] != null && (string)scout["userId"] == uid && scout["error"] == null)
            {
                var wrap = new VisualElement(); wrap.style.flexDirection = FlexDirection.Column;
                var info = new Label("Scout: Verteidigung " + Ji(scout, "defMight") + "  ·  Mauer Lv " + Ji(scout, "wallLevel") + "  ·  beutbar ~" + Ji(scout, "lootable") + (Jb(scout, "shieldActive") ? "  ·  Schutz geschützt" : ""));
                info.style.color = C("63B4D4"); info.style.fontSize = 12; info.style.whiteSpace = WhiteSpace.Normal; info.style.marginTop = 6;
                var outer = new VisualElement(); outer.style.flexDirection = FlexDirection.Column;
                outer.Add(row); outer.Add(info);
                return outer;
            }
            return row;
        }

        bool Jb(JToken t, string k) { return t != null && t[k] != null && (bool)t[k]; }

        // ── Allianz-Modal (Community: gründen / beitreten / verlassen) ──
        void BuildAllianceModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 620; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 12;
            var title = new Label("Allianz"); title.style.color = C("A7E051"); title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.Add(title);
            var subh = new Label("Gemeinsam stärker"); subh.style.color = C("8B95A0"); subh.style.fontSize = 13; subh.style.marginLeft = 12; header.Add(subh);
            var sp = new VisualElement(); sp.style.flexGrow = 1; header.Add(sp);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            card.Add(PerkRow("Mitglieds-Bonus", "+10% Produktion   ·   -5% Bau & Ausbildung"));

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; scroll.style.marginTop = 8; card.Add(scroll);
            var info = _game.AllianceInfoData;
            var listData = _game.AllianceListRows;
            bool inAlly = info != null && info["inAlliance"] != null && (bool)info["inAlliance"];

            if (info == null) { scroll.Add(InfoLabel("Lade Allianz-Daten …")); return; }

            if (inAlly)
            {
                var helpAllRow = Row(); helpAllRow.style.alignItems = Align.Center; helpAllRow.style.marginBottom = 8;
                var hlab = new Label("Hilf allen Verbündeten mit einem Tap"); hlab.style.color = C("8B95A0"); hlab.style.fontSize = 13; hlab.style.flexGrow = 1; helpAllRow.Add(hlab);
                helpAllRow.Add(MakeButton("Allen helfen", () => { _game.AllianceHelpAll(); _allyRebuildAt = Time.time + 0.8f; }, true));
                scroll.Add(helpAllRow);
            }

            if (inAlly)
            {
                var g = info["group"];
                var tech = info["tech"];
                if (tech != null)
                {
                    scroll.Add(SectionLabel("Allianz-Forschung"));
                    scroll.Add(PerkRow("Stufe " + Ji(tech, "level"), "+" + Pct(tech, "bonus") + "% Produktion für alle"));
                    var dRow = Row(); dRow.style.alignItems = Align.Center; dRow.style.marginBottom = 12;
                    var pts = new Label(Ji(tech, "points") + " / " + Ji(tech, "next") + " Punkte zur nächsten Stufe"); pts.style.color = C("8B95A0"); pts.style.fontSize = 13; pts.style.flexGrow = 1; dRow.Add(pts);
                    dRow.Add(MakeButton("Spenden (5000/5000)", () => { _game.AllianceDonate(); _allyRebuildAt = Time.time + 0.8f; }, true));
                    scroll.Add(dRow);
                }
                scroll.Add(SectionLabel("Deine Allianz"));
                var nameRow = Row(); nameRow.style.alignItems = Align.Center; nameRow.style.marginBottom = 8;
                var gn = new Label((string)g["name"]); gn.style.color = TextPrimary; gn.style.fontSize = 20; gn.style.unityFontStyleAndWeight = FontStyle.Bold; gn.style.marginRight = 10; nameRow.Add(gn);
                nameRow.Add(Chip(Ji(g, "members") + "/" + Ji(g, "maxCount") + " Mitglieder"));
                scroll.Add(nameRow);
                scroll.Add(SectionLabel("Mitglieder  ·  hilf beim Bauen"));
                var members = info["memberList"];
                if (members != null) foreach (var m in members) scroll.Add(AllianceMemberRow(m));
                var leave = MakeButton("Allianz verlassen", () => { _game.AllianceLeaveNow(); _allyRebuildAt = Time.time + 0.8f; }, false);
                leave.style.marginTop = 12; scroll.Add(leave);
            }
            else
            {
                scroll.Add(SectionLabel("Neue Allianz gründen"));
                var createRow = Row(); createRow.style.alignItems = Align.Center; createRow.style.marginBottom = 6;
                var tf = new TextField(); tf.value = _allyDraft; tf.RegisterValueChangedCallback(e => _allyDraft = e.newValue);
                tf.style.flexGrow = 1; tf.style.marginRight = 10; tf.style.height = 40;
                createRow.Add(tf);
                createRow.Add(MakeButton("Gründen", () => { _game.AllianceCreateNow(_allyDraft); _allyRebuildAt = Time.time + 0.8f; }, true));
                scroll.Add(createRow);

                scroll.Add(SectionLabel("Allianzen beitreten"));
                var groups = listData != null ? listData["groups"] : null;
                if (groups == null) scroll.Add(InfoLabel("Lade Liste …"));
                else foreach (var grp in groups) scroll.Add(AllianceGroupRow(grp));
            }
        }

        VisualElement AllianceMemberRow(JToken m)
        {
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            rs.backgroundColor = BgCard; SetRadius(rs, 10); SetBorder(rs, 1, Border);
            rs.paddingLeft = 14; rs.paddingRight = 14; rs.paddingTop = 9; rs.paddingBottom = 9; rs.marginBottom = 7;
            bool self = m["self"] != null && (bool)m["self"];
            bool hasBuild = m["hasBuild"] != null && (bool)m["hasBuild"];
            var mav = AvatarImg(Avatars.Player((string)m["username"]), 38); mav.style.marginRight = 12; row.Add(mav);
            var left = new VisualElement(); left.style.flexGrow = 1; left.style.flexDirection = FlexDirection.Row; left.style.alignItems = Align.Center;
            var nm = new Label((string)m["username"] + (self ? "  (Du)" : "")); nm.style.color = TextPrimary; nm.style.fontSize = 15; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.marginRight = 8; left.Add(nm);
            if (hasBuild) left.Add(Chip("baut"));
            int myReinf = m["myReinforcement"] != null ? (int)m["myReinforcement"] : 0;
            if (myReinf > 0) left.Add(Chip("Schutz " + myReinf));
            row.Add(left);
            if (!self)
            {
                string uid = (string)m["userId"];
                if (hasBuild)
                {
                    var help = MakeButton("Helfen", () => { _game.AllianceHelp(uid); _allyRebuildAt = Time.time + 0.8f; }, true);
                    help.style.minWidth = 92; help.style.marginLeft = 6; row.Add(help);
                }
                // Verstärken: 50% der Heimtruppen zum Verbündeten (verteidigen dessen Basis mit).
                var reinf = MakeButton("Verstärken", () => { _game.Reinforce(uid, 0.5f); _allyRebuildAt = Time.time + 0.8f; }, false);
                reinf.style.minWidth = 108; reinf.style.marginLeft = 6; row.Add(reinf);
                if (myReinf > 0)
                {
                    var recall = MakeButton("Zurückrufen", () => { _game.RecallReinforcement(uid); _allyRebuildAt = Time.time + 0.8f; }, false);
                    recall.style.minWidth = 116; recall.style.marginLeft = 6; row.Add(recall);
                }
            }
            return row;
        }

        VisualElement AllianceGroupRow(JToken g)
        {
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            rs.backgroundColor = BgCard; SetRadius(rs, 12); SetBorder(rs, 1, Border);
            rs.paddingLeft = 16; rs.paddingRight = 16; rs.paddingTop = 12; rs.paddingBottom = 12; rs.marginBottom = 10;
            var left = new VisualElement(); left.style.flexGrow = 1;
            var nameRow = Row(); nameRow.style.alignItems = Align.Center;
            var nm = new Label((string)g["name"]); nm.style.color = TextPrimary; nm.style.fontSize = 17; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.marginRight = 10; nameRow.Add(nm);
            nameRow.Add(Chip(Ji(g, "members") + "/" + Ji(g, "maxCount")));
            left.Add(nameRow);
            row.Add(left);
            var join = MakeButton("Beitreten", () => { _game.AllianceJoinNow((string)g["id"]); _allyRebuildAt = Time.time + 0.8f; }, true);
            join.style.marginLeft = 12; join.style.minWidth = 130;
            row.Add(join);
            return row;
        }

        Label InfoLabel(string text)
        {
            var l = new Label(text); l.style.color = C("8B95A0"); l.style.fontSize = 14; l.style.marginTop = 8;
            return l;
        }

        // ── Kampf-Modal (Zombie-Nester mit Stärke-Vorhersage) ──
        void BuildCombatModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 660; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var st = _game.ServerState;
            int energy = Ji(st, "energy"), maxEn = st != null && st["maxEnergy"] != null ? (int)st["maxEnergy"] : 100;
            int cost = st != null && st["attackEnergyCost"] != null ? (int)st["attackEnergyCost"] : 10;
            var army = st != null ? st["army"] : null;
            int amMight = Ji(army, "might");
            bool expActive = st != null && st["expedition"] != null && st["expedition"].Type != JTokenType.Null;

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 10;
            var title = new Label("Zombie-Nester"); title.style.color = C("E4573A"); title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.Add(title);
            var sub = new Label("Macht >= Nest-Macht = Sieg"); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginLeft = 12; header.Add(sub);
            var sp = new VisualElement(); sp.style.flexGrow = 1; header.Add(sp);
            var en = new Label("Energie " + energy + "/" + maxEn); en.style.color = Hazard; en.style.fontSize = 16; en.style.unityFontStyleAndWeight = FontStyle.Bold; en.style.marginRight = 14; header.Add(en);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            card.Add(PerkRow("Deine Armee", "Angriff " + Ji(army, "offense") + "  ·  Leben " + Ji(army, "health") + "  ·  Macht " + amMight));

            // Marschgröße: Anteil der Armee entsenden (Rest bleibt als Heimatgarnison zur PvP-Verteidigung).
            var marchRow = Row(); marchRow.style.alignItems = Align.Center; marchRow.style.marginTop = 8; marchRow.style.marginBottom = 4; marchRow.style.flexWrap = Wrap.Wrap;
            var mlab = new Label("Marschgröße:"); mlab.style.color = C("8B95A0"); mlab.style.fontSize = 13; mlab.style.marginRight = 10; marchRow.Add(mlab);
            float[] fracs = { 0.25f, 0.5f, 0.75f, 1f };
            foreach (var fr in fracs)
            {
                bool sel = Mathf.Abs(_game.MarchFraction - fr) < 0.01f;
                var b = MakeButton((int)(fr * 100) + "%", () => { _game.MarchFraction = fr; BuildCombatModal(); }, sel);
                b.style.marginRight = 6; b.style.marginBottom = 4; b.style.minWidth = 66; marchRow.Add(b);
            }
            card.Add(marchRow);

            // Truppen-Auswahl: welche Klassen mitmarschieren (Heimreserve bleibt).
            var troops = st != null ? st["troops"] : null;
            int cInf = 0, cSho = 0, cVeh = 0;
            if (troops != null) foreach (JProperty tp in ((JObject)troops).Properties())
            {
                int cnt = (int)tp.Value; string cls = TroopClassOf(tp.Name);
                if (cls == "Infantry") cInf += cnt; else if (cls == "Shooter") cSho += cnt; else if (cls == "Vehicle") cVeh += cnt;
            }
            var classRow = Row(); classRow.style.alignItems = Align.Center; classRow.style.flexWrap = Wrap.Wrap; classRow.style.marginBottom = 4;
            var clab = new Label("Truppen:"); clab.style.color = C("8B95A0"); clab.style.fontSize = 13; clab.style.marginRight = 10; classRow.Add(clab);
            classRow.Add(ClassToggle("Infantry", "Miliz " + cInf, _game.SendInfantry, () => { _game.SendInfantry = !_game.SendInfantry; BuildCombatModal(); }));
            classRow.Add(ClassToggle("Shooter", "Schützen " + cSho, _game.SendShooter, () => { _game.SendShooter = !_game.SendShooter; BuildCombatModal(); }));
            classRow.Add(ClassToggle("Vehicle", "Fahrzeuge " + cVeh, _game.SendVehicle, () => { _game.SendVehicle = !_game.SendVehicle; BuildCombatModal(); }));
            card.Add(classRow);

            // Helden: verstärken deine Armee; Fähigkeit vor dem Kampf aktivieren.
            var heroes = st != null ? st["heroes"] : null;
            bool anyHero = false;
            if (heroes != null) foreach (var h in heroes) if (h["owned"] != null && (bool)h["owned"]) { anyHero = true; break; }
            if (anyHero)
            {
                var hlab = new Label("Helden – Fähigkeit aktivieren (10 min Buff):"); hlab.style.color = C("8B95A0"); hlab.style.fontSize = 13; hlab.style.marginTop = 2; card.Add(hlab);
                var heroRow = Row(); heroRow.style.flexWrap = Wrap.Wrap; heroRow.style.marginBottom = 4;
                long nowU = st["serverTimeUnix"] != null ? (long)st["serverTimeUnix"] : 0;
                foreach (var h in heroes) { if (h["owned"] != null && (bool)h["owned"]) heroRow.Add(HeroChip(h, nowU)); }
                card.Add(heroRow);
            }

            if (expActive)
            {
                var note = new Label("Deine Armee ist unterwegs – warte auf die Rückkehr."); note.style.color = Hazard; note.style.fontSize = 13; note.style.marginTop = 6; note.style.marginBottom = 4; card.Add(note);
            }
            else if (amMight <= 0)
            {
                var note = new Label("Du hast noch keine Truppen – bilde zuerst welche in der Kaserne aus."); note.style.color = Hazard; note.style.fontSize = 13; note.style.marginTop = 6; note.style.marginBottom = 4; note.style.whiteSpace = WhiteSpace.Normal; card.Add(note);
            }

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; scroll.style.marginTop = 8; card.Add(scroll);
            var nests = st != null ? st["zombies"] : null;
            if (nests != null) foreach (var z in nests) scroll.Add(CombatRow(z, amMight, energy, cost, expActive));
        }

        string TroopClassOf(string key)
        {
            int i = key.Length; while (i > 0 && char.IsDigit(key[i - 1])) i--;
            return key.Substring(0, i);
        }

        VisualElement ClassToggle(string cls, string label, bool on, System.Action toggle)
        {
            var card = new VisualElement();
            var s = card.style;
            s.flexDirection = FlexDirection.Row; s.alignItems = Align.Center;
            SetBg(s, on ? GPrimary : GSteel); SetRadius(s, 12); SetBorder(s, 1, on ? C("FFD68C", 0.6f) : C("C6D6E8", 0.16f));
            s.paddingLeft = 7; s.paddingRight = 12; s.paddingTop = 5; s.paddingBottom = 5; s.marginRight = 6; s.marginBottom = 4;
            if (!on) s.opacity = 0.55f;
            var av = AvatarImg(Avatars.Unit(cls, 1), 30); av.style.marginRight = 8; card.Add(av);
            var lab = new Label(label); lab.style.color = on ? DarkInk : TextPrimary; lab.style.fontSize = 14; lab.style.unityFontStyleAndWeight = FontStyle.Bold; card.Add(lab);
            card.RegisterCallback<ClickEvent>(_ => toggle());
            return card;
        }

        VisualElement HeroChip(JToken h, long nowU)
        {
            string id = (string)h["id"];
            long cd = h["cooldownUntil"] != null ? (long)h["cooldownUntil"] : 0;
            long bu = h["buffUntil"] != null ? (long)h["buffUntil"] : 0;
            bool active = bu > nowU, ready = cd <= nowU;
            var card = new VisualElement();
            var s = card.style;
            s.flexDirection = FlexDirection.Row; s.alignItems = Align.Center;
            SetBg(s, active ? GPrimary : GSteel); SetRadius(s, 12); SetBorder(s, 1, active ? C("FFD68C", 0.6f) : C("C6D6E8", 0.16f));
            s.paddingLeft = 7; s.paddingRight = 12; s.paddingTop = 5; s.paddingBottom = 5; s.marginRight = 6; s.marginBottom = 4;
            if (!ready && !active) s.opacity = 0.55f;
            var av = AvatarImg(Avatars.Hero(id), 30); av.style.marginRight = 8; card.Add(av);
            var lab = new Label((string)h["name"] + (active ? "  · aktiv" : ready ? "  · bereit" : "  · lädt")); lab.style.color = active ? DarkInk : TextPrimary; lab.style.fontSize = 13; lab.style.unityFontStyleAndWeight = FontStyle.Bold; card.Add(lab);
            card.RegisterCallback<ClickEvent>(_ => { if (ready && !active) _game.HeroAbility(id); });
            return card;
        }

        VisualElement CombatRow(JToken z, int amMight, int energy, int cost, bool expActive)
        {
            int lv = Ji(z, "level"), zm = Ji(z, "might");
            bool win = amMight >= zm;
            Color edge = win ? C("A7E051") : C("E4573A");

            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            rs.backgroundColor = BgCard; SetRadius(rs, 12); SetBorder(rs, 1, Border);
            // Farbige Sieg/Niederlage-Kante links (sofort lesbar wie LEWZ-Zielkarten).
            rs.borderLeftWidth = 4; rs.borderLeftColor = edge;
            rs.paddingLeft = 16; rs.paddingRight = 16; rs.paddingTop = 12; rs.paddingBottom = 12; rs.marginBottom = 10;

            var ea = AvatarImg(Avatars.Enemy(lv, false), 52); ea.style.marginRight = 14; row.Add(ea);
            var left = new VisualElement(); left.style.flexGrow = 1;
            var nameRow = Row(); nameRow.style.alignItems = Align.Center;
            bool elite = z["elite"] != null && (bool)z["elite"];
            var nm = new Label("Nest Stufe " + lv); nm.style.color = elite ? Hazard : TextPrimary; nm.style.fontSize = 18; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.marginRight = 10; nameRow.Add(nm);
            if (elite) nameRow.Add(Chip("ELITE"));
            nameRow.Add(Chip(Ji(z, "count") + " Zombies"));
            left.Add(nameRow);
            // Macht-Vergleich: Deine vs. Nest (gefärbt = Ausgang).
            var mRow = Row(); mRow.style.alignItems = Align.Center; mRow.style.marginTop = 4;
            var m1 = new Label("Deine Macht " + Fmt(amMight)); m1.style.color = edge; m1.style.fontSize = 13; m1.style.unityFontStyleAndWeight = FontStyle.Bold; mRow.Add(m1);
            var vs = new Label("  vs  "); vs.style.color = TextMuted; vs.style.fontSize = 12; mRow.Add(vs);
            var m2 = new Label("Nest " + Fmt(zm)); m2.style.color = TextMuted; m2.style.fontSize = 13; m2.style.unityFontStyleAndWeight = FontStyle.Bold; mRow.Add(m2);
            var pr = new Label(win ? "  · Sieg erwartet" : "  · Niederlage erwartet"); pr.style.color = edge; pr.style.fontSize = 12; pr.style.unityFontStyleAndWeight = FontStyle.Bold; mRow.Add(pr);
            left.Add(mRow);
            // Beute als Icon-Chips.
            var lootRow = LootChips(z["loot"]); lootRow.style.marginTop = 5; left.Add(lootRow);
            row.Add(left);

            VisualElement action;
            if (expActive) action = MakeTag("Unterwegs", C("8B95A0"));
            else if (amMight <= 0) action = MakeTag("Keine Truppen", C("8B95A0"));
            else if (energy < cost) action = MakeTag("Energie " + energy + "/" + cost, C("E4573A"));
            // Sieg → einladender Primär-Button; vorhergesagte Niederlage → dunkler Warn-Button „Trotzdem angreifen"
            // (schützt vor versehentlichem Armee-Totalverlust an Elite-Nestern).
            else action = MakeButton(win ? "Angreifen  (-" + cost + ")" : "Trotzdem angreifen  (-" + cost + ")", () => { _game.AttackZombie(lv); CloseModal(); }, win);
            action.style.marginLeft = 12; action.style.minWidth = 160;
            row.Add(action);
            return row;
        }

        // ── Event-Bazaar-Modal (Kern-Token-Sink, mit Tagesvorrat) ──
        void BuildBazaarModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 640; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 14;
            var title = new Label("Event-Bazaar"); title.style.color = Hazard; title.style.fontSize = 26; title.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.Add(title);
            var sub = new Label("Alles fair verdient – täglicher Vorrat"); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginLeft = 12; header.Add(sub);
            var sp = new VisualElement(); sp.style.flexGrow = 1; header.Add(sp);
            int tokens = _game.ServerState != null && _game.ServerState["tokens"] != null ? (int)_game.ServerState["tokens"] : 0;
            var tk = new Label("◆ " + tokens); tk.style.color = Accent; tk.style.fontSize = 18; tk.style.unityFontStyleAndWeight = FontStyle.Bold; tk.style.marginRight = 14; header.Add(tk);
            header.Add(MakeButton("Schließen", CloseModal, false));
            card.Add(header);

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);
            var offers = _game.ServerState != null ? _game.ServerState["bazaar"] : null;
            if (offers != null) foreach (var of in offers) scroll.Add(BazaarRow(of, tokens));
        }

        VisualElement BazaarRow(JToken of, int tokens)
        {
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center;
            rs.backgroundColor = BgCard; SetRadius(rs, 12); SetBorder(rs, 1, Border);
            rs.paddingLeft = 16; rs.paddingRight = 16; rs.paddingTop = 12; rs.paddingBottom = 12; rs.marginBottom = 10;

            // Führendes Porträt/Icon: Trupp-Angebote → Einheiten-Avatar, sonst gerahmtes Ressourcen-Icon.
            var tr = of["troops"];
            bool isTroop = tr != null && tr.Type == JTokenType.Object;
            if (isTroop)
            {
                foreach (JProperty p in ((JObject)tr).Properties()) { var a = AvatarImg(Avatars.Unit(TroopClassOf(p.Name), 1), 52); a.style.marginRight = 12; row.Add(a); break; }
            }
            else
            {
                var slot = new VisualElement();
                slot.style.width = 52; slot.style.height = 52; SetRadius(slot.style, 11); slot.style.marginRight = 12; slot.style.flexShrink = 0;
                slot.style.alignItems = Align.Center; slot.style.justifyContent = Justify.Center;
                slot.style.backgroundColor = C("0A0B0D", 0.9f); SetBorder(slot.style, 2, C("E8B978", 0.55f)); slot.style.borderTopColor = C("E8B978", 0.7f);
                var iic = new Image { image = Icons.Get(DominantRewardIcon(of["reward"])) }; iic.style.width = 34; iic.style.height = 34; slot.Add(iic);
                row.Add(slot);
            }

            var left = new VisualElement(); left.style.flexGrow = 1;
            var nameRow = Row(); nameRow.style.alignItems = Align.Center;
            var nm = new Label((string)of["name"]); nm.style.color = TextPrimary; nm.style.fontSize = 18; nm.style.unityFontStyleAndWeight = FontStyle.Bold; nm.style.marginRight = 10; nameRow.Add(nm);
            int remaining = Ji(of, "remaining"), limit = Ji(of, "limit");
            nameRow.Add(Chip(remaining + "/" + limit + " übrig"));
            left.Add(nameRow);
            // Belohnung: Ressourcen als Icon-Chips, Trupps als Text (Anzahl steht im desc).
            if (isTroop) { var d = new Label((string)of["desc"]); d.style.color = C("8B95A0"); d.style.fontSize = 13; d.style.marginTop = 5; d.style.whiteSpace = WhiteSpace.Normal; left.Add(d); }
            else { var lootRow = LootChips(of["reward"]); lootRow.style.marginTop = 5; left.Add(lootRow); }
            row.Add(left);

            int cost = Ji(of, "cost"); string id = (string)of["id"];
            VisualElement action;
            if (remaining <= 0) action = MakeTag("Ausverkauft", C("8B95A0"));
            else if (tokens < cost) action = TokenCostTag(cost, false);
            else action = MakeButton("Kaufen  ◆" + cost, () => { _game.BazaarBuy(id); BuildBazaarModal(); }, true);
            action.style.marginLeft = 12; action.style.minWidth = 150;
            row.Add(action);
            return row;
        }

        // ── VIP-Status-Modal (Transparenz der Vorteile, wie LEWZ) ──
        void BuildVipModal()
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var o = _overlay.style;
            o.position = Position.Absolute; o.top = 0; o.bottom = 0; o.left = 0; o.right = 0;
            o.backgroundColor = C("040507", 0.84f);
            o.alignItems = Align.Center; o.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            _doc.rootVisualElement.Add(_overlay);

            var card = new VisualElement();
            var cs = card.style;
            cs.width = 560; cs.maxHeight = Length.Percent(88);
            SetBg(cs, GPanel);
            SetRadius(cs, 16); SetBorder(cs, 1, Border);
            cs.paddingLeft = 24; cs.paddingRight = 24; cs.paddingTop = 20; cs.paddingBottom = 20;
            _overlay.Add(card);

            var st = _game.ServerState;
            int lv = st != null && st["vipLevel"] != null ? (int)st["vipLevel"] : 0;
            long pts = st != null && st["vipPoints"] != null ? (long)st["vipPoints"] : 0;
            long next = st != null && st["vipNext"] != null ? (long)st["vipNext"] : 0;

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 8;
            // VIP-Wappen: gerahmtes VIP-Icon mit Level-Zahl (LEWZ-Statusabzeichen).
            var crest = new VisualElement();
            crest.style.width = 54; crest.style.height = 54; SetRadius(crest.style, 12); crest.style.marginRight = 12; crest.style.flexShrink = 0;
            crest.style.alignItems = Align.Center; crest.style.justifyContent = Justify.Center;
            crest.style.backgroundColor = C("2E2712", 0.9f); SetBorder(crest.style, 2, C("E8C860", 0.85f)); crest.style.borderTopColor = C("F2D876", 0.9f);
            var cicon = new Image { image = Icons.Get("vip") }; cicon.style.width = 30; cicon.style.height = 30; crest.Add(cicon);
            var clv = new Label(lv.ToString()); clv.style.position = Position.Absolute; clv.style.bottom = -5; clv.style.right = -5;
            clv.style.color = DarkInk; clv.style.fontSize = 12; clv.style.unityFontStyleAndWeight = FontStyle.Bold; SetBg(clv.style, GPrimary); SetRadius(clv.style, 8);
            clv.style.paddingLeft = 6; clv.style.paddingRight = 6; clv.style.paddingTop = 1; clv.style.paddingBottom = 1; SetBorder(clv.style, 1, C("FFD68C", 0.7f)); crest.Add(clv);
            header.Add(crest);
            var htxt = new VisualElement(); htxt.style.justifyContent = Justify.Center;
            var title = new Label("VIP " + lv); title.style.color = Accent; title.style.fontSize = 24; title.style.unityFontStyleAndWeight = FontStyle.Bold; htxt.Add(title);
            var sub = new Label("Deine Status-Vorteile"); sub.style.color = C("8B95A0"); sub.style.fontSize = 13; sub.style.marginTop = 2; htxt.Add(sub);
            header.Add(htxt);
            var sp = new VisualElement(); sp.style.flexGrow = 1; header.Add(sp);
            var closeCol = new VisualElement(); closeCol.style.flexShrink = 0; closeCol.Add(MakeButton("Schließen", CloseModal, false)); header.Add(closeCol);
            card.Add(header);

            // VIP-Tagestruhe (skaliert mit VIP-Level; VIP wird verdient → fair).
            bool chestAvail = st != null && st["vipChestAvailable"] != null && (bool)st["vipChestAvailable"];
            var chestRow = new VisualElement();
            var chs = chestRow.style; chs.flexDirection = FlexDirection.Row; chs.alignItems = Align.Center;
            SetBg(chs, GSteel); SetRadius(chs, 12); SetBorder(chs, 1, C("FFD68C", 0.4f));
            chs.paddingLeft = 16; chs.paddingRight = 16; chs.paddingTop = 12; chs.paddingBottom = 12; chs.marginTop = 8; chs.marginBottom = 8;
            var cleft = new VisualElement(); cleft.style.flexGrow = 1;
            var ct = new Label("VIP-Tagestruhe"); ct.style.color = TextPrimary; ct.style.fontSize = 17; ct.style.unityFontStyleAndWeight = FontStyle.Bold; cleft.Add(ct);
            var cr = st != null ? st["vipChestReward"] : null;
            if (cr != null) { var rl = new Label("◆ " + Ji(cr, "tokens") + " Tokens  ·  Speedup " + Ji(cr, "speedup") + " min  ·  +Rohstoffe"); rl.style.color = C("63B4D4"); rl.style.fontSize = 13; rl.style.marginTop = 4; cleft.Add(rl); }
            chestRow.Add(cleft);
            if (chestAvail) chestRow.Add(MakeButton("Öffnen", () => { _game.ClaimVipChest(); _allyRebuildAt = Time.time + 0.4f; BuildVipModal(); }, true));
            else chestRow.Add(MakeTag("Morgen wieder", C("8B95A0")));
            card.Add(chestRow);

            // VIP-Fortschritt als Balken (Punkte bis zum nächsten Rang).
            var prog = new Label(next > 0 ? (Fmt(pts) + " / " + Fmt(next) + " VIP-Punkte bis VIP " + (lv + 1)) : "Maximaler VIP-Rang erreicht");
            prog.style.color = C("63B4D4"); prog.style.fontSize = 13; prog.style.marginBottom = 6; card.Add(prog);
            if (next > 0)
            {
                var track = new VisualElement(); track.style.height = 10; SetRadius(track.style, 5); track.style.backgroundColor = C("0E1114"); track.style.marginBottom = 14;
                float f = Mathf.Clamp01(next > 0 ? (float)pts / next : 1f);
                var fill = new VisualElement(); fill.style.height = 10; SetRadius(fill.style, 5); SetBg(fill.style, GPrimary); fill.style.width = Length.Percent(f * 100f); track.Add(fill); card.Add(track);
            }
            else { var spacer = new VisualElement(); spacer.style.height = 8; card.Add(spacer); }

            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);
            scroll.Add(PerkRow("Produktion", "+" + Pct(st, "vipProdBonus") + "%"));
            scroll.Add(PerkRow("Truppen-Stärke", "+" + Pct(st, "vipTroopBonus") + "%"));
            scroll.Add(PerkRow("Bau- & Ausbildungstempo", "+" + Pct(st, "vipSpeedBonus") + "%"));
            scroll.Add(PerkRow("Beute & Tokens", "+" + Pct(st, "vipLootBonus") + "%"));
            int freeSkip = st != null && st["freeSkipSeconds"] != null ? (int)st["freeSkipSeconds"] : 0;
            scroll.Add(PerkRow("Gratis-Sofortabschluss", freeSkip + " s"));
            int slots = st != null && st["buildQueueSlots"] != null ? (int)st["buildQueueSlots"] : 1;
            string slotHint = lv >= 8 ? "" : (lv >= 5 ? "   (VIP 8 → 3)" : "   (VIP 5 → 2, VIP 8 → 3)");
            scroll.Add(PerkRow("Bauschlangen", slots + slotHint));
            int maxEn = st != null && st["maxEnergy"] != null ? (int)st["maxEnergy"] : 100;
            scroll.Add(PerkRow("Max. Angriffs-Energie", maxEn.ToString()));
        }

        int Pct(JToken st, string key)
        {
            double v = st != null && st[key] != null ? (double)st[key] : 0.0;
            return Mathf.RoundToInt((float)(v * 100.0));
        }

        VisualElement PerkRow(string name, string val)
        {
            var row = new VisualElement();
            var rs = row.style;
            rs.flexDirection = FlexDirection.Row; rs.alignItems = Align.Center; rs.justifyContent = Justify.SpaceBetween;
            rs.backgroundColor = BgCard; SetRadius(rs, 10); SetBorder(rs, 1, Border);
            rs.paddingLeft = 16; rs.paddingRight = 16; rs.paddingTop = 11; rs.paddingBottom = 11; rs.marginBottom = 8;
            var nm = new Label(name); nm.style.color = TextPrimary; nm.style.fontSize = 16; nm.style.unityFontStyleAndWeight = FontStyle.Bold; row.Add(nm);
            var v = new Label(val); v.style.color = Accent; v.style.fontSize = 16; v.style.unityFontStyleAndWeight = FontStyle.Bold; row.Add(v);
            return row;
        }

        VisualElement Row() { var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; return r; }

        Label Chip(string text)
        {
            var c = new Label(text);
            c.style.color = TextMuted; c.style.fontSize = 11; c.style.unityFontStyleAndWeight = FontStyle.Bold;
            c.style.backgroundColor = C("242B32", 0.95f);
            c.style.paddingLeft = 9; c.style.paddingRight = 9; c.style.paddingTop = 3; c.style.paddingBottom = 3;
            c.style.marginRight = 6; SetRadius(c.style, 6);
            SetBorder(c.style, 1, Border);
            return c;
        }

        // ── Vertikal-Verläufe (gecacht) für echte Tiefe/Tactilität statt flacher Flächen ──
        static Texture2D _gPrimary, _gPrimaryHover, _gSteel, _gSteelHover, _gPanel;
        static Texture2D VGrad(Color bottom, Color top)
        {
            var t = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < 64; y++) t.SetPixel(0, y, Color.Lerp(bottom, top, y / 63f));   // y hoch = oben heller (von oben beleuchtet)
            t.Apply();
            return t;
        }
        static Texture2D GPrimary => _gPrimary != null ? _gPrimary : (_gPrimary = VGrad(C("B85E18"), C("EE9A38")));      // rostiger Ember
        static Texture2D GPrimaryHover => _gPrimaryHover != null ? _gPrimaryHover : (_gPrimaryHover = VGrad(C("CE6D1E"), C("FFB24E")));
        static Texture2D GSteel => _gSteel != null ? _gSteel : (_gSteel = VGrad(C("11151A"), C("1E252D")));              // fast schwarzer Stahl
        static Texture2D GSteelHover => _gSteelHover != null ? _gSteelHover : (_gSteelHover = VGrad(C("1A2027"), C("29323C")));
        static Texture2D GPanel => _gPanel != null ? _gPanel : (_gPanel = VGrad(C("090B0D"), C("14181D")));              // Ruß-Schwarz-Verlauf

        static void SetBg(IStyle s, Texture2D tex)
        {
            s.backgroundImage = new StyleBackground(tex);
#pragma warning disable CS0618
            s.unityBackgroundScaleMode = ScaleMode.StretchToFill;   // Verlauf über die volle Fläche strecken
#pragma warning restore CS0618
        }

        // Runder Avatar (prozedurales Emblem).
        // LEWZ-artiges gerahmtes Porträt: abgerundetes Quadrat, warmer Rand, dunkle Fassung.
        Image AvatarImg(Texture2D tex, int size)
        {
            var img = new Image { image = tex };
            img.style.width = size; img.style.height = size; img.style.flexShrink = 0;
            float r = Mathf.Max(4f, size * 0.22f);
            SetRadius(img.style, r);
            SetBorder(img.style, 2, C("C9895A", 0.55f));
            img.style.borderTopColor = C("E8B978", 0.7f);   // Licht-Kante oben (Bevel)
            img.style.backgroundColor = C("0A0B0D", 0.85f);
            return img;
        }

        // Beute als kompakte Icon-Chips (Ressourcen-Icon + K/M/B-Wert) – LEWZ-Loot-Vorschau.
        VisualElement LootChips(JToken loot)
        {
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.alignItems = Align.Center;
            if (loot == null) return row;
            string[,] map = { { "food", "food" }, { "wood", "wood" }, { "steel", "steel" }, { "fuel", "fuel" }, { "gold", "gold" } };
            for (int i = 0; i < map.GetLength(0); i++)
            {
                int v = Ji(loot, map[i, 0]); if (v <= 0) continue;
                var chip = new VisualElement(); chip.style.flexDirection = FlexDirection.Row; chip.style.alignItems = Align.Center;
                chip.style.marginRight = 8; chip.style.marginTop = 2;
                var ic = new Image { image = Icons.Get(map[i, 1]) }; ic.style.width = 16; ic.style.height = 16; ic.style.marginRight = 3; chip.Add(ic);
                var l = new Label(Fmt(v)); l.style.color = C("C9D4DE"); l.style.fontSize = 13; l.style.unityFontStyleAndWeight = FontStyle.Bold; chip.Add(l);
                row.Add(chip);
            }
            return row;
        }

        // Icon der dominanten (größten) Ressource einer Belohnung – fürs Angebots-Porträt.
        string DominantRewardIcon(JToken reward)
        {
            if (reward == null) return "token";
            string[] keys = { "food", "wood", "steel", "fuel", "gold" };
            string best = "token"; int bestV = -1;
            foreach (var k in keys) { int v = Ji(reward, k); if (v > bestV) { bestV = v; best = k; } }
            return bestV > 0 ? best : "token";
        }

        // Token-Kosten-Tag (Token-Icon + Wert), rot wenn nicht leistbar.
        VisualElement TokenCostTag(int cost, bool affordable)
        {
            var t = new VisualElement(); t.style.flexDirection = FlexDirection.Row; t.style.alignItems = Align.Center; t.style.justifyContent = Justify.Center;
            Color col = affordable ? Accent : C("E4573A");
            t.style.backgroundColor = new Color(col.r, col.g, col.b, 0.12f); SetRadius(t.style, 10); SetBorder(t.style, 1, new Color(col.r, col.g, col.b, 0.4f));
            t.style.paddingLeft = 12; t.style.paddingRight = 14; t.style.paddingTop = 8; t.style.paddingBottom = 8;
            var ic = new Image { image = Icons.Get("token") }; ic.style.width = 18; ic.style.height = 18; ic.style.marginRight = 5; t.Add(ic);
            var l = new Label(cost.ToString()); l.style.color = col; l.style.fontSize = 15; l.style.unityFontStyleAndWeight = FontStyle.Bold; t.Add(l);
            return t;
        }

        // Rang-Medaille (Gold/Silber/Bronze für Top 3, sonst dunkle Plakette) – LEWZ-Ranglistenoptik.
        VisualElement RankBadge(int rank)
        {
            var b = new VisualElement();
            b.style.width = 36; b.style.height = 36; SetRadius(b.style, 10); b.style.marginRight = 12; b.style.flexShrink = 0;
            b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            Color bg, br, tx;
            if (rank == 1) { bg = C("E8C860", 0.22f); br = C("E8C860", 0.9f); tx = C("F2D876"); }
            else if (rank == 2) { bg = C("C6CDD6", 0.18f); br = C("C6CDD6", 0.8f); tx = C("DDE3EA"); }
            else if (rank == 3) { bg = C("C8925A", 0.20f); br = C("C8925A", 0.85f); tx = C("E0A972"); }
            else { bg = C("000000", 0.28f); br = Border; tx = C("8B95A0"); }
            b.style.backgroundColor = bg; SetBorder(b.style, rank <= 3 ? 2 : 1, br); b.style.borderTopColor = br;
            var l = new Label(rank.ToString()); l.style.color = tx; l.style.fontSize = rank <= 3 ? 17 : 15; l.style.unityFontStyleAndWeight = FontStyle.Bold; b.Add(l);
            return b;
        }

        // Level-/Rang-Pips (gefüllte vs. leere Punkte) – LEWZ-Sternprogression für Helden.
        VisualElement LevelPips(int level, int max, Color col)
        {
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.Center;
            if (max <= 0) return row;
            if (max > 12)   // zu viele Stufen für Pips → kompakter Text
            {
                var l = new Label("Lv " + level + "/" + max); l.style.color = col; l.style.fontSize = 13; l.style.unityFontStyleAndWeight = FontStyle.Bold; row.Add(l);
                return row;
            }
            for (int i = 0; i < max; i++)
            {
                var dot = new VisualElement(); dot.style.width = 9; dot.style.height = 9; SetRadius(dot.style, 4.5f); dot.style.marginRight = 3;
                bool on = i < level;
                dot.style.backgroundColor = on ? col : C("2A2E34");
                if (on) { SetBorder(dot.style, 1, new Color(1f, 1f, 1f, 0.35f)); }
                row.Add(dot);
            }
            return row;
        }

        // Gefärbte Stat-Kachel (Label oben, Wert groß darunter) – LEWZ-Truppen-/Statoptik.
        VisualElement StatChip(string label, string value, Color col)
        {
            var cell = new VisualElement();
            cell.style.minWidth = 62; cell.style.flexGrow = 1; cell.style.marginRight = 5; cell.style.marginBottom = 5;
            cell.style.paddingTop = 5; cell.style.paddingBottom = 5; cell.style.paddingLeft = 8; cell.style.paddingRight = 8;
            SetRadius(cell.style, 9); cell.style.backgroundColor = C("000000", 0.28f);
            SetBorder(cell.style, 1, new Color(col.r, col.g, col.b, 0.3f));
            cell.style.borderTopColor = new Color(col.r, col.g, col.b, 0.45f);
            var l = new Label(label); l.style.color = TextMuted; l.style.fontSize = 10; l.style.unityFontStyleAndWeight = FontStyle.Bold; l.style.letterSpacing = 1f; cell.Add(l);
            var v = new Label(value); v.style.color = col; v.style.fontSize = 16; v.style.unityFontStyleAndWeight = FontStyle.Bold; v.style.marginTop = 1; cell.Add(v);
            return cell;
        }

        // ScrollView ohne sichtbare Leiste – Scrollen nur per Mausrad/Drag.
        ScrollView MakeScroll()
        {
            var sv = new ScrollView();
            sv.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            sv.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            return sv;
        }

        // ── Nicht-modales Gebäude-Detailpanel (unten rechts, aus der 3D-Auswahl gesteuert) ──
        void SyncBuildPanel()
        {
            if (_buildPanel == null) return;
            var t = _game.SelTag;
            if (t == null || _game.InWorldMode) { _buildPanel.style.display = DisplayStyle.None; _lastSelTag = null; return; }
            _buildRefreshT += Time.deltaTime;
            if (t != _lastSelTag || _buildRefreshT > 0.5f) { _lastSelTag = t; _buildRefreshT = 0f; RebuildBuildPanel(t); _buildPanel.style.display = DisplayStyle.Flex; }
        }

        void RebuildBuildPanel(BuildingTag t)
        {
            _buildPanel.Clear();
            var sb = _game.SelServer();
            long now = _game.ServerNow();
            bool building = t.FinishUnix > now;
            bool max = t.Level >= t.MaxLevel;

            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 8;

            // Gebäude-Porträt (aktuelles Level-Sprite) in gerahmter Fassung – wie das Portrait in LEWZ.
            var pf = new VisualElement();
            pf.style.width = 66; pf.style.height = 66; SetRadius(pf.style, 12); pf.style.marginRight = 12; pf.style.flexShrink = 0;
            pf.style.alignItems = Align.Center; pf.style.justifyContent = Justify.Center;
            pf.style.backgroundColor = C("0A0B0D", 0.9f); SetBorder(pf.style, 2, C("E8B978", 0.7f));
            var bsp = Sprites.Building(t.Type, t.Level);
            if (bsp != null && bsp.texture != null) { var bimg = new Image { image = bsp.texture }; bimg.style.width = 54; bimg.style.height = 54; bimg.scaleMode = ScaleMode.ScaleToFit; pf.Add(bimg); }
            header.Add(pf);

            var htxt = new VisualElement(); htxt.style.flexGrow = 1; htxt.style.justifyContent = Justify.Center;
            var trow = Row(); trow.style.alignItems = Align.Center;
            var title = new Label(_game.DisplayName(t.Type)); title.style.color = TextPrimary; title.style.fontSize = 21; title.style.unityFontStyleAndWeight = FontStyle.Bold; trow.Add(title);
            var lv = new Label("Lv " + t.Level + (max ? " · MAX" : "")); lv.style.color = Accent; lv.style.fontSize = 15; lv.style.unityFontStyleAndWeight = FontStyle.Bold; lv.style.marginLeft = 10; trow.Add(lv);
            htxt.Add(trow);
            var subl = new Label("Footprint " + t.W + "×" + t.H + "  ·  Baustufe " + (_game.SelTier(t.Level) + 1) + "/10");
            subl.style.color = TextMuted; subl.style.fontSize = 13; subl.style.marginTop = 3; htxt.Add(subl);
            header.Add(htxt);

            var closeCol = new VisualElement(); closeCol.style.flexShrink = 0; closeCol.Add(MakeButton("X", () => { _game.DeselectBuilding(); }, false)); header.Add(closeCol);
            _buildPanel.Add(header);
            var gap = new VisualElement(); gap.style.height = 6; _buildPanel.Add(gap);

            if (building)
            {
                long rem = t.FinishUnix - now;
                var hint = new Label(BuildSpeedupHint(rem)); hint.style.color = C("63B4D4"); hint.style.fontSize = 13; hint.style.whiteSpace = WhiteSpace.Normal; hint.style.marginBottom = 8; _buildPanel.Add(hint);
                var fin = MakeButton("Fertigstellen  ·  " + FmtDur(rem), () => { _game.SpeedupSelectedBuild(); }, true);
                fin.style.height = 46; _buildPanel.Add(fin);
            }
            else if (max)
            {
                _buildPanel.Add(PerkRow("Status", "Maximales Level erreicht"));
            }
            else if (sb != null)
            {
                var cost = new Label(FormatCost(sb["nextCost"]) + "   ·   " + FmtDur((sb["nextSeconds"] != null ? (int)sb["nextSeconds"] : 0)));
                cost.style.color = TextPrimary; cost.style.fontSize = 14; cost.style.whiteSpace = WhiteSpace.Normal; cost.style.marginBottom = 6; _buildPanel.Add(cost);
                int prodNow = sb["productionPerHour"] != null ? (int)sb["productionPerHour"] : 0, prodNext = sb["productionNext"] != null ? (int)sb["productionNext"] : 0;
                if (prodNext > prodNow)
                {
                    var prod = new Label("Produktion  " + prodNow + "/h  →  " + prodNext + "/h"); prod.style.color = Toxic; prod.style.fontSize = 13; prod.style.marginBottom = 8; _buildPanel.Add(prod);
                }
                var up = MakeButton("Ausbauen  (Lv " + t.Level + " → " + (t.Level + 1) + ")", () => { _game.UpgradeSelected(); }, true);
                up.style.height = 46; _buildPanel.Add(up);
            }

            // Ausbildung direkt im Panel (Truppengebäude).
            if (_game.IsTroopBuildingType(t.Type)) AppendTrainSection(t);

            // Labor: Schnellzugang zum Forschungsfenster.
            if (t.Type == "ResearchLab")
            {
                var rBtn = MakeButton("Forschung öffnen", () => { ToggleResearch(); }, true); rBtn.style.height = 44; rBtn.style.marginTop = 10; _buildPanel.Add(rBtn);
            }

            if (t.Type != "Wall")
            {
                var actions = Row(); actions.style.marginTop = 10;
                var rot = MakeButton("Drehen", () => { _game.RotateSelected(); }, false); rot.style.flexGrow = 1; rot.style.marginRight = 8; actions.Add(rot);
                var mv = MakeButton(_game.IsMovingSelected ? "Abbrechen" : "Verschieben", () => { _game.ToggleMoveSelected(); }, _game.IsMovingSelected); mv.style.flexGrow = 1; actions.Add(mv);
                _buildPanel.Add(actions);
            }
        }

        void AppendTrainSection(BuildingTag t)
        {
            var st = _game.ServerState;
            JToken tk = null;
            var trainable = st != null ? st["trainable"] : null;
            if (trainable != null) foreach (var e in trainable) if ((string)e["building"] == t.Type) { tk = e; break; }
            if (tk == null) return;

            var div = new VisualElement(); div.style.height = 1; div.style.backgroundColor = C("C9895A", 0.2f); div.style.marginTop = 12; div.style.marginBottom = 10; _buildPanel.Add(div);

            bool unlocked = tk["unlocked"] != null && (bool)tk["unlocked"];
            int tier = Ji(tk, "tier"), maxTier = Ji(tk, "maxTier"), cap = Ji(tk, "trainCap");
            string type = (string)tk["type"], name = (string)tk["name"];
            var training = st["training"];
            bool busy = training != null && training.Type != JTokenType.Null;
            long now = _game.ServerNow();

            int hdrTier = (_trainTier >= 1 && _trainTier <= tier) ? _trainTier : tier;
            var headRow = Row(); headRow.style.alignItems = Align.Center; headRow.style.marginTop = 2;
            var av = AvatarImg(Avatars.Unit(type, hdrTier), 44); av.style.marginRight = 10; headRow.Add(av);
            var head = new Label("Ausbildung · " + name); head.style.color = TextPrimary; head.style.fontSize = 17; head.style.unityFontStyleAndWeight = FontStyle.Bold; headRow.Add(head);
            _buildPanel.Add(headRow);

            if (busy)
            {
                long rem = (long)training["finishUnix"] - now;
                var bl = new Label("Bildet aus: " + (string)training["name"] + " ×" + Ji(training, "count") + "  ·  " + FmtDur(rem)); bl.style.color = TextMuted; bl.style.fontSize = 13; bl.style.marginTop = 4; _buildPanel.Add(bl);
                var fin = MakeButton("Fertigstellen  ·  " + FmtDur(rem), () => { _game.SpeedupTrain(); }, true); fin.style.height = 42; fin.style.marginTop = 6; _buildPanel.Add(fin);
                return;
            }
            if (!unlocked) { _buildPanel.Add(PerkRow("Gesperrt", "Gebäude leveln zum Freischalten")); return; }

            int selTier = (_trainTier >= 1 && _trainTier <= tier) ? _trainTier : tier;
            JToken td = null; var tiers = tk["tiers"]; if (tiers != null) foreach (var tt in tiers) if (Ji(tt, "tier") == selTier) { td = tt; break; }

            // Tier-Reihe T1–T10.
            var tierRow = Row(); tierRow.style.flexWrap = Wrap.Wrap; tierRow.style.marginTop = 6; tierRow.style.marginBottom = 4;
            for (int ti = 1; ti <= 10; ti++)
            {
                bool ok = ti <= tier; int tv = ti;
                if (ti == selTier) { var b = MakeButton("T" + ti, () => { }, true); b.style.width = 34; b.style.height = 30; b.style.marginRight = 3; b.style.marginBottom = 3; tierRow.Add(b); }
                else if (ok) { var b = MakeButton("T" + ti, () => { _trainTier = tv; RebuildBuildPanel(t); }, false); b.style.width = 34; b.style.height = 30; b.style.marginRight = 3; b.style.marginBottom = 3; tierRow.Add(b); }
                else { var l = new Label("T" + ti); l.style.color = C("5A5A52"); l.style.width = 34; l.style.height = 30; l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.fontSize = 12; tierRow.Add(l); }
            }
            _buildPanel.Add(tierRow);

            if (td != null)
            {
                // Stat-Raster (LEWZ-artig): 4 gefärbte Kacheln ATK/DEF/HP/Traglast.
                var grid = new VisualElement(); grid.style.flexDirection = FlexDirection.Row; grid.style.flexWrap = Wrap.Wrap; grid.style.marginBottom = 6;
                grid.Add(StatChip("ATK", Fmt(Ji(td, "atk")), C("E4573A")));
                grid.Add(StatChip("DEF", Fmt(Ji(td, "def")), C("63B4D4")));
                grid.Add(StatChip("HP", Fmt(Ji(td, "hp")), C("7BC96F")));
                grid.Add(StatChip("TRAG", Fmt(Ji(td, "carry")), C("E8C860")));
                _buildPanel.Add(grid);
                var cst = new Label("Kosten " + FormatCost(td["costPerUnit"]) + " /Stk"); cst.style.color = TextMuted; cst.style.fontSize = 12; cst.style.whiteSpace = WhiteSpace.Normal; cst.style.marginBottom = 6; _buildPanel.Add(cst);
            }

            // Menge.
            var mRow = Row(); mRow.style.flexWrap = Wrap.Wrap; mRow.style.marginBottom = 4;
            float[] fr = { 0.25f, 0.5f, 0.75f, 1f };
            foreach (var f in fr) { bool sel = Mathf.Abs(_trainFrac - f) < 0.01f; string ql = f >= 1f ? "Max" : Mathf.Max(1, Mathf.RoundToInt(cap * f)).ToString(); var b = MakeButton(ql, () => { _trainFrac = f; RebuildBuildPanel(t); }, sel); b.style.minWidth = 60; b.style.marginRight = 5; b.style.marginBottom = 4; mRow.Add(b); }
            _buildPanel.Add(mRow);

            int qty = Mathf.Clamp(Mathf.RoundToInt(cap * _trainFrac), 1, cap);
            var train = MakeButton("Ausbilden ×" + qty + "  (T" + selTier + ")", () => { _game.TrainUnit(type, qty, selTier); }, true); train.style.height = 44; _buildPanel.Add(train);

            int promotable = Ji(tk, "promotable");
            if (promotable > 0)
            {
                var pr = MakeButton("+ " + promotable + " auf T" + tier + " befördern", () => { _game.PromoteTroops(type); }, false); pr.style.height = 38; pr.style.marginTop = 6; _buildPanel.Add(pr);
            }
        }

        string BuildSpeedupHint(long rem)
        {
            int freeSkip = _game.FreeSkipSeconds();
            if (rem <= freeSkip) return "◆ Gratis fertigstellen (unter " + (freeSkip / 60) + " min)";
            int needMin = Mathf.CeilToInt(rem / 60f);
            int avail = _game.SpeedupBuildPool() + _game.SpeedupGeneralPool();
            int tokNeed = Mathf.Max(0, needMin - avail);
            return "Braucht " + needMin + " min  →  Bau " + _game.SpeedupBuildPool() + " + General " + _game.SpeedupGeneralPool() + (tokNeed > 0 ? "  ·  Rest " + tokNeed + " Token" : "  ·  reicht!");
        }

        string FormatCost(JToken c)
        {
            if (c == null) return "";
            var parts = new System.Collections.Generic.List<string>();
            if (Ji(c, "food") > 0) parts.Add(Fmt(Ji(c, "food")) + " Nahrung");
            if (Ji(c, "wood") > 0) parts.Add(Fmt(Ji(c, "wood")) + " Material");
            if (Ji(c, "steel") > 0) parts.Add(Fmt(Ji(c, "steel")) + " Stahl");
            if (Ji(c, "fuel") > 0) parts.Add(Fmt(Ji(c, "fuel")) + " Treibstoff");
            if (Ji(c, "gold") > 0) parts.Add(Fmt(Ji(c, "gold")) + " Gold");
            return string.Join("  ·  ", parts);
        }

        Button MakeButton(string text, System.Action onClick, bool primary)
        {
            var b = new Button(() => onClick()) { text = text };
            var s = b.style;
            s.height = 44; s.paddingLeft = 20; s.paddingRight = 20;
            s.fontSize = 15; s.unityFontStyleAndWeight = FontStyle.Bold;
            s.color = primary ? DarkInk : TextPrimary;
            SetBg(s, primary ? GPrimary : GSteel);
            SetRadius(s, 12); SetBorder(s, 1, primary ? C("FFD68C", 0.7f) : C("C6D6E8", 0.16f));
            // Bevel: hellere Oberkante + dunklere Unterkante = „von oben beleuchtet" (Tactilität).
            s.borderTopColor = primary ? C("FFE7B8", 0.85f) : C("D6E4F2", 0.24f);
            s.borderBottomColor = C("000000", 0.30f);
            b.RegisterCallback<MouseEnterEvent>(_ => SetBg(b.style, primary ? GPrimaryHover : GSteelHover));
            b.RegisterCallback<MouseLeaveEvent>(_ => SetBg(b.style, primary ? GPrimary : GSteel));
            return b;
        }

        Label MakeTag(string text, Color col)
        {
            var t = new Label(text);
            t.style.color = col; t.style.fontSize = 14; t.style.unityFontStyleAndWeight = FontStyle.Bold;
            t.style.unityTextAlign = TextAnchor.MiddleCenter;
            t.style.height = 42; t.style.backgroundColor = BgCard; SetRadius(t.style, 8); SetBorder(t.style, 1, Border);
            t.style.paddingLeft = 16; t.style.paddingRight = 16;
            return t;
        }

        static string Mmss(long s) { if (s < 0) s = 0; return (s / 60) + ":" + (s % 60).ToString("00"); }

        void Build()
        {
            var root = _doc.rootVisualElement;
            root.Clear();
            root.pickingMode = PickingMode.Ignore;   // 3D-Klicks durchlassen, außer auf UI-Elementen

            BuildTopHud(root);

            // Nicht-modales Gebäude-Detailpanel (unten rechts) – gesteuert über die 3D-Auswahl.
            _buildPanel = new VisualElement();
            _buildPanel.style.position = Position.Absolute; _buildPanel.style.bottom = 96; _buildPanel.style.right = 16; _buildPanel.style.width = 400;
            SetBg(_buildPanel.style, GPanel); SetRadius(_buildPanel.style, 16); SetBorder(_buildPanel.style, 1, Border);
            _buildPanel.style.borderTopColor = C("C9895A", 0.28f);
            _buildPanel.style.paddingLeft = 20; _buildPanel.style.paddingRight = 20; _buildPanel.style.paddingTop = 16; _buildPanel.style.paddingBottom = 16;
            _buildPanel.style.display = DisplayStyle.None;
            root.Add(_buildPanel);
            _lastSelTag = null;

            var nav = new VisualElement();
            nav.style.position = Position.Absolute;
            nav.style.bottom = 16;
            nav.style.left = 0;
            nav.style.right = 0;
            nav.style.flexDirection = FlexDirection.Row;
            nav.style.flexWrap = Wrap.Wrap;              // bricht auf schmalen (Handy-)Bildschirmen in mehrere Reihen um
            nav.style.justifyContent = Justify.Center;
            nav.style.alignItems = Align.Center;
            root.Add(nav);

            // Tagesbonus – erscheint nur, wenn abholbar (Kern-Retention wie LEWZ). Bisher nur im IMGUI vorhanden.
            _dailyBtn = MakeButton("◆ Tagesbonus abholen", () => _game.NavClaimDaily(), true);
            _dailyBtn.style.position = Position.Absolute;
            _dailyBtn.style.top = 84; _dailyBtn.style.right = 12;
            _dailyBtn.style.height = 46;
            _dailyBtn.style.display = DisplayStyle.None;
            root.Add(_dailyBtn);

            // Kommandanten-Name (oben links unter der Kopfleiste) – Personalisierung
            // Spieler-Profilkarte (Avatar + Name), antippbar → Profil-Fenster.
            _pCard = new VisualElement();
            _pCard.style.position = Position.Absolute; _pCard.style.top = 100; _pCard.style.left = 12;
            _pCard.style.flexDirection = FlexDirection.Row; _pCard.style.alignItems = Align.Center;
            SetBg(_pCard.style, GSteel); SetRadius(_pCard.style, 14); SetBorder(_pCard.style, 1, C("C9895A", 0.38f));
            _pCard.style.borderTopColor = C("E8B978", 0.5f);
            _pCard.style.paddingLeft = 6; _pCard.style.paddingRight = 16; _pCard.style.paddingTop = 6; _pCard.style.paddingBottom = 6;
            _pCard.style.display = DisplayStyle.None;

            // Gerahmter Avatar (LEWZ-Kommandantenporträt): goldener Doppelring.
            var frame = new VisualElement();
            frame.style.width = 54; frame.style.height = 54; SetRadius(frame.style, 12);
            frame.style.marginRight = 11; frame.style.alignItems = Align.Center; frame.style.justifyContent = Justify.Center;
            frame.style.backgroundColor = C("0A0B0D", 0.9f); SetBorder(frame.style, 2, C("E8B978", 0.85f));
            _pAvatar = new Image(); _pAvatar.style.width = 46; _pAvatar.style.height = 46; SetRadius(_pAvatar.style, 9);
            frame.Add(_pAvatar); _pCard.Add(frame);

            // Name + Macht-Zeile (Icon + Wert), LEWZ-artig gestapelt.
            var col = new VisualElement(); col.style.justifyContent = Justify.Center;
            _pName = new Label(""); _pName.style.color = TextPrimary; _pName.style.fontSize = 16; _pName.style.unityFontStyleAndWeight = FontStyle.Bold; col.Add(_pName);
            var mrow = new VisualElement(); mrow.style.flexDirection = FlexDirection.Row; mrow.style.alignItems = Align.Center; mrow.style.marginTop = 3;
            var mIcon = new Image { image = Icons.Get("might") }; mIcon.style.width = 16; mIcon.style.height = 16; mIcon.style.marginRight = 4; mrow.Add(mIcon);
            _pMight = new Label("0"); _pMight.style.color = C("E8873A"); _pMight.style.fontSize = 13; _pMight.style.unityFontStyleAndWeight = FontStyle.Bold; mrow.Add(_pMight);
            _pCardVip = new Label("VIP 0"); _pCardVip.style.marginLeft = 10; _pCardVip.style.color = C("E8C860"); _pCardVip.style.fontSize = 12; _pCardVip.style.unityFontStyleAndWeight = FontStyle.Bold; mrow.Add(_pCardVip);
            col.Add(mrow);
            _pCard.Add(col);
            _pCard.RegisterCallback<ClickEvent>(_ => ToggleProfile());
            root.Add(_pCard);

            // Aufklappendes Untermenü über der Hub-Leiste.
            _navFlyout = new VisualElement();
            _navFlyout.style.position = Position.Absolute; _navFlyout.style.bottom = 84; _navFlyout.style.left = 0; _navFlyout.style.right = 0;
            _navFlyout.style.flexDirection = FlexDirection.Column; _navFlyout.style.alignItems = Align.Center;
            _navFlyout.style.display = DisplayStyle.None;
            root.Add(_navFlyout);
            _navHub = null;

            // Vier Buttons: Weltkarte (1-Tap) + drei Kategorie-Hubs. (Keine Emojis – Unity-Font rendert sie unzuverlässig.)
            AddHub(nav, "Weltkarte", C("06B6D4"), null, () => _game.NavWorld());
            AddHub(nav, "Krieg", C("E4573A"), fly =>
            {
                fly.Add(SubNav("Zombies angreifen", C("E4573A"), () => ToggleCombat()));
                fly.Add(SubNav("Weltboss", C("E4573A"), () => ToggleBoss()));
                fly.Add(SubNav("Helden", C("F2A93B"), () => ToggleHero()));
            });
            AddHub(nav, "Fortschritt", C("A7E051"), fly =>
            {
                fly.Add(SubNav("Aufgaben", C("F2A93B"), () => ToggleQuest()));
                fly.Add(SubNav("Forschung", C("63B4D4"), () => ToggleResearch()));
                fly.Add(SubNav("Events", C("A7E051"), () => ToggleEvent()));
                fly.Add(SubNav("Event-Bazaar", C("F2A93B"), () => ToggleBazaar()));
                fly.Add(SubNav("Inventar", C("63B4D4"), () => ToggleInventory()));
                fly.Add(SubNav("Berichte", C("63B4D4"), () => ToggleReports()));
            });
            AddHub(nav, "Sozial", C("06B6D4"), fly =>
            {
                fly.Add(SubNav("Allianz", C("A7E051"), () => ToggleAlliance()));
                fly.Add(SubNav("Chat", C("A7E051"), () => ToggleChat()));
                fly.Add(SubNav("Rangliste", C("E4573A"), () => ToggleLeaderboard()));
            });
        }

        // Kategorie-Hub: klappt sein Untermenü ins _navFlyout auf/zu. directAct != null → Direkt-Aktion ohne Aufklappen.
        void AddHub(VisualElement parent, string label, Color dotColor, System.Action<VisualElement> populate, System.Action directAct = null)
        {
            var btn = new Button(() => { }) { text = "" };
            var s = btn.style;
            s.width = 220; s.height = 60; s.marginLeft = 6; s.marginRight = 6; s.paddingLeft = 14; s.paddingRight = 14;
            SetBg(s, GSteel); SetRadius(s, 14); SetBorder(s, 1, C("C6D6E8", 0.16f));
            s.borderTopColor = C("D6E4F2", 0.24f); s.borderBottomColor = C("000000", 0.30f);
            s.flexDirection = FlexDirection.Row; s.alignItems = Align.Center; s.justifyContent = Justify.Center;
            var dot = new VisualElement(); dot.style.width = 12; dot.style.height = 12; dot.style.marginRight = 11; dot.style.backgroundColor = dotColor; SetRadius(dot.style, 6); btn.Add(dot);
            var txt = new Label(label); txt.style.color = TextPrimary; txt.style.fontSize = 19; txt.style.unityFontStyleAndWeight = FontStyle.Bold; btn.Add(txt);
            string id = label;
            btn.RegisterCallback<ClickEvent>(_ =>
            {
                if (directAct != null) { if (_navFlyout != null) { _navFlyout.style.display = DisplayStyle.None; _navHub = null; } directAct(); return; }
                if (_navHub == id) { _navFlyout.style.display = DisplayStyle.None; _navHub = null; return; }
                _navFlyout.Clear(); populate(_navFlyout); _navFlyout.style.display = DisplayStyle.Flex; _navHub = id;
            });
            btn.RegisterCallback<MouseEnterEvent>(_ => { SetBg(btn.style, GSteelHover); SetBorder(btn.style, 1, C("FFD68C", 0.5f)); });
            btn.RegisterCallback<MouseLeaveEvent>(_ => { SetBg(btn.style, GSteel); SetBorder(btn.style, 1, C("C6D6E8", 0.16f)); });
            parent.Add(btn);
        }

        // Untermenü-Eintrag: führt die Aktion aus und schließt das Flyout.
        Button SubNav(string label, Color dotColor, System.Action act)
        {
            var b = new Button(() => { if (_navFlyout != null) { _navFlyout.style.display = DisplayStyle.None; _navHub = null; } act(); }) { text = "" };
            var s = b.style;
            s.width = 260; s.height = 48; s.marginBottom = 6; s.paddingLeft = 16; s.paddingRight = 16;
            SetBg(s, GSteel); SetRadius(s, 12); SetBorder(s, 1, C("C6D6E8", 0.16f));
            s.borderTopColor = C("D6E4F2", 0.24f); s.borderBottomColor = C("000000", 0.30f);
            s.flexDirection = FlexDirection.Row; s.alignItems = Align.Center;
            var dot = new VisualElement(); dot.style.width = 10; dot.style.height = 10; dot.style.marginRight = 12; dot.style.backgroundColor = dotColor; SetRadius(dot.style, 5); b.Add(dot);
            var txt = new Label(label); txt.style.color = TextPrimary; txt.style.fontSize = 16; txt.style.unityFontStyleAndWeight = FontStyle.Bold; b.Add(txt);
            b.RegisterCallback<MouseEnterEvent>(_ => SetBg(b.style, GSteelHover));
            b.RegisterCallback<MouseLeaveEvent>(_ => SetBg(b.style, GSteel));
            return b;
        }

        void AddNav(VisualElement parent, string label, Color dotColor, System.Action onClick)
        {
            var btn = new Button(() => onClick()) { text = "" };
            var s = btn.style;
            s.width = 196; s.height = 54;
            s.marginLeft = 5; s.marginRight = 5; s.marginTop = 4; s.marginBottom = 4;
            s.paddingLeft = 12; s.paddingRight = 12;
            SetBg(s, GSteel);
            SetRadius(s, 12);
            SetBorder(s, 1, C("C6D6E8", 0.16f));
            s.flexDirection = FlexDirection.Row;
            s.alignItems = Align.Center;
            s.justifyContent = Justify.Center;

            var dot = new VisualElement();
            dot.style.width = 12; dot.style.height = 12; dot.style.marginRight = 11;
            dot.style.backgroundColor = dotColor;
            SetRadius(dot.style, 6);
            btn.Add(dot);

            var txt = new Label(label);
            txt.style.color = TextPrimary;
            txt.style.fontSize = 18;
            txt.style.unityFontStyleAndWeight = FontStyle.Bold;
            btn.Add(txt);

            btn.RegisterCallback<MouseEnterEvent>(_ => { SetBg(btn.style, GSteelHover); SetBorder(btn.style, 1, C("FFD68C", 0.5f)); });
            btn.RegisterCallback<MouseLeaveEvent>(_ => { SetBg(btn.style, GSteel); SetBorder(btn.style, 1, C("C6D6E8", 0.16f)); });

            parent.Add(btn);
        }

        void BuildTopHud(VisualElement root)
        {
            var bar = new VisualElement();
            bar.style.position = Position.Absolute;
            bar.style.top = 20; bar.style.left = 10; bar.style.right = 10;   // etwas tiefer: Platz für die winzige Namenszeile
            bar.style.height = 78;
            bar.style.flexDirection = FlexDirection.Row;
            bar.style.alignItems = Align.Center;
            bar.style.paddingLeft = 16; bar.style.paddingRight = 16;
            SetBg(bar.style, GPanel);
            SetRadius(bar.style, 16);
            SetBorder(bar.style, 1, C("C6D6E8", 0.16f));
            root.Add(bar);

            BuildBrandLine(root);   // Marke: nur eine winzige Zeile ganz oben – Branding kommt aus dem Look

            _pFood = AddPill(bar, "food", "Nahrung");
            _pWood = AddPill(bar, "wood", "Material");
            _pSteel = AddPill(bar, "steel", "Stahl");
            _pFuel = AddPill(bar, "fuel", "Treibstoff");
            _pGold = AddPill(bar, "gold", "Gold");
            _pToken = AddPill(bar, "token", "Tokens");

            var spacer = new VisualElement(); spacer.style.flexGrow = 1; bar.Add(spacer);

            _pQueue = AddPill(bar, "build", "Bau");
            _pEnergy = AddPill(bar, "energy", "Energie");
            _pSpeed = AddPill(bar, "speedup", "Speedup");
            _pVip = AddPill(bar, "vip", "VIP");
            _pVip.parent.RegisterCallback<ClickEvent>(_ => ToggleVip());   // VIP-Pill öffnet die Status-Übersicht
            _pPower = AddPill(bar, "might", "Macht");
            _pPower.parent.RegisterCallback<ClickEvent>(_ => ToggleLeaderboard());   // Macht-Pill öffnet die Rangliste
        }

        // Marke: nur eine winzige, gesperrte Zeile ganz oben unter dem Rand – lässt der HUD-Leiste den Platz für Ressourcen.
        void BuildBrandLine(VisualElement root)
        {
            // Stilisierte Wortmarke: „APOCALYPSE" ausgebleicht + „RISING" in Ember, mit Trenn-Raute.
            var wrap = new VisualElement();
            wrap.style.position = Position.Absolute; wrap.style.top = 3; wrap.style.left = 0; wrap.style.right = 0;
            wrap.style.flexDirection = FlexDirection.Row; wrap.style.justifyContent = Justify.Center; wrap.style.alignItems = Align.Center;
            var a = new Label("APOCALYPSE"); a.style.color = C("BBAF9C", 0.75f); a.style.fontSize = 12; a.style.unityFontStyleAndWeight = FontStyle.Bold; a.style.letterSpacing = 5; wrap.Add(a);
            var dia = new Label("◆"); dia.style.color = C("E8873A"); dia.style.fontSize = 9; dia.style.marginLeft = 7; dia.style.marginRight = 7; wrap.Add(dia);
            var b = new Label("RISING"); b.style.color = C("E8873A"); b.style.fontSize = 12; b.style.unityFontStyleAndWeight = FontStyle.Bold; b.style.letterSpacing = 5; wrap.Add(b);
            root.Add(wrap);
        }

        Label AddPill(VisualElement parent, string iconKind, string label)
        {
            var pill = new VisualElement();
            pill.style.flexDirection = FlexDirection.Row;
            pill.style.alignItems = Align.Center;
            pill.style.marginRight = 6; pill.style.flexShrink = 0;
            pill.style.paddingLeft = 8; pill.style.paddingRight = 11; pill.style.paddingTop = 5; pill.style.paddingBottom = 5;
            SetBg(pill.style, GSteel); SetRadius(pill.style, 8); SetBorder(pill.style, 1, C("C6D6E8", 0.14f));
            var icon = new Image { image = Icons.Get(iconKind) }; icon.style.width = 26; icon.style.height = 26; icon.style.marginRight = 6; icon.style.flexShrink = 0; pill.Add(icon);
            var val = new Label("0");
            val.style.color = TextPrimary; val.style.fontSize = 21; val.style.unityFontStyleAndWeight = FontStyle.Bold; val.style.marginRight = 7;
            pill.Add(val);
            var lab = new Label(label);
            lab.style.color = C("A89E8E"); lab.style.fontSize = 15; lab.style.unityFontStyleAndWeight = FontStyle.Bold;
            lab.style.unityTextAlign = TextAnchor.MiddleLeft; lab.style.letterSpacing = 0.4f;
            pill.Add(lab);
            parent.Add(pill);
            return val;
        }

        // K/M/B-Zahlenformat (LEWZ-Stil).
        public static string Fmt(double n)
        {
            double a = System.Math.Abs(n);
            if (a >= 1e9) return (n / 1e9).ToString("0.##") + "B";
            if (a >= 1e6) return (n / 1e6).ToString("0.##") + "M";
            if (a >= 1e4) return (n / 1e3).ToString("0.#") + "K";
            return n.ToString("0");
        }

        static void SetRadius(IStyle s, float r)
        {
            s.borderTopLeftRadius = r; s.borderTopRightRadius = r;
            s.borderBottomLeftRadius = r; s.borderBottomRightRadius = r;
        }

        static void SetBorder(IStyle s, float w, Color c)
        {
            s.borderTopWidth = w; s.borderBottomWidth = w; s.borderLeftWidth = w; s.borderRightWidth = w;
            s.borderTopColor = c; s.borderBottomColor = c; s.borderLeftColor = c; s.borderRightColor = c;
        }

        static Color C(string hex, float a = 1f)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            c.a = a;
            return c;
        }
    }
}
