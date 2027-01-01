using SheepYeet.Infrastructure.Common;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public sealed class BouncySheep : MonoBehaviour, ISheepAbility
    {
        [SerializeField] private SO_BouncySheep config;

        private Collider sheepCollider;
        private Rigidbody rb;
        private PhysicsMaterial originalMaterial;
        private bool isBouncyActive;
        private int remainingBounces;

        public bool IsBouncyActive => isBouncyActive;

        private void Awake()
        {
            sheepCollider = GetComponent<Collider>();
            rb = GetComponent<Rigidbody>();
            originalMaterial = sheepCollider.sharedMaterial;
        }

        public void OnGrabbed() => OnDelivered();

        public void OnReleased()
        {
            if (config == null)
                return;

            isBouncyActive = true;
            remainingBounces = Random.Range(config.MinBounces, config.MaxBounces + 1);
            if (config.BouncyMaterial != null)
                sheepCollider.sharedMaterial = config.BouncyMaterial;
        }

        public void OnDelivered()
        {
            if (!isBouncyActive)
                return;

            isBouncyActive = false;
            sheepCollider.sharedMaterial = originalMaterial;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!isBouncyActive || config == null)
                return;

            if (collision.relativeVelocity.magnitude < config.MinVfxImpactSpeed)
                return;

            SpawnBounceVfx(collision);
            ApplyRandomBounce();
            remainingBounces--;

            if (remainingBounces <= 0)
            {
                sheepCollider.sharedMaterial = originalMaterial;
                isBouncyActive = false;
            }
        }

        private void SpawnBounceVfx(Collision collision)
        {
            Vector3 contactPoint = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
            VfxSpawner.Spawn(config.BounceVfxPrefab, contactPoint, config.VfxLifetime, config.BounceSfx);
        }

        private void ApplyRandomBounce()
        {
            if (config.RandomBounceForce <= 0f)
                return;

            Vector2 randomDir = Random.insideUnitCircle.normalized;
            Vector3 impulse = new Vector3(randomDir.x, 0.5f, randomDir.y) * config.RandomBounceForce;
            rb.AddForce(impulse, ForceMode.Impulse);
        }
    }
}
