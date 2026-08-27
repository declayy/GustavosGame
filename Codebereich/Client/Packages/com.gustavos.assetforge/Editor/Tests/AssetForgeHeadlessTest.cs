using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Headless (Batchmode-)Selbsttest fuer die Gebaeude-Rotations-Heuristik aus
    /// <see cref="GenerativeBridge.BakeBuildingSprite"/>.
    ///
    /// Warum ueberhaupt ein eigener Test statt einfach die echte Pipeline aufzurufen: der echte
    /// Weg (<see cref="GenerativeBridge.GenerateBuildingAndBakeAsync"/>) ist async (HTTP an den
    /// lokalen SDXL/TripoSR-Server + glTFast-Import). Dessen await-Fortsetzungen werden ueber
    /// Unitys SynchronizationContext auf dem Main-Thread gepumpt -- im Batchmode laeuft die
    /// Editor-Update-Schleife waehrend eines -executeMethod-Aufrufs aber NICHT, ein Blockieren
    /// auf dem Task wuerde also deadlocken. Deshalb testet dieser Test gezielt den synchronen
    /// Teil, den ich tatsaechlich neu geschrieben habe (4x90°-Rotation + Detail-Score-Auswahl +
    /// Instantiate/Capture-Lebenszyklus), mit einem synthetischen Mesh statt einem KI-Mesh.
    ///
    /// Aufruf: Unity.exe -batchmode -quit -projectPath ... -executeMethod
    ///         Gustavos.AssetForge.AssetForgeHeadlessTest.RunRotationBakeTest
    /// WICHTIG: NICHT mit -nographics starten -- TransparentRenderer.Capture rendert echt ueber
    /// eine Kamera in eine RenderTexture, ohne Grafikgeraet kaeme nur Schwarz heraus.
    /// </summary>
    public static class AssetForgeHeadlessTest
    {
        // Project-local Logs survives batch exit; Unity may remove its Temp directory.
        private static readonly string OutDir = Path.GetFullPath("Logs/AssetForgeHeadlessTest");

        public static void RunRotationBakeTest()
        {
            var log = new StringBuilder();
            bool passed = false;
            try
            {
                Directory.CreateDirectory(OutDir);

                // Synthetisches Testobjekt: ein Wuerfel, der NUR auf der +X-Seite viele kleine
                // aufgesetzte Bloecke hat (= viel Licht/Schatten-Variation = hoher Detail-Score),
                // alle anderen Seiten glatt (= kaum Variation). Das ahmt gezielt die Situation
                // nach, fuer die die Heuristik gebaut wurde: ein einseitig gut rekonstruiertes
                // Mesh mit blanker Rueckseite.
                var template = BuildAsymmetricTestObject();

                var style = AssetForgeRunner.LoadStyleByName("GrimIso");
                if (style == null)
                {
                    log.AppendLine("FAIL: StyleConfig 'GrimIso' konnte nicht geladen werden.");
                    Finish(log, false);
                    return;
                }

                // Einzelne Rotationen explizit messen, um die Scores vergleichen zu koennen
                // (die Auto-Variante loggt sie zwar auch, aber so bekommt der Test sie als Daten).
                var scores = new Dictionary<float, float>();
                foreach (float rot in new[] { 0f, 90f, 180f, 270f })
                {
                    var tex = GenerativeBridge.BakeBuildingSprite(
                        template, style, frameWidth: 3f * 0.9f, yRotationDegrees: rot,
                        chosenRotation: out _, chosenScore: out float score);
                    scores[rot] = score;
                    File.WriteAllBytes(Path.Combine(OutDir, $"rot_{rot:000}.png"), tex.EncodeToPNG());
                    Object.DestroyImmediate(tex);
                    log.AppendLine($"Rotation {rot,3:0}°: Detail-Score {score:0.000000}");
                }

                // Jetzt die Auto-Erkennung selbst.
                var bestTex = GenerativeBridge.BakeBuildingSprite(
                    template, style, frameWidth: 3f * 0.9f, yRotationDegrees: null,
                    chosenRotation: out float autoRot, chosenScore: out float autoScore);
                File.WriteAllBytes(Path.Combine(OutDir, "auto_best.png"), bestTex.EncodeToPNG());
                Object.DestroyImmediate(bestTex);
                Object.DestroyImmediate(template);

                log.AppendLine($"Auto-Erkennung waehlte: {autoRot:0}° (Score {autoScore:0.000000})");

                // Erwartung: Die Detailseite (+X) ist bei Rotation 0° und 90° zur Isometrie-Kamera
                // gedreht (Kamera Euler(30,-45,0) blickt Richtung -X/-Y/+Z, sieht also die +X- und
                // die -Z-Flaeche). Bei 180° und 270° zeigt die Detailseite von der Kamera weg.
                // Der Test prueft daher: gewaehlte Rotation ist eine der beiden "guten", UND ihr
                // Score liegt tatsaechlich ueber beiden "schlechten" -- sonst waere die Auswahl
                // nur Zufall/Gleichstand und die Heuristik wertlos.
                bool pickedVisibleSide = Mathf.Approximately(autoRot, 0f) || Mathf.Approximately(autoRot, 90f);
                float worstVisible = Mathf.Min(scores[0f], scores[90f]);
                float bestHidden = Mathf.Max(scores[180f], scores[270f]);
                bool separates = worstVisible > bestHidden;

                log.AppendLine($"Detailseite sichtbar gewaehlt: {pickedVisibleSide}");
                log.AppendLine($"schlechtester sichtbarer Score {worstVisible:0.000000} > bester verdeckter Score {bestHidden:0.000000}: {separates}");

                // Zusatzpruefung: der Auto-Lauf muss denselben Score liefern wie die
                // Einzelmessung derselben Rotation -- sonst stimmt in der Auswahlschleife etwas
                // nicht (z. B. falsche Textur zurueckgegeben).
                bool consistent = scores.ContainsKey(autoRot) && Mathf.Abs(scores[autoRot] - autoScore) < 1e-5f;
                log.AppendLine($"Auto-Score stimmt mit Einzelmessung ueberein: {consistent}");

                passed = pickedVisibleSide && separates && consistent;
            }
            catch (System.Exception ex)
            {
                log.AppendLine("EXCEPTION: " + ex);
            }

            Finish(log, passed);
        }

        private static void Finish(StringBuilder log, bool passed)
        {
            EditorUtility.ClearProgressBar();
            log.AppendLine(passed ? "ERGEBNIS: BESTANDEN" : "ERGEBNIS: FEHLGESCHLAGEN");
            string text = log.ToString();
            Debug.Log("[AssetForgeHeadlessTest]\n" + text);
            Directory.CreateDirectory(OutDir);
            File.WriteAllText(Path.Combine(OutDir, "result.txt"), text);
        }

        /// <summary>Wuerfel mit vielen kleinen Aufsaetzen NUR auf der +X-Seite.</summary>
        private static GameObject BuildAsymmetricTestObject()
        {
            var root = new GameObject("AsymmetricTestBuilding");

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(root.transform, false);
            body.transform.localScale = new Vector3(2f, 2f, 2f);

            // 4x4 Raster kleiner Bloecke auf der +X-Flaeche (x = +1 ist die Wuerfeloberflaeche).
            for (int a = 0; a < 4; a++)
            {
                for (int b = 0; b < 4; b++)
                {
                    var bump = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    bump.name = $"Bump_{a}_{b}";
                    bump.transform.SetParent(root.transform, false);
                    // leicht unterschiedliche Tiefe -> zusaetzliche Helligkeitsvariation
                    float depth = 0.12f + 0.06f * ((a + b) % 3);
                    bump.transform.localScale = new Vector3(depth, 0.32f, 0.32f);
                    bump.transform.localPosition = new Vector3(
                        1f + depth * 0.5f,
                        -0.75f + a * 0.5f,
                        -0.75f + b * 0.5f);
                }
            }

            return root;
        }
    }
}
