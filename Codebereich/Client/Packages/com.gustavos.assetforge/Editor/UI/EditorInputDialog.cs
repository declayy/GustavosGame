using UnityEditor;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Minimaler modaler Text-Eingabedialog -- Unity liefert dafuer kein eingebautes Pendant zu
    /// EditorUtility.DisplayDialog (das kann nur Buttons, keinen Text erfassen).
    /// </summary>
    public class EditorInputDialog : EditorWindow
    {
        private string _message;
        private string _input;
        private bool _confirmed;
        private bool _closed;

        public static string Show(string title, string message, string defaultValue)
        {
            var window = CreateInstance<EditorInputDialog>();
            window.titleContent = new GUIContent(title);
            window._message = message;
            window._input = defaultValue;
            window.minSize = new Vector2(420, 110);
            window.maxSize = new Vector2(420, 110);
            window.ShowModalUtility();
            return window._confirmed ? window._input : null;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField(_message, EditorStyles.wordWrappedLabel);
            GUI.SetNextControlName("EditorInputDialog_Field");
            _input = EditorGUILayout.TextField(_input);
            EditorGUI.FocusTextInControl("EditorInputDialog_Field");

            var evt = Event.current;
            if (evt.type == EventType.KeyDown && (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter))
            {
                _confirmed = true;
                Close();
                evt.Use();
            }
            else if (evt.type == EventType.KeyDown && evt.keyCode == KeyCode.Escape)
            {
                _confirmed = false;
                Close();
                evt.Use();
            }

            GUILayout.FlexibleSpace();
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Abbrechen", GUILayout.Width(90)))
                {
                    _confirmed = false;
                    Close();
                }
                if (GUILayout.Button("Generieren", GUILayout.Width(90)))
                {
                    _confirmed = true;
                    Close();
                }
            }
        }
    }
}
