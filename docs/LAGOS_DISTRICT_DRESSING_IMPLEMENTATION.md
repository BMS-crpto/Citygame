# Lagos street integration and vehicle handling

## Decision

The additional district-dressing runtime pass has been removed. Inspection showed that the established `public/citygame-lagos-streets.js` already builds streetlights, storm drains, bus shelters, traffic signals and district signs. The extra pass repeated several of those props and used approximate district-centre coordinates that were not safe relative to the 64-metre building grid.

The live entry point now relies on the established street system rather than loading a second overlapping decoration layer. No new props are placed until they can be positioned from verified road and building geometry.

## Vehicle handling update

The existing player movement loop now uses per-class vehicle tuning:
- Different acceleration, braking, drag, reverse limits, maximum speeds and steering response for buses, keke, motorcycles, emergency trucks, sports cars and standard cars.
- Throttle input accelerates progressively.
- Opposite-direction input brakes before changing direction, instead of immediately applying reverse torque.
- Releasing the accelerator applies exponential rolling drag.
- Steering response scales with vehicle speed and reverses correctly while reversing.

This is an arcade handling improvement to the existing browser vehicle controller. It is not a full rigid-body simulation: suspension, tyre friction, transmission gears, damage, wheel animation and detailed interior controls remain future work.

## Verification

The automated test now checks that the live entry point uses the established street infrastructure, does not load the removed overlapping pass, and retains the vehicle-handling tuning and braking logic. These are source-level checks. Browser gameplay and Android device performance still require separate verification.
