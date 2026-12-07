using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Citygame.Editor
{
    /// <summary>
    /// Stages the repository's curated GLB catalogue into Unity StreamingAssets.
    /// The repository's public/models folder remains the canonical source library.
    /// </summary>
    public static class CitygameModelAssetPipeline
    {
        private static readonly string[] ModelFiles =
        {
            "Male.glb", "Female.glb", "businessman.glb", "man.glb", "woman.glb",
            "punk.glb", "superhero_male.glb",
            "BMW.glb", "bmw_m4_competition_m_package.glb", "Lambo.glb",
            "challenger.glb", "chiron.glb", "gtr.glb", "sedan.glb", "suv.glb",
            "okada.glb", "fireengine.glb", "police.glb", "airplane.glb",
            "ajah_houses.glb", "beach.glb", "highway.glb", "stalls.glb",
            "bikerack.glb", "closet.glb", "computer.glb", "dryer.glb",
            "dumpster.glb", "phone.glb", "suit.glb", "tshirt.glb", "stage.glb",
            "loja_esquina.glb"
        };

        private static readonly string[] RequiredFiles =
        {
            "Male.glb", "Female.glb", "BMW.glb", "Lambo.glb", "airplane.glb"
        };

        [MenuItem("Citygame/Assets/Stage GLB Asset Library")]
        public static void StageModels()
        {
            DirectoryInfo unityRoot = Directory.GetParent(Application.dataPath);
            DirectoryInfo repositoryRoot = unityRoot != null ? unityRoot.Parent : null;
            if (repositoryRoot == null)
                throw new DirectoryNotFoundException("Citygame could not resolve the repository root.");

            string modelsSource = Path.Combine(repositoryRoot.FullName, "public", "models");
            string cityKitSource = Path.Combine(repositoryRoot.FullName, "public", "assets", "glb", "city-kit");
            string targetDirectory = Path.Combine(Application.dataPath, "StreamingAssets", "Models");
            Directory.CreateDirectory(targetDirectory);

            int copied = 0;
            int missingOptional = 0;
            foreach (string fileName in ModelFiles)
            {
                string sourcePath = fileName == "loja_esquina.glb"
                    ? Path.Combine(cityKitSource, fileName)
                    : Path.Combine(modelsSource, fileName);

                if (!File.Exists(sourcePath))
                {
                    if (Array.IndexOf(RequiredFiles, fileName) >= 0)
                        throw new FileNotFoundException("Required REALMWIDE model is missing: " + sourcePath);
                    Debug.LogWarning("[REALMWIDE Assets] Optional model is missing: " + sourcePath);
                    missingOptional++;
                    continue;
                }

                if (!IsValidGlb(sourcePath))
                    throw new InvalidDataException("Invalid GLB header or length: " + sourcePath);

                File.Copy(sourcePath, Path.Combine(targetDirectory, fileName), true);
                copied++;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("[REALMWIDE Assets] Staged " + copied + " GLB models into " +
                targetDirectory + ". Optional missing files: " + missingOptional + ".");
        }

        private static bool IsValidGlb(string path)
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