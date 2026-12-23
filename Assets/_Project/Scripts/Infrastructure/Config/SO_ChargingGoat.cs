using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_ChargingGoat", menuName = "Sheep Yeet/Config/Charging Goat")]
    public sealed class SO_ChargingGoat : ScriptableObject
    {
        [Header("Charging")]
        [SerializeField] private LayerMask targetLayer;
        [SerializeField, Min(1f)] private float detectRadius = 7f;
        [SerializeField, Min(1f)] private float chargeSpeed = 7f;
        [SerializeField, Min(0f)] private float hitForce = 18f;
        [SerializeField, Min(0f)] private float upwardHitForce = 3.5f;
        [SerializeField, Min(0.5f)] private float chargeCooldown = 3f;
        [SerializeField, Min(0.5f)] private float chargeDuration = 2f;
        [SerializeField] private AudioClip hitSfx;

        [Header("Burst & Boost")]
        [SerializeField, Min(1)] private int maxBurstCharges = 1;
        [SerializeField, Min(0.1f)] private float burstPause = 0.4f;
        [SerializeField, Min(0f)] private float playerKnockbackDuration = 0.35f;
        [SerializeField, Min(1f)] private float missSpeedMultiplier = 1.4f;
        [SerializeField, Min(0f)] private float missBoostDuration = 2f;

        public LayerMask TargetLayer => targetLayer;
        public float DetectRadius => detectRadius;
        public float ChargeSpeed => chargeSpeed;
        public float HitForce => hitForce;
        public float UpwardHitForce => upwardHitForce;
        public float ChargeCooldown => chargeCooldown;
        public float ChargeDuration => chargeDuration;
        public AudioClip HitSfx => hitSfx;
        public int MaxBurstCharges => maxBurstCharges;
        public float BurstPause => burstPause;
        public float PlayerKnockbackDuration => playerKnockbackDuration;
        public float MissSpeedMultiplier => missSpeedMultiplier;
        public float MissBoostDuration => missBoostDuration;
    }
}
