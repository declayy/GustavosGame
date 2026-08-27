using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>Interaktives Bake-Fenster: Kategorie aus der Registry waehlen, backen, letztes Ergebnis ansehen.
    /// Fuer Headless/CI siehe AssetForgeBatch.</summary>
    public class AssetForgeWindow : EditorWindow
    {
        StyleConfig _style;
        int _recipeIndex;
        Texture2D _preview;
        string _lastOutputPath;
        string _status = "";
        List<IAssetRecipe> _recipes;
        string _promptText = "mächtiges Hauptquartier Stufe 9";

        [MenuItem("Tools/AssetForge/Fenster oeffnen")]
        public static void Open() => GetWindow<AssetForgeWindow>("AssetForge");

        void OnEnable()
        {
            _recipes = RecipeRegistry.All();
            _style = AssetForgeRunner.LoadDefaultStyle();
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("AssetForge", EditorStyles.boldLabel);
            _style = (StyleConfig)EditorGUILayout.ObjectField("Style-Preset", _style, typeof(StyleConfig), false);

            EditorGUILayout.Space();
            if (GUILayout.Button("Rezepte neu scannen")) _recipes = RecipeRegistry.All();

            if (_recipes == null || _recipes.Count == 0)
            {
                EditorGUILayout.HelpBox("Keine IAssetRecipe-Implementierungen gefunden. Rezepte liegen im " +
                    "Spielprojekt unter Assets/Editor/AssetForge/Recipes/.", MessageType.Info);
                return;
            }

            var names = _recipes.Select(r => r.Category).ToArray();
            _recipeIndex = EditorGUILayout.Popup("Kategorie", Mathf.Clamp(_recipeIndex, 0, names.Length - 1), names);
            var recipe = _recipes[_recipeIndex];
            int jobCount = recipe.EnumerateJobs().Count();
            EditorGUILayout.LabelField("Jobs in Kategorie", jobCount.ToString());
            EditorGUILayout.LabelField("Kamera-Perspektive", recipe.Camera.Kind.ToString());

            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(EditorApplication.isCompiling))
            {
                if (GUILayout.Button($"Kategorie backen ({jobCount} Assets)"))
                    RunBake(() => AssetForgeRunner.BakeCategory(recipe.Category, OnJobDone));

                if (GUILayout.Button("ALLE Kategorien backen"))
                    RunBake(() => AssetForgeRunner.BakeAll(OnJobDone));
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Per Prompt backen", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Freier Text -> bester Treffer im GESAMTEN Katalog (alle Kategorien), " +
                "kein KI-Dienst, sofort und kostenlos. Beispiel: \"rostiges Stahlwerk Stufe 3\".", MessageType.None);
            _promptText = EditorGUILayout.TextField("Prompt", _promptText);
            using (new EditorGUI.DisabledScope(EditorApplication.isCompiling || string.IsNullOrWhiteSpace(_promptText)))
            {
                if (GUILayout.Button("Von Prompt backen"))
                    RunBake(() =>
                    {
                        var (match, tex) = AssetForgeRunner.BakeFromPrompt(_promptText);
                        if (tex != null) { _lastOutputPath = match?.Job.OutputPath; UnityEngine.Object.DestroyImmediate(tex); }
                        return match.HasValue ? 1 : 0;
                    });
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Status", _status);
            if (_preview != null)
            {
                EditorGUILayout.LabelField("Letztes Ergebnis", _lastOutputPath);
                var rect = GUILayoutUtility.GetRect(220, 220, GUILayout.ExpandWidth(false));
                EditorGUI.DrawTextureTransparent(rect, _preview, ScaleMode.ScaleToFit);
            }
        }

        void OnJobDone(AssetJob job) { _lastOutputPath = job.OutputPath; }

        void RunBake(System.Func<int> action)
        {
            _lastOutputPath = null;
            try
            {
                int n = action();
                _status = $"{n} Assets gebacken.";
                if (!string.IsNullOrEmpty(_lastOutputPath))
                    _preview = AssetDatabase.LoadAssetAtPath<Texture2D>(_lastOutputPath);
            }
            catch (System.Exception e)
            {
                _status = "Fehler: " + e.Message;
                Debug.LogException(e);
            }
            Repaint();
        }
    }
}
