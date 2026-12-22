using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FastAndFractured.Customization
{
    public sealed class CustomizationTile : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public event Action Focused;
        public event Action Unfocused;

        public void OnSelect(BaseEventData eventData) => Focused?.Invoke();

        public void OnDeselect(BaseEventData eventData) => Unfocused?.Invoke();

        public void OnPointerEnter(PointerEventData eventData) => Focused?.Invoke();

        public void OnPointerExit(PointerEventData eventData) => Unfocused?.Invoke();
    }
}
