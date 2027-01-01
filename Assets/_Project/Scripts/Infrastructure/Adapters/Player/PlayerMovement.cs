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
        private float knockbackImmunityTimer;
        private float lastKnockbackTime = -100f;
        private float speedMultiplier = 1f;
        private bool controlsInverted;

        public Rigidbody Body => rb;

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

        public bool ApplyKnockback(float duration, bool respectImmunity = false)
        {
            if (respectImmunity && knockbackImmunityTimer > 0f)
                return false;

            knockbackTimer = Mathf.Max(knockbackTimer, duration);
            lastKnockbackTime = Time.time;
            if (respectImmunity)
                knockbackImmunityTimer = Mathf.Max(knockbackImmunityTimer, duration + 0.8f);
            return true;
        }

        public bool WasKnockedBackRecently(float windowSeconds = 2.5f)
            => Time.time - lastKnockbackTime <= windowSeconds;

        public void SetSpeedMultiplier(float multiplier)
        {
            speedMultiplier = Mathf.Max(0.2f, multiplier);
        }

        public void SetControlsInverted(bool inverted)
        {
            controlsInverted = inverted;
        }

        private void FixedUpdate()
        {
            if (config == null || input == null)
                return;

            if (knockbackImmunityTimer > 0f)
                knockbackImmunityTimer -= Time.fixedDeltaTime;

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
            if (controlsInverted)
                rawInput = -rawInput;

            Vector3 direction = transform.right * rawInput.x + transform.forward * rawInput.y;
            direction.y = 0f;

            if (direction.sqrMagnitude > 1f)
                direction.Normalize();

            return direction;
        }

        private void ApplyHorizontalMovement(Vector3 moveDirection)
        {
            Vector3 targetVelocity = moveDirection * (config.MoveSpeed * speedMultiplier);
            float rate = moveDirection.sqrMagnitude > 0.001f ? config.Acceleration : config.Deceleration;

            Vector3 currentHorizontal = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            Vector3 nextHorizontal = Vector3.MoveTowards(currentHorizontal, targetVelocity, rate * Time.fixedDeltaTime);

            rb.linearVelocity = new Vector3(nextHorizontal.x, rb.linearVelocity.y, nextHorizontal.z);
        }
    }
}
