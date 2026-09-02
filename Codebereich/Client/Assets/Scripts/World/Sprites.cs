using System.Collections.Generic;
using System.Collections.Generic;
using UnityEngine;

namespace GustavosGame.Client
{
    /// <summary>
    /// Prozedurale 2D-Gebäude-Sprites im Comic-Look (düster-apokalyptisch, cell-shaded mit Tinten-Umriss).
    /// Die Optik ändert sich PRO LEVEL: mehr Stockwerke, mehr erleuchtete Fenster und an Meilensteinen
    /// zusätzliche Aufbauten (Sandsäcke, Banner, Antenne/Scheinwerfer, Panzerung, Gold-Zier).
    /// Drop-in-Override (echte/gemalte PNGs) über Resources/Buildings2D/&lt;typ&gt;_l&lt;level&gt;.png,
    /// dann &lt;typ&gt;_t&lt;tier&gt;.png, dann &lt;typ&gt;.png. Pivot = unten-Mitte.
    /// </summary>
    public static class Sprites
    {
        const int W = 128, H = 200;
        static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        public static bool IsProductionBuilding(string type, int level) =>
            ApocalypseArt.Load(VisualAssetRules.BuildingPath(type, level)) != null;

        public static Sprite Building(string type, int level)
        {
            level = Mathf.Max(1, level);
            string key = type + "_" + level;
            if (_cache.TryGetValue(key, out var s)) return s;
            var production = ApocalypseArt.Load(VisualAssetRules.BuildingPath(type, level));
            if (production != null)
            {
                var sprite = Sprite.Create(production, new Rect(0, 0, production.width, production.height),
                    new Vector2(.5f, VisualAssetRules.PivotY), VisualAssetRules.PixelsPerUnit);
                _cache[key] = sprite;
                return sprite;
            }
            int tier = VisualAssetRules.BuildingTier(level);
            // Override-Reihenfolge: level-genau → tier → generisch.
            var ov = UnityEngine.Resources.Load<Texture2D>("Buildings2D/" + type + "_l" + level)
                  ?? UnityEngine.Resources.Load<Texture2D>("Buildings2D/" + type + "_t" + tier)
                  ?? UnityEngine.Resources.Load<Texture2D>("Buildings2D/" + type);
            Sprite sp;
            // Legacy overrides keep their historical sizing; production assets above
            // use the shared 112 PPU / (.5,.25) contract and are never resized here.
            if (ov != null) sp = Sprite.Create(ov, new Rect(0, 0, ov.width, ov.height), new Vector2(0.5f, 0f), ov.width / 2f);
            else sp = Sprite.Create(Procedural(type, level), new Rect(0, 0, W, H), new Vector2(0.5f, 0f), 64f);
            _cache[key] = sp; return sp;
        }

        static Texture2D Procedural(string type, int level)
        {
            var px = new Color[W * H];   // transparent

            // Cell-Shading-Palette (düster): Grundton + Schatten + Kante + Nacht-Highlight.
            var body = TypeColor(type) * 0.82f; body.a = 1f;         // apokalyptisch getönt, aber lesbar
            var side = body * 0.68f; side.a = 1f;
            var roof = TypeRoof(type) * 0.78f; roof.a = 1f;
            var roofSide = roof * 0.72f; roofSide.a = 1f;
            var edge = new Color(0.03f, 0.035f, 0.045f, 1f);          // Comic-Tinten-Umriss
            var winLit = new Color(1f, 0.80f, 0.36f, 1f);            // warmes erleuchtetes Fenster (glüht via Bloom)
            var winDark = new Color(0.09f, 0.11f, 0.13f, 1f);
            var accent = TypeColor(type);                            // volle Akzentfarbe für Details

            int tier = (level - 1) / 3;
            int floors = Mathf.Clamp(2 + level / 4, 2, 11);          // wächst kontinuierlich mit dem Level
            float litRatio = Mathf.Clamp01(0.25f + level * 0.03f);   // je höher, desto mehr Licht

            float cx = W / 2f;
            int bw = 60;                        // Frontbreite
            int depth = 22;                     // iso-Tiefe (Seitenfläche)
            int floorH = 14;
            int baseY = 20;
            int topY = baseY + floors * floorH;
            int fx0 = (int)(cx - bw / 2f);

            // Bodenschatten (weiche Ellipse)
            for (int y = 0; y < 20; y++) for (int x = 0; x < W; x++)
            { float dx = (x - cx) / 48f, dy = (y - 10) / 10f; float d = dx * dx + dy * dy; if (d < 1f) Blend(px, x, y, new Color(0, 0, 0, 0.4f * (1f - d))); }

            // Seitenfläche (rechts, iso-Schräge)
            for (int y = baseY; y < topY; y++)
                for (int k = 0; k < depth; k++)
                { int yy = y + (int)(k * 0.5f); Set(px, fx0 + bw + k, yy, side); }
            // Frontfläche
            for (int y = baseY; y < topY; y++) for (int x = fx0; x < fx0 + bw; x++) Set(px, x, y, body);

            // Vertikale Cell-Shading-Kante an der Front (heller Streifen links)
            for (int y = baseY; y < topY; y++) { Set(px, fx0, y, Lighten(body, 0.14f)); Set(px, fx0 + 1, y, Lighten(body, 0.08f)); }

            // Fenster-Raster (Front) – Anteil erleuchtet steigt mit Level
            int cols = 3;
            for (int f = 0; f < floors; f++)
            {
                int wy = baseY + 4 + f * floorH;
                for (int c = 0; c < cols; c++)
                {
                    int wx = fx0 + 7 + c * 17;
                    float r = Frac((f * 3 + c * 7 + level * 5) % 100 / 100f);
                    bool lit = r < litRatio;
                    var wc = lit ? winLit : winDark;
                    for (int yy = 0; yy < 8; yy++) for (int xx = 0; xx < 11; xx++) Set(px, wx + xx, wy + yy, wc);
                    // Fenster-Rahmen (Tinten-Linie)
                    for (int xx = -1; xx < 12; xx++) { Set(px, wx + xx, wy - 1, edge); Set(px, wx + xx, wy + 8, edge); }
                    for (int yy = -1; yy < 9; yy++) { Set(px, wx - 1, wy + yy, edge); Set(px, wx + 11, wy + yy, edge); }
                }
            }

            // Dach-Seite + Dach vorne
            for (int k = 0; k < depth; k++) for (int t = 0; t < 6; t++) Set(px, fx0 + bw + k, topY + (int)(k * 0.5f) + t, roofSide);
            for (int t = 0; t < 7; t++) for (int x = fx0 - 2; x < fx0 + bw + 2; x++) Set(px, x, topY + t, roof);

            // Tür (typabhängig)
            DrawDoor(px, type, (int)cx, baseY, accent, edge);

            // ── Typ-spezifisches Dach-Merkmal (die „Baupläne") ──
            DrawTypeFeature(px, type, (int)cx, topY, tier, level, accent, edge, roof);

            // ── Meilenstein-Aufbauten pro Level ──
            if (level >= 6)  DrawSandbags(px, fx0, baseY, bw);                            // Verteidigung
            if (level >= 12) DrawBanner(px, fx0 + 6, baseY + floorH, accent, edge);       // Fraktions-Banner
            if (level >= 18) DrawSpotlight(px, fx0 + bw - 4, topY, accent);               // Scheinwerfer
            if (level >= 24) DrawArmorPlating(px, fx0, baseY, topY, edge);                // Panzerplatten
            if (level >= 30) DrawGoldTrim(px, fx0, baseY, bw, topY, edge);                // Gold-Zier (Endstufe)

            // Verwitterung: Rost-/Ruß-Streifen (mehr bei niedrigem Level = heruntergekommen)
            Weather(px, fx0, baseY, bw, topY, level);

            // Comic-Umriss außen (Tinten-Kanten für Lesbarkeit)
            VLine(px, fx0 - 1, baseY, topY + 6, edge); VLine(px, fx0 + bw, baseY, topY, edge);
            HLine(px, fx0 - 1, fx0 + bw, baseY, edge);
            HLine(px, fx0 - 2, fx0 + bw + 2, topY + 6, edge);

            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            tex.SetPixels(px); tex.Apply();
            return tex;
        }

        // ── Typ-spezifische Türen ──
        static void DrawDoor(Color[] px, string type, int cx, int baseY, Color accent, Color edge)
        {
            var frame = new Color(0.14f, 0.13f, 0.11f, 1f);
            if (type == "Barracks" || type == "ShootingRange" || type == "VehicleDepot")
            {
                // Großes Tor (Militär/Fahrzeug)
                for (int yy = 0; yy < 16; yy++) for (int xx = 0; xx < 22; xx++) Set(px, cx - 11 + xx, baseY + yy, frame);
                for (int xx = 0; xx < 22; xx += 4) VLine(px, cx - 11 + xx, baseY, baseY + 15, edge);
                HLine(px, cx - 11, cx + 11, baseY + 15, accent);
            }
            else
            {
                for (int yy = 0; yy < 13; yy++) for (int xx = 0; xx < 14; xx++) Set(px, cx - 7 + xx, baseY + yy, frame);
                VLine(px, cx, baseY, baseY + 12, edge);
                for (int yy = 0; yy < 13; yy++) { Set(px, cx - 7, baseY + yy, edge); Set(px, cx + 6, baseY + yy, edge); }
            }
        }

        // ── Distinktive Dach-„Baupläne" pro Gebäudetyp ──
        static void DrawTypeFeature(Color[] px, string type, int cx, int topY, int tier, int level, Color accent, Color edge, Color roof)
        {
            int y = topY + 7;
            switch (type)
            {
                case "Headquarters":
                    // Kommandoturm + Flaggenmast mit wachsender Fahne
                    Rect(px, cx - 8, y, 16, 12 + tier * 2, roof); VLine(px, cx, y, y + 26, edge);
                    Rect(px, cx + 1, y + 20, 10 + tier, 7, accent); RectOutline(px, cx + 1, y + 20, 10 + tier, 7, edge);
                    Disc(px, cx, y + 30 + tier * 2, 2.5f, accent);
                    break;
                case "ResearchLab":
                    // Satellitenschüssel + Antenne
                    Ring(px, cx + 4, y + 8, 8, 2f, new Color(0.7f, 0.75f, 0.8f)); Line(px, cx + 4, y + 8, cx + 4, y, 1.6f, edge);
                    Line(px, cx - 8, y, cx - 8, y + 16, 1.8f, new Color(0.6f, 0.64f, 0.68f)); Disc(px, cx - 8, y + 16, 2f, new Color(0.5f, 0.9f, 1f));
                    break;
                case "Hospital":
                    // Rot-Kreuz-Emblem auf Dachschild
                    Rect(px, cx - 9, y, 18, 14, new Color(0.85f, 0.85f, 0.86f)); RectOutline(px, cx - 9, y, 18, 14, edge);
                    Rect(px, cx - 2, y + 3, 4, 8, new Color(0.82f, 0.22f, 0.20f)); Rect(px, cx - 5, y + 5, 10, 4, new Color(0.82f, 0.22f, 0.20f));
                    break;
                case "Barracks":
                    // Zinnen + gekreuzte Klingen
                    for (int k = -2; k <= 2; k++) Rect(px, cx + k * 7 - 2, y, 5, 6, roof);
                    Line(px, cx - 8, y + 4, cx + 8, y + 16, 2f, accent); Line(px, cx + 8, y + 4, cx - 8, y + 16, 2f, accent);
                    break;
                case "ShootingRange":
                    // Zielscheibe
                    Disc(px, cx, y + 9, 9, new Color(0.85f, 0.85f, 0.86f)); Ring(px, cx, y + 9, 9, 1.6f, edge);
                    Ring(px, cx, y + 9, 6, 1.6f, accent); Disc(px, cx, y + 9, 2.5f, accent);
                    break;
                case "VehicleDepot":
                    // Zahnrad + Kran
                    for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4f; Rect(px, cx - 6 + Mathf.Cos(a) * 8, y + 8 + Mathf.Sin(a) * 8, 3, 3, new Color(0.6f, 0.64f, 0.68f)); }
                    Ring(px, cx - 6, y + 8, 6, 2f, new Color(0.6f, 0.64f, 0.68f));
                    Line(px, cx + 6, y + 14, cx + 14, y, 2f, edge);
                    break;
                case "Warehouse":
                    // Container-Kisten
                    Rect(px, cx - 10, y, 9, 9, accent * 0.9f); Rect(px, cx + 1, y, 9, 9, accent * 0.7f);
                    RectOutline(px, cx - 10, y, 9, 9, edge); RectOutline(px, cx + 1, y, 9, 9, edge);
                    break;
                case "Farm":
                    // Silo + Windrad
                    Rect(px, cx - 12, y, 8, 16, new Color(0.6f, 0.55f, 0.4f)); Disc(px, cx - 8, y + 16, 4, new Color(0.6f, 0.55f, 0.4f));
                    Disc(px, cx + 8, y + 8, 2, edge); for (int k = 0; k < 4; k++) { float a = k * Mathf.PI / 2f + level * 0.2f; Line(px, cx + 8, y + 8, cx + 8 + Mathf.Cos(a) * 8, y + 8 + Mathf.Sin(a) * 8, 1.4f, new Color(0.7f, 0.7f, 0.72f)); }
                    break;
                case "Sawmill":
                    // Kreissägeblatt + Baumstämme
                    Disc(px, cx, y + 8, 8, new Color(0.7f, 0.72f, 0.74f)); Ring(px, cx, y + 8, 8, 1.4f, edge);
                    for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4f; Rect(px, cx + Mathf.Cos(a) * 8 - 1, y + 8 + Mathf.Sin(a) * 8 - 1, 2, 2, edge); }
                    break;
                case "SteelMill":
                    // Schlote mit glühender Öffnung + Rauch
                    Rect(px, cx - 9, y, 6, 18, new Color(0.4f, 0.42f, 0.46f)); Rect(px, cx + 3, y, 6, 14, new Color(0.4f, 0.42f, 0.46f));
                    Rect(px, cx - 9, y, 6, 3, new Color(1f, 0.55f, 0.25f)); Rect(px, cx + 3, y, 6, 3, new Color(1f, 0.55f, 0.25f));
                    break;
                case "Refinery":
                    // Tank + Rohre
                    Ring(px, cx - 4, y + 8, 8, 2f, new Color(0.55f, 0.5f, 0.42f)); Disc(px, cx - 4, y + 8, 6, new Color(0.45f, 0.4f, 0.34f));
                    Line(px, cx + 4, y + 2, cx + 12, y + 2, 2f, new Color(0.5f, 0.52f, 0.54f)); Line(px, cx + 12, y + 2, cx + 12, y + 14, 2f, new Color(0.5f, 0.52f, 0.54f));
                    break;
                case "Embassy":
                    // Kuppel + zwei Flaggen
                    for (int r = 10; r > 0; r--) Disc(px, cx, y + 2, r, Color.Lerp(roof, accent, 0.4f), 1f);
                    Rect(px, cx - 12, y, 6, 4, accent); Rect(px, cx + 6, y, 6, 4, accent);
                    break;
                default:
                    Rect(px, cx - 6, y, 12, 8, roof);
                    break;
            }
        }

        // ── Meilenstein-Aufbauten ──
        static void DrawSandbags(Color[] px, int fx0, int baseY, int bw)
        {
            var sand = new Color(0.42f, 0.38f, 0.26f, 1f);
            for (int i = 0; i < bw / 8; i++) Disc(px, fx0 + 4 + i * 8, baseY - 2, 4.5f, sand);
            for (int i = 0; i < bw / 8 - 1; i++) Disc(px, fx0 + 8 + i * 8, baseY + 2, 4.5f, sand * 0.85f);
        }
        static void DrawBanner(Color[] px, int x, int y, Color accent, Color edge)
        {
            Rect(px, x, y, 12, 22, accent); RectOutline(px, x, y, 12, 22, edge);
            // Wappen-Diamant
            for (int k = -4; k <= 4; k++) { int w = 4 - Mathf.Abs(k); Rect(px, x + 6 - w, y + 11 + k, w * 2, 1, new Color(0.05f, 0.05f, 0.06f)); }
        }
        static void DrawSpotlight(Color[] px, int x, int topY, Color accent)
        {
            Rect(px, x - 3, topY + 4, 7, 5, new Color(0.3f, 0.32f, 0.36f));
            var beam = new Color(1f, 0.95f, 0.7f, 0.16f);
            for (int i = 0; i < 26; i++) Disc(px, x + 6 + i, topY + 6 + i, 3 + i * 0.4f, beam);
        }
        static void DrawArmorPlating(Color[] px, int fx0, int baseY, int topY, Color edge)
        {
            var plate = new Color(0.30f, 0.33f, 0.37f, 1f);
            int h = topY - baseY;
            for (int i = 0; i < 3; i++) { int y = baseY + 4 + i * (h / 3); Rect(px, fx0 + 2, y, 8, 6, plate); RectOutline(px, fx0 + 2, y, 8, 6, edge); Disc(px, fx0 + 6, y + 3, 1.2f, new Color(0.6f, 0.62f, 0.65f)); }
        }
        static void DrawGoldTrim(Color[] px, int fx0, int baseY, int bw, int topY, Color edge)
        {
            var gold = new Color(0.88f, 0.72f, 0.30f, 1f);
            HLine(px, fx0 - 1, fx0 + bw, topY - 1, gold); HLine(px, fx0 - 1, fx0 + bw, topY, gold);
            HLine(px, fx0 - 1, fx0 + bw, baseY + 1, gold);
            VLine(px, fx0, baseY, topY, gold);
        }

        static void Weather(Color[] px, int fx0, int baseY, int bw, int topY, int level)
        {
            // niedriges Level = mehr Rost/Streifen; hohes Level = gepflegter
            int streaks = Mathf.Clamp(8 - level / 4, 1, 8);
            var rust = new Color(0.28f, 0.18f, 0.10f, 0.4f);
            for (int i = 0; i < streaks; i++)
            {
                int x = fx0 + 3 + (i * 37 + level * 11) % (bw - 6);
                int y0 = baseY + (i * 53) % Mathf.Max(1, (topY - baseY - 20));
                for (int y = y0; y < y0 + 10 + (i % 3) * 5 && y < topY; y++) Blend(px, x, y, rust);
            }
        }

        // ── Primitive ──
        static float Frac(float v) { v = v - Mathf.Floor(v); return v; }
        static Color Lighten(Color c, float f) => new Color(Mathf.Min(1, c.r + f), Mathf.Min(1, c.g + f), Mathf.Min(1, c.b + f), c.a);
        static void Set(Color[] px, int x, int y, Color c) { if (x >= 0 && y >= 0 && x < W && y < H) px[y * W + x] = c; }
        static void Blend(Color[] px, int x, int y, Color c) { if (x < 0 || y < 0 || x >= W || y >= H) return; int i = y * W + x; px[i] = Color.Lerp(px[i], c, c.a); }
        static void VLine(Color[] px, int x, int y0, int y1, Color c) { for (int y = y0; y <= y1; y++) Set(px, x, y, c); }
        static void HLine(Color[] px, int x0, int x1, int y, Color c) { for (int x = x0; x <= x1; x++) Set(px, x, y, c); }
        static void Rect(Color[] px, float x0, float y0, float w, float h, Color c) { for (int y = (int)y0; y < y0 + h; y++) for (int x = (int)x0; x < x0 + w; x++) Set(px, x, y, c); }
        static void RectOutline(Color[] px, int x0, int y0, int w, int h, Color c) { HLine(px, x0, x0 + w - 1, y0, c); HLine(px, x0, x0 + w - 1, y0 + h - 1, c); VLine(px, x0, y0, y0 + h - 1, c); VLine(px, x0 + w - 1, y0, y0 + h - 1, c); }
        static void Disc(Color[] px, float cx, float cy, float r, Color c, float alpha = 1f)
        { for (int y = (int)(cy - r) - 1; y <= cy + r + 1; y++) for (int x = (int)(cx - r) - 1; x <= cx + r + 1; x++) { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)); if (r - d > 0) { if (alpha >= 1f && r - d >= 1f) Set(px, x, y, c); else Blend(px, x, y, new Color(c.r, c.g, c.b, Mathf.Clamp01(r - d) * alpha)); } } }
        static void Ring(Color[] px, float cx, float cy, float r, float th, Color c) { for (int y = (int)(cy - r - th); y <= cy + r + th; y++) for (int x = (int)(cx - r - th); x <= cx + r + th; x++) { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)); float a = Mathf.Clamp01(th - Mathf.Abs(d - r)); if (a > 0) Blend(px, x, y, new Color(c.r, c.g, c.b, a)); } }
        static void Line(Color[] px, float ax, float ay, float bx, float by, float th, Color c) { int steps = (int)(Mathf.Max(Mathf.Abs(bx - ax), Mathf.Abs(by - ay)) * 1.5f) + 1; for (int i = 0; i <= steps; i++) { float t = i / (float)steps; Disc(px, Mathf.Lerp(ax, bx, t), Mathf.Lerp(ay, by, t), th * 0.5f, c); } }

        static Color TypeColor(string type)
        {
            switch (type)
            {
                case "Headquarters": return new Color(0.58f, 0.60f, 0.66f);
                case "ResearchLab": return new Color(0.42f, 0.56f, 0.72f);   // techblau
                case "Hospital": return new Color(0.70f, 0.70f, 0.72f);      // klinikweiß
                case "Barracks": return new Color(0.52f, 0.46f, 0.34f);      // oliv
                case "ShootingRange": return new Color(0.48f, 0.44f, 0.36f);
                case "VehicleDepot": return new Color(0.40f, 0.44f, 0.50f);  // stahl
                case "Warehouse": return new Color(0.60f, 0.48f, 0.32f);     // holz/rost
                case "Farm": return new Color(0.46f, 0.54f, 0.32f);          // grün
                case "Sawmill": return new Color(0.54f, 0.42f, 0.30f);       // braun
                case "SteelMill": return new Color(0.48f, 0.50f, 0.55f);     // grau-stahl
                case "Refinery": return new Color(0.54f, 0.46f, 0.34f);
                case "Embassy": return new Color(0.56f, 0.50f, 0.62f);       // violett-diplomatisch
                case "House": return new Color(0.62f, 0.52f, 0.38f);         // warmes Wohnhaus
                default: return new Color(0.5f, 0.5f, 0.52f);
            }
        }
        static Color TypeRoof(string type)
        {
            switch (type)
            {
                case "Headquarters": return new Color(0.40f, 0.42f, 0.48f);
                case "ResearchLab": return new Color(0.30f, 0.40f, 0.52f);
                case "Hospital": return new Color(0.52f, 0.20f, 0.18f);      // rotes Dach
                case "Barracks": case "ShootingRange": return new Color(0.36f, 0.34f, 0.26f);
                case "VehicleDepot": case "SteelMill": return new Color(0.30f, 0.32f, 0.36f);
                case "Farm": return new Color(0.44f, 0.30f, 0.22f);
                case "Embassy": return new Color(0.42f, 0.36f, 0.48f);
                default: return new Color(0.34f, 0.30f, 0.26f);
            }
        }
    }
}
