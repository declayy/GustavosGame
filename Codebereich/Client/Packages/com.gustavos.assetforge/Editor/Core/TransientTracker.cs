using System.Collections.Generic;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Sammelt pro Bake-Job neu erzeugte, NICHT von MaterialLibrary gecachte Material-Instanzen (z. B. Glow-Klone,
    /// Verwitterungs-Flecken), damit sie nach dem Rendern explizit zerstoert werden koennen. HideAndDontSave-
    /// Objekte werden von Unity sonst NICHT automatisch aufgeraeumt (auch nicht beim Schliessen einer Preview-
    /// Szene) — ueber viele Bake-Jobs haetten sie unbegrenzt GPU-Ressourcen angehaeuft (Ursache eines
    /// D3D12-Absturzes im ersten Test-Bake dieser Session).
    /// </summary>
    public static class TransientTracker
    {
        static readonly List<Object> _current = new List<Object>();

        public static void Track(Object o) { if (o != null) _current.Add(o); }

        public static void ReleaseAll()
        {
            foreach (var o in _current) if (o != null) Object.DestroyImmediate(o);
            _current.Clear();
        }
    }
}
