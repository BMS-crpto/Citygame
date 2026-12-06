'use strict';

// Data-only registry for expandable Citygame world regions.
// This describes selectable destinations; it does not claim that map assets exist yet.

const REGIONS = Object.freeze([
  Object.freeze({
    id: 'ng-lagos',
    countryCode: 'NG',
    country: 'Nigeria',
    city: 'Lagos',
    displayName: 'Lagos, Nigeria',
    status: 'prototype',
    launchable: true,
    climateTags: Object.freeze(['tropical', 'coastal', 'urban']),
    activityTags: Object.freeze(['street-life', 'beach', 'business', 'nightlife', 'football']),
    mapPack: 'regions/ng-lagos',
    spawn: Object.freeze({ x: 0, y: 0, z: 0 })
  }),
  Object.freeze({
    id: 'us-coastline',
    countryCode: 'US',
    country: 'United States',
    city: 'Coastline City',
    displayName: 'Coastline City, USA',
    status: 'planned',
    launchable: false,
    climateTags: Object.freeze(['temperate', 'coastal', 'urban']),
    activityTags: Object.freeze(['downtown', 'suburbs', 'motorsport', 'nightlife']),
    mapPack: 'regions/us-coastline',
    spawn: Object.freeze({ x: 0, y: 0, z: 0 })
  }),
  Object.freeze({
    id: 'ca-northstar',
    countryCode: 'CA',
    country: 'Canada',
    city: 'Northstar',
    displayName: 'Northstar, Canada',
    status: 'planned',
    launchable: false,
    climateTags: Object.freeze(['four-seasons', 'snow', 'mountains']),
    activityTags: Object.freeze(['skiing', 'snowboarding', 'ice-skating', 'winter-festival']),
    mapPack: 'regions/ca-northstar',
    spawn: Object.freeze({ x: 0, y: 0, z: 0 })
  }),
  Object.freeze({
    id: 'au-suncoast',
    countryCode: 'AU',
    country: 'Australia',
    city: 'Suncoast',
    displayName: 'Suncoast, Australia',
    status: 'planned',
    launchable: false,
    climateTags: Object.freeze(['warm', 'coastal', 'sunny']),
    activityTags: Object.freeze(['surfing', 'beach', 'skateboarding', 'outdoor-events']),
    mapPack: 'regions/au-suncoast',
    spawn: Object.freeze({ x: 0, y: 0, z: 0 })
  })
]);

const ANIMATION_CATEGORIES = Object.freeze({
  locomotion: Object.freeze(['idle', 'walk', 'jog', 'sprint', 'crouch-walk', 'jump', 'land', 'fall-recover']),
  traversal: Object.freeze(['vault-low', 'climb-short', 'ladder-climb', 'slide-stop', 'roll-land']),
  social: Object.freeze(['wave', 'handshake', 'high-five', 'celebrate', 'dance-loop', 'phone-selfie']),
  lifestyle: Object.freeze(['sit-chair', 'sit-bench', 'lean-wall', 'shop-browse', 'work-counter', 'eat', 'drink']),
  sports: Object.freeze(['football-kick', 'football-celebrate', 'basketball-shot', 'swim', 'surf-paddle', 'surf-ride', 'skateboard-push', 'skateboard-trick', 'ski-pole-glide', 'ski-turn', 'ski-jump-land', 'snowboard-glide', 'snowboard-turn', 'ice-skate-glide']),
  vehicles: Object.freeze(['vehicle-enter', 'vehicle-exit', 'seat-idle', 'steering', 'gear-change', 'motorcycle-mount', 'motorcycle-ride'])
});

const REGION_BY_ID = new Map(REGIONS.map(region => [region.id, region]));

function listRegions(options = {}) {
  const launchableOnly = options.launchableOnly === true;
  const countryCode = typeof options.countryCode === 'string' ? options.countryCode.toUpperCase() : null;
  return REGIONS.filter(region =>
    (!launchableOnly || region.launchable) &&
    (!countryCode || region.countryCode === countryCode)
  );
}

function getRegion(regionId) {
  if (typeof regionId !== 'string') return null;
  return REGION_BY_ID.get(regionId) || null;
}

function getAnimationCatalogue() {
  return ANIMATION_CATEGORIES;
}

function isKnownRegion(regionId) {
  return getRegion(regionId) !== null;
}

module.exports = Object.freeze({
  DEFAULT_REGION_ID: 'ng-lagos',
  REGIONS,
  listRegions,
  getRegion,
  isKnownRegion,
  getAnimationCatalogue
});
