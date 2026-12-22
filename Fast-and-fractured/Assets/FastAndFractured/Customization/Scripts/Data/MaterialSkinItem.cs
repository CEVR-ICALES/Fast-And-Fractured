using System;
using System.Collections.Generic;
using UnityEngine;

namespace FastAndFractured.Customization
{
    [CreateAssetMenu(menuName = "Fast And Fractured/Customization/Material Skin", fileName = "Skin")]
    public sealed class MaterialSkinItem : CustomizationItem
    {
        [Serializable]
        public struct MaterialSwap
        {
            public Material original;
            public Material replacement;
        }

        public override IEnumerable<CustomizationSlot> Slots
        {
            get { if (slot != null) yield return slot; }
        }

        public string SpriteCode => spriteCode;

        [SerializeField] private CustomizationSlot slot;
        [Tooltip("Code of the icon, portrait and half body sprites (Pepe_2 -> Pepe_2_HalfBody). Empty = the character's default ones.")]
        [SerializeField] private string spriteCode;
        [SerializeField] private List<MaterialSwap> swaps = new List<MaterialSwap>();

        public override void Apply(CustomizationRig rig, CustomizationSlot target)
        {
            if (swaps.Count == 0) return;
            foreach (Renderer renderer in rig.RenderersOf(target))
            {
                if (renderer == null) continue;
                Material[] materials = renderer.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < materials.Length; i++)
                {
                    Material replacement = ReplacementOf(materials[i]);
                    if (replacement == null) continue;
                    materials[i] = replacement;
                    changed = true;
                }
                if (changed) renderer.sharedMaterials = materials;
            }
        }

        private Material ReplacementOf(Material original)
        {
            if (original == null) return null;
            foreach (MaterialSwap swap in swaps)
                if (swap.original == original) return swap.replacement;
            return null;
        }
    }
}
