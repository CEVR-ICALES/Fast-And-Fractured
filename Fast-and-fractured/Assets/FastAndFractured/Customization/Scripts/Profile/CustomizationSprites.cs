using UnityEngine;

namespace FastAndFractured.Customization
{
    public static class CustomizationSprites
    {
        public const string CHARACTER_SKIN_SLOT = "CharacterSkin";
        public const string HALF_BODY_SUFFIX = "_HALFBODY";

        public static string KeyFor(GameObject model, string fallbackCode)
        {
            CustomizationRig rig = model != null ? model.GetComponentInChildren<CustomizationRig>(true) : null;
            if (rig != null && rig.Applied != null && rig.Character != null) return KeyFor(rig.Character.CharacterName, rig.Applied);
            return string.IsNullOrEmpty(fallbackCode) ? fallbackCode : KeyFor(fallbackCode);
        }

        public static string KeyFor(string characterCode) => KeyFor(CharacterCode.CharacterOf(characterCode), PlayerCustomization.PresetOf(characterCode));

        public static string KeyFor(string character, string loadout) => KeyFor(character, PlayerCustomization.Sanitized(character, loadout));

        public static string KeyFor(string character, CustomizationPreset preset)
        {
            CustomizationSlot slot = PlayerCustomization.Catalog.Slot(CHARACTER_SKIN_SLOT);
            MaterialSkinItem skin = PlayerCustomization.EquippedIn<MaterialSkinItem>(preset, slot);
            return skin != null && !string.IsNullOrEmpty(skin.SpriteCode) ? skin.SpriteCode : CharacterCode.Of(character, LevelConstants.DEFAULT_SKIN_ID);
        }
    }
}
