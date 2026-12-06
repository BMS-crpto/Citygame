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
    spawn: Object.freeze({ x: 0, y: 0, z: 0 }),
    visualTheme: Object.freeze({
      palette: Object.freeze(['#f2b36f', '#e56d42', '#168b83', '#d9c7a3']),
      architecture: Object.freeze(['Lagos contemporary high-rises', 'colourful mixed-use shopfronts', 'low-rise family homes', 'modern coastal apartments']),
      streetscape: Object.freeze(['busy market streets', 'bus stops and danfo-inspired transit', 'palm-lined coastal roads', 'street food kiosks', 'waterfront promenades']),
      landmarks: Object.freeze(['original lagoon waterfront skyline', 'modern arts and culture plaza', 'large open-air market']),
      vegetation: Object.freeze(['royal palms', 'tropical shade trees', 'coastal grasses']),
      atmosphere: Object.freeze(['warm humid daylight', 'golden coastal sunset', 'short tropical rain showers'])
    })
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
    spawn: Object.freeze({ x: 0, y: 0, z: 0 }),
    visualTheme: Object.freeze({
      palette: Object.freeze(['#536b8d', '#c5d5e8', '#d9a86c', '#34465d']),
      architecture: Object.freeze(['glass downtown towers', 'brick mid-rise blocks', 'tree-lined suburban homes', 'modern transit hubs']),
      streetscape: Object.freeze(['wide avenue corridors', 'urban parks', 'pedestrian plazas', 'suburban shopping streets']),
      landmarks: Object.freeze(['original riverfront skyline', 'central civic plaza', 'stadium district']),
      vegetation: Object.freeze(['maple trees', 'street planters', 'large park lawns']),
      atmosphere: Object.freeze(['clear four-season daylight', 'warm summer evenings', 'soft autumn colour'])
    })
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
    spawn: Object.freeze({ x: 0, y: 0, z: 0 }),
    visualTheme: Object.freeze({
      palette: Object.freeze(['#dce8f2', '#8fb7d5', '#647d91', '#f4f7fa']),
      architecture: Object.freeze(['mountain lodge buildings', 'timber-and-stone chalets', 'modern alpine apartments', 'compact winter town centre']),
      streetscape: Object.freeze(['snow-edged streets', 'heated-looking transit shelters', 'ski village pedestrian lanes', 'mountain-view promenades']),
      landmarks: Object.freeze(['original alpine peak resort', 'frozen-lake skating plaza', 'mountain gondola station']),
      vegetation: Object.freeze(['spruce forests', 'pine clusters', 'snow-dusted evergreens']),
      atmosphere: Object.freeze(['falling snow', 'crisp blue winter daylight', 'pink alpine dusk'])
    })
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
    spawn: Object.freeze({ x: 0, y: 0, z: 0 }),
    visualTheme: Object.freeze({
      palette: Object.freeze(['#f2d08a', '#3e9b9a', '#e87955', '#e8e1cb']),
      architecture: Object.freeze(['bright coastal apartments', 'contemporary beach houses', 'shaded low-rise cafes', 'modern waterfront hotels']),
      streetscape: Object.freeze(['surfboard-lined beach walks', 'oceanfront cycle paths', 'open-air markets', 'sunny skate parks']),
      landmarks: Object.freeze(['original surf beach headland', 'marina promenade', 'coastal lookout']),
      vegetation: Object.freeze(['coastal palms', 'eucalyptus trees', 'dune grasses']),
      atmosphere: Object.freeze(['bright subtropical daylight', 'ocean haze', 'colourful summer sunset'])
    })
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
