using System.Collections.Generic;
using UnityEngine;

namespace GustavosGame.Client
{
    public static class ApocalypseArt
    {
        static readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
        static Catalog catalog;

        [System.Serializable]
        sealed class Catalog { public Entry[] entries; }
        [System.Serializable]
        sealed class Entry { public string resource; public float pivotX, pivotY, pixelsPerUnit; public int tier; }

        public static Texture2D Load(string path)
        {
            if (Textures.TryGetValue(path, out var texture)) return texture;
            texture = Resources.Load<Texture2D>(path);
            Textures[path] = texture;
            return texture;
        }

        public static Texture2D Terrain(string kind) => Load("Apocalypse/Terrain/" + kind);

        public static Sprite Character(string resource)
        {
            if (Sprites.TryGetValue(resource, out var sprite)) return sprite;
            var texture = Load(resource);
            if (texture == null) return null;
            if (catalog == null)
            {
                var json = Resources.Load<TextAsset>("Apocalypse/catalog");
                catalog = json != null ? JsonUtility.FromJson<Catalog>(json.text) : new Catalog();
            }
            if (catalog.entries == null) return null;
            foreach (var entry in catalog.entries)
            {
                if (entry.resource != resource || entry.pixelsPerUnit <= 0f) continue;
                sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                    new Vector2(entry.pivotX, entry.pivotY), entry.pixelsPerUnit, 0, SpriteMeshType.FullRect);
                Sprites[resource] = sprite;
                return sprite;
            }
            return null; // Missing grounding metadata must not silently create floating figures.
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCache()
        {
            foreach (var sprite in Sprites.Values) if (sprite != null) Object.Destroy(sprite);
            Sprites.Clear(); Textures.Clear(); catalog = null;
        }
    }
}
