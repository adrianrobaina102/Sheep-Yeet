using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_ExplosiveSheep", menuName = "Sheep Yeet/Config/Explosive Sheep")]
    public sealed class SO_ExplosiveSheep : ScriptableObject
    {
        [Header("Explosion")]
        [SerializeField, Min(0f), Tooltip("Fuerza radial de la onda expansiva al explotar.")] private float explosionForce = 30f;
        [SerializeField, Range(0f, 1f), Tooltip("Fracción de la fuerza de explosión aplicada como saltito vertical a la propia oveja.")] private float selfHopMultiplier = 0.16f;
        [SerializeField, Min(0.5f), Tooltip("Radio de alcance de la explosión en metros.")] private float explosionRadius = 9f;
        [SerializeField, Min(0f), Tooltip("Elevación vertical extra que da la explosión para lanzar cuerpos por los aires.")] private float upwardModifier = 2.5f;
        [SerializeField, Min(0f), Tooltip("Velocidad mínima de impacto al caer tras lanzarla para que detone.")] private float minImpactSpeed = 2.5f;
        [SerializeField, Tooltip("Capas a las que empuja y aturde la explosión (Sheet, Player, Goat).")] private LayerMask affectedLayers;
        [SerializeField, Tooltip("Prefab de partículas de explosión.")] private GameObject explosionVfxPrefab;
        [SerializeField, Tooltip("Sonido de la explosión.")] private AudioClip explosionSfx;
        [SerializeField, Min(0.5f), Tooltip("Segundos antes de destruir las partículas de la explosión.")] private float vfxLifetime = 5f;

        public float ExplosionForce => explosionForce;
        public float SelfHopMultiplier => selfHopMultiplier;
        public float ExplosionRadius => explosionRadius;
        public float UpwardModifier => upwardModifier;
        public float MinImpactSpeed => minImpactSpeed;
        public LayerMask AffectedLayers => affectedLayers;
        public GameObject ExplosionVfxPrefab => explosionVfxPrefab;
        public AudioClip ExplosionSfx => explosionSfx;
        public float VfxLifetime => vfxLifetime;
    }
}
