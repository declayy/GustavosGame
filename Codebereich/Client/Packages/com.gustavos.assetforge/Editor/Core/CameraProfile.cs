using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>Kamera-Perspektive als Daten, nicht Code — neue Blickwinkel sind ein neuer Enum-Wert/Preset,
    /// kein Sonderfall im Renderer.</summary>
    public enum Perspective { Isometric, TopDown, Side, ThreeQuarter, FlatUI, Custom }

    [System.Serializable]
    public struct CameraProfile
    {
        public Perspective Kind;
        /// <summary>Blickrichtung als Euler-Winkel (Grad).</summary>
        public Vector3 Euler;
        public bool Orthographic;
        /// <summary>Kameraabstand vom Bounds-Zentrum – bestimmt nur Clipping-Planes (Ortho braucht keine exakte Distanz).</summary>
        public float Distance;

        public static CameraProfile Isometric() => new CameraProfile
        { Kind = Perspective.Isometric, Euler = new Vector3(30f, -45f, 0f), Orthographic = true, Distance = 30f };

        public static CameraProfile TopDown() => new CameraProfile
        { Kind = Perspective.TopDown, Euler = new Vector3(90f, 0f, 0f), Orthographic = true, Distance = 30f };

        public static CameraProfile Side() => new CameraProfile
        { Kind = Perspective.Side, Euler = new Vector3(0f, 0f, 0f), Orthographic = true, Distance = 30f };

        public static CameraProfile ThreeQuarter() => new CameraProfile
        { Kind = Perspective.ThreeQuarter, Euler = new Vector3(18f, -30f, 0f), Orthographic = true, Distance = 30f };

        /// <summary>Kamera frontal auf eine duenne, flach beleuchtete Buehne – fuer UI-Chrome/Icons, aber dieselbe
        /// Look-Engine (Licht/Material) wie 3D-Koerper, damit UI und Welt wie EIN Spiel wirken.</summary>
        public static CameraProfile FlatUI() => new CameraProfile
        { Kind = Perspective.FlatUI, Euler = new Vector3(0f, 0f, 0f), Orthographic = true, Distance = 10f };

        public static CameraProfile Custom(Vector3 euler, float distance = 30f) => new CameraProfile
        { Kind = Perspective.Custom, Euler = euler, Orthographic = true, Distance = distance };
    }
}
