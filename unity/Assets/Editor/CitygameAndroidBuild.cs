using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Citygame.Editor
{
    /// <summary>
    /// Generates the playable foundation scene and builds the Android player
    /// from a clean checkout in Unity batch mode / GameCI.
    /// </summary>
    public static class CitygameAndroidBuild
    {
        public static void Build()
        {
            Debug.Log("[REALMWIDE Build] Staging the curated GLB model library.");
            CitygameModelAssetPipeline.StageModels();

            Debug.Log("[REALMWIDE Build] Generating the playable foundation scene.");
            CitygameProjectSetup.CreateFoundationScene();

            const string scenePath = "Assets/Scenes/CitygameFoundation.unity";
            if (!File.Exists(scenePath))
                throw new FileNotFoundException("Foundation scene generation did not create the expected scene.", scenePath);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };

            PlayerSettings.productName = "Citygame";
            PlayerSettings.companyName = "BMS-crpto";
            PlayerSettings.applicationIdentifier = "com.bmscrpto.citygame";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;
            AssetDatabase.SaveAssets();
            Debug.Log("[CitygameBuild] Android target SDK pinned to API 35.");

            string outputDirectory = Path.GetFullPath("build/Android");
            Directory.CreateDirectory(outputDirectory);
            string outputPath = Path.Combine(outputDirectory, "Citygame.apk");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { scenePath },
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            Debug.Log("[CitygameBuild] Starting Android player build: " + outputPath);
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            Debug.Log("[CitygameBuild] Result: " + summary.result +
                      " | Errors: " + summary.totalErrors +
                      " | Warnings: " + summary.totalWarnings +
                      " | Size: " + summary.totalSize + " bytes");

            if (summary.result != BuildResult.Succeeded || !File.Exists(outputPath))
                throw new Exception("Citygame Android build failed. Result: " + summary.result +
                                    ", errors: " + summary.totalErrors);

            Debug.Log("[CitygameBuild] SUCCESS: " + outputPath);
        }
    }
}
