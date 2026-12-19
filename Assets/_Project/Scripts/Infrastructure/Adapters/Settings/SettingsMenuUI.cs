using System;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Settings;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Adapters.Settings
{
    public sealed class SettingsMenuUI : MonoBehaviour
    {
        private enum RebindTarget { None, Grab, DropThrow }

        [Header("UI")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Text sensitivityValueText;
        [SerializeField] private Toggle invertYToggle;
        [SerializeField] private Button resetButton;

        [Header("Key Bindings UI")]
        [SerializeField] private Button grabKeyButton;
        [SerializeField] private Text grabKeyText;
        [SerializeField] private Button dropThrowKeyButton;
        [SerializeField] private Text dropThrowKeyText;

        private SaveSettingsOperation saveOperation;
        private UserSettings currentSettings;
        private UserSettings defaultSettings;
        private RebindTarget rebindTarget;
        private bool isOpen;

        public event Action<UserSettings> OnSettingsChanged;
        public event Action<bool> OnMenuToggled;

        public void Initialize(UserSettings initialSettings, UserSettings defaultSettings, SaveSettingsOperation saveOperation)
        {
            currentSettings = initialSettings;
            this.defaultSettings = defaultSettings;
            this.saveOperation = saveOperation;

            if (sensitivitySlider != null)
            {
                sensitivitySlider.SetValueWithoutNotify(initialSettings.Sensitivity);
                sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
            }

            if (invertYToggle != null)
            {
                invertYToggle.SetIsOnWithoutNotify(initialSettings.InvertY);
                invertYToggle.onValueChanged.AddListener(OnInvertYChanged);
            }

            if (resetButton != null)
                resetButton.onClick.AddListener(OnResetClicked);

            if (grabKeyButton != null)
                grabKeyButton.onClick.AddListener(OnGrabKeyClicked);

            if (dropThrowKeyButton != null)
                dropThrowKeyButton.onClick.AddListener(OnDropThrowKeyClicked);

            RefreshUI(initialSettings);
            SetMenuOpen(false);
        }

        private void Update()
        {
            if (Keyboard.current == null)
                return;

            if (rebindTarget != RebindTarget.None)
            {
                HandleKeyRebind();
                return;
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                SetMenuOpen(!isOpen);
        }

        private void OnDestroy()
        {
            if (sensitivitySlider != null)
                sensitivitySlider.onValueChanged.RemoveListener(OnSensitivityChanged);

            if (invertYToggle != null)
                invertYToggle.onValueChanged.RemoveListener(OnInvertYChanged);

            if (resetButton != null)
                resetButton.onClick.RemoveListener(OnResetClicked);

            if (grabKeyButton != null)
                grabKeyButton.onClick.RemoveListener(OnGrabKeyClicked);

            if (dropThrowKeyButton != null)
                dropThrowKeyButton.onClick.RemoveListener(OnDropThrowKeyClicked);
        }

        private void OnSensitivityChanged(float value)
        {
            UpdateSensitivityLabel(value);
            UpdateAndSave(new UserSettings(value, currentSettings.InvertY, currentSettings.GrabKey, currentSettings.DropThrowKey));
        }

        private void OnInvertYChanged(bool invert)
        {
            UpdateAndSave(new UserSettings(currentSettings.Sensitivity, invert, currentSettings.GrabKey, currentSettings.DropThrowKey));
        }

        private void OnResetClicked()
        {
            rebindTarget = RebindTarget.None;
            UpdateAndSave(defaultSettings);
            RefreshUI(currentSettings);
        }

        private void OnGrabKeyClicked()
        {
            rebindTarget = RebindTarget.Grab;
            if (grabKeyText != null)
                grabKeyText.text = "...";
        }

        private void OnDropThrowKeyClicked()
        {
            rebindTarget = RebindTarget.DropThrow;
            if (dropThrowKeyText != null)
                dropThrowKeyText.text = "...";
        }

        private void HandleKeyRebind()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                rebindTarget = RebindTarget.None;
                RefreshKeyLabels(currentSettings);
                return;
            }

            foreach (KeyControl keyControl in Keyboard.current.allKeys)
            {
                if (keyControl == null || !keyControl.wasPressedThisFrame || keyControl.keyCode == Key.Escape)
                    continue;

                string keyName = keyControl.keyCode.ToString();
                UserSettings updated = rebindTarget == RebindTarget.Grab
                    ? new UserSettings(currentSettings.Sensitivity, currentSettings.InvertY, keyName, currentSettings.DropThrowKey)
                    : new UserSettings(currentSettings.Sensitivity, currentSettings.InvertY, currentSettings.GrabKey, keyName);

                rebindTarget = RebindTarget.None;
                UpdateAndSave(updated);
                RefreshKeyLabels(currentSettings);
                return;
            }
        }

        private void UpdateAndSave(UserSettings updated)
        {
            if (saveOperation == null)
                return;

            currentSettings = saveOperation.Execute(updated);
            OnSettingsChanged?.Invoke(currentSettings);
        }

        private void RefreshUI(UserSettings settings)
        {
            if (sensitivitySlider != null)
                sensitivitySlider.SetValueWithoutNotify(settings.Sensitivity);

            UpdateSensitivityLabel(settings.Sensitivity);

            if (invertYToggle != null)
                invertYToggle.SetIsOnWithoutNotify(settings.InvertY);

            RefreshKeyLabels(settings);
        }

        private void UpdateSensitivityLabel(float value)
        {
            if (sensitivityValueText != null)
                sensitivityValueText.text = value.ToString("0.00");
        }

        private void RefreshKeyLabels(UserSettings settings)
        {
            if (grabKeyText != null)
                grabKeyText.text = settings.GrabKey;

            if (dropThrowKeyText != null)
                dropThrowKeyText.text = settings.DropThrowKey;
        }

        private void SetMenuOpen(bool open)
        {
            isOpen = open;
            if (!isOpen)
                rebindTarget = RebindTarget.None;

            if (menuPanel != null)
                menuPanel.SetActive(isOpen);

            Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isOpen;

            OnMenuToggled?.Invoke(isOpen);
        }
    }
}
