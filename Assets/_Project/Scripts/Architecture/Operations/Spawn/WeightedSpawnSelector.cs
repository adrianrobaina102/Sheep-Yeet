using System.Collections.Generic;

namespace SheepYeet.Architecture.Operations.Spawn
{
    /// <summary>
    /// Pure weighted random index selector for spawn tables.
    /// </summary>
    public static class WeightedSpawnSelector
    {
        /// <summary>
        /// Selects an index from <paramref name="weights"/> using a normalized roll in [0, 1).
        /// Returns -1 when no positive weights exist.
        /// </summary>
        public static int SelectIndex(IReadOnlyList<float> weights, float roll01)
        {
            if (weights == null || weights.Count == 0)
                return -1;

            float totalWeight = 0f;
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] > 0f)
                    totalWeight += weights[i];
            }

            if (totalWeight <= 0f)
                return -1;

            float clampedRoll = roll01 < 0f ? 0f : (roll01 >= 1f ? 0.999999f : roll01);
            float threshold = clampedRoll * totalWeight;
            float accumulated = 0f;
            int lastValidIndex = -1;

            for (int i = 0; i < weights.Count; i++)
            {
                float weight = weights[i];
                if (weight <= 0f)
                    continue;

                lastValidIndex = i;
                accumulated += weight;
                if (threshold < accumulated)
                    return i;
            }

            return lastValidIndex;
        }
    }
}
