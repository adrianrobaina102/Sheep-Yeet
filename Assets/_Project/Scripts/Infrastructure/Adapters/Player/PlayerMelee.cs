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

        [SerializeField] private Transform weaponHoldPoint;

        private readonly HashSet<Rigidbody> hitBodies = new HashSet<Rigidbody>();
        private PlayerInputReader input;
        private Transform cameraTransform;
        private Rigidbody playerBody;
        private MeleeWeaponObject equippedWeapon;
        private MeleeSwingOperation swingOp;
        private Quaternion baseHoldRotation = Quaternion.identity;
        private float swingTimer;
        private bool isSwinging;
        private bool pendingHit;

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

        public void Equip(MeleeWeaponObject weapon)
        {
            if (weapon == null || weapon.Config == null)
                return;

            if (equippedWeapon != null)
                DropWeapon();

            equippedWeapon = weapon;
            swingOp = new MeleeSwingOperation(weapon.Config.ToWeaponData());
            isSwinging = false;
            pendingHit = false;
            equippedWeapon.SetEquipped(true, weaponHoldPoint);
        }

        public void DropWeapon()
        {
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

        private void Update()
        {
            if (equippedWeapon == null || swingOp == null || input == null)
                return;

            swingOp.Tick(Time.deltaTime);
            UpdateSwing();

            if (input.ConsumeAttackPressed() && swingOp.TryConsumeSwing())
            {
                StartSwing();
                return;
            }

            if (input.ConsumeDropThrowReleased())
                DropWeapon();
        }

        private void StartSwing()
        {
            isSwinging = true;
            pendingHit = true;
            swingTimer = 0f;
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

            if (weaponHoldPoint != null)
                weaponHoldPoint.localRotation = baseHoldRotation * Quaternion.Euler(angle, 0f, 0f);

            if (swingTimer >= config.SwingDuration)
            {
                isSwinging = false;
                if (weaponHoldPoint != null)
                    weaponHoldPoint.localRotation = baseHoldRotation;

                if (swingOp != null && swingOp.IsBroken)
                    BreakEquippedWeapon();
            }
        }

        private void ExecuteHitbox(SO_MeleeWeapon config)
        {
            if (cameraTransform == null)
                return;

            Vector3 center = cameraTransform.position + cameraTransform.forward * (config.Range * 0.6f);
            Collider[] colliders = Physics.OverlapSphere(center, config.HitRadius, config.HitLayerMask, QueryTriggerInteraction.Ignore);

            hitBodies.Clear();
            Vector3 impulse = cameraTransform.forward * config.Force + Vector3.up * config.UpwardForce;
            bool hitAny = false;

            for (int i = 0; i < colliders.Length; i++)
            {
                Rigidbody body = colliders[i].attachedRigidbody;
                if (body == null || body == playerBody || body.isKinematic || !hitBodies.Add(body))
                    continue;

                body.AddForce(impulse, ForceMode.VelocityChange);
                hitAny = true;
            }

            if (hitAny && equippedWeapon != null)
                equippedWeapon.PlayHitFeedback(center);
        }

        private void OnDrawGizmosSelected()
        {
            if (cameraTransform == null || equippedWeapon == null || equippedWeapon.Config == null)
                return;

            SO_MeleeWeapon config = equippedWeapon.Config;
            Vector3 center = cameraTransform.position + cameraTransform.forward * (config.Range * 0.6f);
            Gizmos.color = new Color(1f, 0.35f, 0.1f, 0.5f);
            Gizmos.DrawWireSphere(center, config.HitRadius);
        }

        private void BreakEquippedWeapon()
        {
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
            if (weaponHoldPoint != null)
                weaponHoldPoint.localRotation = baseHoldRotation;
        }
    }
}
