using SheepYeet.Infrastructure.Adapters.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SheepYeet.Infrastructure.Adapters.Menu
{
    public sealed class SettingsStation : MonoBehaviour
    {
        [SerializeField] private SettingsMenuUI settingsMenu;
        [SerializeField] private string screenLabel = "AJUSTES\n[Pulsa E]";

        private TextMeshPro labelComponent;
        private bool lastUsingGamepad;

        private void Awake()
        {
            CreateScreenLabel();
        }

        private void OnEnable()
        {
            if (settingsMenu != null)
                settingsMenu.OnBackRequested += HandleBackRequested;
        }

        private void OnDisable()
        {
            if (settingsMenu != null)
                settingsMenu.OnBackRequested -= HandleBackRequested;
        }

        private void Update()
        {
            UpdatePromptForActiveDevice();

            if (settingsMenu == null || !settingsMenu.IsOpen || settingsMenu.WasRebindingThisFrame)
                return;

            if (WasCancelPressed())
                HandleBackRequested();
        }

        private void UpdatePromptForActiveDevice()
        {
            if (labelComponent == null || string.IsNullOrWhiteSpace(screenLabel))
                return;

            bool usingGamepad = Gamepad.current != null
                && (Keyboard.current == null || Gamepad.current.lastUpdateTime > Keyboard.current.lastUpdateTime);
            if (usingGamepad == lastUsingGamepad)
                return;

            lastUsingGamepad = usingGamepad;
            labelComponent.text = usingGamepad
                ? screenLabel.Replace("[Pulsa E]", "[Pulsa X / Cuadrado]")
                : screenLabel;
        }

        private static bool WasCancelPressed()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                return true;

            for (int i = 0; i < Gamepad.all.Count; i++)
            {
                if (Gamepad.all[i].buttonEast.wasPressedThisFrame || Gamepad.all[i].startButton.wasPressedThisFrame)
                    return true;
            }

            return false;
        }

        public void Interact()
        {
            if (settingsMenu == null)
            {
                Debug.Log("[SettingsStation] Pulsa E detectado, pero falta asignar SettingsMenuUI en el Inspector.");
                return;
            }

            if (!settingsMenu.IsOpen)
                settingsMenu.SetMenuOpen(true);
        }

        private void HandleBackRequested()
        {
            if (settingsMenu != null && settingsMenu.IsOpen)
                settingsMenu.SetMenuOpen(false);
        }

        private void CreateScreenLabel()
        {
            if (string.IsNullOrWhiteSpace(screenLabel))
                return;

            GameObject go = new GameObject("ScreenLabel");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 0f, -0.62f);
            go.transform.localScale = new Vector3(1f / transform.localScale.x, 1f / transform.localScale.y, 1f);

            TextMeshPro label = go.AddComponent<TextMeshPro>();
            labelComponent = label;
            label.text = screenLabel;
            label.fontSize = 3.5f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.black;
        }
    }
}
