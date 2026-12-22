using System;
using UnityEngine;

namespace FastAndFractured.Customization
{
    public sealed class PresetBook
    {
        public event Action<string> Changed;

        public int Count => _catalog.PresetsPerCharacter;

        private readonly CustomizationProfile _profile;
        private readonly UnlockLedger _ledger;
        private readonly CustomizationCatalog _catalog;
        private readonly Action _save;

        public PresetBook(CustomizationProfile profile, UnlockLedger ledger, CustomizationCatalog catalog, Action save)
        {
            _profile = profile;
            _ledger = ledger;
            _catalog = catalog;
            _save = save;
        }

        #region Selection

        public int SelectedIndex(string character) => Mathf.Clamp(_profile.PresetsOf(character).selected, 0, Count - 1);

        public void Select(string character, int index)
        {
            _profile.PresetsOf(character).selected = Mathf.Clamp(index, 0, Count - 1);
            _save?.Invoke();
            Changed?.Invoke(character);
        }

        public CustomizationPreset Selected(string character) => Resolve(character, SelectedIndex(character));

        #endregion

        #region Editing

        public bool Equip(string character, int index, CustomizationSlot slot, CustomizationItem item)
        {
            if (slot == null || !IsValidIndex(index)) return false;
            if (item == null && slot.Required) return false;
            if (item != null && !CanEquip(character, slot, item)) return false;
            CustomizationPreset stored = Stored(character, index);
            if (item == null) stored.Clear(slot.Id);
            else stored.Set(slot.Id, item.Id);
            _save?.Invoke();
            Changed?.Invoke(character);
            return true;
        }

        public bool CanEquip(string character, CustomizationSlot slot, CustomizationItem item) =>
            item != null && item.Fits(character, slot) && _ledger.IsUnlocked(item);

        #endregion

        #region Resolving

        public CustomizationPreset Resolve(string character, int index)
        {
            CustomizationPreset stored = IsValidIndex(index) ? Stored(character, index) : new CustomizationPreset();
            return Sanitize(character, stored, true);
        }

        public CustomizationPreset Sanitize(string character, CustomizationPreset preset, bool checkUnlocks)
        {
            var result = new CustomizationPreset();
            foreach (CustomizationSlot slot in _catalog.Slots)
            {
                if (slot == null) continue;
                CustomizationItem item = _catalog.Item(preset?.ItemIn(slot.Id)) as CustomizationItem;
                bool valid = item != null && item.Fits(character, slot) && (!checkUnlocks || _ledger.IsUnlocked(item));
                if (!valid && slot.Required) item = _catalog.DefaultFor(character, slot);
                else if (!valid) item = null;
                if (item != null) result.Set(slot.Id, item.Id);
            }
            return result;
        }

        #endregion

        #region Helpers

        private bool IsValidIndex(int index) => index >= 0 && index < Count;

        private CustomizationPreset Stored(string character, int index)
        {
            CustomizationProfile.CharacterPresets presets = _profile.PresetsOf(character);
            Grow(presets);
            return presets.presets[index];
        }

        private void Grow(CustomizationProfile.CharacterPresets presets)
        {
            while (presets.presets.Count < Count) presets.presets.Add(new CustomizationPreset());
            for (int i = 0; i < presets.presets.Count; i++)
                if (presets.presets[i] == null) presets.presets[i] = new CustomizationPreset();
        }

        #endregion
    }
}
