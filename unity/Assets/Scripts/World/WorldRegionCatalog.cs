using System;
using System.Collections.Generic;

namespace Citygame.World
{
    public enum RegionClimate
    {
        Tropical,
        Temperate,
        Alpine,
        Arid
    }

    [Serializable]
    public sealed class WorldRegionDefinition
    {
        public string id;
        public string countryCode;
        public string countryName;
        public string cityName;
        public string displayName;
        public string sceneAddress;
        public string assetPackId;
        public RegionClimate climate;
        public bool available;
        public int sortOrder;
        public float worldOriginX;
        public float worldOriginZ;
    }

    /// <summary>
    /// Central registry for independently installable world regions.
    /// Only Lagos is enabled by default; other destinations are catalog entries,
    /// not claims that their maps or assets already exist.
    /// </summary>
    public static class WorldRegionCatalog
    {
        private static readonly List<WorldRegionDefinition> Regions = new List<WorldRegionDefinition>
        {
            new WorldRegionDefinition
            {
                id = "ng-lagos-core", countryCode = "NG", countryName = "Nigeria",
                cityName = "Lagos", displayName = "Lagos", sceneAddress = "Regions/NG/Lagos",
                assetPackId = "region-ng-lagos", climate = RegionClimate.Tropical,
                available = true, sortOrder = 0, worldOriginX = 0f, worldOriginZ = 0f
            },
            new WorldRegionDefinition
            {
                id = "us-new-york", countryCode = "US", countryName = "United States",
                cityName = "New York", displayName = "New York", sceneAddress = "Regions/US/NewYork",
                assetPackId = "region-us-new-york", climate = RegionClimate.Temperate,
                available = false, sortOrder = 10, worldOriginX = 100000f, worldOriginZ = 0f
            },
            new WorldRegionDefinition
            {
                id = "ca-toronto", countryCode = "CA", countryName = "Canada",
                cityName = "Toronto", displayName = "Toronto", sceneAddress = "Regions/CA/Toronto",
                assetPackId = "region-ca-toronto", climate = RegionClimate.Temperate,
                available = false, sortOrder = 20, worldOriginX = 200000f, worldOriginZ = 0f
            },
            new WorldRegionDefinition
            {
                id = "au-sydney", countryCode = "AU", countryName = "Australia",
                cityName = "Sydney", displayName = "Sydney", sceneAddress = "Regions/AU/Sydney",
                assetPackId = "region-au-sydney", climate = RegionClimate.Temperate,
                available = false, sortOrder = 30, worldOriginX = 300000f, worldOriginZ = 0f
            },
            new WorldRegionDefinition
            {
                id = "alpine-snow-resort", countryCode = "CH", countryName = "Switzerland",
                cityName = "Alpine Resort", displayName = "Alpine Snow Resort",
                sceneAddress = "Regions/CH/AlpineResort", assetPackId = "region-ch-alpine-resort",
                climate = RegionClimate.Alpine, available = false, sortOrder = 40,
                worldOriginX = 400000f, worldOriginZ = 0f
            }
        };

        public static IReadOnlyList<WorldRegionDefinition> All
        {
            get { return Regions.AsReadOnly(); }
        }

        public static IEnumerable<WorldRegionDefinition> Available
        {
            get
            {
                for (int i = 0; i < Regions.Count; i++)
                    if (Regions[i].available) yield return Regions[i];
            }
        }

        public static bool TryGet(string regionId, out WorldRegionDefinition region)
        {
            region = null;
            if (string.IsNullOrWhiteSpace(regionId)) return false;

            for (int i = 0; i < Regions.Count; i++)
            {
                if (string.Equals(Regions[i].id, regionId, StringComparison.OrdinalIgnoreCase))
                {
                    region = Regions[i];
                    return true;
                }
            }
            return false;
        }

        /// <summary>Returns configuration errors before a region is enabled for travel.</summary>
        public static List<string> Validate()
        {
            var errors = new List<string>();
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < Regions.Count; i++)
            {
                WorldRegionDefinition region = Regions[i];
                if (region == null) { errors.Add("Region entry " + i + " is null."); continue; }
                if (string.IsNullOrWhiteSpace(region.id)) errors.Add("Region entry " + i + " has no stable id.");
                else if (!ids.Add(region.id)) errors.Add("Duplicate region id: " + region.id);
                if (string.IsNullOrWhiteSpace(region.countryCode)) errors.Add(region.id + " has no country code.");
                if (string.IsNullOrWhiteSpace(region.cityName)) errors.Add(region.id + " has no city name.");
                if (region.available && string.IsNullOrWhiteSpace(region.sceneAddress))
                    errors.Add(region.id + " is enabled but has no scene address.");
                if (region.available && string.IsNullOrWhiteSpace(region.assetPackId))
                    errors.Add(region.id + " is enabled but has no asset pack id.");
            }
            return errors;
        }
    }
}
