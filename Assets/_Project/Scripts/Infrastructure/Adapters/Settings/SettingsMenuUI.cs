using System;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Settings;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Adapters.Settings
{
    public sealed class SettingsMenuUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Text sensitivityValueText;
        [SerializeField] private Toggle invertYToggle;
        [SerializeField] private Button resetButton;

        private SaveSettingsOperation saveOperation;
        private UserSettings currentSettings;
        private UserSettings defaultSettings;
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

            UpdateSensitivityLabel(initialSettings.Sensitivity);

            if (invertYToggle != null)
            {
                invertYToggle.SetIsOnWithoutNotify(initialSettings.InvertY);
                invertYToggle.onValueChanged.AddListener(OnInvertYChanged);
            }

            if (resetButton != null)
                resetButton.onClick.AddListener(OnResetClicked);

            SetMenuOpen(false);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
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
        }

        private void OnResetClicked()
        {
            UpdateAndSave(defaultSettings);

            if (sensitivitySlider != null)
                sensitivitySlider.SetValueWithoutNotify(defaultSettings.Sensitivity);

            UpdateSensitivityLabel(defaultSettings.Sensitivity);

            if (invertYToggle != null)
                invertYToggle.SetIsOnWithoutNotify(defaultSettings.InvertY);
        }

        private void OnSensitivityChanged(float value)
        {
            UpdateSensitivityLabel(value);
            UpdateAndSave(new UserSettings(value, currentSettings.InvertY));
        }

        private void UpdateSensitivityLabel(float value)
        {
            if (sensitivityValueText != null)
                sensitivityValueText.text = value.ToString("0.00");
        }

        private void OnInvertYChanged(bool invert)
        {
            UpdateAndSave(new UserSettings(currentSettings.Sensitivity, invert));
        }

        private void UpdateAndSave(UserSettings updated)
        {
            if (saveOperation == null)
                return;

            currentSettings = saveOperation.Execute(updated);
            OnSettingsChanged?.Invoke(currentSettings);
        }

        private void SetMenuOpen(bool open)
        {
            isOpen = open;

            if (menuPanel != null)
                menuPanel.SetActive(isOpen);

            Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isOpen;

            OnMenuToggled?.Invoke(isOpen);
        }
    }
}
