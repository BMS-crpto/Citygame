'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const world = require('../lib/world-regions');

test('Lagos is the only launchable region in the initial world registry', () => {
  const launchable = world.listRegions({ launchableOnly: true });
  assert.deepEqual(launchable.map(region => region.id), ['ng-lagos']);
  assert.equal(world.DEFAULT_REGION_ID, 'ng-lagos');
});

test('future country regions are registered without pretending their maps are built', () => {
  for (const id of ['us-coastline', 'ca-northstar', 'au-suncoast']) {
    const region = world.getRegion(id);
    assert.ok(region);
    assert.equal(region.status, 'planned');
    assert.equal(region.launchable, false);
    assert.match(region.mapPack, /^regions\//);
  }
});

test('country filtering is case-insensitive and returns no unrelated regions', () => {
  assert.deepEqual(world.listRegions({ countryCode: 'ca' }).map(region => region.id), ['ca-northstar']);
});

test('unknown and malformed region identifiers are safely rejected', () => {
  assert.equal(world.getRegion('not-a-region'), null);
  assert.equal(world.getRegion(null), null);
  assert.equal(world.isKnownRegion('ng-lagos'), true);
  assert.equal(world.isKnownRegion('../server.js'), false);
});

test('animation catalogue includes skiing and broad life-simulation movement', () => {
  const catalogue = world.getAnimationCatalogue();
  assert.ok(catalogue.sports.includes('ski-pole-glide'));
  assert.ok(catalogue.sports.includes('snowboard-glide'));
  assert.ok(catalogue.locomotion.includes('sprint'));
  assert.ok(catalogue.social.includes('dance-loop'));
  assert.ok(catalogue.vehicles.includes('vehicle-enter'));
});
