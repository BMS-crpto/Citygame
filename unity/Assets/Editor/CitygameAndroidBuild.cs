using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Citygame.Editor
{
    /// <summary>Command-line Android build: regenerates the city scene, then writes an APK.</summary>
    public static class CitygameAndroidBuild
    {
        [MenuItem("Citygame/Build Android APK")]
        public static void BuildAndroid()
        {
            CitygameCharacterAssetPipeline.ImportExistingPlayerCharacters();
            CitygameProjectSetup.CreateFoundationScene();

            PlayerSettings.productName = "Citygame";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.citygame.openworld");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            EditorUserBuildSettings.buildAppBundle = false;

            // <repository>/build/Android, independent of the working directory.
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../build/Android/Citygame.apk"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/CitygameFoundation.unity" },
                locationPathName = output,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Android build failed with " + report.summary.totalErrors + " error(s).");
            Debug.Log("Citygame APK written to " + output);
        }
    }
}
