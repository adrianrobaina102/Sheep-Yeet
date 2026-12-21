using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_ScreamerGoat", menuName = "Sheep Yeet/Config/Screamer Goat")]
    public sealed class SO_ScreamerGoat : SO_SheepConfig
    {
        public override SheepType Type => SheepType.ScreamerGoat;

        [Header("Screamer")]
        [SerializeField, Min(1f)] private float screamRadius = 8f;
        [SerializeField, Min(0.5f)] private float screamCooldown = 18f;
        [SerializeField, Min(0.5f)] private float panicDuration = 2.5f;
        [SerializeField] private LayerMask affectedSheepLayer;
        [SerializeField] private AudioClip screamSfx;
        [SerializeField, Range(0.5f, 2f)] private float minScreamPitch = 1.25f;
        [SerializeField, Range(0.5f, 2f)] private float maxScreamPitch = 1.5f;
        [SerializeField] private GameObject screamVfxPrefab;
        [SerializeField, Min(0.5f)] private float vfxLifetime = 3f;

        public float ScreamRadius => screamRadius;
        public float ScreamCooldown => screamCooldown;
        public float PanicDuration => panicDuration;
        public LayerMask AffectedSheepLayer => affectedSheepLayer;
        public AudioClip ScreamSfx => screamSfx;
        public float MinScreamPitch => minScreamPitch;
        public float MaxScreamPitch => Mathf.Max(minScreamPitch, maxScreamPitch);
        public GameObject ScreamVfxPrefab => screamVfxPrefab;
        public float VfxLifetime => vfxLifetime;

        private void OnValidate()
        {
            type = SheepType.ScreamerGoat;
            affectedSheepLayer &= ~PlayerLayer;
        }
    }
}
