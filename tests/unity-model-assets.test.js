const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '..');

test('Unity model pipeline stages real repository GLBs into StreamingAssets', () => {
  const pipeline = fs.readFileSync(path.join(root, 'unity/Assets/Editor/CitygameModelAssetPipeline.cs'), 'utf8');
  for (const model of ['Male.glb', 'Female.glb', 'BMW.glb', 'Lambo.glb', 'airplane.glb', 'loja_esquina.glb']) {
    assert.ok(pipeline.includes('"' + model + '"'), 'missing staged model: ' + model);
  }
  assert.match(pipeline, /StreamingAssets", "Models"/);
  assert.match(pipeline, /IsValidGlb/);
  assert.match(pipeline, /File\.Copy\(sourcePath/);
});

test('runtime GLB catalogue loads from local StreamingAssets, not a disposable feature branch', () => {
  const library = fs.readFileSync(path.join(root, 'unity/Assets/Scripts/World/CitygameAssetLibrary.cs'), 'utf8');
  assert.match(library, /Application\.streamingAssetsPath/);
  assert.match(library, /BuildAssetUri\(entry\.File\)/);
  assert.doesNotMatch(library, /unity-android-workflow-fix/);
  assert.doesNotMatch(library, /raw\.githubusercontent\.com/);
  assert.match(library, /vehicle_aircraft/);
  assert.match(library, /character_superhero/);
});

test('Android build stages the asset library before generating and building the scene', () => {
  const build = fs.readFileSync(path.join(root, 'unity/Assets/Editor/CitygameAndroidBuild.cs'), 'utf8');
  assert.ok(build.indexOf('CitygameModelAssetPipeline.StageModels()') < build.indexOf('CitygameProjectSetup.CreateFoundationScene()'));
  assert.match(build, /BuildTarget\.Android/);
});
