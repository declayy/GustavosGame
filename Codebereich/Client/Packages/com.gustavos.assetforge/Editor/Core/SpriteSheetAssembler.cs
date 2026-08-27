using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Kombiniert mehrere gleich gerahmte Einzelbilder (Frames, siehe TransparentRenderer.Capture
    /// frameWidth/frameHeightOverride) zu EINEM Sprite-Sheet (gleichmaessiges Grid). Das ist die Antwort auf
    /// Animationen/VFX — eine Faehigkeit, die ein reiner statischer Mesh-Generator (wie Tripo3D) grundsaetzlich
    /// nicht hat, egal wie gut das einzelne Mesh ist.
    /// </summary>
    public static class SpriteSheetAssembler
    {
        public static void Assemble(List<string> frameProjectPaths, string outputProjectPath, int columns = 0, bool deleteFrames = true)
        {
            if (frameProjectPaths == null || frameProjectPaths.Count == 0) return;

            var textures = new List<Texture2D>();
            int cellW = 0, cellH = 0;
            foreach (var p in frameProjectPaths)
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
                if (tex == null) { Debug.LogWarning("[AssetForge] SpriteSheetAssembler: Frame nicht gefunden: " + p); continue; }
                textures.Add(tex);
                cellW = Mathf.Max(cellW, tex.width);
                cellH = Mathf.Max(cellH, tex.height);
            }
            if (textures.Count == 0) return;

            int cols = columns > 0 ? columns : Mathf.CeilToInt(Mathf.Sqrt(textures.Count));
            int rows = Mathf.CeilToInt(textures.Count / (float)cols);
            var sheet = new Texture2D(cellW * cols, cellH * rows, TextureFormat.RGBA32, false);
            var clear = new Color[sheet.width * sheet.height];
            sheet.SetPixels(clear);

            for (int i = 0; i < textures.Count; i++)
            {
                int cx = i % cols;
                int cy = rows - 1 - (i / cols);   // Frame 0 oben-links im Sheet (PNG-Zeilen zaehlen von unten)
                var readable = MakeReadable(textures[i]);
                sheet.SetPixels(cx * cellW, cy * cellH, textures[i].width, textures[i].height, readable.GetPixels());
                if (readable != textures[i]) Object.DestroyImmediate(readable);
            }
            sheet.Apply(false, false);

            TransparentRenderer.SavePng(sheet, outputProjectPath);
            Object.DestroyImmediate(sheet);

            if (deleteFrames)
            {
                foreach (var p in frameProjectPaths) AssetDatabase.DeleteAsset(p);
                AssetDatabase.SaveAssets();
            }

            Debug.Log($"[AssetForge] Sprite-Sheet zusammengesetzt: {outputProjectPath} ({textures.Count} Frames, {cols}x{rows} Grid, Zelle {cellW}x{cellH}px)");
        }

        static Texture2D MakeReadable(Texture2D src)
        {
            if (src.isReadable) return src;
            var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(src, rt);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var copy = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
            copy.Apply(false, false);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            return copy;
        }
    }
}
