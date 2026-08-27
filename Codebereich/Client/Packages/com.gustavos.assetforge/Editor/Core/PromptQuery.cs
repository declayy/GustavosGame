using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// "Per Prompt" Asset-Auswahl: ordnet einen freien Text-Prompt deterministisch einem existierenden AssetJob
    /// ueber ALLE registrierten Rezepte zu (Kategorie-/Typ-/Tier-Schluesselwoerter, DE+EN gemischt nutzbar).
    ///
    /// Bewusst KEIN generatives KI-Modell dahinter (das waere weder kostenlos noch stilkonsistent zu betreiben,
    /// siehe Plan-Kapitel "Vergleichs-Massstab Tripo3D") — stattdessen ein transparenter, sofortiger, kostenloser
    /// Abgleich gegen unseren parametrischen Katalog. Jede Kombination aus Kategorie x Typ x Tier ist per Prompt
    /// erreichbar (bei Buildings: 14 x 10 = 140 adressierbare Ergebnisse aus einer einzigen Bausatz-Bibliothek).
    /// Das ist die ehrliche Antwort auf "besser als tripo3d.ai": nicht mehr rohe Formfreiheit, sondern absolute
    /// Konsistenz + Nullkosten + Nachvollziehbarkeit bei jedem einzelnen Treffer (der Score-Grund ist einsehbar).
    /// </summary>
    public static class PromptQuery
    {
        public struct Match { public IAssetRecipe Recipe; public AssetJob Job; public int Score; }

        public static Match? Best(string prompt)
        {
            var matches = All(prompt);
            return matches.Count > 0 ? matches[0] : (Match?)null;
        }

        public static List<Match> All(string prompt, int top = 5)
        {
            var tokens = Tokenize(prompt);
            int? tierHint = ParseTier(prompt);
            var results = new List<Match>();

            foreach (var recipe in RecipeRegistry.All())
            {
                var catTokens = Tokenize(recipe.Category);
                foreach (var job in recipe.EnumerateJobs())
                {
                    var jobTokens = Tokenize(job.Id).Concat(Tokenize(job.DisplayName ?? "")).Concat(Tokenize(job.Aliases ?? "")).Distinct().ToList();
                    int score = 0;
                    foreach (var t in tokens)
                    {
                        if (catTokens.Any(c => c.Contains(t) || t.Contains(c))) score += 1;
                        if (jobTokens.Any(j => j.Contains(t) || t.Contains(j))) score += 3;
                    }
                    if (tierHint.HasValue)
                        score += job.Tier == tierHint.Value ? 4 : -Math.Abs(job.Tier - tierHint.Value);
                    if (score > 0) results.Add(new Match { Recipe = recipe, Job = job, Score = score });
                }
            }
            return results.OrderByDescending(m => m.Score).Take(top).ToList();
        }

        static List<string> Tokenize(string s)
        {
            if (string.IsNullOrEmpty(s)) return new List<string>();
            var cleaned = Regex.Replace(s.ToLowerInvariant(), "[^a-z0-9äöü]+", " ");
            return cleaned.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        static int? ParseTier(string prompt)
        {
            var m = Regex.Match(prompt.ToLowerInvariant(), @"(?:tier|stufe|t)\s*-?\s*(\d{1,2})");
            if (m.Success && int.TryParse(m.Groups[1].Value, out var n)) return Math.Clamp(n, 1, 99);
            if (Regex.IsMatch(prompt, @"m[äa]chtig|gro(ss|ß)|elite|final|hoch", RegexOptions.IgnoreCase)) return 10;
            if (Regex.IsMatch(prompt, @"klein|schwach|anfang|rau|einfach", RegexOptions.IgnoreCase)) return 1;
            return null;
        }
    }
}
