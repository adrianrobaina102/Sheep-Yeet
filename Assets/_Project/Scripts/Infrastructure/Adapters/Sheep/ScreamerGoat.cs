using System.Collections.Generic;
using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Adapters.Bot;
using SheepYeet.Infrastructure.Adapters.Player;
using SheepYeet.Infrastructure.Common;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    public sealed class ScreamerGoat : MonoBehaviour, ISheepAbility
    {
        private const int MaxAffectedSheep = 16;
        private const int MaxAffectedActors = 8;
        private const float ActorAffectRadius = 5.5f;
        private const float ActorStunSeconds = 0.7f;
        private const float ActorPushForce = 5.5f;
        private const float ActorUpwardForce = 2.0f;

        [SerializeField] private SO_ScreamerGoat config;

        private readonly Collider[] playerBuffer = new Collider[1];
        private readonly Collider[] sheepBuffer = new Collider[MaxAffectedSheep];
        private readonly Collider[] actorBuffer = new Collider[MaxAffectedActors];
        private readonly HashSet<Rigidbody> hitActorBodies = new HashSet<Rigidbody>();
        private AudioSource audioSource;
        private SheepMovement movement;
        private float cooldownTimer;
        private bool isDisabled;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            movement = GetComponent<SheepMovement>();
        }

        private void Update()
        {
            if (isDisabled || config == null || SheepMovement.IsGlobalNapActive || !CanScreamInCurrentState())
                return;

            if (cooldownTimer > 0f)
            {
                cooldownTimer -= Time.deltaTime;
                return;
            }

            if (IsPlayerInRange())
                Scream();
        }

        private bool CanScreamInCurrentState() =>
            movement == null || movement.CurrentState == SheepState.Idle || movement.CurrentState == SheepState.Flee;

        public void OnReleased()
        {
            if (!isDisabled && config != null && cooldownTimer <= 0f)
                Scream();
        }

        public void OnDelivered()
        {
            isDisabled = true;
        }

        public void OnUndelivered()
        {
            isDisabled = false;
        }

        private bool IsPlayerInRange()
        {
            if (movement == null || movement.Config == null)
                return false;

            int hits = Physics.OverlapSphereNonAlloc(
                transform.position,
                config.ScreamRadius,
                playerBuffer,
                movement.Config.PlayerLayer,
                QueryTriggerInteraction.Ignore);
            return hits > 0;
        }

        private void Scream()
        {
            cooldownTimer = config.ScreamCooldown;
            PlayScreamAudio();
            VfxSpawner.Spawn(config.ScreamVfxPrefab, transform.position, config.VfxLifetime);

            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                config.ScreamRadius,
                sheepBuffer,
                config.AffectedSheepLayer,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
                ScareSheep(sheepBuffer[i]);

            ShockNearbyActors();
        }

        private void ShockNearbyActors()
        {
            if (movement == null || movement.Config == null)
                return;

            hitActorBodies.Clear();
            int actorHits = Physics.OverlapSphereNonAlloc(
                transform.position,
                ActorAffectRadius,
                actorBuffer,
                movement.Config.PlayerLayer,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < actorHits; i++)
            {
                Rigidbody body = actorBuffer[i].attachedRigidbody;
                if (body == null || !hitActorBodies.Add(body))
                    continue;

                Vector3 away = body.position - transform.position;
                away.y = 0f;
                Vector3 dir = away.sqrMagnitude > 0.001f ? away.normalized : Vector3.forward;
                Vector3 impulse = dir * ActorPushForce + Vector3.up * ActorUpwardForce;

                if (body.TryGetComponent(out PlayerMovement playerMove))
                {
                    if (playerMove.ApplyKnockback(ActorStunSeconds, respectImmunity: true))
                        body.GetComponent<PlayerGrab>()?.ForceDrop();
                    body.AddForce(impulse, ForceMode.VelocityChange);
                }
                else if (body.TryGetComponent(out BotFarmerAI bot))
                {
                    bot.TakeHit(false, impulse);
                }
            }
        }

        private void PlayScreamAudio()
        {
            if (config.ScreamSfx == null)
                return;

            if (audioSource != null)
            {
                audioSource.pitch = Random.Range(config.MinScreamPitch, config.MaxScreamPitch);
                audioSource.PlayOneShot(config.ScreamSfx);
                return;
            }

            AudioSource.PlayClipAtPoint(config.ScreamSfx, transform.position);
        }

        private void ScareSheep(Collider hit)
        {
            SheepObject sheep = hit.GetComponentInParent<SheepObject>();
            if (sheep == null || sheep.gameObject == gameObject || sheep.Model.IsDelivered)
                return;

            sheep.GetComponent<SheepMovement>()?.PanicAwayFrom(transform.position, config.PanicDuration);
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null)
                return;

            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, config.ScreamRadius);
        }
    }
}
