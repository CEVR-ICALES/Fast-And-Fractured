using System.Collections.Generic;
using UnityEngine;

namespace FastAndFractured.Customization
{
    public static class LegacySkins
    {
        public const int VARIANTS = 3;
        public const int FULLY_UNLOCKED_PIECES = 5;
        public const string SELECTED_PLAYER_KEY = "Selected_Player";
        public const string ITEM_ID_SEPARATOR = ".";

        public static string ItemId(string character, string slotId, int variant) => character + ITEM_ID_SEPARATOR + slotId + ITEM_ID_SEPARATOR + variant;

        public static string UnlockKey(string character, int variant) => CharacterCode.Of(character, variant);

        public static void Migrate(CustomizationProfile profile, CustomizationCatalog catalog, IEnumerable<string> characters, System.Func<string, int> pieces)
        {
            if (profile.LegacyMigrated) return;
            foreach (string character in characters)
            {
                CustomizationProfile.CharacterPresets presets = profile.PresetsOf(character);
                presets.presets.Clear();
                for (int variant = 0; variant < Mathf.Min(VARIANTS, catalog.PresetsPerCharacter); variant++)
                {
                    bool owned = variant == LevelConstants.DEFAULT_SKIN_ID || pieces(UnlockKey(character, variant)) >= FULLY_UNLOCKED_PIECES;
                    var preset = new CustomizationPreset();
                    foreach (CustomizationSlot slot in catalog.Slots)
                    {
                        UnlockableItem item = catalog.Item(ItemId(character, slot.Id, variant));
                        if (item == null) continue;
                        if (owned && !item.UnlockedByDefault && !profile.Unlocked.Contains(item.Id)) profile.Unlocked.Add(item.Id);
                        if (owned) preset.Set(slot.Id, item.Id);
                    }
                    presets.presets.Add(preset);
                }
            }
            profile.LegacyMigrated = true;
        }

        public static void MigrateSelection(CustomizationProfile profile, string selectedCode)
        {
            if (string.IsNullOrEmpty(selectedCode)) return;
            string character = CharacterCode.CharacterOf(selectedCode);
            if (string.IsNullOrWhiteSpace(character)) return;
            profile.PresetsOf(character).selected = CharacterCode.PresetOf(selectedCode);
        }
    }
}
