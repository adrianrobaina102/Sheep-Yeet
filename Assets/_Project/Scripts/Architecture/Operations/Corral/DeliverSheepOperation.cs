using System;
using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Operations.Corral
{
    public sealed class DeliverSheepOperation
    {
        public ScoreState CurrentScore { get; private set; }
        public bool IsLocked { get; private set; }

        public event Action<ScoreState> OnScoreChanged;

        public void Lock() => IsLocked = true;

        public bool Execute(Sheep sheep, bool isPenalty = false)
        {
            if (IsLocked || sheep.IsDelivered)
                return false;

            CurrentScore = isPenalty
                ? CurrentScore.SubtractPenalty(sheep.BasePoints)
                : CurrentScore.AddSheep(sheep.BasePoints);

            OnScoreChanged?.Invoke(CurrentScore);
            return true;
        }

        public bool Undo(Sheep sheep, bool isPenalty = false)
        {
            if (IsLocked || !sheep.IsDelivered)
                return false;

            CurrentScore = isPenalty
                ? CurrentScore.RestorePenalty(sheep.BasePoints)
                : CurrentScore.RemoveSheep(sheep.BasePoints);

            OnScoreChanged?.Invoke(CurrentScore);
            return true;
        }
    }
}
