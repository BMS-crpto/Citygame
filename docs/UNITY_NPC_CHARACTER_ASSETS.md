# Ambient NPC character asset integration

## What changed
- The Unity pedestrian greybox keeps its lightweight capsule collider/movement root but no longer renders the capsule as the character body.
- Pedestrians asynchronously load a random curated human GLB from the project's existing model library: man, woman, businessman, suit, punk, Male and Female.
- NPC models are scaled to a common approximate height and aligned to the pedestrian's ground plane.
- The Editor asset intake stages these models into `Assets/StreamingAssets/Characters` alongside the player models.
- Initial loads are staggered to reduce the chance of a single-frame import spike on mobile devices.

## Editor workflow
1. Open the Unity 6000.0.32f1 project.
2. Run **Citygame > Create Foundation Scene** or **Citygame > Import Existing Player Characters**.
3. Confirm the seven curated GLBs exist under `Assets/StreamingAssets/Characters`.
4. Enter Play mode and inspect pedestrian model orientation, ground alignment, material rendering and memory use.

## Limitations
- These are the existing repository GLBs, not newly generated premium character packs.
- Visual quality, humanoid rigging, animation clips, skin weights and licensing still require manual asset QA.
- Pedestrian movement remains the existing lightweight sidewalk route system; this change does not claim advanced navigation or crowd simulation.
- Unity compilation and Android profiling remain pending until the licensed Unity environment is available.
