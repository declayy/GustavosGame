using System.Collections.Generic;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Ein einzelner Bake-Auftrag: was gebaut wird, mit welchem Seed/Tier, wohin es gespeichert wird.
    /// Rezepte erzeugen Listen davon; der Kern kennt nur diese Datenstruktur, nie eine konkrete Kategorie.
    /// </summary>
    public sealed class AssetJob
    {
        /// <summary>Eindeutig innerhalb der Kategorie, z. B. "Headquarters_t3". Batch-Bake matched per Praefix.</summary>
        public string Id;
        public string DisplayName;
        /// <summary>Baustufe/Raritaet/Variante – Bedeutung ist kategorie-abhaengig. 1-basiert.</summary>
        public int Tier = 1;
        /// <summary>Treibt deterministische Variation (Kit-Auswahl, Prop-Platzierung). Gleicher Seed = gleiches Ergebnis.</summary>
        public int Seed;
        /// <summary>Projekt-relativer Ausgabepfad, z. B. "Assets/Resources/Buildings2D/Headquarters_t3.png".</summary>
        public string OutputPath;
        /// <summary>Zusaetzliche Suchbegriffe fuer PromptQuery, z. B. deutsche Synonyme ("hauptquartier" fuer
        /// "Headquarters") — Id/DisplayName sind meist Code-Bezeichner (Englisch), Nutzer tippen oft anders.</summary>
        public string Aliases = "";
        public Dictionary<string, object> Params = new Dictionary<string, object>();

        public T Get<T>(string key, T fallback = default)
        {
            if (Params.TryGetValue(key, out var v) && v is T t) return t;
            return fallback;
        }
    }
}
