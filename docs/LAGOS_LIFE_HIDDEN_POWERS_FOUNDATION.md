# Lagos Life: Hidden Powers — Product and Technical Foundation

## Product direction

Citygame is an original Lagos-inspired multiplayer life simulation. Its primary fantasy is living a social, self-directed city life. Superpowers are a rare optional layer of mystery, not the main progression system and never a requirement for enjoying the game.

The design takes broad inspiration from the social city-life genre represented by Lagos Life. It does not copy another game's source code, assets, maps, UI, text, characters, branding, or proprietary mechanics. Citygame must develop its own identity, systems, art direction, and content.

## The three pillars

1. **Live a believable city life.** Players can build a routine around work, education-style activities, businesses, homes, fashion, transport, social spaces, events, and friendships.
2. **Make the city social.** Player actions create conversations, shared activities, reputations, community events, and persistent stories.
3. **Discover the extraordinary.** A small number of players can discover unusual abilities through optional, fictional story events. Discovery should create curiosity without making ordinary players second-class.

## Core design rule: ordinary life is a complete game

A player who never discovers a power must still be able to:
- Earn and save money through jobs and player-run businesses.
- Rent, buy, decorate, and visit homes.
- Own, customise, and drive vehicles.
- Build friendships, join clubs, attend events, and publish social posts.
- Become known for a business, creative talent, community service, or social reputation.
- Participate in city activities and story missions that do not require powers.

No essential shop, home, job, social feature, or progression reward may be locked behind having a superpower.

## Player identity and discovery

### Starting state
Every new character begins as an ordinary resident. Character creation, first home, starter phone, starter job options, and city orientation introduce the life-simulation loop before any power content appears.

### Discovery
Powers are discovered through optional narrative events, exploration, and rare world incidents. Discovery must be paced and understandable:
- Use a clear story cue and an opt-in discovery interaction.
- Never grant a permanent power from a random unavoidable event.
- Explain the ability, its limitations, and how to keep it private.
- Provide a way to decline, postpone, or conceal discovery.
- Save discovery state server-side for online play; local-only saves are acceptable only for offline prototypes.

### Secrecy and disclosure
Treat a power as a private character attribute. Other players should not receive it from public profile data, ordinary proximity updates, or client-side world state. The owner chooses whether to disclose it. Disclosure options can include private trust-based sharing, a public reveal, or continued secrecy.

The game should not expose a hidden player's identity through a UI tooltip or an unauthorised API response. Multiplayer authority must validate ability use and disclosure on the server. Client visuals are presentation only.

## Ability catalogue for the first playable slice

Start with a small, readable set rather than dozens of unfinished powers.

| Ability | Player fantasy | Limits and counterplay |
| --- | --- | --- |
| Burst speed | A short, dramatic sprint | Brief duration, cooldown, no collision bypass |
| High jump | Reach a rooftop-style story perch or shortcut | Safe landing zones; no fall-damage exploit |
| Personal shield | Protect the player during a scripted event | Short duration, cooldown; does not grant invulnerability in normal social spaces |
| Light-bend cloak | Briefly hide during a fictional stealth objective | Cannot be used in protected social hubs, shops, or player homes |
| Recovery pulse | Recover stamina after a demanding activity | No replacement for the normal health/recovery loop |

These are fictional game abilities. Avoid realistic combat training, weapon mechanics, or graphic injury systems. Powers should prioritise traversal, rescue, exploration, and story problem-solving.

## Social systems that make discovery matter

- **Rumour feed:** NPCs can post uncertain observations without revealing a player's identity automatically.
- **Player media:** Players can share a witnessed event, react, comment, and discuss it.
- **Reputation:** Track public reputation separately from secret ability ownership.
- **Trust:** Players choose who receives private disclosures; trust is revocable.
- **Ordinary roles:** Reporters, shop owners, mechanics, event organisers, drivers, medical staff, creators, and residents all have meaningful activities.
- **Community events:** City festivals, races, business openings, rescue drills, talent shows, and neighbourhood challenges offer shared goals with or without powers.

Rumours must be uncertain and non-authoritative. Do not allow a rumour system to reveal a secret attribute that the player has not chosen to disclose.

## Economy and balance

- Powers do not directly print money or bypass job/business progression.
- Ability use has a cooldown and a clear stamina/energy budget.
- Normal vehicles remain useful; powers should not make every vehicle obsolete.
- Business income, housing access, and social status are not power-gated.
- Balance around opportunity and expression, not a power-versus-no-power hierarchy.
- Do not sell competitive power advantages. Cosmetic effects and optional story content are safer monetisation candidates if monetisation is introduced later.

## World simulation priorities

The world should feel populated and useful before it becomes enormous:
1. A compact, recognisable Lagos district with coherent roads, landmarks, shops, homes, and public spaces.
2. Reliable pedestrian and vehicle movement with readable interactions.
3. Useful interiors for a small set of high-value places.
4. NPC routines, conversations, and context-aware reactions.
5. Player-to-player activities and persistent social spaces.
6. Additional districts only after performance and streaming are reliable.

Prefer accurate street layout and distinctive local visual identity over a huge empty map. Clearly attribute OpenStreetMap-derived data and comply with its ODbL obligations where used.

## Technical architecture

### Authority boundaries
- Server owns player identity, wallet, inventory, business ownership, power discovery, cooldowns, and disclosure permissions.
- Client predicts movement and renders effects, but cannot authoritatively award powers or bypass cooldowns.
- Validate every ability request: authenticated player, owned ability, allowed game mode/zone, cooldown, resource budget, and plausible request rate.
- Keep secrets out of public player snapshots and broadcast payloads.
- Use room-scoped events and server-side persistence for multiplayer state.

### Suggested data model

A future server-side profile can add:
- `abilityState.discovered`: boolean
- `abilityState.abilities`: list of stable ability IDs and progression values
- `abilityState.cooldowns`: server timestamps per ability
- `abilityState.disclosure`: private / trusted-friends / public
- `abilityState.trustedPlayerIds`: explicit consent-based sharing list

Do not add these fields to public profile responses. Expose only derived, consent-filtered presentation data.

### Unity and browser parity
The browser game remains the deployed experience until a separate Unity build is compiled, tested, and released. The Unity prototype is a parallel client and is not automatically connected to browser multiplayer. Keep shared design IDs and documented protocol contracts, but do not claim cross-client parity until integration tests prove it.

## Delivery plan and acceptance criteria

### Milestone A — Ordinary-life quality
- New-player onboarding explains movement, phone, work, homes, and social spaces.
- At least one complete job loop pays correctly and persists.
- At least one business loop supports ownership, staffing, expenses/income, and visible feedback.
- Home and vehicle interactions have clear mobile controls.
- Save/load and multiplayer room isolation have automated tests.

### Milestone B — First hidden ability
- One optional discovery mission introduces Burst Speed.
- The player can decline or postpone discovery.
- Ability use has server-validated ownership, cooldown, and resource cost.
- The effect is visible to the owner; other players see only the intended public visual effect, not secret profile data.
- Ordinary players can complete the same story arc through a non-power route.

### Milestone C — Social mystery
- Rumours are generated from witnessed public events, not private player data.
- Players can choose whether to share evidence or reveal their identity.
- Privacy and room-isolation tests cover all new events.
- Moderation/report controls exist before public user-generated media is expanded.

### Milestone D — Expand carefully
- Add one ability at a time with tests, counterplay, mobile performance checks, and non-power alternatives.
- Add visible city responses and NPC schedules only after profiling confirms acceptable frame time and network load.
- Expand map coverage only with asset, streaming, and memory budgets.

## Definition of done for every feature

A feature is not complete merely because code exists. Track each item as one of:
- **Designed:** documented behaviour and acceptance criteria.
- **Implemented:** code exists on a branch.
- **Merged:** reviewed and integrated into its target branch.
- **Built:** relevant build pipeline completed successfully.
- **Tested:** automated and/or manual test evidence exists for the stated scope.
- **Released:** deployed or distributed to players.

Never describe a designed or implemented feature as fully playable without build and gameplay evidence.


## Good Guys vs Bad Guys — Underworld and justice roleplay

The city may support lawful and unlawful player careers as parallel roleplay paths. This is fictional, stylised gameplay; it must not teach real-world crime, security bypass, or operational heist methods.

### Player paths
- **Civilian life:** jobs, education-style activities, businesses, family-style social groups, events, and community projects.
- **Underworld crew:** fictional crew identity, reputation, safe social hangouts, non-violent territory/status challenges, and abstract story missions.
- **Public safety:** police roleplay, dispatch, investigations, witness interviews, traffic assistance, and safe escort/rescue missions.
- **Justice and media:** reporters, lawyers as a future roleplay concept, community advocates, and content creators who respond to public events.

Players should be able to change direction over time. Do not permanently label a player as good or bad.

### Starting broke should create choices, not a trap
A low-balance player can access legitimate starter jobs and community support, or choose to pursue an underworld storyline. The criminal route must not be the only efficient way to earn money. Avoid pay-to-win pressure, forced debt loops, or systems that punish new players for starting with little cash.

### Fictional bank-heist story missions
Bank heists can exist as cinematic, clearly fictional, team-based mission scenarios. Keep the mechanics abstract and game-like:
- A mission lobby presents the story, team roles, difficulty, fictional reward range, and consequences.
- Players opt in and are matched into a private mission instance.
- Objectives use invented puzzle tokens, timed capture zones, fictional keycards, and simple interaction prompts. Do not model real bank layouts, real security procedures, alarm bypasses, or real-world evasion tactics.
- Resolve the mission through a small number of clear gameplay phases and an abstract success/failure score.
- On completion, award or withhold fictional rewards through server-side rules. Never expose operational details in public chat or tutorials.
- Offer non-criminal alternatives with comparable progression value, such as delivery contracts, business logistics, event production, and rescue challenges.

### Consequences and counterplay
- A fictional wanted/reputation meter can rise from witnessed in-game rule violations.
- Public safety players receive server-generated dispatch objectives, not unrestricted permission to harass other players.
- Arrest/escort outcomes should be short, non-graphic, and include a fair release/recovery path.
- Mission cooldowns, reward caps, safe zones, reporting, and anti-griefing rules protect ordinary roleplay.
- No player should lose purchased homes, permanent inventory, or account access from one mission outcome.
- Players can choose peaceful alternatives, surrender/exit the scenario, or decline criminal missions.

### Multiplayer integrity
- Mission eligibility, team membership, mission phase, rewards, cooldowns, and wanted-state changes are server-authoritative.
- Each mission instance is isolated from the public city simulation and other crews.
- Clients receive only the objective and presentation state needed for their current mission.
- Test duplicate completion, reward replay, leaving/rejoining, team changes, room isolation, cooldown enforcement, and safe-zone restrictions.

### Acceptance criteria for the first underworld slice
1. A player can discover an optional crew storyline without being forced into it.
2. A private mission lobby explains fictional roles, rules, and consequences.
3. One abstract, non-operational heist scenario can be completed or failed as a team.
4. A non-criminal activity offers a comparable progression route.
5. Public safety roleplay has clear limits and anti-griefing protections.
6. Server tests prove rewards cannot be duplicated and mission state cannot leak across rooms.
