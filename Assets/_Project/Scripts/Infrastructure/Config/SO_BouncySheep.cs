using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_BouncySheep", menuName = "Sheep Yeet/Config/Bouncy Sheep")]
    public sealed class SO_BouncySheep : SO_SheepConfig
    {
        public override SheepType Type => SheepType.Bouncy;
        [Header("Bouncy")]
        [SerializeField] private PhysicsMaterial bouncyMaterial;
        [SerializeField, Min(1)] private int minBounces = 2;
        [SerializeField, Min(1)] private int maxBounces = 5;
        [SerializeField, Min(0f)] private float randomBounceForce = 5f;
        [SerializeField] private GameObject bounceVfxPrefab;
        [SerializeField] private AudioClip bounceSfx;
        [SerializeField, Min(0f)] private float minVfxImpactSpeed = 3.5f;
        [SerializeField, Min(0.5f)] private float vfxLifetime = 5f;

        public PhysicsMaterial BouncyMaterial => bouncyMaterial;
        public int MinBounces => minBounces;
        public int MaxBounces => Mathf.Max(minBounces, maxBounces);
        public float RandomBounceForce => randomBounceForce;
        public GameObject BounceVfxPrefab => bounceVfxPrefab;
        public AudioClip BounceSfx => bounceSfx;
        public float MinVfxImpactSpeed => minVfxImpactSpeed;
        public float VfxLifetime => vfxLifetime;

        private void OnValidate()
        {
            type = SheepType.Bouncy;
        }
    }
}
