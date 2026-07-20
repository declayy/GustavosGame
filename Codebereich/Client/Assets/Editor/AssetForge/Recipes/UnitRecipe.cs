using System.Collections.Generic;
using Gustavos.AssetForge;
using UnityEngine;

namespace GustavosGame.AssetForgeRecipes
{
    /// <summary>
    /// Beweis-Kategorie C: die 3 Truppenklassen als kleine Billboards — Infantry/Shooter aus dem Organic-Kit
    /// (Chibi-Soldaten-Rig), Vehicle als gepanzertes Fahrzeug-Prop aus PartKit. Beweist organische UND
    /// mechanische Geometrie in derselben Kategorie/Recipe (die direkte Antwort auf die Tripo3D-Kategorienbreite,
    /// siehe Plan). Ersetzt/ergaenzt die rein prozedural gezeichneten Emblem-Avatare in Avatars.cs (Override-
    /// Konvention "unit_&lt;cls&gt;", Zeile ~170). Kein Tier-Suffix: ein Drop-in-Override dort ersetzt die
    /// komplette Grafik inkl. der sonst aufgemalten Tier-Pips — passend zum Briefing "Einheiten = wenige
    /// 2D-Frames reicht".
    /// </summary>
    public class UnitRecipe : IAssetRecipe
    {
        public string Category => "Units";
        public CameraProfile Camera => CameraProfile.ThreeQuarter();

        static readonly Dictionary<string, string> AliasesDe = new Dictionary<string, string>
        {
            ["Infantry"] = "miliz infanterie soldat",
            ["Shooter"] = "schuetze schuetzen scharfschuetze",
            ["Vehicle"] = "fahrzeug panzer",
        };

        public IEnumerable<AssetJob> EnumerateJobs()
        {
            foreach (var cls in new[] { "Infantry", "Shooter", "Vehicle" })
                yield return new AssetJob
                {
                    Id = cls,
                    DisplayName = cls,
                    Tier = 1,
                    Seed = Util.StableHash(cls),
                    OutputPath = $"Assets/Resources/Avatars/unit_{cls}.png",
                    Aliases = AliasesDe.TryGetValue(cls, out var a) ? a : "",
                    Params = new Dictionary<string, object> { ["Class"] = cls },
                };
        }

        public void Build(GameObject root, AssetJob job, MaterialLibrary materials, StyleConfig style)
        {
            string cls = job.Get<string>("Class");
            Color accent = cls switch
            {
                "Infantry" => StyleConfig.HexColor("d1a95c"),   // Bronze (Tank), passend zu Avatars.ClassColor
                "Shooter" => StyleConfig.HexColor("dc5740"),    // Karmesin (DPS)
                "Vehicle" => StyleConfig.HexColor("5c9ecc"),    // Stahlblau (Premium)
                _ => Color.gray,
            };

            if (cls == "Vehicle") { BuildVehicle(root, materials, accent, job.Seed); return; }

            var cloth = materials.Get(MaterialLibrary.Role.Fabric, StyleConfig.HexColor("3c4048"));
            var skin = materials.Get(MaterialLibrary.Role.Skin);
            var accentMat = materials.Get(MaterialLibrary.Role.Trim, accent);
            var metal = materials.Get(MaterialLibrary.Role.Metal);

            // Groesse jetzt PRO KLASSE unterschiedlich statt immer scale=1 -- Infantry (Tank/Front) bulliger,
            // Shooter (Praezision/DPS) etwas kleiner/wendiger. Gleiches Prinzip wie bei PortraitRecipe.
            float scale = cls == "Infantry"
                ? VariationKit.Range(job.Seed, "scale", 1.05f, 1.20f)
                : VariationKit.Range(job.Seed, "scale", 0.90f, 1.05f);
            var rig = OrganicKit.ChibiRig(root, skin, cloth, scale, job.Seed);
            float torsoY = rig.Torso.transform.localPosition.y;

            // WICHTIG: Bei CameraProfile.ThreeQuarter (Euler 18,-30,0) zeigt die kamerazugewandte Seite nach
            // NEGATIVEM Z, nicht positivem (verifiziert per Pixel-Scan an PortraitRecipe: +Z landete komplett
            // unsichtbar auf der Rueckseite). Alle "vorne am Koerper"-Details bekommen daher negatives Z.
            if (cls == "Infantry")
            {
                // Rundschild + Brustplatte (Tank/Front) — bronzefarben, stabile Haltung.
                var shield = PartKit.Cylinder(root, rig.ArmL.transform.localPosition + new Vector3(-0.04f, -0.02f, -0.06f) * scale, new Vector3(0.14f, 0.02f, 0.14f) * scale, accentMat, "Shield");
                shield.transform.localRotation = Quaternion.Euler(90, 0, 0);
                PartKit.Box(root, new Vector3(0, torsoY + 0.05f * scale, -0.1f * scale), new Vector3(0.18f, 0.1f, 0.03f) * scale, accentMat, "ChestPlate");
            }
            else   // Shooter
            {
                // Gewehr diagonal vor dem Koerper + Zielfernrohr-Glint (Praezision/DPS).
                var rifle = PartKit.Box(root, new Vector3(0.02f * scale, torsoY, -0.12f * scale), new Vector3(0.045f, 0.32f, 0.045f) * scale, metal, "Rifle");
                rifle.transform.localRotation = Quaternion.Euler(70, 0, 20);
                PartKit.Glow(PartKit.Sphere(root, new Vector3(0.02f * scale, torsoY + 0.16f * scale, -0.2f * scale), Vector3.one * 0.025f * scale, accentMat, "ScopeGlint"), accent, 2f);
            }

            // Kopf-Kennung (Helm/Muetzen-Andeutung) in Klassenfarbe fuer schnelle Lesbarkeit auf kleinen Icons.
            PartKit.Box(root, rig.Head.transform.localPosition + Vector3.up * 0.06f * scale, new Vector3(0.16f, 0.05f, 0.16f) * scale, accentMat, "Headgear");
        }

        void BuildVehicle(GameObject root, MaterialLibrary materials, Color accent, int seed)
        {
            var body = materials.Get(MaterialLibrary.Role.Metal, accent);
            var dark = materials.Get(MaterialLibrary.Role.Dark);
            var glass = materials.Get(MaterialLibrary.Role.Glass, StyleConfig.HexColor("cfe6ff"));

            // Chassis-Laenge/-Breite gejittert, gelegentlich 6 statt 4 Raeder (schwererer Truck-Look) --
            // vorher war jedes Fahrzeug-Icon identisch.
            float lenScale = VariationKit.Range(seed, "len", 0.9f, 1.15f);
            float widScale = VariationKit.Range(seed, "wid", 0.9f, 1.1f);
            bool sixWheels = VariationKit.Chance(seed, "sixWheels", 0.3f);

            PartKit.Box(root, new Vector3(0, 0.16f, 0), new Vector3(0.5f * lenScale, 0.16f, 0.28f * widScale), body, "Chassis");
            PartKit.Box(root, new Vector3(-0.02f, 0.3f, 0), new Vector3(0.32f * lenScale, 0.14f, 0.24f * widScale), body, "Cabin");
            PartKit.Box(root, new Vector3(-0.02f, 0.34f, 0), new Vector3(0.28f * lenScale, 0.07f, 0.2f * widScale), glass, "Windshield");
            float[] xPositions = sixWheels ? new[] { -0.22f, 0f, 0.22f } : new[] { -0.18f, 0.18f };
            foreach (var xBase in xPositions)
                foreach (var z in new[] { -0.13f * widScale, 0.13f * widScale })
                {
                    var wheel = PartKit.Cylinder(root, new Vector3(xBase * lenScale, 0.08f, z), new Vector3(0.08f, 0.08f, 0.08f), dark, "Wheel");
                    wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
                }
            PartKit.Cylinder(root, new Vector3(0.16f * lenScale, 0.4f, 0), new Vector3(0.02f, 0.08f, 0.02f), materials.Get(MaterialLibrary.Role.Metal), "Antenna");
        }
    }
}
