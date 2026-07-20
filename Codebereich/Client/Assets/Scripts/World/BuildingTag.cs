using UnityEngine;

namespace GustavosGame.Client
{
    /// <summary>Markiert ein Gebäude in der Welt mit Typ + Footprint – für Auswahl/Antippen.</summary>
    public class BuildingTag : MonoBehaviour
    {
        public string Type;
        public int I, J, W, H;
        public int Level = 1;
        public int MaxLevel = 30;
        public int Rot;             // Ausrichtung 0..3 (× 90°)
        public int ServerId = -1;   // Index im Server-State (für RPCs); -1 = lokal/offline
        public long FinishUnix;     // >0 = baut gerade, Fertigstellung in UTC-Sekunden
        public int BuildSeconds;    // Gesamtdauer des laufenden Baus (für Fortschrittsbalken)
        public Vector3 FlagAnchor;  // Weltposition der Level-Flagge (Ecke) für das Level-Chip
        public GameObject Visual;   // aktuelles Modell (wird bei Upgrade/Drehen neu gebaut)
    }
}
