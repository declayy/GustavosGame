using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using GLTFast;
using UnityEditor;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Bruecke zur lokalen generativen Pipeline (SDXL -> TripoSR, siehe
    /// AssetForgeGenerative/ASSETFORGE_ROADMAP.md "Generative Pipeline"). Spricht den lokalen
    /// Server unter http://127.0.0.1:8788/generate an (muss vorher per
    /// AssetForgeGenerative/start_server.bat gestartet werden), speichert das zurueckgegebene
    /// .glb unter Assets/Generated/ und importiert es per glTFast in die aktuelle Szene.
    ///
    /// Bewusst GETRENNT von <see cref="PromptQuery"/>/BakeFromPrompt: das dort ist ein
    /// deterministischer Katalog-Abgleich (sofort, kostenlos, immer dasselbe Ergebnis fuer
    /// dieselbe Anfrage). Das hier ist ein echtes generatives KI-Modell (Sekunden bis niedrige
    /// Minuten, jedes Mal ein neues Mesh, kann JEDES beliebige Objekt liefern statt nur die
    /// vorbereiteten Kategorien).
    /// </summary>
    public static class GenerativeBridge
    {
        private const string ServerUrl = "http://127.0.0.1:8788/generate";
        private const string OutputFolder = "Assets/Generated";

        [MenuItem("Tools/AssetForge/Von Prompt GENERIEREN (KI, lokal)")]
        private static void MenuGenerate()
        {
            var r = PropGenerateDialog.Show();
            if (!r.Confirmed || string.IsNullOrWhiteSpace(r.Subject))
                return;

            _ = GenerateAndImportAsync(
                r.Subject, seed: null, style: r.Style,
                targetFaces: r.TargetFaces, quality: "high", candidates: r.Candidates,
                savePrefab: r.SavePrefab, engine: r.Engine);
        }

        [MenuItem("Tools/AssetForge/Gebaeude von Prompt GENERIEREN (KI, lokal)")]
        private static void MenuGenerateBuilding()
        {
            var r = BuildingGenerateDialog.Show();
            if (!r.Confirmed || string.IsNullOrWhiteSpace(r.Subject))
                return;

            if (r.ReplaceGameSprite)
            {
                // Footprint des ZIELTYPS statt eines festen Werts: nur so ist der Massstab
                // identisch zum handgebauten Gegenstueck (BuildingRecipe backt jeden Typ mit
                // FrameWidth = Footprint * 0.9).
                _ = GenerateBuildingAndBakeAsync(
                    r.Subject,
                    footprint: BuildingCatalog.FootprintOf(r.Type),
                    style: r.Style,
                    seed: null,
                    outputNameOverride: BuildingCatalog.SpriteName(r.Type, r.Tier));
            }
            else
            {
                _ = GenerateBuildingAndBakeAsync(r.Subject, footprint: 3f, style: r.Style, seed: null);
            }
        }

        /// <summary>
        /// Generiert ein 3D-Objekt (Requisite) und importiert es in die Szene.
        ///
        /// Standardwerte sind bewusst auf ECHTE SPIELTAUGLICHKEIT gesetzt statt auf "Rohausgabe
        /// des Modells": TripoSR liefert ungefiltert 100k-600k Dreiecke ohne UV-Textur -- fuer
        /// ein Handyspiel unbrauchbar. Deshalb standardmaessig auf <paramref name="targetFaces"/>
        /// reduziert und mit gebackener UV-Textur ("high"), plus Kandidaten-Vorauswahl, die
        /// missratene Bilder (Collage, angeschnittenes Objekt) aussortiert, bevor ueberhaupt
        /// rekonstruiert wird. Wer das Rohmesh will: targetFaces=0, quality="fast".
        /// </summary>
        public static async Task GenerateAndImportAsync(
            string subject, int? seed, string style = "grimiso",
            int targetFaces = 3000, string quality = "high", int candidates = 2,
            bool savePrefab = true, string engine = "triposr")
        {
            // TRELLIS liefert bereits eine UV-Textur und moderate Polygonzahlen (~42k) und
            // ignoriert deshalb quality/texture_resolution. Die Reduktion wuerde seine Textur
            // zerstoeren und wird serverseitig uebersprungen -- hier gar nicht erst mitschicken,
            // damit die Log-Ausgabe nicht faelschlich eine Reduktion verspricht.
            bool trellis = engine == "trellis";
            try
            {
                EditorUtility.DisplayProgressBar("AssetForge KI-Generierung",
                    $"Generiere \"{subject}\" ({candidates} Kandidaten, SDXL + TripoSR) ...", 0.1f);

                byte[] glbBytes = await RequestGlbAsync(
                    subject, seed, style, "object",
                    quality: trellis ? null : quality,
                    targetFaces: (!trellis && targetFaces > 0) ? targetFaces : (int?)null,
                    candidates: candidates,
                    engine: engine);

                EditorUtility.DisplayProgressBar("AssetForge KI-Generierung", "Speichere .glb ...", 0.7f);
                string path = SaveGlb(subject, glbBytes);

                EditorUtility.DisplayProgressBar("AssetForge KI-Generierung", "Importiere per glTFast ...", 0.85f);
                var go = await ImportGlbAsync(path);

                if (savePrefab)
                {
                    // Als Prefab ablegen statt nur als loses Szenenobjekt: erst damit ist das
                    // Ergebnis wiederverwendbar (mehrfach platzierbar, ueberlebt Szenenwechsel)
                    // -- das ist der Unterschied zwischen "Datei erzeugt" und "Asset nutzbar".
                    string prefabDir = "Assets/Generated/Prefabs";
                    if (!Directory.Exists(prefabDir)) Directory.CreateDirectory(prefabDir);
                    string prefabPath = AssetDatabase.GenerateUniqueAssetPath(
                        $"{prefabDir}/{Slugify(subject)}.prefab");
                    PrefabUtility.SaveAsPrefabAssetAndConnect(go, prefabPath, InteractionMode.AutomatedAction);
                    Debug.Log($"[AssetForge] Prefab gespeichert: {prefabPath}");
                }

                Selection.activeGameObject = go;

                EditorUtility.ClearProgressBar();
                Debug.Log($"[AssetForge] Generiert und importiert: {path}");
            }
            catch (HttpRequestException ex)
            {
                EditorUtility.ClearProgressBar();
                EditorUtility.DisplayDialog("AssetForge -- Server nicht erreichbar",
                    "Der lokale Generierungs-Server antwortet nicht unter " + ServerUrl +
                    ".\n\nBitte zuerst AssetForgeGenerative/start_server.bat starten.\n\n" + ex.Message,
                    "OK");
            }
            catch (Exception ex)
            {
                EditorUtility.ClearProgressBar();
                EditorUtility.DisplayDialog("AssetForge -- Generierung fehlgeschlagen", ex.Message, "OK");
                Debug.LogException(ex);
            }
        }

        /// <summary>
        /// Generiert eine Gebaeude-AUSSENHUELLE per KI und backt sie -- ueber genau dieselbe
        /// <see cref="TransparentRenderer"/>-Pipeline, die auch der deterministische
        /// <c>BuildingRecipe</c>-Katalog nutzt -- zu einem Buildings2D-kompatiblen Sprite. Bewusst
        /// KEINE eigene Render-/Skalierungslogik: dieselbe isometrische Kamera (CameraProfile.
        /// Isometric(), Euler 30/-45/0), derselbe StyleConfig-Beleuchtungsaufbau, dasselbe
        /// FrameWidth-Override-Prinzip (Footprint*0.9, siehe BuildingRecipe.cs) sorgen dafuer, dass
        /// ein KI-Gebaeude im fertigen Spiel GENAUSO skaliert neben handgebauten Katalog-Gebaeuden
        /// steht, nicht zufaellig groesser/kleiner wirkt.
        ///
        /// UNGETESTET im echten Editor (kein interaktiver Unity-Zugriff in dieser Sitzung). Frueher
        /// musste <paramref name="yRotationDegrees"/> manuell in 90er-Schritten durchprobiert werden,
        /// falls das Sprite die blanke statt der rekonstruierten Mesh-Seite zeigte. Jetzt automatisch:
        /// wenn <paramref name="yRotationDegrees"/> NICHT gesetzt ist (null, Standard), werden alle
        /// vier 90-Grad-Rotationen gebacken und die mit dem hoechsten "Detail-Score" (Helligkeits-
        /// Varianz innerhalb der Silhouette -- eine blanke/glatte Rueckseite hat kaum Varianz, die
        /// rekonstruierte Seite mit echten Oberflaechendetails deutlich mehr) automatisch gewaehlt.
        /// Manuelle Angabe von <paramref name="yRotationDegrees"/> ueberspringt die Auto-Erkennung
        /// weiterhin (fuer den Fall, dass die Heuristik daneben liegt). Heuristik selbst NICHT im
        /// echten Editor verifiziert -- sollte bei der Prioritaet-1-Verifikation mitgeprueft werden.
        /// </summary>
        public static async Task GenerateBuildingAndBakeAsync(
            string subject, float footprint = 3f, string style = "grimiso", int? seed = null,
            float? yRotationDegrees = null, string outputNameOverride = null)
        {
            GameObject template = null;
            try
            {
                EditorUtility.DisplayProgressBar("AssetForge Gebaeude-KI-Generierung",
                    $"Generiere \"{subject}\" (SDXL + TripoSR, lokal) ...", 0.1f);

                byte[] glbBytes = await RequestGlbAsync(subject, seed, style, "building");

                EditorUtility.DisplayProgressBar("AssetForge Gebaeude-KI-Generierung", "Speichere .glb ...", 0.6f);
                string path = SaveGlb(subject, glbBytes);

                EditorUtility.DisplayProgressBar("AssetForge Gebaeude-KI-Generierung", "Importiere per glTFast ...", 0.7f);
                template = await ImportGlbAsync(path);

                var styleConfig = AssetForgeRunner.LoadStyleByName(MapStyleToPresetName(style));
                float frameWidth = footprint * 0.9f;   // exakt dieselbe Konvention wie BuildingRecipe.EnumerateJobs()

                Texture2D bestTex = BakeBuildingSprite(
                    template, styleConfig, frameWidth, yRotationDegrees, out _, out _);

                EditorUtility.DisplayProgressBar("AssetForge Gebaeude-KI-Generierung", "Speichere Sprite ...", 0.95f);
                // WICHTIG (per Recherche gefunden): Sprites.Building() in Client/Assets/Scripts/World/Sprites.cs
                // scannt NICHT den Buildings2D-Ordner -- es laedt gezielt "<Type>_l<Level>", dann "<Type>_t<Tier>",
                // dann bloss "<Type>" fuer einen Gebaeudetyp, der schon im server-seitigen Katalog existiert
                // (GustavosGame.Nakama/config.ts BUILDINGS-Dict, NICHT Teil dieses Unity-Projekts). Der Standardname
                // "AI_<slug>" passt zu KEINEM dieser drei Muster -- ohne outputNameOverride landet das Sprite hier
                // zwar auf der Platte, ist aber fuer das eigentliche Spiel unsichtbar. Zwei sinnvolle Verwendungen:
                // (a) outputNameOverride = "<ExistingType>_t<Tier>" setzen, um die Optik eines der 14 bestehenden
                //     Gebaeudetypen zu ersetzen (funktioniert sofort, keine weitere Registrierung noetig), oder
                // (b) Standardname als reine Vorschau/Konzeptkunst behandeln -- ein WIRKLICH neuer Gebaeudetyp
                //     braucht zusaetzlich einen Eintrag in config.ts (Kosten/Produktion/Footprint/Freischaltstufe --
                //     echte Spieldesign-Entscheidungen, die diese Pipeline bewusst NICHT selbst erfindet).
                string outName = outputNameOverride ?? ("AI_" + Slugify(subject));
                string outPath = $"Assets/Resources/Buildings2D/{outName}.png";
                TransparentRenderer.SavePng(bestTex, outPath);
                UnityEngine.Object.DestroyImmediate(bestTex);

                EditorUtility.ClearProgressBar();
                Debug.Log($"[AssetForge] Gebaeude generiert und gebacken: {outPath}");
            }
            catch (HttpRequestException ex)
            {
                EditorUtility.ClearProgressBar();
                EditorUtility.DisplayDialog("AssetForge -- Server nicht erreichbar",
                    "Der lokale Generierungs-Server antwortet nicht unter " + ServerUrl +
                    ".\n\nBitte zuerst AssetForgeGenerative/start_server.bat starten.\n\n" + ex.Message,
                    "OK");
            }
            catch (Exception ex)
            {
                EditorUtility.ClearProgressBar();
                EditorUtility.DisplayDialog("AssetForge -- Gebaeude-Generierung fehlgeschlagen", ex.Message, "OK");
                Debug.LogException(ex);
            }
            finally
            {
                if (template != null) UnityEngine.Object.DestroyImmediate(template);
            }
        }

        /// <summary>
        /// Backt das Gebaeude-Sprite aus einem bereits importierten Mesh-Template. Bewusst als
        /// eigene, synchron aufrufbare Methode herausgezogen (statt inline in
        /// <see cref="GenerateBuildingAndBakeAsync"/>): so laesst sich die Rotations-Heuristik
        /// headless im Batchmode testen, OHNE den async HTTP-/glTFast-Pfad -- dessen
        /// await-Fortsetzungen brauchen die Editor-Update-Schleife, die im Batchmode waehrend
        /// eines -executeMethod-Aufrufs nicht laeuft (Blockieren darauf wuerde deadlocken).
        /// Siehe AssetForgeHeadlessTest.cs.
        ///
        /// <paramref name="template"/> wird NICHT veraendert oder zerstoert -- fuer jede
        /// Rotation wird ein Instantiate()-Klon gebacken, weil
        /// <see cref="TransparentRenderer.Capture"/> das uebergebene GameObject beim Schliessen
        /// der Preview-Szene mitzerstoert.
        /// </summary>
        internal static Texture2D BakeBuildingSprite(
            GameObject template, StyleConfig styleConfig, float frameWidth,
            float? yRotationDegrees, out float chosenRotation, out float chosenScore)
        {
            if (yRotationDegrees.HasValue)
            {
                var go = UnityEngine.Object.Instantiate(template);
                go.transform.rotation = Quaternion.Euler(0f, yRotationDegrees.Value, 0f);
                chosenRotation = yRotationDegrees.Value;
                var single = TransparentRenderer.Capture(go, CameraProfile.Isometric(), styleConfig, frameWidthOverride: frameWidth);
                chosenScore = ComputeDetailScore(single);
                return single;
            }

            Texture2D bestTex = null;
            float bestScore = float.NegativeInfinity;
            float bestRotation = 0f;
            float[] candidates = { 0f, 90f, 180f, 270f };
            for (int i = 0; i < candidates.Length; i++)
            {
                EditorUtility.DisplayProgressBar("AssetForge Gebaeude-KI-Generierung",
                    $"Backe Sprite (probiere Rotation {candidates[i]:0}°) ...", 0.7f + 0.2f * i / candidates.Length);
                var go = UnityEngine.Object.Instantiate(template);
                go.transform.rotation = Quaternion.Euler(0f, candidates[i], 0f);
                var tex = TransparentRenderer.Capture(go, CameraProfile.Isometric(), styleConfig, frameWidthOverride: frameWidth);
                float score = ComputeDetailScore(tex);
                Debug.Log($"[AssetForge] Rotation {candidates[i]:0}° -> Detail-Score {score:0.000000}");
                if (score > bestScore)
                {
                    if (bestTex != null) UnityEngine.Object.DestroyImmediate(bestTex);
                    bestScore = score;
                    bestRotation = candidates[i];
                    bestTex = tex;
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(tex);
                }
            }
            Debug.Log($"[AssetForge] Beste Gebaeude-Rotation automatisch erkannt: {bestRotation:0}° (Detail-Score {bestScore:0.000000}).");
            chosenRotation = bestRotation;
            chosenScore = bestScore;
            return bestTex;
        }

        /// <summary>
        /// "Wie viel Oberflaechendetail ist sichtbar"-Heuristik: mittlere lokale Helligkeits-
        /// aenderung zwischen benachbarten Pixeln (Gradientenenergie) INNERHALB der Silhouette.
        /// Eine blanke/glatte Rueckseite des rekonstruierten Meshes ergibt fast ueberall
        /// Nachbardifferenz ~0, eine gut rekonstruierte Seite mit echten Details (Kanten,
        /// Vorspruenge, Fenster, Verwitterung aus der KI-Textur) dagegen viele kleine Spruenge.
        ///
        /// Ersetzt bewusst die urspruengliche globale Helligkeits-VARIANZ: der headless
        /// Selbsttest (AssetForgeHeadlessTest.cs) hat gezeigt, dass die Varianz vom
        /// Gesamt-Shading der grossen glatten Flaechen dominiert wird (Oberseite hell,
        /// Seitenflaechen unterschiedlich dunkel) und das eigentliche Detail kaum ins Gewicht
        /// faellt -- eine nachweislich detailreiche Ansicht bekam dort einen NIEDRIGEREN Wert
        /// als eine voellig blanke. Nachbardifferenzen sind gegen solches grossflaechiges
        /// Shading unempfindlich und messen wirklich Detail.
        ///
        /// Nur Paare, bei denen BEIDE Pixel in der Silhouette liegen, zaehlen -- sonst wuerde
        /// die harte Aussenkante gegen den transparenten Hintergrund das Ergebnis dominieren
        /// (und damit eher die Silhouettengroesse als das Detail messen).
        ///
        /// Kein Ersatz fuer eine echte visuelle Pruefung, aber ein brauchbarer automatischer
        /// Filter, um die offensichtlich schlechteste(n) von vier Rotationen auszuschliessen.
        /// </summary>
        private static float ComputeDetailScore(Texture2D tex)
        {
            int w = tex.width, h = tex.height;
            var pixels = tex.GetPixels32();

            float Luma(int idx)
            {
                var p = pixels[idx];
                return (0.299f * p.r + 0.587f * p.g + 0.114f * p.b) / 255f;
            }
            bool Inside(int idx) => pixels[idx].a >= 16;

            double sumAbsDiff = 0;
            long pairs = 0;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    if (!Inside(i)) continue;
                    if (x + 1 < w)
                    {
                        int r = i + 1;
                        if (Inside(r)) { sumAbsDiff += Mathf.Abs(Luma(i) - Luma(r)); pairs++; }
                    }
                    if (y + 1 < h)
                    {
                        int d = i + w;
                        if (Inside(d)) { sumAbsDiff += Mathf.Abs(Luma(i) - Luma(d)); pairs++; }
                    }
                }
            }
            if (pairs == 0) return 0f;
            return (float)(sumAbsDiff / pairs);
        }

        /// <summary>Bildet die freien sdxl_worker.py-Style-Strings ("grimiso", oder beliebiger Text wie
        /// "voxel Minecraft ...") auf die drei benannten StyleConfig-Presets ab, die es in Unity gibt.
        /// Beliebiger Freitext-Stil hat KEIN eigenes Beleuchtungs-Preset -- die eigentliche Optik kommt
        /// in dem Fall ohnehin aus der KI-Textur selbst, das Bake-Licht faellt auf GrimIso zurueck.</summary>
        private static string MapStyleToPresetName(string style) => style switch
        {
            "grimiso" => "GrimIso",
            "sunnykingdom" => "SunnyKingdom",
            "neonsprawl" => "NeonSprawl",
            _ => "GrimIso",
        };

        private static async Task<byte[]> RequestGlbAsync(
            string subject, int? seed, string style, string kind,
            string quality = null, int? targetFaces = null, int? candidates = null,
            int? textureResolution = null, string engine = null)
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
            string seedPart = seed.HasValue ? $",\"seed\":{seed.Value}" : "";
            string qualityPart = string.IsNullOrEmpty(quality) ? "" : $",\"quality\":{JsonEscape(quality)}";
            string facesPart = targetFaces.HasValue ? $",\"target_faces\":{targetFaces.Value}" : "";
            string candPart = candidates.HasValue ? $",\"candidates\":{candidates.Value}" : "";
            string texPart = textureResolution.HasValue ? $",\"texture_resolution\":{textureResolution.Value}" : "";
            string enginePart = string.IsNullOrEmpty(engine) ? "" : $",\"engine\":{JsonEscape(engine)}";
            string json = $"{{\"subject\":{JsonEscape(subject)}{seedPart}," +
                          $"\"style\":{JsonEscape(style)},\"kind\":{JsonEscape(kind)}" +
                          $"{qualityPart}{facesPart}{candPart}{texPart}{enginePart}}}";
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(ServerUrl, content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        private static string JsonEscape(string s)
        {
            return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }

        private static string SaveGlb(string subject, byte[] glbBytes)
        {
            if (!Directory.Exists(OutputFolder))
                Directory.CreateDirectory(OutputFolder);

            string slug = Slugify(subject);
            string hash = Guid.NewGuid().ToString("N").Substring(0, 8);
            string path = $"{OutputFolder}/{slug}_{hash}.glb";
            File.WriteAllBytes(path, glbBytes);
            AssetDatabase.ImportAsset(path);
            return path;
        }

        private static string Slugify(string subject)
        {
            string lowered = subject.ToLowerInvariant();
            string cleaned = Regex.Replace(lowered, "[^a-z0-9]+", "_").Trim('_');
            return string.IsNullOrEmpty(cleaned) ? "asset" : cleaned.Length > 40 ? cleaned.Substring(0, 40) : cleaned;
        }

        private static async Task<GameObject> ImportGlbAsync(string assetPath)
        {
            // UninterruptedDeferAgent statt Default: der parameterlose GltfImport-Konstruktor
            // erzeugt einen TimeBudget-DeferAgent, der intern DontDestroyOnLoad aufruft -- das
            // wirft in Editor-Skripten (auch im interaktiven Menuepunkt!) eine
            // InvalidOperationException. Per echtem Batchmode-E2E-Test gefunden.
            var gltfImport = new GltfImport(deferAgent: new UninterruptedDeferAgent());
            bool loaded = await gltfImport.LoadFile(assetPath);
            if (!loaded)
                throw new Exception($"glTFast konnte {assetPath} nicht laden.");

            var go = new GameObject(Path.GetFileNameWithoutExtension(assetPath));
            bool instantiated = await gltfImport.InstantiateMainSceneAsync(go.transform);
            if (!instantiated)
            {
                UnityEngine.Object.DestroyImmediate(go);
                throw new Exception($"glTFast konnte {assetPath} nicht instanziieren.");
            }

            return go;
        }
    }
}
