#!/usr/bin/env python3
"""Convert an OSM-derived GeoJSON FeatureCollection into compact Unity map data.

Usage:
  python tools/convert_lagos_osm.py lagos.geojson unity/Assets/Resources/LagosMapData.json

The input should cover the chosen Lagos play area and contain OSM tags in feature properties.
Coordinates are projected locally in metres around central Lagos (6.5244, 3.3792).
Unity JsonUtility requires Vector2 points as {x,y} objects, not coordinate arrays.
"""
import json, math, re, sys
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


def local_point(pair):
    lon, lat = pair[:2]
    return [round((lon-ORIGIN_LON)*METRES_PER_DEG_LON, 2),
            round((lat-ORIGIN_LAT)*METRES_PER_DEG_LAT, 2)]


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


def feature_to_map_features(feature):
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
                 "points": [local_point(p) for p in line]}
                for line in lines if len(line) >= 2]

    # Closed waterways are exported by the downloader as Polygon features.
    # Handle them before the line-only waterway branch so they are not lost.
    if tags.get("waterway") or tags.get("natural") == "coastline":
        if polygon_rings:
            return [{"kind": "water", "name": name, "roadClass": "",
                     "width": 0, "height": 0,
                     "points": [local_point(p) for p in ring[:-1]]}
                    for ring in polygon_rings if len(ring) >= 4]
        return [{"kind": "waterline", "name": name, "roadClass": "",
                 "width": 8, "height": 0,
                 "points": [local_point(p) for p in line]}
                for line in lines if len(line) >= 2]

    building = tags.get("building")
    if building and polygon_rings:
        return [{"kind": "building", "name": name, "roadClass": "",
                 "width": 0, "height": height_for(tags),
                 "points": [local_point(p) for p in ring[:-1]]}
                for ring in polygon_rings if len(ring) >= 4]
    if polygon_rings:
        kind = "water" if tags.get("natural") == "water" else (
            "park" if tags.get("leisure") == "park" or
            tags.get("landuse") in ("grass", "recreation_ground") else "")
        if kind:
            return [{"kind": kind, "name": name, "roadClass": "",
                     "width": 0, "height": 0,
                     "points": [local_point(p) for p in ring[:-1]]}
                    for ring in polygon_rings if len(ring) >= 4]
    return []


def main():
    if len(sys.argv) != 3:
        raise SystemExit("Usage: convert_lagos_osm.py input.geojson output.json")
    source, output = map(Path, sys.argv[1:])
    raw = json.loads(source.read_text(encoding="utf-8"))
    features = []
    for feature in raw.get("features", []):
        features.extend(feature_to_map_features(feature))
    if not features:
        raise SystemExit("No usable OSM roads/buildings/water/park features found in input.")
    doc = {"source": "OpenStreetMap", "attribution": "© OpenStreetMap contributors (ODbL)",
           "originLat": ORIGIN_LAT, "originLon": ORIGIN_LON, "features": features}
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(doc, separators=(",", ":")), encoding="utf-8")
    counts = {k: sum(1 for f in features if f["kind"] == k)
              for k in ("road", "building", "water", "waterline", "park")}
    print("Wrote", len(features), "features to", output, counts)


if __name__ == "__main__":
    main()
