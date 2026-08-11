using System.Collections.Generic;
using Gustavos.AssetForge;
using UnityEngine;

namespace GustavosGame.AssetForgeRecipes
{
    /// <summary>
    /// Siebte Kategorie: Boden-/Terrain-Kacheln (Gras/Erde/Schutt/Sand). TopDown wie Icons, aber mit einer
    /// eigenen, GARANTIERT nahtlos kachelbaren Textur — eine Summe ganzzahliger Sinus-Frequenzen statt Perlin-
    /// Rauschen, weil jede Komponente exakt eine volle Periode pro UV-Einheit macht und die Summe dadurch an
    /// den Kachelraendern immer nahtlos anschliesst (Perlin-Rauschen garantiert das nicht). FrameWidth/Height
    /// UND Padding=0 gesperrt (siehe TransparentRenderer) — randlos-buendig, sonst klaffen im Spiel Luecken
    /// zwischen benachbarten Kacheln.
    /// </summary>
    public class TerrainRecipe : IAssetRecipe
    {
        public string Category => "Terrain";
        public CameraProfile Camera => CameraProfile.TopDown();

        static readonly string[] Kinds = { "Grass", "Dirt", "Rubble", "Sand" };

        static readonly Dictionary<string, string> AliasesDe = new Dictionary<string, string>
        {
            ["Grass"] = "gras wiese rasen",
            ["Dirt"] = "erde boden dreck",
            ["Rubble"] = "schutt truemmerboden",
            ["Sand"] = "sand wueste",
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
                    OutputPath = $"Assets/Resources/Terrain/{kind}.png",
                    Aliases = AliasesDe.TryGetValue(kind, out var a) ? a : "",
                    Params = new Dictionary<string, object> { ["Kind"] = kind, ["FrameWidth"] = 1f, ["FrameHeight"] = 1f, ["Padding"] = 0f },
                };
        }

        public void Build(GameObject root, AssetJob job, MaterialLibrary materials, StyleConfig style)
        {
            string kind = job.Get<string>("Kind");
            Color baseColor = kind switch
            {
                "Grass" => StyleConfig.HexColor("4a6b34"),
                "Dirt" => StyleConfig.HexColor("5a4a34"),
                "Rubble" => StyleConfig.HexColor("6b6862"),
                "Sand" => StyleConfig.HexColor("c2ab7a"),
                _ => Color.gray,
            };

            var groundMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"))
            { mainTexture = TileableNoise(kind, baseColor, job.Seed), hideFlags = HideFlags.HideAndDontSave };
            TransientTracker.Track(groundMat);
            if (groundMat.HasProperty("_BaseColor")) groundMat.SetColor("_BaseColor", Color.white);
            if (groundMat.HasProperty("_Smoothness")) groundMat.SetFloat("_Smoothness", 0.06f);

            PartKit.Box(root, Vector3.zero, new Vector3(1f, 0.04f, 1f), groundMat, "Ground");

            var rng = new System.Random(job.Seed);
            int detailCount = kind == "Rubble" ? 5 : 3;
            for (int i = 0; i < detailCount; i++)
            {
                // 0.64 statt volle 1.0 Breite: Deko bleibt sicher IM Inneren, beruehrt nie den Kachelrand --
                // sonst wuerde sie beim Aneinanderkacheln abgeschnitten wirken.
                float x = ((float)rng.NextDouble() - 0.5f) * 0.64f;
                float z = ((float)rng.NextDouble() - 0.5f) * 0.64f;
                float s = 0.03f + (float)rng.NextDouble() * 0.04f;
                switch (kind)
                {
                    case "Grass":
                        PartKit.Box(root, new Vector3(x, 0.03f + s * 0.5f, z), new Vector3(s * 0.4f, s, s * 0.4f), materials.Get(MaterialLibrary.Role.Wood, StyleConfig.HexColor("6a9048")), "Tuft");
                        break;
                    case "Rubble":
                        var rock = PartKit.Box(root, new Vector3(x, 0.03f + s * 0.5f, z), Vector3.one * s, materials.Get(MaterialLibrary.Role.Concrete, StyleConfig.HexColor("55524c")), "Rock");
                        rock.transform.localRotation = Quaternion.Euler((float)rng.NextDouble() * 30, (float)rng.NextDouble() * 360, (float)rng.NextDouble() * 30);
                        break;
                    default:
                        PartKit.Sphere(root, new Vector3(x, 0.03f + s * 0.3f, z), Vector3.one * s * 0.6f, materials.Get(MaterialLibrary.Role.Concrete, baseColor * 0.8f), "Pebble");
                        break;
                }
            }
        }

        /// <summary>Jede Bodenart bekommt einen EIGENEN Wellen-Charakter statt derselben Formel nur umgefaerbt --
        /// direkte Antwort auf das Feedback "sieht alles fast gleich aus, nur andere Farbe". Grass = weich/
        /// rollend (wenige niedrige Frequenzen), Dirt = haerter konturierte Flecken (posterisiert), Rubble =
        /// chaotisch-koernig (viele hohe Frequenzen), Sand = feine, fast eindimensionale Wind-Riffel-Optik.</summary>
        static Texture2D TileableNoise(string kind, Color baseColor, int seed)
        {
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            var rng = new System.Random(seed);

            int waveCount, minF, maxF; float ampBase; bool posterize, directional;
            switch (kind)
            {
                case "Dirt": waveCount = 3; minF = 1; maxF = 3; ampBase = 0.24f; posterize = true; directional = false; break;
                case "Rubble": waveCount = 7; minF = 3; maxF = 9; ampBase = 0.11f; posterize = false; directional = false; break;
                case "Sand": waveCount = 4; minF = 5; maxF = 10; ampBase = 0.08f; posterize = false; directional = true; break;
                default: waveCount = 5; minF = 1; maxF = 5; ampBase = 0.14f; posterize = false; directional = false; break;   // Grass
            }

            var waves = new (int fx, int fy, float phase, float amp)[waveCount];
            for (int i = 0; i < waveCount; i++)
            {
                int fx = rng.Next(minF, maxF + 1);
                int fy = directional ? rng.Next(0, 2) : rng.Next(minF, maxF + 1);   // Sand: fast eindimensional -> Riffel statt Klumpen
                waves[i] = (fx, fy, (float)rng.NextDouble() * Mathf.PI * 2f, ampBase / (i * 0.6f + 1f));
            }

            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = x / (float)n, v = y / (float)n;
                    float sum = 0f;
                    foreach (var w in waves)
                        sum += Mathf.Sin((u * w.fx + v * w.fy) * Mathf.PI * 2f + w.phase) * w.amp;
                    if (posterize) sum = Mathf.Sign(sum) * Mathf.Pow(Mathf.Abs(sum), 0.55f);   // haertere Kanten -> Erd-Flecken statt weicher Verlauf
                    float m = 1f + sum;
                    px[y * n + x] = new Color(Mathf.Clamp01(baseColor.r * m), Mathf.Clamp01(baseColor.g * m), Mathf.Clamp01(baseColor.b * m), 1f);
                }
            tex.SetPixels(px);
            tex.Apply(false, false);
            TransientTracker.Track(tex);
            return tex;
        }
    }
}
