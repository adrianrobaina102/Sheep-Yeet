using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Adapters.Bot;
using SheepYeet.Infrastructure.Adapters.Player;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody), typeof(SheepMovement))]
    public sealed class ChargingGoat : MonoBehaviour, ISheepAbility
    {
        [SerializeField] private SO_ChargingGoat config;

        private readonly ChargingTargetDetector targetDetector = new ChargingTargetDetector();
        private SheepMovement movement;
        private AudioSource audioSource;
        private Vector3 chargeDirection;
        private float chargeTimer;
        private float cooldownTimer;
        private float missBoostTimer;
        private int remainingBurst;
        private bool isCharging;
        private bool isDisabled;

        private void Awake()
        {
            movement = GetComponent<SheepMovement>();
            audioSource = GetComponent<AudioSource>();
        }

        private void FixedUpdate()
        {
            if (isDisabled || config == null || SheepMovement.IsGlobalNapActive || !CanActOnGround())
            {
                isCharging = false;
                movement.IsAbilityControllingMovement = false;
                return;
            }

            if (cooldownTimer > 0f)
            {
                cooldownTimer -= Time.fixedDeltaTime;
                return;
            }

            if (missBoostTimer > 0f)
                missBoostTimer -= Time.fixedDeltaTime;

            if (isCharging)
                UpdateCharge();
            else
                TryStartCharge();
        }

        public void OnGrabbed()
        {
            isCharging = false;
            remainingBurst = 0;
            movement.IsAbilityControllingMovement = false;
        }

        public void OnReleased()
        {
            isCharging = false;
            remainingBurst = 0;
            movement.IsAbilityControllingMovement = false;
            if (config != null)
                cooldownTimer = config.ChargeCooldown * 0.5f;
        }

        public void OnDelivered()
        {
            isDisabled = true;
            isCharging = false;
            remainingBurst = 0;
            movement.IsAbilityControllingMovement = false;
        }

        public void OnUndelivered()
        {
            isDisabled = false;
        }

        private bool CanActOnGround() =>
            movement.CurrentState == SheepState.Idle || movement.CurrentState == SheepState.Flee;

        private void TryStartCharge()
        {
            if (!targetDetector.TryFindClosest(transform.position, config.DetectRadius, config.TargetLayer, gameObject, out Transform target))
                return;

            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude < 0.01f)
                return;

            if (remainingBurst <= 0)
                remainingBurst = config.MaxBurstCharges;

            chargeDirection = toTarget.normalized;
            chargeTimer = config.ChargeDuration;
            isCharging = true;
            movement.IsAbilityControllingMovement = true;
        }

        private void UpdateCharge()
        {
            chargeTimer -= Time.fixedDeltaTime;
            if (chargeTimer <= 0f)
            {
                missBoostTimer = config.MissBoostDuration;
                EndCharge(hitTarget: false);
                return;
            }

            float speed = missBoostTimer > 0f ? config.ChargeSpeed * config.MissSpeedMultiplier : config.ChargeSpeed;
            movement.MoveTowards(chargeDirection, speed, SheepMovement.RunAnimation);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!isCharging || isDisabled || config == null)
                return;

            int hitLayer = collision.collider != null ? collision.collider.gameObject.layer : collision.gameObject.layer;
            bool matchesTarget = (config.TargetLayer.value & (1 << collision.gameObject.layer)) != 0 ||
                                 (config.TargetLayer.value & (1 << hitLayer)) != 0;
            if (!matchesTarget)
                return;

            if (!ApplyHit(collision.rigidbody))
                return;

            EndCharge(hitTarget: true);
        }

        private bool ApplyHit(Rigidbody targetBody)
        {
            if (targetBody == null)
                return false;

            SheepObject sheep = targetBody.GetComponent<SheepObject>();
            if (sheep != null)
            {
                if (sheep.IsHeld || sheep.Model.IsDelivered)
                    return false;

                float stunDuration = movement.Config != null ? movement.Config.StunDuration : 1.5f;
                targetBody.GetComponent<SheepMovement>()?.Stun(stunDuration);
            }
            else
            {
                PlayerMovement playerMove = targetBody.GetComponent<PlayerMovement>();
                if (playerMove != null)
                {
                    if (playerMove.ApplyKnockback(config.PlayerKnockbackDuration, respectImmunity: true))
                        targetBody.GetComponent<PlayerGrab>()?.ForceDrop();
                }
                else
                {
                    BotFarmerAI bot = targetBody.GetComponent<BotFarmerAI>();
                    if (bot != null)
                    {
                        Vector3 botImpulse = chargeDirection * config.HitForce + Vector3.up * config.UpwardHitForce;
                        bot.TakeHit(false, botImpulse);
                        PlayHitSfx();
                        return true;
                    }
                }
            }

            Vector3 impulse = chargeDirection * config.HitForce + Vector3.up * config.UpwardHitForce;
            targetBody.AddForce(impulse, ForceMode.Impulse);
            PlayHitSfx();
            return true;
        }

        private void PlayHitSfx()
        {
            if (config.HitSfx == null)
                return;

            if (audioSource != null)
            {
                audioSource.pitch = 1f;
                audioSource.PlayOneShot(config.HitSfx, 1.2f);
                return;
            }

            AudioSource.PlayClipAtPoint(config.HitSfx, transform.position);
        }

        private void EndCharge(bool hitTarget)
        {
            isCharging = false;
            movement.IsAbilityControllingMovement = false;
            remainingBurst = hitTarget ? remainingBurst - 1 : 0;
            cooldownTimer = remainingBurst > 0 ? config.BurstPause : config.ChargeCooldown;
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, config.DetectRadius);
        }
    }
}
