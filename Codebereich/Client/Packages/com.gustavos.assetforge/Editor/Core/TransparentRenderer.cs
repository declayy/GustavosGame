using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Der Look-Engine-Kern: baut eine isolierte Editor-Preview-Szene (kein Bezug zur offenen Spiel-Szene),
    /// stellt Kamera+3-Punkt-Licht nach CameraProfile/StyleConfig auf, rendert mit Supersampling (SSAA) in eine
    /// transparente RenderTexture und downsampled auf die Zielaufloesung. Kein Bloom im Bake selbst — leuchtende
    /// Teile (PartKit.Glow) werden bewusst NICHT weichgezeichnet, weil Bloom spaeter live im Spiel passiert
    /// (siehe Sprites.cs/Base3D-Kommentar "Fenster gluehen im Spiel ueber vorhandenes Bloom").
    ///
    /// Massstabs-Garant: die Bildbreite in Pixeln haengt bei einem festen `frameWidthOverride` NICHT vom Inhalt ab,
    /// sondern ist fuer alle Jobs mit demselben Override identisch — kritisch fuer Gebaeude, deren In-Game-Skalierung
    /// (Base3D.BuildSpriteVisual: scale = lot.W/2 * GrowScale) allein auf der Fussabdruck-Breite beruht, nicht auf
    /// dem Bildinhalt. Ohne diese Sperre wuerden hoehere Tiers (mehr Freiraum im Bild) auf der Kachel kleiner wirken.
    /// </summary>
    public static class TransparentRenderer
    {
        public static Texture2D Capture(GameObject content, CameraProfile cam, StyleConfig style, float frameWidthOverride = 0f, float frameHeightOverride = 0f, float? paddingOverride = null)
        {
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                SceneManager.MoveGameObjectToScene(content, scene);

                var camGo = new GameObject("BakeCamera");
                SceneManager.MoveGameObjectToScene(camGo, scene);
                camGo.transform.rotation = Quaternion.Euler(cam.Euler);
                var camera = camGo.AddComponent<Camera>();
                camera.scene = scene;
                camera.orthographic = cam.Orthographic;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
                camera.nearClipPlane = 0.01f;
                camera.farClipPlane = cam.Distance * 4f + 20f;
                camera.allowHDR = false;
                camera.allowMSAA = false;   // eigenes Supersampling statt MSAA (robuster fuer Offline-Bake)
                camera.cullingMask = ~0;

                AddLight(scene, style.Key, "KeyLight");
                AddLight(scene, style.Fill, "FillLight");
                AddLight(scene, style.Rim, "RimLight");

                var (effW, effH, center) = FitBounds(content, cam, Mathf.Max(0f, frameWidthOverride), Mathf.Max(0f, frameHeightOverride), paddingOverride, style);
                camera.transform.position = center - camera.transform.forward * cam.Distance;
                camera.orthographicSize = Mathf.Max(0.01f, effH / 2f);

                int ppu = Mathf.Max(32, style.PixelsPerUnit);
                int ss = Mathf.Clamp(style.Supersample, 1, 4);
                int texW = Mathf.Max(4, Mathf.RoundToInt(effW * ppu)) * ss;
                int texH = Mathf.Max(4, Mathf.RoundToInt(effH * ppu)) * ss;

                // Harte Obergrenze unabhaengig von der Style-Konfiguration: verhindert GPU-/Treiberabstuerze bei
                // sehr hohen Gebaeuden (grosse Tiers) durch ueberdimensionierte RenderTextures. Skaliert beide
                // Achsen gleichmaessig herunter, damit das Seitenverhaeltnis (und damit die ppu-Konsistenz) erhalten bleibt.
                const int maxDim = 4096;
                if (texW > maxDim || texH > maxDim)
                {
                    float shrink = Mathf.Min((float)maxDim / texW, (float)maxDim / texH);
                    texW = Mathf.Max(4, Mathf.RoundToInt(texW * shrink));
                    texH = Mathf.Max(4, Mathf.RoundToInt(texH * shrink));
                }

                var rt = new RenderTexture(texW, texH, 24, RenderTextureFormat.ARGB32) { antiAliasing = 1 };
                camera.targetTexture = rt;
                // Warm-up-Render: frisch erzeugte Lights tragen beim ALLERERSTEN Camera.Render() eines frischen
                // Batchmode-Prozesses manchmal noch nicht bei (URP-Lichtliste noch nicht aufgebaut) -> Gebaeude
                // kaeme komplett schwarz raus. Ein verworfener Render-Durchlauf vor dem echten fixt das robust
                // und kostet beim Offline-Bake nichts (kein Echtzeit-Budget).
                camera.Render();
                camera.Render();

                var prevActive = RenderTexture.active;
                RenderTexture.active = rt;
                var big = new Texture2D(texW, texH, TextureFormat.RGBA32, false);
                big.ReadPixels(new Rect(0, 0, texW, texH), 0, 0);
                big.Apply(false, false);
                RenderTexture.active = prevActive;
                camera.targetTexture = null;
                rt.Release();
                Object.DestroyImmediate(rt);

                var final = Downsample(big, Mathf.Max(1, texW / ss), Mathf.Max(1, texH / ss));
                Object.DestroyImmediate(big);
                return final;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);   // zerstoert Content/Kamera/Lichter mit
            }
        }

        static void AddLight(Scene scene, LightSetup setup, string name)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.rotation = Quaternion.Euler(setup.Euler);
            var l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = setup.Color;
            l.intensity = setup.Intensity;
            l.shadows = LightShadows.None;   // Kontakt-"AO" kommt bewusst aus gebauten Sockel-/Kontaktstreifen, nicht Echtzeit-Schatten
        }

        static (float w, float h, Vector3 center) FitBounds(GameObject content, CameraProfile cam, float frameWidthOverride, float frameHeightOverride, float? paddingOverride, StyleConfig style)
        {
            var renderers = content.GetComponentsInChildren<Renderer>();
            var b = new Bounds(content.transform.position, Vector3.zero);
            bool any = false;
            foreach (var r in renderers) { if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds); }
            if (!any) b = new Bounds(content.transform.position, Vector3.one);

            var rot = Quaternion.Euler(cam.Euler);
            Vector3 right = rot * Vector3.right, up = rot * Vector3.up;
            float minR = float.MaxValue, maxR = float.MinValue, minU = float.MaxValue, maxU = float.MinValue;
            for (int i = 0; i < 8; i++)
            {
                var corner = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                float pr = Vector3.Dot(corner, right), pu = Vector3.Dot(corner, up);
                minR = Mathf.Min(minR, pr); maxR = Mathf.Max(maxR, pr);
                minU = Mathf.Min(minU, pu); maxU = Mathf.Max(maxU, pu);
            }
            float projW = maxR - minR, projH = maxU - minU;
            // Padding pro Job ueberschreibbar: Terrain-Kacheln brauchen randlos-buendiges 0-Padding (sonst
            // klaffen Luecken zwischen benachbarten Kacheln im Spiel), alle anderen Kategorien wollen die
            // Standard-Luft aus StyleConfig.
            float padding = paddingOverride ?? (style != null ? style.FramePadding : 0.12f);
            float effW = Mathf.Max(frameWidthOverride, projW) * (1f + padding);
            float effH = Mathf.Max(frameHeightOverride, projH) * (1f + padding);

            // Sprite-Sheets brauchen nicht nur denselben Massstab pro Frame (das leisten die Overrides oben),
            // sondern auch denselben ANKERPUNKT -- sonst "wandert" die Animation, weil sich der Inhalts-
            // Schwerpunkt zwischen Frames verschiebt (z. B. wenn ab Frame 3 zusaetzlich Rauch dazukommt).
            // Bei aktivem Frame-Lock wird deshalb der Content-Ursprung als Zentrum genommen statt der
            // tatsaechliche Bounds-Mittelpunkt.
            var center = (frameWidthOverride > 0f || frameHeightOverride > 0f) ? content.transform.position : b.center;
            return (Mathf.Max(0.05f, effW), Mathf.Max(0.05f, effH), center);
        }

        static Texture2D Downsample(Texture2D src, int w, int h)
        {
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            rt.filterMode = FilterMode.Bilinear;
            Graphics.Blit(src, rt);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var outTex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            outTex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            outTex.Apply(false, false);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            return outTex;
        }

        public static void SavePng(Texture2D tex, string projectRelativePath)
        {
            var full = Path.Combine(Directory.GetCurrentDirectory(), projectRelativePath);
            var dir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllBytes(full, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(projectRelativePath);
            if (AssetImporter.GetAtPath(projectRelativePath) is TextureImporter importer)
            {
                importer.textureType = TextureImporterType.Default;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 4096;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }
        }
    }
}
