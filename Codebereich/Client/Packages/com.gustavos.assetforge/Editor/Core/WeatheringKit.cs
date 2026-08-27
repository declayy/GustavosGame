using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Prozedurale Verwitterung: Rost-/Russ-Streifen als duenne, vorab abgetoente (opake) Overlay-Quads direkt auf
    /// der Oberflaeche. Intensitaet 0 (gepflegt) .. 1 (stark verwittert) — typischerweise an Tier gekoppelt
    /// (niedrige Tier = rauer, siehe Plan: "T1 abgenutzt -> T10 gepflegt/verstaerkt").
    /// </summary>
    public static class WeatheringKit
    {
        public static void Apply(GameObject root, float width, float height, float depth, float intensity, int seed, Material stainMaterialTemplate)
        {
            if (intensity <= 0.01f) return;
            var rng = new System.Random(seed);
            // Kraeftiger als eine reine Verdunklung: gegen die dunkle Grundpalette braucht ein Rost-/Russfleck
            // sichtbaren Kontrast, sonst verschwindet er (Bug: bei Tier 1 optisch nicht von Tier 10 unterscheidbar).
            int streaks = Mathf.RoundToInt(Mathf.Lerp(2, 10, Mathf.Clamp01(intensity)));
            var rust = new Color(0.44f, 0.25f, 0.11f);
            var soot = new Color(0.04f, 0.04f, 0.05f);

            for (int i = 0; i < streaks; i++)
            {
                // Alle VIER Seiten (nicht nur vorne/hinten) -- die Iso-Kamera sieht immer zwei angrenzende
                // Seiten gleichzeitig; vorher liefen Streifen nur auf +Z/-Z, wodurch eine der beiden sichtbaren
                // Seiten (+X) nie welche bekam und insgesamt kaum Verwitterung zu sehen war.
                int face = i % 4;
                float along = ((float)rng.NextDouble() - 0.5f) * (face % 2 == 0 ? width : depth) * 0.8f;
                float y0 = (float)rng.NextDouble() * height * 0.45f;
                float len = Mathf.Lerp(height * 0.12f, height * 0.5f, (float)rng.NextDouble());

                Vector3 pos; Quaternion rot;
                switch (face)
                {
                    case 0: pos = new Vector3(along, y0 + len * 0.5f, depth / 2f + 0.012f); rot = Quaternion.identity; break;
                    case 1: pos = new Vector3(width / 2f + 0.012f, y0 + len * 0.5f, along); rot = Quaternion.Euler(0, -90, 0); break;
                    case 2: pos = new Vector3(along, y0 + len * 0.5f, -depth / 2f - 0.012f); rot = Quaternion.Euler(0, 180, 0); break;
                    default: pos = new Vector3(-width / 2f - 0.012f, y0 + len * 0.5f, along); rot = Quaternion.Euler(0, 90, 0); break;
                }

                var streak = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.DestroyImmediate(streak.GetComponent<Collider>());
                streak.name = "WeatherStreak";
                streak.transform.SetParent(root.transform, false);
                streak.transform.localPosition = pos;
                streak.transform.localRotation = rot;
                streak.transform.localScale = new Vector3(Mathf.Lerp(0.05f, 0.16f, (float)rng.NextDouble()), len, 1f);

                var mat = new Material(stainMaterialTemplate) { hideFlags = HideFlags.HideAndDontSave };
                TransientTracker.Track(mat);
                var tint = rng.NextDouble() < 0.6 ? rust : soot;
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", tint);
                if (mat.HasProperty("_Color")) mat.SetColor("_Color", tint);
                if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.08f);
                streak.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
        }
    }
}
