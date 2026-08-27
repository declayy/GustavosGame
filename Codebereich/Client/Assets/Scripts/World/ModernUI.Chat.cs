using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace GustavosGame.Client
{
    public partial class ModernUI
    {
        ScrollView _chatScroll;
        TextField _chatInput;
        Button _chatSend;
        Label _chatConnection;
        string _chatFingerprint;
        bool _chatSending;

        void BuildChatModal()
        {
            var scroll = NewContentModal("Chat", out var card);
            _chatScroll = scroll;
            _chatFingerprint = null;
            var tabs = Row(); tabs.style.marginBottom = 10;
            tabs.Add(MakeButton("Welt", () => { _chatAlliance = false; _chatFingerprint = null; RefreshChatMessages(); }, false));
            tabs.Add(MakeButton("Allianz", () => { _chatAlliance = true; _game.JoinAllianceChat(); _chatFingerprint = null; RefreshChatMessages(); }, false));
            card.Insert(1, tabs);
            _chatConnection = InfoLabel(""); card.Insert(2, _chatConnection);
            var inputRow = Row(); inputRow.style.alignItems = Align.Center; inputRow.style.marginTop = 10;
            _chatInput = new TextField { value = _chatDraft, maxLength = 200, name = "chat-input" };
            _chatInput.RegisterValueChangedCallback(e => _chatDraft = e.newValue);
            _chatInput.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) { SendChatDraft(); e.StopPropagation(); } });
            _chatInput.style.flexGrow = 1; _chatInput.style.height = 40; _chatInput.style.marginRight = 10;
            inputRow.Add(_chatInput);
            _chatSend = MakeButton("Senden", SendChatDraft, true); inputRow.Add(_chatSend); card.Add(inputRow);
            RefreshChatMessages();
        }

        async void SendChatDraft()
        {
            if (_chatSending || string.IsNullOrWhiteSpace(_chatDraft)) return;
            _chatSending = true;
            string draft = _chatDraft;
            var input = _chatInput;
            try
            {
                bool sent = await _game.SendChatAsync(draft, _chatAlliance);
                if (this == null) return;
                if (sent && _chatDraft == draft)
                {
                    _chatDraft = "";
                    if (_chatInput == input && input != null) input.SetValueWithoutNotify("");
                }
            }
            finally { _chatSending = false; }
        }

        void RefreshChatMessages()
        {
            if (_chatScroll == null || _chatConnection == null) return;
            bool ready = _game.ChatConnected && (!_chatAlliance || _game.AllianceChatReady);
            _chatConnection.text = (_chatAlliance ? "Allianz" : "Welt") + (ready ? " · verbunden" : " · nicht verbunden");
            _chatSend?.SetEnabled(ready && !_chatSending && !string.IsNullOrWhiteSpace(_chatDraft));
            var lines = _game.ChatLines(_chatAlliance);
            string fingerprint = _chatAlliance + ":" + ready + ":" + string.Join("\n", lines);
            if (fingerprint == _chatFingerprint) return;
            bool first = _chatFingerprint == null;
            _chatFingerprint = fingerprint;
            var scroll = _chatScroll;
            var offset = scroll.scrollOffset;
            bool atBottom = first || offset.y >= scroll.verticalScroller.highValue - 24f;
            scroll.Clear();
            if (!ready) scroll.Add(InfoLabel(_chatAlliance ? "Allianz beitreten oder Verbindung aktualisieren." : "Verbindung aktualisieren, um den Chat zu nutzen."));
            else if (lines.Length == 0) scroll.Add(InfoLabel("Noch keine Nachrichten."));
            foreach (var line in lines)
            {
                int separator = line.IndexOf("|~|", StringComparison.Ordinal);
                string user = separator < 0 ? "?" : line.Substring(0, separator);
                string text = separator < 0 ? line : line.Substring(separator + 3);
                var row = Row(); row.style.alignItems = Align.FlexStart; row.style.marginBottom = 8;
                var avatar = AvatarImg(Avatars.Player(user), 32); avatar.style.marginRight = 10; row.Add(avatar);
                var body = new VisualElement(); body.style.flexGrow = 1;
                var name = new Label(user) { enableRichText = false }; name.style.color = Accent; body.Add(name);
                var message = InfoLabel(text); message.enableRichText = false; body.Add(message);
                row.Add(body); scroll.Add(row);
            }
            scroll.schedule.Execute(() =>
            {
                if (scroll != _chatScroll) return;
                scroll.scrollOffset = atBottom ? new Vector2(0, scroll.verticalScroller.highValue) : offset;
            });
        }
    }
}
