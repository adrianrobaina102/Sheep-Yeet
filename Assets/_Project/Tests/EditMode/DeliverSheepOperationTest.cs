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

        [Test]
        public void Execute_WithPenalty_SubtractsPointsWithoutChangingDeliveredCount()
        {
            var operation = new DeliverSheepOperation();
            operation.Execute(new Sheep(1, SheepType.Normal, 100));
            var goat = new Sheep(2, SheepType.ChargePlayerGoat, 30);

            bool applied = operation.Execute(goat, isPenalty: true);

            Assert.IsTrue(applied);
            Assert.AreEqual(70, operation.CurrentScore.TotalScore);
            Assert.AreEqual(1, operation.CurrentScore.DeliveredCount);
        }

        [Test]
        public void Undo_WithPenalty_RestoresFullPenaltyPoints()
        {
            var operation = new DeliverSheepOperation();
            operation.Execute(new Sheep(1, SheepType.Normal, 15));
            var goat = new Sheep(2, SheepType.ChargePlayerGoat, 50);
            operation.Execute(goat, isPenalty: true);

            Assert.AreEqual(-35, operation.CurrentScore.TotalScore);

            bool undone = operation.Undo(goat.MarkDelivered(), isPenalty: true);

            Assert.IsTrue(undone);
            Assert.AreEqual(15, operation.CurrentScore.TotalScore);
            Assert.AreEqual(1, operation.CurrentScore.DeliveredCount);
        }

        [Test]
        public void Execute_WhenGoldenSheepDelivered_AwardsFourTimesNormalPoints()
        {
            var normalCorral = new DeliverSheepOperation();
            var goldenCorral = new DeliverSheepOperation();

            normalCorral.Execute(new Sheep(1, SheepType.Normal, 100));
            goldenCorral.Execute(new Sheep(2, SheepType.Golden, 400));

            Assert.AreEqual(normalCorral.CurrentScore.TotalScore * 4, goldenCorral.CurrentScore.TotalScore);
            Assert.AreEqual(400, goldenCorral.CurrentScore.TotalScore);
        }

        [Test]
        public void SetScoreMultiplier_AppliesToDeliveriesAndPreservesExactUndoAfterReset()
        {
            var operation = new DeliverSheepOperation();
            var sheep = new Sheep(10, SheepType.Normal, 100);

            operation.SetScoreMultiplier(2);
            operation.Execute(sheep);
            Assert.AreEqual(200, operation.CurrentScore.TotalScore);

            operation.SetScoreMultiplier(1);
            operation.Undo(sheep.MarkDelivered());
            Assert.AreEqual(0, operation.CurrentScore.TotalScore);
            Assert.AreEqual(0, operation.CurrentScore.DeliveredCount);
        }

        [Test]
        public void Breakdown_TracksSheepCategoriesAndRevertsOnUndo()
        {
            var operation = new DeliverSheepOperation();
            var normal = new Sheep(1, SheepType.Normal, 100);
            var bouncy = new Sheep(2, SheepType.Bouncy, 150);
            var golden = new Sheep(3, SheepType.Golden, 400);
            var goat = new Sheep(4, SheepType.ChargePlayerGoat, 250);

            operation.Execute(normal);
            operation.Execute(bouncy);
            operation.Execute(golden);
            operation.Execute(goat, isPenalty: true);

            Assert.AreEqual(1, operation.Breakdown.NormalCount);
            Assert.AreEqual(1, operation.Breakdown.SpecialCount);
            Assert.AreEqual(1, operation.Breakdown.GoldenCount);
            Assert.AreEqual(1, operation.Breakdown.GoatPenaltyCount);

            operation.Undo(golden.MarkDelivered());
            operation.Undo(goat.MarkDelivered(), isPenalty: true);

            Assert.AreEqual(0, operation.Breakdown.GoldenCount);
            Assert.AreEqual(0, operation.Breakdown.GoatPenaltyCount);
        }

        [Test]
        public void Undo_WhenSheepBelongsToAnotherCorral_ReturnsFalseAndPreservesScore()
        {
            var corralP1 = new DeliverSheepOperation();
            var corralP2 = new DeliverSheepOperation();
            var goat = new Sheep(42, SheepType.ChargePlayerGoat, 250);
            corralP1.Execute(goat, isPenalty: true);

            bool undoneOnOtherCorral = corralP2.Undo(goat.MarkDelivered(), isPenalty: true);

            Assert.IsFalse(undoneOnOtherCorral);
            Assert.AreEqual(0, corralP2.CurrentScore.TotalScore);
            Assert.AreEqual(-250, corralP1.CurrentScore.TotalScore);
        }

        [Test]
        public void Execute_InvokesOnPointsAwardedForSheepAndGoatPenalty()
        {
            var op = new DeliverSheepOperation();
            int lastPoints = 0;
            bool lastPenalty = false;
            op.OnPointsAwarded += (pts, penalty) => { lastPoints = pts; lastPenalty = penalty; };

            op.Execute(new Sheep(1, SheepType.Golden, 400));
            Assert.AreEqual(400, lastPoints);
            Assert.IsFalse(lastPenalty);

            op.Execute(new Sheep(2, SheepType.ChargePlayerGoat, 50), isPenalty: true);
            Assert.AreEqual(-50, lastPoints);
            Assert.IsTrue(lastPenalty);
        }

        [Test]
        public void GrantBonusPoints_AddsPointsWithoutChangingDeliveredCount()
        {
            var op = new DeliverSheepOperation();
            int awardedPoints = 0;
            bool awardedPenalty = true;
            op.OnPointsAwarded += (pts, penalty) => { awardedPoints = pts; awardedPenalty = penalty; };

            bool granted = op.GrantBonusPoints(1000000);

            Assert.IsTrue(granted);
            Assert.AreEqual(1000000, op.CurrentScore.TotalScore);
            Assert.AreEqual(0, op.CurrentScore.DeliveredCount);
            Assert.AreEqual(1000000, awardedPoints);
            Assert.IsFalse(awardedPenalty);

            op.Lock();
            Assert.IsFalse(op.GrantBonusPoints(500));
            Assert.AreEqual(1000000, op.CurrentScore.TotalScore);
        }
    }
}
