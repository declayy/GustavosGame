using System.Collections.Generic;
using UnityEngine;

namespace GustavosGame.Client
{
    /// <summary>
    /// Prozedurale Preview-Avatare (Emblem-Stil) für Einheiten & Helden – gibt dem Spiel einen
    /// eigenen, konsistenten Look ohne externe Assets. Deterministisch + gecacht.
    /// Militär-Insignien-Ästhetik: dunkles Gunmetal-Badge, farbcodiertes Glyph, Ember-Rahmen, Tier-Pips.
    /// </summary>
    public static class Avatars
    {
        const int S = 88;
        static readonly Dictionary<string, Texture2D> _cache = new Dictionary<string, Texture2D>();

        // Echte 2D-Sprites haben Vorrang: liegt in Resources/Avatars/<name>.png eine Textur, wird sie statt des
        // prozeduralen Emblems benutzt. So können später gemalte/AI-generierte Portraits einfach eingelegt werden.
        static Texture2D Sprite(string name) { return UnityEngine.Resources.Load<Texture2D>("Avatars/" + name); }

        // Spieler-/Kommandanten-Avatar (seeded aus Name/ID → jeder Spieler einzigartig). Override: Avatars/player_<seed>.
        public static Texture2D Player(string seed)
        {
            string key = "p_" + seed;
            if (_cache.TryGetValue(key, out var cached)) return cached;
            var ov = Sprite("player_" + seed); if (ov != null) { _cache[key] = ov; return ov; }
            int h = 23; foreach (char c in seed ?? "") h = h * 31 + c;
            var rng = new System.Random(h);
            var px = NewCanvas();
            float hue = (float)rng.NextDouble();
            Color acc = Color.HSVToRGB(hue, 0.5f, 0.85f);
            Fill(px, Color.HSVToRGB(hue, 0.45f, 0.15f), new Color(0.03f, 0.035f, 0.045f));
            FrameBadge(px, new Color(0.85f, 0.72f, 0.4f));   // goldener Kommandanten-Rahmen
            float cx = S / 2f, cy = S / 2f;
            // Helm-Silhouette
            Disc(px, cx, cy - 3, 14, new Color(0.14f, 0.16f, 0.19f));
            Disc(px, cx, cy - 3, 14, acc, 0.35f);
            Rect(px, cx - 15, cy + 6, 30, 10, new Color(0.14f, 0.16f, 0.19f));   // Schulterlinie
            // Rang-Stern + Chevrons
            Star(px, cx, cy - 6, 8, new Color(0.95f, 0.82f, 0.45f));
            for (int k = 0; k < 2; k++) { Line(px, cx - 9, cy + 12 + k * 4, cx, cy + 9 + k * 4, 2f, new Color(0.95f, 0.82f, 0.45f)); Line(px, cx, cy + 9 + k * 4, cx + 9, cy + 12 + k * 4, 2f, new Color(0.95f, 0.82f, 0.45f)); }
            var tex = Bake(px); _cache[key] = tex; return tex;
        }

        // ── 8 wählbare Spieler-Avatare (Comic-Kommandanten). Auswahl in PlayerPrefs "apoc_avatar". ──
        public const int PlayerVariantCount = 8;

        // Der Avatar des lokalen Spielers (gewählte Variante, sonst aus Namen abgeleitet).
        public static Texture2D Own(string fallbackSeed = null)
        {
            int sel = PlayerPrefs.GetInt("apoc_avatar", -1);
            if (sel < 0 || sel >= PlayerVariantCount)
            {
                int h = 7; foreach (char c in fallbackSeed ?? "") h = h * 31 + c;
                sel = ((h % PlayerVariantCount) + PlayerVariantCount) % PlayerVariantCount;
            }
            return PlayerVariant(sel);
        }
        public static int OwnIndex(string fallbackSeed = null)
        {
            int sel = PlayerPrefs.GetInt("apoc_avatar", -1);
            if (sel >= 0 && sel < PlayerVariantCount) return sel;
            int h = 7; foreach (char c in fallbackSeed ?? "") h = h * 31 + c;
            return ((h % PlayerVariantCount) + PlayerVariantCount) % PlayerVariantCount;
        }
        public static void SetOwnIndex(int idx) { PlayerPrefs.SetInt("apoc_avatar", Mathf.Clamp(idx, 0, PlayerVariantCount - 1)); PlayerPrefs.Save(); }

        // Acht deutlich unterscheidbare Comic-Kommandanten (Kopfbedeckung + Farbthema variieren stark).
        public static Texture2D PlayerVariant(int index)
        {
            index = ((index % PlayerVariantCount) + PlayerVariantCount) % PlayerVariantCount;
            string key = "pv_" + index;
            if (_cache.TryGetValue(key, out var cached)) return cached;
            var ov = Sprite("player_variant_" + index); if (ov != null) { _cache[key] = ov; return ov; }

            // Farbthema je Variante (kräftige Comic-Töne).
            Color[] themes = {
                new Color(0.86f, 0.42f, 0.20f),  // 0 Ember-Orange
                new Color(0.40f, 0.66f, 0.85f),  // 1 Stahlblau
                new Color(0.55f, 0.78f, 0.32f),  // 2 Toxic-Grün
                new Color(0.82f, 0.30f, 0.30f),  // 3 Blutrot
                new Color(0.70f, 0.55f, 0.86f),  // 4 Violett
                new Color(0.88f, 0.76f, 0.34f),  // 5 Gold
                new Color(0.35f, 0.78f, 0.74f),  // 6 Teal
                new Color(0.80f, 0.80f, 0.84f),  // 7 Stahlgrau
            };
            Color acc = themes[index];
            var px = new Color[S * S];
            // Comic-Hintergrund: getönter Farbverlauf + Vignette, kräftiger als die Emblem-Avatare.
            Color bgTop = Color.Lerp(new Color(0.10f, 0.12f, 0.15f), acc, 0.18f);
            Color bgBot = new Color(0.04f, 0.045f, 0.06f);
            Fill(px, bgTop, bgBot);
            float cx = S / 2f, cy = S / 2f;
            // Strahlenkranz hinter dem Kopf (Comic-Pop)
            for (int k = 0; k < 12; k++) { float ang = k * Mathf.PI / 6f; Line(px, cx, cy, cx + Mathf.Cos(ang) * 44, cy + Mathf.Sin(ang) * 44, 2.2f, new Color(acc.r, acc.g, acc.b, 0.06f)); }
            FrameBadge(px, acc);

            Color skin = new Color(0.72f, 0.56f, 0.44f);
            Color dark = new Color(0.10f, 0.11f, 0.13f);
            Color steel = new Color(0.32f, 0.35f, 0.40f);

            // Gemeinsame Kopf-/Schulterbasis
            Rect(px, cx - 17, cy + 12, 34, 12, dark);                 // Schultern
            Rect(px, cx - 17, cy + 12, 34, 3, acc);                   // Schulter-Akzentlinie

            switch (index)
            {
                case 0: // Gasmaske (Ember)
                    Disc(px, cx, cy - 2, 15, skin);
                    Rect(px, cx - 14, cy - 20, 28, 8, dark);          // Helmrand
                    Disc(px, cx - 6, cy, 4, dark); Disc(px, cx + 6, cy, 4, dark);   // Maskenaugen
                    Disc(px, cx, cy + 8, 6, steel); Ring(px, cx, cy + 8, 6, 1.6f, acc);   // Filter
                    break;
                case 1: // Aufklärer mit Kapuze (Blau)
                    Disc(px, cx, cy - 1, 15, skin);
                    for (int k = -1; k <= 1; k++) Line(px, cx + k * 12, cy - 16, cx + k * 16, cy + 12, 5f, dark);   // Kapuzenseiten
                    Rect(px, cx - 16, cy - 18, 32, 7, dark);
                    Rect(px, cx - 9, cy - 2, 18, 4, acc);             // Visier-Streifen
                    break;
                case 2: // Bandana + Narbe (Grün)
                    Disc(px, cx, cy - 2, 15, skin);
                    Rect(px, cx - 15, cy - 12, 30, 7, acc);           // Bandana
                    Line(px, cx + 6, cy - 4, cx + 9, cy + 6, 1.6f, new Color(0.5f, 0.2f, 0.2f));   // Narbe
                    Disc(px, cx - 5, cy + 1, 2f, dark); Disc(px, cx + 5, cy + 1, 2f, dark);
                    break;
                case 3: // Kriegsbemalung / Totenkopf (Rot)
                    Disc(px, cx, cy - 2, 15, new Color(0.85f, 0.85f, 0.88f));   // bleiche Maske
                    Disc(px, cx - 5, cy, 3.5f, dark); Disc(px, cx + 5, cy, 3.5f, dark);   // Augenhöhlen
                    Rect(px, cx - 4, cy + 6, 8, 4, dark);
                    for (int k = -1; k <= 1; k++) Line(px, cx + k * 4, cy + 6, cx + k * 4, cy + 12, 1.4f, dark);   // Zähne
                    Rect(px, cx - 14, cy - 18, 28, 6, acc);          // Stirnband
                    break;
                case 4: // Nachtsicht-Helm (Violett)
                    Disc(px, cx, cy - 1, 15, skin);
                    Rect(px, cx - 15, cy - 20, 30, 12, steel);        // Helm
                    Rect(px, cx - 15, cy - 20, 30, 3, acc);
                    Line(px, cx - 6, cy - 6, cx - 6, cy + 2, 5f, new Color(0.4f, 0.85f, 0.5f));   // NV-Röhren
                    Line(px, cx + 6, cy - 6, cx + 6, cy + 2, 5f, new Color(0.4f, 0.85f, 0.5f));
                    break;
                case 5: // Offiziersmütze (Gold)
                    Disc(px, cx, cy, 15, skin);
                    Rect(px, cx - 16, cy - 16, 32, 8, dark);          // Mützenkörper
                    Rect(px, cx - 18, cy - 8, 36, 4, new Color(0.15f, 0.16f, 0.18f));   // Schirm
                    Star(px, cx, cy - 12, 5, acc);                    // Kokarde
                    Disc(px, cx - 5, cy, 2f, dark); Disc(px, cx + 5, cy, 2f, dark);
                    break;
                case 6: // Schweißer-/Panzervisier (Teal)
                    Disc(px, cx, cy - 1, 15, skin);
                    Rect(px, cx - 15, cy - 19, 30, 10, steel);
                    Rect(px, cx - 12, cy - 4, 24, 8, dark);           // Visierschlitz-Block
                    Rect(px, cx - 10, cy - 1, 20, 2.5f, acc);         // leuchtender Schlitz
                    break;
                default: // 7: Veteran mit Augenklappe (Stahlgrau)
                    Disc(px, cx, cy - 1, 15, skin);
                    Rect(px, cx - 15, cy - 17, 30, 7, dark);          // Helm
                    Line(px, cx + 5, cy - 6, cx + 5, cy + 2, 6f, dark);   // Augenklappenband
                    Disc(px, cx + 5, cy, 3.5f, dark);                 // Klappe
                    Disc(px, cx - 5, cy, 2f, dark);
                    Rect(px, cx - 15, cy - 17, 30, 2.5f, acc);
                    break;
            }
            // Comic-Umriss/Highlight: heller Bogen oben links
            Ring(px, cx, cy, S * 0.40f, 1.4f, new Color(1f, 1f, 1f, 0.10f));
            var tex = Bake(px); _cache[key] = tex; return tex;
        }

        public static Texture2D Unit(string cls, int tier)
        {
            string key = "u_" + cls + "_" + tier;
            if (_cache.TryGetValue(key, out var cached)) return cached;
            var ov = ApocalypseArt.Load(VisualAssetRules.UnitPath(cls, tier))
                  ?? Sprite("unit_" + cls + "_t" + VisualAssetRules.ClampTier(tier))
                  ?? Sprite("unit_" + cls);
            if (ov != null) { _cache[key] = ov; return ov; }
            var px = NewCanvas();
            Color acc = ClassColor(cls);
            FrameBadge(px, acc);
            ClassGlyph(px, cls, acc);
            TierPips(px, tier, acc);
            var tex = Bake(px); _cache[key] = tex; return tex;
        }

        // Gegner-Emblem (Zombie-Nest / feindliche Basis): Biohazard-Ring, toxisch-grün, Level-getönt.
        public static Texture2D Enemy(int level, bool isBase)
        {
            string key = "e_" + (isBase ? "b" : "z") + "_" + level;
            if (_cache.TryGetValue(key, out var cached)) return cached;
            var ov = ApocalypseArt.Load(VisualAssetRules.EnemyPath(level, isBase))
                  ?? Sprite(isBase ? "enemy_base" : "enemy_zombie");
            if (ov != null) { _cache[key] = ov; return ov; }
            var px = NewCanvas();
            Color acc = isBase ? new Color(0.86f, 0.34f, 0.24f) : new Color(0.62f, 0.82f, 0.28f);   // Basis=Rot, Nest=Toxic-Grün
            FrameBadge(px, acc);
            float cx = S / 2f, cy = S / 2f;
            if (isBase)
            {
                // feindliche Basis: Mauer-Zinnen + Fadenkreuz
                for (int k = -2; k <= 2; k++) Rect(px, cx + k * 7 - 2.5f, cy - 16, 5, 6, acc);
                Rect(px, cx - 16, cy - 10, 32, 4, acc);
                Line(px, cx, cy - 4, cx, cy + 16, 2.4f, acc); Line(px, cx - 12, cy + 8, cx + 12, cy + 8, 2.4f, acc);
            }
            else
            {
                // Biohazard-artige 3 Klingen um einen Kern
                for (int k = 0; k < 3; k++)
                {
                    float ang = k * 2f * Mathf.PI / 3f - Mathf.PI / 2f;
                    Ring(px, cx + Mathf.Cos(ang) * 10, cy + Mathf.Sin(ang) * 10, 7, 3f, acc, 0.9f);
                }
                Disc(px, cx, cy, 6, new Color(0.06f, 0.07f, 0.085f)); Ring(px, cx, cy, 6, 2.5f, acc);
            }
            TierPips(px, level, acc);
            var tex = Bake(px); _cache[key] = tex; return tex;
        }

        public static Texture2D Hero(string id)
        {
            string key = "h_" + id;
            if (_cache.TryGetValue(key, out var cached)) return cached;
            var ov = ApocalypseArt.Load("Apocalypse/Champions/Champion_" + id + "_portrait")
                  ?? Sprite("hero_" + id);
            if (ov != null) { _cache[key] = ov; return ov; }
            int seed = 17; foreach (char c in id) seed = seed * 31 + c;
            var rng = new System.Random(seed);
            var px = NewCanvas();
            float hue = (float)rng.NextDouble();
            Color acc = Color.HSVToRGB(hue, 0.62f, 0.9f);
            // getönter Hintergrund je Held
            Color bgTint = Color.HSVToRGB(hue, 0.5f, 0.16f);
            Fill(px, bgTint, new Color(0.03f, 0.035f, 0.045f));
            FrameOnly(px, acc);
            HeroSigil(px, rng, acc);
            var tex = Bake(px); _cache[key] = tex; return tex;
        }

        // ── Canvas / Bake ──
        static Color[] NewCanvas()
        {
            var px = new Color[S * S];
            Fill(px, new Color(0.085f, 0.10f, 0.12f), new Color(0.035f, 0.04f, 0.05f));
            return px;
        }
        static Texture2D Bake(Color[] px)
        {
            var t = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            t.SetPixels(px); t.Apply();
            return t;
        }

        // ── Primitive (mit Alpha-Blending) ──
        static void Set(Color[] px, int x, int y, Color c, float a)
        {
            if (x < 0 || y < 0 || x >= S || y >= S || a <= 0f) return;
            int i = y * S + x; if (a >= 1f) { px[i] = c; return; }
            px[i] = Color.Lerp(px[i], c, a);
        }
        static void Fill(Color[] px, Color top, Color bottom)
        {
            for (int y = 0; y < S; y++) { float f = y / (float)(S - 1); var c = Color.Lerp(bottom, top, f); for (int x = 0; x < S; x++) px[y * S + x] = c; }
        }
        static void Disc(Color[] px, float cx, float cy, float r, Color c, float alpha = 1f)
        {
            int x0 = Mathf.Max(0, (int)(cx - r) - 1), x1 = Mathf.Min(S - 1, (int)(cx + r) + 1);
            int y0 = Mathf.Max(0, (int)(cy - r) - 1), y1 = Mathf.Min(S - 1, (int)(cy + r) + 1);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)); float a = Mathf.Clamp01(r - d) * alpha; if (a > 0) Set(px, x, y, c, a); }
        }
        static void Ring(Color[] px, float cx, float cy, float r, float th, Color c, float alpha = 1f)
        {
            int x0 = Mathf.Max(0, (int)(cx - r - th)), x1 = Mathf.Min(S - 1, (int)(cx + r + th));
            int y0 = Mathf.Max(0, (int)(cy - r - th)), y1 = Mathf.Min(S - 1, (int)(cy + r + th));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)); float a = Mathf.Clamp01(th - Mathf.Abs(d - r)) * alpha; if (a > 0) Set(px, x, y, c, a); }
        }
        static void Line(Color[] px, float ax, float ay, float bx, float by, float th, Color c, float alpha = 1f)
        {
            float len = Mathf.Max(1f, Mathf.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)));
            int steps = (int)(len * 1.5f);
            for (int i = 0; i <= steps; i++) { float t = i / (float)steps; Disc(px, Mathf.Lerp(ax, bx, t), Mathf.Lerp(ay, by, t), th, c, alpha); }
        }
        static void Rect(Color[] px, float x0, float y0, float w, float h, Color c, float alpha = 1f)
        {
            for (int y = Mathf.Max(0, (int)y0); y < Mathf.Min(S, (int)(y0 + h)); y++) for (int x = Mathf.Max(0, (int)x0); x < Mathf.Min(S, (int)(x0 + w)); x++) Set(px, x, y, c, alpha);
        }
        static void Star(Color[] px, float cx, float cy, float r, Color c)
        {
            var pts = new Vector2[10];
            for (int k = 0; k < 10; k++) { float ang = -Mathf.PI / 2f + k * Mathf.PI / 5f; float rr = (k % 2 == 0) ? r : r * 0.45f; pts[k] = new Vector2(cx + Mathf.Cos(ang) * rr, cy + Mathf.Sin(ang) * rr); }
            for (int k = 0; k < 10; k++) Line(px, pts[k].x, pts[k].y, pts[(k + 1) % 10].x, pts[(k + 1) % 10].y, 1.6f, c);
            Disc(px, cx, cy, r * 0.4f, c, 0.85f);
        }

        // ── Badge-Rahmen ──
        static void FrameBadge(Color[] px, Color acc)
        {
            float cx = S / 2f, cy = S / 2f;
            Disc(px, cx, cy, S * 0.44f, new Color(0.06f, 0.07f, 0.085f), 0.9f);   // dunkler Innenkreis
            Ring(px, cx, cy, S * 0.44f, 2.2f, new Color(acc.r * 0.9f, acc.g * 0.6f, acc.b * 0.35f, 0.85f));   // Ember-Rand
            Ring(px, cx, cy, S * 0.40f, 1f, new Color(0.8f, 0.85f, 0.9f, 0.10f));   // Innen-Bevel
            // Nieten oben/unten/links/rechts
            for (int k = 0; k < 4; k++) { float ang = k * Mathf.PI / 2f + Mathf.PI / 4f; Disc(px, cx + Mathf.Cos(ang) * S * 0.44f, cy + Mathf.Sin(ang) * S * 0.44f, 2f, new Color(0.7f, 0.72f, 0.75f, 0.6f)); }
        }
        static void FrameOnly(Color[] px, Color acc)
        {
            float cx = S / 2f, cy = S / 2f;
            Ring(px, cx, cy, S * 0.44f, 2.4f, new Color(acc.r, acc.g, acc.b, 0.85f));
            Ring(px, cx, cy, S * 0.40f, 1f, new Color(0.85f, 0.9f, 0.95f, 0.10f));
        }

        // ── Klassen-Glyphe ──
        static void ClassGlyph(Color[] px, string cls, Color acc)
        {
            float cx = S / 2f, cy = S / 2f;
            if (cls == "Infantry")   // Schild + Chevrons (Tank/Front)
            {
                // Schildform
                for (int k = 0; k < 3; k++) Line(px, cx - 16, cy - 10 + k * 9, cx, cy - 2 + k * 9, 2.4f, acc);
                for (int k = 0; k < 3; k++) Line(px, cx, cy - 2 + k * 9, cx + 16, cy - 10 + k * 9, 2.4f, acc);
            }
            else if (cls == "Shooter")   // Fadenkreuz (Präzision/DPS)
            {
                Ring(px, cx, cy, 15, 2.4f, acc);
                Line(px, cx - 22, cy, cx - 6, cy, 2.2f, acc); Line(px, cx + 6, cy, cx + 22, cy, 2.2f, acc);
                Line(px, cx, cy - 22, cx, cy - 6, 2.2f, acc); Line(px, cx, cy + 6, cx, cy + 22, 2.2f, acc);
                Disc(px, cx, cy, 2.5f, acc);
            }
            else   // Vehicle: Zahnrad (Premium/Mechanik)
            {
                for (int k = 0; k < 8; k++) { float ang = k * Mathf.PI / 4f; Rect(px, cx + Mathf.Cos(ang) * 15 - 2.5f, cy + Mathf.Sin(ang) * 15 - 2.5f, 5, 5, acc); }
                Ring(px, cx, cy, 13, 3f, acc);
                Disc(px, cx, cy, 4.5f, new Color(0.06f, 0.07f, 0.085f)); Ring(px, cx, cy, 4.5f, 1.5f, acc);
            }
        }

        static void HeroSigil(Color[] px, System.Random rng, Color acc)
        {
            float cx = S / 2f, cy = S / 2f;
            // gedrehtes Wappen-Quadrat
            float r = 15 + (float)rng.NextDouble() * 4;
            float rot = (float)rng.NextDouble() * Mathf.PI;
            Vector2[] p = new Vector2[4];
            for (int k = 0; k < 4; k++) { float a = rot + k * Mathf.PI / 2f; p[k] = new Vector2(cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r); }
            for (int k = 0; k < 4; k++) Line(px, p[k].x, p[k].y, p[(k + 1) % 4].x, p[(k + 1) % 4].y, 2.6f, acc);
            // zentrales Symbol variiert
            int form = rng.Next(3);
            if (form == 0) { Ring(px, cx, cy, 7, 2.4f, acc); Disc(px, cx, cy, 2.5f, acc); }
            else if (form == 1) { Line(px, cx - 8, cy + 6, cx, cy - 8, 2.6f, acc); Line(px, cx, cy - 8, cx + 8, cy + 6, 2.6f, acc); }   // A-Spitze
            else { Rect(px, cx - 6, cy - 6, 12, 12, new Color(acc.r, acc.g, acc.b, 0.9f)); Rect(px, cx - 3, cy - 3, 6, 6, new Color(0.06f, 0.07f, 0.085f)); }
        }

        static void TierPips(Color[] px, int tier, Color acc)
        {
            int n = Mathf.Clamp(tier, 1, 10);
            float y = S * 0.80f;
            int show = Mathf.Min(n, 5);
            float total = show * 7f; float x = S / 2f - total / 2f + 3.5f;
            for (int k = 0; k < show; k++) Disc(px, x + k * 7f, y, 2.4f, acc);
            if (n > 5) { // hoher Tier: heller Balken drüber
                Rect(px, S / 2f - 12, y - 8, 24, 2.5f, new Color(1f, 0.85f, 0.5f, 0.9f));
            }
        }

        static Color ClassColor(string cls)
        {
            switch (cls)
            {
                case "Infantry": return new Color(0.82f, 0.66f, 0.36f);   // Bronze (Tank)
                case "Shooter": return new Color(0.86f, 0.34f, 0.24f);    // Karmesin (DPS)
                case "Vehicle": return new Color(0.36f, 0.62f, 0.80f);    // Stahlblau (Premium)
                default: return new Color(0.8f, 0.55f, 0.25f);
            }
        }
    }
}
