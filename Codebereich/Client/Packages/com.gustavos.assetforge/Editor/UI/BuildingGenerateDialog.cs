using UnityEditor;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Dialog fuer "spielfertige" KI-Gebaeude: Prompt + Zielgebaeudetyp + Tier.
    ///
    /// Warum Typ und Tier ueberhaupt abgefragt werden (statt einfach einen freien Namen zu
    /// nehmen): `Sprites.Building()` im Client sucht Sprites ausschliesslich unter den Namen
    /// `&lt;Type&gt;_l&lt;Level&gt;` / `&lt;Type&gt;_t&lt;Tier&gt;` / `&lt;Type&gt;`. Ein frei
    /// benanntes Sprite ist fuer das Spiel unsichtbar. Ueber die Auswahl hier landet das
    /// Ergebnis unter einem Namen, den das Spiel tatsaechlich findet -- und mit dem Footprint
    /// des gewaehlten Typs, damit der Massstab zu den handgebauten Gebaeuden passt.
    /// </summary>
    public class BuildingGenerateDialog : EditorWindow
    {
        public struct Result
        {
            public bool Confirmed;
            public string Subject;
            public string Type;
            public int Tier;
            public string Style;
            public bool ReplaceGameSprite;
        }

        private Result _result;
        private int _typeIndex;
        private string[] _typeNames;

        public static Result Show()
        {
            var window = CreateInstance<BuildingGenerateDialog>();
            window.titleContent = new GUIContent("AssetForge -- Gebaeude generieren (KI, lokal)");
            window._typeNames = BuildingCatalog.TypeNames;
            window._result = new Result
            {
                Subject = "",
                Tier = 1,
                Style = "grimiso",
                ReplaceGameSprite = true,
            };
            window.minSize = new Vector2(470, 260);
            window.maxSize = new Vector2(470, 260);
            window.ShowModalUtility();
            return window._result;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField(
                "Beschreibung des Gebaeudes (Englisch empfohlen). Nur Aussenhuelle -- kein Interieur.",
                EditorStyles.wordWrappedLabel);
            _result.Subject = EditorGUILayout.TextField(_result.Subject);

            EditorGUILayout.Space();
            _result.Style = EditorGUILayout.TextField(
                new GUIContent("Stil", "grimiso / sunnykingdom / neonsprawl / none -- oder beliebiger Freitext"),
                _result.Style);

            EditorGUILayout.Space();
            _result.ReplaceGameSprite = EditorGUILayout.ToggleLeft(
                new GUIContent("Direkt als Spiel-Sprite einsetzen (empfohlen)",
                    "Speichert unter <Typ>_t<Tier>.png -- nur so findet das Spiel das Sprite ueberhaupt. "
                    + "Ohne diese Option landet es als AI_<name>.png und ist reine Vorschau/Konzeptkunst."),
                _result.ReplaceGameSprite);

            using (new EditorGUI.DisabledScope(!_result.ReplaceGameSprite))
            {
                _typeIndex = EditorGUILayout.Popup("Gebaeudetyp", _typeIndex, _typeNames);
                _result.Tier = EditorGUILayout.IntSlider("Tier", _result.Tier, 1, 10);

                string type = _typeNames[Mathf.Clamp(_typeIndex, 0, _typeNames.Length - 1)];
                EditorGUILayout.HelpBox(
                    $"Ziel: Assets/Resources/Buildings2D/{BuildingCatalog.SpriteName(type, _result.Tier)}.png\n"
                    + $"Footprint {BuildingCatalog.FootprintOf(type):0.#} (gleicher Massstab wie das handgebaute "
                    + $"{type}).\nEine vorhandene Datei mit diesem Namen wird UEBERSCHRIEBEN.",
                    MessageType.Info);
            }

            if (!_result.ReplaceGameSprite)
            {
                EditorGUILayout.HelpBox(
                    "Ohne 'direkt einsetzen' wird das Sprite als AI_<name>.png gespeichert. Das Spiel "
                    + "zeigt es NICHT an (Sprites.Building() sucht nur nach <Typ>_t<Tier> o. ae.) -- "
                    + "brauchbar als Vorschau, nicht als fertiges Asset.",
                    MessageType.Warning);
            }

            GUILayout.FlexibleSpace();
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Abbrechen", GUILayout.Width(90)))
                {
                    _result.Confirmed = false;
                    Close();
                }
                using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(_result.Subject)))
                {
                    if (GUILayout.Button("Generieren", GUILayout.Width(90)))
                    {
                        _result.Type = _typeNames[Mathf.Clamp(_typeIndex, 0, _typeNames.Length - 1)];
                        _result.Confirmed = true;
                        Close();
                    }
                }
            }
        }
    }
}
