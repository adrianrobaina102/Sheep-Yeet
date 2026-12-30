using System;

namespace SheepYeet.Architecture.Model
{
    public readonly struct RandomEventState : IEquatable<RandomEventState>
    {
        public bool HasActiveEvent { get; }
        public int ActiveIndex { get; }
        public float ActiveRemainingSeconds { get; }
        public float SecondsUntilNextEvent { get; }
        public bool IsLocked { get; }

        public RandomEventState(
            bool hasActiveEvent,
            int activeIndex,
            float activeRemainingSeconds,
            float secondsUntilNextEvent,
            bool isLocked)
        {
            HasActiveEvent = hasActiveEvent;
            ActiveIndex = hasActiveEvent ? activeIndex : -1;
            ActiveRemainingSeconds = hasActiveEvent ? Math.Max(0f, activeRemainingSeconds) : 0f;
            SecondsUntilNextEvent = Math.Max(0f, secondsUntilNextEvent);
            IsLocked = isLocked;
        }

        public bool Equals(RandomEventState other)
            => HasActiveEvent == other.HasActiveEvent
               && ActiveIndex == other.ActiveIndex
               && ActiveRemainingSeconds.Equals(other.ActiveRemainingSeconds)
               && SecondsUntilNextEvent.Equals(other.SecondsUntilNextEvent)
               && IsLocked == other.IsLocked;

        public override bool Equals(object obj) => obj is RandomEventState other && Equals(other);
        public override int GetHashCode()
            => HashCode.Combine(HasActiveEvent, ActiveIndex, ActiveRemainingSeconds, SecondsUntilNextEvent, IsLocked);
    }
}
