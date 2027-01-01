using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Operations.Melee;
using SheepYeet.Infrastructure.Adapters.Bot;
using SheepYeet.Infrastructure.Adapters.Sheep;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerMelee : MonoBehaviour
    {
        private const float DropDistance = 0.9f;
        private const float DropObstacleMargin = 0.2f;
        private const float DropForwardSpeed = 3.5f;
        private const float WindupAngle = 25f;
        private const float MinPlayerStunSeconds = 0.9f;
        private const float MaxPlayerStunSeconds = 1.6f;
        private const float BotChargeBonusStunSeconds = 0.4f;
        private const string PropLayerName = "Prop";
        private const int MaxHitColliders = 16;

        [SerializeField] private Transform weaponHoldPoint;

        private readonly Collider[] hitBuffer = new Collider[MaxHitColliders];
        private readonly HashSet<Rigidbody> hitBodies = new HashSet<Rigidbody>();
        private PlayerInputReader input;
        private Transform cameraTransform;
        private Rigidbody playerBody;
        private ThrowTrajectoryPreview trajectoryPreview;
        private int playerIndex;
        private int teamIndex;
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
        public Transform WeaponHoldPoint => weaponHoldPoint;
        public Transform EquippedWeaponTransform => equippedWeapon != null ? equippedWeapon.transform : null;

        private void Awake()
        {
            if (weaponHoldPoint != null)
                baseHoldRotation = weaponHoldPoint.localRotation;

            trajectoryPreview = GetComponent<ThrowTrajectoryPreview>();
            if (trajectoryPreview == null)
                trajectoryPreview = gameObject.AddComponent<ThrowTrajectoryPreview>();
        }

        public void Initialize(PlayerInputReader input, Transform cameraTransform, int playerIndex = 0)
        {
            this.input = input;
            this.cameraTransform = cameraTransform;
            this.playerIndex = playerIndex;
            teamIndex = playerIndex;
            playerBody = GetComponent<Rigidbody>();
        }

        public void SetTeamIndex(int index) => teamIndex = index;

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

            if (swingOp != null && swingOp.IsBroken)
            {
                BreakEquippedWeapon();
                return;
            }

            Vector3 origin = cameraTransform != null ? cameraTransform.position : transform.position;
            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            float distance = Physics.Raycast(origin, forward, out RaycastHit hit, DropDistance, ~0, QueryTriggerInteraction.Ignore)
                ? Mathf.Max(0.15f, hit.distance - DropObstacleMargin)
                : DropDistance;

            Vector3 dropPos = origin + forward * distance;
            Vector3 dropVel = forward * DropForwardSpeed;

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
                UpdateMeleePreview(equippedWeapon.Config);
                return true;
            }

            if (!isCharging)
                return false;

            if (input.ConsumeAttackReleased())
            {
                float releasedCharge = charge01;
                CancelCharge();
                if (swingOp.TryConsumeSwing())
                    StartSwing(releasedCharge);
                return true;
            }

            CancelCharge();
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
            ComputeSwingCapsule(config, horizontalForward, out Vector3 bottom, out Vector3 top);

            int hitCount = Physics.OverlapCapsuleNonAlloc(
                bottom, top, config.HitRadius, hitBuffer, config.HitLayerMask, QueryTriggerInteraction.Ignore);

            hitBodies.Clear();
            float appliedForce = swingOp.CalculateForce(activeSwingCharge);
            Vector3 impulse = horizontalForward * appliedForce + Vector3.up * config.UpwardForce;
            int propLayer = LayerMask.NameToLayer(PropLayerName);
            bool hitAny = false;

            for (int i = 0; i < hitCount; i++)
            {
                Rigidbody body = hitBuffer[i].attachedRigidbody;
                if (body == null || body == playerBody || body.isKinematic || !hitBodies.Add(body))
                    continue;

                bool isProp = propLayer >= 0 && body.gameObject.layer == propLayer;
                SheepMovement movement = body.GetComponent<SheepMovement>();
                if (movement != null)
                {
                    SheepObject sheep = body.GetComponent<SheepObject>();
                    if (sheep != null && !sheep.CanPlayerInteract(playerIndex))
                        continue;

                    movement.ApplyKnockback(impulse);
                    if (sheep != null)
                        sheep.NotifyReleased(true, true, teamIndex);
                }
                else
                {
                    PlayerMovement targetPlayer = body.GetComponent<PlayerMovement>();
                    if (targetPlayer != null)
                    {
                        float stunDuration = Mathf.Lerp(MinPlayerStunSeconds, MaxPlayerStunSeconds, activeSwingCharge);
                        if (targetPlayer.ApplyKnockback(stunDuration, respectImmunity: true))
                            body.GetComponent<PlayerGrab>()?.ForceDrop();
                        body.AddForce(impulse, ForceMode.VelocityChange);
                    }
                    else
                    {
                        BotFarmerAI bot = body.GetComponent<BotFarmerAI>();
                        if (bot != null)
                            bot.TakeHit(true, impulse, transform, activeSwingCharge * BotChargeBonusStunSeconds);
                        else
                            body.AddForce(impulse, ForceMode.VelocityChange);
                    }
                }

                if (equippedWeapon != null)
                    equippedWeapon.PlayHitFeedback(body.worldCenterOfMass);

                if (!isProp)
                    hitAny = true;
            }

            if (hitAny && equippedWeapon != null)
            {
                swingOp.ConsumeHit();
                equippedWeapon.SavedRemainingHits = swingOp.RemainingHits;
                NotifyWeaponStatus();
            }
        }

        private void UpdateMeleePreview(SO_MeleeWeapon config)
        {
            if (trajectoryPreview == null || cameraTransform == null || swingOp == null || config == null)
                return;

            Vector3 horizontalForward = GetHorizontalForward();
            SheepObject targetSheep = FindClosestTargetSheep(config, horizontalForward);
            Vector3 origin = targetSheep != null
                ? targetSheep.transform.position
                : transform.position + horizontalForward * (config.Range * 0.6f) + Vector3.up * 0.6f;

            BalloonSheep balloon = targetSheep != null ? targetSheep.GetComponent<BalloonSheep>() : null;
            float force = swingOp.CalculateForce(charge01);
            int ignoreMask = (1 << gameObject.layer) | (targetSheep != null ? (1 << targetSheep.gameObject.layer) : 0);

            trajectoryPreview.Show(origin, horizontalForward, force, config.UpwardForce, 1f, balloon, ignoreMask);
        }

        private SheepObject FindClosestTargetSheep(SO_MeleeWeapon config, Vector3 horizontalForward)
        {
            ComputeSwingCapsule(config, horizontalForward, out Vector3 bottom, out Vector3 top);
            int hitCount = Physics.OverlapCapsuleNonAlloc(
                bottom, top, config.HitRadius, hitBuffer, config.HitLayerMask, QueryTriggerInteraction.Ignore);

            SheepObject best = null;
            float bestDistSq = float.MaxValue;
            for (int i = 0; i < hitCount; i++)
            {
                Rigidbody body = hitBuffer[i].attachedRigidbody;
                if (body == null || body == playerBody)
                    continue;

                SheepObject sheep = body.GetComponent<SheepObject>();
                if (sheep == null || !sheep.CanPlayerInteract(playerIndex))
                    continue;

                float distSq = (sheep.transform.position - transform.position).sqrMagnitude;
                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = sheep;
                }
            }

            return best;
        }

        private void ComputeSwingCapsule(SO_MeleeWeapon config, Vector3 horizontalForward, out Vector3 bottom, out Vector3 top)
        {
            Vector3 center = transform.position + horizontalForward * (config.Range * 0.55f);
            bottom = center + Vector3.down * 0.5f;
            top = center + Vector3.up * 1.5f;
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
            trajectoryPreview?.Hide();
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
            {
                if (equippedWeapon.Config != null && equippedWeapon.Config.HitClip != null)
                    AudioSource.PlayClipAtPoint(equippedWeapon.Config.HitClip, transform.position);

                Destroy(equippedWeapon.gameObject);
            }

            ClearEquippedState();
        }

        private void ClearEquippedState()
        {
            trajectoryPreview?.Hide();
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
