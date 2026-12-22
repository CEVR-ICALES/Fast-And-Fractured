using System.Collections.Generic;
using UnityEngine;

namespace FastAndFractured.Customization
{
    [CreateAssetMenu(menuName = "Fast And Fractured/Customization/Catalog", fileName = "CustomizationCatalog")]
    public sealed class CustomizationCatalog : ScriptableObject
    {
        public const string RESOURCES_PATH = "Customization/CustomizationCatalog";

        public int PresetsPerCharacter => presetsPerCharacter;
        public IReadOnlyList<CustomizationSlot> Slots => slots;
        public IReadOnlyList<UnlockableItem> Items => items;

        [Min(1)]
        [SerializeField] private int presetsPerCharacter = 3;
        [Tooltip("Every kind of slot the game has, in the order the menus show them.")]
        [SerializeField] private List<CustomizationSlot> slots = new List<CustomizationSlot>();
        [SerializeField] private List<UnlockableItem> items = new List<UnlockableItem>();

        private static CustomizationCatalog _loaded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => _loaded = null;

        public static CustomizationCatalog Load()
        {
            if (_loaded == null) _loaded = Resources.Load<CustomizationCatalog>(RESOURCES_PATH);
            if (_loaded == null) _loaded = CreateInstance<CustomizationCatalog>();
            return _loaded;
        }

        public CustomizationSlot Slot(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (CustomizationSlot slot in slots)
                if (slot != null && slot.Id == id) return slot;
            return null;
        }

        public UnlockableItem Item(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (UnlockableItem item in items)
                if (item != null && item.Id == id) return item;
            return null;
        }

        public IEnumerable<CustomizationSlot> SlotsIn(CustomizationCategory category)
        {
            foreach (CustomizationSlot slot in slots)
                if (slot != null && slot.Category == category) yield return slot;
        }

        public IEnumerable<CustomizationItem> ItemsFor(string characterName, CustomizationSlot slot)
        {
            foreach (UnlockableItem item in items)
                if (item is CustomizationItem customization && customization.Fits(characterName, slot)) yield return customization;
        }

        public CustomizationItem DefaultFor(string characterName, CustomizationSlot slot)
        {
            foreach (CustomizationItem item in ItemsFor(characterName, slot))
                if (item.UnlockedByDefault) return item;
            return null;
        }
    }
}
