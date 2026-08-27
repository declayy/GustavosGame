using System;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace GustavosGame.Client
{
    public partial class ModernUI
    {
        string _progressionPanel;
        JObject _dialogue;
        int _dialogueGeneration;

        ScrollView NewContentModal(string title, out VisualElement card)
        {
            if (_overlay != null) _overlay.RemoveFromHierarchy();
            _overlay = new VisualElement();
            var style = _overlay.style;
            style.position = Position.Absolute; style.top = 0; style.bottom = 0; style.left = 0; style.right = 0;
            style.backgroundColor = C("040507", 0.84f); style.alignItems = Align.Center; style.justifyContent = Justify.Center;
            _overlay.RegisterCallback<ClickEvent>(e => { if (e.target == _overlay) CloseModal(); });
            UiRoot.Add(_overlay);
            card = new VisualElement(); card.style.width = 680; card.style.maxWidth = Length.Percent(96); card.style.height = Length.Percent(84);
            SetBg(card.style, GPanel); SetRadius(card.style, 16); SetBorder(card.style, 1, Border);
            card.style.paddingLeft = 24; card.style.paddingRight = 24; card.style.paddingTop = 20; card.style.paddingBottom = 20;
            _overlay.Add(card);
            var header = Row(); header.style.alignItems = Align.Center; header.style.marginBottom = 14;
            var label = SectionLabel(title); label.style.flexGrow = 1; label.style.fontSize = 26; header.Add(label);
            header.Add(MakeButton("Schließen", CloseModal, false)); card.Add(header);
            var scroll = MakeScroll(); scroll.style.flexGrow = 1; card.Add(scroll);
            return scroll;
        }

        void OpenProgression(string panel)
        {
            CloseModal(); _progressionPanel = panel;
            BuildProgressionModal();
        }

        async void RunProgression(Func<Task<JObject>> request)
        {
            if (_game.RequestPending) return;
            int generation = _dialogueGeneration;
            await request();
            if (this == null || generation != _dialogueGeneration) return;
            if (_progressionPanel != null) BuildProgressionModal();
            else if (_heroOpen) BuildHeroModal();
        }

        Button ActionButton(string text, Func<Task<JObject>> action, bool enabled)
        {
            var button = MakeButton(text, () => RunProgression(action), true);
            button.SetEnabled(enabled && _game.IsOnline && !_game.RequestPending);
            button.style.marginTop = 6; button.style.marginBottom = 10;
            button.style.whiteSpace = WhiteSpace.Normal; button.style.height = StyleKeyword.Auto; button.style.minHeight = 44;
            return button;
        }

        void BuildProgressionModal()
        {
            string title = _progressionPanel == "campaign" ? "Kampagne" : _progressionPanel == "explore" ? "Erkundung" : _progressionPanel == "dialogue" ? "Gespräch" : "Story & Stadt";
            var scroll = NewContentModal(title, out var card);
            var state = _game.ServerState;
            if (state == null) { scroll.Add(InfoLabel("Bitte zuerst verbinden.")); return; }
            if (_progressionPanel == "campaign")
            {
                var campaign = state["campaign"];
                scroll.Add(InfoLabel("Der Angriff nutzt alle verfügbaren Truppen. Energie: " + Ji(state, "energy") + " · Kosten: " + Ji(campaign, "energyCost")));
                foreach (var chapter in campaign?["chapters"] ?? new JArray())
                {
                    scroll.Add(SectionLabel("Kapitel " + (Ji(chapter, "index") + 1) + " · " + (string)chapter["factionName"]));
                    scroll.Add(InfoLabel((string)chapter["story"]));
                    scroll.Add(InfoLabel("Gegnermacht " + Ji(chapter, "might") + " · HQ " + Ji(chapter, "unlockHq") + (Jb(chapter, "done") ? " · abgeschlossen" : "")));
                    AppendReward(scroll, chapter["reward"]);
                    if (Jb(chapter, "current")) scroll.Add(ActionButton("Kapitel angreifen", () => _game.CampaignAttack(), Jb(chapter, "attackable") && Ji(state, "energy") >= Ji(campaign, "energyCost")));
                }
                if (Jb(campaign, "allDone")) scroll.Add(InfoLabel("Kampagne abgeschlossen."));
            }
            else if (_progressionPanel == "explore")
            {
                foreach (var spot in state["explore"] ?? new JArray())
                {
                    string id = (string)spot["id"];
                    scroll.Add(SectionLabel((string)spot["name"])); scroll.Add(InfoLabel((string)spot["prompt"]));
                    AppendReward(scroll, spot["reward"]);
                    string label = !Jb(spot, "unlocked") ? "HQ " + Ji(spot, "unlockHq") + " benötigt" : !Jb(spot, "ready") ? "Bereit in " + Mmss((long?)spot["readyUnix"] - Base3D.NowUnix() ?? 0) : "Durchsuchen";
                    scroll.Add(ActionButton(label, () => _game.ExploreClaim(id), Jb(spot, "unlocked") && Jb(spot, "ready")));
                }
            }
            else if (_progressionPanel == "dialogue") BuildDialogueContent(scroll);
            else
            {
                var story = state["story"]?["current"];
                scroll.Add(SectionLabel("Story"));
                if (story == null || story.Type == JTokenType.Null) scroll.Add(InfoLabel("Alle Story-Aufgaben abgeschlossen."));
                else
                {
                    scroll.Add(InfoLabel((string)story["title"] + "\n" + (string)story["text"] + "\n" + (string)story["desc"]));
                    AppendReward(scroll, story["reward"]);
                    scroll.Add(ActionButton("Story-Belohnung abholen", () => _game.StoryClaim(), Jb(story, "done")));
                }
                scroll.Add(SectionLabel("Stadtereignis"));
                var city = state["cityEvent"];
                if (city == null || city.Type == JTokenType.Null) scroll.Add(InfoLabel("Zurzeit kein Ereignis."));
                else
                {
                    scroll.Add(InfoLabel((string)city["title"] + "\n" + (string)city["prompt"]));
                    foreach (var choice in city["choices"] ?? new JArray())
                    {
                        int index = Ji(choice, "index");
                        scroll.Add(ActionButton((string)choice["label"], () => _game.CityEventChoose(index), true));
                    }
                }
                scroll.Add(SectionLabel("Bewohner"));
                foreach (var npc in state["npcs"] ?? new JArray())
                {
                    string id = (string)npc["id"];
                    scroll.Add(InfoLabel((string)npc["name"] + " · " + (string)npc["role"] + "\n" + (string)npc["greet"]));
                    if (Jb(npc, "hasDialogue")) scroll.Add(MakeButton("Gespräch", () => OpenDialogue(id), false));
                }
            }
            scroll.Add(InfoLabel(_game.StatusMessage));
        }

        void AppendReward(VisualElement parent, JToken reward)
        {
            if (!(reward is JObject values)) return;
            foreach (var property in values.Properties())
            {
                if (property.Value.Type == JTokenType.Integer || property.Value.Type == JTokenType.Float)
                    parent.Add(PerkRow(property.Name, "+" + property.Value));
                else if (property.Value is JObject nested) AppendReward(parent, nested);
            }
        }

        void AppendHeroProgression(VisualElement parent, JToken hero)
        {
            string id = (string)hero["id"];
            var state = _game.ServerState;
            parent.Add(SectionLabel("Fähigkeiten · Splitter " + Ji(state, "heroShards")));
            foreach (var skill in hero["skills"] ?? new JArray())
            {
                bool unlocked = Jb(skill, "unlocked");
                parent.Add(InfoLabel((string)skill["name"] + " · Stufe " + Ji(skill, "reqLevel") + " · " + Ji(skill, "cost") + " Splitter" + (unlocked ? " · freigeschaltet" : "")));
                if (!unlocked && Ji(skill, "tier") == Ji(hero, "skillTier") + 1)
                    parent.Add(ActionButton("Fähigkeit freischalten", () => _game.HeroSkill(id), Ji(hero, "level") >= Ji(skill, "reqLevel") && Ji(state, "heroShards") >= Ji(skill, "cost")));
            }
            parent.Add(SectionLabel("Ausrüstung · Kauf ersetzt denselben Slot"));
            foreach (var gear in state?["heroGear"] ?? new JArray())
            {
                string gearId = (string)gear["id"], slot = (string)gear["slot"];
                bool equipped = (string)hero["gear"]?[slot] == gearId;
                parent.Add(InfoLabel((string)gear["name"] + " · " + slot + " · Angriff +" + PctD(gear["atk"]) + "% · Zähigkeit +" + PctD(gear["tough"]) + "%"));
                parent.Add(ActionButton(equipped ? "Angelegt" : "Kaufen & anlegen · ◆" + Ji(gear, "cost"), () => _game.HeroEquip(id, gearId), !equipped && Ji(state, "tokens") >= Ji(gear, "cost")));
            }
        }

        async void OpenDialogue(string npc)
        {
            CloseModal(); _progressionPanel = "dialogue";
            int generation = _dialogueGeneration;
            BuildProgressionModal();
            var dialogue = await _game.DialogueGet(npc);
            if (this == null || generation != _dialogueGeneration) return;
            _dialogue = dialogue; BuildProgressionModal();
        }

        void BuildDialogueContent(VisualElement parent)
        {
            if (_dialogue == null) { parent.Add(InfoLabel(_game.RequestPending ? "Gespräch wird geladen …" : _game.StatusMessage)); return; }
            parent.Add(InfoLabel((string)_dialogue["text"]));
            foreach (var option in _dialogue["options"] ?? new JArray())
            {
                int index = Ji(option, "index");
                var button = MakeButton((string)option["label"], () => ChooseDialogue(index), false);
                button.SetEnabled(!_game.RequestPending); button.style.marginBottom = 8; parent.Add(button);
            }
        }

        async void ChooseDialogue(int option)
        {
            if (_dialogue == null || _game.RequestPending) return;
            int generation = _dialogueGeneration;
            var next = await _game.DialogueChoose((string)_dialogue["npc"], (string)_dialogue["node"], option);
            if (this == null || generation != _dialogueGeneration) return;
            if (next == null) { BuildProgressionModal(); return; }
            string action = (string)next["action"];
            if (action == "end") { CloseModal(); return; }
            if (action != null && action.StartsWith("open:", StringComparison.Ordinal))
            {
                string panel = action.Substring(5); CloseModal();
                if (panel == "campaign") OpenProgression("campaign");
                else if (panel == "research") ToggleResearch();
                else _game.OpenBuildingPanel(panel);
                return;
            }
            _dialogue = next; BuildProgressionModal();
        }
    }
}
