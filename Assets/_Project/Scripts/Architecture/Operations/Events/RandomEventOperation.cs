using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Ports.Events;

namespace SheepYeet.Architecture.Operations.Events
{
    public sealed class RandomEventOperation
    {
        private readonly IReadOnlyList<IGameEventEffect> effects;
        private readonly float minIntervalSeconds;
        private readonly float maxIntervalSeconds;
        private readonly bool autoScheduleEnabled;
        private readonly Func<float> nextRandom01;

        private int lastEventIndex = -1;

        public RandomEventState State { get; private set; }

        public event Action<int> OnEventStarted;
        public event Action<int> OnEventEnded;
        public event Action<RandomEventState> OnStateChanged;

        public RandomEventOperation(
            IReadOnlyList<IGameEventEffect> effects,
            float minIntervalSeconds,
            float maxIntervalSeconds,
            bool autoScheduleEnabled = true,
            Func<float> nextRandom01 = null)
        {
            this.effects = effects ?? Array.Empty<IGameEventEffect>();
            this.minIntervalSeconds = Math.Max(0f, minIntervalSeconds);
            this.maxIntervalSeconds = Math.Max(this.minIntervalSeconds, maxIntervalSeconds);
            this.autoScheduleEnabled = autoScheduleEnabled;

            if (nextRandom01 != null)
            {
                this.nextRandom01 = nextRandom01;
            }
            else
            {
                var rng = new Random();
                this.nextRandom01 = () => (float)rng.NextDouble();
            }

            State = new RandomEventState(
                hasActiveEvent: false,
                activeIndex: -1,
                activeRemainingSeconds: 0f,
                secondsUntilNextEvent: autoScheduleEnabled ? SampleNextInterval() : 0f,
                isLocked: false);
        }

        public void Tick(float deltaTime)
        {
            if (State.IsLocked || deltaTime <= 0f || effects.Count == 0)
                return;

            if (State.HasActiveEvent)
            {
                TickActiveEvent(deltaTime);
                return;
            }

            if (autoScheduleEnabled)
                TickCooldown(deltaTime);
        }

        public bool TriggerRandomNow()
        {
            if (State.IsLocked || effects.Count == 0)
                return false;

            int index = PickNextIndex();
            return TriggerByIndex(index);
        }

        public bool TriggerByIndex(int index)
        {
            if (State.IsLocked || index < 0 || index >= effects.Count)
                return false;

            IGameEventEffect effect = effects[index];
            if (effect == null)
                return false;

            if (State.HasActiveEvent)
                EndActiveEvent(reschedule: false);

            lastEventIndex = index;
            float duration = effect.Definition.DurationSeconds;
            State = new RandomEventState(
                hasActiveEvent: true,
                activeIndex: index,
                activeRemainingSeconds: duration,
                secondsUntilNextEvent: 0f,
                isLocked: false);

            effect.OnStart();
            OnEventStarted?.Invoke(index);
            OnStateChanged?.Invoke(State);

            if (duration <= 0f)
                EndActiveEvent(reschedule: autoScheduleEnabled);

            return true;
        }

        public void StopActiveEvent()
        {
            if (!State.HasActiveEvent)
                return;

            EndActiveEvent(reschedule: !State.IsLocked && autoScheduleEnabled);
        }

        public void Lock()
        {
            if (State.IsLocked)
                return;

            if (State.HasActiveEvent)
                EndActiveEvent(reschedule: false);

            State = new RandomEventState(false, -1, 0f, 0f, isLocked: true);
            OnStateChanged?.Invoke(State);
        }

        private void TickActiveEvent(float deltaTime)
        {
            float remaining = Math.Max(0f, State.ActiveRemainingSeconds - deltaTime);
            State = new RandomEventState(true, State.ActiveIndex, remaining, 0f, false);
            OnStateChanged?.Invoke(State);

            if (remaining <= 0f)
                EndActiveEvent(reschedule: autoScheduleEnabled);
        }

        private void TickCooldown(float deltaTime)
        {
            float untilNext = Math.Max(0f, State.SecondsUntilNextEvent - deltaTime);
            State = new RandomEventState(false, -1, 0f, untilNext, false);

            if (untilNext <= 0f)
                TriggerRandomNow();
        }

        private void EndActiveEvent(bool reschedule)
        {
            int endedIndex = State.ActiveIndex;
            float nextDelay = reschedule ? SampleNextInterval() : 0f;
            State = new RandomEventState(false, -1, 0f, nextDelay, State.IsLocked);

            if (endedIndex >= 0 && endedIndex < effects.Count)
                effects[endedIndex]?.OnEnd();

            OnEventEnded?.Invoke(endedIndex);
            OnStateChanged?.Invoke(State);
        }

        private int PickNextIndex()
        {
            if (effects.Count == 1)
                return 0;

            float roll = Clamp(nextRandom01(), 0f, 0.999999f);
            int candidate = (int)(roll * effects.Count);
            if (candidate == lastEventIndex)
                candidate = (candidate + 1) % effects.Count;

            return candidate;
        }

        private float SampleNextInterval()
        {
            float roll = Clamp(nextRandom01(), 0f, 1f);
            return minIntervalSeconds + (maxIntervalSeconds - minIntervalSeconds) * roll;
        }

        private static float Clamp(float value, float min, float max)
            => value < min ? min : (value > max ? max : value);
    }
}
