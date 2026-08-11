using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace Gustavos.AssetForge
{
    /// <summary>
    /// Nur fuer die einmalige Nacht-Verifikation dieser Sitzung: fuehrt die echte
    /// GenerativeBridge-Pipeline (HTTP-Aufruf an die lokalen Server, glTFast-Import,
    /// TransparentRenderer.Capture, Auto-Rotation) im Batchmode aus, ohne dass jemand
    /// interaktiv im Editor sitzen muss. Kein Teil des eigentlichen Produkts -- kann
    /// nach der Verifikation wieder geloescht werden.
    ///
    /// WICHTIG: kein blockierendes Warten (Thread.Sleep) auf den Task -- die async-
    /// Fortsetzungen laufen auf Unitys Hauptthread-SynchronizationContext und wuerden
    /// bei blockiertem Hauptthread nie ausgefuehrt (Deadlock). Stattdessen wird der
    /// Task gestartet, Unity laeuft weiter (KEIN -quit-Flag beim Aufruf!), und ein
    /// EditorApplication.update-Callback prueft die Fertigstellung und beendet Unity.
    /// </summary>
    public static class BatchTest
    {
        private const string ResultPath = "F:/GHub/GustavosGame/Codebereich/Client/batchtest_result.txt";

        public static void RunBuildingTest()
        {
            File.WriteAllText(ResultPath, "RUNNING");
            const string expected = "Assets/Resources/Buildings2D/NIGHTTEST_shed.png";
            if (File.Exists(expected)) File.Delete(expected);
            Task task = GenerativeBridge.GenerateBuildingAndBakeAsync(
                "small rusty corrugated metal shed with a single door",
                footprint: 3f, style: "grimiso", seed: 555,
                outputNameOverride: "NIGHTTEST_shed");
            WaitAndExit(task, "building", expected);
        }

        public static void RunObjectTest()
        {
            File.WriteAllText(ResultPath, "RUNNING");
            Task task = GenerativeBridge.GenerateAndImportAsync(
                "rusty toolbox with visible latches", seed: 555, style: "grimiso");
            // Objekt-Pfad legt <slug>_<hash>.glb unter Assets/Generated ab -- Hash ist nicht
            // vorhersagbar, deshalb nur "irgendein neues rusty_toolbox*-File" als Erfolgskriterium.
            WaitAndExit(task, "object", null, "Assets/Generated", "rusty_toolbox_with_visible_latches_*.glb");
        }

        private static void WaitAndExit(Task task, string label, string expectedFile,
            string globDir = null, string globPattern = null)
        {
            void Tick()
            {
                if (!task.IsCompleted) return;
                EditorApplication.update -= Tick;

                // GenerativeBridge faengt Fehler intern ab (Dialog + LogException) -- der Task
                // faultet dann NICHT. Erfolg wird deshalb am tatsaechlichen Output festgemacht.
                bool ok;
                if (expectedFile != null)
                    ok = File.Exists(expectedFile);
                else
                    ok = Directory.Exists(globDir) && Directory.GetFiles(globDir, globPattern).Length > 0;

                if (task.IsFaulted || !ok)
                {
                    Debug.LogError($"[BatchTest] {label}-Test fehlgeschlagen. Faulted={task.IsFaulted}, OutputVorhanden={ok}, Ex={task.Exception}");
                    File.WriteAllText(ResultPath, $"FAILED ({label}): Faulted={task.IsFaulted}, OutputVorhanden={ok}\n{task.Exception}");
                    EditorApplication.Exit(1);
                }
                else
                {
                    File.WriteAllText(ResultPath, $"OK ({label})");
                    EditorApplication.Exit(0);
                }
            }
            EditorApplication.update += Tick;
        }
    }
}
