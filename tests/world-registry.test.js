'use strict';

const { test } = require('node:test');
const assert = require('node:assert/strict');
const {
  REGIONS, ANIMATION_CATALOG, getRegion, isRegionPlayable, getWorldManifest
} = require('../lib/world-registry');

test('global registry starts in Lagos and lists future international regions', () => {
  const manifest = getWorldManifest();
  assert.equal(manifest.defaultRegion, 'ng-lagos');
  assert.deepEqual(manifest.regions.map(region => region.id), [
    'ng-lagos', 'us-new-york', 'ca-toronto', 'au-sydney'
  ]);
  assert.equal(manifest.regions[0].selectable, true);
  assert.ok(manifest.regions.slice(1).every(region => region.selectable === false));
});

test('only shipped map regions are playable', () => {
  assert.equal(isRegionPlayable('ng-lagos'), true);
  assert.equal(isRegionPlayable('us-new-york'), false);
  assert.equal(isRegionPlayable('ca-toronto'), false);
  assert.equal(isRegionPlayable('au-sydney'), false);
  assert.equal(isRegionPlayable('not-a-region'), false);
  assert.equal(getRegion('not-a-region'), null);
});

test('future winter and coastal regions declare compatible activities', () => {
  assert.ok(getRegion('ca-toronto').activities.includes('winter-sports'));
  assert.ok(getRegion('au-sydney').activities.includes('surf'));
  assert.ok(getRegion('ng-lagos').activities.includes('beach'));
});

test('animation contracts include skiing, snowboarding and varied movement', () => {
  const activities = ANIMATION_CATALOG.activities;
  for (const id of ['skiing', 'snowboarding', 'skateboarding', 'rollerSkating', 'surfing', 'swimming', 'dance', 'parkour', 'social']) {
    assert.ok(activities[id], id + ' animation contract should exist');
    assert.ok(activities[id].requiredClips.length > 0, id + ' needs a minimum playable clip set');
  }
  assert.ok(activities.skiing.requiredClips.includes('ski-glide'));
  assert.ok(activities.snowboarding.requiredClips.includes('board-glide'));
});

test('world manifest exposes streaming rules without enabling unfinished maps', () => {
  const manifest = getWorldManifest();
  assert.equal(manifest.streaming.loadRadiusChunks, 2);
  assert.equal(manifest.streaming.keepPlayerIdentityAcrossRegions, true);
  assert.equal(manifest.regions.find(region => region.id === 'us-new-york').status, 'planned');
});

test('unknown region lookups never silently fall back to a different city', () => {
  assert.equal(getRegion('ca-vancouver'), null);
  assert.equal(isRegionPlayable('ca-vancouver'), false);
  assert.ok(Object.isFrozen(REGIONS));
});
