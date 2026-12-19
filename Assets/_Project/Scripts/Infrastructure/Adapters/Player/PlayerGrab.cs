using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerGrab : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform holdPoint;

        private SO_PlayerGrab config;
        private PlayerInputReader input;
        private Rigidbody heldBody;
        private float previousLinearDamping;
        private float previousAngularDamping;

        public void Initialize(SO_PlayerGrab config, PlayerInputReader input)
        {
            this.config = config;
            this.input = input;
        }

        private void Update()
        {
            if (config == null || input == null)
                return;

            if (!input.ConsumeInteractPressed())
                return;

            if (heldBody != null)
                Drop();
            else
                TryGrab();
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
            if (heldBody != null)
                Drop();
        }

        private void TryGrab()
        {
            if (cameraTransform == null)
                return;

            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, config.GrabDistance, config.GrabbableLayer, QueryTriggerInteraction.Ignore))
                return;

            Rigidbody target = hit.rigidbody;
            if (target == null || target.isKinematic)
                return;

            heldBody = target;
            previousLinearDamping = heldBody.linearDamping;
            previousAngularDamping = heldBody.angularDamping;

            heldBody.useGravity = false;
            heldBody.linearDamping = 10f;
            heldBody.angularDamping = 10f;
        }

        private void Drop()
        {
            heldBody.useGravity = true;
            heldBody.linearDamping = previousLinearDamping;
            heldBody.angularDamping = previousAngularDamping;
            heldBody = null;
        }
    }
}
