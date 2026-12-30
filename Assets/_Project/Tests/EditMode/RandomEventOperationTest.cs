using NUnit.Framework;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Events;
using SheepYeet.Architecture.Ports.Events;

namespace SheepYeet.Tests.EditMode
{
    public sealed class RandomEventOperationTest
    {
        private sealed class FakeEventEffect : IGameEventEffect
        {
            public RandomEventDefinition Definition { get; }
            public int StartCount { get; private set; }
            public int EndCount { get; private set; }

            public FakeEventEffect(string id, float durationSeconds, bool isPositive = true)
            {
                Definition = new RandomEventDefinition(id, id, durationSeconds, isPositive);
            }

            public void OnStart() => StartCount++;
            public void OnEnd() => EndCount++;
        }

        [Test]
        public void Tick_WhenAutoEnabledAndCooldownExpires_StartsRandomEvent()
        {
            var effects = new[]
            {
                new FakeEventEffect("First", 10f),
                new FakeEventEffect("Second", 10f, isPositive: false)
            };
            var op = new RandomEventOperation(effects, 5f, 5f, autoScheduleEnabled: true, () => 0.1f);

            op.Tick(4f);
            Assert.IsFalse(op.State.HasActiveEvent);
            Assert.AreEqual(0, effects[0].StartCount);

            op.Tick(1f);
            Assert.IsTrue(op.State.HasActiveEvent);
            Assert.AreEqual(0, op.State.ActiveIndex);
            Assert.AreEqual(1, effects[0].StartCount);
        }

        [Test]
        public void Tick_WhenAutoDisabled_DoesNotStartAutomatically()
        {
            var effects = new[] { new FakeEventEffect("First", 10f) };
            var op = new RandomEventOperation(effects, 2f, 2f, autoScheduleEnabled: false);

            op.Tick(20f);

            Assert.IsFalse(op.State.HasActiveEvent);
            Assert.AreEqual(0, effects[0].StartCount);
        }

        [Test]
        public void Tick_WhenActiveEventExpires_CallsOnEndAndReschedules()
        {
            var effects = new[] { new FakeEventEffect("First", 8f) };
            var op = new RandomEventOperation(effects, 15f, 15f, autoScheduleEnabled: true, () => 0f);

            op.TriggerByIndex(0);
            Assert.AreEqual(1, effects[0].StartCount);

            op.Tick(8f);
            Assert.IsFalse(op.State.HasActiveEvent);
            Assert.AreEqual(1, effects[0].EndCount);
            Assert.AreEqual(15f, op.State.SecondsUntilNextEvent);
        }

        [Test]
        public void TriggerByIndex_WhenAnotherEventIsActive_StopsPreviousBeforeStartingNew()
        {
            var first = new FakeEventEffect("First", 10f);
            var second = new FakeEventEffect("Second", 12f, isPositive: false);
            var op = new RandomEventOperation(new[] { first, second }, 10f, 10f, autoScheduleEnabled: false);

            op.TriggerByIndex(0);
            op.TriggerByIndex(1);

            Assert.AreEqual(1, first.EndCount);
            Assert.AreEqual(1, second.StartCount);
            Assert.AreEqual(1, op.State.ActiveIndex);
            Assert.AreEqual(12f, op.State.ActiveRemainingSeconds);
        }

        [Test]
        public void TriggerRandomNow_AvoidsRepeatingSameEventConsecutively()
        {
            var first = new FakeEventEffect("First", 5f);
            var second = new FakeEventEffect("Second", 5f);
            var op = new RandomEventOperation(new[] { first, second }, 5f, 5f, autoScheduleEnabled: false, () => 0.0f);

            op.TriggerRandomNow();
            Assert.AreEqual(0, op.State.ActiveIndex);

            op.StopActiveEvent();
            op.TriggerRandomNow();
            Assert.AreEqual(1, op.State.ActiveIndex);
        }

        [Test]
        public void Lock_StopsActiveEventAndBlocksFutureTriggers()
        {
            var first = new FakeEventEffect("First", 10f);
            var op = new RandomEventOperation(new[] { first }, 5f, 5f, autoScheduleEnabled: true);

            op.TriggerByIndex(0);
            op.Lock();

            Assert.IsTrue(op.State.IsLocked);
            Assert.IsFalse(op.State.HasActiveEvent);
            Assert.AreEqual(1, first.EndCount);
            Assert.IsFalse(op.TriggerByIndex(0));
            Assert.IsFalse(op.TriggerRandomNow());
        }

        [Test]
        public void TriggerByIndex_WithZeroDuration_StartsAndImmediatelyEnds()
        {
            var instant = new FakeEventEffect("Instant", 0f);
            var op = new RandomEventOperation(new[] { instant }, 5f, 5f, autoScheduleEnabled: false);

            bool triggered = op.TriggerByIndex(0);

            Assert.IsTrue(triggered);
            Assert.AreEqual(1, instant.StartCount);
            Assert.AreEqual(1, instant.EndCount);
            Assert.IsFalse(op.State.HasActiveEvent);
        }

        [Test]
        public void Definition_StoresOptionalIronicSubtitle()
        {
            var def = new RandomEventDefinition("Pinball", "Ovejas Pinball", 10f, false, "Suerte atrapando una.");

            Assert.AreEqual("Ovejas Pinball", def.DisplayName);
            Assert.AreEqual("Suerte atrapando una.", def.Subtitle);
            Assert.IsFalse(def.IsPositive);
        }
    }
}
