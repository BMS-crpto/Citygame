'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.join(__dirname, '..');
const importer = fs.readFileSync(path.join(root, 'unity/Assets/Scripts/World/WorldMapPackImporter.cs'), 'utf8');
const setup = fs.readFileSync(path.join(root, 'unity/Assets/Editor/CitygameProjectSetup.cs'), 'utf8');

test('world map importer accepts omitted feature arrays when valid terrain exists', () => {
  assert.match(importer, /WorldMapFeature\[\] features = doc\.features \?\? Array\.Empty<WorldMapFeature>\(\)/);
  assert.match(importer, /foreach \(WorldMapFeature f in features\)/);
  assert.match(importer, /roads == 0 && terrain == null/);
});

test('world map importer keeps safe region-neutral resource loading', () => {
  assert.match(importer, /TryBuild\(Transform parent, string resourcePath, string expectedCountryCode = null, string expectedRegionId = null, string roadProfileId = null, string architectureProfileId = null\)/);
  assert.match(importer, /Resources\.Load<TextAsset>\(resourcePath\)/);
  assert.match(importer, /resourcePath\.Contains\("\.\."\)/);
});

test('world map importer retains DEM validation and collider generation', () => {
  assert.match(importer, /TryBuildTerrain\(root, doc\.terrain\)/);
  assert.match(importer, /Terrain\.CreateTerrainGameObject\(terrainData\)/);
  assert.match(importer, /TerrainCollider/);
  assert.match(importer, /source\.baseElevation/);
});

test('Unity scene uses imported map geometry before the documented fallback', () => {
  assert.match(setup, /WorldMapPackImporter\.TryBuild\(mapRoot\.transform, activeRegion\.mapResourcePath, activeRegion\.countryCode, activeRegion\.regionId, activeRegion\.roadProfileId, activeRegion\.architectureProfileId\)/);
  assert.match(setup, /if \(!realRegionLoaded\)/);
  assert.match(setup, /LagosBlockGenerator\.Build/);
});

test('OSM road ways are batched into bounded mobile mesh chunks', () => {
  assert.match(importer, /static int BuildRoads\(Transform root, WorldMapFeature\[\] features/);
  assert.match(importer, /const int maxChunkVertices = 60000/);
  assert.match(importer, /OSM Roads • Batch/);
  assert.match(importer, /int roads = BuildRoads\(root, features, road, terrain\)/);
});

test('real DEM scene disables overlapping greybox ground and terrain-aligns spawn', () => {
  assert.match(setup, /floor\.SetActive\(false\)/);
  assert.match(setup, /importedTerrain\.SampleHeight\(spawnPoint\)/);
});

test('OSM roads build batched raised sidewalks, kerbs and dashed lane markings', () => {
  assert.match(importer, /BuildRoadDetails\(root, features, sidewalk, roadMarking, terrain, roadProfileId\)/);
  assert.match(importer, /static void BuildRoadDetails\(/);
  assert.match(importer, /Batched raised sidewalks and kerbs/);
  assert.match(importer, /OSM Lane Markings/);
  assert.match(importer, /feature\.roadClass == "primary"/);
  assert.match(importer, /feature\.roadClass != "footway"/);
  assert.match(importer, /roadProfileId\.StartsWith\("us-"/);
  assert.match(importer, /roadProfileId\.StartsWith\("gb-"/);
  assert.match(setup, /activeRegion\.roadProfileId/);
  assert.match(importer, /const float kerbHeight = 0\.12f/);
  assert.match(importer, /const float dashLength = 3f/);
  assert.match(importer, /const float cycleLength = 8f/);
  assert.match(importer, /walkVertices\.Count \+ 24 > maxChunkVertices/);
});

test('OSM road junctions are clustered and rendered as shared mobile geometry', () => {
  const junctions = fs.readFileSync(path.join(root, 'unity/Assets/Scripts/World/WorldMapJunctionBuilder.cs'), 'utf8');
  assert.match(importer, /WorldMapJunctionBuilder\.Build\(root, features, road, terrain\)/);
  assert.match(junctions, /const float CellSize = 3f/);
  assert.match(junctions, /distinctDirections\.Count < 3/);
  assert.match(junctions, /OSM Road Junctions/);
  assert.match(junctions, /MeshCollider/);
  assert.match(junctions, /SampleHeight\(root, terrain, point\)/);
});

test('world region catalog carries independent country content profiles', () => {
  const catalog = fs.readFileSync(path.join(root, 'unity/Assets/Scripts/World/WorldRegionCatalog.cs'), 'utf8');
  const active = JSON.parse(fs.readFileSync(path.join(root, 'unity/Assets/Resources/WorldRegions/ActiveWorldRegion.json'), 'utf8'));
  for (const field of ['architectureProfileId', 'roadProfileId', 'vehicleProfileId', 'cultureProfileId', 'climateProfileId', 'languageProfileId']) {
    assert.match(catalog, new RegExp('public string ' + field));
    assert.ok(active[field], 'active region must define ' + field);
  }
  assert.equal(active.countryCode, 'NG');
  assert.equal(active.regionId, 'lagos-core');
  assert.equal(active.mapResourcePath, 'LagosMapData');
});

test('scene setup does not generate Lagos fallback content for another country', () => {
  assert.match(setup, /if \(activeRegion\.countryCode == "NG"\)/);
  assert.match(setup, /No foreign-region Lagos fallback will be generated/);
  assert.match(setup, /WorldRegionCatalog\.TryLoadActive/);
});

test('map importer rejects a region pack whose country or region identity mismatches', () => {
  assert.match(importer, /expectedCountryCode = null, string expectedRegionId = null, string roadProfileId = null/);
  assert.match(importer, /doc\.countryCode, expectedCountryCode/);
  assert.match(importer, /doc\.regionId, expectedRegionId/);
  assert.match(importer, /World map country code does not match/);
  assert.match(importer, /World map region ID does not match/);
});


test('three launch countries have distinct regional profiles and initial city lists', () => {
  const catalogCode = fs.readFileSync(path.join(root, 'unity/Assets/Scripts/World/WorldRegionCatalog.cs'), 'utf8');
  const launch = JSON.parse(fs.readFileSync(path.join(root, 'unity/Assets/Resources/WorldRegions/LaunchCountries.json'), 'utf8'));
  assert.match(catalogCode, /TryLoadLaunchCountries/);
  assert.match(catalogCode, /IsLaunchRegion/);
  assert.match(catalogCode, /selectedRegion\.availability != "available"/);
  assert.equal(launch.regions.length, 3);
  assert.deepEqual(launch.regions.map(region => region.countryCode).sort(), ['GB', 'NG', 'US']);
  assert.equal(launch.regions.find(region => region.countryCode === 'NG').availability, 'available');
  assert.equal(launch.regions.find(region => region.countryCode === 'GB').availability, 'planned');
  assert.equal(launch.regions.find(region => region.countryCode === 'US').availability, 'planned');
  const active = JSON.parse(fs.readFileSync(path.join(root, 'unity/Assets/Resources/WorldRegions/ActiveWorldRegion.json'), 'utf8'));
  assert.equal(active.availability, 'available');
  for (const region of launch.regions) {
    for (const field of ['architectureProfileId', 'roadProfileId', 'vehicleProfileId', 'cultureProfileId', 'climateProfileId', 'languageProfileId']) {
      assert.ok(region[field], region.countryCode + ' missing ' + field);
    }
    assert.ok(region.initialCities.length >= 3);
  }
});

test('scene setup only accepts configured launch regions and avoids applying Lagos weather globally', () => {
  assert.match(setup, /WorldRegionCatalog\.IsLaunchRegion\(activeRegion\)/);
  assert.match(setup, /if \(activeRegion\.countryCode == "NG"\)\s*gameSystems\.AddComponent<LagosWeatherSystem>\(\)/);
  assert.doesNotMatch(setup, /gameSystems\.AddComponent<LagosWeatherSystem>\(\);\s*if/);
});

test('imported building shells use region-aware roofline profiles without extra detail objects', () => {
  assert.match(importer, /architectureProfileId = null/);
  assert.match(importer, /MakeFootprint\(root, f, building, terrain, architectureProfileId\)/);
  assert.match(importer, /ArchitectureParapetHeight\(architectureProfileId\)/);
  assert.match(importer, /StartsWith\("gb-"/);
  assert.match(importer, /StartsWith\("us-"/);
  assert.match(importer, /OSM architectural building shell/);
  assert.match(setup, /activeRegion\.architectureProfileId/);
});
