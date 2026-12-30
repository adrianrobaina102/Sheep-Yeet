using System;

namespace SheepYeet.Architecture.Model
{
    public readonly struct RandomEventDefinition : IEquatable<RandomEventDefinition>
    {
        public string Id { get; }
        public string DisplayName { get; }
        public string Subtitle { get; }
        public float DurationSeconds { get; }
        public bool IsPositive { get; }

        public RandomEventDefinition(
            string id,
            string displayName,
            float durationSeconds,
            bool isPositive,
            string subtitle = "")
        {
            Id = id ?? string.Empty;
            DisplayName = string.IsNullOrEmpty(displayName) ? Id : displayName;
            Subtitle = subtitle ?? string.Empty;
            DurationSeconds = Math.Max(0f, durationSeconds);
            IsPositive = isPositive;
        }

        public bool Equals(RandomEventDefinition other)
            => Id == other.Id
               && DisplayName == other.DisplayName
               && Subtitle == other.Subtitle
               && DurationSeconds.Equals(other.DurationSeconds)
               && IsPositive == other.IsPositive;

        public override bool Equals(object obj) => obj is RandomEventDefinition other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Id, DisplayName, Subtitle, DurationSeconds, IsPositive);
    }
}
