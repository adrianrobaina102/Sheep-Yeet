using System;

namespace SheepYeet.Architecture.Model
{
    public readonly struct Sheep : IEquatable<Sheep>
    {
        public int Id { get; }
        public SheepType Type { get; }
        public int BasePoints { get; }
        public bool IsDelivered { get; }

        public Sheep(int id, SheepType type, int basePoints, bool isDelivered = false)
        {
            Id = id;
            Type = type;
            BasePoints = Math.Max(0, basePoints);
            IsDelivered = isDelivered;
        }

        public Sheep MarkDelivered()
        {
            return IsDelivered ? this : new Sheep(Id, Type, BasePoints, true);
        }

        public Sheep UnmarkDelivered()
        {
            return IsDelivered ? new Sheep(Id, Type, BasePoints, false) : this;
        }

        public bool Equals(Sheep other)
            => Id == other.Id && Type == other.Type && BasePoints == other.BasePoints && IsDelivered == other.IsDelivered;

        public override bool Equals(object obj) => obj is Sheep other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Id, Type, BasePoints, IsDelivered);
    }
}
