using UnityEngine;
using UnityEngine.InputSystem;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;

        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction jumpAction;
        private bool jumpQueued;

        public Vector2 MoveInput => moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 LookInput => lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;

        private void Awake()
        {
            if (inputActions == null)
                return;

            InputActionMap playerMap = inputActions.FindActionMap("Player", true);
            moveAction = playerMap.FindAction("Move", true);
            lookAction = playerMap.FindAction("Look", true);
            jumpAction = playerMap.FindAction("Jump", true);
        }

        private void OnEnable()
        {
            if (moveAction == null || lookAction == null || jumpAction == null)
                return;

            moveAction.Enable();
            lookAction.Enable();
            jumpAction.Enable();
            jumpAction.performed += OnJumpPerformed;
        }

        private void OnDisable()
        {
            if (moveAction == null || lookAction == null || jumpAction == null)
                return;

            jumpAction.performed -= OnJumpPerformed;
            moveAction.Disable();
            lookAction.Disable();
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
