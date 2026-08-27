namespace Gustavos.AssetForge
{
    /// <summary>
    /// Optionales Zusatz-Interface fuer Rezepte, die nach dem Backen ALLER ihrer Jobs noch einen Schritt
    /// brauchen — z. B. Einzel-Frames zu einem Sprite-Sheet zusammensetzen (siehe VfxRecipe/SpriteSheetAssembler
    /// im Spielprojekt). Der Kern ruft das automatisch nach BakeCategory/BakeAll auf, kein manueller Trigger
    /// noetig.
    /// </summary>
    public interface IPostProcessRecipe
    {
        void PostProcess();
    }
}
