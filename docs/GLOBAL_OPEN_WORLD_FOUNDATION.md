# Citygame — Global Open-World Experience Foundation

## Product direction

Citygame is a persistent-feeling, multiplayer, third-person life simulation with an expandable international world. It takes broad inspiration from the freedom, density, activity variety and cinematic presentation of major open-world games, while using original maps, characters, names, missions, interfaces and assets.

The first playable destination remains Lagos, Nigeria. The world architecture must allow later country and city packs to be added without changing player identity, economy contracts or core gameplay systems.

## Region registry

The initial registry is data-only and deliberately distinguishes map availability from destination planning:

| Region ID | Destination | Initial status |
|---|---|---|
| ng-lagos | Lagos, Nigeria | Existing prototype destination |
| us-coastline | Fictional Coastline City, USA | Planned |
| ca-northstar | Fictional Northstar, Canada | Planned |
| au-suncoast | Fictional Suncoast, Australia | Planned |

A registered destination is not proof of a completed map. Each region pack must eventually declare its spawn points, streaming cells, navigation data, traffic rules, climate, local activity catalogue, asset manifest and minimum device profile.


## World-cell addressing contract (Stage 1)

`lib/world-streaming.js` establishes deterministic world-cell coordinates for large-region streaming:

- World plane uses metres, with X and Z as horizontal axes.
- Default cell size is 256 metres.
- Cell coordinates use floor division, including for negative world positions.
- The default neighborhood is a 5 × 5 grid (25 cells), ordered nearest-first.
- The neighborhood radius is bounded to prevent unbounded cell requests.
- Cell bounds and IDs are deterministic and covered by unit tests.

`GET /api/world/streaming` publishes these defaults to clients. This is the addressing/configuration contract only: asset downloads, asynchronous cell activation, LOD, collision readiness, NPC simulation budgets and memory-pressure eviction are subsequent implementation work. The 25-cell default is a design ceiling for the initial mobile profile, not a measured performance guarantee.

## Player-attraction pillars

- A strong first five minutes: character identity, a memorable arrival, an easy first job, a social discovery and a visible progression goal.
- Ordinary life is a full game path: work, homes, vehicles, fashion, friendships, businesses, events and social reputation.
- Optional roleplay paths: public service, business, media, community leadership and fictional underworld stories. No path should be mandatory to earn a good living.
- Shared progression: one account identity and player profile across regions, with server-authoritative currency, inventory, unlocks and travel.
- World activities: football, basketball, swimming, surfing, skateboarding, skiing, snowboarding, ice skating, festivals, nightlife, delivery work and vehicle meets.
- Living city presentation: day/night cycle, weather, traffic, pedestrians, ambient audio, local events and believable storefronts.
- Multiplayer-first social design: parties, crews, homes, business teams, events, emotes, safe social spaces and moderation tools.
- Optional secret superpowers: rare, discoverable and balanced; players without powers retain complete progression and meaningful roles.

## First server integration

The browser server exposes `GET /api/world/regions` as a read-only discovery endpoint. It returns the default region ID, registered region metadata and the animation catalogue. Optional query parameters are `launchableOnly=true` and `country=NG|US|CA|AU`. This endpoint advertises destination metadata only; it does not load a map, initiate travel or make a planned destination playable.

## City decoration and regional art direction

Every registered region now carries a distinct visual-theme specification: colour palette, architecture motifs, streetscape dressing, original landmark concepts, vegetation and atmospheric conditions. The theme metadata is returned by the region discovery API so a future client renderer or asset streamer can consume one consistent source of truth.

- **Lagos:** tropical coastal light, a varied skyline, colourful mixed-use shopfronts, market streets, local transit, palms, waterfront promenades and original cultural landmarks.
- **Coastline City (USA):** glass downtown towers, brick mid-rise blocks, tree-lined suburbs, civic plazas, riverfront skyline and four-season lighting.
- **Northstar (Canada):** alpine lodges, timber-and-stone chalets, snowy streets, spruce forests, mountain resort landmarks and winter atmosphere.
- **Suncoast (Australia):** bright coastal apartments, beach houses, surf promenades, cycle paths, eucalyptus, dune grasses and ocean-facing landmarks.

These are art-direction specifications, not completed 3D decoration. Actual implementation still requires authored or licensed models, material/texture sets, vegetation, landmark meshes, lighting/weather integration and placement in streamed map cells. Keep landmark designs original and avoid copying real game maps or proprietary assets.


## Global country catalogue (Stage 1)

`lib/world-countries.js` provides a stable, data-only country directory for the commonly used 195-country convention: 193 UN member states plus the Holy See and the State of Palestine. Each record includes ISO alpha-2 and alpha-3 identifiers, common English name, UN geographic region/subregion and capital where available. The dataset is based on the public `mledoze/countries` country dataset; country records are directory metadata, not playable-world claims.

- `GET /api/world/countries` returns the full country directory.
- `?region=Africa` filters by geographic region.
- `?search=Nigeria` searches by country name or ISO code.
- `lib/world-regions.js` remains the separate destination/map-pack registry. A country can exist in the directory without having a playable map.
- The initial playable destination remains Lagos. The USA, Canada and Australia city entries remain planned until their map packs and gameplay are implemented and tested.
- The 195-country directory is not a claim that every territory, dependency or disputed state is represented; those can be handled through a separately defined territories policy if the game later needs them.

This separation prevents the country picker, travel system and map streaming layer from treating a country directory entry as proof that a complete world has shipped.


## Region-agnostic real-world geometry import

`unity/Assets/Scripts/World/WorldMapPackImporter.cs` adds a region-neutral Unity importer. A caller supplies a validated Unity Resources path for a map-pack JSON document; the document carries region and country identifiers, source attribution, origin coordinates and feature geometry. The importer supports road strips with colliders, triangulated building footprints with simple extrusion, water polygons, waterway lines and park polygons. The old Lagos entry point remains as a compatibility wrapper around the generic importer.

This is a geometry-ingestion foundation, not final AAA rendering. The current importer still uses simple shared materials and basic extruded footprints; it does not yet implement DEM terrain elevation, detailed road layers/markings, curbs, sidewalks, building facade assets/interiors, vegetation scattering, photogrammetry, traffic routing or streaming lifecycle. Those systems must be added and profiled before claiming a GTA-quality world. The Unity importer has not been compiled or run in-editor in this CI environment.


### Terrain and road elevation pipeline — current implementation

The generic Unity map importer now accepts optional DEM terrain data in each map-pack document. Terrain uses a square heightmap with a supported Unity resolution (33–513, power-of-two intervals), a world-space size, and a flattened normalized height array. It creates a Unity Terrain plus TerrainCollider. Road features can carry per-vertex elevation values; generated road strips use those heights rather than forcing every road to a single flat Y coordinate. The Unity foundation-scene generator now calls the region-neutral importer. A flat compatibility ground is created only when an imported legacy pack has no terrain; the old procedural district remains a fallback when no usable map pack is installed.

The OSM-to-Unity converter now accepts a region-specific projection origin, region/country identifiers, and an optional validated DEM sidecar. Example: `python tools/convert_lagos_osm.py area.geojson Assets/Resources/LagosMapData.json --origin-lat 6.5244 --origin-lon 3.3792 --region-id ng-lagos --country-code NG --terrain-json dem.json`. The same converter can be used for another region by supplying that region's origin and identifiers. DEM sidecars use `resolution`, positive `size: {x,y,z}`, and a flattened row-major `heights` array of normalized 0–1 values. The importer samples the generated Terrain when placing roads, waterway lines, building bases, and park/water surfaces; explicit road elevation arrays take precedence.

**Important current limitation:** no DEM terrain payload has been added to the repository's Lagos map resources yet. The pipeline is implemented, but the rendered world will not gain real hills, slopes or elevation until a correctly projected and licensed elevation dataset is supplied in the map pack. Road geometry is still a simple strip mesh; junction stitching, lane markings, sidewalks, bridges, tunnels, terrain conformance, and road-class-specific surface layers remain unfinished. The Unity C# project has not yet been compiled or visually inspected in the Unity Editor.

## Animation direction

Animation is a first-class system, not a handful of movement clips. Build animation sets around locomotion, traversal, social interaction, lifestyle, sports and vehicles. The initial catalogue in `lib/world-regions.js` is a planning contract only; it does not mean animation clips or rigs have been imported.

Prioritise a consistent humanoid rig, retargetable clips, mobile-friendly blend trees/state machines, root-motion policy, foot placement, interaction alignment and graceful fallbacks. Region-specific sports should only appear where the activity and environment make sense. Canada is the first planned home for skiing, snowboarding and ice skating; Australia is a natural home for surfing and skateboarding.

## Technical architecture

1. **World registry:** stable region IDs, country metadata, status, map-pack key and spawn metadata.
2. **Region streaming:** load nearby world cells and unload distant cells; never load an entire country on a mobile device.
3. **Shared player services:** identity, progression, economy, inventory, social graph and achievements are independent of a region.
4. **Region services:** local spawn, climate, traffic, pedestrian density, activities, shops, audio and map assets.
5. **Server authority:** validate travel, rewards, inventory and multiplayer state on the server; clients only request actions.
6. **Asset delivery:** versioned, compressed, platform-specific packs with optional downloads and clear storage controls.
7. **Cross-region travel:** explicit travel transitions; preserve player state and handle reconnects safely.

## Mobile quality bar

- Scalable quality tiers for low, medium and high devices.
- Streaming and level-of-detail for buildings, vehicles, pedestrians and vegetation.
- Texture and audio budgets per region; avoid downloading future maps until selected.
- Animation LOD and reduced crowd simulation at distance.
- Graceful fallback when a device cannot sustain target frame rate.
- No assumption that a large PC/console world can be loaded directly on a low-memory Android phone.

## Delivery sequence

1. Stabilise the current Lagos prototype and player identity.
2. Add and test the region registry and region lifecycle contract.
3. Build one complete Lagos gameplay vertical slice with consistent character animation, activities, vehicles and social play.
4. Add streaming cells and mobile asset budgets.
5. Prototype a small winter activity zone to validate skiing/snowboarding animation and physics requirements.
6. Add one new country pack at a time, starting with the strongest art/technical readiness.
7. Expand multiplayer travel, events and cross-region economy only after region lifecycle tests pass.

## Honest implementation status

The region registry and animation catalogue are metadata contracts only. The USA, Canada and Australia maps are planned, not playable. Skiing, snowboarding and other listed animations are planned animation identifiers, not imported or tested animation assets. This change does not claim a completed world, finished animation system, production build, APK or device test.
