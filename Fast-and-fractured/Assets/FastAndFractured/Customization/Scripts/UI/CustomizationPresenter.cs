using System;
using System.Collections.Generic;

namespace FastAndFractured.Customization
{
    public sealed class CustomizationPresenter
    {
        public struct ItemEntry
        {
            public CustomizationItem item;
            public bool unlocked;
            public bool equipped;
            public int unlockLevel;
        }

        public event Action Changed;

        public IReadOnlyList<string> Characters => _characters;
        public IReadOnlyList<CustomizationCategory> Categories => CATEGORIES;
        public string Character { get; private set; }
        public int PresetIndex { get; private set; }
        public int PresetCount => _presets.Count;
        public CustomizationCategory Category { get; private set; }
        public CustomizationSlot Slot { get; private set; }
        public CustomizationPreset Preset => _presets.Resolve(Character, PresetIndex);
        public string CurrentCode => CharacterCode.Of(Character, PresetIndex);

        private static readonly CustomizationCategory[] CATEGORIES =
            { CustomizationCategory.CHARACTER, CustomizationCategory.VEHICLE, CustomizationCategory.EXTRAS };

        private readonly CustomizationCatalog _catalog;
        private readonly UnlockLedger _ledger;
        private readonly PresetBook _presets;
        private readonly RewardTable _rewards;
        private readonly List<string> _characters;

        public CustomizationPresenter(CustomizationCatalog catalog, UnlockLedger ledger, PresetBook presets, RewardTable rewards, IEnumerable<string> characters)
        {
            _catalog = catalog;
            _ledger = ledger;
            _presets = presets;
            _rewards = rewards;
            _characters = new List<string>(characters ?? Array.Empty<string>());
            Category = CustomizationCategory.CHARACTER;
            if (_characters.Count > 0) SelectCharacter(_characters[0]);
        }

        #region Navigation

        public void SelectCharacter(string character)
        {
            if (!_characters.Contains(character)) return;
            Character = character;
            PresetIndex = _presets.SelectedIndex(character);
            Slot = FirstSlotIn(Category);
            Changed?.Invoke();
        }

        public void SelectPreset(int index)
        {
            if (Character == null || index < 0 || index >= PresetCount) return;
            PresetIndex = index;
            _presets.Select(Character, index);
            Changed?.Invoke();
        }

        public void SelectCategory(CustomizationCategory category)
        {
            Category = category;
            Slot = FirstSlotIn(category);
            Changed?.Invoke();
        }

        public void SelectSlot(CustomizationSlot slot)
        {
            if (slot == null || slot.Category != Category) return;
            Slot = slot;
            Changed?.Invoke();
        }

        #endregion

        #region Items

        public List<CustomizationSlot> SlotsInCategory() => new List<CustomizationSlot>(_catalog.SlotsIn(Category));

        public bool HasSlots(CustomizationCategory category)
        {
            foreach (CustomizationSlot slot in _catalog.SlotsIn(category)) return true;
            return false;
        }

        public List<ItemEntry> Items() => ItemsIn(Slot);

        public List<ItemEntry> ItemsIn(CustomizationSlot slot)
        {
            var entries = new List<ItemEntry>();
            if (slot == null || Character == null) return entries;
            string equipped = Preset.ItemIn(slot.Id);
            if (!slot.Required)
                entries.Add(new ItemEntry { item = null, unlocked = true, equipped = string.IsNullOrEmpty(equipped), unlockLevel = RewardTable.NO_LEVEL });
            foreach (CustomizationItem item in _catalog.ItemsFor(Character, slot))
                entries.Add(new ItemEntry
                {
                    item = item,
                    unlocked = _ledger.IsUnlocked(item),
                    equipped = item.Id == equipped,
                    unlockLevel = _rewards != null ? _rewards.LevelOf(item) : RewardTable.NO_LEVEL,
                });
            return entries;
        }

        public bool Equip(CustomizationItem item) => Equip(Slot, item);

        public bool Equip(CustomizationSlot slot, CustomizationItem item)
        {
            if (Character == null || slot == null || slot.Category != Category) return false;
            Slot = slot;
            if (!_presets.Equip(Character, PresetIndex, slot, item)) return false;
            Changed?.Invoke();
            return true;
        }

        #endregion

        #region Helpers

        private CustomizationSlot FirstSlotIn(CustomizationCategory category)
        {
            foreach (CustomizationSlot slot in _catalog.SlotsIn(category)) return slot;
            return null;
        }

        #endregion
    }
}
