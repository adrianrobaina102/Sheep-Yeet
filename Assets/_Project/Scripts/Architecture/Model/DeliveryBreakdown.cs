using System;

namespace SheepYeet.Architecture.Model
{
    public readonly struct DeliveryBreakdown : IEquatable<DeliveryBreakdown>
    {
        public int NormalCount { get; }
        public int SpecialCount { get; }
        public int GoldenCount { get; }
        public int GoatPenaltyCount { get; }

        public DeliveryBreakdown(int normalCount, int specialCount, int goldenCount, int goatPenaltyCount)
        {
            NormalCount = Math.Max(0, normalCount);
            SpecialCount = Math.Max(0, specialCount);
            GoldenCount = Math.Max(0, goldenCount);
            GoatPenaltyCount = Math.Max(0, goatPenaltyCount);
        }

        public DeliveryBreakdown Add(SheepType type, bool isPenalty) => ApplyDelta(type, isPenalty, 1);

        public DeliveryBreakdown Remove(SheepType type, bool isPenalty) => ApplyDelta(type, isPenalty, -1);

        private DeliveryBreakdown ApplyDelta(SheepType type, bool isPenalty, int delta)
        {
            if (isPenalty || IsGoat(type))
                return new DeliveryBreakdown(NormalCount, SpecialCount, GoldenCount, GoatPenaltyCount + delta);

            if (type == SheepType.Golden)
                return new DeliveryBreakdown(NormalCount, SpecialCount, GoldenCount + delta, GoatPenaltyCount);

            if (type == SheepType.Normal)
                return new DeliveryBreakdown(NormalCount + delta, SpecialCount, GoldenCount, GoatPenaltyCount);

            return new DeliveryBreakdown(NormalCount, SpecialCount + delta, GoldenCount, GoatPenaltyCount);
        }

        private static bool IsGoat(SheepType type)
            => type == SheepType.ScreamerGoat
               || type == SheepType.ChargeSheepGoat
               || type == SheepType.ChargePlayerGoat;

        public bool Equals(DeliveryBreakdown other)
            => NormalCount == other.NormalCount
               && SpecialCount == other.SpecialCount
               && GoldenCount == other.GoldenCount
               && GoatPenaltyCount == other.GoatPenaltyCount;

        public override bool Equals(object obj) => obj is DeliveryBreakdown other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(NormalCount, SpecialCount, GoldenCount, GoatPenaltyCount);
    }
}
