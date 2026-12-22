using System;
using System.Collections.Generic;
using UnityEngine;

namespace FastAndFractured.Customization
{
    public static class PlayerCustomization
    {
        public const char LOADOUT_SEPARATOR = '=';

        public static event Action Changed;

        public static CustomizationCatalog Catalog => _catalog != null ? _catalog : _catalog = CustomizationCatalog.Load();

        public static UnlockLedger Ledger
        {
            get { EnsureLoaded(); return _ledger; }
        }

        public static PresetBook Presets
        {
            get { EnsureLoaded(); return _presets; }
        }

        private static ICustomizationStore _store;
        private static CustomizationCatalog _catalog;
        private static CustomizationProfile _profile;
        private static UnlockLedger _ledger;
        private static PresetBook _presets;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Changed = null;
            Use(null, null);
        }

        public static void Use(ICustomizationStore store, CustomizationCatalog catalog)
        {
            _store = store;
            _catalog = catalog;
            _profile = null;
            _ledger = null;
            _presets = null;
        }

        #region Queries

        public static CustomizationPreset PresetOf(string characterCode) =>
            Presets.Resolve(CharacterCode.CharacterOf(characterCode), CharacterCode.PresetOf(characterCode));

        public static string LoadoutOf(string characterCode) => LoadoutCode.Write(PresetOf(characterCode));

        public static string SelectedCode(string character) => CharacterCode.Of(character, Presets.SelectedIndex(character));

        public static string AppliedLoadoutOf(GameObject model)
        {
            CustomizationRig rig = model != null ? model.GetComponentInChildren<CustomizationRig>(true) : null;
            return rig != null && rig.Applied != null ? LoadoutCode.Write(rig.Applied) : null;
        }

        public static CustomizationPreset Sanitized(string character, string loadout) =>
            Presets.Sanitize(character, LoadoutCode.Read(loadout), false);

        public static List<string> SelectedLoadouts()
        {
            var loadouts = new List<string>();
            foreach (string character in CharactersInCatalog())
            {
                string code = SelectedCode(character);
                loadouts.Add(code + LOADOUT_SEPARATOR + LoadoutOf(code));
            }
            return loadouts;
        }

        public static T EquippedIn<T>(CustomizationPreset preset, CustomizationSlot slot) where T : CustomizationItem =>
            preset == null || slot == null ? null : Catalog.Item(preset.ItemIn(slot.Id)) as T;

        #endregion

        #region Applying

        public static bool ApplyTo(GameObject model, string characterCode) => ApplyTo(model, PresetOf(characterCode));

        public static bool ApplyTo(GameObject model, CustomizationPreset preset)
        {
            if (model == null) return false;
            CustomizationRig rig = model.GetComponentInChildren<CustomizationRig>(true);
            if (rig == null) return false;
            rig.Apply(preset, Catalog);
            return true;
        }

        #endregion

        #region Unlocking

        public static List<UnlockableItem> UnlockEverything() => Ledger.GrantAll(Catalog.Items);

        #endregion

        #region Loading

        private static void EnsureLoaded()
        {
            if (_profile != null) return;
            if (_store == null) _store = new PlayerPrefsCustomizationStore();
            _profile = _store.Load();
            if (!_profile.LegacyMigrated)
            {
                LegacySkins.MigrateSelection(_profile, PlayerPrefs.GetString(LegacySkins.SELECTED_PLAYER_KEY, string.Empty));
                LegacySkins.Migrate(_profile, Catalog, CharactersInCatalog(), key => PlayerPrefs.GetInt(key, 0));
                Save();
            }
            _ledger = new UnlockLedger(_profile, Save);
            _presets = new PresetBook(_profile, _ledger, Catalog, Save);
            _ledger.Unlocked += _ => Changed?.Invoke();
            _presets.Changed += _ => Changed?.Invoke();
        }

        private static void Save() => _store.Save(_profile);

        private static IEnumerable<string> CharactersInCatalog()
        {
            var characters = new List<string>();
            foreach (UnlockableItem item in Catalog.Items)
                if (item is CustomizationItem customization && customization.Character != null && !characters.Contains(customization.Character.CharacterName))
                    characters.Add(customization.Character.CharacterName);
            return characters;
        }

        #endregion
    }
}
