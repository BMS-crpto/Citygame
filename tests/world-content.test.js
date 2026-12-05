const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const readJson = name => JSON.parse(fs.readFileSync(path.join(__dirname, '..', 'public', name), 'utf8'));

test('global region registry has one current playable flagship and expandable future regions', () => {
  const manifest = readJson('world-regions.json');
  assert.equal(manifest.schemaVersion, 1);
  assert.equal(manifest.defaultRegionId, 'ng-lagos');
  const ids = manifest.regions.map(region => region.id);
  assert.equal(new Set(ids).size, ids.length, 'region IDs must be unique');
  const current = manifest.regions.filter(region => region.releaseState === 'current' && region.playable);
  assert.deepEqual(current.map(region => region.id), ['ng-lagos']);
  for (const id of ['us-new-york', 'ca-toronto', 'au-sydney']) {
    const region = manifest.regions.find(item => item.id === id);
    assert.ok(region, id + ' should be registered for future expansion');
    assert.equal(region.playable, false, id + ' must not be advertised as implemented');
    assert.equal(region.releaseState, 'planned');
  }
});

test('world activity catalog defines reusable animation and movement contracts without claiming completion', () => {
  const catalog = readJson('world-activities.json');
  assert.equal(catalog.status, 'design-catalog');
  assert.ok(catalog.activities.length >= 8);
  const ids = catalog.activities.map(activity => activity.id);
  assert.equal(new Set(ids).size, ids.length, 'activity IDs must be unique');
  const skiing = catalog.activities.find(activity => activity.id === 'skiing');
  assert.ok(skiing, 'skiing must be included');
  assert.ok(skiing.animationProfile.includes('ski-glide'));
  assert.ok(skiing.animationProfile.includes('ski-turn-left'));
  assert.ok(skiing.activityLoop.includes('take-ski-lift'));
  for (const activity of catalog.activities) {
    assert.equal(activity.status, 'planned');
    assert.ok(activity.name && activity.category && activity.movementProfile);
    assert.ok(Array.isArray(activity.animationProfile) && activity.animationProfile.length > 0);
    assert.ok(Array.isArray(activity.activityLoop) && activity.activityLoop.length > 0);
    assert.equal(activity.multiplayer, true);
  }
});
