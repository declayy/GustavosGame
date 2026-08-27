using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Organische Verformung von Primitiv-Meshes in Code (Taper/Bend/Smooth) — macht aus Kapseln/Kugeln
    /// Torsi/Gliedmassen/Koepfe, ohne externes Sculpting-Tool. Antwort auf Kategorien wie Charaktere/Tiere/
    /// organische Requisiten, die der kantige Architektur-PartKit nicht abdeckt (siehe Plan: Tripo3D-Breite,
    /// rein prozedural statt an einen KI-Cloud-Dienst angebunden).
    /// </summary>
    public static class OrganicKit
    {
        public static GameObject Capsule(GameObject parent, Vector3 localPos, Vector3 size, Material mat, string name = "Capsule")
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Object.DestroyImmediate(p.GetComponent<Collider>());
            p.name = name;
            p.transform.SetParent(parent.transform, false);
            p.transform.localPosition = localPos;
            p.transform.localScale = size;
            p.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return p;
        }

        /// <summary>Klont das Mesh (WICHTIG: sonst wird Unitys geteiltes Primitiv-Mesh dauerhaft fuer die ganze
        /// Editor-Session veraendert) und gibt es zur Verformung frei.</summary>
        static Mesh Editable(GameObject go)
        {
            var mf = go.GetComponent<MeshFilter>();
            var mesh = Object.Instantiate(mf.sharedMesh);
            mf.sharedMesh = mesh;
            return mesh;
        }

        /// <summary>Verjuengt entlang der lokalen Y-Achse: unten Faktor 1, oben Faktor `topScale` (z. B. 0.3 fuer
        /// einen kegelartigen Turm/eine Gliedmasse, 1.3 fuer breiter werdende Schultern).</summary>
        public static void Taper(GameObject go, float topScale)
        {
            var mesh = Editable(go);
            var v = mesh.vertices;
            float minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < v.Length; i++) { minY = Mathf.Min(minY, v[i].y); maxY = Mathf.Max(maxY, v[i].y); }
            float span = Mathf.Max(0.0001f, maxY - minY);
            for (int i = 0; i < v.Length; i++)
            {
                float t = (v[i].y - minY) / span;
                float s = Mathf.Lerp(1f, topScale, t);
                v[i] = new Vector3(v[i].x * s, v[i].y, v[i].z * s);
            }
            mesh.vertices = v; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        }

        /// <summary>Biegt um die lokale X-Achse (z. B. Arm-/Beinbeuge, gebeugte Haltung), Winkel waechst linear
        /// von der Basis zur Spitze.</summary>
        public static void Bend(GameObject go, float angleDeg)
        {
            if (Mathf.Abs(angleDeg) < 0.01f) return;
            var mesh = Editable(go);
            var v = mesh.vertices;
            float minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < v.Length; i++) { minY = Mathf.Min(minY, v[i].y); maxY = Mathf.Max(maxY, v[i].y); }
            float span = Mathf.Max(0.0001f, maxY - minY);
            float totalRad = angleDeg * Mathf.Deg2Rad;
            for (int i = 0; i < v.Length; i++)
            {
                float t = (v[i].y - minY) / span;
                float a = totalRad * t;
                float y = v[i].y - minY;
                float cy = y * Mathf.Cos(a) - v[i].z * Mathf.Sin(a);
                float cz = y * Mathf.Sin(a) + v[i].z * Mathf.Cos(a);
                v[i] = new Vector3(v[i].x, minY + cy, cz);
            }
            mesh.vertices = v; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        }

        /// <summary>Einfaches, leichtes Glaetten Richtung Mesh-Zentrum — mildert Boxigkeit nach einer Deformation,
        /// macht Silhouetten organischer.</summary>
        public static void Smooth(GameObject go, float amount = 0.15f)
        {
            var mesh = Editable(go);
            var v = mesh.vertices;
            Vector3 center = Vector3.zero;
            for (int i = 0; i < v.Length; i++) center += v[i];
            center /= Mathf.Max(1, v.Length);
            for (int i = 0; i < v.Length; i++)
                v[i] = Vector3.Lerp(v[i], center, amount * 0.08f);
            mesh.vertices = v; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        }

        /// <summary>Einfaches Ketten-Rig als Kapsel-Ansammlung: Kopf-Torso-2 Beine-2 Arme. Chibi-Proportion
        /// (grosser Kopf, kompakter Koerper) — gute Lesbarkeit bei kleiner Darstellung, wie in mobilen
        /// Strategiespielen ueblich.</summary>
        public struct Rig { public GameObject Head, Torso, ArmL, ArmR, LegL, LegR; }

        public static Rig ChibiRig(GameObject root, Material skin, Material cloth, float scale, int seed)
        {
            var rng = new System.Random(seed);
            var rig = new Rig();
            float legH = 0.34f * scale, torsoH = 0.32f * scale, headR = 0.17f * scale;

            rig.LegL = Capsule(root, new Vector3(-0.09f * scale, legH * 0.5f, 0), new Vector3(0.11f * scale, legH * 0.5f, 0.11f * scale), cloth, "LegL");
            rig.LegR = Capsule(root, new Vector3(0.09f * scale, legH * 0.5f, 0), new Vector3(0.11f * scale, legH * 0.5f, 0.11f * scale), cloth, "LegR");
            Taper(rig.LegL, 0.85f); Taper(rig.LegR, 0.85f);

            rig.Torso = Capsule(root, new Vector3(0, legH + torsoH * 0.5f, 0), new Vector3(0.22f * scale, torsoH * 0.5f, 0.16f * scale), cloth, "Torso");
            Taper(rig.Torso, 1.25f);   // breitere Schultern -> heroische/chibi Proportion statt Kapsel-Lutscher-Form
            Smooth(rig.Torso, 0.4f);

            float armY = legH + torsoH * 0.78f;
            rig.ArmL = Capsule(root, new Vector3(-0.20f * scale, armY, 0), new Vector3(0.08f * scale, 0.16f * scale, 0.08f * scale), cloth, "ArmL");
            rig.ArmR = Capsule(root, new Vector3(0.20f * scale, armY, 0), new Vector3(0.08f * scale, 0.16f * scale, 0.08f * scale), cloth, "ArmR");
            Bend(rig.ArmL, 8f + (float)rng.NextDouble() * 10f);
            Bend(rig.ArmR, -8f - (float)rng.NextDouble() * 10f);

            rig.Head = PartKit.Sphere(root, new Vector3(0, legH + torsoH + headR * 0.85f, 0), Vector3.one * headR * 2f, skin, "Head");
            Smooth(rig.Head, 0.15f);

            return rig;
        }
    }
}
