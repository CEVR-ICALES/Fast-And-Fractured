using UnityEngine;

namespace FastAndFractured.Customization
{
    public abstract class UnlockableItem : ScriptableObject
    {
        public string Id => string.IsNullOrEmpty(id) ? name : id;
        public string DisplayNameKey => displayNameKey;
        public Sprite Icon => icon;
        public bool UnlockedByDefault => unlockedByDefault;

        [Tooltip("Saved in the player's profile. Never rename one that shipped.")]
        [SerializeField] private string id;
        [SerializeField] private string displayNameKey;
        [SerializeField] private Sprite icon;
        [SerializeField] private bool unlockedByDefault;
    }
}
