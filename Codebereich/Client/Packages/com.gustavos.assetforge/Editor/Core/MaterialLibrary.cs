using System.Collections.Generic;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Prozedurale, texturfreie PBR-lite-Materialien pro Rolle (kein externes CC0-Textur-Set noetig -> kostenlos
    /// und lizenzfrei). Bewusst hohe Rauheit (Supercell-Trick, siehe Plan-Recherche) fuer weiche, gemalt wirkende
    /// Farbverlaeufe statt reflektierendem "Plastik"-Look. Oberflaechen-Detail kommt aus einer klein generierten,
    /// gekachelten Perlin-Rausch-Textur pro Rolle+Farbe statt aus einem externen Textur-Set.
    /// </summary>
    public class MaterialLibrary
    {
        public enum Role { Concrete, Metal, Rust, Wood, Glass, Fabric, Trim, Dark, Skin }

        readonly Dictionary<string, Material> _matCache = new Dictionary<string, Material>();
        readonly Dictionary<string, Texture2D> _noiseCache = new Dictionary<string, Texture2D>();
        readonly StyleConfig _style;
        static readonly Shader LitShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        public MaterialLibrary(StyleConfig style) { _style = style; }

        public Color RoleColor(Role role, Color? overrideColor = null)
        {
            if (overrideColor.HasValue) return Tinted(overrideColor.Value);
            var fallback = role switch
            {
                Role.Concrete => StyleConfig.HexColor("6b7288"),
                Role.Metal => StyleConfig.HexColor("505a6a"),
                Role.Rust => StyleConfig.HexColor("7e623c"),
                Role.Wood => StyleConfig.HexColor("74563a"),
                Role.Glass => StyleConfig.HexColor("ffcf82"),
                Role.Fabric => StyleConfig.HexColor("b23a34"),
                Role.Trim => StyleConfig.HexColor("c9a45a"),
                Role.Dark => StyleConfig.HexColor("23231e"),
                Role.Skin => StyleConfig.HexColor("c79a72"),
                _ => Color.gray,
            };
            var c = _style != null ? _style.RoleColor(role.ToString(), fallback) : fallback;
            return Tinted(c);
        }

        Color Tinted(Color c)
        {
            if (_style == null) return c;
            return Color.Lerp(c, _style.AmbientTint, _style.AmbientMix);
        }

        public Material Get(Role role, Color? overrideColor = null)
        {
            var baseColor = RoleColor(role, overrideColor);
            string key = role + "_" + ColorUtility.ToHtmlStringRGBA(baseColor);
            if (_matCache.TryGetValue(key, out var m)) return m;

            m = new Material(LitShader) { name = key, hideFlags = HideFlags.HideAndDontSave };
            SafeSetColor(m, "_BaseColor", baseColor);
            SafeSetColor(m, "_Color", baseColor);   // Built-in-RP-Fallback falls URP-Shader fehlt
            SetSmoothness(m, role);
            var noise = NoiseTexture(role, baseColor);
            m.mainTexture = noise;
            float tile = TileFor(role);
            m.mainTextureScale = new Vector2(tile, tile);

            if (role == Role.Glass)
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                SafeSetColor(m, "_EmissionColor", baseColor * 1.4f);
            }
            _matCache[key] = m;
            return m;
        }

        static void SafeSetColor(Material m, string prop, Color c) { if (m.HasProperty(prop)) m.SetColor(prop, c); }

        void SetSmoothness(Material m, Role role)
        {
            float rough = Mathf.Clamp01(_style != null ? _style.RoughnessBias : 0.72f);
            float smooth = role switch
            {
                Role.Metal => 1f - rough * 0.55f,
                Role.Rust => 1f - rough * 0.95f,
                Role.Glass => 1f - rough * 0.15f,
                Role.Wood => 1f - rough * 0.85f,
                Role.Fabric => 1f - rough * 0.9f,
                Role.Trim => 1f - rough * 0.4f,
                Role.Skin => 1f - rough * 0.8f,
                _ => 1f - rough,   // Concrete/Dark
            };
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", Mathf.Clamp01(smooth));
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", Mathf.Clamp01(smooth));
            if (role == Role.Metal && m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.6f);
        }

        static float TileFor(Role role) => role switch
        {
            Role.Concrete => 3f, Role.Rust => 4f, Role.Wood => 5f, Role.Fabric => 6f, Role.Skin => 3f, _ => 2f,
        };

        Texture2D NoiseTexture(Role role, Color baseColor)
        {
            string key = role + "_" + ColorUtility.ToHtmlStringRGBA(baseColor);
            if (_noiseCache.TryGetValue(key, out var cached)) return cached;

            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false)
            { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            float freq = role == Role.Rust ? 9f : role == Role.Wood ? 14f : 6f;
            float amp = role == Role.Metal ? 0.05f : role == Role.Rust ? 0.16f : 0.09f;
            float ox = Mathf.Abs(baseColor.r * 977f) % 1000f, oy = Mathf.Abs(baseColor.g * 733f) % 1000f;
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float a = Mathf.PerlinNoise(ox + x / (float)n * freq, oy + y / (float)n * freq);
                    float b = Mathf.PerlinNoise(ox + 40f + x / (float)n * freq * 2.3f, oy + 40f + y / (float)n * freq * 2.3f);
                    float v = 1f + (a * 0.7f + b * 0.3f - 0.5f) * amp * 2f;
                    px[y * n + x] = new Color(Mathf.Clamp01(baseColor.r * v), Mathf.Clamp01(baseColor.g * v), Mathf.Clamp01(baseColor.b * v), 1f);
                }
            tex.SetPixels(px);
            tex.Apply(false, false);
            _noiseCache[key] = tex;
            return tex;
        }
    }
}
