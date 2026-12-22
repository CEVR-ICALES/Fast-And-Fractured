using UnityEngine;

namespace FastAndFractured.Customization
{
    [CreateAssetMenu(menuName = "Fast And Fractured/Customization/Slot", fileName = "Slot")]
    public sealed class CustomizationSlot : ScriptableObject
    {
        public string Id => string.IsNullOrEmpty(id) ? name : id;
        public string DisplayNameKey => displayNameKey;
        public CustomizationCategory Category => category;
        public bool Required => required;

        [Tooltip("Saved in the player's presets. Never rename one that shipped.")]
        [SerializeField] private string id;
        [SerializeField] private string displayNameKey;
        [SerializeField] private CustomizationCategory category;
        [Tooltip("Always holds an item: the character's default one when nothing else is equipped.")]
        [SerializeField] private bool required;
    }
}
