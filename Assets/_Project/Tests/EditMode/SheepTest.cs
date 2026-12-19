using NUnit.Framework;
using SheepYeet.Architecture.Model;

namespace SheepYeet.Tests.EditMode
{
    public sealed class SheepTest
    {
        [Test]
        public void Constructor_ClampsNegativeBasePointsToZero()
        {
            Sheep sheep = new Sheep(1, SheepType.Normal, -50);

            Assert.AreEqual(0, sheep.BasePoints);
            Assert.IsFalse(sheep.IsDelivered);
        }

        [Test]
        public void MarkDelivered_ReturnsDeliveredCopyWithoutMutatingOriginal()
        {
            Sheep original = new Sheep(7, SheepType.Explosive, 200);

            Sheep delivered = original.MarkDelivered();

            Assert.IsFalse(original.IsDelivered);
            Assert.IsTrue(delivered.IsDelivered);
            Assert.AreEqual(original.Id, delivered.Id);
            Assert.AreEqual(original.Type, delivered.Type);
            Assert.AreEqual(original.BasePoints, delivered.BasePoints);
        }
    }
}
