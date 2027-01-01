using NUnit.Framework;
using SheepYeet.Architecture.Domain;

namespace SheepYeet.Tests.EditMode
{
    public sealed class BotTargetScorerTest
    {
        [Test]
        public void Score_PrefersHigherValueSheep_WhenSlightlyFarther()
        {
            float normalNear = BotTargetScorer.Score(2f, 100, false, 0f);
            float goldenSlightlyFarther = BotTargetScorer.Score(3f, 400, false, 0f);
            float jackpotSlightlyFarther = BotTargetScorer.Score(3f, 500, false, 0f);

            Assert.Less(goldenSlightlyFarther, normalNear);
            Assert.Less(jackpotSlightlyFarther, goldenSlightlyFarther);
        }

        [Test]
        public void Score_StillPrefersVeryCloseNormal_OverFarAwayGolden()
        {
            float normalNear = BotTargetScorer.Score(2f, 100, false, 0f);
            float goldenVeryFar = BotTargetScorer.Score(28f, 400, false, 0f);

            Assert.Less(normalNear, goldenVeryFar);
        }

        [Test]
        public void Score_AlwaysImprovesScore_WhenRelayNearbyIsActive()
        {
            float normalGold = BotTargetScorer.Score(4f, 400, false, 0f);
            float relayGold = BotTargetScorer.Score(4f, 400, true, 0f);

            Assert.Less(relayGold, normalGold);
        }

        [Test]
        public void Score_AppliesStealOffsetOnTopOfValueBonus()
        {
            float stealPenalty = 7f;
            float freeNormal = BotTargetScorer.Score(6f, 100, false, 0f);
            float stealNormalSameDist = BotTargetScorer.Score(6f, 100, false, stealPenalty);
            float stealGoldenSameDist = BotTargetScorer.Score(6f, 400, false, stealPenalty);

            Assert.AreEqual(freeNormal + stealPenalty, stealNormalSameDist, 0.001f);
            Assert.Less(stealGoldenSameDist, freeNormal + 1f);
        }
    }
}
