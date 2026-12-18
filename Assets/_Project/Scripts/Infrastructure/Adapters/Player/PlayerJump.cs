using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlayerJump : MonoBehaviour
    {
        [Header("Ground Check")]
        [SerializeField] private Transform groundCheck;
        [SerializeField, Min(0.05f)] private float groundCheckRadius = 0.25f;
        [SerializeField] private LayerMask groundLayer;

        private Rigidbody rb;
        private SO_PlayerMovement config;
        private PlayerInputReader input;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        public void Initialize(SO_PlayerMovement config, PlayerInputReader input)
        {
            this.config = config;
            this.input = input;
        }

        private void FixedUpdate()
        {
            if (config == null || input == null)
                return;

            if (!input.ConsumeJumpPressed() || !IsGrounded())
                return;

            rb.AddForce(Vector3.up * config.JumpForce, ForceMode.Impulse);
        }

        private bool IsGrounded()
        {
            Vector3 origin = groundCheck != null ? groundCheck.position : transform.position;
            return Physics.CheckSphere(origin, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);
        }
    }
}
