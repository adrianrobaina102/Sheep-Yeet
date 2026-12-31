using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Operations.Corral
{
    public sealed class DeliverSheepOperation
    {
        private readonly HashSet<int> deliveredIds = new HashSet<int>();
        private readonly Dictionary<int, int> deliveredPointsById = new Dictionary<int, int>();

        public ScoreState CurrentScore { get; private set; }
        public DeliveryBreakdown Breakdown { get; private set; }
        public int ScoreMultiplier { get; private set; } = 1;
        public bool IsLocked { get; private set; }

        public event Action<ScoreState> OnScoreChanged;
        public event Action<int, bool> OnPointsAwarded;

        public void Lock() => IsLocked = true;

        public void SetScoreMultiplier(int multiplier)
        {
            ScoreMultiplier = Math.Max(1, multiplier);
        }

        public bool Execute(Sheep sheep, bool isPenalty = false)
        {
            if (IsLocked || sheep.IsDelivered || !deliveredIds.Add(sheep.Id))
                return false;

            int effectivePoints = isPenalty ? sheep.BasePoints : sheep.BasePoints * ScoreMultiplier;
            deliveredPointsById[sheep.Id] = effectivePoints;
            Breakdown = Breakdown.Add(sheep.Type, isPenalty);

            CurrentScore = isPenalty
                ? CurrentScore.SubtractPenalty(effectivePoints)
                : CurrentScore.AddSheep(effectivePoints);

            OnScoreChanged?.Invoke(CurrentScore);
            OnPointsAwarded?.Invoke(isPenalty ? -effectivePoints : effectivePoints, isPenalty);
            return true;
        }

        public bool Undo(Sheep sheep, bool isPenalty = false)
        {
            if (IsLocked || !sheep.IsDelivered || !deliveredIds.Remove(sheep.Id))
                return false;

            int pointsToRevert = deliveredPointsById.TryGetValue(sheep.Id, out int stored)
                ? stored
                : sheep.BasePoints;
            deliveredPointsById.Remove(sheep.Id);
            Breakdown = Breakdown.Remove(sheep.Type, isPenalty);

            CurrentScore = isPenalty
                ? CurrentScore.RestorePenalty(pointsToRevert)
                : CurrentScore.RemoveSheep(pointsToRevert);

            OnScoreChanged?.Invoke(CurrentScore);
            return true;
        }

        public bool GrantBonusPoints(int bonusPoints)
        {
            if (IsLocked || bonusPoints <= 0)
                return false;

            CurrentScore = CurrentScore.AddBonusPoints(bonusPoints);
            OnScoreChanged?.Invoke(CurrentScore);
            OnPointsAwarded?.Invoke(bonusPoints, false);
            return true;
        }
    }
}
