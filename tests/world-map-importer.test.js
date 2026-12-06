'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const importerPath = path.join(__dirname, '..', 'unity', 'Assets', 'Scripts', 'World', 'WorldMapPackImporter.cs');
const source = fs.readFileSync(importerPath, 'utf8');

test('world map importer is region-agnostic and loads a selected Resources map pack', () => {
  assert.match(source, /class WorldMapPackImporter/);
  assert.match(source, /TryBuild\(Transform parent, string resourcePath\)/);
  assert.match(source, /Resources\.Load<TextAsset>\(resourcePath\)/);
  assert.match(source, /resourcePath\.Contains\("\.\."\)/);
  assert.match(source, /WorldMapDocument/);
  assert.match(source, /countryCode/);
});

test('world map importer handles road, building, water, waterline and park geometry', () => {
  for (const kind of ['road', 'building', 'water', 'waterline', 'park']) {
    assert.ok(source.includes('f.kind == "' + kind + '"'), 'missing geometry handler: ' + kind);
  }
  assert.match(source, /MeshCollider/);
  assert.match(source, /TriangulatePolygon/);
});

test('DEM terrain and per-vertex road elevations are supported', () => {
  assert.match(source, /WorldMapTerrainData/);
  assert.match(source, /TerrainData/);
  assert.match(source, /SetHeights/);
  assert.match(source, /TryBuildTerrain\(root, doc\.terrain\)/);
  assert.match(source, /float\[\] elevations/);
  assert.match(source, /float roadY = \(f\.elevations != null/);
  assert.match(source, /TerrainHeightAt\(root, terrain,/);
  assert.match(source, /static float TerrainHeightAt\(Transform root, Terrain terrain/);
  assert.doesNotMatch(source, /LagosMapFeature/);
});

test('Unity foundation scene uses the generic map-pack importer', () => {
  const setupPath = path.join(__dirname, '..', 'unity', 'Assets', 'Editor', 'CitygameProjectSetup.cs');
  const setup = fs.readFileSync(setupPath, 'utf8');
  assert.match(setup, /WorldMapPackImporter\.TryBuild\(mapRoot\.transform, "LagosMapData"\)/);
  assert.match(setup, /GetComponentInChildren<Terrain>/);
});

test('existing Lagos map entry point remains backward compatible', () => {
  assert.match(source, /class LagosRealMapImporter/);
  assert.match(source, /TryBuild\(parent, "LagosMapData"\)/);
});

test('generic importer does not hard-code a Lagos-only map resource', () => {
  const method = source.slice(source.indexOf('public static class WorldMapPackImporter'), source.indexOf('// Backward-compatible entry point'));
  assert.doesNotMatch(method, /Resources\.Load<TextAsset>\("LagosMapData"\)/);
  assert.doesNotMatch(method, /REAL LAGOS/);
});
