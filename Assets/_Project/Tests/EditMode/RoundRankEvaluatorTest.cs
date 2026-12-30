using NUnit.Framework;
using SheepYeet.Architecture.Domain;
using SheepYeet.Architecture.Model;

namespace SheepYeet.Tests.EditMode
{
    public sealed class RoundRankEvaluatorTest
    {
        [Test]
        public void Evaluate_AssignsExpectedRanksAcrossScoreThresholds()
        {
            Assert.AreEqual("F", RoundRankEvaluator.Evaluate(-50).Rank);
            Assert.AreEqual("C", RoundRankEvaluator.Evaluate(0).Rank);
            Assert.AreEqual("C", RoundRankEvaluator.Evaluate(399).Rank);
            Assert.AreEqual("B", RoundRankEvaluator.Evaluate(400).Rank);
            Assert.AreEqual("A", RoundRankEvaluator.Evaluate(900).Rank);
            Assert.AreEqual("S", RoundRankEvaluator.Evaluate(1400).Rank);
        }

        [Test]
        public void Evaluate_IncludesNonEmptyTitleAndIronicComment()
        {
            RoundRankResult result = RoundRankEvaluator.Evaluate(1500);

            Assert.IsFalse(string.IsNullOrWhiteSpace(result.Title));
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.IronicComment));
        }
    }
}
