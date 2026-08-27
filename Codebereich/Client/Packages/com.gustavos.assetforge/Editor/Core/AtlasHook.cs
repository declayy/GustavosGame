using System.IO;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Registriert gebackene Sprites automatisch in einem projekteigenen, kostenlosen Unity-SpriteAtlas je Kategorie
    /// (Draw-Call-Sparsamkeit ist ein echtes Mobile-Perf-Thema, nicht nur Optik). Legt den Atlas beim ersten
    /// Aufruf einer Kategorie an, falls er noch nicht existiert.
    /// </summary>
    public static class AtlasHook
    {
        public static void Register(string category, string spriteAssetPath, string atlasFolder = "Assets/Editor/AssetForge/Atlases")
        {
            if (string.IsNullOrEmpty(spriteAssetPath)) return;
            Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), atlasFolder));
            string atlasPath = $"{atlasFolder}/{category}.spriteatlas";

            var atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
            if (atlas == null)
            {
                atlas = new SpriteAtlas();
                var packingSettings = new SpriteAtlasPackingSettings { enableRotation = false, enableTightPacking = false, padding = 4 };
                atlas.SetPackingSettings(packingSettings);
                var textureSettings = new SpriteAtlasTextureSettings { readable = false, generateMipMaps = false, sRGB = true, filterMode = FilterMode.Bilinear };
                atlas.SetTextureSettings(textureSettings);
                AssetDatabase.CreateAsset(atlas, atlasPath);
            }

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spriteAssetPath);
            if (sprite == null) return;
            var current = atlas.GetPackables();
            foreach (var p in current) if (p == sprite) return;   // schon drin
            atlas.Add(new Object[] { sprite });
            EditorUtility.SetDirty(atlas);
        }
    }
}
