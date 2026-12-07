#!/usr/bin/env node
'use strict';

// Builds the Unity JsonUtility map resource from the validated Copernicus PGM
// and its sidecar metadata. OSM features are merged when an aligned feature
// document is supplied; terrain-only packs remain valid during DEM bring-up.
const fs = require('node:fs');
const path = require('node:path');
const { parsePgm, buildMapPack } = require('../scripts/build-world-map-pack');

function main(argv) {
  const input = argv[0] || 'data/dem/lagos-heightmap.pgm';
  const output = argv[1] || 'unity/Assets/Resources/LagosMapData.json';
  const metadataPath = argv[2] || input + '.metadata.json';
  const featuresPath = argv[3] || null;
  const metadata = JSON.parse(fs.readFileSync(metadataPath, 'utf8'));
  const pgm = parsePgm(fs.readFileSync(input));
  const bounds = metadata.local_bounds_metres;
  const size = metadata.terrain_size;
  const minElevation = Number(metadata.min_elevation_metres);
  const maxElevation = Number(metadata.max_elevation_metres);
  const origin = metadata.origin;
  if (!bounds || !size || !origin ||
      ![size.x, size.z, minElevation, maxElevation, origin.lat, origin.lon,
        bounds.min_x, bounds.min_z].every(Number.isFinite) ||
      maxElevation <= minElevation) {
    throw new Error('Heightmap metadata is missing finite terrain dimensions, elevations, or origin.');
  }

  const options = {
    regionId: 'lagos-core',
    countryCode: 'NG',
    source: 'Copernicus DEM GLO-90',
    attribution: 'Terrain: Copernicus DEM GLO-90 (retain Copernicus licence and attribution). Map features: © OpenStreetMap contributors (ODbL).',
    minElevation,
    maxElevation,
    sizeX: size.x,
    sizeZ: size.z,
    originLat: origin.lat,
    originLon: origin.lon,
    terrainOriginX: bounds.min_x,
    terrainOriginZ: bounds.min_z,
    flipY: true
  };
  if (featuresPath) {
    const featureDocument = JSON.parse(fs.readFileSync(featuresPath, 'utf8'));
    if (!featureDocument || !Array.isArray(featureDocument.features))
      throw new Error('OSM feature input must contain a features array.');
    if (Math.abs(Number(featureDocument.originLat) - origin.lat) > 0.000001 ||
        Math.abs(Number(featureDocument.originLon) - origin.lon) > 0.000001)
      throw new Error('OSM features and DEM must share the exact local coordinate origin.');
    // Keep this first mobile terrain pass focused on transport and natural
    // geography. Building footprints are deferred until a batched/instanced
    // renderer is ready; thousands of individual mesh objects are not viable.
    options.features = featureDocument.features.filter(feature =>
      feature && ['road', 'water', 'waterline', 'park'].includes(feature.kind));
    if (!options.features.some(feature => feature.kind === 'road'))
      throw new Error('OSM feature extract contains no usable roads.');
  }

  const document = buildMapPack(pgm, options);
  const destination = path.resolve(output);
  fs.mkdirSync(path.dirname(destination), { recursive: true });
  fs.writeFileSync(destination, JSON.stringify(document));
  console.log(JSON.stringify({
    output: destination,
    resolution: document.terrain.resolution,
    sampleCount: document.terrain.heights.length,
    terrainSize: document.terrain.size,
    terrainOrigin: document.terrain.origin,
    featureCount: document.features.length,
    featureCounts: document.features.reduce((counts, feature) => { counts[feature.kind] = (counts[feature.kind] || 0) + 1; return counts; }, {}),
    elevationRange: [minElevation, maxElevation]
  }, null, 2));
}

try { main(process.argv.slice(2)); }
catch (error) {
  console.error(error.message);
  process.exitCode = 1;
}
