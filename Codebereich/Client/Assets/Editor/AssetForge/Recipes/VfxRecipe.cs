using System.Collections.Generic;
using Gustavos.AssetForge;
using UnityEngine;

namespace GustavosGame.AssetForgeRecipes
{
    /// <summary>
    /// Sechste Kategorie, erste Animations-Sequenz: eine Explosion als 6-Frame-Sprite-Sheet. Beweist eine
    /// Faehigkeit, die ein reiner statischer Mesh-Generator (Tripo3D) grundsaetzlich nicht hat — der liefert
    /// EIN Mesh, keine animierte Frame-Sequenz. Einzel-Frames werden wie jede andere Kategorie gebacken
    /// (mit festem FrameWidth/FrameHeight-Lock UND festem Zentrum, siehe TransparentRenderer-Kommentar --
    /// sonst "waechst"/"wandert" die Animation zwischen Frames statt an Ort und Stelle zu bleiben), danach
    /// fuegt PostProcess() (IPostProcessRecipe) sie via SpriteSheetAssembler zu einem Sheet zusammen und
    /// raeumt die Einzelbilder wieder auf.
    /// </summary>
    public class VfxRecipe : IAssetRecipe, IPostProcessRecipe
    {
        public string Category => "VFX";
        public CameraProfile Camera => CameraProfile.Isometric();

        const int Frames = 6;
        const string Effect = "Explosion";
        const float FrameLock = 1.6f;   // grosszuegig ueber der max. Rauchball-Ausdehnung, siehe Kommentar unten

        static string FramePath(int f) => $"Assets/Resources/VFX/_frames/{Effect}_f{f}.png";
        static string SheetPath => $"Assets/Resources/VFX/{Effect}_sheet.png";

        public IEnumerable<AssetJob> EnumerateJobs()
        {
            for (int f = 0; f < Frames; f++)
                yield return new AssetJob
                {
                    Id = $"{Effect}_f{f}",
                    DisplayName = $"{Effect} Frame {f}",
                    Tier = f + 1,
                    Seed = Util.StableHash(Effect) + f,
                    OutputPath = FramePath(f),
                    Aliases = f == 0 ? "explosion feuerball detonation" : "",
                    Params = new Dictionary<string, object> { ["Frame"] = f, ["FrameWidth"] = FrameLock, ["FrameHeight"] = FrameLock },
                };
        }

        public void Build(GameObject root, AssetJob job, MaterialLibrary materials, StyleConfig style)
        {
            int frame = job.Get("Frame", 0);
            float t = frame / (float)(Frames - 1);   // 0..1 Animationsfortschritt

            // Typische Explosionskurve: schneller Wachstumsanstieg, dann leichtes Zusammenziehen/Nachlassen.
            float grow = Mathf.Sin(Mathf.Clamp01(t * 1.6f) * Mathf.PI * 0.5f);
            float shrink = Mathf.Lerp(1f, 0.75f, Mathf.Clamp01((t - 0.6f) / 0.4f));
            float radius = Mathf.Max(0.03f, Mathf.Lerp(0.08f, 0.5f, grow) * shrink);
            Color core = Color.Lerp(StyleConfig.HexColor("fff2c0"), StyleConfig.HexColor("ff4a1c"), Mathf.Clamp01(t * 1.4f));

            var coreMat = materials.Get(MaterialLibrary.Role.Glass, core);
            var ball = PartKit.Sphere(root, Vector3.zero, Vector3.one * radius, coreMat, "ExplosionCore");
            // Mindest-Intensitaet angehoben (vorher 0.6): bei t=1 verschwand der Feuerball sonst fast komplett
            // ins Dunkle, weil die (kleine, aber dunkle) Rauchkugel direkt daneben/davor sass -- zusammen wirkte
            // das wie ein erloschener schwarzer Ball statt einer verklingenden Explosion.
            PartKit.Glow(ball, core, Mathf.Lerp(3.2f, 1.3f, t));

            if (t > 0.35f)   // Rauch loest sich vom Feuerball, steigt separat nach oben auf statt ihn zu umhuellen
            {
                var smokeMat = materials.Get(MaterialLibrary.Role.Dark);
                float smokeT = Mathf.Clamp01((t - 0.35f) / 0.65f);
                float smokeR = Mathf.Lerp(0.09f, 0.3f, smokeT);
                float smokeY = Mathf.Lerp(radius * 0.7f, radius + 0.32f, smokeT);
                PartKit.Sphere(root, new Vector3(0, smokeY, 0), Vector3.one * smokeR, smokeMat, "Smoke");
            }
        }

        public void PostProcess()
        {
            var frames = new List<string>();
            for (int f = 0; f < Frames; f++) frames.Add(FramePath(f));
            SpriteSheetAssembler.Assemble(frames, SheetPath, columns: Frames);
        }
    }
}
