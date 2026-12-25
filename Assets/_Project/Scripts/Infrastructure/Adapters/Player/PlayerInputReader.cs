using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Model;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;

        private readonly List<InputAction> actions = new List<InputAction>();
        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction jumpAction;
        private Key grabKey = Key.E;
        private Key dropThrowKey = Key.Q;
        private string attackBinding = UserSettings.DefaultAttackKey;
        private bool jumpQueued;

        public Vector2 MoveInput => moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 LookInput => lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
        public bool IsLookFromGamepad => lookAction != null && lookAction.activeControl?.device is Gamepad;
        public bool IsDropThrowHeld => IsKeyHeld(dropThrowKey) || IsGamepadDropThrowHeld();
        public bool IsAttackHeld => IsBindingHeld(attackBinding) || IsGamepadAttackHeld();

        private void Awake()
        {
            if (inputActions == null)
                return;

            InputActionMap playerMap = inputActions.FindActionMap("Player", true);
            moveAction = RegisterAction(playerMap, "Move");
            lookAction = RegisterAction(playerMap, "Look");
            jumpAction = RegisterAction(playerMap, "Jump");
        }

        private void OnEnable()
        {
            SetActionsEnabled(true);
            if (jumpAction != null)
                jumpAction.performed += OnJumpPerformed;
        }

        private void OnDisable()
        {
            if (jumpAction != null)
                jumpAction.performed -= OnJumpPerformed;
            SetActionsEnabled(false);
        }

        public void ApplyKeyBindings(UserSettings settings)
        {
            grabKey = ParseKey(settings.GrabKey, Key.E);
            dropThrowKey = ParseKey(settings.DropThrowKey, Key.Q);
            attackBinding = string.IsNullOrWhiteSpace(settings.AttackKey) ? UserSettings.DefaultAttackKey : settings.AttackKey;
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
            return WasKeyPressed(grabKey) || WasGamepadInteractPressed();
        }

        public bool ConsumeDropThrowReleased()
        {
            return WasKeyReleased(dropThrowKey) || WasGamepadDropThrowReleased();
        }

        public bool ConsumeAttackPressed()
        {
            bool pc = WasBindingPressed(attackBinding);
            bool gamepad = Gamepad.current != null && Gamepad.current.rightShoulder.wasPressedThisFrame;
            return pc || gamepad;
        }

        public bool ConsumeAttackReleased()
        {
            bool pc = WasBindingReleased(attackBinding);
            bool gamepad = Gamepad.current != null && Gamepad.current.rightShoulder.wasReleasedThisFrame;
            return pc || gamepad;
        }

        private static bool IsBindingHeld(string binding)
        {
            ButtonControl mouseBtn = GetMouseButton(binding);
            if (mouseBtn != null)
                return mouseBtn.isPressed;

            return IsKeyHeld(ParseKey(binding, Key.None));
        }

        private static bool WasBindingPressed(string binding)
        {
            ButtonControl mouseBtn = GetMouseButton(binding);
            if (mouseBtn != null)
                return mouseBtn.wasPressedThisFrame;

            return WasKeyPressed(ParseKey(binding, Key.None));
        }

        private static bool WasBindingReleased(string binding)
        {
            ButtonControl mouseBtn = GetMouseButton(binding);
            if (mouseBtn != null)
                return mouseBtn.wasReleasedThisFrame;

            return WasKeyReleased(ParseKey(binding, Key.None));
        }

        private static ButtonControl GetMouseButton(string binding)
        {
            if (Mouse.current == null || string.IsNullOrWhiteSpace(binding))
                return null;

            if (string.Equals(binding, "Mouse0", StringComparison.OrdinalIgnoreCase))
                return Mouse.current.leftButton;
            if (string.Equals(binding, "Mouse1", StringComparison.OrdinalIgnoreCase))
                return Mouse.current.rightButton;
            if (string.Equals(binding, "Mouse2", StringComparison.OrdinalIgnoreCase))
                return Mouse.current.middleButton;

            return null;
        }

        private static bool IsGamepadAttackHeld() => Gamepad.current != null && Gamepad.current.rightShoulder.isPressed;

        private static bool IsKeyHeld(Key key) => key != Key.None && Keyboard.current != null && Keyboard.current[key].isPressed;

        private static bool WasKeyPressed(Key key) => key != Key.None && Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;

        private static bool WasKeyReleased(Key key) => key != Key.None && Keyboard.current != null && Keyboard.current[key].wasReleasedThisFrame;

        // Fixed Xbox gamepad bindings (rebinding applies to keyboard only for now)
        private static bool WasGamepadInteractPressed() => Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame;

        private static bool IsGamepadDropThrowHeld() => Gamepad.current != null && Gamepad.current.rightTrigger.isPressed;

        private static bool WasGamepadDropThrowReleased() => Gamepad.current != null && Gamepad.current.rightTrigger.wasReleasedThisFrame;

        private static Key ParseKey(string keyName, Key fallback)
        {
            return Enum.TryParse(keyName, true, out Key parsed) && parsed != Key.None ? parsed : fallback;
        }

        private InputAction RegisterAction(InputActionMap map, string actionName)
        {
            InputAction action = map.FindAction(actionName, true);
            actions.Add(action);
            return action;
        }

        private void SetActionsEnabled(bool enabled)
        {
            for (int i = 0; i < actions.Count; i++)
            {
                if (enabled)
                    actions[i].Enable();
                else
                    actions[i].Disable();
            }
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            jumpQueued = true;
        }
    }
}
