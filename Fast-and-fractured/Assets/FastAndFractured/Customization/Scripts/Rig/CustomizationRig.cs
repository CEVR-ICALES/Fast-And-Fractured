using System;
using System.Collections.Generic;
using UnityEngine;

namespace FastAndFractured.Customization
{
    public sealed class CustomizationRig : MonoBehaviour
    {
        [Serializable]
        public struct SlotRenderers
        {
            public CustomizationSlot slot;
            public List<Renderer> renderers;
        }

        public event Action Changed;

        public CharacterData Character => character;
        public IReadOnlyList<SlotRenderers> RendererGroups => rendererGroups;
        public CustomizationPreset Applied { get; private set; }

        [SerializeField] private CharacterData character;
        [SerializeField] private List<SlotRenderers> rendererGroups = new List<SlotRenderers>();

        private readonly Dictionary<Renderer, Material[]> _originalMaterials = new Dictionary<Renderer, Material[]>();
        private readonly List<GameObject> _attachments = new List<GameObject>();
        private static readonly List<Renderer> NO_RENDERERS = new List<Renderer>();

        #region Setup

        public void Configure(CharacterData owner, List<SlotRenderers> groups)
        {
            character = owner;
            rendererGroups = groups ?? new List<SlotRenderers>();
        }

        #endregion

        #region Applying

        public void Apply(CustomizationPreset preset, CustomizationCatalog catalog)
        {
            RestoreOriginals();
            Applied = preset?.Clone();
            if (preset != null && catalog != null && character != null)
                foreach (CustomizationSlot slot in catalog.Slots)
                {
                    if (slot == null) continue;
                    if (catalog.Item(preset.ItemIn(slot.Id)) is CustomizationItem item && item.Fits(character.CharacterName, slot))
                        item.Apply(this, slot);
                }
            Changed?.Invoke();
        }

        public void Clear()
        {
            RestoreOriginals();
            Applied = null;
            Changed?.Invoke();
        }

        #endregion

        #region Item access

        public IReadOnlyList<Renderer> RenderersOf(CustomizationSlot slot)
        {
            foreach (SlotRenderers group in rendererGroups)
            {
                if (group.slot != slot || group.renderers == null) continue;
                foreach (Renderer renderer in group.renderers)
                    if (renderer != null && !_originalMaterials.ContainsKey(renderer)) _originalMaterials.Add(renderer, renderer.sharedMaterials);
                return group.renderers;
            }
            return NO_RENDERERS;
        }

        public Transform AnchorOf(CustomizationSlot slot)
        {
            foreach (CustomizationAnchor anchor in GetComponentsInChildren<CustomizationAnchor>(true))
                if (anchor.Slot == slot) return anchor.transform;
            return null;
        }

        public void Attach(GameObject attachment)
        {
            foreach (Collider collider in attachment.GetComponentsInChildren<Collider>(true)) DestroySafely(collider);
            foreach (Rigidbody body in attachment.GetComponentsInChildren<Rigidbody>(true)) DestroySafely(body);
            _attachments.Add(attachment);
        }

        #endregion

        #region Helpers

        private void RestoreOriginals()
        {
            foreach (GameObject attachment in _attachments)
                if (attachment != null) DestroySafely(attachment);
            _attachments.Clear();
            foreach (KeyValuePair<Renderer, Material[]> original in _originalMaterials)
                if (original.Key != null) original.Key.sharedMaterials = original.Value;
        }

        private static void DestroySafely(UnityEngine.Object target)
        {
            if (Application.isPlaying) Destroy(target);
            else DestroyImmediate(target);
        }

        #endregion
    }
}
