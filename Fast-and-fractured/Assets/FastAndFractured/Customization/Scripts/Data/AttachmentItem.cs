using System;
using System.Collections.Generic;
using UnityEngine;

namespace FastAndFractured.Customization
{
    [CreateAssetMenu(menuName = "Fast And Fractured/Customization/Attachment", fileName = "Accessory")]
    public sealed class AttachmentItem : CustomizationItem
    {
        [Serializable]
        public struct Placement
        {
            public CustomizationSlot slot;
            public GameObject prefab;
            public Vector3 position;
            public Vector3 rotation;
            public Vector3 scale;
        }

        public override IEnumerable<CustomizationSlot> Slots
        {
            get
            {
                foreach (Placement placement in placements)
                    if (placement.slot != null) yield return placement.slot;
            }
        }

        [SerializeField] private List<Placement> placements = new List<Placement>();

        public override void Apply(CustomizationRig rig, CustomizationSlot target)
        {
            foreach (Placement placement in placements)
            {
                if (placement.slot != target || placement.prefab == null) continue;
                Transform anchor = rig.AnchorOf(target);
                if (anchor == null) continue;
                GameObject instance = Instantiate(placement.prefab, anchor, false);
                instance.transform.localPosition = placement.position;
                instance.transform.localRotation = Quaternion.Euler(placement.rotation);
                instance.transform.localScale = placement.scale == Vector3.zero ? Vector3.one : placement.scale;
                rig.Attach(instance);
            }
        }
    }
}
