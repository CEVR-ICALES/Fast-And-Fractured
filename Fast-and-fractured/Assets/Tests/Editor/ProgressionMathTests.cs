using FastAndFractured.Progression;
using NUnit.Framework;
using UnityEngine;

namespace FastAndFractured.Tests
{
    /// <summary>The XP curve and the XP a match is worth.</summary>
    public class ProgressionMathTests
    {
        [TestCase(0, 1)]
        [TestCase(199, 1)]
        [TestCase(200, 2)]
        [TestCase(449, 2)]
        [TestCase(450, 3)]
        [TestCase(-10, 1)]
        public void LevelForTotalXp(int xp, int level) => Assert.AreEqual(level, ProgressionMath.LevelForTotalXp(xp));

        [Test]
        public void TotalXpForLevel_RoundTrips()
        {
            for (int level = 1; level <= ProgressionMath.MAX_LEVEL; level++)
                Assert.AreEqual(level, ProgressionMath.LevelForTotalXp(ProgressionMath.TotalXpForLevel(level)));
        }

        [Test]
        public void Level_CapsAtMax() => Assert.AreEqual(ProgressionMath.MAX_LEVEL, ProgressionMath.LevelForTotalXp(int.MaxValue / 2));

        [Test]
        public void MatchXp_WinnerBeatsLast()
        {
            int first = ProgressionMath.MatchXp(1, 8, 0, 0);
            int last = ProgressionMath.MatchXp(8, 8, 0, 0);
            Assert.AreEqual(50 + 120 + 150, first);
            Assert.AreEqual(50, last);
        }

        [Test]
        public void MatchXp_KillsAndCappedDamage()
        {
            Assert.AreEqual(50 + 2 * 40 + 30, ProgressionMath.MatchXp(4, 4, 2, 350));
            Assert.AreEqual(50 + 100, ProgressionMath.MatchXp(4, 4, 0, 100000));
        }

        [Test]
        public void MatchXp_Alone() => Assert.AreEqual(50 + 150, ProgressionMath.MatchXp(1, 1, 0, 0));

        [Test]
        public void SinglePlayerMatchXp_IsAFractionOfAMultiplayerWin()
        {
            Assert.AreEqual(Mathf.RoundToInt((50 + 120 + 150 + 2 * 40 + 30) * 0.3f), ProgressionMath.SinglePlayerMatchXp(true, 2, 350));
            Assert.AreEqual(Mathf.RoundToInt(50 * 0.3f), ProgressionMath.SinglePlayerMatchXp(false, 0, 0));
            Assert.Less(ProgressionMath.SinglePlayerMatchXp(true, 2, 350), ProgressionMath.MatchXp(1, 8, 2, 350));
        }
    }
}
