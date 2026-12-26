using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_BouncySheep", menuName = "Sheep Yeet/Config/Bouncy Sheep")]
    public sealed class SO_BouncySheep : ScriptableObject
    {
        [Header("Bouncy")]
        [SerializeField, Tooltip("PhysicsMaterial con rebote alto que se aplica temporalmente al lanzarla.")] private PhysicsMaterial bouncyMaterial;
        [SerializeField, Min(1), Tooltip("Mínimo de rebotes antes de volver a su física normal.")] private int minBounces = 2;
        [SerializeField, Min(1), Tooltip("Máximo de rebotes tras lanzarla.")] private int maxBounces = 5;
        [SerializeField, Min(0f), Tooltip("Impulso extra en dirección aleatoria en cada rebote.")] private float randomBounceForce = 5f;
        [SerializeField, Tooltip("Partículas al rebotar contra el suelo o paredes.")] private GameObject bounceVfxPrefab;
        [SerializeField, Tooltip("Sonido de rebote.")] private AudioClip bounceSfx;
        [SerializeField, Min(0f), Tooltip("Velocidad mínima del choque para contar rebote y soltar partículas.")] private float minVfxImpactSpeed = 3.5f;
        [SerializeField, Min(0.5f), Tooltip("Segundos antes de destruir las partículas de rebote.")] private float vfxLifetime = 5f;

        public PhysicsMaterial BouncyMaterial => bouncyMaterial;
        public int MinBounces => minBounces;
        public int MaxBounces => Mathf.Max(minBounces, maxBounces);
        public float RandomBounceForce => randomBounceForce;
        public GameObject BounceVfxPrefab => bounceVfxPrefab;
        public AudioClip BounceSfx => bounceSfx;
        public float MinVfxImpactSpeed => minVfxImpactSpeed;
        public float VfxLifetime => vfxLifetime;
    }
}
