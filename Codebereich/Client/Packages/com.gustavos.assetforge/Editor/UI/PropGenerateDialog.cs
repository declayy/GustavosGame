using UnityEditor;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Dialog fuer die Requisiten-/Objekt-Generierung mit Wahl der Stufe-2-Engine.
    ///
    /// Die Engine-Wahl ist bewusst sichtbar und nicht automatisch, weil beide Optionen auf
    /// dieser 12GB-Karte NICHT gleichzeitig geladen sein koennen (gemessen: SDXL + TripoSR +
    /// TRELLIS lassen nur ~326 MiB frei, wodurch schon die Bildgenerierung in den Timeout
    /// laeuft). Welche Engine verfuegbar ist, entscheidet sich beim Serverstart -- der Dialog
    /// kann das nicht erraten, deshalb steht es explizit hier.
    /// </summary>
    public class PropGenerateDialog : EditorWindow
    {
        public struct Result
        {
            public bool Confirmed;
            public string Subject;
            public string Style;
            public string Engine;
            public int TargetFaces;
            public int Candidates;
            public bool SavePrefab;
        }

        private Result _result;
        private int _engineIndex;

        private static readonly string[] EngineLabels =
        {
            "TripoSR -- schnell (Server-Standard)",
            "TRELLIS -- beste Qualitaet (Server mit SKIP_TRIPOSR=1 + Port 7960)",
        };

        public static Result Show()
        {
            var w = CreateInstance<PropGenerateDialog>();
            w.titleContent = new GUIContent("AssetForge -- Objekt generieren (KI, lokal)");
            w._result = new Result
            {
                Subject = "",
                Style = "grimiso",
                Engine = "triposr",
                TargetFaces = 3000,
                Candidates = 2,
                SavePrefab = true,
            };
            w.minSize = new Vector2(500, 300);
            w.maxSize = new Vector2(500, 300);
            w.ShowModalUtility();
            return w._result;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField(
                "Beschreibung des Objekts (Englisch empfohlen, z.B. \"a wooden crate with metal reinforcements\"):",
                EditorStyles.wordWrappedLabel);
            _result.Subject = EditorGUILayout.TextField(_result.Subject);

            EditorGUILayout.Space();
            _result.Style = EditorGUILayout.TextField(
                new GUIContent("Stil", "grimiso / sunnykingdom / neonsprawl / none -- oder Freitext"),
                _result.Style);

            EditorGUILayout.Space();
            _engineIndex = EditorGUILayout.Popup("Engine", _engineIndex, EngineLabels);
            _result.Engine = _engineIndex == 1 ? "trellis" : "triposr";

            _result.Candidates = EditorGUILayout.IntSlider(
                new GUIContent("Kandidaten",
                    "Wie viele Bilder erzeugt und bewertet werden, bevor eines rekonstruiert wird. "
                    + "Mehr Kandidaten sortieren missratene Bilder (Collage, angeschnitten) aus, "
                    + "kosten aber je ~20s."),
                _result.Candidates, 1, 5);

            using (new EditorGUI.DisabledScope(_result.Engine == "trellis"))
            {
                _result.TargetFaces = EditorGUILayout.IntField(
                    new GUIContent("Ziel-Dreiecke",
                        "Fuer Handyspiele ueblich: 500-5000. 0 = keine Reduktion."),
                    _result.TargetFaces);
            }

            _result.SavePrefab = EditorGUILayout.ToggleLeft(
                new GUIContent("Als Prefab speichern (empfohlen)",
                    "Ohne Prefab bleibt das Ergebnis nur ein loses Objekt in der aktuellen Szene."),
                _result.SavePrefab);

            EditorGUILayout.HelpBox(
                _result.Engine == "trellis"
                    ? "TRELLIS liefert bereits eine UV-Textur und ~42k Dreiecke. Eine Reduktion "
                      + "wuerde die Textur zerstoeren und wird daher uebersprungen -- deshalb ist "
                      + "das Feld oben deaktiviert.\nVoraussetzung: TRELLIS-Server laeuft "
                      + "(TRELLIS/start_trellis.bat) UND der Hauptserver wurde mit SKIP_TRIPOSR=1 "
                      + "gestartet. Beide Engines passen nicht gleichzeitig in den Grafikspeicher."
                    : "TripoSR ist schneller, liefert aber nur Vertexfarben; die UV-Textur wird "
                      + "nachtraeglich gebacken. Fuer sichtbar bessere Geometrie: TRELLIS waehlen.",
                MessageType.Info);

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
                        _result.Confirmed = true;
                        Close();
                    }
                }
            }
        }
    }
}
