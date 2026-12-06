# Lagos district dressing implementation

## Scope

This change adds a runtime decoration pass to the existing browser Three.js city. It is the first visible environment-dressing implementation, not a claim that the entire Lagos map has production art.

## Runtime integration

- `public/index.html` loads `/lagos-district-dressing.js` after the core city script.
- The module waits for the shared `window.scene` and Three.js runtime before adding props.
- The pass is idempotent, so it will not duplicate decoration if initialisation is retried.
- Existing building, road, collision, and world-generation logic is not replaced.

## Visible props

The first pass dresses five existing city areas: VI/Eko, Lekki, Ikeja, Surulere, and Mainland Market. It adds palm trees where appropriate, street lamps, benches, planted planters, bollards, market counters and canopies, plus small district identity signs.

Repeated geometry is batched with `THREE.InstancedMesh` to keep draw calls controlled on mobile devices. The props are lightweight scene geometry; they are not imported high-detail GLB assets.

## Limitations and next work

- Placement is an initial visual pass and still needs in-game visual QA for clipping, collision clearance, and exact sidewalk alignment.
- No new high-detail building GLBs, animated crowds, traffic upgrades, or weather effects are included here.
- Follow-up work should add district-specific shopfront detail, road markings and street furniture, then verify frame time on a low-end Android device.
- This module is browser Three.js code. It does not implement the parallel Unity client.

## Verification status

Automated tests assert that the module is loaded, idempotent, covers the five named districts, and uses instancing. These are source-level checks; they are not a browser gameplay test. GitHub Actions has not yet reported a run for the current PR head.
