using UnityEngine;

namespace FastAndFractured.Customization
{
    public sealed class CustomizationAnchor : MonoBehaviour
    {
        public CustomizationSlot Slot => slot;

        [SerializeField] private CustomizationSlot slot;

        public void Assign(CustomizationSlot target) => slot = target;
    }
}
