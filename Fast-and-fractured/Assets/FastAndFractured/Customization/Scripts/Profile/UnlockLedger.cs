using System;
using System.Collections.Generic;

namespace FastAndFractured.Customization
{
    public sealed class UnlockLedger
    {
        public event Action<UnlockableItem> Unlocked;

        public IReadOnlyList<string> UnlockedIds => _profile.Unlocked;

        private readonly CustomizationProfile _profile;
        private readonly Action _save;

        public UnlockLedger(CustomizationProfile profile, Action save)
        {
            _profile = profile;
            _save = save;
        }

        public bool IsUnlocked(UnlockableItem item) => item != null && (item.UnlockedByDefault || _profile.Unlocked.Contains(item.Id));

        public bool Grant(UnlockableItem item) => GrantAll(new[] { item }).Count > 0;

        public List<UnlockableItem> GrantAll(IEnumerable<UnlockableItem> items)
        {
            var granted = new List<UnlockableItem>();
            foreach (UnlockableItem item in items)
            {
                if (item == null || IsUnlocked(item)) continue;
                _profile.Unlocked.Add(item.Id);
                granted.Add(item);
            }
            if (granted.Count == 0) return granted;
            _save?.Invoke();
            foreach (UnlockableItem item in granted) Unlocked?.Invoke(item);
            return granted;
        }
    }
}
