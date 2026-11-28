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

## Multiplayer fairness

- Make player-versus-player encounters opt-in through a duel/challenge state.
- Never allow attacks in protected areas such as homes, shops, garages, spawn points, and designated safe zones.
- Add a short spawn-protection window and prevent repeated targeting of the same player.
- Provide block, report, and recent-encounter tools.
- Validate encounter state and cooldowns on the server; do not trust client-only decisions.
- Keep encounter events small and rate-limited for mobile network performance.

## City response and consequences

- NPC witnesses may trigger a city response when an encounter becomes disruptive.
- Use a simple wanted/attention meter with clear ways to resolve it through time, leaving the area, or completing a civic task.
- Police and emergency services should prioritise de-escalation and scene management in this system.
- Keep all feedback stylised and non-graphic.

## Equipment boundary

Fictional equipment may appear as cosmetic or abstract arcade inventory items. This specification does not call for realistic firearm operation, real-world weapon handling, ballistic simulation, or instructions that reproduce real violence. The focus is on open-world atmosphere, player choice, fairness, and non-graphic game feedback.

## Technical implementation sequence

1. Add a server-authoritative encounter state model and tests.
2. Add safe-zone and spawn-protection checks shared by browser and Unity clients.
3. Add NPC encounter triggers and a compact touch-friendly interaction HUD.
4. Add city attention/witness events and cooldown handling.
5. Add multiplayer abuse-prevention tests and telemetry.
6. Connect the Unity client only after its WebSocket session protocol is integrated and tested.

## Acceptance checks

- Players cannot start or continue encounters inside protected zones.
- PvP challenges require both players to accept.
- Encounter state, cooldowns, and rewards are server-validated.
- A player can always disengage and return to normal free roam.
- The UI works in portrait and landscape without blocking movement controls.
- Tests cover safe zones, spawn protection, cooldowns, disconnects, and repeated-target prevention.
