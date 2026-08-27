using UnityEngine;

namespace GustavosGame.Client
{
    /// <summary>Anklickbares Objekt auf der 3D-Weltkarte (Basis, NPC-Lager, Zombie-Nest, Ressourcenfeld).</summary>
    public class WorldNode : MonoBehaviour
    {
        public enum Kind { YourBase, Npc, Zombie, Resource, Player }
        public Kind Type;
        public int Level;
        public int ResType;   // bei Ressourcenfeld: 0 Nahrung, 1 Material, 2 Stahl, 3 Treibstoff
        public string Label;
        public string UserId;
        public string NodeId;
        public long Power;
        public long Remaining;
        public bool Available;
        public Vector3 Anchor;      // Weltposition für den Typ-Namen (über dem Spot)
        public Vector3 FlagAnchor;  // Weltposition der Eck-Flagge (dort steht das Level/Tier)
    }
}
