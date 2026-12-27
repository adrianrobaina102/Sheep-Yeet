using SheepYeet.Infrastructure.Common;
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

        public bool IsGrounded =>
            config != null && GroundChecker.IsGrounded(groundCheck, transform, groundCheckRadius, groundLayer);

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

            if (!input.ConsumeJumpPressed() || !GroundChecker.IsGrounded(groundCheck, transform, groundCheckRadius, groundLayer))
                return;

            rb.AddForce(Vector3.up * config.JumpForce, ForceMode.Impulse);
        }
    }
}
