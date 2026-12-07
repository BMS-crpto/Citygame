# REALMWIDE world terrain data pipeline

## Terrain source and resolution

Use a properly licensed elevation raster for the selected region. The preferred global baseline is Copernicus DEM GLO-90: it has worldwide coverage at approximately 90 m and is described by its provider as free and open. Keep the original source name, acquisition/version information and required attribution in each map pack. The official Copernicus data documentation and licence must be checked for the exact product used:

- https://dataspace.copernicus.eu/explore-data/data-collections/copernicus-contributing-missions/collections-description/COP-DEM
- https://doi.org/10.5270/ESA-c5d3d65

A 90 m DEM is suitable for regional landforms, coastlines and broad elevation changes. It is not street-level terrain detail. Roads, junctions, parcels, buildings, sidewalks and other urban geometry must come from separately licensed vector/asset sources and be built on top of the terrain. Do not upscale 90 m data and describe it as higher-resolution source data.

Open-Meteo also documents a 90 m Copernicus GLO-90 point-elevation API (up to 100 coordinate pairs per request). That is useful for spot checks, not for downloading a complete raster heightmap: https://open-meteo.com/en/docs/elevation-api. Attribute both Copernicus and Open-Meteo when using its API output.

## Acquiring the real Lagos GLO-90 source tile

The selected play-area bounds (6.42–6.55° N, 3.30–3.50° E) fall within the Copernicus GLO-90 one-degree tile whose south-west grid corner is 6° N, 3° E. The expected tile identifier is `Copernicus_DSM_COG_30_N06_00_E003_00_DEM`. Copernicus documents the GLO-90 public S3 bucket, one-degree tile layout, and Cloud-Optimized GeoTIFF format in its bucket readme.

Download the source tile without adding the binary to Git:

```sh
python tools/download_copernicus_lagos_dem.py --output data/dem/lagos-glo90.tif
```

The downloader streams to a temporary file, checks the TIFF signature and minimum size, then atomically renames the completed download. It writes a source-provenance JSON file beside the raster. If the object path is unavailable, the downloader stops with an error; do not substitute a different tile or fabricate a heightmap. Confirm the downloaded file's geographic bounds and CRS before running the preparation step.

The S3 source is public and does not require AWS credentials. Preserve the Copernicus attribution and licence information with the resulting map pack. The source is a digital surface model, not a bare-earth street survey. Copernicus notes that ocean areas may not have tiles; inspect NoData coverage before sampling. The current preparation tool intentionally rejects masked samples rather than silently treating missing data as land or zero elevation.

## Exact alignment with Lagos OSM geometry

The Lagos OSM converter uses a fixed local coordinate frame centred at **6.5244° N, 3.3792° E**, with the same metre-per-degree constants declared in `tools/convert_lagos_osm.py`. Prepare the DEM with `tools/prepare_lagos_dem.py`; do not use a generic GIS export whose pixel bounds or projection were guessed independently.

Install its preprocessing dependencies on the machine doing the GIS work:

```sh
python -m pip install rasterio numpy
```

Download or obtain a licensed, georeferenced DEM GeoTIFF that covers the complete selected play-area bounding box, then run:

```sh
python tools/prepare_lagos_dem.py source-dem.tif lagos-core.pgm \
  --resolution 513 --bbox 6.42 3.30 6.55 3.50
```

The default bounding box matches `tools/download_lagos_osm.py`. The script samples each DEM grid point by converting it through the exact inverse of the OSM converter's local coordinate formula. It writes a north-up 16-bit PGM and a companion `.metadata.json` containing the actual local bounds and elevation range. It fails rather than filling missing/NoData samples with invented elevations.

Download and convert OSM features for the same bbox:

```sh
python tools/download_lagos_osm.py lagos-osm.geojson 6.42 3.30 6.55 3.50
python tools/convert_lagos_osm.py lagos-osm.geojson lagos-osm-map.json
```

Use the metadata values—not example numbers—to build one combined map pack. Set `sizeX` to `max_x - min_x`, `sizeZ` to `max_z - min_z`, and use the metadata minimum/maximum elevations. Set the origin to `6.5244` and `3.3792`. Supply the OSM document through `--features`; the builder verifies that both sources share the same origin. The generic map-pack builder preserves supplied features; the mobile Lagos bootstrap builder currently selects roads, water, waterways and parks only. Building footprints are deliberately deferred until a batched/instanced building renderer is available:

```sh
node scripts/build-world-map-pack.js --input lagos-core.pgm \
  --output unity/Assets/Resources/LagosMapData.json \
  --regionId lagos-core --countryCode NG \
  --source "Copernicus DEM GLO-90" \
  --attribution "Contains Copernicus DEM data; © OpenStreetMap contributors (ODbL)" \
  --minElevation ACTUAL_MIN --maxElevation ACTUAL_MAX \
  --sizeX ACTUAL_SIZE_X --sizeZ ACTUAL_SIZE_Z \
  --originLat 6.5244 --originLon 3.3792 \
  --terrainOriginX ACTUAL_MIN_X --terrainOriginZ ACTUAL_MIN_Z \
  --features lagos-osm-map.json
```

Replace every `ACTUAL_...` placeholder with values from the generated metadata. The DEM prep script samples the source raster directly at the OSM local-grid coordinates, so no separate guessed reprojection or origin offset is introduced.

## Heightmap conversion

The DEM preparation script writes a north-up, 16-bit binary PGM. The Node builder flips those rows into Unity's heightmap order by default. The generated terrain payload also stores its local X/Z origin; the Unity importer uses that origin so the terrain footprint aligns with the OSM roads and buildings, including negative local coordinates west/south of the map origin.

Use the exact min_x, min_z, max_x, max_z, and elevation values from the preparation metadata. If the DEM contains NoData in the selected area, the preparation script stops. Do not replace missing values with arbitrary zero elevations; resolve the coverage/mask in a documented GIS preprocessing step first.

## Quality gates

Run `node --test` for converter and regression tests. In Unity, run **Citygame → World Tools → Validate Map Packs** before generating the foundation scene. The validator checks metadata, 2^n+1 dimensions, sample count, normalized sample range and finite base elevation. A valid map pack still requires a Unity Editor scene/visual check; automated data validation is not proof of visual correctness.

## Current Lagos integration

The active `realmwide-unity-core-integration` branch now contains the acquired Copernicus GLO-90 tile prepared as a 513 × 513 Unity heightmap and combined with aligned OpenStreetMap geometry in `unity/Assets/Resources/LagosMapData.json`.

The current validated map pack contains:
- 263,169 normalized DEM height samples over approximately 22.12 km × 14.45 km.
- 18,241 road ways, 673 waterway/coastline lines, 29 water polygons and 153 park/green-space polygons.
- A shared local coordinate frame centred at 6.5244° N, 3.3792° E.
- Copernicus DEM and OpenStreetMap attribution metadata.

GLO-90's source sampling is approximately 90 m. The 513 × 513 Unity heightmap is a resampled grid for the terrain renderer; it does not create new source detail beyond the original DEM.

The runtime importer batches OSM road ways into mesh/collider chunks rather than creating one GameObject per road. The foundation-scene generator disables its overlapping greybox ground when the real DEM terrain loads and places the player above the sampled terrain height.

Automated data generation and JSON schema validation have passed. Unity Editor visual validation and on-device Android gameplay remain outstanding; the Unity Android workflow currently cannot enter the build because a valid Unity activation secret is not configured.


## Road junction geometry (current implementation)

The runtime importer now calls `WorldMapJunctionBuilder` after batching the OSM road strips. The builder groups road endpoints in a 3 m spatial grid, collapses near-parallel directions into one approach, and creates a shared terrain-sampled paved pad only when at least three distinct approaches meet. Junction pads share one mesh, renderer and collider rather than creating one object per intersection.

This is an initial topology pass, not a complete road-engineering system. It does not yet infer every mid-segment crossing, construct lane-specific turning geometry, or add sidewalks, curbs, crosswalks, traffic lights, roundabout islands, bridges or tunnels. Spatial clustering can also combine nearby endpoints that fall into the same grid cell, so visual review against the source OSM network is required before treating junction placement as production-ready.



### Road surface and streetscape generation

The Unity map importer batches OSM road surfaces into bounded meshes and adds shared junction pads. It also generates batched raised pedestrian walks, kerb faces and dashed centre-line markings from road geometry. Sidewalks are restricted to wider urban road classes; footways, paths, tracks and pedestrian-only ways do not receive a second sidewalk layer. Walk surfaces have mesh colliders so they can be traversed rather than being decorative-only.

Road detailing uses the selected region's `roadProfileId`:
- Nigeria/Lagos uses a neutral pale road marking and the 1.45 m starter sidewalk width.
- United Kingdom uses pale markings and a 1.65 m starter sidewalk width.
- United States uses yellow centre markings and a 1.8 m starter sidewalk width.

These are starter visual profiles, not complete national traffic-law implementations. Lane direction, junction signal phases, signs, crossings, parking rules and vehicle behaviour still need their own region-aware systems and in-engine validation. OSM road class and source width remain the primary inputs to road geometry.

## Country-specific world profiles

The Unity foundation scene no longer selects Lagos by hard-coded resource name. It reads `Assets/Resources/WorldRegions/ActiveWorldRegion.json` through `WorldRegionCatalog`. The profile identifies the country and region, map resource, and separate architecture, road, vehicle, culture, climate and language profile IDs. The importer checks that the selected map pack's `countryCode` and `regionId` match the active profile before building geometry.

To add another country/region, create a separate profile and a separately sourced map pack. Give it its own architecture/asset catalogue, road rules and traffic side, vehicle set, culture/language configuration and climate configuration. Do not reuse Lagos OSM geometry, Lagos district generation or Lagos-specific asset sets as a substitute. Shared player, networking, economy, interaction and mission systems remain common across regions.

The active profile currently selects **Nigeria / Lagos** only. The catalog and identity checks are implemented, but additional country map packs and their unique content profiles have not yet been acquired or integrated. A valid profile alone does not make another country playable.


## Three-country launch catalogue

The first launch catalogue is stored in `Assets/Resources/WorldRegions/LaunchCountries.json`. It defines Nigeria (NG), the United Kingdom (GB) and the United States (US), each with separate architecture, road/traffic, vehicle, culture, climate and language profile identifiers plus initial city targets. Nigeria/Lagos is marked `available`; the UK and USA are marked `planned` until their own sourced map packs and region-specific content are integrated. The active-region loader rejects a planned region, so a profile cannot accidentally make an unfinished country appear playable. All three regions use the same shared Unity gameplay foundation; they are not separate game projects.

The catalogue is configuration groundwork, not a claim that all three countries are already built. Only the Lagos map pack is currently present. The UK and USA map resources named in the catalogue are planned identifiers and do not yet exist.


## Region-aware building shells (initial milestone)

Imported OSM building footprints now receive a low-cost roof parapet whose height is selected from the active region's `architectureProfileId`. The parapet is appended to the existing building mesh and collider; it does not create one extra GameObject per facade detail. The current starter silhouettes are 0.46 m for Nigeria/Lagos and unknown profiles, 0.32 m for the UK profile, and 0.58 m for the US profile.

This is deliberately a first architectural distinction, not a complete national building library. The importer still extrudes OSM footprints using mapped height values (with a safe minimum), and does not yet provide detailed window materials, balconies, doors, roof equipment, building-use-specific interiors, or authored landmark models. The Lagos fallback block also remains a greybox/procedural showcase. These limitations must be addressed with licensed GLB building assets, batched facade detailing, and in-engine scene review before calling the city visually production-ready.
