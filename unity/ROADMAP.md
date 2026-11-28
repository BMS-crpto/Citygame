# Citygame Unity Upgrade Roadmap

This is the implementation plan for the Unity 6 Android game. It is a roadmap, not a claim that every listed feature is already implemented. Keep development isolated on `unity-android-workflow-fix` until the Android build and device tests pass.

## Delivery rules

- Build connected, playable systems; avoid placeholder buttons presented as finished features.
- Keep `main` unchanged during Unity development.
- Use original or properly licensed assets; record asset licences before shipping.
- Keep the game suitable for a broad audience. Mission action remains fictional and non-graphic.
- Multiplayer ownership, currency, marriage consent, mission rewards and ability cooldowns must be server-authoritative before public online release.
- Every milestone requires compilation, automated checks where practical, and Android device testing.

## Systems and acceptance criteria

| # | System | Planned deliverables | Current status |
|---|---|---|---|
| 1 | Player and character | Rigged characters, customisation, locomotion, jump, sit/interact animations, inventory, needs, home spawn | Greybox movement and procedural visual foundation exist; production character assets/animation validation remain |
| 2 | Lagos open world | District streaming, roads, landmarks, enterable buildings, interiors, navigation, day/night and weather | Procedural district fallback, map importer and interior prototypes exist; production map coverage/streaming remain |
| 3 | Vehicles | Vehicle classes, enter/exit, cockpit, doors, mobile controls, fuel, repairs, parking and ownership | Vehicle prototypes and service interactions exist; full asset coverage, handling and persistence remain |
| 4 | NPCs and traffic | Pedestrian schedules, jobs, shops, traffic lanes/lights, crowd behaviour and dialogue | Basic pedestrian and traffic prototypes exist; robust schedules and advanced AI remain |
| 5 | Property and housing | Buy/rent/sell, home interiors, furniture, garages, shared household access | Planned; persistence and ownership system required |
| 6 | Businesses and employment | Phone registration, staff, stock, services, business interiors, finances and company locations | Local business registration/staff/revenue prototype exists; server persistence and full business loops remain |
| 7 | Smartphone | Full-screen apps for map, social, wallet, jobs, business, property, vehicles, contacts and notifications | Phone shell and several local prototype apps exist; complete app workflows remain |
| 8 | Economy | Server-side wallet, transfers, purchases, salary, expenses, audit history and balancing | Local prototype economy exists; secure online ledger remains |
| 9 | Missions and careers | Mission board, objectives, checkpoints, dialogue, rewards, career progression and save state | Basic local job/mission placeholders exist; full mission framework remains |
| 10 | Multiplayer | Accounts, shared world, player presence, sync, friends, co-op, moderation and anti-cheat | Online browser game exists separately; Unity multiplayer integration remains |
| 11 | Security and equipment | Inventory/equipment, security careers, police and emergency services; fictional non-graphic mission action | Planned |
| 12 | Relationships and marriage | Real-player-to-real-player marriage with mutual consent; NPC-to-NPC relationship simulation; wedding events and shared homes | Planned; must use server-verified consent and persistent records |
| 13 | Graphics and performance | Quality presets, lighting, shadows, materials, LOD, occlusion, mobile profiling and thermal testing | Mobile quality profile foundation exists; visual asset pass and device profiling remain |
| 14 | Audio and atmosphere | Original radio, traffic, vehicle, footsteps, interior ambience, weather and accessibility controls | Planned |
| 15 | Activities and progression | Football, basketball, swimming, fishing, photography, car shows, events, achievements, skills and collectibles | Planned |
| 16 | Dynamic city and community | Construction progression, public transport, utilities, live events, radio/news and player clubs | Planned |
| 17 | Android release engineering | Reproducible Unity build, signing, install/upgrade tests, save migration, crash diagnostics and performance gates | CI workflow exists; valid Unity activation and successful APK verification still required |

## Mission-only superpower system

The first code foundation is `Assets/Scripts/Game/MissionAbilityController.cs`.

- Abilities: Lightning Dash, Invisibility, Energy Shield, Super Speed, Teleport, Telekinesis, Regeneration and Sonic Pulse.
- Each ability has a configurable cooldown, energy cost and active duration.
- Ability sessions must be explicitly opened by a mission flow with an allow-list.
- Abilities are unavailable outside an active mission and are cleared when the mission ends.
- Mission energy regenerates only during an active mission.
- No paid ability advantage; co-op mission loadouts and difficulty must be balanced.
- The current controller is a local gameplay foundation only. Do not treat it as cheat-proof multiplayer enforcement until a trusted server validates activation, energy, cooldown and mission eligibility.

## Suggested implementation sequence

1. Stabilise the player controller, camera, rig validation and Android input.
2. Stabilise the Lagos world, building interactions and interiors.
3. Complete vehicle interaction and mobile driving.
4. Build reusable NPC schedules and traffic simulation.
5. Implement persistent player identity, property and business ownership.
6. Connect the phone apps to the same game services and economy.
7. Establish secure multiplayer authority and data persistence.
8. Implement missions, mission-only abilities and co-op fairness.
9. Add player relationships/marriage and NPC social simulation.
10. Add activities, dynamic city systems, audio and visual polish.
11. Run Android performance, regression, install/upgrade and save migration tests.
12. Ship only after the Unity Android workflow produces a verified APK and real device tests pass.
## Emergency dispatch status
The browser server has an initial emergency-dispatch implementation: police calls can be triggered by nearby NPC witnesses during the existing in-game theft actions, and the mobile client can request an ambulance. The server owns dispatch timing and cooldowns; police arrival uses the existing short jail/escort state, while ambulance arrival transfers the player to the Lagos City Hospital map point. This is a prototype service simulation, not completed emergency-service AI. Unity integration, visible vehicles/responders, clinic interiors, and device verification remain open.
