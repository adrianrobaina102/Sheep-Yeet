using System;
using SheepYeet.Infrastructure.Adapters.Sheep;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerGrab : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform holdPoint;
        [SerializeField] private ThrowTrajectoryPreview trajectoryPreview;
        [SerializeField] private LayerMask previewIgnoreLayers;

        private Collider playerCollider;
        private SO_PlayerGrab config;
        private PlayerInputReader input;
        private PlayerMelee playerMelee;
        private int playerIndex;
        private int teamIndex;
        private Rigidbody heldBody;
        private Collider heldCollider;
        private SheepObject heldSheep;
        private float previousLinearDamping;
        private float previousAngularDamping;
        private bool previousFreezeRotation;
        private bool isCharging;
        private float chargeTimer;
        private bool isPaused;

        public event Action<float> OnChargeChanged;
        public event Action OnChargeEnded;

        public bool IsHolding => heldBody != null;
        public Transform HoldPoint => holdPoint;

        private void Awake()
        {
            playerCollider = GetComponent<Collider>();
            if (trajectoryPreview == null)
                trajectoryPreview = GetComponent<ThrowTrajectoryPreview>();
            if (trajectoryPreview == null)
                trajectoryPreview = gameObject.AddComponent<ThrowTrajectoryPreview>();
        }

        public void Initialize(SO_PlayerGrab config, PlayerInputReader input, PlayerMelee playerMelee = null, int playerIndex = 0)
        {
            this.config = config;
            this.input = input;
            this.playerMelee = playerMelee;
            this.playerIndex = playerIndex;
            teamIndex = playerIndex;
        }

        public void SetTeamIndex(int index) => teamIndex = index;

        public void SetPaused(bool paused)
        {
            isPaused = paused;
            if (isPaused)
                CancelCharge();
        }

        public void ForceDrop()
        {
            CancelCharge();
            if (heldBody != null)
                Drop(false);
        }

        private void Update()
        {
            if (isPaused || config == null || input == null)
                return;

            if (heldBody == null)
            {
                if (isCharging)
                    CancelCharge();

                if (heldSheep != null)
                {
                    heldSheep.OnEscapeRequested -= HandleEscapeRequested;
                    heldSheep = null;
                    heldCollider = null;
                }

                if (input.ConsumeInteractPressed())
                    TryGrab();

                return;
            }

            HandleHeldObject();
        }

        private void HandleHeldObject()
        {
            if (input.ConsumeInteractPressed())
            {
                CancelCharge();
                Drop(false);
                return;
            }

            HandleThrowCharge();
        }

        private void HandleThrowCharge()
        {
            if (input.IsDropThrowHeld)
            {
                isCharging = true;
                chargeTimer += Time.deltaTime * config.ChargeSpeed;
                float charge01 = Mathf.Clamp01(chargeTimer);
                OnChargeChanged?.Invoke(charge01);
                UpdateTrajectoryPreview(charge01);
                return;
            }

            if (!isCharging)
                return;

            if (input.ConsumeDropThrowReleased())
            {
                float charge01 = Mathf.Clamp01(chargeTimer);
                CancelCharge();
                Throw(charge01);
                return;
            }

            CancelCharge();
        }

        private void FixedUpdate()
        {
            if (heldBody == null || holdPoint == null || config == null)
                return;

            Vector3 toHoldPoint = holdPoint.position - heldBody.position;
            heldBody.linearVelocity = toHoldPoint * config.HoldSmoothSpeed;
        }

        private void OnDisable()
        {
            CancelCharge();

            if (heldBody != null)
                Drop(false);
        }

        private void TryGrab()
        {
            if (cameraTransform == null)
                return;

            if (TryInteractWithMenuObjects())
                return;

            if (!TryFindGrabbable(out RaycastHit hit))
                return;

            MeleeWeaponObject weapon = hit.collider.GetComponentInParent<MeleeWeaponObject>();
            if (weapon != null && playerMelee != null)
            {
                playerMelee.Equip(weapon);
                return;
            }

            Rigidbody target = hit.rigidbody;
            if (target == null || target.isKinematic || !target.useGravity)
                return;

            SheepObject candidateSheep = target.GetComponent<SheepObject>();
            if (candidateSheep != null && (candidateSheep.IsHeld || !candidateSheep.CanPlayerInteract(playerIndex)))
                return;

            if (playerMelee != null && playerMelee.HasWeapon)
                playerMelee.DropWeapon();

            heldBody = target;
            heldCollider = hit.collider;
            heldSheep = candidateSheep;
            previousLinearDamping = heldBody.linearDamping;
            previousAngularDamping = heldBody.angularDamping;
            previousFreezeRotation = heldBody.freezeRotation;

            heldBody.useGravity = false;
            heldBody.linearDamping = 10f;
            heldBody.angularDamping = 10f;
            heldBody.freezeRotation = true;

            if (playerCollider != null && heldCollider != null)
                Physics.IgnoreCollision(playerCollider, heldCollider, true);

            if (heldSheep != null)
            {
                heldSheep.OnEscapeRequested += HandleEscapeRequested;
                heldSheep.NotifyGrabbed();
            }
        }

        private bool TryInteractWithMenuObjects()
        {
            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, config.GrabDistance, ~0, QueryTriggerInteraction.Ignore))
                return false;

            Menu.SettingsStation station = hit.collider.GetComponentInParent<Menu.SettingsStation>();
            if (station != null)
            {
                station.Interact();
                return true;
            }

            Menu.MenuSheepTrigger menuSheep = hit.collider.GetComponentInParent<Menu.MenuSheepTrigger>();
            if (menuSheep != null)
            {
                menuSheep.Interact();
                return true;
            }

            return false;
        }

        private bool TryFindGrabbable(out RaycastHit hit)
        {
            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (Physics.Raycast(ray, out hit, config.GrabDistance, config.GrabbableLayer, QueryTriggerInteraction.Ignore))
                return true;

            return config.GrabRadius > 0f &&
                   Physics.SphereCast(ray, config.GrabRadius, out hit, config.GrabDistance, config.GrabbableLayer, QueryTriggerInteraction.Ignore);
        }

        private void Throw(float charge01)
        {
            Rigidbody bodyToThrow = heldBody;
            Drop(true);

            if (cameraTransform == null)
                return;

            float force = Mathf.Lerp(config.MinThrowForce, config.MaxThrowForce, charge01);
            Vector3 impulse = cameraTransform.forward * force + Vector3.up * config.UpwardThrowForce;
            bodyToThrow.linearVelocity = Vector3.zero;
            bodyToThrow.angularVelocity = Vector3.zero;
            bodyToThrow.AddForce(impulse, ForceMode.Impulse);
        }

        private void UpdateTrajectoryPreview(float charge01)
        {
            if (trajectoryPreview == null || heldBody == null || cameraTransform == null)
                return;

            float force = Mathf.Lerp(config.MinThrowForce, config.MaxThrowForce, charge01);
            BalloonSheep balloon = heldSheep != null ? heldSheep.GetComponent<BalloonSheep>() : null;
            int ignoreMask = previewIgnoreLayers.value | (1 << gameObject.layer) | (1 << heldBody.gameObject.layer);

            trajectoryPreview.Show(
                heldBody.position,
                cameraTransform.forward,
                force,
                config.UpwardThrowForce,
                heldBody.mass,
                balloon,
                ignoreMask);
        }

        private void CancelCharge()
        {
            trajectoryPreview?.Hide();
            if (!isCharging)
                return;

            isCharging = false;
            chargeTimer = 0f;
            OnChargeEnded?.Invoke();
        }

        private void HandleEscapeRequested() => Drop(false);

        private void Drop(bool activateAbility = true)
        {
            if (playerCollider != null && heldCollider != null)
                Physics.IgnoreCollision(playerCollider, heldCollider, false);

            if (heldBody != null)
            {
                heldBody.useGravity = true;
                heldBody.linearDamping = previousLinearDamping;
                heldBody.angularDamping = previousAngularDamping;
                heldBody.freezeRotation = previousFreezeRotation;
            }

            SheepObject releasedSheep = heldSheep;
            heldBody = null;
            heldCollider = null;
            heldSheep = null;

            if (releasedSheep != null)
                releasedSheep.OnEscapeRequested -= HandleEscapeRequested;

            releasedSheep?.NotifyReleased(false, activateAbility, teamIndex);
        }

        private void OnDrawGizmosSelected()
        {
            if (cameraTransform != null)
            {
                float distance = config != null ? config.GrabDistance : 3f;
                float radius = config != null ? config.GrabRadius : 0.25f;
                Vector3 origin = cameraTransform.position;
                Vector3 end = origin + cameraTransform.forward * distance;

                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(origin, end);
                Gizmos.DrawWireSphere(end, radius);
            }

            if (holdPoint != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(holdPoint.position, 0.2f);
            }
        }
    }
}
