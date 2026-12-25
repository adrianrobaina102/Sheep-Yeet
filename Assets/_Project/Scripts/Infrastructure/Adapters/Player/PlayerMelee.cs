using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Operations.Melee;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerMelee : MonoBehaviour
    {
        private const float DropDistance = 0.9f;
        private const float DropForwardSpeed = 3.5f;
        private const float WindupAngle = 25f;

        [SerializeField] private Transform weaponHoldPoint;

        private readonly HashSet<Rigidbody> hitBodies = new HashSet<Rigidbody>();
        private PlayerInputReader input;
        private Transform cameraTransform;
        private Rigidbody playerBody;
        private MeleeWeaponObject equippedWeapon;
        private MeleeSwingOperation swingOp;
        private Quaternion baseHoldRotation = Quaternion.identity;
        private float swingTimer;
        private float charge01;
        private float activeSwingCharge;
        private bool infiniteDurability;
        private bool isCharging;
        private bool isSwinging;
        private bool pendingHit;

        public event Action<float> OnChargeChanged;
        public event Action OnChargeEnded;
        public event Action<string, int, int, bool> OnWeaponStatusChanged;
        public event Action OnWeaponCleared;

        public bool HasWeapon => equippedWeapon != null;

        private void Awake()
        {
            if (weaponHoldPoint != null)
                baseHoldRotation = weaponHoldPoint.localRotation;
        }

        public void Initialize(PlayerInputReader input, Transform cameraTransform)
        {
            this.input = input;
            this.cameraTransform = cameraTransform;
            playerBody = GetComponent<Rigidbody>();
        }

        public void SetInfiniteDurability(bool infinite)
        {
            infiniteDurability = infinite;
            if (equippedWeapon != null && equippedWeapon.Config != null)
            {
                swingOp = new MeleeSwingOperation(
                    equippedWeapon.Config.ToWeaponData(),
                    infiniteDurability,
                    equippedWeapon.SavedRemainingHits);
                NotifyWeaponStatus();
            }
        }

        public void Equip(MeleeWeaponObject weapon)
        {
            if (weapon == null || weapon.Config == null)
                return;

            if (equippedWeapon != null)
                DropWeapon();

            CancelCharge();
            equippedWeapon = weapon;
            swingOp = new MeleeSwingOperation(
                weapon.Config.ToWeaponData(),
                infiniteDurability,
                weapon.SavedRemainingHits);
            isSwinging = false;
            pendingHit = false;
            equippedWeapon.SetEquipped(true, weaponHoldPoint);
            NotifyWeaponStatus();
        }

        public void DropWeapon()
        {
            CancelCharge();
            if (equippedWeapon == null)
                return;

            Vector3 dropPos = cameraTransform != null
                ? cameraTransform.position + cameraTransform.forward * DropDistance
                : transform.position + transform.forward * DropDistance;

            Vector3 dropVel = cameraTransform != null
                ? cameraTransform.forward * DropForwardSpeed
                : transform.forward * DropForwardSpeed;

            equippedWeapon.Drop(dropPos, dropVel);
            ClearEquippedState();
        }

        private void OnDisable()
        {
            CancelCharge();
        }

        private void Update()
        {
            if (equippedWeapon == null || swingOp == null || input == null)
                return;

            swingOp.Tick(Time.deltaTime);
            UpdateSwing();

            if (isSwinging)
                return;

            if (HandleChargeInput())
                return;

            if (input.ConsumeDropThrowReleased())
                DropWeapon();
        }

        private bool HandleChargeInput()
        {
            if (!swingOp.CanSwing)
            {
                CancelCharge();
                return false;
            }

            if (input.IsAttackHeld)
            {
                isCharging = true;
                charge01 = Mathf.Clamp01(charge01 + Time.deltaTime * swingOp.Data.ChargeSpeed);
                OnChargeChanged?.Invoke(charge01);
                ApplyHoldRotation(-charge01 * WindupAngle);
                return true;
            }

            if (isCharging && input.ConsumeAttackReleased())
            {
                float releasedCharge = charge01;
                CancelCharge();
                if (swingOp.TryConsumeSwing())
                    StartSwing(releasedCharge);
                return true;
            }

            return false;
        }

        private void StartSwing(float swingCharge01)
        {
            isSwinging = true;
            pendingHit = true;
            swingTimer = 0f;
            activeSwingCharge = swingCharge01;
            equippedWeapon.PlaySwingSound();
        }

        private void UpdateSwing()
        {
            if (!isSwinging || equippedWeapon == null || equippedWeapon.Config == null)
                return;

            SO_MeleeWeapon config = equippedWeapon.Config;
            swingTimer += Time.deltaTime;

            if (pendingHit && swingTimer >= config.HitDelay)
            {
                pendingHit = false;
                ExecuteHitbox(config);
            }

            float halfDuration = Mathf.Max(0.01f, config.SwingDuration * 0.5f);
            float angle = swingTimer <= halfDuration
                ? Mathf.Lerp(0f, config.SwingAngle, swingTimer / halfDuration)
                : Mathf.Lerp(config.SwingAngle, 0f, (swingTimer - halfDuration) / halfDuration);

            ApplyHoldRotation(angle);

            if (swingTimer >= config.SwingDuration)
            {
                isSwinging = false;
                ApplyHoldRotation(0f);

                if (swingOp != null && swingOp.IsBroken)
                    BreakEquippedWeapon();
            }
        }

        private void ExecuteHitbox(SO_MeleeWeapon config)
        {
            if (cameraTransform == null || swingOp == null)
                return;

            Vector3 horizontalForward = GetHorizontalForward();
            Vector3 center = transform.position + horizontalForward * (config.Range * 0.55f);
            Vector3 bottom = center + Vector3.down * 0.5f;
            Vector3 top = center + Vector3.up * 1.5f;

            Collider[] colliders = Physics.OverlapCapsule(bottom, top, config.HitRadius, config.HitLayerMask, QueryTriggerInteraction.Ignore);

            hitBodies.Clear();
            float appliedForce = swingOp.CalculateForce(activeSwingCharge);
            Vector3 impulse = horizontalForward * appliedForce + Vector3.up * config.UpwardForce;
            bool hitAny = false;

            for (int i = 0; i < colliders.Length; i++)
            {
                Rigidbody body = colliders[i].attachedRigidbody;
                if (body == null || body == playerBody || body.isKinematic || !hitBodies.Add(body))
                    continue;

                Sheep.SheepMovement movement = body.GetComponent<Sheep.SheepMovement>();
                if (movement != null)
                {
                    movement.ApplyKnockback(impulse);
                }
                else
                {
                    PlayerMovement targetPlayer = body.GetComponent<PlayerMovement>();
                    if (targetPlayer != null)
                        targetPlayer.ApplyKnockback(0.35f);

                    body.AddForce(impulse, ForceMode.VelocityChange);
                }

                if (equippedWeapon != null)
                    equippedWeapon.PlayHitFeedback(body.worldCenterOfMass);

                hitAny = true;
            }

            if (hitAny && equippedWeapon != null)
            {
                swingOp.ConsumeHit();
                equippedWeapon.SavedRemainingHits = swingOp.RemainingHits;
                NotifyWeaponStatus();
            }
        }

        private void NotifyWeaponStatus()
        {
            if (equippedWeapon == null || equippedWeapon.Config == null || swingOp == null)
                return;

            OnWeaponStatusChanged?.Invoke(
                equippedWeapon.Config.WeaponName,
                swingOp.RemainingHits,
                equippedWeapon.Config.MaxDurability,
                swingOp.IsInfiniteDurability);
        }

        private Vector3 GetHorizontalForward()
        {
            Vector3 flat = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up);
            return flat.sqrMagnitude > 0.001f ? flat.normalized : transform.forward;
        }

        private void CancelCharge()
        {
            if (!isCharging)
                return;

            isCharging = false;
            charge01 = 0f;
            ApplyHoldRotation(0f);
            OnChargeEnded?.Invoke();
        }

        private void ApplyHoldRotation(float xAngle)
        {
            if (weaponHoldPoint != null)
                weaponHoldPoint.localRotation = baseHoldRotation * Quaternion.Euler(xAngle, 0f, 0f);
        }

        private void BreakEquippedWeapon()
        {
            CancelCharge();
            if (equippedWeapon != null)
                Destroy(equippedWeapon.gameObject);

            ClearEquippedState();
        }

        private void ClearEquippedState()
        {
            equippedWeapon = null;
            swingOp = null;
            isSwinging = false;
            pendingHit = false;
            ApplyHoldRotation(0f);
            OnWeaponCleared?.Invoke();
        }

        private void OnDrawGizmosSelected()
        {
            if (cameraTransform == null || equippedWeapon == null || equippedWeapon.Config == null)
                return;

            SO_MeleeWeapon config = equippedWeapon.Config;
            Vector3 center = transform.position + GetHorizontalForward() * (config.Range * 0.55f);
            Gizmos.color = new Color(1f, 0.35f, 0.1f, 0.5f);
            Gizmos.DrawWireSphere(center + Vector3.down * 0.5f, config.HitRadius);
            Gizmos.DrawWireSphere(center + Vector3.up * 1.5f, config.HitRadius);
        }
    }
}
