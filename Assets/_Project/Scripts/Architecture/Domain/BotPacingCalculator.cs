namespace SheepYeet.Architecture.Domain
{
    /// <summary>
    /// Speed multiplier, reaction pause, and comeback rage flag produced by bot rubber-banding.
    /// </summary>
    public readonly struct BotPacing
    {
        public float SpeedMultiplier { get; }
        public float ReactionPauseSeconds { get; }
        public bool TriggerComebackRage { get; }

        public BotPacing(float speedMultiplier, float reactionPauseSeconds, bool triggerComebackRage = false)
        {
            SpeedMultiplier = speedMultiplier;
            ReactionPauseSeconds = reactionPauseSeconds;
            TriggerComebackRage = triggerComebackRage;
        }
    }

    /// <summary>
    /// Adjusts bot pacing dynamically based on score difference versus the human team.
    /// </summary>
    public static class BotPacingCalculator
    {
        public const int LeadThresholdPoints = 150;
        public const int CrushedLeadThresholdPoints = 350;
        public const int CrushedThresholdPoints = 350;

        public static BotPacing Evaluate(int botScore, int humanScore)
        {
            int difference = botScore - humanScore;

            if (difference >= CrushedLeadThresholdPoints)
                return new BotPacing(0.62f, 1.90f, false);

            if (difference >= LeadThresholdPoints)
                return new BotPacing(0.76f, 1.10f, false);

            if (difference <= -CrushedThresholdPoints)
                return new BotPacing(1.30f, 0.06f, true);

            if (difference <= -LeadThresholdPoints)
                return new BotPacing(1.12f, 0.15f, false);

            return new BotPacing(0.94f, 0.35f, false);
        }
    }
}
