using System;
using System.Collections.Generic;
using UnityEngine;

namespace Citygame.World
{
    [Serializable]
    public class WorldRegionDefinition
    {
        public string countryCode;
        public string regionId;
        public string displayName;
        public string mapResourcePath;
        public string availability;
        public string architectureProfileId;
        public string roadProfileId;
        public string vehicleProfileId;
        public string cultureProfileId;
        public string climateProfileId;
        public string languageProfileId;
        public string[] initialCities;
    }

    [Serializable]
    public class WorldRegionCatalogDocument
    {
        public WorldRegionDefinition[] regions;
    }

    public static class WorldRegionCatalog
    {
        public const string ActiveRegionResource = "WorldRegions/ActiveWorldRegion";
        public const string LaunchCountriesResource = "WorldRegions/LaunchCountries";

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
            if (!IsValidRegion(region))
            {
                Debug.LogError("Active world-region configuration is missing required identity or contains an unsafe map resource path.");
                region = null;
                return false;
            }
            return true;
        }

        public static bool TryLoadLaunchCountries(out WorldRegionDefinition[] regions)
        {
            regions = Array.Empty<WorldRegionDefinition>();
            TextAsset asset = Resources.Load<TextAsset>(LaunchCountriesResource);
            if (asset == null) return false;
            try
            {
                WorldRegionCatalogDocument document = JsonUtility.FromJson<WorldRegionCatalogDocument>(asset.text);
                if (document == null || document.regions == null || document.regions.Length < 3)
                    return false;
                HashSet<string> countryCodes = new HashSet<string>(StringComparer.Ordinal);
                HashSet<string> regionIds = new HashSet<string>(StringComparer.Ordinal);
                foreach (WorldRegionDefinition region in document.regions)
                {
                    if (!IsValidRegion(region) ||
                        (region.availability != "available" && region.availability != "planned") ||
                        !countryCodes.Add(region.countryCode) ||
                        !regionIds.Add(region.regionId) ||
                        region.initialCities == null || region.initialCities.Length == 0)
                        return false;
                }
                regions = document.regions;
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("Launch-country catalog is invalid: " + exception.Message);
                return false;
            }
        }

        public static bool IsLaunchRegion(WorldRegionDefinition selectedRegion)
        {
            WorldRegionDefinition[] regions;
            if (!IsValidRegion(selectedRegion) || selectedRegion.availability != "available" ||
                !TryLoadLaunchCountries(out regions))
                return false;
            foreach (WorldRegionDefinition region in regions)
                if (region.availability == "available" &&
                    region.countryCode == selectedRegion.countryCode &&
                    region.regionId == selectedRegion.regionId &&
                    region.mapResourcePath == selectedRegion.mapResourcePath)
                    return true;
            return false;
        }

        static bool IsValidRegion(WorldRegionDefinition region)
        {
            return region != null &&
                !string.IsNullOrWhiteSpace(region.countryCode) &&
                region.countryCode.Length == 2 &&
                region.countryCode == region.countryCode.ToUpperInvariant() &&
                !string.IsNullOrWhiteSpace(region.regionId) &&
                !string.IsNullOrWhiteSpace(region.displayName) &&
                !string.IsNullOrWhiteSpace(region.mapResourcePath) &&
                !region.mapResourcePath.Contains("..") &&
                !region.mapResourcePath.StartsWith("/") &&
                !region.mapResourcePath.Contains("\\") &&
                !string.IsNullOrWhiteSpace(region.architectureProfileId) &&
                !string.IsNullOrWhiteSpace(region.roadProfileId) &&
                !string.IsNullOrWhiteSpace(region.vehicleProfileId) &&
                !string.IsNullOrWhiteSpace(region.cultureProfileId) &&
                !string.IsNullOrWhiteSpace(region.climateProfileId) &&
                !string.IsNullOrWhiteSpace(region.languageProfileId);
        }

        public static WorldRegionDefinition LagosFallback()
        {
            return new WorldRegionDefinition
            {
                countryCode = "NG",
                regionId = "lagos-core",
                displayName = "Lagos",
                mapResourcePath = "LagosMapData",
                availability = "available",
                architectureProfileId = "ng-lagos-urban",
                roadProfileId = "ng-left-hand-traffic",
                vehicleProfileId = "ng-lagos-transport",
                cultureProfileId = "ng-southwest",
                climateProfileId = "ng-tropical-coastal",
                languageProfileId = "en-ng",
                initialCities = new[] { "Lagos", "Abuja", "Kano" }
            };
        }
    }
}
