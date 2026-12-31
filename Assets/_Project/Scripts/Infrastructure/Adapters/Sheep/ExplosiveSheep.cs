using System.Collections.Generic;
using SheepYeet.Infrastructure.Adapters.Bot;
using SheepYeet.Infrastructure.Adapters.Player;
using SheepYeet.Infrastructure.Common;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ExplosiveSheep : MonoBehaviour, ISheepAbility
    {
        private const int MaxAffectedBodies = 16;
        private const float PlayerKnockbackDuration = 0.35f;

        [SerializeField] private SO_ExplosiveSheep config;

        private readonly Collider[] hitBuffer = new Collider[MaxAffectedBodies];
        private readonly HashSet<Rigidbody> affectedBodies = new HashSet<Rigidbody>();
        private Rigidbody rb;
        private SheepMovement selfMovement;
        private bool isArmed;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            selfMovement = GetComponent<SheepMovement>();
        }

        public void OnGrabbed()
        {
            isArmed = false;
        }

        public void OnReleased()
        {
            isArmed = true;
        }

        public void OnDelivered()
        {
            isArmed = false;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!isArmed || config == null)
                return;

            if (collision.relativeVelocity.magnitude < config.MinImpactSpeed)
            {
                isArmed = false;
                return;
            }

            Explode();
        }

        private void Explode()
        {
            isArmed = false;

            affectedBodies.Clear();
            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                config.ExplosionRadius,
                hitBuffer,
                config.AffectedLayers,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
                ApplyExplosionToCollider(hitBuffer[i]);

            SpawnExplosionVfx();
            if (config.SelfHopMultiplier > 0f)
                rb.AddForce(Vector3.up * (config.ExplosionForce * config.SelfHopMultiplier), ForceMode.Impulse);
        }

        private void SpawnExplosionVfx()
        {
            VfxSpawner.Spawn(config.ExplosionVfxPrefab, transform.position, config.VfxLifetime, config.ExplosionSfx);
        }

        private void ApplyExplosionToCollider(Collider hit)
        {
            Rigidbody target = hit.attachedRigidbody;
            if (target == null || target == rb || !affectedBodies.Add(target))
                return;

            float stunDuration = selfMovement != null && selfMovement.Config != null ? selfMovement.Config.StunDuration : 1.5f;
            SheepMovement movement = target.GetComponent<SheepMovement>();
            if (movement != null)
                movement.Stun(stunDuration);
            else if (target.TryGetComponent(out BotFarmerAI bot))
                bot.TakeHit(false, Vector3.zero);
            else
                target.GetComponent<PlayerMovement>()?.ApplyKnockback(PlayerKnockbackDuration);

            target.AddExplosionForce(
                config.ExplosionForce,
                transform.position,
                config.ExplosionRadius,
                config.UpwardModifier,
                ForceMode.Impulse);
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, config.ExplosionRadius);
        }
    }
}
