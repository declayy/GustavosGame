using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Gustavos.AssetForge
{
    /// <summary>Findet alle IAssetRecipe-Implementierungen ueber alle geladenen Assemblies (Paket + Host-Projekt).
    /// Das ist der Mechanismus, der neue Kategorien ohne Kernaenderung andocken laesst.</summary>
    public static class RecipeRegistry
    {
        public static List<IAssetRecipe> All()
        {
            var list = new List<IAssetRecipe>();
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try { types = asm.GetTypes(); }
                catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }
                catch { continue; }

                foreach (var t in types)
                {
                    if (t == null || t.IsAbstract || t.IsInterface) continue;
                    if (!typeof(IAssetRecipe).IsAssignableFrom(t)) continue;
                    if (t.GetConstructor(Type.EmptyTypes) == null) continue;
                    try { list.Add((IAssetRecipe)Activator.CreateInstance(t)); }
                    catch (Exception ex) { UnityEngine.Debug.LogWarning($"[AssetForge] Rezept '{t.Name}' konnte nicht erzeugt werden: {ex.Message}"); }
                }
            }
            return list.OrderBy(r => r.Category, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public static IAssetRecipe Find(string category) =>
            All().FirstOrDefault(r => string.Equals(r.Category, category, StringComparison.OrdinalIgnoreCase));
    }
}
