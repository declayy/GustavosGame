using System.Collections.Generic;
using Gustavos.AssetForge;
using UnityEngine;

namespace GustavosGame.AssetForgeRecipes
{
    /// <summary>
    /// Vierte Beweis-Kategorie: Helden-Portraits (Buste: Kopf+Schultern, keine Beine) aus dem Organic-Kit.
    /// Ersetzt die rein prozedural gezeichneten 2D-Emblem-Portraits in Avatars.cs (Avatars.Hero, Override-
    /// Konvention "hero_&lt;id&gt;", Zeile ~210). Vier Helden aus GustavosGame.Shared/Catalogs.cs (Provisioner/
    /// Warlord/Medic/Scout) — jeweils eigenes Accessoire statt generischem Kit-Look, damit sie im Helden-Panel
    /// auf einen Blick unterscheidbar bleiben.
    /// </summary>
    public class PortraitRecipe : IAssetRecipe
    {
        public string Category => "Portraits";
        public CameraProfile Camera => CameraProfile.ThreeQuarter();

        static readonly Dictionary<string, string> AliasesDe = new Dictionary<string, string>
        {
            ["Provisioner"] = "versorger vera",
            ["Warlord"] = "kriegsherr kane krieger",
            ["Medic"] = "sani sam arzt medizin",
            ["Scout"] = "spaeher skarr aufklaerer",
        };

        public IEnumerable<AssetJob> EnumerateJobs()
        {
            foreach (var id in new[] { "Provisioner", "Warlord", "Medic", "Scout" })
                yield return new AssetJob
                {
                    Id = id,
                    DisplayName = id,
                    Tier = 1,
                    Seed = Util.StableHash(id),
                    OutputPath = $"Assets/Resources/Avatars/hero_{id}.png",
                    Aliases = AliasesDe.TryGetValue(id, out var a) ? a : "",
                    Params = new Dictionary<string, object> { ["Id"] = id },
                };
        }

        public void Build(GameObject root, AssetJob job, MaterialLibrary materials, StyleConfig style)
        {
            string id = job.Get<string>("Id");
            Color accent = id switch
            {
                "Provisioner" => StyleConfig.HexColor("7dbd5a"),   // gruen: Versorgung/Ressourcen
                "Warlord" => StyleConfig.HexColor("c23a34"),       // kriegerisches Rot
                "Medic" => StyleConfig.HexColor("d8d8dc"),         // klinisches Weiss-Grau
                "Scout" => StyleConfig.HexColor("5c9ecc"),         // kuehles Blau
                _ => Color.gray,
            };

            var cloth = materials.Get(MaterialLibrary.Role.Fabric, StyleConfig.HexColor("3c4048"));
            var skin = materials.Get(MaterialLibrary.Role.Skin);
            var accentMat = materials.Get(MaterialLibrary.Role.Trim, accent);
            var metal = materials.Get(MaterialLibrary.Role.Metal);

            // Koerperbau ist jetzt PRO HELD unterschiedlich statt einer festen Silhouette fuer alle 4 (Antwort
            // auf Nutzer-Feedback: die Busten waren bisher nur eine Schaufensterpuppe mit wechselndem Hut).
            // Bandbreite je Rolle thematisch eingegrenzt (Kriegsherr bulliger, Spaeher schlanker/kleiner), der
            // genaue Wert kommt trotzdem deterministisch aus VariationKit -- dieselbe Held-ID sieht immer gleich
            // aus, aber die 4 Helden sehen jetzt strukturell verschieden aus, nicht nur andersfarbig behuetet.
            (float sMin, float sMax, float tMin, float tMax, float hMin, float hMax, float shMin, float shMax) range = id switch
            {
                "Warlord" => (1.15f, 1.30f, 1.35f, 1.55f, 0.15f, 0.17f, 0.11f, 0.13f),
                "Provisioner" => (1.05f, 1.15f, 1.15f, 1.30f, 0.17f, 0.19f, 0.07f, 0.09f),
                "Medic" => (0.98f, 1.08f, 1.05f, 1.20f, 0.18f, 0.20f, 0.06f, 0.08f),
                "Scout" => (0.90f, 1.00f, 1.00f, 1.15f, 0.16f, 0.18f, 0.06f, 0.07f),
                _ => (1.0f, 1.1f, 1.1f, 1.3f, 0.16f, 0.18f, 0.08f, 0.10f),
            };
            float scale = VariationKit.Range(job.Seed, "scale", range.sMin, range.sMax);
            float taper = VariationKit.Range(job.Seed, "taper", range.tMin, range.tMax);
            float headRadius = VariationKit.Range(job.Seed, "headR", range.hMin, range.hMax);
            float shoulderRadius = VariationKit.Range(job.Seed, "shoulderR", range.shMin, range.shMax);

            // Buste: nur Torso+Kopf+Schultern (Arme nur angedeutet, keine Beine -- Portrait-Ausschnitt statt
            // Ganzkoerper wie bei UnitRecipe).
            var torso = OrganicKit.Capsule(root, new Vector3(0, 0.16f * scale, 0), new Vector3(0.26f * scale, 0.2f * scale, 0.18f * scale), cloth, "Torso");
            OrganicKit.Taper(torso, taper);

            var shoulderL = OrganicKit.Capsule(root, new Vector3(-0.22f * scale, 0.22f * scale, 0), new Vector3(shoulderRadius * scale, 0.12f * scale, shoulderRadius * scale), cloth, "ShoulderL");
            var shoulderR = OrganicKit.Capsule(root, new Vector3(0.22f * scale, 0.22f * scale, 0), new Vector3(shoulderRadius * scale, 0.12f * scale, shoulderRadius * scale), cloth, "ShoulderR");
            OrganicKit.Bend(shoulderL, 25f);
            OrganicKit.Bend(shoulderR, -25f);

            float headY = 0.16f * scale + 0.2f * scale + headRadius * scale * 0.85f;
            var head = PartKit.Sphere(root, new Vector3(0, headY, 0), Vector3.one * headRadius * scale * 2f, skin, "Head");
            OrganicKit.Smooth(head, 0.15f);

            switch (id)
            {
                case "Provisioner":   // Werkzeug-Satchel ueber der Schulter (Z negativ, siehe Kamera-Hinweis oben)
                    PartKit.Box(root, new Vector3(0.16f * scale, 0.2f * scale, -0.12f * scale), new Vector3(0.14f, 0.16f, 0.06f) * scale, accentMat, "Satchel");
                    PartKit.Box(root, new Vector3(0.16f * scale, headY + 0.14f * scale, -0.12f * scale), new Vector3(0.02f, 0.08f, 0.02f) * scale, materials.Get(MaterialLibrary.Role.Wood), "ToolHandle");
                    break;
                case "Warlord":   // Kantiger Helm + Schulterpanzer
                    PartKit.Box(root, new Vector3(0, headY + 0.12f * scale, 0), new Vector3(0.22f, 0.1f, 0.2f) * scale, metal, "Helmet");
                    PartKit.Box(root, new Vector3(-0.2f * scale, 0.24f * scale, 0), new Vector3(0.14f, 0.08f, 0.14f) * scale, accentMat, "PauldronL");
                    PartKit.Box(root, new Vector3(0.2f * scale, 0.24f * scale, 0), new Vector3(0.14f, 0.08f, 0.14f) * scale, accentMat, "PauldronR");
                    break;
                case "Medic":   // Rundes Rot-Abzeichen (rotationsunabhaengig, bleibt bei jedem Kamerawinkel
                                // lesbar). WICHTIG: Bei CameraProfile.ThreeQuarter (Euler 18,-30,0) zeigt die
                                // Kamera-zugewandte Seite nach NEGATIVEM Z, nicht positivem — der urspruengliche
                                // Versuch bei +Z lag auf der kameraabgewandten Rueckseite des Torsos und war
                                // dadurch komplett unsichtbar (per Pixel-Scan verifiziert: kein einziges rotes Pixel).
                    var badge = PartKit.Sphere(root, new Vector3(0, 0.22f * scale, -0.19f * scale), Vector3.one * 0.09f * scale, materials.Get(MaterialLibrary.Role.Fabric, StyleConfig.HexColor("d24640")), "MedicBadge");
                    PartKit.Glow(badge, StyleConfig.HexColor("d24640"), 1.4f);
                    break;
                case "Scout":   // Stirnband (Z=0, daher schon vorher sichtbar) + Schutzbrille -- Z-Vorzeichen
                                // aus demselben Grund wie beim Medic-Abzeichen auf negativ korrigiert.
                    PartKit.Box(root, new Vector3(0, headY + 0.16f * scale, 0), new Vector3(0.24f, 0.07f, 0.24f) * scale, accentMat, "Headband");
                    var goggles = PartKit.Box(root, new Vector3(0, headY, -0.21f * scale), new Vector3(0.2f, 0.06f, 0.05f) * scale, metal, "Goggles");
                    PartKit.Glow(goggles, StyleConfig.HexColor("cfe6ff"), 1.4f);
                    break;
            }
        }
    }
}
