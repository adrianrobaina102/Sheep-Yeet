using SheepYeet.Architecture.Model;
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
        private Vector3 chargeDirection;
        private float chargeTimer;
        private float cooldownTimer;
        private bool isCharging;
        private bool isDisabled;

        private void Awake() => movement = GetComponent<SheepMovement>();

        private void FixedUpdate()
        {
            if (isDisabled || config == null || !CanActOnGround())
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

            if (isCharging)
                UpdateCharge();
            else
                TryStartCharge();
        }

        public void OnReleased()
        {
            isCharging = false;
            movement.IsAbilityControllingMovement = false;
            if (config != null)
                cooldownTimer = config.ChargeCooldown * 0.5f;
        }

        public void OnDelivered()
        {
            isDisabled = true;
            isCharging = false;
            movement.IsAbilityControllingMovement = false;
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
                EndCharge();
                return;
            }

            movement.MoveTowards(chargeDirection, config.ChargeSpeed, SheepMovement.RunAnimation);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!isCharging || isDisabled || config == null)
                return;

            if ((config.TargetLayer.value & (1 << collision.gameObject.layer)) == 0)
                return;

            ApplyHit(collision.rigidbody);
            EndCharge();
        }

        private void ApplyHit(Rigidbody targetBody)
        {
            if (targetBody == null)
                return;

            SheepObject sheep = targetBody.GetComponent<SheepObject>();
            if (sheep != null)
            {
                if (sheep.Model.IsDelivered)
                    return;
                targetBody.GetComponent<SheepMovement>()?.Stun(config.StunDuration);
            }

            Vector3 impulse = chargeDirection * config.HitForce + Vector3.up * config.UpwardHitForce;
            targetBody.AddForce(impulse, ForceMode.Impulse);
        }

        private void EndCharge()
        {
            isCharging = false;
            movement.IsAbilityControllingMovement = false;
            cooldownTimer = config.ChargeCooldown;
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
