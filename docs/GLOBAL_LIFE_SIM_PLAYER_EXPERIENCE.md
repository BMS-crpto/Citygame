# Global Life Simulator — Player Experience Expansion

## Product direction

Citygame is a persistent-feeling, multiplayer open-world life simulator. Lagos is the first playable region. International regions are added as separately shipped map packs; a region appearing in the registry does not mean its map is already playable.

The game should make ordinary life rewarding before layering on high-risk, high-spectacle activities. The player fantasy is freedom: build a routine, make friends, explore, earn, customise, compete, relax, and create stories with other players.

## Core player loops

1. **Live:** choose a home, customise a character, manage everyday needs, decorate spaces, and build a routine.
2. **Earn:** take jobs, run deliveries, work shifts, start a business, serve customers, and build a reputation.
3. **Explore:** discover districts, landmarks, beaches, events, hidden locations, and region-specific activities.
4. **Socialise:** meet NPCs and players, join groups, attend parties, take photos, dance, chat, and host events.
5. **Compete:** take part in races, sports, seasonal challenges, skill contests, and team missions.
6. **Progress:** unlock clothing, animations, homes, vehicles, business upgrades, travel access, and optional story arcs.

No single role or activity should dominate the economy. A player who prefers peaceful social play must have a viable progression path.

## Global regions

- **Nigeria — Lagos (first playable):** dense city life, local businesses, traffic, beaches, nightlife, public transport, and community events.
- **United States — New York (planned):** dense urban districts, apartment living, parks, events, and city transport.
- **Canada — Toronto (planned):** four-season city life, winter weather, snow activities, skating, and seasonal festivals.
- **Australia — Sydney (planned):** coastal city life, beaches, surfing, outdoor events, and warm-weather activities.

Future map packs can add more cities without changing player identity, inventory, progression, or the core gameplay contracts. Do not expose a region as playable until its map, spawn points, navigation, activity support, and performance budget pass acceptance tests.

## Activity and animation standards

Animation contracts are asset requirements, not proof that the clips or gameplay already exist.

### Winter sports
- Skiing: idle, glide, left/right turns, controlled stop, fall/recovery; optional tricks.
- Snowboarding: idle, glide, carving turn, controlled stop, fall/recovery; optional jumps, landings, tricks.
- Ice skating: idle, push-off, glide, turn, brake, fall/recovery.
- Sledding: mount, seated glide, steer, stop, dismount.

### Other expressive activities
- Skateboarding and roller skating.
- Surfing, swimming, and beach activities.
- Dance styles, social emotes, photo poses, and group celebrations.
- Parkour-style traversal with readable, safe landing transitions.
- Vehicle entry/exit, driver idle, passenger idle, and motorcycle riding.

Every activity should define: required animation clips, input mapping, movement controller, camera behaviour, collision response, interruption rules, mobile controls, accessibility fallback, and server validation where movement affects multiplayer state.

## Seasonal world systems

- Region-local weather and seasonal calendars.
- Snow accumulation and winter visual effects only in supported regions.
- Beach and surf conditions only where the region supports them.
- Rotating festivals, city events, markets, concerts, and community competitions.
- Event rewards should be cosmetic or economy-balanced, never mandatory for core progression.

## Multiplayer and fairness

- Server-authoritative rewards, activity state, and competitive outcomes.
- Validate movement bounds and activity transitions; clients cannot grant rewards by sending animation names.
- Keep social activities opt-in, with mute, block, report, and safe-area controls.
- Prevent griefing through protected spawn zones, event boundaries, cooldowns, and fair recovery.
- Keep private discovery and hidden-power information private unless a player chooses to reveal it.

## Mobile performance

- Stream nearby world chunks and unload distant content.
- Use LODs, texture budgets, pooled NPCs, occlusion, and compressed audio.
- Load activity-specific animation bundles only when needed.
- Keep a low-memory graphics preset and avoid forcing high-resolution assets onto entry-level Android devices.
- Treat the target download size as a budget to validate with real builds, not a promise.

## Release gates

A region is **planned** until all of these are true:
- The map pack is present and versioned.
- Spawn points, roads/navigation, collision, and key landmarks are validated.
- The region's advertised activities have working controllers and actual animation assets.
- Mobile performance and memory budgets are measured on target devices.
- Multiplayer synchronisation and reconnect behaviour are tested.
- Automated tests pass and a human gameplay smoke test is recorded.

An activity is **animation-ready** only when its required clips are present, retargeted, checked for transitions, and wired to controls. It is **playable** only after controller, camera, collision, mobile input, and multiplayer checks pass.

## Delivery sequence

1. Stabilise the Lagos everyday-life loop and global region manifest.
2. Integrate the character animation controller and validate locomotion/social emotes.
3. Ship a small set of Lagos activities first (beach, dance, swimming, skate-style recreation).
4. Build the winter-sports controller and test it with placeholder geometry before commissioning/adding final ski and snowboard assets.
5. Add Canada winter map content and seasonal events.
6. Add New York and Sydney map packs with region-specific activities.
7. Expand global travel, player-owned businesses, community events, and cross-region social systems.

## Scope honesty

The initial global registry and animation catalog are foundations only. They do not ship international maps, real-time world streaming, ski/snowboard animations, activity physics, or an Android APK. Each capability must move through designed, implemented, tested, and released stages with evidence.
