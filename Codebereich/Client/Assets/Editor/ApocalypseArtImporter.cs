#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Deliberately scoped: legacy art, account assets and other importers are untouched.
public sealed class ApocalypseArtImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/Apocalypse/", System.StringComparison.Ordinal)) return;
        var importer = (TextureImporter)assetImporter;
        bool terrain = assetPath.Contains("/Terrain/");
        importer.textureType = TextureImporterType.Default;
        importer.sRGBTexture = true;
        importer.isReadable = false;
        importer.alphaIsTransparency = !terrain;
        importer.mipmapEnabled = terrain;
        // Generated materials are not asserted to have mathematically equal edges.
        // Mirror addressing makes their boundary continuous without raster editing.
        importer.wrapMode = terrain ? TextureWrapMode.Mirror : TextureWrapMode.Clamp;
        importer.filterMode = terrain ? FilterMode.Trilinear : FilterMode.Bilinear;
        importer.anisoLevel = terrain ? 4 : 1;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.maxTextureSize = 2048;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;
    }
}
#endif
