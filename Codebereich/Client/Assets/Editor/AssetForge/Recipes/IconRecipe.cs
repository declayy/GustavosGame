using System.Collections.Generic;
using Gustavos.AssetForge;
using UnityEngine;

namespace GustavosGame.AssetForgeRecipes
{
    /// <summary>
    /// Beweis-Kategorie B: Ressourcen-/Stat-Icons als kleine 3D-Medaillons (Metallrand + farbiges Emblem),
    /// CameraProfile.FlatUI — beweist, dass die Look-Engine auch flaches UI-Chrome bedient, nicht nur 3D-Iso-
    /// Koerper. Output passt zur bestehenden Loader-Konvention von Icons.cs: Resources/Icons/&lt;kind&gt;.png
    /// (kein Tier-Suffix — Icons haben keine Baustufen).
    /// </summary>
    public class IconRecipe : IAssetRecipe
    {
        public string Category => "Icons";
        // TopDown: alle Emblem-Formen liegen (wie die Muenzen-Basis) flach in der XZ-Ebene, Kamera blickt von
        // oben auf die Kreisflaeche. Konsistenter als FlatUI, das eine XY-Frontalbuehne erwartet.
        public CameraProfile Camera => CameraProfile.TopDown();

        static readonly string[] Kinds = { "food", "wood", "steel", "fuel", "gold", "token", "energy", "speedup", "might", "vip", "build" };

        static readonly Dictionary<string, string> AliasesDe = new Dictionary<string, string>
        {
            ["food"] = "nahrung essen",
            ["wood"] = "holz",
            ["steel"] = "stahl",
            ["fuel"] = "treibstoff benzin",
            ["gold"] = "gold",
            ["token"] = "muenze marke",
            ["energy"] = "energie ausdauer",
            ["speedup"] = "beschleuniger tempo",
            ["might"] = "macht staerke",
            ["vip"] = "vip",
            ["build"] = "bau baumeister",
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
                    OutputPath = $"Assets/Resources/Icons/{kind}.png",
                    Aliases = AliasesDe.TryGetValue(kind, out var a) ? a : "",
                    Params = new Dictionary<string, object> { ["Kind"] = kind },
                };
        }

        public void Build(GameObject root, AssetJob job, MaterialLibrary materials, StyleConfig style)
        {
            string kind = job.Get<string>("Kind");

            // Kleine, seed-gewuerfelte Drehung der GESAMTEN Muenze (Rand+Emblem zusammen) -- macht die Icons
            // weniger wie steriler CAD-Output, ohne die einzeln fein abgestimmten Formen (Stern/Chevron/Hammer)
            // relativ zueinander zu verschieben (das waere ein Risiko, siehe fruehere Achsen-Bugs bei genau
            // diesen Formen). Reagiert auf das Feedback "sieht jedes Mal fast gleich aus".
            float spin = VariationKit.Range(job.Seed, "spin", -14f, 14f);
            root.transform.localRotation = Quaternion.Euler(0, spin, 0);

            var rim = materials.Get(MaterialLibrary.Role.Metal, StyleConfig.HexColor("6b7288"));
            var dark = materials.Get(MaterialLibrary.Role.Dark);

            PartKit.Cylinder(root, Vector3.zero, new Vector3(0.5f, 0.05f, 0.5f), rim, "Rim");
            PartKit.Cylinder(root, new Vector3(0, 0.035f, 0), new Vector3(0.42f, 0.02f, 0.42f), dark, "Face");

            Color accent = KindColor(kind);
            var accentMat = materials.Get(MaterialLibrary.Role.Trim, accent);
            var glassMat = materials.Get(MaterialLibrary.Role.Glass, accent);

            switch (kind)
            {
                case "food":
                    PartKit.Sphere(root, new Vector3(0, 0.1f, 0), new Vector3(0.28f, 0.24f, 0.28f), accentMat, "Fruit");
                    PartKit.Box(root, new Vector3(0.06f, 0.24f, 0), new Vector3(0.03f, 0.12f, 0.03f), materials.Get(MaterialLibrary.Role.Wood), "Stem");
                    break;
                case "wood":
                    var log = PartKit.Cylinder(root, new Vector3(0, 0.12f, 0), new Vector3(0.3f, 0.22f, 0.3f), materials.Get(MaterialLibrary.Role.Wood, accent), "Log");
                    log.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    break;
                case "steel":
                    PartKit.Box(root, new Vector3(0, 0.12f, 0), new Vector3(0.42f, 0.18f, 0.24f), materials.Get(MaterialLibrary.Role.Metal, accent), "Ingot");
                    break;
                case "fuel":
                    PartKit.Cylinder(root, new Vector3(0, 0.15f, 0), new Vector3(0.22f, 0.28f, 0.22f), materials.Get(MaterialLibrary.Role.Metal, accent), "Drum");
                    break;
                case "gold":
                    PartKit.Glow(PartKit.Cylinder(root, new Vector3(0, 0.1f, 0), new Vector3(0.3f, 0.14f, 0.3f), accentMat, "Coin"), accent, 0.6f);
                    break;
                case "token":
                    var gem = PartKit.Sphere(root, new Vector3(0, 0.15f, 0), new Vector3(0.24f, 0.3f, 0.24f), glassMat, "Gem");
                    gem.transform.localRotation = Quaternion.Euler(45, 0, 0);
                    PartKit.Glow(gem, accent, 1.6f);
                    break;
                case "energy":
                    // Liegt flach in der XZ-Ebene (langer Balken entlang Z, duenn entlang Y) -- Kamera ist
                    // TopDown, alles muss auf der Muenzen-"Buehne" liegen statt aufrecht in Y zu stehen.
                    PartKit.Glow(PartKit.Box(root, new Vector3(0, 0.1f, 0), new Vector3(0.12f, 0.05f, 0.36f), glassMat, "Bolt"), accent, 2.2f);
                    break;
                case "speedup":
                    var chevA = PartKit.Box(root, new Vector3(0, 0.1f, -0.08f), new Vector3(0.06f, 0.05f, 0.16f), accentMat, "ChevronA");
                    chevA.transform.localRotation = Quaternion.Euler(0, 45, 0);
                    var chevB = PartKit.Box(root, new Vector3(0, 0.1f, 0.08f), new Vector3(0.06f, 0.05f, 0.16f), accentMat, "ChevronB");
                    chevB.transform.localRotation = Quaternion.Euler(0, 45, 0);
                    break;
                case "might":
                case "vip":
                    BuildStar(root, accentMat, accent, kind == "vip");
                    break;
                case "build":
                    // Griff entlang Z, Hammerkopf als Querbalken am oberen (kamerafernen) Ende -> von oben als
                    // T-Form lesbar statt als aufrechter, von oben nur als Punkt sichtbarer Stab.
                    PartKit.Box(root, new Vector3(-0.05f, 0.08f, 0), new Vector3(0.06f, 0.04f, 0.3f), materials.Get(MaterialLibrary.Role.Metal), "HammerHandle");
                    PartKit.Box(root, new Vector3(-0.05f, 0.1f, -0.15f), new Vector3(0.22f, 0.09f, 0.09f), accentMat, "HammerHead");
                    break;
                default:
                    PartKit.Sphere(root, new Vector3(0, 0.14f, 0), Vector3.one * 0.24f, accentMat, "Default");
                    break;
            }
        }

        static void BuildStar(GameObject root, Material mat, Color accent, bool glow)
        {
            // Spitzen liegen im Kreis in der XZ-Ebene (X/Z variieren, Y = konstante Hoehe ueber der Muenze) --
            // TopDown-Kamera blickt auf X/Z; eine Anordnung in X/Y (wie urspruenglich) waere von oben nur ein
            // Klumpen an einem Punkt gewesen (siehe Bug im ersten Test-Bake: "vip"/"might" ohne Sternform).
            for (int i = 0; i < 5; i++)
            {
                float a = i * 72f * Mathf.Deg2Rad;
                var spike = PartKit.Box(root, new Vector3(Mathf.Sin(a) * 0.14f, 0.1f, Mathf.Cos(a) * 0.14f), new Vector3(0.09f, 0.05f, 0.22f), mat, "StarSpike");
                spike.transform.localRotation = Quaternion.Euler(0, -i * 72f, 0);
                if (glow) PartKit.Glow(spike, accent, 1.2f);
            }
        }

        static Color KindColor(string kind) => kind switch
        {
            "food" => StyleConfig.HexColor("8cbb66"),
            "wood" => StyleConfig.HexColor("8c6640"),
            "steel" => StyleConfig.HexColor("9ea8b0"),
            "fuel" => StyleConfig.HexColor("996b33"),
            "gold" => StyleConfig.HexColor("dcb748"),
            "token" => StyleConfig.HexColor("e68c33"),
            "energy" => StyleConfig.HexColor("66bfe6"),
            "speedup" => StyleConfig.HexColor("66b3d9"),
            "might" => StyleConfig.HexColor("e05743"),
            "vip" => StyleConfig.HexColor("f2cc59"),
            "build" => StyleConfig.HexColor("b8935a"),
            _ => Color.gray,
        };
    }
}
