using System.IO;
using UnityEditor;
using UnityEngine;

namespace Citygame.Editor
{
    /// <summary>Stages the curated player and ambient NPC GLBs for Android runtime loading.</summary>
    public static class CitygameCharacterAssetPipeline
    {
        private static readonly string[] CharacterFiles =
        {
            "Male.glb", "Female.glb", "man.glb", "woman.glb",
            "businessman.glb", "suit.glb", "punk.glb"
        };

        [MenuItem("Citygame/Import Existing Player Characters")]
        public static void ImportExistingPlayerCharacters()
        {
            DirectoryInfo unityRoot = Directory.GetParent(Application.dataPath);
            DirectoryInfo repositoryRoot = unityRoot != null ? unityRoot.Parent : null;
            if (repositoryRoot == null)
            {
                Debug.LogError("Citygame could not resolve the repository root from the Unity project path.");
                return;
            }

            string sourceDirectory = Path.Combine(repositoryRoot.FullName, "public", "models");
            string targetDirectory = Path.Combine(Application.dataPath, "StreamingAssets", "Characters");
            Directory.CreateDirectory(targetDirectory);

            int imported = 0;
            foreach (string fileName in CharacterFiles)
            {
                string sourcePath = Path.Combine(sourceDirectory, fileName);
                if (!File.Exists(sourcePath))
                {
                    Debug.LogWarning("Citygame character source is missing: " + sourcePath);
                    continue;
                }

                if (!IsGlbFile(sourcePath))
                {
                    Debug.LogError("Citygame rejected an invalid GLB file: " + sourcePath);
                    continue;
                }

                File.Copy(sourcePath, Path.Combine(targetDirectory, fileName), true);
                imported++;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("Citygame character asset intake finished. Staged " + imported +
                " of " + CharacterFiles.Length + " curated player/NPC models.");
        }

        private static bool IsGlbFile(string path)
        {
            FileInfo info = new FileInfo(path);
            if (info.Length < 20) return false;

            using (FileStream stream = File.OpenRead(path))
            {
                return stream.ReadByte() == 'g' &&
                       stream.ReadByte() == 'l' &&
                       stream.ReadByte() == 'T' &&
                       stream.ReadByte() == 'F';
            }
        }
    }
}
