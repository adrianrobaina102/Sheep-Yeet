using NUnit.Framework;
using SheepYeet.Architecture.Domain;

namespace SheepYeet.Tests.EditMode
{
    public sealed class BotPacingCalculatorTest
    {
        [Test]
        public void Evaluate_SlowsDownSignificantly_WhenBotCrushesBeginnerBy350OrMore()
        {
            BotPacing atThreshold = BotPacingCalculator.Evaluate(350, 0);
            BotPacing farAhead = BotPacingCalculator.Evaluate(750, 200);

            Assert.AreEqual(0.62f, atThreshold.SpeedMultiplier, 0.001f);
            Assert.AreEqual(1.90f, atThreshold.ReactionPauseSeconds, 0.001f);
            Assert.IsFalse(atThreshold.TriggerComebackRage);
            Assert.AreEqual(0.62f, farAhead.SpeedMultiplier, 0.001f);
            Assert.AreEqual(1.90f, farAhead.ReactionPauseSeconds, 0.001f);
        }

        [Test]
        public void Evaluate_SlowsDownModerately_WhenBotLeadsComfortably()
        {
            BotPacing atThreshold = BotPacingCalculator.Evaluate(150, 0);
            BotPacing beforeCrushed = BotPacingCalculator.Evaluate(349, 0);

            Assert.AreEqual(0.76f, atThreshold.SpeedMultiplier, 0.001f);
            Assert.AreEqual(1.10f, atThreshold.ReactionPauseSeconds, 0.001f);
            Assert.IsFalse(atThreshold.TriggerComebackRage);
            Assert.AreEqual(0.76f, beforeCrushed.SpeedMultiplier, 0.001f);
            Assert.AreEqual(1.10f, beforeCrushed.ReactionPauseSeconds, 0.001f);
        }

        [Test]
        public void Evaluate_UsesBalancedPacing_WhenScoreDifferenceIsWithinRange()
        {
            BotPacing tied = BotPacingCalculator.Evaluate(400, 400);
            BotPacing slightlyAhead = BotPacingCalculator.Evaluate(549, 400);
            BotPacing slightlyBehind = BotPacingCalculator.Evaluate(251, 400);

            Assert.AreEqual(0.94f, tied.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.35f, tied.ReactionPauseSeconds, 0.001f);
            Assert.IsFalse(tied.TriggerComebackRage);
            Assert.AreEqual(0.94f, slightlyAhead.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.35f, slightlyAhead.ReactionPauseSeconds, 0.001f);
            Assert.AreEqual(0.94f, slightlyBehind.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.35f, slightlyBehind.ReactionPauseSeconds, 0.001f);
        }

        [Test]
        public void Evaluate_SpeedsUpWithoutComebackRage_WhenBotTrailsModerately()
        {
            BotPacing atLeadThreshold = BotPacingCalculator.Evaluate(100, 250);
            BotPacing justBeforeCrushed = BotPacingCalculator.Evaluate(1, 350);

            Assert.AreEqual(1.12f, atLeadThreshold.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.15f, atLeadThreshold.ReactionPauseSeconds, 0.001f);
            Assert.IsFalse(atLeadThreshold.TriggerComebackRage);
            Assert.AreEqual(1.12f, justBeforeCrushed.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.15f, justBeforeCrushed.ReactionPauseSeconds, 0.001f);
            Assert.IsFalse(justBeforeCrushed.TriggerComebackRage);
        }

        [Test]
        public void Evaluate_ActivatesComebackRageAndMaxSpeed_WhenBotIsBeingCrushed()
        {
            BotPacing atCrushed = BotPacingCalculator.Evaluate(0, 350);
            BotPacing farBehind = BotPacingCalculator.Evaluate(100, 800);

            Assert.AreEqual(1.30f, atCrushed.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.06f, atCrushed.ReactionPauseSeconds, 0.001f);
            Assert.IsTrue(atCrushed.TriggerComebackRage);
            Assert.AreEqual(1.30f, farBehind.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.06f, farBehind.ReactionPauseSeconds, 0.001f);
            Assert.IsTrue(farBehind.TriggerComebackRage);
        }
    }
}
