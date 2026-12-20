using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_ExplosiveSheep", menuName = "Sheep Yeet/Config/Explosive Sheep")]
    public sealed class SO_ExplosiveSheep : SO_SheepConfig
    {
        public override SheepType Type => SheepType.Explosive;
        [SerializeField, Min(0f)] private float explosionForce = 20f;
        [SerializeField, Min(0.5f)] private float explosionRadius = 5f;
        [SerializeField, Min(0f)] private float upwardModifier = 1.2f;
        [SerializeField, Min(0f)] private float minImpactSpeed = 5f;
        [SerializeField] private LayerMask affectedLayers;
        [SerializeField] private GameObject explosionVfxPrefab;
        [SerializeField] private AudioClip explosionSfx;
        [SerializeField, Min(0.5f)] private float vfxLifetime = 5f;

        public float ExplosionForce => explosionForce;
        public float ExplosionRadius => explosionRadius;
        public float UpwardModifier => upwardModifier;
        public float MinImpactSpeed => minImpactSpeed;
        public LayerMask AffectedLayers => affectedLayers;
        public GameObject ExplosionVfxPrefab => explosionVfxPrefab;
        public AudioClip ExplosionSfx => explosionSfx;
        public float VfxLifetime => vfxLifetime;

        private void OnValidate()
        {
            type = SheepType.Explosive;
        }
    }
}
