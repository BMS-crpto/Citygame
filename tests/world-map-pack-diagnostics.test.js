'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.join(__dirname, '..');
const diagnosticsPath = path.join(root, 'unity/Assets/Editor/WorldMapPackDiagnostics.cs');
const setupPath = path.join(root, 'unity/Assets/Editor/CitygameProjectSetup.cs');
const diagnostics = fs.readFileSync(diagnosticsPath, 'utf8');
const setup = fs.readFileSync(setupPath, 'utf8');

test('world map QA exposes an editor validation command', () => {
  assert.match(diagnostics, /Citygame\/World Tools\/Validate Map Packs/);
  assert.match(diagnostics, /AssetDatabase\.FindAssets/);
});

test('world map QA refuses to pretend missing DEM data is real terrain', () => {
  assert.match(diagnostics, /Elevation terrain payload is missing/);
  assert.match(diagnostics, /neither valid elevation terrain nor usable road geometry/);
});

test('world map QA validates heightmap resolution, dimensions and sample ranges', () => {
  assert.match(diagnostics, /resolution >= 33 && resolution <= 513/);
  assert.match(diagnostics, /resolution \* resolution/);
  assert.match(diagnostics, /height < 0f \|\| height > 1f/);
});

test('scene setup documents missing source map data and keeps fallback explicit', () => {
  assert.match(setup, /Real Lagos map data is not installed/);
  assert.match(setup, /fallback greybox/);
});
