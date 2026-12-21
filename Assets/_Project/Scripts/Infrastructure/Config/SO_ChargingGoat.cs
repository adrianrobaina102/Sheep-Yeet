using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_ChargingGoat", menuName = "Sheep Yeet/Config/Charging Goat")]
    public sealed class SO_ChargingGoat : SO_SheepConfig
    {
        [Header("Charging")]
        [SerializeField] private LayerMask targetLayer;
        [SerializeField, Min(1f)] private float detectRadius = 7f;
        [SerializeField, Min(1f)] private float chargeSpeed = 7f;
        [SerializeField, Min(0f)] private float hitForce = 14f;
        [SerializeField, Min(0f)] private float upwardHitForce = 3f;
        [SerializeField, Min(0.5f)] private float chargeCooldown = 3f;
        [SerializeField, Min(0.5f)] private float chargeDuration = 2f;

        public LayerMask TargetLayer => targetLayer;
        public float DetectRadius => detectRadius;
        public float ChargeSpeed => chargeSpeed;
        public float HitForce => hitForce;
        public float UpwardHitForce => upwardHitForce;
        public float ChargeCooldown => chargeCooldown;
        public float ChargeDuration => chargeDuration;

        private void OnValidate()
        {
            if (type != SheepType.ChargePlayerGoat && type != SheepType.ChargeSheepGoat)
            {
                Debug.LogWarning($"Use ChargePlayerGoat or ChargeSheepGoat on {name} instead of {type}.", this);
                type = SheepType.ChargePlayerGoat;
            }
        }
    }
}
