# REALMWIDE world terrain data pipeline

## Terrain source and resolution

Use a properly licensed elevation raster for the selected region. The preferred global baseline is Copernicus DEM GLO-90: it has worldwide coverage at approximately 90 m and is described by its provider as free and open. Keep the original source name, acquisition/version information and required attribution in each map pack. The official Copernicus data documentation and licence must be checked for the exact product used:

- https://dataspace.copernicus.eu/explore-data/data-collections/copernicus-contributing-missions/collections-description/COP-DEM
- https://doi.org/10.5270/ESA-c5d3d65

A 90 m DEM is suitable for regional landforms, coastlines and broad elevation changes. It is not street-level terrain detail. Roads, junctions, parcels, buildings, sidewalks and other urban geometry must come from separately licensed vector/asset sources and be built on top of the terrain. Do not upscale 90 m data and describe it as higher-resolution source data.

Open-Meteo also documents a 90 m Copernicus GLO-90 point-elevation API (up to 100 coordinate pairs per request). That is useful for spot checks, not for downloading a complete raster heightmap: https://open-meteo.com/en/docs/elevation-api. Attribute both Copernicus and Open-Meteo when using its API output.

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
