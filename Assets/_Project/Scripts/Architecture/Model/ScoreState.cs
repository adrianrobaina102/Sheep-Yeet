using System;

namespace SheepYeet.Architecture.Model
{
    public readonly struct ScoreState : IEquatable<ScoreState>
    {
        public int TotalScore { get; }
        public int DeliveredCount { get; }

        public ScoreState(int totalScore, int deliveredCount)
        {
            TotalScore = totalScore;
            DeliveredCount = Math.Max(0, deliveredCount);
        }

        public ScoreState AddSheep(int points)
        {
            return new ScoreState(TotalScore + Math.Max(0, points), DeliveredCount + 1);
        }

        public ScoreState RemoveSheep(int points)
        {
            return new ScoreState(TotalScore - Math.Max(0, points), DeliveredCount - 1);
        }

        public ScoreState SubtractPenalty(int penaltyPoints)
        {
            return new ScoreState(TotalScore - Math.Max(0, penaltyPoints), DeliveredCount);
        }

        public ScoreState RestorePenalty(int penaltyPoints)
        {
            return new ScoreState(TotalScore + Math.Max(0, penaltyPoints), DeliveredCount);
        }

        public ScoreState AddBonusPoints(int bonusPoints)
        {
            return new ScoreState(TotalScore + Math.Max(0, bonusPoints), DeliveredCount);
        }

        public bool Equals(ScoreState other)
            => TotalScore == other.TotalScore && DeliveredCount == other.DeliveredCount;

        public override bool Equals(object obj) => obj is ScoreState other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(TotalScore, DeliveredCount);
    }
}
