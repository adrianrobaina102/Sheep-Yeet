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
        private InputAction interactAction;
        private bool jumpQueued;
        private bool interactQueued;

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
            interactAction = playerMap.FindAction("Interact", true);
        }

        private void OnEnable()
        {
            if (moveAction == null || lookAction == null || jumpAction == null || interactAction == null)
                return;

            moveAction.Enable();
            lookAction.Enable();
            jumpAction.Enable();
            interactAction.Enable();
            jumpAction.performed += OnJumpPerformed;
            interactAction.started += OnInteractStarted;
        }

        private void OnDisable()
        {
            if (moveAction == null || lookAction == null || jumpAction == null || interactAction == null)
                return;

            jumpAction.performed -= OnJumpPerformed;
            interactAction.started -= OnInteractStarted;
            moveAction.Disable();
            lookAction.Disable();
            jumpAction.Disable();
            interactAction.Disable();
        }

        public bool ConsumeJumpPressed()
        {
            if (!jumpQueued)
                return false;

            jumpQueued = false;
            return true;
        }

        public bool ConsumeInteractPressed()
        {
            if (!interactQueued)
                return false;

            interactQueued = false;
            return true;
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            jumpQueued = true;
        }

        private void OnInteractStarted(InputAction.CallbackContext context)
        {
            interactQueued = true;
        }
    }
}
