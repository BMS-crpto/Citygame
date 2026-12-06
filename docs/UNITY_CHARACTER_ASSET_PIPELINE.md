# Unity player character asset pipeline

## What this adds

- A curated player-model intake command stages the repository's existing `public/models/Male.glb` and `public/models/Female.glb` into Unity `StreamingAssets/Characters`.
- The generated foundation scene now uses an invisible `CharacterController` gameplay root with a GLB visual child instead of rendering a primitive capsule.
- `CitygameCharacterVisuals` loads the selected model through the project's pinned glTFast package, scales it to a consistent character height, and aligns its feet with the controller base.
- The selected visual model is stored locally using PlayerPrefs. Calling `SetCharacterModel("Female.glb")` or `SetCharacterModel("Male.glb")` changes the appearance without changing the player's gameplay identity or save data.

## Editor workflow

1. Open the Unity project at `unity/` with Unity 6000.0.32f1.
2. Run **Citygame > Import Existing Player Characters**, or use **Citygame > Create Foundation Scene** (which runs the import step automatically).
3. Confirm that both models are copied into `unity/Assets/StreamingAssets/Characters/`.
4. Enter Play mode and inspect model scale, ground alignment, materials, and any imported animation components.

## Important limitations

- This is a real-asset loading pipeline, not a claim that the current GLBs are production-ready character art.
- The repository's model files must still be inspected for humanoid rig quality, skin weights, facial detail, material quality, and animation compatibility.
- No new character meshes, motion clips, facial rigs, clothing variants, or NPC diversity packs are included in this change.
- Unity Editor compilation and Android runtime validation remain pending because the licensed Unity build environment is not currently available.
- Keep the canonical GLB source files in `public/models`; the editor command only stages copies for Unity builds.
