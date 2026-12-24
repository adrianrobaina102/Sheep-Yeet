using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Model;
using UnityEngine;
using UnityEngine.InputSystem;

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
        private bool jumpQueued;

        public Vector2 MoveInput => moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 LookInput => lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
        public bool IsLookFromGamepad => lookAction != null && lookAction.activeControl?.device is Gamepad;
        public bool IsDropThrowHeld => IsKeyHeld(dropThrowKey) || IsGamepadDropThrowHeld();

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
            bool mouse = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            bool gamepad = Gamepad.current != null && Gamepad.current.rightShoulder.wasPressedThisFrame;
            return mouse || gamepad;
        }

        private static bool IsKeyHeld(Key key) => Keyboard.current != null && Keyboard.current[key].isPressed;

        private static bool WasKeyPressed(Key key) => Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;

        private static bool WasKeyReleased(Key key) => Keyboard.current != null && Keyboard.current[key].wasReleasedThisFrame;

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
