using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Citygame.World;

namespace Citygame.Editor
{
    /// <summary>
    /// Validates authored world-map JSON before a scene build can silently fall
    /// back to placeholder geometry. This tool does not invent missing elevation.
    /// </summary>
    public static class WorldMapPackDiagnostics
    {
        [MenuItem("Citygame/World Tools/Validate Map Packs")]
        public static void ValidateMapPacks()
        {
            string[] guids = AssetDatabase.FindAssets("t:TextAsset", new[] { "Assets/Resources" });
            int inspected = 0;
            int valid = 0;
            int invalid = 0;

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                if (!IsMapPackPath(assetPath))
                    continue;

                inspected++;
                TextAsset asset = AssetDatabase.LoadAssetAtPath<TextAsset>(assetPath);
                List<string> issues = Validate(asset != null ? asset.text : null);
                if (issues.Count == 0)
                {
                    valid++;
                    Debug.Log("[REALMWIDE MAP QA] Valid map pack: " + assetPath, asset);
                }
                else
                {
                    invalid++;
                    Debug.LogError("[REALMWIDE MAP QA] " + assetPath + Environment.NewLine +
                        string.Join(Environment.NewLine, issues.ToArray()), asset);
                }
            }

            if (inspected == 0)
            {
                Debug.LogError("[REALMWIDE MAP QA] No JSON map packs found under Assets/Resources. " +
                    "The scene importer will use its fallback world; no real terrain/map data is installed.");
                return;
            }

            Debug.Log("[REALMWIDE MAP QA] Complete. Inspected " + inspected +
                ", valid " + valid + ", invalid " + invalid + ".");
        }

        private static bool IsMapPackPath(string assetPath)
        {
            string fileName = Path.GetFileName(assetPath);
            return fileName.EndsWith("MapData.json", StringComparison.OrdinalIgnoreCase) ||
                fileName.EndsWith("WorldMap.json", StringComparison.OrdinalIgnoreCase) ||
                fileName.EndsWith(".worldmap.json", StringComparison.OrdinalIgnoreCase);
        }

        internal static List<string> Validate(string json)
        {
            List<string> issues = new List<string>();
            if (string.IsNullOrWhiteSpace(json))
            {
                issues.Add("Map pack is empty.");
                return issues;
            }

            WorldMapDocument document;
            try
            {
                document = JsonUtility.FromJson<WorldMapDocument>(json);
            }
            catch (Exception exception)
            {
                issues.Add("JSON could not be parsed: " + exception.Message);
                return issues;
            }

            if (document == null)
            {
                issues.Add("JSON did not produce a world-map document.");
                return issues;
            }

            if (string.IsNullOrWhiteSpace(document.regionId))
                issues.Add("regionId is required.");
            if (string.IsNullOrWhiteSpace(document.countryCode))
                issues.Add("countryCode is required.");
            if (string.IsNullOrWhiteSpace(document.source))
                issues.Add("source attribution is required.");

            bool validTerrain = ValidateTerrain(document.terrain, issues);
            int validRoads = 0;
            int validFeatures = 0;
            if (document.features != null)
            {
                for (int i = 0; i < document.features.Length; i++)
                {
                    WorldMapFeature feature = document.features[i];
                    if (feature == null || feature.points == null || feature.points.Length < 2)
                    {
                        issues.Add("Feature " + i + " has no usable geometry.");
                        continue;
                    }

                    bool coordinatesValid = true;
                    for (int p = 0; p < feature.points.Length; p++)
                    {
                        Vector2 point = feature.points[p];
                        if (float.IsNaN(point.x) || float.IsInfinity(point.x) ||
                            float.IsNaN(point.y) || float.IsInfinity(point.y))
                        {
                            coordinatesValid = false;
                            break;
                        }
                    }

                    if (!coordinatesValid)
                    {
                        issues.Add("Feature " + i + " contains non-finite coordinates.");
                        continue;
                    }

                    validFeatures++;
                    if (string.Equals(feature.kind, "road", StringComparison.OrdinalIgnoreCase))
                        validRoads++;
                }
            }

            if (!validTerrain && validRoads == 0)
                issues.Add("Map pack has neither valid elevation terrain nor usable road geometry.");
            if (validFeatures == 0 && !validTerrain)
                issues.Add("Map pack contains no usable world geometry.");

            return issues;
        }

        private static bool ValidateTerrain(WorldMapTerrainData terrain, List<string> issues)
        {
            if (terrain == null)
            {
                issues.Add("Elevation terrain payload is missing (DEM heights are required for real terrain).");
                return false;
            }

            int resolution = terrain.resolution;
            bool resolutionValid = resolution >= 33 && resolution <= 513 &&
                ((resolution - 1) & (resolution - 2)) == 0;
            if (!resolutionValid)
                issues.Add("Terrain resolution must be 2^n + 1 between 33 and 513.");

            if (terrain.size.x <= 0f || terrain.size.y <= 0f || terrain.size.z <= 0f ||
                float.IsNaN(terrain.size.x) || float.IsNaN(terrain.size.y) || float.IsNaN(terrain.size.z) ||
                float.IsInfinity(terrain.size.x) || float.IsInfinity(terrain.size.y) || float.IsInfinity(terrain.size.z) ||
                float.IsNaN(terrain.baseElevation) || float.IsInfinity(terrain.baseElevation) ||
                float.IsNaN(terrain.origin.x) || float.IsInfinity(terrain.origin.x) ||
                float.IsNaN(terrain.origin.y) || float.IsInfinity(terrain.origin.y))
                issues.Add("Terrain world size must contain finite positive X, Y and Z dimensions.");

            bool baseElevationValid = !float.IsNaN(terrain.baseElevation) && !float.IsInfinity(terrain.baseElevation);
            bool originValid = !float.IsNaN(terrain.origin.x) && !float.IsInfinity(terrain.origin.x) &&
                !float.IsNaN(terrain.origin.y) && !float.IsInfinity(terrain.origin.y);
            int expected = resolutionValid ? resolution * resolution : -1;
            if (terrain.heights == null || expected < 0 || terrain.heights.Length != expected)
            {
                issues.Add("Terrain height sample count does not match resolution squared.");
                return false;
            }

            for (int i = 0; i < terrain.heights.Length; i++)
            {
                float height = terrain.heights[i];
                if (float.IsNaN(height) || float.IsInfinity(height) || height < 0f || height > 1f)
                {
                    issues.Add("Terrain height sample " + i + " is outside the finite normalized 0..1 range.");
                    return false;
                }
            }

            return resolutionValid && terrain.size.x > 0f && terrain.size.y > 0f && terrain.size.z > 0f &&
                !float.IsNaN(terrain.size.x) && !float.IsNaN(terrain.size.y) && !float.IsNaN(terrain.size.z) &&
                !float.IsInfinity(terrain.size.x) && !float.IsInfinity(terrain.size.y) && !float.IsInfinity(terrain.size.z) &&
                baseElevationValid && originValid;
        }
    }
}
