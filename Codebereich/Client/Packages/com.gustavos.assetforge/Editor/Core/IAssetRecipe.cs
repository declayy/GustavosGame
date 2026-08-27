using System.Collections.Generic;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Plugin-Schnittstelle fuer eine Asset-Kategorie. Der Kern (RecipeRegistry/Runner/Renderer) kennt nur
    /// dieses Interface, nie eine konkrete Kategorie. Neue Kategorie = neue Klasse, die das hier implementiert
    /// und im Spielprojekt liegt (nicht im Paket) — taucht per Reflection automatisch in Fenster/Batch auf.
    /// </summary>
    public interface IAssetRecipe
    {
        string Category { get; }
        /// <summary>Blickwinkel fuer alle Jobs dieser Kategorie.</summary>
        CameraProfile Camera { get; }
        IEnumerable<AssetJob> EnumerateJobs();
        /// <summary>Baut die Geometrie fuer einen Job unter root. Materialien IMMER ueber die uebergebene
        /// MaterialLibrary beziehen (nie eigene Materialien erzeugen) — das ist der Konsistenz-Garant.</summary>
        void Build(GameObject root, AssetJob job, MaterialLibrary materials, StyleConfig style);
    }
}
