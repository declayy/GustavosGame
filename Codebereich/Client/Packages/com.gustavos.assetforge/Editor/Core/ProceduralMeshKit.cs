using System.Collections.Generic;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Echte prozedurale Meshes fuer Formen, die Unity NICHT eingebaut liefert (nur Cube/Sphere/Cylinder/
    /// Capsule/Plane/Quad existieren als CreatePrimitive). Antwort auf "der Baukasten muss breiter werden":
    /// bisher wurde ein Kegel z. B. mit 4 gestuften, schrumpfenden Zylindern nur ANGEDEUTET (siehe alte
    /// PartKit.RoofSpire) — das hier ist ein RICHTIGER Kegel/Torus, kein Behelf.
    /// Jedes erzeugte Mesh ist eine neue Instanz (nicht wie die eingebauten Primitive geteilt) und muss darum
    /// wie jedes andere per-Job-Objekt ueber TransientTracker freigegeben werden (siehe PartKit.Cone/Torus).
    /// </summary>
    public static class ProceduralMeshKit
    {
        /// <summary>Kegel, Basis bei Y=0 (Radius 0.5, liegt in der XZ-Ebene), Spitze bei Y=1 — passt zur
        /// gleichen "Einheitsgroesse skaliert per transform.localScale"-Konvention wie die eingebauten Primitive.</summary>
        public static Mesh Cone(int segments = 16)
        {
            var verts = new List<Vector3>(segments + 3);
            var uvs = new List<Vector2>(segments + 3);
            var tris = new List<int>(segments * 6);

            verts.Add(new Vector3(0, 1, 0)); uvs.Add(new Vector2(0.5f, 1f));   // 0: Spitze
            verts.Add(Vector3.zero); uvs.Add(new Vector2(0.5f, 0f));           // 1: Boden-Mittelpunkt

            int ringStart = verts.Count;
            for (int i = 0; i <= segments; i++)
            {
                float a = i / (float)segments * Mathf.PI * 2f;
                verts.Add(new Vector3(Mathf.Cos(a) * 0.5f, 0f, Mathf.Sin(a) * 0.5f));
                uvs.Add(new Vector2(i / (float)segments, 0f));
            }
            for (int i = 0; i < segments; i++)
            {
                int a = ringStart + i, b = ringStart + i + 1;
                tris.Add(0); tris.Add(a); tris.Add(b);   // Mantel
                tris.Add(1); tris.Add(b); tris.Add(a);   // Boden-Kappe (umgekehrte Wicklung, zeigt nach unten)
            }

            var mesh = new Mesh { name = "ProceduralCone" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Torus/Ring um den lokalen Ursprung in der XZ-Ebene, Gesamtdurchmesser 1 (Hauptradius 0.5),
        /// Roehrendicke relativ zum Hauptradius ueber tubeRatio.</summary>
        public static Mesh Torus(int majorSegments = 24, int minorSegments = 10, float tubeRatio = 0.32f)
        {
            float majorR = 0.5f - (tubeRatio * 0.5f * 0.5f);   // Aussenradius bleibt bei 0.5, Mittellinie etwas kleiner
            float minorR = tubeRatio * 0.5f;
            var verts = new List<Vector3>((majorSegments + 1) * (minorSegments + 1));
            var uvs = new List<Vector2>(verts.Capacity);
            var tris = new List<int>(majorSegments * minorSegments * 6);

            for (int i = 0; i <= majorSegments; i++)
            {
                float u = i / (float)majorSegments * Mathf.PI * 2f;
                var center = new Vector3(Mathf.Cos(u) * majorR, 0f, Mathf.Sin(u) * majorR);
                for (int j = 0; j <= minorSegments; j++)
                {
                    float v = j / (float)minorSegments * Mathf.PI * 2f;
                    var normal = new Vector3(Mathf.Cos(u) * Mathf.Cos(v), Mathf.Sin(v), Mathf.Sin(u) * Mathf.Cos(v));
                    verts.Add(center + normal * minorR);
                    uvs.Add(new Vector2(i / (float)majorSegments, j / (float)minorSegments));
                }
            }
            int ring = minorSegments + 1;
            for (int i = 0; i < majorSegments; i++)
                for (int j = 0; j < minorSegments; j++)
                {
                    int a = i * ring + j, b = (i + 1) * ring + j, c = (i + 1) * ring + j + 1, d = i * ring + j + 1;
                    tris.Add(a); tris.Add(b); tris.Add(d);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }

            var mesh = new Mesh { name = "ProceduralTorus" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
