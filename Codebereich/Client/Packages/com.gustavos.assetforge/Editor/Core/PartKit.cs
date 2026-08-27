using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Wiederverwendbare prozedurale Bausteine — die "kleine-Kit-viele-Gebaeude"-Bibliothek (siehe Plan-Recherche:
    /// ~6 Grundformen -> 60+ unterscheidbare Gebaeude ueber Material-Tausch/Dach-Varianten/Prop-Overlays).
    /// Verallgemeinert aus Base3D.Part/PartG/Glow, aber self-contained (keine Base3D-Abhaengigkeit) und ueber
    /// MaterialLibrary statt roher Farben. Bedient Architektur; siehe OrganicKit fuer Charaktere/Kreaturen.
    /// </summary>
    public static class PartKit
    {
        public static GameObject Box(GameObject parent, Vector3 localPos, Vector3 size, Material mat, string name = "Box")
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(p.GetComponent<Collider>());
            p.name = name;
            p.transform.SetParent(parent.transform, false);
            p.transform.localPosition = localPos;
            p.transform.localScale = size;
            p.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return p;
        }

        public static GameObject Cylinder(GameObject parent, Vector3 localPos, Vector3 size, Material mat, string name = "Cylinder")
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(p.GetComponent<Collider>());
            p.name = name;
            p.transform.SetParent(parent.transform, false);
            p.transform.localPosition = localPos;
            p.transform.localScale = size;
            p.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return p;
        }

        public static GameObject Sphere(GameObject parent, Vector3 localPos, Vector3 size, Material mat, string name = "Sphere")
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(p.GetComponent<Collider>());
            p.name = name;
            p.transform.SetParent(parent.transform, false);
            p.transform.localPosition = localPos;
            p.transform.localScale = size;
            p.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return p;
        }

        /// <summary>Echter Kegel (kein Behelf aus gestuften Zylindern) — Basis Y=0, Spitze Y=1 vor Skalierung.
        /// Erzeugt ein NEUES Mesh pro Aufruf (anders als die eingebauten Primitive oben, die Unitys geteiltes
        /// Standard-Mesh nutzen) -> muss ueber TransientTracker freigegeben werden, siehe ProceduralMeshKit.</summary>
        public static GameObject Cone(GameObject parent, Vector3 localPos, Vector3 size, Material mat, string name = "Cone")
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
            var mesh = ProceduralMeshKit.Cone();
            TransientTracker.Track(mesh);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        /// <summary>Echter Torus/Ring (Raeder, Rohrschellen, Deko-Ringe) — liegt flach in der lokalen XZ-Ebene,
        /// Gesamtdurchmesser 1 vor Skalierung. Ebenfalls ein frisches Mesh pro Aufruf, siehe Cone-Kommentar.</summary>
        public static GameObject Torus(GameObject parent, Vector3 localPos, Vector3 size, Material mat, string name = "Torus")
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
            var mesh = ProceduralMeshKit.Torus();
            TransientTracker.Track(mesh);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        /// <summary>Emissives Leucht-Teil (Fenster, Signale, Glut). Farbe geht ueber 1.0 Intensitaet, damit das
        /// Spiel es spaeter per Bloom aufleuchten lassen kann — der Bake selbst rendert bewusst OHNE Bloom
        /// (siehe TransparentRenderer-Kommentar). Fuer viele GLEICH leuchtende Teile (z. B. alle Fenster einer
        /// Etage) lieber EINMAL GlowMaterial() bauen und die Referenz mehrfach zuweisen statt Glow() pro Teil
        /// aufzurufen — jeder Glow()-Aufruf erzeugt einen eigenen Material-Klon, viele kleine Klone pro Job
        /// haben den Garbage-Durchsatz beim Backen einmal so weit erhoeht, dass er der periodischen Freigabe
        /// davongelaufen ist (Out-of-Memory nach ~130 statt 140 Jobs, siehe Roadmap).</summary>
        public static GameObject Glow(GameObject part, Color color, float intensity)
        {
            var mr = part.GetComponent<MeshRenderer>();
            mr.sharedMaterial = GlowMaterial(mr.sharedMaterial, color, intensity);
            return part;
        }

        public static Material GlowMaterial(Material baseMat, Color color, float intensity)
        {
            var mat = new Material(baseMat) { hideFlags = HideFlags.HideAndDontSave };
            TransientTracker.Track(mat);   // per-Job-Klon, kein MaterialLibrary-Cache-Eintrag -> muss nach dem Bake weg
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;

            // Hue-erhaltendes Clamp: color*intensity wuerde im LDR-Bake sonst kanalweise hart auf Weiss
            // abschneiden (z. B. warmes Fenstergelb -> reines Weiss, beobachtet im ersten Test-Bake). Stattdessen
            // gleichmaessig auf den hellsten Kanal=1 normieren, damit der Farbton erhalten bleibt. Das Spiel legt
            // spaeter sein eigenes Bloom ueber helle Pixel (siehe TransparentRenderer-Kommentar) -- die
            // Grundhelligkeit hier reicht als Ausloeser, das Bake selbst bleibt bewusst ungebloomt.
            Color raw = color * intensity;
            float peak = Mathf.Max(raw.r, Mathf.Max(raw.g, raw.b));
            Color emissive = peak > 1f ? new Color(raw.r / peak, raw.g / peak, raw.b / peak, raw.a) : raw;

            // Albedo abgedunkelt, gestaffelt nach Intensitaet: bei hoher Intensitaet (>1, die Emission dominiert
            // und wuerde sonst ausbrennen) addiert das direkte Szenenlicht sonst zusaetzliche Lichtanteile auf die
            // Oberflaeche drauf und verschiebt den finalen Pixel kanalweise weiter (beobachtet: orange
            // Schlotkappen kippten unter Vollicht nach Gelb, obwohl die Emissionsfarbe selbst korrekt war).
            // Bei niedriger Intensitaet (<=1, z. B. gedimmte Fenster/dezente Muenzen-Akzente) ist das kein Problem
            // -- dort voll abzudunkeln machte das Ergebnis nur unnoetig blass.
            float albedoScale = intensity <= 1f ? 0.6f : Mathf.Lerp(0.6f, 0.06f, Mathf.Clamp01((intensity - 1f) / 3f));
            Color dimAlbedo = color * albedoScale;
            if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emissive);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", dimAlbedo);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", dimAlbedo);
            return mat;
        }

        // ── Sockel / Kontakt-"AO" ────────────────────────────────────────────────
        /// <summary>Dunkles Sockelband am Boden — fungiert als gebaute Kontaktschatten-Andeutung zwischen
        /// Gebaeude und Untergrund (Ersatz fuer Echtzeit-SSAO, robust und ohne Renderer-Feature-Abhaengigkeit).</summary>
        public static void ContactBase(GameObject root, float w, float d, Material darkMat)
            => Box(root, new Vector3(0, 0.12f, 0), new Vector3(w + 0.06f, 0.24f, d + 0.06f), darkMat, "ContactBase");

        public static void Pilasters(GameObject root, float w, float d, float h, float yCenter, Material mat)
        {
            float px = w / 2f - 0.04f, pz = d / 2f - 0.04f;
            foreach (var s in new[] { new Vector2(px, pz), new Vector2(-px, pz), new Vector2(px, -pz), new Vector2(-px, -pz) })
                Box(root, new Vector3(s.x, yCenter, s.y), new Vector3(0.12f, h, 0.12f), mat, "Pilaster");
        }

        static readonly Shader LitShaderRef = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        /// <summary>Baut EIN Glow-Material fuer einen ganzen Aufruf (z. B. eine Etage) statt eines pro Fenster --
        /// viele einzelne Glow()-Klone pro Job (bis zu 8 pro Etage x 11 Etagen) haben den Garbage-Durchsatz beim
        /// Backen zu stark erhoeht (Out-of-Memory nach ~130 statt 140 Jobs, siehe Roadmap-Eintrag dazu).</summary>
        static Material SharedGlowMat(Color glowColor, float intensity)
            => GlowMaterial(new Material(LitShaderRef), glowColor, intensity);

        /// <summary>Umlaufendes Fensterband auf allen vier Seiten in Hoehe y — ein Aufruf pro Stockwerk.</summary>
        public static void WindowBand(GameObject root, float w, float d, float y, Color glowColor, float intensity)
        {
            float bw = w * 0.78f, bd = d * 0.78f, t = 0.14f, pr = 0.03f, thin = 0.03f;
            var glowMat = SharedGlowMat(glowColor, intensity);
            Box(root, new Vector3(0, y, d / 2f + pr), new Vector3(bw, t, thin), glowMat, "Window");
            Box(root, new Vector3(0, y, -d / 2f - pr), new Vector3(bw, t, thin), glowMat, "Window");
            Box(root, new Vector3(w / 2f + pr, y, 0), new Vector3(thin, t, bd), glowMat, "Window");
            Box(root, new Vector3(-w / 2f - pr, y, 0), new Vector3(thin, t, bd), glowMat, "Window");
        }

        /// <summary>Zwei kuerzere Fenster-Segmente mit Luecke dazwischen statt einem durchgehenden Band —
        /// wirkt buerohafter/gegliederter. Echte strukturelle Alternative fuer VariationKit-Auswahl, nicht nur
        /// Farbe/Groesse wie bei WindowBand.</summary>
        public static void WindowSegments(GameObject root, float w, float d, float y, Color glowColor, float intensity)
        {
            float t = 0.14f, pr = 0.03f, thin = 0.03f;
            var glowMat = SharedGlowMat(glowColor, intensity);

            float segW = w * 0.30f, gapW = w * 0.16f;
            foreach (float sx in new[] { -(segW * 0.5f + gapW * 0.5f), (segW * 0.5f + gapW * 0.5f) })
            {
                Box(root, new Vector3(sx, y, d / 2f + pr), new Vector3(segW, t, thin), glowMat, "WindowSeg");
                Box(root, new Vector3(sx, y, -d / 2f - pr), new Vector3(segW, t, thin), glowMat, "WindowSeg");
            }
            float segD = d * 0.30f, gapD = d * 0.16f;
            foreach (float sz in new[] { -(segD * 0.5f + gapD * 0.5f), (segD * 0.5f + gapD * 0.5f) })
            {
                Box(root, new Vector3(w / 2f + pr, y, sz), new Vector3(thin, t, segD), glowMat, "WindowSeg");
                Box(root, new Vector3(-w / 2f - pr, y, sz), new Vector3(thin, t, segD), glowMat, "WindowSeg");
            }
        }

        /// <summary>Runde Bullaugen-Fenster statt Band — wirkt kompakter/industrieller. Zweite strukturelle
        /// Alternative fuer VariationKit-Auswahl.</summary>
        public static void WindowPortholes(GameObject root, float w, float d, float y, Color glowColor, float intensity)
        {
            float r = Mathf.Min(w, d) * 0.1f, pr = 0.03f;
            var glowMat = SharedGlowMat(glowColor, intensity);

            foreach (float sx in new[] { -w * 0.22f, w * 0.22f })
            {
                var a = Cylinder(root, new Vector3(sx, y, d / 2f + pr), new Vector3(r, 0.02f, r), glowMat, "Porthole");
                a.transform.localRotation = Quaternion.Euler(90, 0, 0);
                var b = Cylinder(root, new Vector3(sx, y, -d / 2f - pr), new Vector3(r, 0.02f, r), glowMat, "Porthole");
                b.transform.localRotation = Quaternion.Euler(90, 0, 0);
            }
            foreach (float sz in new[] { -d * 0.22f, d * 0.22f })
            {
                var a = Cylinder(root, new Vector3(w / 2f + pr, y, sz), new Vector3(r, 0.02f, r), glowMat, "Porthole");
                a.transform.localRotation = Quaternion.Euler(0, 0, 90);
                var b = Cylinder(root, new Vector3(-w / 2f - pr, y, sz), new Vector3(r, 0.02f, r), glowMat, "Porthole");
                b.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
        }

        public static void Entrance(GameObject root, float w, float d, Material darkMat, Material trimMat)
        {
            Box(root, new Vector3(0, 0.45f, d / 2f + 0.02f), new Vector3(Mathf.Min(0.9f, w * 0.35f), 0.7f, 0.06f), darkMat, "Entrance");
            Box(root, new Vector3(0, 0.82f, d / 2f + 0.03f), new Vector3(Mathf.Min(1.0f, w * 0.4f), 0.1f, 0.08f), trimMat, "EntranceLintel");
        }

        // ── Dach-Module ──────────────────────────────────────────────────────────
        public static void RoofFlat(GameObject root, float top, float w, float d, Material mat, float overhang = 0.14f)
            => Box(root, new Vector3(0, top + 0.07f, 0), new Vector3(w + overhang, 0.16f, d + overhang), mat, "RoofFlat");

        public static void RoofGabled(GameObject root, float top, float w, float d, Material mat, int seed)
        {
            float ridgeH = 0.4f + (seed % 5) * 0.03f;
            var a = Box(root, new Vector3(-w * 0.24f, top + ridgeH * 0.5f, 0), new Vector3(w * 0.58f, ridgeH, d + 0.1f), mat, "RoofGableA");
            a.transform.localRotation = Quaternion.Euler(0, 0, 22f);
            var b = Box(root, new Vector3(w * 0.24f, top + ridgeH * 0.5f, 0), new Vector3(w * 0.58f, ridgeH, d + 0.1f), mat, "RoofGableB");
            b.transform.localRotation = Quaternion.Euler(0, 0, -22f);
        }

        public static void RoofDome(GameObject root, float top, float w, float d, Material mat)
            => Sphere(root, new Vector3(0, top + w * 0.2f, 0), new Vector3(w * 0.62f, w * 0.5f, d * 0.62f), mat, "RoofDome");

        /// <summary>Gestufte Turmspitze — Ersatz fuer einen echten Kegel (Primitive kennen kein Verjuengen ohne
        /// Mesh-Deform; siehe OrganicKit.Taper fuer echte Kegel/Verjuengung bei organischen Formen).</summary>
        /// <summary>Echte Turmspitze -- fruehere Fassung stufte 4 schrumpfende Zylinder uebereinander, weil
        /// es noch keinen echten Kegel gab (siehe ProceduralMeshKit). Jetzt ein einziges saubere Kegel-Mesh.</summary>
        public static void RoofSpire(GameObject root, float top, float baseRadius, Material mat)
            => Cone(root, new Vector3(0, top + 0.05f, 0), new Vector3(baseRadius, 0.9f, baseRadius), mat, "RoofSpire");

        public static void RoofLean(GameObject root, float top, float w, float d, Material mat)
        {
            var r = Box(root, new Vector3(0, top + 0.18f, 0), new Vector3(w + 0.1f, 0.14f, d + 0.1f), mat, "RoofLean");
            r.transform.localRotation = Quaternion.Euler(9f, 0, 0);
        }

        // ── Prop-Attachments (Dachaufbauten/Details) ──────────────────────────────
        public static GameObject Antenna(GameObject root, Vector3 pos, float height, Material mat)
            => Cylinder(root, pos + Vector3.up * height * 0.5f, new Vector3(0.03f, height * 0.5f, 0.03f), mat, "Antenna");

        public static GameObject Flag(GameObject root, Vector3 mastBase, float mastH, float flagW, Material mastMat, Material clothMat)
        {
            Cylinder(root, mastBase + Vector3.up * mastH * 0.5f, new Vector3(0.035f, mastH * 0.5f, 0.035f), mastMat, "FlagMast");
            return Box(root, mastBase + new Vector3(flagW * 0.55f, mastH * 0.82f, 0), new Vector3(flagW, mastH * 0.22f, 0.02f), clothMat, "FlagCloth");
        }

        public static void Sandbags(GameObject root, float w, float baseY, Material mat)
        {
            for (int i = 0; i < Mathf.Max(1, Mathf.RoundToInt(w / 0.35f)); i++)
                Sphere(root, new Vector3(-w / 2f + 0.18f + i * 0.35f, baseY + 0.06f, 0), new Vector3(0.24f, 0.12f, 0.16f), mat, "Sandbag");
        }

        public static GameObject Barrel(GameObject root, Vector3 pos, Material mat)
            => Cylinder(root, pos + Vector3.up * 0.16f, new Vector3(0.14f, 0.16f, 0.14f), mat, "Barrel");

        public static GameObject Crate(GameObject root, Vector3 pos, Material mat)
            => Box(root, pos + Vector3.up * 0.12f, new Vector3(0.22f, 0.24f, 0.22f), mat, "Crate");
    }
}
