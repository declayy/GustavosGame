using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Gustavos.Build
{
    public static class GameBatchBuild
    {
        public static void Build()
        {
            const string scene = "Assets/hj.unity";
            if (!Application.isBatchMode) throw new BuildFailedException("Use the documented batch command.");
            if (Application.unityVersion != "6000.5.0f1") throw new BuildFailedException("Unity 6000.5.0f1 is required.");
            if (!File.Exists(scene)) throw new BuildFailedException("Active game scene is missing.");
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0 || scenes[0] != scene) throw new BuildFailedException("Assets/hj.unity must be the first enabled build scene.");
            var target = EditorUserBuildSettings.activeBuildTarget;
            string relativeOutput;
            switch (target)
            {
                case BuildTarget.StandaloneWindows64: relativeOutput = "Builds/Windows/GustavosGame.exe"; break;
                case BuildTarget.Android:
                    // Development APK uses Unity's debug signing only. No release keystore is read.
                    PlayerSettings.Android.useCustomKeystore = false;
                    EditorUserBuildSettings.buildAppBundle = false;
                    relativeOutput = "Builds/Android/GustavosGame.apk";
                    break;
                case BuildTarget.iOS:
                    PlayerSettings.iOS.appleEnableAutomaticSigning = false;
                    relativeOutput = "Builds/iOS";
                    break;
                default: throw new BuildFailedException("Supported targets: StandaloneWindows64, Android, iOS.");
            }
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(relativeOutput)));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes, locationPathName = relativeOutput, target = target,
                options = BuildOptions.Development | BuildOptions.StrictMode
            });
            Debug.Log($"Build result: {report.summary.result}; errors: {report.summary.totalErrors}; path: {report.summary.outputPath}");
            if (report.summary.result != BuildResult.Succeeded) throw new BuildFailedException("Player build failed; inspect Unity log.");
        }
    }
}
