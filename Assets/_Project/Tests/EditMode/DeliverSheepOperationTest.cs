using NUnit.Framework;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;

namespace SheepYeet.Tests.EditMode
{
    public sealed class DeliverSheepOperationTest
    {
        [Test]
        public void Execute_WhenSheepNotDelivered_AddsPointsAndIncrementsCount()
        {
            var operation = new DeliverSheepOperation();
            var sheep = new Sheep(1, SheepType.Normal, 100);

            bool delivered = operation.Execute(sheep);

            Assert.IsTrue(delivered);
            Assert.AreEqual(100, operation.CurrentScore.TotalScore);
            Assert.AreEqual(1, operation.CurrentScore.DeliveredCount);
        }

        [Test]
        public void Execute_WhenSheepAlreadyDelivered_ReturnsFalseAndIgnoresPoints()
        {
            var operation = new DeliverSheepOperation();
            var sheep = new Sheep(1, SheepType.Explosive, 200, isDelivered: true);

            bool delivered = operation.Execute(sheep);

            Assert.IsFalse(delivered);
            Assert.AreEqual(0, operation.CurrentScore.TotalScore);
            Assert.AreEqual(0, operation.CurrentScore.DeliveredCount);
        }

        [Test]
        public void Execute_InvokesOnScoreChangedWithUpdatedState()
        {
            var operation = new DeliverSheepOperation();
            ScoreState? notified = null;
            operation.OnScoreChanged += state => notified = state;

            operation.Execute(new Sheep(2, SheepType.Bouncy, 150));

            Assert.IsTrue(notified.HasValue);
            Assert.AreEqual(150, notified.Value.TotalScore);
            Assert.AreEqual(1, notified.Value.DeliveredCount);
        }

        [Test]
        public void ScoreState_AddSheep_ClampsNegativePointsToZero()
        {
            var state = new ScoreState(100, 1);

            ScoreState updated = state.AddSheep(-50);

            Assert.AreEqual(100, updated.TotalScore);
            Assert.AreEqual(2, updated.DeliveredCount);
        }

        [Test]
        public void Undo_WhenSheepDelivered_RemovesPointsAndDecrementsCount()
        {
            var operation = new DeliverSheepOperation();
            var sheep = new Sheep(1, SheepType.Normal, 100);
            operation.Execute(sheep);

            bool undone = operation.Undo(sheep.MarkDelivered());

            Assert.IsTrue(undone);
            Assert.AreEqual(0, operation.CurrentScore.TotalScore);
            Assert.AreEqual(0, operation.CurrentScore.DeliveredCount);
        }

        [Test]
        public void Execute_WhenLocked_ReturnsFalseAndIgnoresPoints()
        {
            var operation = new DeliverSheepOperation();
            operation.Lock();

            bool delivered = operation.Execute(new Sheep(1, SheepType.Normal, 100));

            Assert.IsFalse(delivered);
            Assert.AreEqual(0, operation.CurrentScore.TotalScore);
        }
    }
}
