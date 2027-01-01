using System;

namespace SheepYeet.Architecture.Domain
{
    /// <summary>
    /// Computes effective target priority for bot sheep selection, trading distance against point value.
    /// Lower score indicates a higher-priority target.
    /// </summary>
    public static class BotTargetScorer
    {
        public const int BaselinePoints = 100;
        public const float MetersSavedPerExtra100Points = 2.2f;
        public const float RelayDistanceMultiplier = 0.65f;

        public static float Score(float distanceMeters, int basePoints, bool isRelayNearby, float stealOffsetMeters)
        {
            float clampedDistance = Math.Max(0f, distanceMeters);
            float travelCost = isRelayNearby ? clampedDistance * RelayDistanceMultiplier : clampedDistance;
            float extraPoints = Math.Max(0, basePoints - BaselinePoints);
            float valueBonus = (extraPoints / 100f) * MetersSavedPerExtra100Points;
            return travelCost + stealOffsetMeters - valueBonus;
        }
    }
}
