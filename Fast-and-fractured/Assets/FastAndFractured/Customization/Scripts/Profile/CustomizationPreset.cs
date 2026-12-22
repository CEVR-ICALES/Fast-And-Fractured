using System;
using System.Collections.Generic;
using UnityEngine;

namespace FastAndFractured.Customization
{
    [Serializable]
    public sealed class CustomizationPreset
    {
        [Serializable]
        public struct Entry
        {
            public string slot;
            public string item;
        }

        public IReadOnlyList<Entry> Entries => entries;

        [SerializeField] private List<Entry> entries = new List<Entry>();

        public string ItemIn(string slotId)
        {
            foreach (Entry entry in entries)
                if (entry.slot == slotId) return entry.item;
            return null;
        }

        public void Set(string slotId, string itemId)
        {
            Clear(slotId);
            if (!string.IsNullOrEmpty(slotId) && !string.IsNullOrEmpty(itemId)) entries.Add(new Entry { slot = slotId, item = itemId });
        }

        public void Clear(string slotId) => entries.RemoveAll(entry => entry.slot == slotId);

        public CustomizationPreset Clone()
        {
            var clone = new CustomizationPreset();
            clone.entries.AddRange(entries);
            return clone;
        }

        public bool SameAs(CustomizationPreset other)
        {
            if (other == null || other.entries.Count != entries.Count) return false;
            foreach (Entry entry in entries)
                if (other.ItemIn(entry.slot) != entry.item) return false;
            return true;
        }
    }
}
