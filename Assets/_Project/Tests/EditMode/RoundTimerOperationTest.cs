using NUnit.Framework;
using SheepYeet.Architecture.Operations.Round;

namespace SheepYeet.Tests.EditMode
{
    public sealed class RoundTimerOperationTest
    {
        [Test]
        public void Tick_WhenActive_DecrementsRemainingSeconds()
        {
            var timer = new RoundTimerOperation(60f);

            timer.Tick(10f);

            Assert.AreEqual(50f, timer.State.RemainingSeconds);
            Assert.IsFalse(timer.State.IsFinished);
        }

        [Test]
        public void Tick_WhenPaused_DoesNotChangeTime()
        {
            var timer = new RoundTimerOperation(60f);
            timer.TogglePause();

            timer.Tick(10f);

            Assert.AreEqual(60f, timer.State.RemainingSeconds);
            Assert.IsTrue(timer.State.IsPaused);
        }

        [Test]
        public void Tick_WhenReachingZero_FinishesAndRaisesOnRoundEnded()
        {
            var timer = new RoundTimerOperation(5f);
            bool ended = false;
            timer.OnRoundEnded += () => ended = true;

            timer.Tick(6f);

            Assert.AreEqual(0f, timer.State.RemainingSeconds);
            Assert.IsTrue(timer.State.IsFinished);
            Assert.IsTrue(ended);
        }

        [Test]
        public void AddTime_AdjustsRemainingSecondsAndClampsAtZero()
        {
            var timer = new RoundTimerOperation(10f);

            timer.AddTime(15f);
            Assert.AreEqual(25f, timer.State.RemainingSeconds);

            timer.AddTime(-30f);
            Assert.AreEqual(0f, timer.State.RemainingSeconds);
            Assert.IsTrue(timer.State.IsFinished);
        }

        [Test]
        public void ForceEnd_SetsZeroAndRaisesOnRoundEnded()
        {
            var timer = new RoundTimerOperation(90f);
            bool ended = false;
            timer.OnRoundEnded += () => ended = true;

            timer.ForceEnd();

            Assert.AreEqual(0f, timer.State.RemainingSeconds);
            Assert.IsTrue(timer.State.IsFinished);
            Assert.IsTrue(ended);
        }
    }
}
