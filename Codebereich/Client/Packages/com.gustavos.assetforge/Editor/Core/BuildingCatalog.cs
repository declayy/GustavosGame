using System.Collections.Generic;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Die Gebaeudetypen des Spiels samt Footprint -- die Bruecke zwischen KI-Generierung und
    /// "landet tatsaechlich im Spiel" (Antwort auf die five-forge-Messlatte "drop-in ready"
    /// statt nur "geometrisch korrekt").
    ///
    /// Hintergrund, per Code-Recherche geklaert: `Sprites.Building()` im Client scannt den
    /// Buildings2D-Ordner NICHT, sondern laedt gezielt `&lt;Type&gt;_l&lt;Level&gt;`, dann
    /// `&lt;Type&gt;_t&lt;Tier&gt;`, dann bloss `&lt;Type&gt;`. Ein frei benanntes KI-Sprite
    /// (frueherer Standard `AI_&lt;slug&gt;.png`) ist fuer das Spiel deshalb schlicht unsichtbar,
    /// egal wie gut es aussieht. Wer ein KI-Gebaeude wirklich im Spiel sehen will, muss exakt
    /// eines dieser Namensmuster treffen -- diese Liste macht das auswaehlbar statt ratbar.
    ///
    /// Der Footprint ist ebenso wichtig wie der Name: `BuildingRecipe.EnumerateJobs()` backt
    /// jeden Typ mit `FrameWidth = Footprint * 0.9`. Nur wenn die KI-Variante DENSELBEN
    /// Footprint benutzt, steht sie spaeter massstabsgetreu neben den handgebauten Gebaeuden --
    /// sonst wirkt sie zufaellig zu gross oder zu klein.
    ///
    /// Werte gespiegelt aus BuildingRecipe.cs (GustavosGame Client). Bewusst dupliziert statt
    /// referenziert: dieses Package ist absichtlich unabhaengig vom konkreten Spielprojekt.
    /// Wenn dort ein Typ dazukommt oder ein Footprint sich aendert, hier nachziehen.
    /// </summary>
    public static class BuildingCatalog
    {
        public static readonly Dictionary<string, float> FootprintByType = new Dictionary<string, float>
        {
            ["Headquarters"] = 4f,
            ["ResearchLab"] = 3f,
            ["Hospital"] = 3f,
            ["Barracks"] = 3f,
            ["ShootingRange"] = 3f,
            ["VehicleDepot"] = 3f,
            ["Warehouse"] = 3f,
            ["Farm"] = 2f,
            ["Sawmill"] = 2f,
            ["SteelMill"] = 2f,
            ["Refinery"] = 2f,
            ["Embassy"] = 3f,
            ["House"] = 3f,
            ["EmergencyTent"] = 3f,
        };

        /// <summary>Stabile, alphabetisch sortierte Typnamen fuer Dropdowns.</summary>
        public static string[] TypeNames
        {
            get
            {
                var names = new List<string>(FootprintByType.Keys);
                names.Sort(string.CompareOrdinal);
                return names.ToArray();
            }
        }

        public static float FootprintOf(string type) =>
            FootprintByType.TryGetValue(type, out var f) ? f : 3f;

        /// <summary>
        /// Dateiname (ohne Endung) unter Assets/Resources/Buildings2D/, den
        /// `Sprites.Building()` tatsaechlich findet. Muster identisch zu
        /// `BuildingRecipe.EnumerateJobs()`.
        /// </summary>
        public static string SpriteName(string type, int tier) => $"{type}_t{tier}";
    }
}
