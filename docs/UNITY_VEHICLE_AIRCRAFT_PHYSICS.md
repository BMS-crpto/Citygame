# Citygame vehicle and aircraft physics foundation

## Current state
The existing `RideableCar` remains a simplified kinematic driving controller. This is not yet realistic vehicle simulation. The repository has an `airplane.glb` visual asset, but an asset alone does not make a flyable aircraft.

## New physics components
- `CitygameWheelVehiclePhysics`: Rigidbody and WheelCollider dynamics, wheel motor torque, steering reduction at speed, service braking, handbrake, suspension contact, anti-roll assistance and wheel-mesh pose updates.
- `CitygameAircraftController`: arcade flight dynamics with thrust, speed-dependent lift, drag, pitch/roll/yaw control and angular damping. This is fictional game physics, not a real aircraft operating model.

## Required prefab wiring
### Road vehicle
1. Use a non-kinematic Rigidbody on the vehicle root.
2. Create four child WheelColliders at measured wheel centres.
3. Assign front wheels as steerable; assign powered wheels according to the drivetrain; assign rear wheels to handbrake as appropriate.
4. Assign each visible wheel mesh to its matching WheelCollider entry.
5. Tune suspension spring/damper, friction curves, mass, centre of mass and torque per vehicle class.
6. Do not add this component to the same prefab as the old kinematic `RideableCar` controller until the player enter/exit and camera integration is migrated.

### Aircraft
1. Put a non-kinematic Rigidbody and this controller on the aircraft root.
2. Set the model's forward axis to local +Z and up axis to local +Y.
3. Tune thrust, mass, lift and drag for each aircraft class.
4. Add landing gear colliders, interaction/boarding, camera modes, engine audio and mobile control UI in the aircraft prefab/integration pass.

## Validation boundary
Repository text/quality tests can verify source presence and configuration contracts. Only Unity Editor compilation, Play Mode tests and Android device tests can confirm actual handling, takeoff, landing, collisions, frame-time and touch controls. None of those runtime checks are claimed by this document.
