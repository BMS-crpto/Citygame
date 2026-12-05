'use strict';

// Data-driven global world registry. Only Lagos is playable in this build;
// future regions are discoverable but cannot be selected until their map packs ship.
const REGIONS = Object.freeze([
  Object.freeze({
    id: 'ng-lagos', countryCode: 'NG', country: 'Nigeria', city: 'Lagos',
    displayName: 'Lagos', status: 'playable', mapPack: 'regions/ng/lagos',
    locale: 'en-NG', currency: 'NGN', climate: ['tropical', 'rainy-season'],
    districts: ['Victoria Island', 'Lekki', 'Ikeja', 'Surulere'],
    activities: ['city-life', 'business', 'vehicles', 'beach', 'nightlife', 'sports']
  }),
  Object.freeze({
    id: 'us-new-york', countryCode: 'US', country: 'United States', city: 'New York',
    displayName: 'New York', status: 'planned', mapPack: 'regions/us/new-york',
    locale: 'en-US', currency: 'USD', climate: ['four-seasons'],
    districts: [], activities: ['city-life', 'business', 'vehicles', 'sports']
  }),
  Object.freeze({
    id: 'ca-toronto', countryCode: 'CA', country: 'Canada', city: 'Toronto',
    displayName: 'Toronto', status: 'planned', mapPack: 'regions/ca/toronto',
    locale: 'en-CA', currency: 'CAD', climate: ['four-seasons', 'snow'],
    districts: [], activities: ['city-life', 'business', 'vehicles', 'winter-sports']
  }),
  Object.freeze({
    id: 'au-sydney', countryCode: 'AU', country: 'Australia', city: 'Sydney',
    displayName: 'Sydney', status: 'planned', mapPack: 'regions/au/sydney',
    locale: 'en-AU', currency: 'AUD', climate: ['coastal', 'subtropical'],
    districts: [], activities: ['city-life', 'business', 'vehicles', 'beach', 'surf']
  })
]);

// Animation IDs are contracts for future GLB/controller clips, not claims that
// those clips already exist. Optional activities fall back to locomotion/emotes.
const ANIMATION_CATALOG = Object.freeze({
  version: 1,
  locomotion: Object.freeze({
    idle: 'idle', walk: 'walk', jog: 'jog', sprint: 'sprint',
    jump: 'jump', land: 'land', fall: 'fall', crouch: 'crouch'
  }),
  activities: Object.freeze({
    skiing: Object.freeze({ requiredClips: ['ski-idle', 'ski-glide', 'ski-turn-left', 'ski-turn-right', 'ski-stop', 'ski-fall'], optionalClips: ['ski-trick'] }),
    snowboarding: Object.freeze({ requiredClips: ['board-idle', 'board-glide', 'board-turn', 'board-stop', 'board-fall'], optionalClips: ['board-jump', 'board-landing', 'board-trick'] }),
    skateboarding: Object.freeze({ requiredClips: ['skateboard-push', 'skateboard-cruise', 'skateboard-turn', 'skateboard-stop'], optionalClips: ['skateboard-ollie', 'skateboard-trick'] }),
    rollerSkating: Object.freeze({ requiredClips: ['roller-skate-glide', 'roller-skate-turn', 'roller-skate-stop'], optionalClips: ['roller-skate-dance'] }),
    surfing: Object.freeze({ requiredClips: ['surf-paddle', 'surf-stand', 'surf-ride', 'surf-balance', 'surf-fall'], optionalClips: ['surf-trick'] }),
    swimming: Object.freeze({ requiredClips: ['swim-idle', 'swim-forward', 'swim-tread', 'swim-exit'], optionalClips: ['swim-dive'] }),
    dance: Object.freeze({ requiredClips: ['dance-idle'], optionalClips: ['dance-loop-01', 'dance-loop-02', 'dance-loop-03'] }),
    parkour: Object.freeze({ requiredClips: ['vault-low', 'climb-low', 'drop-land'], optionalClips: ['wall-run', 'precision-jump'] }),
    social: Object.freeze({ requiredClips: ['wave', 'phone-use', 'sit', 'celebrate'], optionalClips: ['handshake', 'photo-pose', 'laugh'] })
  }),
  vehicle: Object.freeze({
    enter: 'vehicle-enter', exit: 'vehicle-exit', driverIdle: 'vehicle-driver-idle',
    passengerIdle: 'vehicle-passenger-idle', motorcycleRide: 'motorcycle-ride'
  })
});

function getRegion(id) {
  return REGIONS.find(region => region.id === String(id || '')) || null;
}

function isRegionPlayable(id) {
  const region = getRegion(id);
  return !!region && region.status === 'playable';
}

function getWorldManifest() {
  return {
    version: 1,
    defaultRegion: 'ng-lagos',
    regions: REGIONS.map(region => ({
      ...region,
      selectable: region.status === 'playable'
    })),
    streaming: {
      strategy: 'region-and-nearby-chunks',
      loadRadiusChunks: 2,
      unloadOutsideRadius: true,
      keepPlayerIdentityAcrossRegions: true
    },
    animationCatalog: ANIMATION_CATALOG
  };
}

module.exports = { REGIONS, ANIMATION_CATALOG, getRegion, isRegionPlayable, getWorldManifest };
