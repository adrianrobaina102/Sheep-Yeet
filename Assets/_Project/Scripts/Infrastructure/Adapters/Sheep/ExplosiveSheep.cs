using System.Collections;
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
        private const float SabotageMinImpactSpeed = 0.8f;
        private const float PostExplosionSuppressSeconds = 1.2f;

        [SerializeField] private SO_ExplosiveSheep config;

        private readonly Collider[] hitBuffer = new Collider[MaxAffectedBodies];
        private readonly HashSet<Rigidbody> affectedBodies = new HashSet<Rigidbody>();
        private Rigidbody rb;
        private SheepMovement selfMovement;
        private SheepObject selfObject;
        private Coroutine sabotageRoutine;
        private bool isArmed;
        private bool isSabotageFused;
        private bool wasSabotaged;
        private float postExplosionTimer;

        public bool IsArmed => isArmed;
        public bool IsInPostExplosionCooldown => postExplosionTimer > 0f;
        public bool WasSabotaged => wasSabotaged;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            selfMovement = GetComponent<SheepMovement>();
            selfObject = GetComponent<SheepObject>();
        }

        private void OnDisable() => CancelSabotageFuse();

        private void Update()
        {
            if (postExplosionTimer > 0f)
                postExplosionTimer -= Time.deltaTime;
        }

        public void OnGrabbed()
        {
            CancelSabotageFuse();
            wasSabotaged = false;
            isArmed = false;
        }

        public void OnReleased()
        {
            CancelSabotageFuse();
            isArmed = true;
        }

        public void OnDelivered()
        {
            CancelSabotageFuse();
            isArmed = false;
        }

        public void TriggerSabotageFuse(float delaySeconds = 0.25f)
        {
            if (isSabotageFused || postExplosionTimer > 0f || !gameObject.activeInHierarchy)
                return;

            isArmed = true;
            isSabotageFused = true;
            wasSabotaged = true;
            sabotageRoutine = StartCoroutine(SabotageFuseRoutine(delaySeconds));
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!isArmed || config == null)
                return;

            float minSpeed = isSabotageFused ? SabotageMinImpactSpeed : config.MinImpactSpeed;
            if (collision.relativeVelocity.magnitude < minSpeed)
                return;

            Explode();
        }

        private IEnumerator SabotageFuseRoutine(float delaySeconds)
        {
            yield return new WaitForSeconds(delaySeconds);
            sabotageRoutine = null;
            if (isArmed && isSabotageFused)
                Explode();
        }

        private void CancelSabotageFuse()
        {
            isSabotageFused = false;
            if (sabotageRoutine != null)
            {
                StopCoroutine(sabotageRoutine);
                sabotageRoutine = null;
            }
        }

        private void Explode()
        {
            CancelSabotageFuse();
            isArmed = false;
            postExplosionTimer = PostExplosionSuppressSeconds;
            selfObject?.ClearLastActorTeam();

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
            else if (target.TryGetComponent(out PlayerMovement player))
            {
                player.GetComponent<PlayerGrab>()?.ForceDrop();
                player.ApplyKnockback(PlayerKnockbackDuration);
            }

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
