'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const sourcePath = path.join(__dirname, '..', 'unity', 'Assets', 'Scripts', 'World', 'WorldMapPackImporter.cs');
const source = fs.readFileSync(sourcePath, 'utf8');

test('world map importer accepts optional feature arrays for terrain-only map packs', () => {
  assert.match(source, /WorldMapFeature\[\] features = doc\.features \?\? Array\.Empty<WorldMapFeature>\(\)/);
  assert.match(source, /foreach \(WorldMapFeature f in features\)/);
  assert.match(source, /roads == 0 && terrain == null/);
});

test('world map importer retains region-neutral resource loading and path validation', () => {
  assert.match(source, /TryBuild\(Transform parent, string resourcePath\)/);
  assert.match(source, /Resources\.Load<TextAsset>\(resourcePath\)/);
  assert.match(source, /resourcePath\.Contains\("\.\."\)/);
});

test('world map importer keeps DEM validation and terrain collider generation', () => {
  assert.match(source, /TryBuildTerrain\(root, doc\.terrain\)/);
  assert.match(source, /Terrain\.CreateTerrainGameObject\(terrainData\)/);
  assert.match(source, /TerrainCollider/);
});

test('Unity foundation scene prefers imported map geometry and keeps fallback explicit', () => {
  const setupPath = path.join(__dirname, '..', 'unity', 'Assets', 'Editor', 'CitygameProjectSetup.cs');
  const setup = fs.readFileSync(setupPath, 'utf8');
  assert.match(setup, /WorldMapPackImporter\.TryBuild\(mapRoot\.transform, "LagosMapData"\)/);
  assert.match(setup, /if \(!realWorldMapLoaded\)/);
  assert.match(setup, /LagosBlockGenerator\.Build/);
});
