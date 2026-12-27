using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_ScreamerGoat", menuName = "Sheep Yeet/Config/Screamer Goat")]
    public sealed class SO_ScreamerGoat : ScriptableObject
    {
        [Header("Screamer")]
        [SerializeField, Min(1f), Tooltip("Radio del grito tanto para detectar jugadores como para asustar ovejas.")] private float screamRadius = 8f;
        [SerializeField, Min(0.5f), Tooltip("Segundos de espera entre un grito y el siguiente.")] private float screamCooldown = 18f;
        [SerializeField, Min(0.5f), Tooltip("Segundos que huyen despavoridas las ovejas cercanas al oír el grito.")] private float panicDuration = 2.5f;
        [SerializeField, Tooltip("Capa de las ovejas que se asustan con el grito (Sheet).")] private LayerMask affectedSheepLayer;
        [SerializeField, Tooltip("Audio del grito de la cabra.")] private AudioClip screamSfx;
        [SerializeField, Range(0.5f, 2f), Tooltip("Tono mínimo aleatorio del grito.")] private float minScreamPitch = 1.25f;
        [SerializeField, Range(0.5f, 2f), Tooltip("Tono máximo aleatorio del grito.")] private float maxScreamPitch = 1.5f;
        [SerializeField, Tooltip("Partículas/onda visual que sale al gritar.")] private GameObject screamVfxPrefab;
        [SerializeField, Min(0.5f), Tooltip("Segundos antes de destruir las partículas del grito.")] private float vfxLifetime = 3f;

        public float ScreamRadius => screamRadius;
        public float ScreamCooldown => screamCooldown;
        public float PanicDuration => panicDuration;
        public LayerMask AffectedSheepLayer => affectedSheepLayer;
        public AudioClip ScreamSfx => screamSfx;
        public float MinScreamPitch => minScreamPitch;
        public float MaxScreamPitch => Mathf.Max(minScreamPitch, maxScreamPitch);
        public GameObject ScreamVfxPrefab => screamVfxPrefab;
        public float VfxLifetime => vfxLifetime;
    }
}
