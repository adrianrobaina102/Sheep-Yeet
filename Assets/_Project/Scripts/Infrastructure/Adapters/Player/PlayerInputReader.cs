using UnityEngine;
using UnityEngine.InputSystem;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;

        private InputAction moveAction;
        private InputAction jumpAction;
        private bool jumpQueued;

        public Vector2 MoveInput => moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;

        private void Awake()
        {
            if (inputActions == null)
                return;

            InputActionMap playerMap = inputActions.FindActionMap("Player", true);
            moveAction = playerMap.FindAction("Move", true);
            jumpAction = playerMap.FindAction("Jump", true);
        }

        private void OnEnable()
        {
            if (moveAction == null || jumpAction == null)
                return;

            moveAction.Enable();
            jumpAction.Enable();
            jumpAction.performed += OnJumpPerformed;
        }

        private void OnDisable()
        {
            if (moveAction == null || jumpAction == null)
                return;

            jumpAction.performed -= OnJumpPerformed;
            moveAction.Disable();
            jumpAction.Disable();
        }

        public bool ConsumeJumpPressed()
        {
            if (!jumpQueued)
                return false;

            jumpQueued = false;
            return true;
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            jumpQueued = true;
        }
    }
}
