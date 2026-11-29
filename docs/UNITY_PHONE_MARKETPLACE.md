# Unity Phone Brand Marketplace

The Unity phone screen includes a **Phones** catalogue with virtual Naira prices and saved ownership/equipping.

## Catalogue
- Tecno: Spark, Camon, Phantom
- Infinix: Smart, Note, Zero
- itel: A Series
- Samsung: Galaxy A, Galaxy S
- Apple: iPhone SE, iPhone, iPhone Pro
- Xiaomi: Redmi and Xiaomi
- OPPO: Reno
- Vivo: V Series

## Current behaviour
- Players receive a basic City phone in their saved ownership inventory.
- The catalogue is accessible from the in-game phone home screen.
- Purchase checks the saved wallet balance, deducts virtual cash, records ownership, and equips the purchased model.
- Players can equip a previously owned phone without paying again.
- Ownership and equipped model are stored in the Unity local save file.

## Limitations
This is a catalogue/ownership prototype using model names and virtual prices. It does not yet create brand-specific device meshes, skins, animations, or storage/performance tiers, and this local-save prototype is not yet authoritative multiplayer inventory.

## Visual theme update
- The phone shell and home screen now use a restrained accent theme based on the equipped catalogue brand.
- Save loading normalizes missing phone inventory and invalid equipped-device values to City Basic.
- Purchase-item code no longer contains duplicated phone-inventory initialization.

## Verification status
- Source updates committed to the marketplace branch.
- Unity Editor compilation and device tests have not been run; Unity license activation remains an external build prerequisite.


## Phone UI theme pass

- The equipped model is now displayed in the phone home-screen header.
- The Unity phone frame and home wallpaper use model-family color accents (original Citygame colors, not copied manufacturer UI).
- This remains a visual prototype: distinct 3D device meshes, brand logos, animations, and on-device Unity validation are not included.
