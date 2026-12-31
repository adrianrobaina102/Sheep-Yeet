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
        public const int LeadThresholdPoints = 250;
        public const int CrushedThresholdPoints = 450;

        public static BotPacing Evaluate(int botScore, int humanScore)
        {
            int difference = botScore - humanScore;

            if (difference >= LeadThresholdPoints)
                return new BotPacing(0.72f, 2.00f, false);

            if (difference <= -CrushedThresholdPoints)
                return new BotPacing(1.24f, 0.20f, true);

            if (difference <= -LeadThresholdPoints)
                return new BotPacing(1.08f, 0.45f, false);

            return new BotPacing(0.85f, 1.15f, false);
        }
    }
}
