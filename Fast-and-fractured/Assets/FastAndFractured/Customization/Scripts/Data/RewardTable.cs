using System;
using System.Collections.Generic;
using UnityEngine;

namespace FastAndFractured.Customization
{
    [CreateAssetMenu(menuName = "Fast And Fractured/Customization/Reward Table", fileName = "RewardTable")]
    public sealed class RewardTable : ScriptableObject
    {
        public const string RESOURCES_PATH = "Customization/RewardTable";
        public const int NO_LEVEL = 0;

        [Serializable]
        public struct Reward
        {
            [Min(1)] public int level;
            public UnlockableItem item;
        }

        [SerializeField] private List<Reward> rewards = new List<Reward>();

        private static RewardTable _loaded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => _loaded = null;

        public static RewardTable Load()
        {
            if (_loaded == null) _loaded = Resources.Load<RewardTable>(RESOURCES_PATH);
            if (_loaded == null) _loaded = CreateInstance<RewardTable>();
            return _loaded;
        }

        public IEnumerable<UnlockableItem> UpTo(int level)
        {
            foreach (Reward reward in rewards)
                if (reward.item != null && reward.level <= level) yield return reward.item;
        }

        public int NextLevelAbove(int level)
        {
            int next = NO_LEVEL;
            foreach (Reward reward in rewards)
                if (reward.item != null && reward.level > level && (next == NO_LEVEL || reward.level < next)) next = reward.level;
            return next;
        }

        public IEnumerable<int> Levels()
        {
            var levels = new SortedSet<int>();
            foreach (Reward reward in rewards)
                if (reward.item != null) levels.Add(reward.level);
            return levels;
        }

        public IEnumerable<UnlockableItem> ItemsAt(int level)
        {
            foreach (Reward reward in At(level)) yield return reward.item;
        }

        public int LevelOf(UnlockableItem item)
        {
            foreach (Reward reward in rewards)
                if (reward.item == item) return reward.level;
            return NO_LEVEL;
        }

        private IEnumerable<Reward> At(int level)
        {
            foreach (Reward reward in rewards)
                if (reward.item != null && reward.level == level) yield return reward;
        }
    }
}
