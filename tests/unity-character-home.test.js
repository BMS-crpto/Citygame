const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '..');
const read = (relative) => fs.readFileSync(path.join(root, relative), 'utf8');

test('player character profile exposes validated GLB model selection', () => {
  const profile = read('unity/Assets/Scripts/World/CitygamePlayerCharacterProfile.cs');
  const binder = read('unity/Assets/Scripts/World/CitygameAssetLibrary.cs');
  const setup = read('unity/Assets/Editor/CitygameProjectSetup.cs');
  assert.match(profile, /CitygameAssetLibrary\.Contains\(modelId\)/);
  assert.match(profile, /binder\.Configure\(modelId\)/);
  assert.match(binder, /public string AssetId => assetId/);
  assert.match(binder, /int request = \+\+loadRequest/);
  assert.match(binder, /report\.HasRenderableMesh/);
  assert.match(setup, /AddComponent<CitygamePlayerCharacterProfile>/);
});

test('imported character load failures preserve procedural fallback', () => {
  const binder = read('unity/Assets/Scripts/World/CitygameAssetLibrary.cs');
  assert.match(binder, /if \(!success\)[\s\S]*?Destroy\(candidate\.gameObject\)/);
  assert.match(binder, /fallback\.gameObject\.SetActive\(false\)/);
  assert.match(binder, /not animation-ready[\s\S]*?static until a valid rig/);
});

test('owned home entrance has animated door and transition hooks', () => {
  const portal = read('unity/Assets/Scripts/World/PlayerHomePortal.cs');
  const runtime = read('unity/Assets/Scripts/Game/CitygameRuntime.cs');
  assert.match(portal, /public void SetDoorOpen\(bool open\)/);
  assert.match(portal, /Mathf\.MoveTowards\(doorBlend/);
  assert.match(portal, /Animated front door hinge/);
  assert.match(portal, /Player Home front window trim/);
  assert.match(runtime, /activePlayerHomePortal\.SetDoorOpen\(true\)/);
  assert.match(runtime, /activePlayerHomePortal\.SetDoorOpen\(false\)/);
});

test('vehicle mechanics track and apply engine, tyre and brake condition', () => {
  const vehicle = read('unity/Assets/Scripts/World/RideableCar.cs');
  assert.match(vehicle, /EngineConditionPercent/);
  assert.match(vehicle, /TyreConditionPercent/);
  assert.match(vehicle, /BrakeConditionPercent/);
  assert.match(vehicle, /engineConditionPercent = Mathf\.Max\(0f, engineConditionPercent - distance/);
  assert.match(vehicle, /tyreConditionPercent = Mathf\.Max\(0f, tyreConditionPercent - distance/);
  assert.match(vehicle, /float brakePower = Mathf\.Lerp/);
  assert.match(vehicle, /public void Repair\(\)[\s\S]*?brakeConditionPercent = 100f/);
  const runtime = read('unity/Assets/Scripts/Game/CitygameRuntime.cs');
  assert.match(runtime, /serviceCar\.MechanicalStatus/);
});

test('player home interior uses staged GLB props with procedural fallback', () => {
  const library = read('unity/Assets/Scripts/World/CitygameAssetLibrary.cs');
  const home = read('unity/Assets/Scripts/World/PlayerHomeInterior.cs');
  assert.match(library, /public static void DressHome\(Transform root\)/);
  for (const id of ['prop_closet', 'prop_phone', 'prop_dryer', 'prop_computer'])
    assert.ok(library.includes('"' + id + '"'));
  assert.match(home, /CitygameInteriorAssetDressing\.DressHome\(root\.transform\)/);
});
