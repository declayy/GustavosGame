using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace GustavosGame.Client
{
    public partial class ModernUI
    {
        VisualElement _safeRoot;
        PanelSettings _ownedPanelSettings;
        Label _connectionNotice;
        Button _reconnectButton;
        Button _retryActionButton;
        Rect _lastSafeArea;
        Vector2 _lastScreenSize;
        int _renderedStateVersion = -1, _buildStateVersion = -1;
        JObject _renderedAlliance, _renderedAllianceList, _renderedBoss, _renderedLeaderboard, _renderedScout;
        VisualElement UiRoot => _safeRoot ?? _doc.rootVisualElement;

        public bool BlocksWorldInput(Vector2 screenPosition)
        {
            if (_doc == null || _doc.rootVisualElement.panel == null) return false;
            if (_overlay != null) return true;
            var panel = _doc.rootVisualElement.panel;
            var point = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screenPosition.x, Screen.height - screenPosition.y));
            var hit = panel.Pick(point);
            return hit != null && hit != _doc.rootVisualElement && hit != _safeRoot;
        }

        void ApplySafeArea()
        {
            if (_safeRoot?.panel == null) return;
            var safe = Screen.safeArea;
            var size = new Vector2(Screen.width, Screen.height);
            if (safe == _lastSafeArea && size == _lastScreenSize) return;
            _lastSafeArea = safe; _lastScreenSize = size;
            var panel = _safeRoot.panel;
            var origin = RuntimePanelUtils.ScreenToPanel(panel, Vector2.zero);
            var topLeft = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(safe.xMin, Screen.height - safe.yMax));
            var bottomRight = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(safe.xMax, Screen.height - safe.yMin));
            _safeRoot.style.left = topLeft.x - origin.x;
            _safeRoot.style.top = topLeft.y - origin.y;
            _safeRoot.style.width = Mathf.Max(1f, bottomRight.x - topLeft.x);
            _safeRoot.style.height = Mathf.Max(1f, bottomRight.y - topLeft.y);
        }

        void BuildConnectionNotice(VisualElement root)
        {
            var row = Row(); row.style.position = Position.Absolute; row.style.left = 12; row.style.right = 12; row.style.top = 164;
            row.style.alignItems = Align.Center;
            _connectionNotice = InfoLabel(""); _connectionNotice.style.flexGrow = 1; _connectionNotice.style.fontSize = 12;
            row.Add(_connectionNotice);
            _retryActionButton = MakeButton("Unbestätigten Auftrag wiederholen", () => _game.RetryPendingAction(), false);
            _retryActionButton.style.height = 32; _retryActionButton.style.fontSize = 12; row.Add(_retryActionButton);
            _reconnectButton = MakeButton("Aktualisieren", () => _game.Reconnect(), false);
            _reconnectButton.style.height = 32; _reconnectButton.style.fontSize = 12; row.Add(_reconnectButton);
            root.Add(row);
        }

        void UpdateConnectionNotice()
        {
            if (_connectionNotice == null) return;
            _connectionNotice.text = _game.ConnectionStatus + (_game.RequestPending ? " · Lädt … " : " · ") + _game.StatusMessage;
            _reconnectButton.SetEnabled(!_game.RequestPending);
            _retryActionButton.style.display = _game.HasPendingAction ? DisplayStyle.Flex : DisplayStyle.None;
            _retryActionButton.SetEnabled(!_game.RequestPending);
        }

        bool HasFocusedInput()
        {
            var focused = _overlay?.panel?.focusController?.focusedElement as VisualElement;
            while (focused != null) { if (focused is TextField) return true; focused = focused.parent; }
            return false;
        }

        void RefreshChangedModal()
        {
            bool stateChanged = _renderedStateVersion != _game.StateVersion;
            bool allianceChanged = !ReferenceEquals(_renderedAlliance, _game.AllianceInfoData) || !ReferenceEquals(_renderedAllianceList, _game.AllianceListRows);
            bool bossChanged = !ReferenceEquals(_renderedBoss, _game.BossData);
            bool leaderboardChanged = !ReferenceEquals(_renderedLeaderboard, _game.LeaderboardData) || !ReferenceEquals(_renderedScout, _game.ScoutResult);
            if ((!stateChanged && !allianceChanged && !bossChanged && !leaderboardChanged) || HasFocusedInput() || _game.RequestPending) return;
            _renderedStateVersion = _game.StateVersion;
            _renderedAlliance = _game.AllianceInfoData; _renderedAllianceList = _game.AllianceListRows;
            _renderedBoss = _game.BossData; _renderedLeaderboard = _game.LeaderboardData; _renderedScout = _game.ScoutResult;
            var oldScroll = _overlay?.Q<ScrollView>();
            Vector2 offset = oldScroll != null ? oldScroll.scrollOffset : Vector2.zero;
            if (stateChanged && _heroOpen) BuildHeroModal();
            else if (stateChanged && _questOpen) BuildQuestModal();
            else if (stateChanged && _vipOpen) BuildVipModal();
            else if (stateChanged && _bazaarOpen) BuildBazaarModal();
            else if (stateChanged && _combatOpen) BuildCombatModal();
            else if (stateChanged && _eventOpen) BuildEventModal();
            else if (stateChanged && _invOpen) BuildInventoryModal();
            else if (stateChanged && _researchOpen) BuildResearchModal();
            else if ((stateChanged || bossChanged) && _bossOpen) BuildBossModal();
            else if (allianceChanged && _allianceOpen) BuildAllianceModal();
            else if (leaderboardChanged && _lbOpen) BuildLeaderboardModal();
            else if (stateChanged && _progressionPanel != null && _progressionPanel != "dialogue") BuildProgressionModal();
            var scroll = _overlay?.Q<ScrollView>();
            if (scroll != null && scroll != oldScroll) scroll.schedule.Execute(() => scroll.scrollOffset = offset);
        }

        void OnDisable()
        {
            CloseModal();
            if (_game != null) { _game.UiModalOpen = false; _game.HasModernHud = false; _game.HasModernNav = false; _game.HasModernBuildPanel = false; }
        }

        void OnEnable()
        {
            if (_game == null || _doc == null || _doc.panelSettings == null) return;
            _game.HasModernHud = _game.HasModernNav = _game.HasModernBuildPanel = true;
            _lastScreenSize = Vector2.zero;
            Build();
        }

        void OnDestroy()
        {
            if (_ownedPanelSettings != null) Destroy(_ownedPanelSettings);
        }
    }
}
