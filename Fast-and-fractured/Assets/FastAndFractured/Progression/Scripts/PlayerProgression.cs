using System;
using System.Collections.Generic;
using FastAndFractured.Customization;
using UnityEngine;

namespace FastAndFractured.Progression
{
    /// <summary>
    /// The local player's XP and level, saved in PlayerPrefs as JSON. XP comes from every match (singleplayer gives less); every level
    /// reached grants its RewardTable entries through the customization unlock ledger.
    /// </summary>
    public static class PlayerProgression
    {
        private const string PREFS_KEY = "MP_Progression";

        [Serializable]
        private sealed class Profile
        {
            public int totalXp;
            public string lastAwardedMatch;
        }

        /// <summary>What the last match gave (for the results screen).</summary>
        public struct Award
        {
            public int Xp;
            public int TotalBefore;
            public int TotalAfter;
            public int LevelBefore;
            public int LevelAfter;
            public List<UnlockableItem> NewRewards;
        }

        public static event Action OnChanged;

        private static Profile _profile;
        public static Award? LastAward { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _profile = null;
            LastAward = null;
            OnChanged = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void GrantReachedRewards() => GrantRewardsUpTo(Level);

        private static Profile Data
        {
            get
            {
                if (_profile != null) return _profile;
                string json = PlayerPrefs.GetString(PREFS_KEY, string.Empty);
                try { _profile = string.IsNullOrEmpty(json) ? new Profile() : JsonUtility.FromJson<Profile>(json); }
                catch { _profile = null; }
                if (_profile == null) _profile = new Profile();
                return _profile;
            }
        }

        private static void Save()
        {
            PlayerPrefs.SetString(PREFS_KEY, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
            OnChanged?.Invoke();
        }

        public static int TotalXp => Data.totalXp;
        public static int Level => ProgressionMath.LevelForTotalXp(Data.totalXp);
        public static int XpIntoLevel => Data.totalXp - ProgressionMath.TotalXpForLevel(Level);
        public static int XpForThisLevel => ProgressionMath.XpToNextLevel(Level);
        public static bool IsMaxLevel => Level >= ProgressionMath.MAX_LEVEL;

        /// <summary>Grants a finished match's XP once and unlocks the rewards of every level reached.</summary>
        public static Award? AwardMatch(string matchKey, int xp)
        {
            if (xp <= 0 || (!string.IsNullOrEmpty(matchKey) && matchKey == Data.lastAwardedMatch)) return null;
            int before = Level;
            int totalBefore = Data.totalXp;
            Data.totalXp += xp;
            Data.lastAwardedMatch = matchKey;
            int after = Level;

            Save();
            List<UnlockableItem> newRewards = GrantRewardsUpTo(after);
            LastAward = new Award { Xp = xp, TotalBefore = totalBefore, TotalAfter = Data.totalXp, LevelBefore = before, LevelAfter = after, NewRewards = newRewards };
            return LastAward;
        }

        /// <summary>Editor / tests: wipe the local profile.</summary>
        public static void ResetProfile()
        {
            _profile = new Profile();
            LastAward = null;
            Save();
        }

        private static List<UnlockableItem> GrantRewardsUpTo(int level) => PlayerCustomization.Ledger.GrantAll(RewardTable.Load().UpTo(level));
    }
}
