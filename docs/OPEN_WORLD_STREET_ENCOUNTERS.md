# Citygame — Open-World Street Encounters

Status: design specification; implementation is not yet complete.

## Experience target

Citygame should feel like a lively open-world Lagos role-play game. Street encounters are part of the city sandbox, rather than being restricted to formal missions. Encounters should be readable, quick, non-graphic, and designed for touch controls.

## Free-roam encounter design

- Allow players to enter clearly signposted, stylised street encounters with NPCs.
- Provide simple arcade interaction choices and short, non-graphic outcomes; do not simulate real-world fighting techniques.
- Let players disengage, call for help, or leave an encounter.
- Keep mission-only abilities separate from free-roam progression.
- Use clear cooldowns and recovery periods to prevent repeated harassment.
- Avoid persistent penalties that trap a player in a losing loop.

## NPC witness and emergency-call system

- NPC witnesses can react to disruptive street incidents and choose an appropriate response.
- Witnesses can call the police when they report a suspected offence or ongoing disturbance.
- Witnesses or nearby bystanders can request an ambulance when a character needs medical assistance.
- Calls create dispatch events with a location, incident category, caller state, and timestamp; avoid exposing private player information.
- Dispatch should select a suitable available service unit and route it to the incident.
- Police arrival should use a clear, non-graphic arrest/escort interaction with a chance for the player to comply, contest the in-game decision through a fair UI, or receive a time-limited consequence.
- Ambulance arrival should trigger a rescue/check-in interaction, then move the character to a clinic or safe recovery point if needed.
- Add dispatch status messages such as call received, unit assigned, en route, arrived, and incident resolved.
- NPCs should not spam calls: use witness cooldowns, incident deduplication, and a server-side dispatch rate limit.
- Emergency vehicles should use lights/sirens as appropriate, yield-safe navigation, and avoid creating traffic hazards.

## Multiplayer fairness

- Make player-versus-player encounters opt-in through a duel/challenge state.
- Never allow attacks in protected areas such as homes, shops, garages, spawn points, and designated safe zones.
- Add a short spawn-protection window and prevent repeated targeting of the same player.
- Provide block, report, and recent-encounter tools.
- Validate encounter state, dispatch events, cooldowns, and consequences on the server; do not trust client-only decisions.
- Keep encounter events small and rate-limited for mobile network performance.
- Do not let NPC police or emergency services become tools for repeatedly targeting or harassing a specific player.

## City response and consequences

- NPC witnesses may trigger a city response when an encounter becomes disruptive.
- Use a simple wanted/attention meter with clear ways to resolve it through time, leaving the area, or completing a civic task.
- Police and emergency services should prioritise de-escalation, rescue, and scene management in this system.
- Add clinics, ambulance bays, police stations, dispatch points, and emergency vehicle depots as connected city locations.
- Keep all feedback stylised and non-graphic.

## Equipment boundary

Fictional equipment may appear as cosmetic or abstract arcade inventory items. This specification does not call for realistic firearm operation, real-world weapon handling, ballistic simulation, or instructions that reproduce real violence. The focus is on open-world atmosphere, player choice, fairness, emergency response, and non-graphic game feedback.

## Technical implementation sequence

1. Add a server-authoritative encounter and dispatch state model with automated tests.
2. Add safe-zone and spawn-protection checks shared by browser and Unity clients.
3. Add NPC witness detection, police/ambulance call decisions, and dispatch deduplication.
4. Add a compact touch-friendly dispatch status and emergency interaction HUD.
5. Add police arrival, non-graphic arrest/escort, ambulance rescue, and clinic recovery flows.
6. Add city attention/witness events, cooldown handling, and emergency vehicle navigation.
7. Add multiplayer abuse-prevention tests and telemetry.
8. Connect the Unity client only after its WebSocket session protocol is integrated and tested.

## Acceptance checks

- Players cannot start or continue encounters inside protected zones.
- PvP challenges require both players to accept.
- NPC police and ambulance calls create deduplicated, server-validated dispatch events.
- Police dispatch cannot be abused to repeatedly target a player.
- Ambulance dispatch can help a player regardless of who caused the incident.
- Arrest and rescue flows are non-graphic, clear, and allow appropriate player feedback.
- A player can always disengage and return to normal free roam.
- The UI works in portrait and landscape without blocking movement controls.
- Tests cover safe zones, spawn protection, cooldowns, disconnects, repeated-target prevention, dispatch rates, and emergency response state transitions.
