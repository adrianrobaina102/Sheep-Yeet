using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_ChargingGoat", menuName = "Sheep Yeet/Config/Charging Goat")]
    public sealed class SO_ChargingGoat : ScriptableObject
    {
        [Header("Charging")]
        [SerializeField, Tooltip("Capas a las que busca y embiste (Player o Sheet).")] private LayerMask targetLayer;
        [SerializeField, Min(1f), Tooltip("Radio en metros para detectar objetivos e iniciar embestida.")] private float detectRadius = 7f;
        [SerializeField, Min(1f), Tooltip("Velocidad de carrera durante la embestida.")] private float chargeSpeed = 7f;
        [SerializeField, Min(0f), Tooltip("Fuerza del cabezazo al impactar contra el objetivo.")] private float hitForce = 18f;
        [SerializeField, Min(0f), Tooltip("Impulso vertical extra al golpear para levantar al objetivo.")] private float upwardHitForce = 3.5f;
        [SerializeField, Min(0.5f), Tooltip("Segundos de descanso tras terminar una ráfaga de embestidas.")] private float chargeCooldown = 3f;
        [SerializeField, Min(0.5f), Tooltip("Duración máxima de cada carrera de embestida si no choca antes.")] private float chargeDuration = 2f;
        [SerializeField, Tooltip("Sonido del cabezazo al impactar.")] private AudioClip hitSfx;

        [Header("Burst & Boost")]
        [SerializeField, Min(1), Tooltip("Cuántas embestidas seguidas puede encadenar antes del cooldown largo.")] private int maxBurstCharges = 1;
        [SerializeField, Min(0.1f), Tooltip("Pausa corta (s) entre embestida y embestida dentro de la misma ráfaga.")] private float burstPause = 0.4f;
        [SerializeField, Min(0f), Tooltip("Segundos que pierde el control el jugador si recibe el cabezazo.")] private float playerKnockbackDuration = 0.35f;
        [SerializeField, Min(1f), Tooltip("Multiplicador de velocidad si falla una embestida y vuelve a intentar.")] private float missSpeedMultiplier = 1.4f;
        [SerializeField, Min(0f), Tooltip("Segundos que dura el boost de velocidad tras fallar.")] private float missBoostDuration = 2f;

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
