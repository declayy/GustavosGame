using System.Linq;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Einstiegspunkte fuer Headless-Bakes via `-executeMethod` (Unity-Batchmode). Der Editor muss geschlossen
    /// sein (Projekt-Lock). Beispiele:
    ///
    ///   Unity.exe -batchmode -quit -projectPath "..." -logFile - ^
    ///     -executeMethod Gustavos.AssetForge.AssetForgeBatch.BakeJob Buildings Headquarters
    ///
    ///   Unity.exe -batchmode -quit -projectPath "..." -logFile - ^
    ///     -executeMethod Gustavos.AssetForge.AssetForgeBatch.BakeCategory Buildings
    ///
    ///   Unity.exe -batchmode -quit -projectPath "..." -logFile - ^
    ///     -executeMethod Gustavos.AssetForge.AssetForgeBatch.BakeAll
    ///
    ///   Unity.exe -batchmode -quit -projectPath "..." -logFile - ^
    ///     -executeMethod Gustavos.AssetForge.AssetForgeBatch.BakeFromPrompt maechtiges hauptquartier stufe 9
    ///
    /// WICHTIG: KEIN -nographics — sonst findet kein echtes Rendering statt.
    /// </summary>
    public static class AssetForgeBatch
    {
        public static void BakeCategory()
        {
            string category = ArgAfter(nameof(BakeCategory), 0);
            if (string.IsNullOrEmpty(category))
            { Debug.LogError("[AssetForge] Nutzung: -executeMethod ...BakeCategory <Kategorie>"); return; }
            int n = AssetForgeRunner.BakeCategory(category, job => Debug.Log("[AssetForge] gebacken: " + job.OutputPath));
            Debug.Log($"[AssetForge] Kategorie '{category}': {n} Assets gebacken.");
        }

        public static void BakeJob()
        {
            string category = ArgAfter(nameof(BakeJob), 0);
            string jobId = ArgAfter(nameof(BakeJob), 1);
            if (string.IsNullOrEmpty(category) || string.IsNullOrEmpty(jobId))
            { Debug.LogError("[AssetForge] Nutzung: -executeMethod ...BakeJob <Kategorie> <JobId-oder-Praefix>"); return; }
            int n = AssetForgeRunner.BakeJobById(category, jobId, job => Debug.Log("[AssetForge] gebacken: " + job.OutputPath));
            Debug.Log($"[AssetForge] '{jobId}' in '{category}': {n} Assets gebacken.");
        }

        public static void BakeAll()
        {
            int n = AssetForgeRunner.BakeAll(job => Debug.Log("[AssetForge] gebacken: " + job.OutputPath));
            Debug.Log($"[AssetForge] Alle Kategorien: {n} Assets gebacken.");
        }

        /// <summary>Backt genau EIN Asset "per Prompt" — der Text nach dem Methodennamen (beliebig viele
        /// Woerter/Leerzeichen) wird gegen den ganzen Katalog gematcht (siehe PromptQuery).</summary>
        public static void BakeFromPrompt()
        {
            string prompt = ArgsFrom(nameof(BakeFromPrompt));
            if (string.IsNullOrEmpty(prompt))
            { Debug.LogError("[AssetForge] Nutzung: -executeMethod ...BakeFromPrompt <freier Text>"); return; }
            var (match, tex) = AssetForgeRunner.BakeFromPrompt(prompt);
            if (tex != null) UnityEngine.Object.DestroyImmediate(tex);
            if (match == null) Debug.LogWarning("[AssetForge] Kein Treffer.");
        }

        /// <summary>Backt EINEN Job unter einem BELIEBIGEN Style-Preset in einen Vorschau-Pfad -- Antwort auf
        /// "muss fuer jede Art von Spiel/Grafik funktionieren, nicht nur unseres". Ueberschreibt NIE den
        /// kanonischen GrimIso-Katalog. Beispiel:
        ///   -executeMethod ...BakePreview Buildings Headquarters SunnyKingdom</summary>
        public static void BakePreview()
        {
            string category = ArgAfter(nameof(BakePreview), 0);
            string jobId = ArgAfter(nameof(BakePreview), 1);
            string styleName = ArgAfter(nameof(BakePreview), 2);
            if (string.IsNullOrEmpty(category) || string.IsNullOrEmpty(jobId) || string.IsNullOrEmpty(styleName))
            { Debug.LogError("[AssetForge] Nutzung: -executeMethod ...BakePreview <Kategorie> <JobId> <StyleName>"); return; }
            var tex = AssetForgeRunner.BakeJobPreview(category, jobId, styleName, out var savedPath);
            if (tex != null) { Debug.Log("[AssetForge] Vorschau gebacken: " + savedPath); UnityEngine.Object.DestroyImmediate(tex); }
        }

        /// <summary>Findet das n-te Argument NACH dem letzten Token, das auf `-executeMethod &lt;...&gt;.methodName`
        /// endet — so lassen sich beliebig viele freie Parameter uebergeben (Unity kennt fuer -executeMethod
        /// selbst keine typisierten Parameter).</summary>
        static string ArgAfter(string methodName, int index)
        {
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i].EndsWith(methodName))
                {
                    int idx = i + 1 + index;
                    if (idx < args.Length && !args[idx].StartsWith("-")) return args[idx];
                    return null;
                }
            }
            return null;
        }

        /// <summary>Fuegt ALLE Argumente nach dem Methodennamen mit Leerzeichen zu einem freien Prompt-Text
        /// zusammen (Unity gibt -executeMethod-Parameter space-getrennt weiter, ohne Original-Anfuehrungszeichen).</summary>
        static string ArgsFrom(string methodName)
        {
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
                if (args[i].EndsWith(methodName))
                    return string.Join(" ", args.Skip(i + 1).TakeWhile(a => !a.StartsWith("-")));
            return null;
        }
    }
}
