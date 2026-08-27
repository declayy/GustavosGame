using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gustavos.AssetForge
{
    [Serializable]
    public struct PaletteEntry { public string Role; public Color Color; }

    [Serializable]
    public struct LightSetup
    {
        public Vector3 Euler;
        public Color Color;
        public float Intensity;
        public LightSetup(Vector3 euler, Color color, float intensity) { Euler = euler; Color = color; Intensity = intensity; }
    }

    /// <summary>
    /// Die "Look-Engine"-Datenbasis: Palette, 3-Punkt-Licht, Material-Rauheit, Aufloesung. Kategorie-unabhaengig —
    /// ein StyleConfig-Preset bestimmt, WIE alles aussieht; Rezepte bestimmen nur WAS gebaut wird.
    /// Mehrere Presets moeglich (z. B. "GrimIso" duester vs. eine hellere Zweitoption) — Stilwechsel = neues Asset,
    /// kein Codeumbau.
    /// </summary>
    [CreateAssetMenu(menuName = "AssetForge/Style Config", fileName = "NewStyle")]
    public class StyleConfig : ScriptableObject
    {
        [Header("Palette (Rolle -> Farbe, von Rezepten per RoleColor abgefragt)")]
        public List<PaletteEntry> Palette = new List<PaletteEntry>();

        [Header("3-Punkt-Licht (Rim wichtig: kein Environment-Bounce bei transparentem Hintergrund)")]
        public LightSetup Key = new LightSetup(new Vector3(48f, -35f, 0f), new Color(1f, 0.93f, 0.82f), 1.55f);
        public LightSetup Fill = new LightSetup(new Vector3(28f, 145f, 0f), new Color(0.55f, 0.66f, 0.86f), 0.55f);
        public LightSetup Rim = new LightSetup(new Vector3(14f, 205f, 0f), new Color(0.86f, 0.9f, 1f), 1.15f);
        /// <summary>Kein echtes Szenen-Ambient (Preview-Szenen haben keins) — stattdessen ein kleiner Bounce-Tint,
        /// den MaterialLibrary leicht in jede Albedo-Farbe mischt.</summary>
        public Color AmbientTint = new Color(0.30f, 0.33f, 0.38f);
        [Range(0f, 0.3f)] public float AmbientMix = 0.08f;

        [Header("Material-Look (Supercell-Trick: hoehere Rauheit als \"realistisch\" -> weiche Farbverlaeufe)")]
        [Range(0.3f, 1f)] public float RoughnessBias = 0.72f;
        [Range(0f, 1f)] public float WeatheringDefault = 0.4f;

        [Header("Ausgabe")]
        /// <summary>Pixel pro Welt-Einheit bei Supersample=1. Bestimmt die Bild-Aufloesung ANHAND der tatsaechlichen
        /// Objekt-Ausdehnung (nicht ein fixes Quadrat) — so bleibt der Massstab ueber alle Kategorien/Tiers konsistent.</summary>
        public int PixelsPerUnit = 256;
        [Range(1, 4)] public int Supersample = 2;
        [Range(0f, 0.4f)] public float FramePadding = 0.12f;
        public string OutputRoot = "Assets/Resources/";
        /// <summary>Comic-Preset-Schalter fuer eine spaetere Tinten-Umriss-Variante (Look-Engine-Erweiterung).</summary>
        public bool OutlineInk = false;

        public Color RoleColor(string role, Color fallback)
        {
            for (int i = 0; i < Palette.Count; i++) if (Palette[i].Role == role) return Palette[i].Color;
            return fallback;
        }

        /// <summary>Erzeugt ein Default-GrimIso-Preset im Code (Fallback, falls kein Asset im Projekt liegt).
        /// Das ist der KANONISCHE Stil fuer GustavosGame/Apocalypse Rising -- nicht veraendern, ohne alle
        /// bereits gebackenen Spiel-Assets neu zu backen.</summary>
        public static StyleConfig CreateGrimIsoDefault()
        {
            var s = CreateInstance<StyleConfig>();
            s.name = "GrimIso";
            s.Palette = new List<PaletteEntry>
            {
                new PaletteEntry{ Role = "Concrete", Color = HexColor("6b7288") },
                new PaletteEntry{ Role = "Metal",    Color = HexColor("505a6a") },
                new PaletteEntry{ Role = "Rust",     Color = HexColor("7e623c") },
                new PaletteEntry{ Role = "Wood",     Color = HexColor("74563a") },
                new PaletteEntry{ Role = "Glass",    Color = HexColor("ffcf82") },
                new PaletteEntry{ Role = "Fabric",   Color = HexColor("b23a34") },
                new PaletteEntry{ Role = "Trim",     Color = HexColor("c9a45a") },
                new PaletteEntry{ Role = "Dark",     Color = HexColor("23231e") },
            };
            return s;
        }

        /// <summary>Zweites Preset, bewusst das Gegenteil von GrimIso: helles, warmes Fantasy-/Casual-Mobile-
        /// Setting (Aufbau-/Farm-Genre-typisch) -- beweist, dass die Look-Engine nicht an ein Setting gebunden
        /// ist. Weniger Verwitterung per Default (eine froehliche Bau-Simulation soll nicht "rau" wirken),
        /// waermeres Licht, saettigtere Palette.</summary>
        public static StyleConfig CreateSunnyKingdomDefault()
        {
            var s = CreateInstance<StyleConfig>();
            s.name = "SunnyKingdom";
            s.Palette = new List<PaletteEntry>
            {
                new PaletteEntry{ Role = "Concrete", Color = HexColor("e8d9b0") },   // warmer Sandstein statt kuehler Beton
                new PaletteEntry{ Role = "Metal",    Color = HexColor("c9a24a") },   // Messing/Gold statt Stahlblau
                new PaletteEntry{ Role = "Rust",     Color = HexColor("a86a3a") },
                new PaletteEntry{ Role = "Wood",     Color = HexColor("a06a3e") },
                new PaletteEntry{ Role = "Glass",    Color = HexColor("9fd8f0") },   // helles Himmelblau statt warmes Fenstergelb
                new PaletteEntry{ Role = "Fabric",   Color = HexColor("4a9e5c") },   // frisches Gruen statt Blutrot
                new PaletteEntry{ Role = "Trim",     Color = HexColor("e0526e") },   // froehliches Pink/Rot als Akzent
                new PaletteEntry{ Role = "Dark",     Color = HexColor("4a3826") },   // warmes Dunkelbraun statt kaltes Schwarz
            };
            s.Key = new LightSetup(new Vector3(52f, -40f, 0f), HexColor("fff2d0"), 1.85f);   // kraeftige Sonne
            s.Fill = new LightSetup(new Vector3(25f, 140f, 0f), HexColor("bfe0ff"), 0.5f);
            s.Rim = new LightSetup(new Vector3(18f, 200f, 0f), HexColor("ffe8b0"), 0.9f);
            s.AmbientTint = HexColor("f2e6c8");
            s.RoughnessBias = 0.58f;      // etwas glaenzender/"cleaner" als das rauhe Endzeit-Look
            s.WeatheringDefault = 0.1f;   // gepflegt statt abgenutzt
            return s;
        }

        /// <summary>Drittes Preset: kuehles Sci-Fi/Cyberpunk-Setting mit Neon-Akzenten -- weit vom warmen
        /// Fantasy-Preset UND vom erdig-duesteren GrimIso entfernt, damit die drei Presets wirklich einen
        /// weiten Stil-Raum abdecken statt drei Varianten desselben Looks zu sein.</summary>
        public static StyleConfig CreateNeonSprawlDefault()
        {
            var s = CreateInstance<StyleConfig>();
            s.name = "NeonSprawl";
            s.Palette = new List<PaletteEntry>
            {
                new PaletteEntry{ Role = "Concrete", Color = HexColor("2a2e38") },   // fast schwarzer Beton
                new PaletteEntry{ Role = "Metal",    Color = HexColor("3a3f4c") },
                new PaletteEntry{ Role = "Rust",     Color = HexColor("463850") },
                new PaletteEntry{ Role = "Wood",     Color = HexColor("353040") },
                new PaletteEntry{ Role = "Glass",    Color = HexColor("4af0e0") },   // Cyan-Neon statt warmes Gelb
                new PaletteEntry{ Role = "Fabric",   Color = HexColor("ff2fa0") },   // Magenta-Neon
                new PaletteEntry{ Role = "Trim",     Color = HexColor("7f5cff") },   // Elektro-Violett als Akzent
                new PaletteEntry{ Role = "Dark",     Color = HexColor("0c0d12") },
            };
            s.Key = new LightSetup(new Vector3(40f, -30f, 0f), HexColor("c8d8ff"), 1.1f);   // kuehles, gedaempftes Hauptlicht
            s.Fill = new LightSetup(new Vector3(30f, 150f, 0f), HexColor("ff2fa0"), 0.5f);   // Magenta-Fill statt neutral
            s.Rim = new LightSetup(new Vector3(20f, 210f, 0f), HexColor("4af0e0"), 1.6f);    // starkes Cyan-Kantenlicht -- typischer Neon-Rimlight-Look
            s.AmbientTint = HexColor("1a1830");
            s.RoughnessBias = 0.45f;      // glatter/reflektierender als beide anderen Presets
            s.WeatheringDefault = 0.35f;
            return s;
        }

        public static Color HexColor(string hex)
        {
            if (ColorUtility.TryParseHtmlString("#" + hex, out var c)) return c;
            return Color.magenta;
        }
    }
}
