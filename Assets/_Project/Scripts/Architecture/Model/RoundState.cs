using System;

namespace SheepYeet.Architecture.Model
{
    public readonly struct RoundState : IEquatable<RoundState>
    {
        public float RemainingSeconds { get; }
        public bool IsPaused { get; }
        public bool IsFinished { get; }

        public RoundState(float remainingSeconds, bool isPaused = false, bool isFinished = false)
        {
            RemainingSeconds = Math.Max(0f, remainingSeconds);
            IsPaused = isPaused;
            IsFinished = isFinished;
        }

        public bool Equals(RoundState other)
            => RemainingSeconds.Equals(other.RemainingSeconds)
               && IsPaused == other.IsPaused
               && IsFinished == other.IsFinished;

        public override bool Equals(object obj) => obj is RoundState other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(RemainingSeconds, IsPaused, IsFinished);
    }
}
