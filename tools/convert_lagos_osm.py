#!/usr/bin/env python3
"""Convert an OSM-derived GeoJSON FeatureCollection into compact Unity map data.

Usage:
  python tools/convert_lagos_osm.py lagos.geojson unity/Assets/Resources/LagosMapData.json

The input should cover the chosen Lagos play area and contain OSM tags in feature properties.
Coordinates are projected locally in metres around central Lagos (6.5244, 3.3792).
Unity JsonUtility requires Vector2 points as {x,y} objects, not coordinate arrays.
"""
import argparse, json, math, re
from pathlib import Path

ORIGIN_LAT, ORIGIN_LON = 6.5244, 3.3792
METRES_PER_DEG_LAT = 111132.0
METRES_PER_DEG_LON = 111320.0 * math.cos(math.radians(ORIGIN_LAT))
ROAD_WIDTH = {
    "motorway": 15, "trunk": 13, "primary": 12, "secondary": 10,
    "tertiary": 8, "residential": 6, "unclassified": 5,
    "service": 4, "living_street": 5, "pedestrian": 4, "footway": 2.5,
    "path": 2.5, "track": 3
}


def local_point(pair, origin_lat=ORIGIN_LAT, origin_lon=ORIGIN_LON):
    lon, lat = pair[:2]
    metres_per_deg_lon = 111320.0 * math.cos(math.radians(origin_lat))
    return [round((lon-origin_lon)*metres_per_deg_lon, 2),
            round((lat-origin_lat)*METRES_PER_DEG_LAT, 2)]


def height_for(tags):
    """Parse common OSM height units into metres, including imperial tags."""
    raw = tags.get("height")
    if raw:
        match = re.fullmatch(r"\s*(\d+(?:[.,]\d+)?)\s*(m|metres?|meters?|ft|feet|foot|')?\s*", str(raw), re.IGNORECASE)
        if match:
            value = float(match.group(1).replace(",", "."))
            unit = (match.group(2) or "").lower()
            if unit in ("ft", "feet", "foot", "'"):
                value *= 0.3048
            return value
    try:
        levels = str(tags.get("building:levels", 1)).replace(",", ".")
        return max(3.0, float(levels) * 3.2)
    except (ValueError, TypeError):
        return 6.0


def feature_to_map_features(feature, origin_lat=ORIGIN_LAT, origin_lon=ORIGIN_LON):
    """Convert one GeoJSON feature to one or more Unity map features."""
    tags = feature.get("properties") or {}
    geom = feature.get("geometry") or {}
    typ, coords = geom.get("type"), geom.get("coordinates")
    name = str(tags.get("name") or tags.get("name:en") or "")
    if typ == "LineString":
        lines = [coords]
    elif typ == "MultiLineString":
        lines = coords
    else:
        lines = []

    # GeoJSON MultiPolygon stores each polygon as a list of rings. Preserve
    # only single-ring parts: the Unity mesh format has no hole representation,
    # so skipping parts with inner rings is safer than filling courtyards/lakes.
    polygon_rings = []
    if typ == "Polygon" and coords:
        # The current Unity mesh schema cannot subtract interior rings. Skip
        # holed polygons rather than filling courtyards or water-body holes.
        polygon_rings = [coords[0]] if len(coords) == 1 and coords[0] and len(coords[0]) >= 4 else []
    elif typ == "MultiPolygon":
        polygon_rings = [part[0] for part in coords
                         if part and len(part) == 1 and len(part[0]) >= 4]

    highway = tags.get("highway")
    if highway:
        return [{"kind": "road", "name": name, "roadClass": str(highway),
                 "width": ROAD_WIDTH.get(str(highway), 4), "height": 0,
                 "points": [local_point(p, origin_lat, origin_lon) for p in line]}
                for line in lines if len(line) >= 2]

    # Closed waterways are exported by the downloader as Polygon features.
    # Handle them before the line-only waterway branch so they are not lost.
    if tags.get("waterway") or tags.get("natural") == "coastline":
        if polygon_rings:
            return [{"kind": "water", "name": name, "roadClass": "",
                     "width": 0, "height": 0,
                     "points": [local_point(p, origin_lat, origin_lon) for p in ring[:-1]]}
                    for ring in polygon_rings if len(ring) >= 4]
        return [{"kind": "waterline", "name": name, "roadClass": "",
                 "width": 8, "height": 0,
                 "points": [local_point(p, origin_lat, origin_lon) for p in line]}
                for line in lines if len(line) >= 2]

    building = tags.get("building")
    if building and polygon_rings:
        return [{"kind": "building", "name": name, "roadClass": "",
                 "width": 0, "height": height_for(tags),
                 "points": [local_point(p, origin_lat, origin_lon) for p in ring[:-1]]}
                for ring in polygon_rings if len(ring) >= 4]
    if polygon_rings:
        kind = "water" if tags.get("natural") == "water" else (
            "park" if tags.get("leisure") == "park" or
            tags.get("landuse") in ("grass", "recreation_ground") else "")
        if kind:
            return [{"kind": kind, "name": name, "roadClass": "",
                     "width": 0, "height": 0,
                     "points": [local_point(p, origin_lat, origin_lon) for p in ring[:-1]]}
                    for ring in polygon_rings if len(ring) >= 4]
    return []


def load_terrain(path):
    """Load and validate a flattened Unity DEM heightmap sidecar."""
    if path is None:
        return None
    terrain = json.loads(Path(path).read_text(encoding="utf-8"))
    resolution = int(terrain.get("resolution", 0))
    size = terrain.get("size")
    heights = terrain.get("heights")
    if (resolution < 33 or resolution > 513 or
            (resolution - 1) & (resolution - 2) or
            not isinstance(size, dict) or
            any(float(size.get(axis, 0)) <= 0 for axis in ("x", "y", "z")) or
            not isinstance(heights, list) or len(heights) != resolution * resolution):
        raise ValueError("DEM must contain resolution 33–513 (power-of-two intervals), positive size {x,y,z}, and resolution² normalized heights.")
    normalized = []
    for value in heights:
        number = float(value)
        if not math.isfinite(number) or number < 0 or number > 1:
            raise ValueError("DEM height samples must be finite normalized values from 0 to 1.")
        normalized.append(number)
    return {"resolution": resolution,
            "size": {axis: float(size[axis]) for axis in ("x", "y", "z")},
            "heights": normalized}


def main():
    parser = argparse.ArgumentParser(description="Convert OSM GeoJSON into a Unity world map pack.")
    parser.add_argument("input_geojson")
    parser.add_argument("output_json")
    parser.add_argument("--origin-lat", type=float, default=ORIGIN_LAT)
    parser.add_argument("--origin-lon", type=float, default=ORIGIN_LON)
    parser.add_argument("--region-id", default="ng-lagos")
    parser.add_argument("--country-code", default="NG")
    parser.add_argument("--terrain-json", help="Optional normalized DEM sidecar JSON.")
    args = parser.parse_args()
    source, output = Path(args.input_geojson), Path(args.output_json)
    raw = json.loads(source.read_text(encoding="utf-8"))
    features = []
    for feature in raw.get("features", []):
        features.extend(feature_to_map_features(feature, args.origin_lat, args.origin_lon))
    if not features:
        raise SystemExit("No usable OSM roads/buildings/water/park features found in input.")
    try:
        terrain = load_terrain(args.terrain_json)
    except (ValueError, TypeError, KeyError, json.JSONDecodeError) as exc:
        raise SystemExit(f"Invalid DEM sidecar: {exc}")
    doc = {"regionId": args.region_id, "countryCode": args.country_code.upper(),
           "source": "OpenStreetMap", "attribution": "© OpenStreetMap contributors (ODbL)",
           "originLat": args.origin_lat, "originLon": args.origin_lon,
           "terrain": terrain, "features": features}
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(doc, separators=(",", ":")), encoding="utf-8")
    counts = {k: sum(1 for f in features if f["kind"] == k)
              for k in ("road", "building", "water", "waterline", "park")}
    print("Wrote", len(features), "features to", output, counts,
          "with DEM" if terrain else "without DEM")


if __name__ == "__main__":
    main()
