# REALMWIDE world terrain data pipeline

## Terrain source and resolution

Use a properly licensed elevation raster for the selected region. The preferred global baseline is Copernicus DEM GLO-90: it has worldwide coverage at approximately 90 m and is described by its provider as free and open. Keep the original source name, acquisition/version information and required attribution in each map pack. The official Copernicus data documentation and licence must be checked for the exact product used:

- https://dataspace.copernicus.eu/explore-data/data-collections/copernicus-contributing-missions/collections-description/COP-DEM
- https://doi.org/10.5270/ESA-c5d3d65

A 90 m DEM is suitable for regional landforms, coastlines and broad elevation changes. It is not street-level terrain detail. Roads, junctions, parcels, buildings, sidewalks and other urban geometry must come from separately licensed vector/asset sources and be built on top of the terrain. Do not upscale 90 m data and describe it as higher-resolution source data.

Open-Meteo also documents a 90 m Copernicus GLO-90 point-elevation API (up to 100 coordinate pairs per request). That is useful for spot checks, not for downloading a complete raster heightmap: https://open-meteo.com/en/docs/elevation-api. Attribute both Copernicus and Open-Meteo when using its API output.

## Exact alignment with Lagos OSM geometry

The Lagos OSM converter uses a fixed local coordinate frame centred at **6.5244° N, 3.3792° E**, with the same metre-per-degree constants declared in `tools/convert_lagos_osm.py`. Prepare the DEM with `tools/prepare_lagos_dem.py`; do not use a generic GIS export whose pixel bounds or projection were guessed independently.

Install its preprocessing dependencies on the machine doing the GIS work:

```sh
python -m pip install rasterio numpy
```

Download or obtain a licensed, georeferenced DEM GeoTIFF that covers the complete selected play-area bounding box, then run:

```sh
python tools/prepare_lagos_dem.py source-dem.tif lagos-core.pgm \\\
  --resolution 513 --bbox 6.42 3.30 6.55 3.50
```

The default bounding box matches `tools/download_lagos_osm.py`. The script samples each DEM grid point by converting it through the exact inverse of the OSM converter's local coordinate formula. It writes a north-up 16-bit PGM and a companion `.metadata.json` containing the actual local bounds and elevation range. It fails rather than filling missing/NoData samples with invented elevations.

Download and convert OSM features for the same bbox:

```sh
python tools/download_lagos_osm.py lagos-osm.geojson 6.42 3.30 6.55 3.50
python tools/convert_lagos_osm.py lagos-osm.geojson lagos-osm-map.json
```

Use the metadata values—not example numbers—to build one combined map pack. Set `sizeX` to `max_x - min_x`, `sizeZ` to `max_z - min_z`, and use the metadata minimum/maximum elevations. Set the origin to `6.5244` and `3.3792`. Supply the OSM document through `--features`; the builder verifies that both sources share the same origin and preserves the road/building/water features:

```sh
node scripts/build-world-map-pack.js --input lagos-core.pgm \\\
  --output unity/Assets/Resources/LagosMapData.json \\\
  --regionId lagos-core --countryCode NG \\\
  --source "Copernicus DEM GLO-90" \\\
  --attribution "Contains Copernicus DEM data; © OpenStreetMap contributors (ODbL)" \\\
  --minElevation ACTUAL_MIN --maxElevation ACTUAL_MAX \\\
  --sizeX ACTUAL_SIZE_X --sizeZ ACTUAL_SIZE_Z \\\
  --originLat 6.5244 --originLon 3.3792 --features lagos-osm-map.json
```

Replace every `ACTUAL_...` placeholder with values from the generated metadata. The DEM prep script samples the source raster directly at the OSM local-grid coordinates, so no separate guessed reprojection or origin offset is introduced.

## Heightmap conversion

The dependency-free Node converter accepts a binary PGM (P5) grayscale heightmap. Export a DEM raster to a square 16-bit grayscale PGM in a GIS tool, scaling the valid minimum elevation to 0 and maximum elevation to 65535. Use a square 2^n + 1 resolution from 33 through 513. Do not silently encode NoData pixels as zero; fill or mask them in the GIS preprocessing step and retain the source metadata.

Example:

```sh
node scripts/build-world-map-pack.js \
  --input terrain-513.pgm \
  --output unity/Assets/Resources/LagosMapData.json \
  --regionId lagos-core \
  --countryCode NG \
  --source "Copernicus DEM GLO-90" \
  --attribution "Contains Copernicus DEM data; see the Copernicus DEM licence" \
  --minElevation 0 \
  --maxElevation 180 \
  --sizeX 46080 \
  --sizeZ 46080 \
  --originLat 6.52 \
  --originLon 3.37
```

Replace the example elevation range, world dimensions and origin with values measured from the actual clipped raster. Do not copy example values as if they describe the real Lagos tile. The DEM must be clipped/reprojected to the exact same projected local-metre bounds and orientation used to encode the map feature `points`; `originLat` and `originLon` are metadata, not an automatic GIS reprojection or alignment transform. If the terrain and OSM feature coordinates do not share the same local origin and extents, roads/buildings will not line up with the landscape. The converter flips north-up PGM rows into Unity's heightmap row order by default; pass `--keep-row-order` only when the input has already been oriented for Unity.

The generated map pack stores normalized height samples, vertical range in `terrain.size.y`, and the real minimum elevation in `terrain.baseElevation`. Unity places the Terrain at that base elevation. The map pack is placed under `Assets/Resources`, and the resource filename must match the resource key used by the scene setup (currently `LagosMapData`).

## Quality gates

Run `node --test` for converter and regression tests. In Unity, run **Citygame → World Tools → Validate Map Packs** before generating the foundation scene. The validator checks metadata, 2^n+1 dimensions, sample count, normalized sample range and finite base elevation. A valid map pack still requires a Unity Editor scene/visual check; automated data validation is not proof of visual correctness.
