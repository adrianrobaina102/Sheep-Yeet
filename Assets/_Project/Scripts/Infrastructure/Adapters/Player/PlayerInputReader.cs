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
        public bool IsDropThrowHeld => Keyboard.current != null && Keyboard.current[dropThrowKey].isPressed;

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
            return Keyboard.current != null && Keyboard.current[grabKey].wasPressedThisFrame;
        }

        public bool ConsumeDropThrowReleased()
        {
            return Keyboard.current != null && Keyboard.current[dropThrowKey].wasReleasedThisFrame;
        }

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
