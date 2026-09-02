using System.Collections.Generic;
using UnityEngine;

namespace GustavosGame.Client
{
    /// <summary>
    /// Prozedurale Ressourcen-/Stat-Icons (icon-first UI wie LEWZ). Gecacht, mit Drop-in-Override
    /// über Resources/Icons/&lt;kind&gt;.png. Klein (44px), erkennbare Symbole mit Farbkodierung.
    /// </summary>
    public static class Icons
    {
        const int S = 44;
        static readonly Dictionary<string, Texture2D> _cache = new Dictionary<string, Texture2D>();

        public static Texture2D Get(string kind)
        {
            if (_cache.TryGetValue(kind, out var c)) return c;
            var ov = UnityEngine.Resources.Load<Texture2D>("Apocalypse/UI/icon_" + kind)
                  ?? UnityEngine.Resources.Load<Texture2D>("Icons/" + kind);
            if (ov != null) { _cache[kind] = ov; return ov; }
            var px = new Color[S * S];   // transparent
            float cx = S / 2f, cy = S / 2f;
            switch (kind)
            {
                case "food":
                    Disc(px, cx, cy + 1, 13, C(0.55f, 0.72f, 0.28f)); Disc(px, cx - 4, cy - 3, 5, C(0.68f, 0.82f, 0.4f), 0.6f);
                    Rect(px, cx - 1, cy - 15, 3, 6, C(0.4f, 0.28f, 0.14f)); Line(px, cx, cy - 12, cx + 6, cy - 15, 2.4f, C(0.45f, 0.6f, 0.25f)); break;
                case "wood":
                    RRect(px, cx - 15, cy - 6, 30, 12, 4, C(0.55f, 0.4f, 0.24f)); Ring(px, cx - 12, cy, 5, 1.6f, C(0.36f, 0.26f, 0.15f)); Disc(px, cx - 12, cy, 3, C(0.66f, 0.5f, 0.32f)); Ring(px, cx + 5, cy, 5, 1.6f, C(0.36f, 0.26f, 0.15f)); break;
                case "steel":
                    Trapez(px, cx, cy, 24, 12, 12, C(0.62f, 0.66f, 0.7f)); Line(px, cx - 8, cy - 5, cx + 8, cy - 5, 1.6f, C(0.78f, 0.82f, 0.86f)); break;
                case "fuel":
                    RRect(px, cx - 10, cy - 14, 20, 28, 4, C(0.6f, 0.42f, 0.2f)); Rect(px, cx - 11, cy - 5, 22, 3, C(0.4f, 0.28f, 0.13f)); Rect(px, cx - 11, cy + 4, 22, 3, C(0.4f, 0.28f, 0.13f)); break;
                case "gold":
                    Disc(px, cx, cy, 14, C(0.86f, 0.72f, 0.28f)); Ring(px, cx, cy, 11, 1.6f, C(0.6f, 0.48f, 0.16f)); Line(px, cx, cy - 6, cx, cy + 6, 2.2f, C(0.55f, 0.44f, 0.14f)); break;
                case "token":
                    Diamond(px, cx, cy, 14, C(0.9f, 0.55f, 0.2f)); Line(px, cx - 5, cy - 3, cx + 3, cy - 6, 1.6f, C(1f, 0.8f, 0.5f)); break;
                case "energy":
                    Line(px, cx + 4, cy - 14, cx - 5, cy + 1, 3f, C(0.4f, 0.75f, 0.9f)); Line(px, cx - 5, cy + 1, cx + 3, cy - 1, 3f, C(0.4f, 0.75f, 0.9f)); Line(px, cx + 3, cy - 1, cx - 4, cy + 14, 3f, C(0.5f, 0.85f, 1f)); break;
                case "speedup":
                    Chevron(px, cx - 6, cy, 8, C(0.4f, 0.7f, 0.85f)); Chevron(px, cx + 2, cy, 8, C(0.5f, 0.8f, 0.95f)); break;
                case "might":
                    Star(px, cx, cy, 14, C(0.88f, 0.34f, 0.26f)); break;
                case "vip":
                    Star(px, cx, cy, 14, C(0.95f, 0.8f, 0.35f)); break;
                case "build":
                    Rect(px, cx - 10, cy - 12, 6, 24, C(0.6f, 0.62f, 0.66f)); Rect(px, cx - 10, cy - 12, 20, 6, C(0.72f, 0.55f, 0.25f)); Line(px, cx + 8, cy - 6, cx + 8, cy + 2, 2f, C(0.5f, 0.52f, 0.56f)); break;
                default:
                    Disc(px, cx, cy, 12, C(0.6f, 0.6f, 0.62f)); break;
            }
            var t = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            t.SetPixels(px); t.Apply(); _cache[kind] = t; return t;
        }

        static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);
        static void Set(Color[] px, int x, int y, Color c, float a) { if (x < 0 || y < 0 || x >= S || y >= S || a <= 0) return; int i = y * S + x; px[i] = a >= 1f ? c : Color.Lerp(px[i], c, a); }
        static void Disc(Color[] px, float cx, float cy, float r, Color c, float alpha = 1f)
        { for (int y = (int)(cy - r) - 1; y <= cy + r + 1; y++) for (int x = (int)(cx - r) - 1; x <= cx + r + 1; x++) { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)); Set(px, x, y, c, Mathf.Clamp01(r - d) * alpha); } }
        static void Ring(Color[] px, float cx, float cy, float r, float th, Color c)
        { for (int y = (int)(cy - r - th); y <= cy + r + th; y++) for (int x = (int)(cx - r - th); x <= cx + r + th; x++) { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)); Set(px, x, y, c, Mathf.Clamp01(th - Mathf.Abs(d - r))); } }
        static void Rect(Color[] px, float x0, float y0, float w, float h, Color c) { for (int y = (int)y0; y < y0 + h; y++) for (int x = (int)x0; x < x0 + w; x++) Set(px, x, y, c, 1f); }
        static void RRect(Color[] px, float x0, float y0, float w, float h, float r, Color c)
        { for (int y = (int)y0; y < y0 + h; y++) for (int x = (int)x0; x < x0 + w; x++) { float dx = Mathf.Max(0, Mathf.Max(x0 + r - x, x - (x0 + w - r - 1))); float dy = Mathf.Max(0, Mathf.Max(y0 + r - y, y - (y0 + h - r - 1))); Set(px, x, y, c, Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f)); } }
        static void Line(Color[] px, float ax, float ay, float bx, float by, float th, Color c)
        { int steps = (int)(Mathf.Max(Mathf.Abs(bx - ax), Mathf.Abs(by - ay)) * 1.5f) + 1; for (int i = 0; i <= steps; i++) { float t = i / (float)steps; Disc(px, Mathf.Lerp(ax, bx, t), Mathf.Lerp(ay, by, t), th * 0.5f, c); } }
        static void Diamond(Color[] px, float cx, float cy, float r, Color c) { for (int y = (int)(cy - r); y <= cy + r; y++) for (int x = (int)(cx - r); x <= cx + r; x++) { if (Mathf.Abs(x - cx) + Mathf.Abs(y - cy) <= r) Set(px, x, y, c, 1f); } }
        static void Trapez(Color[] px, float cx, float cy, float wb, float wt, float h, Color c)
        { for (int y = 0; y < h; y++) { float t = y / h; float w = Mathf.Lerp(wb, wt, t); for (int x = (int)(cx - w / 2f); x < cx + w / 2f; x++) Set(px, x, (int)(cy - h / 2f + y), c, 1f); } }
        static void Chevron(Color[] px, float cx, float cy, float r, Color c) { Line(px, cx - r * 0.5f, cy - r, cx + r * 0.5f, cy, 2.2f, c); Line(px, cx + r * 0.5f, cy, cx - r * 0.5f, cy + r, 2.2f, c); }
        static void Star(Color[] px, float cx, float cy, float r, Color c)
        { var p = new Vector2[10]; for (int k = 0; k < 10; k++) { float a = -Mathf.PI / 2f + k * Mathf.PI / 5f; float rr = (k % 2 == 0) ? r : r * 0.45f; p[k] = new Vector2(cx + Mathf.Cos(a) * rr, cy + Mathf.Sin(a) * rr); } for (int k = 0; k < 10; k++) Line(px, p[k].x, p[k].y, p[(k + 1) % 10].x, p[(k + 1) % 10].y, 1.4f, c); Disc(px, cx, cy, r * 0.5f, c, 0.9f); }
    }
}
