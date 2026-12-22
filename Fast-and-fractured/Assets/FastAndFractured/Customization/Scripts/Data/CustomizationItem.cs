using System.Collections.Generic;
using UnityEngine;

namespace FastAndFractured.Customization
{
    public abstract class CustomizationItem : UnlockableItem
    {
        public CharacterData Character => character;
        public abstract IEnumerable<CustomizationSlot> Slots { get; }

        [SerializeField] private CharacterData character;

        public bool BelongsTo(string characterName) => character != null && character.CharacterName == characterName;

        public bool Fits(string characterName, CustomizationSlot slot)
        {
            if (!BelongsTo(characterName) || slot == null) return false;
            foreach (CustomizationSlot allowed in Slots)
                if (allowed == slot) return true;
            return false;
        }

        public abstract void Apply(CustomizationRig rig, CustomizationSlot slot);
    }
}
