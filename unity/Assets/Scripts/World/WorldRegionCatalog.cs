using System;
using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Country/region-specific content configuration. Shared gameplay systems
    /// consume these identifiers; each region supplies its own world data and art.
    /// </summary>
    [Serializable]
    public class WorldRegionDefinition
    {
        public string countryCode;
        public string regionId;
        public string displayName;
        public string mapResourcePath;
        public string architectureProfileId;
        public string roadProfileId;
        public string vehicleProfileId;
        public string cultureProfileId;
        public string climateProfileId;
        public string languageProfileId;
    }

    public static class WorldRegionCatalog
    {
        public const string ActiveRegionResource = "WorldRegions/ActiveWorldRegion";

        public static bool TryLoadActive(out WorldRegionDefinition region)
        {
            region = null;
            TextAsset asset = Resources.Load<TextAsset>(ActiveRegionResource);
            if (asset == null) return false;

            try { region = JsonUtility.FromJson<WorldRegionDefinition>(asset.text); }
            catch (Exception exception)
            {
                Debug.LogError("Active world-region configuration is invalid: " + exception.Message);
                region = null;
                return false;
            }

            if (region == null || string.IsNullOrWhiteSpace(region.countryCode) ||
                region.countryCode.Length != 2 || region.countryCode != region.countryCode.ToUpperInvariant() ||
                string.IsNullOrWhiteSpace(region.regionId) ||
                string.IsNullOrWhiteSpace(region.displayName) ||
                string.IsNullOrWhiteSpace(region.mapResourcePath) ||
                region.mapResourcePath.Contains("..") || region.mapResourcePath.StartsWith("/") ||
                region.mapResourcePath.Contains("\\"))
            {
                Debug.LogError("Active world-region configuration is missing required identity or contains an unsafe map resource path.");
                region = null;
                return false;
            }

            return true;
        }

        public static WorldRegionDefinition LagosFallback()
        {
            return new WorldRegionDefinition
            {
                countryCode = "NG",
                regionId = "lagos-core",
                displayName = "Lagos",
                mapResourcePath = "LagosMapData",
                architectureProfileId = "ng-lagos-urban",
                roadProfileId = "ng-left-hand-traffic",
                vehicleProfileId = "ng-lagos-transport",
                cultureProfileId = "ng-southwest",
                climateProfileId = "ng-tropical-coastal",
                languageProfileId = "en-ng"
            };
        }
    }
}
