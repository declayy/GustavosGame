using System.Collections.Generic;
using Gustavos.AssetForge;
using UnityEngine;

namespace GustavosGame.AssetForgeRecipes
{
    /// <summary>
    /// Fuenfte Kategorie: eigenstaendige Deko-Requisiten (Fass/Kiste/Sandsackwall/Zaun/Truemmer) zum Streuen auf
    /// der Karte/um Gebaeude — gebaut aus denselben PartKit-Bausteinen, die bei Buildings schon als Anbauteile
    /// existierten (Barrel/Crate/Sandbags), hier als eigenstaendige Sprites. Isometric wie Buildings, damit Props
    /// nahtlos in dieselbe Szene passen (gleicher Winkel/gleiches Licht).
    /// </summary>
    public class PropRecipe : IAssetRecipe
    {
        public string Category => "Props";
        public CameraProfile Camera => CameraProfile.Isometric();

        // Baum + Reifenstapel sind die ersten Nutzer der neuen echten Kegel-/Torus-Primitive (ProceduralMeshKit)
        // -- direkte Antwort auf "der Baukasten muss mehr Formen als nur Box/Zylinder/Kugel koennen".
        static readonly string[] Kinds = { "Barrel", "Crate", "SandbagWall", "Fence", "RubblePile", "Tree", "TireStack" };

        static readonly Dictionary<string, string> AliasesDe = new Dictionary<string, string>
        {
            ["Barrel"] = "fass tonne",
            ["Crate"] = "kiste",
            ["SandbagWall"] = "sandsack sandsaecke barrikade",
            ["Fence"] = "zaun absperrung",
            ["RubblePile"] = "truemmer schutt",
            ["Tree"] = "baum",
            ["TireStack"] = "reifen reifenstapel",
        };

        public IEnumerable<AssetJob> EnumerateJobs()
        {
            foreach (var kind in Kinds)
                yield return new AssetJob
                {
                    Id = kind,
                    DisplayName = kind,
                    Tier = 1,
                    Seed = Util.StableHash(kind),
                    OutputPath = $"Assets/Resources/Props/{kind}.png",
                    Aliases = AliasesDe.TryGetValue(kind, out var a) ? a : "",
                    Params = new Dictionary<string, object> { ["Kind"] = kind },
                };
        }

        public void Build(GameObject root, AssetJob job, MaterialLibrary materials, StyleConfig style)
        {
            string kind = job.Get<string>("Kind");
            var wood = materials.Get(MaterialLibrary.Role.Wood);
            var metal = materials.Get(MaterialLibrary.Role.Metal);
            var rust = materials.Get(MaterialLibrary.Role.Rust);
            var rng = new System.Random(job.Seed);

            switch (kind)
            {
                case "Barrel":   // Hoehe/Radius gejittert statt immer identisch, gelegentlich umgekippt liegend
                    float barrelH = VariationKit.Range(job.Seed, "h", 0.28f, 0.4f);
                    float barrelR = VariationKit.Range(job.Seed, "r", 0.12f, 0.16f);
                    var barrelMat = rng.NextDouble() < 0.5 ? rust : metal;
                    var barrel = PartKit.Cylinder(root, new Vector3(0, barrelH * 0.5f, 0), new Vector3(barrelR, barrelH * 0.5f, barrelR), barrelMat, "Barrel");
                    if (VariationKit.Chance(job.Seed, "tipped", 0.25f))
                    {
                        barrel.transform.localRotation = Quaternion.Euler(0, 0, VariationKit.Range(job.Seed, "tipAngle", 75f, 90f));
                        barrel.transform.localPosition = new Vector3(0, barrelR, 0);
                    }
                    break;
                case "Crate":   // Groesse variiert (klein/mittel/gross) statt immer derselben Kiste -- Y-Position
                                // aus der skalierten Hoehe neu berechnet, sonst wuerde eine groessere Kiste
                                // unter den Boden sinken bzw. eine kleinere darueber schweben.
                    float crateScale = VariationKit.Range(job.Seed, "scale", 0.75f, 1.25f);
                    float crateH = 0.24f * crateScale;
                    var crate = PartKit.Box(root, new Vector3(0, crateH * 0.5f, 0), new Vector3(0.22f, 0.24f, 0.22f) * crateScale, wood, "Crate");
                    crate.transform.localRotation = Quaternion.Euler(0, VariationKit.Range(job.Seed, "yaw", -25f, 25f), 0);
                    break;
                case "SandbagWall":   // Ein- oder zweireihig statt immer derselben Hoehe
                    var sandMat = materials.Get(MaterialLibrary.Role.Concrete, StyleConfig.HexColor("6b5a3a"));
                    PartKit.Sandbags(root, 0.9f, 0f, sandMat);
                    if (VariationKit.Chance(job.Seed, "secondRow", 0.4f))
                        PartKit.Sandbags(root, 0.7f, 0.1f, sandMat);
                    break;
                case "Fence":   // Pfostenzahl variiert, gelegentlich eine kaputte Luecke (passt zur Endzeit-Kulisse)
                    int posts = VariationKit.RangeInt(job.Seed, "posts", 3, 5);
                    int gapAt = VariationKit.Chance(job.Seed, "broken", 0.3f) ? VariationKit.RangeInt(job.Seed, "gapPost", 1, posts - 2) : -1;
                    float span = 0.8f;
                    for (int i = 0; i < posts; i++)
                    {
                        if (i == gapAt) continue;
                        float x = -span / 2f + i * (span / (posts - 1));
                        PartKit.Box(root, new Vector3(x, 0.14f, 0), new Vector3(0.05f, 0.28f, 0.05f), wood, "Post");
                    }
                    PartKit.Box(root, new Vector3(0, 0.2f, 0), new Vector3(span + 0.1f, 0.04f, 0.03f), wood, "RailTop");
                    PartKit.Box(root, new Vector3(0, 0.1f, 0), new Vector3(span + 0.1f, 0.04f, 0.03f), wood, "RailBottom");
                    break;
                case "RubblePile":   // Truemmer-Anzahl variiert statt immer 6 Bloecke
                    int debrisCount = VariationKit.RangeInt(job.Seed, "count", 4, 9);
                    for (int i = 0; i < debrisCount; i++)
                    {
                        float s = 0.06f + (float)rng.NextDouble() * 0.08f;
                        var p = new Vector3(((float)rng.NextDouble() - 0.5f) * 0.5f, s * 0.5f, ((float)rng.NextDouble() - 0.5f) * 0.5f);
                        var block = PartKit.Box(root, p, Vector3.one * s, materials.Get(MaterialLibrary.Role.Concrete, StyleConfig.HexColor("6b6862")), "Debris");
                        block.transform.localRotation = Quaternion.Euler((float)rng.NextDouble() * 30, (float)rng.NextDouble() * 360, (float)rng.NextDouble() * 30);
                    }
                    break;
                case "Tree":   // Stamm + gestaffelte Kegel-Blaetterlagen (echter Kegel statt Behelf) -- Lagenzahl
                               // und Hoehe jetzt gejittert statt immer derselben 3-Lagen-Fichte.
                    var trunkMat = materials.Get(MaterialLibrary.Role.Wood, StyleConfig.HexColor("4a3826"));
                    var leafMat = materials.Get(MaterialLibrary.Role.Wood, StyleConfig.HexColor("3d5c2a"));
                    float trunkH = VariationKit.Range(job.Seed, "trunkH", 0.16f, 0.26f);
                    int layers = VariationKit.RangeInt(job.Seed, "layers", 2, 4);
                    var trunk = PartKit.Cylinder(root, new Vector3(0, trunkH * 0.5f, 0), new Vector3(0.06f, trunkH * 0.5f, 0.06f), trunkMat, "Trunk");
                    trunk.transform.localRotation = Quaternion.Euler(0, 0, VariationKit.Range(job.Seed, "lean", -4f, 4f));
                    for (int i = 0; i < layers; i++)
                    {
                        float t = layers <= 1 ? 0f : i / (float)(layers - 1);
                        float layerR = Mathf.Lerp(0.36f, 0.15f, t);
                        float layerH = Mathf.Lerp(0.28f, 0.18f, t);
                        PartKit.Cone(root, new Vector3(0, trunkH + i * (0.5f / layers), 0), new Vector3(layerR, layerH, layerR), leafMat, "FoliageLayer");
                    }
                    break;
                case "TireStack":   // Stapelhoehe variiert (2-4 statt immer 3)
                    var tireMat = materials.Get(MaterialLibrary.Role.Dark);
                    int tireCount = VariationKit.RangeInt(job.Seed, "count", 2, 4);
                    for (int i = 0; i < tireCount; i++)
                        PartKit.Torus(root, new Vector3(0, 0.06f + i * 0.075f, 0), new Vector3(0.3f, 0.14f, 0.3f), tireMat, "Tire");
                    break;
            }
        }
    }
}
