using System.Collections.Generic;
using SheepYeet.Infrastructure.Adapters.Sheep;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Events.Effects
{
    public sealed class PinballSheepEvent : GameEventBehaviour
    {
        [SerializeField] private PhysicsMaterial bouncyMaterial;
        [SerializeField, Min(0f)] private float initialHopForce = 7.5f;
        [SerializeField, Min(1f)] private float hopPulseInterval = 4f;

        private readonly Dictionary<Collider, PhysicsMaterial> originalMaterials = new Dictionary<Collider, PhysicsMaterial>();
        private bool isActive;
        private float pulseTimer;

        public override void OnStart()
        {
            if (bouncyMaterial == null)
                return;

            isActive = true;
            pulseTimer = hopPulseInterval;
            ApplyToFreeSheep(applyHop: true);
        }

        private void FixedUpdate()
        {
            if (!isActive)
                return;

            pulseTimer -= Time.fixedDeltaTime;
            bool shouldPulse = pulseTimer <= 0f;
            if (shouldPulse)
                pulseTimer = hopPulseInterval;

            ApplyToFreeSheep(applyHop: shouldPulse);
        }

        public override void OnEnd()
        {
            if (!isActive)
                return;

            isActive = false;
            foreach (KeyValuePair<Collider, PhysicsMaterial> pair in originalMaterials)
            {
                if (pair.Key != null)
                    pair.Key.sharedMaterial = pair.Value;
            }

            originalMaterials.Clear();
        }

        private void OnDisable() => OnEnd();

        private void ApplyToFreeSheep(bool applyHop)
        {
            IReadOnlyList<SheepMovement> animals = SheepMovement.Active;
            for (int i = 0; i < animals.Count; i++)
            {
                SheepMovement animal = animals[i];
                if (animal == null || animal.IsGoat || animal.IsDelivered)
                    continue;

                if (animal.TryGetComponent(out BouncySheep bouncy) && bouncy.IsBouncyActive)
                    continue;

                if (!animal.TryGetComponent(out Collider col))
                    continue;

                if (!originalMaterials.ContainsKey(col))
                {
                    originalMaterials[col] = col.sharedMaterial;
                    col.sharedMaterial = bouncyMaterial;
                }

                if (applyHop && initialHopForce > 0f && animal.Body != null)
                {
                    Vector2 dir = Random.insideUnitCircle.normalized;
                    animal.Body.AddForce(new Vector3(dir.x, 0.8f, dir.y) * initialHopForce, ForceMode.Impulse);
                }
            }
        }
    }
}
