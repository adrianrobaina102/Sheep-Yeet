using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        private Rigidbody rb;
        private SO_PlayerMovement config;
        private PlayerInputReader input;
        private float knockbackTimer;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        public void Initialize(SO_PlayerMovement config, PlayerInputReader input)
        {
            this.config = config;
            this.input = input;
        }

        public void ApplyKnockback(float duration)
        {
            knockbackTimer = Mathf.Max(knockbackTimer, duration);
        }

        private void FixedUpdate()
        {
            if (config == null || input == null)
                return;

            if (knockbackTimer > 0f)
            {
                knockbackTimer -= Time.fixedDeltaTime;
                return;
            }

            Vector3 moveDirection = GetMoveDirection(input.MoveInput);
            ApplyHorizontalMovement(moveDirection);
        }

        private Vector3 GetMoveDirection(Vector2 rawInput)
        {
            Vector3 direction = transform.right * rawInput.x + transform.forward * rawInput.y;
            direction.y = 0f;

            if (direction.sqrMagnitude > 1f)
                direction.Normalize();

            return direction;
        }

        private void ApplyHorizontalMovement(Vector3 moveDirection)
        {
            Vector3 targetVelocity = moveDirection * config.MoveSpeed;
            float rate = moveDirection.sqrMagnitude > 0.001f ? config.Acceleration : config.Deceleration;

            Vector3 currentHorizontal = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            Vector3 nextHorizontal = Vector3.MoveTowards(currentHorizontal, targetVelocity, rate * Time.fixedDeltaTime);

            rb.linearVelocity = new Vector3(nextHorizontal.x, rb.linearVelocity.y, nextHorizontal.z);
        }
    }
}
