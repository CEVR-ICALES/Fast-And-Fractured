using System;
using System.Collections.Generic;
using UnityEngine;

namespace FastAndFractured.Customization
{
    [Serializable]
    public sealed class CustomizationProfile
    {
        [Serializable]
        public sealed class CharacterPresets
        {
            public string character;
            public int selected;
            public List<CustomizationPreset> presets = new List<CustomizationPreset>();
        }

        public List<string> Unlocked => unlocked;
        public List<CharacterPresets> Characters => characters;
        public bool LegacyMigrated { get => legacyMigrated; set => legacyMigrated = value; }

        [SerializeField] private List<string> unlocked = new List<string>();
        [SerializeField] private List<CharacterPresets> characters = new List<CharacterPresets>();
        [SerializeField] private bool legacyMigrated;

        public CharacterPresets PresetsOf(string character)
        {
            foreach (CharacterPresets presets in characters)
                if (presets.character == character) return presets;
            var created = new CharacterPresets { character = character };
            characters.Add(created);
            return created;
        }
    }
}
