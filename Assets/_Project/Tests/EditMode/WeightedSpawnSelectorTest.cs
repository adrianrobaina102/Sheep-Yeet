using NUnit.Framework;
using SheepYeet.Architecture.Operations.Spawn;

namespace SheepYeet.Tests.EditMode
{
    public sealed class WeightedSpawnSelectorTest
    {
        [Test]
        public void SelectIndex_ReturnsMinusOne_WhenNullOrEmpty()
        {
            Assert.AreEqual(-1, WeightedSpawnSelector.SelectIndex(null, 0.5f));
            Assert.AreEqual(-1, WeightedSpawnSelector.SelectIndex(new float[0], 0.5f));
        }

        [Test]
        public void SelectIndex_ReturnsMinusOne_WhenAllWeightsAreNonPositive()
        {
            Assert.AreEqual(-1, WeightedSpawnSelector.SelectIndex(new[] { 0f, -2f, 0f }, 0.3f));
        }

        [Test]
        public void SelectIndex_SkipsZeroWeightsAndPicksProportionally()
        {
            float[] weights = { 0f, 10f, 30f };

            Assert.AreEqual(1, WeightedSpawnSelector.SelectIndex(weights, 0.0f));
            Assert.AreEqual(1, WeightedSpawnSelector.SelectIndex(weights, 0.24f));
            Assert.AreEqual(2, WeightedSpawnSelector.SelectIndex(weights, 0.26f));
            Assert.AreEqual(2, WeightedSpawnSelector.SelectIndex(weights, 0.99f));
        }

        [Test]
        public void SelectIndex_ClampsOutOfRangeRollsSafely()
        {
            float[] weights = { 5f, 5f };

            Assert.AreEqual(0, WeightedSpawnSelector.SelectIndex(weights, -0.5f));
            Assert.AreEqual(1, WeightedSpawnSelector.SelectIndex(weights, 1.5f));
        }
    }
}
