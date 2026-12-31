using NUnit.Framework;
using SheepYeet.Architecture.Domain;

namespace SheepYeet.Tests.EditMode
{
    public sealed class BotPacingCalculatorTest
    {
        [Test]
        public void Evaluate_SlowsDownAndPausesLonger_WhenBotLeadsByThresholdOrMore()
        {
            BotPacing atThreshold = BotPacingCalculator.Evaluate(250, 0);
            BotPacing farAhead = BotPacingCalculator.Evaluate(700, 300);

            Assert.AreEqual(0.72f, atThreshold.SpeedMultiplier, 0.001f);
            Assert.AreEqual(2.00f, atThreshold.ReactionPauseSeconds, 0.001f);
            Assert.IsFalse(atThreshold.TriggerComebackRage);
            Assert.AreEqual(0.72f, farAhead.SpeedMultiplier, 0.001f);
            Assert.AreEqual(2.00f, farAhead.ReactionPauseSeconds, 0.001f);
            Assert.IsFalse(farAhead.TriggerComebackRage);
        }

        [Test]
        public void Evaluate_UsesBalancedPacing_WhenScoreDifferenceIsWithinRange()
        {
            BotPacing tied = BotPacingCalculator.Evaluate(400, 400);
            BotPacing slightlyAhead = BotPacingCalculator.Evaluate(649, 400);
            BotPacing slightlyBehind = BotPacingCalculator.Evaluate(151, 400);

            Assert.AreEqual(0.85f, tied.SpeedMultiplier, 0.001f);
            Assert.AreEqual(1.15f, tied.ReactionPauseSeconds, 0.001f);
            Assert.IsFalse(tied.TriggerComebackRage);
            Assert.AreEqual(0.85f, slightlyAhead.SpeedMultiplier, 0.001f);
            Assert.AreEqual(1.15f, slightlyAhead.ReactionPauseSeconds, 0.001f);
            Assert.AreEqual(0.85f, slightlyBehind.SpeedMultiplier, 0.001f);
            Assert.AreEqual(1.15f, slightlyBehind.ReactionPauseSeconds, 0.001f);
        }

        [Test]
        public void Evaluate_SpeedsUpWithoutComebackRage_WhenBotTrailsModerately()
        {
            BotPacing atLeadThreshold = BotPacingCalculator.Evaluate(100, 350);
            BotPacing justBeforeCrushed = BotPacingCalculator.Evaluate(1, 450);

            Assert.AreEqual(1.08f, atLeadThreshold.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.45f, atLeadThreshold.ReactionPauseSeconds, 0.001f);
            Assert.IsFalse(atLeadThreshold.TriggerComebackRage);
            Assert.AreEqual(1.08f, justBeforeCrushed.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.45f, justBeforeCrushed.ReactionPauseSeconds, 0.001f);
            Assert.IsFalse(justBeforeCrushed.TriggerComebackRage);
        }

        [Test]
        public void Evaluate_ActivatesComebackRageAndMaxSpeed_WhenBotIsBeingCrushed()
        {
            BotPacing atCrushed = BotPacingCalculator.Evaluate(0, 450);
            BotPacing farBehind = BotPacingCalculator.Evaluate(100, 800);

            Assert.AreEqual(1.24f, atCrushed.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.20f, atCrushed.ReactionPauseSeconds, 0.001f);
            Assert.IsTrue(atCrushed.TriggerComebackRage);
            Assert.AreEqual(1.24f, farBehind.SpeedMultiplier, 0.001f);
            Assert.AreEqual(0.20f, farBehind.ReactionPauseSeconds, 0.001f);
            Assert.IsTrue(farBehind.TriggerComebackRage);
        }
    }
}
