using System;
using UnityEditor;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>Gemeinsame Bake-Logik fuer Editor-Fenster und Batch-Modus — ein einziger Codepfad, egal ob
    /// interaktiv oder headless per -executeMethod aufgerufen.</summary>
    public static class AssetForgeRunner
    {
        const string DefaultStylePath = "Assets/Editor/AssetForge/DefaultStyle.asset";

        public static StyleConfig LoadDefaultStyle()
        {
            var guids = AssetDatabase.FindAssets("t:StyleConfig");
            if (guids.Length > 0)
                return AssetDatabase.LoadAssetAtPath<StyleConfig>(AssetDatabase.GUIDToAssetPath(guids[0]));

            var created = StyleConfig.CreateGrimIsoDefault();
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(
                System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), DefaultStylePath)));
            AssetDatabase.CreateAsset(created, DefaultStylePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[AssetForge] Kein StyleConfig-Asset gefunden – GrimIso-Default angelegt unter " + DefaultStylePath);
            return created;
        }

        /// <summary>Laedt ein NAMENTLICHES Style-Preset (GrimIso/SunnyKingdom/NeonSprawl/...), legt es beim
        /// ersten Aufruf persistent an, falls es noch fehlt. Antwort auf "muss fuer jede Art von Spiel/Grafik
        /// funktionieren, nicht nur unseres" -- Struktur (Rezepte) und Stil (StyleConfig) sind getrennt, ein
        /// anderes Spiel/Genre braucht nur ein anderes Preset, keinen Rezept-Umbau. GrimIso bleibt bewusst der
        /// kanonische Default (siehe LoadDefaultStyle) -- diese Presets sind zusaetzlich, nicht ersetzend.</summary>
        public static StyleConfig LoadStyleByName(string name)
        {
            if (string.Equals(name, "GrimIso", StringComparison.OrdinalIgnoreCase)) return LoadDefaultStyle();

            string path = $"Assets/Editor/AssetForge/Style_{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<StyleConfig>(path);
            if (existing != null) return existing;

            StyleConfig created = name switch
            {
                "SunnyKingdom" => StyleConfig.CreateSunnyKingdomDefault(),
                "NeonSprawl" => StyleConfig.CreateNeonSprawlDefault(),
                _ => null,
            };
            if (created == null)
            {
                Debug.LogError("[AssetForge] Unbekanntes Style-Preset: " + name + " -- falle auf GrimIso zurueck.");
                return LoadDefaultStyle();
            }

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(
                System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), path)));
            AssetDatabase.CreateAsset(created, path);
            AssetDatabase.SaveAssets();
            Debug.Log("[AssetForge] Style-Preset angelegt: " + path);
            return created;
        }

        /// <summary>Backt EINEN Job unter einem BELIEBIGEN Style-Preset in einen Vorschau-Pfad statt in den
        /// kanonischen Katalog-Pfad -- damit das Ausprobieren anderer Grafik-Stile NIE die echten, unter GrimIso
        /// gebackenen Spiel-Assets ueberschreibt.</summary>
        public static Texture2D BakeJobPreview(string category, string jobIdOrPrefix, string styleName, out string savedPath)
        {
            savedPath = null;
            var recipe = RecipeRegistry.Find(category);
            if (recipe == null) { Debug.LogError("[AssetForge] Unbekannte Kategorie: " + category); return null; }
            var job = System.Linq.Enumerable.FirstOrDefault(recipe.EnumerateJobs(), j =>
                string.Equals(j.Id, jobIdOrPrefix, StringComparison.OrdinalIgnoreCase) ||
                j.Id.StartsWith(jobIdOrPrefix, StringComparison.OrdinalIgnoreCase));
            if (job == null) { Debug.LogError($"[AssetForge] Kein Job '{jobIdOrPrefix}' in '{category}'."); return null; }

            var style = LoadStyleByName(styleName);
            var materials = new MaterialLibrary(style);
            string previewPath = $"Assets/Editor/AssetForge/StylePreview/{styleName}_{job.Id}.png";
            job.OutputPath = previewPath;   // Kopie der Job-Referenz aus EnumerateJobs -- kanonischer Katalog bleibt unberuehrt

            var tex = BakeJob(recipe, job, style, materials);
            AssetDatabase.SaveAssets();
            savedPath = previewPath;
            return tex;
        }

        public static Texture2D BakeJob(IAssetRecipe recipe, AssetJob job, StyleConfig style, MaterialLibrary materials)
        {
            var root = new GameObject(job.Id);
            try
            {
                recipe.Build(root, job, materials, style);
                float frameWidth = job.Get("FrameWidth", 0f);
                float frameHeight = job.Get("FrameHeight", 0f);
                float? padding = job.Params.TryGetValue("Padding", out var pv) && pv is float pf ? pf : (float?)null;
                var tex = TransparentRenderer.Capture(root, recipe.Camera, style, frameWidth, frameHeight, padding);
                if (!string.IsNullOrEmpty(job.OutputPath))
                {
                    TransparentRenderer.SavePng(tex, job.OutputPath);
                    AtlasHook.Register(recipe.Category, job.OutputPath);
                }
                return tex;
            }
            catch
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                throw;
            }
            finally
            {
                // Capture() hat den Content bereits in die Preview-Szene verschoben und die Szene geschlossen
                // (zerstoert root+Kinder mit) -> jetzt sind auch die per-Job-Glow-/Verwitterungs-Materialklone
                // (nicht der MaterialLibrary-Cache!) sicher freizugeben. Siehe TransientTracker-Kommentar.
                TransientTracker.ReleaseAll();
            }
        }

        public static int BakeCategory(string category, Action<AssetJob> onEach = null)
        {
            var recipe = RecipeRegistry.Find(category);
            if (recipe == null) { Debug.LogError("[AssetForge] Unbekannte Kategorie: " + category); return 0; }
            var style = LoadDefaultStyle();
            var materials = new MaterialLibrary(style);
            int n = 0;
            foreach (var job in recipe.EnumerateJobs())
            {
                var tex = BakeJob(recipe, job, style, materials);
                UnityEngine.Object.DestroyImmediate(tex);
                onEach?.Invoke(job);
                n++;
                if (n % 4 == 0) Flush();
            }
            Flush();
            if (recipe is IPostProcessRecipe post) post.PostProcess();
            return n;
        }

        public static int BakeJobById(string category, string jobIdOrPrefix, Action<AssetJob> onEach = null)
        {
            var recipe = RecipeRegistry.Find(category);
            if (recipe == null) { Debug.LogError("[AssetForge] Unbekannte Kategorie: " + category); return 0; }
            var style = LoadDefaultStyle();
            var materials = new MaterialLibrary(style);
            int n = 0;
            foreach (var job in recipe.EnumerateJobs())
            {
                bool match = string.Equals(job.Id, jobIdOrPrefix, StringComparison.OrdinalIgnoreCase)
                          || job.Id.StartsWith(jobIdOrPrefix, StringComparison.OrdinalIgnoreCase);
                if (!match) continue;
                var tex = BakeJob(recipe, job, style, materials);
                UnityEngine.Object.DestroyImmediate(tex);
                onEach?.Invoke(job);
                n++;
                if (n % 4 == 0) Flush();
            }
            Flush();
            return n;
        }

        public static int BakeAll(Action<AssetJob> onEach = null)
        {
            int total = 0;
            foreach (var recipe in RecipeRegistry.All()) total += BakeCategory(recipe.Category, onEach);
            return total;
        }

        /// <summary>Batch-Bakes erzeugen viele kurzlebige Texturen/GameObjects; ohne periodisches Aufraeumen
        /// sammeln sich native Engine-Objekte an (beobachtet: Out-of-Memory dreimal in dieser Session, zuletzt
        /// bei Job 99/140 trotz Flush alle 8 Jobs -- die Absturzstelle variiert je nach Laufwerks-/OS-Zustand,
        /// der Trend ist aber klar genug, um die Taktung sicherheitshalber auf alle 4 Jobs zu verdoppeln statt
        /// erneut nur punktuell nachzubessern). Kostet beim Offline-Bake nichts Relevantes.</summary>
        static void Flush()
        {
            AssetDatabase.SaveAssets();
            EditorUtility.UnloadUnusedAssetsImmediate();   // synchron, im Gegensatz zu Resources.UnloadUnusedAssets()
            GC.Collect();
        }

        /// <summary>"Per Prompt" backen: findet den besten Treffer im ganzen Katalog (siehe PromptQuery) und
        /// backt genau diesen einen Job. Gibt den Treffer + das gerenderte Bild zurueck (null, wenn kein
        /// Treffer ueber Score 0 hinaus gefunden wurde).</summary>
        public static (PromptQuery.Match? match, Texture2D tex) BakeFromPrompt(string prompt)
        {
            var best = PromptQuery.Best(prompt);
            if (best == null)
            {
                Debug.LogWarning("[AssetForge] Kein Treffer fuer Prompt: \"" + prompt + "\"");
                return (null, null);
            }
            var style = LoadDefaultStyle();
            var materials = new MaterialLibrary(style);
            var tex = BakeJob(best.Value.Recipe, best.Value.Job, style, materials);
            AssetDatabase.SaveAssets();
            Debug.Log($"[AssetForge] Prompt \"{prompt}\" -> {best.Value.Recipe.Category}/{best.Value.Job.Id} " +
                      $"(Score {best.Value.Score}) -> {best.Value.Job.OutputPath}");
            return (best, tex);
        }
    }
}
