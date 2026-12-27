using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    public sealed class ChargingTargetDetector
    {
        private readonly Collider[] hitBuffer;

        public ChargingTargetDetector(int bufferSize = 16)
        {
            hitBuffer = new Collider[bufferSize];
        }

        public bool TryFindClosest(
            Vector3 origin,
            float radius,
            LayerMask targetLayer,
            GameObject self,
            out Transform closest)
        {
            closest = null;
            int hitCount = Physics.OverlapSphereNonAlloc(
                origin, radius, hitBuffer, targetLayer, QueryTriggerInteraction.Ignore);

            float bestDistanceSq = float.MaxValue;
            for (int i = 0; i < hitCount; i++)
            {
                Collider candidate = hitBuffer[i];
                if (!IsValidTarget(candidate, self))
                    continue;

                float distSq = (candidate.transform.position - origin).sqrMagnitude;
                if (distSq < bestDistanceSq)
                {
                    bestDistanceSq = distSq;
                    closest = candidate.transform;
                }
            }

            return closest != null;
        }

        private static bool IsValidTarget(Collider candidate, GameObject self)
        {
            if (candidate == null || candidate.gameObject == self)
                return false;

            SheepObject sheep = candidate.GetComponentInParent<SheepObject>();
            return sheep == null || (!sheep.IsHeld && !sheep.Model.IsDelivered && sheep.Model.Type != SheepType.Heavy);
        }
    }
}
