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

        private Collider playerCollider;
        private SO_PlayerGrab config;
        private PlayerInputReader input;
        private PlayerMelee playerMelee;
        private Rigidbody heldBody;
        private Collider heldCollider;
        private SheepObject heldSheep;
        private float previousLinearDamping;
        private float previousAngularDamping;
        private bool previousFreezeRotation;
        private bool isCharging;
        private float chargeTimer;

        public event Action<float> OnChargeChanged;
        public event Action OnChargeEnded;

        private void Awake()
        {
            playerCollider = GetComponent<Collider>();
        }

        public void Initialize(SO_PlayerGrab config, PlayerInputReader input, PlayerMelee playerMelee = null)
        {
            this.config = config;
            this.input = input;
            this.playerMelee = playerMelee;
        }

        private void Update()
        {
            if (config == null || input == null)
                return;

            if (heldBody == null)
            {
                if (isCharging)
                    CancelCharge();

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
                Drop();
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
                OnChargeChanged?.Invoke(Mathf.PingPong(chargeTimer, 1f));
                return;
            }

            if (isCharging && input.ConsumeDropThrowReleased())
            {
                float charge01 = Mathf.PingPong(chargeTimer, 1f);
                CancelCharge();
                Throw(charge01);
            }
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
                Drop();
        }

        private void TryGrab()
        {
            if (cameraTransform == null || !TryFindGrabbable(out RaycastHit hit))
                return;

            MeleeWeaponObject weapon = hit.collider.GetComponentInParent<MeleeWeaponObject>();
            if (weapon != null && playerMelee != null)
            {
                playerMelee.Equip(weapon);
                return;
            }

            if (playerMelee != null && playerMelee.HasWeapon)
                playerMelee.DropWeapon();

            Rigidbody target = hit.rigidbody;
            if (target == null || target.isKinematic)
                return;

            heldBody = target;
            heldCollider = hit.collider;
            heldSheep = target.GetComponent<SheepObject>();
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
                heldSheep.OnEscapeRequested += Drop;
                heldSheep.NotifyGrabbed();
            }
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
            Drop();

            if (cameraTransform == null)
                return;

            float force = Mathf.Lerp(config.MinThrowForce, config.MaxThrowForce, charge01);
            Vector3 impulse = cameraTransform.forward * force + Vector3.up * config.UpwardThrowForce;
            bodyToThrow.AddForce(impulse, ForceMode.Impulse);
        }

        private void CancelCharge()
        {
            if (!isCharging)
                return;

            isCharging = false;
            chargeTimer = 0f;
            OnChargeEnded?.Invoke();
        }

        private void Drop()
        {
            if (playerCollider != null && heldCollider != null)
                Physics.IgnoreCollision(playerCollider, heldCollider, false);

            heldBody.useGravity = true;
            heldBody.linearDamping = previousLinearDamping;
            heldBody.angularDamping = previousAngularDamping;
            heldBody.freezeRotation = previousFreezeRotation;

            SheepObject releasedSheep = heldSheep;
            heldBody = null;
            heldCollider = null;
            heldSheep = null;

            if (releasedSheep != null)
                releasedSheep.OnEscapeRequested -= Drop;

            releasedSheep?.NotifyReleased();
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
