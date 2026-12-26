using System;
using SheepYeet.Architecture.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    [DefaultExecutionOrder(100)]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private const string KeyboardGroup = "Keyboard&Mouse";

        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private InputActionAsset inputActions;

        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction jumpAction;
        private InputAction interactAction;
        private InputAction dropThrowAction;
        private InputAction attackAction;
        private bool ownsClonedAsset;
        private InputActionAsset runtimeAsset;
        private bool jumpQueued;

        public Vector2 MoveInput => moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 LookInput => lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
        public bool IsLookFromGamepad => lookAction != null && lookAction.activeControl?.device is Gamepad;
        public bool IsDropThrowHeld => dropThrowAction != null && dropThrowAction.IsPressed();
        public bool IsAttackHeld => attackAction != null && attackAction.IsPressed();

        private void Awake()
        {
            if (playerInput == null)
                playerInput = GetComponent<PlayerInput>();

            InputActionAsset source = ResolveActionAsset();
            if (source == null)
                return;

            InputActionMap playerMap = source.FindActionMap("Player", true);
            moveAction = playerMap.FindAction("Move", true);
            lookAction = playerMap.FindAction("Look", true);
            jumpAction = playerMap.FindAction("Jump", true);
            interactAction = playerMap.FindAction("Interact", true);
            dropThrowAction = playerMap.FindAction("DropThrow", true);
            attackAction = playerMap.FindAction("Attack", true);
        }

        private void OnEnable()
        {
            if (ownsClonedAsset && runtimeAsset != null)
                runtimeAsset.Enable();

            if (jumpAction != null)
                jumpAction.performed += OnJumpPerformed;
        }

        private void OnDisable()
        {
            if (jumpAction != null)
                jumpAction.performed -= OnJumpPerformed;

            if (ownsClonedAsset && runtimeAsset != null)
                runtimeAsset.Disable();
        }

        private void OnDestroy()
        {
            if (ownsClonedAsset && runtimeAsset != null)
                Destroy(runtimeAsset);
        }

        public void ApplyKeyBindings(UserSettings settings)
        {
            ApplyKeyboardOverride(interactAction, settings.GrabKey, UserSettings.DefaultGrabKey);
            ApplyKeyboardOverride(dropThrowAction, settings.DropThrowKey, UserSettings.DefaultDropThrowKey);
            ApplyKeyboardOverride(attackAction, settings.AttackKey, UserSettings.DefaultAttackKey);
        }

        public bool ConsumeJumpPressed()
        {
            if (!jumpQueued)
                return false;

            jumpQueued = false;
            return true;
        }

        public bool ConsumeInteractPressed() => interactAction != null && interactAction.WasPressedThisFrame();

        public bool ConsumeDropThrowReleased() => dropThrowAction != null && dropThrowAction.WasReleasedThisFrame();

        public bool ConsumeAttackPressed() => attackAction != null && attackAction.WasPressedThisFrame();

        public bool ConsumeAttackReleased() => attackAction != null && attackAction.WasReleasedThisFrame();

        private InputActionAsset ResolveActionAsset()
        {
            if (playerInput != null && playerInput.actions != null)
            {
                runtimeAsset = playerInput.actions;
                ownsClonedAsset = false;
                return runtimeAsset;
            }

            if (inputActions == null)
                return null;

            runtimeAsset = Instantiate(inputActions);
            ownsClonedAsset = true;
            return runtimeAsset;
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            if (Time.timeScale > 0f)
                jumpQueued = true;
        }

        private static void ApplyKeyboardOverride(InputAction action, string bindingName, string fallback)
        {
            if (action == null)
                return;

            string resolved = string.IsNullOrWhiteSpace(bindingName) ? fallback : bindingName;
            string controlPath = ToInputSystemPath(resolved);
            if (string.IsNullOrEmpty(controlPath))
                return;

            for (int i = 0; i < action.bindings.Count; i++)
            {
                if (!action.bindings[i].groups.Contains(KeyboardGroup, StringComparison.OrdinalIgnoreCase))
                    continue;

                action.ApplyBindingOverride(i, controlPath);
                return;
            }
        }

        private static string ToInputSystemPath(string keyName)
        {
            if (string.Equals(keyName, "Mouse0", StringComparison.OrdinalIgnoreCase))
                return "<Mouse>/leftButton";
            if (string.Equals(keyName, "Mouse1", StringComparison.OrdinalIgnoreCase))
                return "<Mouse>/rightButton";
            if (string.Equals(keyName, "Mouse2", StringComparison.OrdinalIgnoreCase))
                return "<Mouse>/middleButton";

            if (Enum.TryParse(keyName, true, out Key key) && key != Key.None)
            {
                string name = key.ToString();
                if (name.StartsWith("Digit", StringComparison.Ordinal) && name.Length == 6)
                    return $"<Keyboard>/{name[5]}";

                return $"<Keyboard>/{name.ToLowerInvariant()}";
            }

            return null;
        }
    }
}
