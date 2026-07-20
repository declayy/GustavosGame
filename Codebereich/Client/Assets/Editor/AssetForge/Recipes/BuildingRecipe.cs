using System.Collections.Generic;
using Gustavos.AssetForge;
using UnityEngine;

namespace GustavosGame.AssetForgeRecipes
{
    /// <summary>
    /// Beweis-Kategorie A: 14 Gebaeudetypen (inkl. neu ergaenztem EmergencyTent) x 10 Tiers. Portiert die
    /// Bauweise aus Base3D.BuildProcedural/BuildTypeStructure/BuildingStyle (Sockel/Koerper-mit-wachsenden-
    /// Stockwerken/Eck-Pilaster/Fensterband/Eingang/typspezifischer-Dachaufbau), aber self-contained ueber
    /// PartKit/MaterialLibrary statt roher Base3D-Aufrufe. Output passt exakt in die bestehende Loader-Konvention
    /// von Sprites.cs: Assets/Resources/Buildings2D/&lt;Type&gt;_t&lt;tier&gt;.png.
    ///
    /// FrameWidth ist pro Typ ueber alle Tiers KONSTANT (= Fussabdruck-Breite*0.9, wie Base3D.BuildSpriteVisual
    /// es beim Skalieren erwartet: scale = lot.W/2 * GrowScale(level), unabhaengig vom Bildinhalt) — siehe
    /// Kommentar in TransparentRenderer. Nur die Bild-HOEHE waechst mit dem Tier, nicht die Skalierungs-Basis.
    /// </summary>
    public class BuildingRecipe : IAssetRecipe
    {
        public string Category => "Buildings";
        public CameraProfile Camera => CameraProfile.Isometric();

        struct Def { public string Hex, TrimHex; public float HeightMul; public float Footprint; public MaterialLibrary.Role Role; }

        static readonly Dictionary<string, Def> Types = new Dictionary<string, Def>
        {
            ["Headquarters"] = new Def { Hex = "6b7288", TrimHex = "e8a24a", HeightMul = 1.35f, Footprint = 4f, Role = MaterialLibrary.Role.Concrete },
            ["ResearchLab"] = new Def { Hex = "46688e", TrimHex = "5ac8eb", HeightMul = 1.10f, Footprint = 3f, Role = MaterialLibrary.Role.Concrete },
            ["Hospital"] = new Def { Hex = "9ca0a6", TrimHex = "d24640", HeightMul = 1.00f, Footprint = 3f, Role = MaterialLibrary.Role.Concrete },
            ["Barracks"] = new Def { Hex = "6c6448", TrimHex = "b49646", HeightMul = 0.95f, Footprint = 3f, Role = MaterialLibrary.Role.Concrete },
            ["ShootingRange"] = new Def { Hex = "64604a", TrimHex = "dc5046", HeightMul = 0.90f, Footprint = 3f, Role = MaterialLibrary.Role.Concrete },
            ["VehicleDepot"] = new Def { Hex = "505a6a", TrimHex = "78aad2", HeightMul = 0.80f, Footprint = 3f, Role = MaterialLibrary.Role.Metal },
            ["Warehouse"] = new Def { Hex = "7e623c", TrimHex = "c89650", HeightMul = 0.75f, Footprint = 3f, Role = MaterialLibrary.Role.Wood },
            ["Farm"] = new Def { Hex = "5e7842", TrimHex = "96be5a", HeightMul = 0.85f, Footprint = 2f, Role = MaterialLibrary.Role.Wood },
            ["Sawmill"] = new Def { Hex = "74563a", TrimHex = "b48250", HeightMul = 0.90f, Footprint = 2f, Role = MaterialLibrary.Role.Wood },
            ["SteelMill"] = new Def { Hex = "626874", TrimHex = "ff9646", HeightMul = 1.05f, Footprint = 2f, Role = MaterialLibrary.Role.Metal },
            ["Refinery"] = new Def { Hex = "74604a", TrimHex = "dca050", HeightMul = 0.95f, Footprint = 2f, Role = MaterialLibrary.Role.Metal },
            ["Embassy"] = new Def { Hex = "746484", TrimHex = "be96e6", HeightMul = 1.10f, Footprint = 3f, Role = MaterialLibrary.Role.Concrete },
            ["House"] = new Def { Hex = "8a7458", TrimHex = "d8b070", HeightMul = 0.70f, Footprint = 3f, Role = MaterialLibrary.Role.Wood },
            // Neu (fehlte in Base3D.BuildTypeStructure -> fiel bisher auf den generischen default-Fall zurueck).
            ["EmergencyTent"] = new Def { Hex = "8a7a5a", TrimHex = "d2453f", HeightMul = 0.55f, Footprint = 3f, Role = MaterialLibrary.Role.Fabric },
        };

        // Deutsche Suchbegriffe fuer PromptQuery — Id/DisplayName sind Code-Bezeichner (Englisch), aber Nutzer
        // tippen ("rostiges Stahlwerk Stufe 3") meist Deutsch. Ohne das matcht der Prompt nur noch zufaellig
        // ueber die Tier-Zahl (siehe Bug im ersten Prompt-Test dieser Session: "Stahlwerk" traf "Headquarters").
        static readonly Dictionary<string, string> AliasesDe = new Dictionary<string, string>
        {
            ["Headquarters"] = "hauptquartier kommandozentrale zentrale",
            ["ResearchLab"] = "labor forschungslabor forschung",
            ["Hospital"] = "krankenhaus lazarett klinik",
            ["Barracks"] = "kaserne miliz",
            ["ShootingRange"] = "schiessstand schuetzenstand schiessplatz",
            ["VehicleDepot"] = "fahrzeughalle garage werkstatt",
            ["Warehouse"] = "lagerhaus lager",
            ["Farm"] = "farm bauernhof",
            ["Sawmill"] = "saegewerk holzfaellerei",
            ["SteelMill"] = "stahlwerk huette",
            ["Refinery"] = "raffinerie",
            ["Embassy"] = "botschaft",
            ["House"] = "haus wohnhaus",
            ["EmergencyTent"] = "zelt notfallzelt lazarettzelt feldlazarett",
        };

        public IEnumerable<AssetJob> EnumerateJobs()
        {
            foreach (var kv in Types)
                for (int tier = 1; tier <= 10; tier++)
                {
                    float frameWidth = kv.Value.Footprint * 0.9f;
                    yield return new AssetJob
                    {
                        Id = $"{kv.Key}_t{tier}",
                        DisplayName = $"{kv.Key} Tier {tier}",
                        Tier = tier,
                        Seed = Util.StableHash(kv.Key) + tier,
                        OutputPath = $"Assets/Resources/Buildings2D/{kv.Key}_t{tier}.png",
                        Aliases = AliasesDe.TryGetValue(kv.Key, out var a) ? a : "",
                        Params = new Dictionary<string, object> { ["FrameWidth"] = frameWidth, ["Type"] = kv.Key },
                    };
                }
        }

        public void Build(GameObject root, AssetJob job, MaterialLibrary materials, StyleConfig style)
        {
            string type = job.Get<string>("Type");
            var def = Types[type];
            int tier = job.Tier;

            Color baseColor = StyleConfig.HexColor(def.Hex);
            Color trimColor = StyleConfig.HexColor(def.TrimHex);

            int floors = Mathf.Clamp(2 + tier, 2, 11);
            // Etagenhoehe leicht je (Typ,Tier) gejittert statt fix 0.34 -- ein winziger, aber echter struktureller
            // Unterschied zwischen sonst identisch aufgebauten Tiers (Antwort auf "jedes Mal fast dasselbe").
            float floorH = VariationKit.Range(job.Seed, "floorH", 0.30f, 0.37f);
            float h = floors * floorH * def.HeightMul;
            // Koerper-Breite/-Tiefe jittern statt immer exakt 90% der Kachel zu fuellen -- FrameWidth (siehe
            // EnumerateJobs) bleibt bewusst UNVERAENDERT bei Footprint*0.9 als Skalierungs-Referenz, nur wie viel
            // DAVON der Baukoerper tatsaechlich ausfuellt variiert (0.86..0.94), bleibt also innerhalb des Rahmens.
            float bodyScale = VariationKit.Range(job.Seed, "bodyScale", 0.86f, 0.94f);
            float w = def.Footprint * bodyScale, d = def.Footprint * bodyScale;

            var bodyMat = materials.Get(def.Role, baseColor);
            var trimMat = materials.Get(MaterialLibrary.Role.Trim, trimColor);
            var darkMat = materials.Get(MaterialLibrary.Role.Dark);

            PartKit.ContactBase(root, w, d, darkMat);
            PartKit.Box(root, new Vector3(0, h / 2f + 0.2f, 0), new Vector3(w, h, d), bodyMat, "Body");
            PartKit.Pilasters(root, w, d, h, h / 2f + 0.2f, trimMat);
            PartKit.Entrance(root, w, d, darkMat, trimMat);

            // Fenstermuster ist jetzt eine STRUKTURELLE Wahl aus 3 echten Alternativen statt immer derselben
            // Bandform -- Band bleibt haeufigster Fall (liest sich am besten bei kleinen Tiers), Segmented/
            // Portholes sind die Abwechslung, die vorher komplett fehlte.
            string windowStyle = VariationKit.PickWeighted(job.Seed, "windowStyle",
                ("Band", 0.55f), ("Segmented", 0.30f), ("Portholes", 0.15f));

            Color warm = StyleConfig.HexColor("ffcf82");
            for (int f = 0; f < floors; f++)
            {
                float wy = 0.2f + 0.18f + f * floorH;
                if (wy > h + 0.1f) break;
                float inten = ((f + tier) % 5 == 0) ? 0.6f : 2.2f;   // ein paar dunkle Etagen, wie im Original
                switch (windowStyle)
                {
                    case "Segmented": PartKit.WindowSegments(root, w, d, wy, warm, inten); break;
                    case "Portholes": PartKit.WindowPortholes(root, w, d, wy, warm, inten); break;
                    default: PartKit.WindowBand(root, w, d, wy, warm, inten); break;
                }
            }

            float top = h + 0.2f;
            BuildRoofAndFeature(root, type, w, d, top, materials, def, trimColor, tier, job.Seed);

            float weather = Mathf.Lerp(0.9f, 0.1f, (tier - 1) / 9f);   // T1 rau -> T10 gepflegt
            WeatheringKit.Apply(root, w, h, d, weather, job.Seed, darkMat);

            // Tier-6+-Deko war vorher IMMER Sandsaecke -- jetzt ein Pool aus 4 Alternativen, per Seed gewaehlt.
            if (tier >= 6)
            {
                string decor = VariationKit.Pick(job.Seed, "decor6", "Sandbags", "Barrels", "Crates", "Spotlight");
                switch (decor)
                {
                    case "Barrels":
                        var rustMat = materials.Get(MaterialLibrary.Role.Rust);
                        foreach (int i in new[] { -1, 1 }) PartKit.Barrel(root, new Vector3(i * w * 0.35f, 0f, d / 2f + 0.15f), rustMat);
                        break;
                    case "Crates":
                        var woodMat = materials.Get(MaterialLibrary.Role.Wood);
                        foreach (int i in new[] { -1, 1 }) PartKit.Crate(root, new Vector3(i * w * 0.32f, 0f, d / 2f + 0.15f), woodMat);
                        break;
                    case "Spotlight":
                        var poleMat = materials.Get(MaterialLibrary.Role.Metal);
                        PartKit.Cylinder(root, new Vector3(w / 2f + 0.1f, 0.35f, d / 2f), new Vector3(0.02f, 0.35f, 0.02f), poleMat, "SpotlightPole");
                        var bulb = PartKit.Sphere(root, new Vector3(w / 2f + 0.1f, 0.72f, d / 2f), Vector3.one * 0.08f, materials.Get(MaterialLibrary.Role.Glass, StyleConfig.HexColor("fff2c0")), "SpotlightBulb");
                        PartKit.Glow(bulb, StyleConfig.HexColor("fff2c0"), 2.2f);
                        break;
                    default:
                        PartKit.Sandbags(root, w * 0.9f, 0.1f, materials.Get(MaterialLibrary.Role.Concrete, StyleConfig.HexColor("5a5040")));
                        break;
                }
            }
        }

        void BuildRoofAndFeature(GameObject root, string type, float w, float d, float top, MaterialLibrary materials, Def def, Color trim, int tier, int seed)
        {
            var metal = materials.Get(MaterialLibrary.Role.Metal);
            var trimMat = materials.Get(MaterialLibrary.Role.Trim, trim);
            var glassMat = materials.Get(MaterialLibrary.Role.Glass, trim);
            Color roofColor = StyleConfig.HexColor(def.Hex) * 0.6f;
            var roofMat = materials.Get(def.Role, roofColor);

            switch (type)
            {
                case "Headquarters":
                    PartKit.RoofFlat(root, top, w, d, roofMat, 0.1f);
                    PartKit.Box(root, new Vector3(0, top + 0.35f, 0), new Vector3(w * 0.5f, 0.7f, d * 0.5f), roofMat, "CommandDeck");
                    PartKit.Flag(root, new Vector3(w * 0.18f, top + 0.75f, 0), 1.0f, 0.35f, metal, trimMat);
                    PartKit.Glow(PartKit.Sphere(root, new Vector3(0, top + 1.1f, 0), Vector3.one * 0.18f, trimMat, "Beacon"), trim, 4f);
                    break;

                case "ResearchLab":
                    PartKit.RoofFlat(root, top, w, d, roofMat);
                    PartKit.RoofDome(root, top, w * 0.55f, d * 0.55f, glassMat);
                    PartKit.Antenna(root, new Vector3(-w * 0.28f, top + 0.25f, -d * 0.2f), 0.4f, metal);
                    PartKit.Glow(PartKit.Sphere(root, new Vector3(-w * 0.28f, top + 0.65f, -d * 0.2f), Vector3.one * 0.12f, glassMat, "Sensor"), StyleConfig.HexColor("7ad0ff"), 3.5f);
                    break;

                case "Hospital":
                    PartKit.RoofFlat(root, top, w, d, roofMat);
                    PartKit.Glow(PartKit.Cylinder(root, new Vector3(0, top + 0.05f, 0), new Vector3(w * 0.6f, 0.02f, d * 0.6f), materials.Get(MaterialLibrary.Role.Concrete, Color.white), "CrossPad"), Color.white, 0.4f);
                    PartKit.Box(root, new Vector3(0, top + 0.14f, 0), new Vector3(0.7f, 0.14f, 0.24f), materials.Get(MaterialLibrary.Role.Fabric, StyleConfig.HexColor("d24640")), "CrossH");
                    PartKit.Box(root, new Vector3(0, top + 0.14f, 0), new Vector3(0.24f, 0.14f, 0.7f), materials.Get(MaterialLibrary.Role.Fabric, StyleConfig.HexColor("d24640")), "CrossV");
                    break;

                case "Barracks":
                    for (float x = -w / 2f + 0.15f; x <= w / 2f - 0.15f; x += 0.4f)
                    {
                        PartKit.Box(root, new Vector3(x, top + 0.12f, d / 2f - 0.05f), new Vector3(0.2f, 0.24f, 0.12f), roofMat, "Crenel");
                        PartKit.Box(root, new Vector3(x, top + 0.12f, -d / 2f + 0.05f), new Vector3(0.2f, 0.24f, 0.12f), roofMat, "Crenel");
                    }
                    PartKit.Box(root, new Vector3(w * 0.3f, top + 0.5f, d * 0.3f), new Vector3(0.5f, 1f, 0.5f), roofMat, "WatchTower");
                    PartKit.Flag(root, new Vector3(w * 0.3f + 0.28f, top + 0.95f, d * 0.3f), 0.5f, 0.3f, metal, trimMat);
                    break;

                case "ShootingRange":
                    var target = PartKit.Cylinder(root, new Vector3(0, top + 0.5f, 0.03f), new Vector3(0.9f, 0.05f, 0.9f), materials.Get(MaterialLibrary.Role.Concrete, StyleConfig.HexColor("d8d8dc")), "Target");
                    target.transform.localRotation = Quaternion.Euler(90, 0, 0);
                    var bull = PartKit.Cylinder(root, new Vector3(0, top + 0.5f, 0.06f), new Vector3(0.3f, 0.06f, 0.3f), trimMat, "Bullseye");
                    bull.transform.localRotation = Quaternion.Euler(90, 0, 0);
                    PartKit.Glow(bull, trim, 2f);
                    break;

                case "VehicleDepot":
                    for (int g = -1; g <= 1; g++)
                        PartKit.Box(root, new Vector3(g * w * 0.28f, 0.5f, d / 2f + 0.03f), new Vector3(w * 0.22f, 0.85f, 0.05f), materials.Get(MaterialLibrary.Role.Dark), "GarageDoor");
                    PartKit.RoofFlat(root, top, w, d, roofMat);
                    PartKit.Cylinder(root, new Vector3(0, top + 0.18f, 0), new Vector3(0.5f, 0.04f, 0.5f), metal, "RoofVent");
                    break;

                case "Warehouse":
                    PartKit.RoofFlat(root, top, w, d, roofMat);
                    Color[] cc = { StyleConfig.HexColor("b4783c"), StyleConfig.HexColor("6f9a56"), StyleConfig.HexColor("5a7aa0"), StyleConfig.HexColor("a85040") };
                    for (int i = 0; i < 4; i++)
                        PartKit.Box(root, new Vector3((i % 2 == 0 ? -1 : 1) * w * 0.22f, top + 0.18f + (i / 2) * 0.34f, (i < 2 ? -1 : 1) * d * 0.18f), new Vector3(w * 0.34f, 0.3f, d * 0.28f), materials.Get(MaterialLibrary.Role.Metal, cc[i]), "Container");
                    break;

                case "Farm":
                    // Silo sitzt AUF dem Dach (top+... wie alle anderen Dachaufbauten), nicht mehr vom Boden bis
                    // in den Himmel durchgezogen -- letzteres liess ihn im Bake wie einen von der Rest-Geometrie
                    // abgetrennten, schwebenden Zylinder wirken (Positions-/Skalierungsformel identisch, sodass
                    // Boden-Y=0 und Silo-Hoehe an derselben Zahl haengen -> optisch nie erkennbar "gegruendet").
                    PartKit.RoofLean(root, top, w, d, roofMat);
                    float siloH = 0.55f;
                    var siloMat = materials.Get(MaterialLibrary.Role.Wood, StyleConfig.HexColor("b0987a"));
                    PartKit.Cylinder(root, new Vector3(-w * 0.32f, top + 0.22f + siloH * 0.5f, -d * 0.28f), new Vector3(0.32f, siloH * 0.5f, 0.32f), siloMat, "Silo");
                    PartKit.Sphere(root, new Vector3(-w * 0.32f, top + 0.22f + siloH, -d * 0.28f), new Vector3(0.34f, 0.2f, 0.34f), siloMat, "SiloCap");
                    var hub = PartKit.Cylinder(root, new Vector3(w * 0.3f, top + 0.4f, d * 0.3f), new Vector3(0.06f, 0.06f, 0.06f), metal, "WindmillHub");
                    for (int b = 0; b < 3; b++)
                    {
                        var bl = PartKit.Box(root, new Vector3(w * 0.3f, top + 0.4f, d * 0.3f), new Vector3(0.05f, 0.5f, 0.05f), materials.Get(MaterialLibrary.Role.Metal, StyleConfig.HexColor("d8d8dc")), "Blade");
                        bl.transform.RotateAround(hub.transform.position, Vector3.forward, b * 120f + seed % 60);
                    }
                    break;

                case "Sawmill":
                    PartKit.RoofLean(root, top, w, d, roofMat);
                    var blade = PartKit.Cylinder(root, new Vector3(0, top + 0.5f, 0), new Vector3(0.85f, 0.04f, 0.85f), materials.Get(MaterialLibrary.Role.Metal, StyleConfig.HexColor("c8ccd0")), "SawBlade");
                    blade.transform.localRotation = Quaternion.Euler(90, 0, 0);
                    PartKit.Glow(blade, StyleConfig.HexColor("c8ccd0"), 0.3f);
                    for (int l = 0; l < 3; l++)
                    {
                        var log = PartKit.Cylinder(root, new Vector3(-w * 0.3f, 0.35f + l * 0.16f, d * 0.3f), new Vector3(0.14f, 0.4f, 0.14f), materials.Get(MaterialLibrary.Role.Wood, StyleConfig.HexColor("6a4a30")), "Log");
                        log.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    }
                    break;

                case "SteelMill":
                    PartKit.RoofFlat(root, top, w, d, roofMat);
                    foreach (var off in new[] { -0.28f, 0.12f })
                    {
                        PartKit.Cylinder(root, new Vector3(w * off, top + 0.6f, d * 0.2f), new Vector3(0.28f, 0.6f, 0.28f), metal, "Smokestack");
                        PartKit.Glow(PartKit.Cylinder(root, new Vector3(w * off, top + 1.18f, d * 0.2f), new Vector3(0.24f, 0.05f, 0.24f), materials.Get(MaterialLibrary.Role.Metal, StyleConfig.HexColor("ff8a3c")), "StackGlow"), StyleConfig.HexColor("ff8a3c"), 3.5f);
                    }
                    break;

                case "Refinery":
                    PartKit.RoofFlat(root, top, w, d, roofMat);
                    PartKit.Cylinder(root, new Vector3(-w * 0.28f, top + 0.35f, 0), new Vector3(0.6f, 0.35f, 0.6f), materials.Get(MaterialLibrary.Role.Metal, StyleConfig.HexColor("9a8a6a")), "Tank1");
                    PartKit.Cylinder(root, new Vector3(w * 0.28f, top + 0.28f, d * 0.2f), new Vector3(0.5f, 0.28f, 0.5f), materials.Get(MaterialLibrary.Role.Metal, StyleConfig.HexColor("8a7a5a")), "Tank2");
                    PartKit.Box(root, new Vector3(0, top + 0.3f, -d * 0.2f), new Vector3(w * 0.5f, 0.06f, 0.06f), metal, "Pipe");
                    break;

                case "Embassy":
                    // Kuppel oder Turmspitze -- erste Nutzung des neuen echten Kegel-Primitivs (vorher gab
                    // es nur den gestuften Zylinder-Behelf, siehe PartKit.RoofSpire-Kommentar) UND gleichzeitig
                    // eine echte zweite Silhouette fuer Embassy statt immer derselben Kuppel.
                    var domeOrSpireMat = materials.Get(MaterialLibrary.Role.Trim, Color.Lerp(roofColor, trim, 0.4f));
                    if (VariationKit.Chance(seed, "embassyRoof", 0.5f))
                        PartKit.RoofDome(root, top, w, d, domeOrSpireMat);
                    else
                        PartKit.RoofSpire(root, top, Mathf.Min(w, d) * 0.7f, domeOrSpireMat);
                    foreach (var sx in new[] { -w * 0.35f, w * 0.35f })
                        PartKit.Flag(root, new Vector3(sx, top + 0.05f, 0), 0.4f, 0.3f, metal, trimMat);
                    break;

                case "House":
                    PartKit.RoofGabled(root, top, w, d, roofMat, seed);
                    PartKit.Box(root, new Vector3(w * 0.3f, top + 0.5f, d * 0.3f), new Vector3(0.18f, 0.4f, 0.18f), materials.Get(MaterialLibrary.Role.Dark), "Chimney");
                    PartKit.Glow(PartKit.Box(root, new Vector3(0, 0.6f, d / 2f + 0.03f), new Vector3(0.3f, 0.4f, 0.05f), materials.Get(MaterialLibrary.Role.Glass, StyleConfig.HexColor("ffcf82")), "WindowGlow"), StyleConfig.HexColor("ffcf82"), 2.5f);
                    break;

                case "EmergencyTent":   // neu: Zeltplane + Rot-Kreuz-Fahne statt generischem default-Fall
                    PartKit.RoofGabled(root, top, w * 1.05f, d * 1.05f, materials.Get(MaterialLibrary.Role.Fabric, roofColor), seed);
                    PartKit.Box(root, new Vector3(0, top - 0.05f, d / 2f + 0.04f), new Vector3(0.5f, 0.35f, 0.02f), materials.Get(MaterialLibrary.Role.Fabric, Color.white), "CrossPlate");
                    PartKit.Box(root, new Vector3(0, top - 0.05f, d / 2f + 0.05f), new Vector3(0.32f, 0.09f, 0.02f), materials.Get(MaterialLibrary.Role.Fabric, trim), "CrossH2");
                    PartKit.Box(root, new Vector3(0, top - 0.05f, d / 2f + 0.05f), new Vector3(0.09f, 0.32f, 0.02f), materials.Get(MaterialLibrary.Role.Fabric, trim), "CrossV2");
                    PartKit.Antenna(root, new Vector3(w * 0.32f, top - 0.2f, -d * 0.2f), 0.5f, metal);
                    break;
            }
        }
    }
}
