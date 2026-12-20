using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_SheepConfig", menuName = "Sheep Yeet/Config/Sheep")]
    public class SO_SheepConfig : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] protected SheepType type = SheepType.Normal;
        [SerializeField, Min(0.1f)] private float mass = 1.5f;
        [SerializeField, Min(0)] private int basePoints = 100;

        [Header("Movement & Flee")]
        [SerializeField, Min(0f)] private float walkSpeed = 1.5f;
        [SerializeField, Min(0f)] private float fleeSpeed = 3.8f;
        [SerializeField, Min(0.5f)] private float fleeRadius = 3.5f;
        [SerializeField, Min(0f)] private float turnSpeed = 8f;
        [SerializeField, Min(0.5f)] private float wanderInterval = 3f;
        [SerializeField, Min(0f)] private float stunDuration = 1.5f;
        [SerializeField, Min(0f)] private float maxHoldDuration = 4.5f;
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private LayerMask groundLayer;

        public virtual SheepType Type => type;
        public float Mass => mass;
        public int BasePoints => basePoints;
        public float WalkSpeed => walkSpeed;
        public float FleeSpeed => fleeSpeed;
        public float FleeRadius => fleeRadius;
        public float TurnSpeed => turnSpeed;
        public float WanderInterval => wanderInterval;
        public float StunDuration => stunDuration;
        public float MaxHoldDuration => maxHoldDuration;
        public LayerMask PlayerLayer => playerLayer;
        public LayerMask GroundLayer => groundLayer;

        [Header("Audio")]
        [SerializeField] private AudioClip[] bleatClips;
        [SerializeField, Min(1f)] private float minBleatInterval = 30f;
        [SerializeField, Min(1f)] private float maxBleatInterval = 120f;
        [SerializeField, Range(0f, 0.3f)] private float pitchVariation = 0.1f;

        public AudioClip[] BleatClips => bleatClips;
        public float MinBleatInterval => minBleatInterval;
        public float MaxBleatInterval => Mathf.Max(minBleatInterval, maxBleatInterval);
        public float PitchVariation => pitchVariation;

        private void OnValidate()
        {
            if (GetType() == typeof(SO_SheepConfig) && type != SheepType.Normal && type != SheepType.Heavy)
            {
                Debug.LogWarning($"Use the specific config asset for {type} sheep instead of base SO_SheepConfig.", this);
                type = SheepType.Normal;
            }
        }
    }
}
