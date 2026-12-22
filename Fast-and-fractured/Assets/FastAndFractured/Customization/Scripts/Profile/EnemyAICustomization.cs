using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FastAndFractured.Customization
{
    public static class EnemyAICustomization
    {
        public const string ENABLED_KEY = "Customization_EnemyAICustomized";
        public const float OPTIONAL_SLOT_CHANCE = 0.5f;

        public static bool Enabled
        {
            get => PlayerPrefs.GetInt(ENABLED_KEY, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(ENABLED_KEY, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        private static readonly System.Random _random = new System.Random();

        public static CustomizationPreset For(string character) =>
            Enabled ? Randomized(character, PlayerCustomization.Catalog, _random) : Defaults(character, PlayerCustomization.Catalog);

        public static CustomizationPreset Randomized(string character, CustomizationCatalog catalog, System.Random random)
        {
            var preset = new CustomizationPreset();
            var used = new HashSet<string>();
            foreach (CustomizationSlot slot in catalog.Slots)
            {
                if (slot == null) continue;
                if (!slot.Required && random.NextDouble() >= OPTIONAL_SLOT_CHANCE) continue;
                List<CustomizationItem> items = catalog.ItemsFor(character, slot).Where(item => !used.Contains(item.Id)).ToList();
                if (items.Count == 0) continue;
                CustomizationItem pick = items[random.Next(items.Count)];
                used.Add(pick.Id);
                preset.Set(slot.Id, pick.Id);
            }
            return preset;
        }

        public static CustomizationPreset Defaults(string character, CustomizationCatalog catalog)
        {
            var preset = new CustomizationPreset();
            foreach (CustomizationSlot slot in catalog.Slots)
            {
                if (slot == null || !slot.Required) continue;
                CustomizationItem item = catalog.DefaultFor(character, slot);
                if (item != null) preset.Set(slot.Id, item.Id);
            }
            return preset;
        }
    }
}
