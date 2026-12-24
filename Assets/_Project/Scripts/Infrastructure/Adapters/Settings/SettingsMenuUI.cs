using System;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Adapters.Settings
{
    public sealed class SettingsMenuUI : MonoBehaviour
    {
        private enum RebindTarget { None, Grab, DropThrow }

        private static readonly Color ActiveTabColor = new Color(0.25f, 0.55f, 0.85f, 1f);
        private static readonly Color InactiveTabColor = new Color(0.28f, 0.30f, 0.35f, 1f);
        private static readonly Color ConnectedColor = new Color(0.35f, 0.90f, 0.45f, 1f);
        private static readonly Color DisconnectedColor = new Color(0.95f, 0.45f, 0.35f, 1f);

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

        [Header("Tabs & Navigation")]
        [SerializeField] private Button pcTabButton;
        [SerializeField] private Button gamepadTabButton;
        [SerializeField] private GameObject pcSection;
        [SerializeField] private GameObject gamepadSection;
        [SerializeField] private TMP_Text gamepadStatusText;
        [SerializeField] private Button backButton;

        private SaveSettingsOperation saveOperation;
        private UserSettings currentSettings;
        private UserSettings defaultSettings;
        private RebindTarget rebindTarget;
        private bool isOpen;

        public bool IsOpen => isOpen;
        public bool IsRebinding => rebindTarget != RebindTarget.None;
        public GameObject DefaultSelectable => pcTabButton != null ? pcTabButton.gameObject : null;

        public event Action<UserSettings> OnSettingsChanged;
        public event Action<bool> OnMenuToggled;
        public event Action OnBackRequested;

        public void Initialize(UserSettings initialSettings, UserSettings defaultSettings, SaveSettingsOperation saveOperation)
        {
            currentSettings = initialSettings;
            this.defaultSettings = defaultSettings;
            this.saveOperation = saveOperation;

            BindUIEvents();
            RefreshUI(initialSettings);
            SetMenuOpen(false);
        }

        private void Update()
        {
            if (Keyboard.current == null || rebindTarget == RebindTarget.None)
                return;

            HandleKeyRebind();
        }

        private void OnDestroy()
        {
            UnbindUIEvents();
        }

        private void BindUIEvents()
        {
            if (sensitivitySlider != null)
                sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);

            if (invertYToggle != null)
                invertYToggle.onValueChanged.AddListener(OnInvertYChanged);

            if (resetButton != null)
                resetButton.onClick.AddListener(OnResetClicked);

            if (grabKeyButton != null)
                grabKeyButton.onClick.AddListener(OnGrabKeyClicked);

            if (dropThrowKeyButton != null)
                dropThrowKeyButton.onClick.AddListener(OnDropThrowKeyClicked);

            if (pcTabButton != null)
                pcTabButton.onClick.AddListener(ShowPcTab);

            if (gamepadTabButton != null)
                gamepadTabButton.onClick.AddListener(ShowGamepadTab);

            if (backButton != null)
                backButton.onClick.AddListener(RequestBack);

            InputSystem.onDeviceChange += OnInputDeviceChanged;
        }

        private void UnbindUIEvents()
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

            if (pcTabButton != null)
                pcTabButton.onClick.RemoveListener(ShowPcTab);

            if (gamepadTabButton != null)
                gamepadTabButton.onClick.RemoveListener(ShowGamepadTab);

            if (backButton != null)
                backButton.onClick.RemoveListener(RequestBack);

            InputSystem.onDeviceChange -= OnInputDeviceChanged;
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

        public void SetMenuOpen(bool open)
        {
            isOpen = open;
            if (!isOpen)
                rebindTarget = RebindTarget.None;
            else
                SelectTab(true);

            if (menuPanel != null)
                menuPanel.SetActive(isOpen);

            if (isOpen && EventSystem.current != null && DefaultSelectable != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(DefaultSelectable);
            }

            OnMenuToggled?.Invoke(isOpen);
        }

        private void ShowPcTab() => SelectTab(true);

        private void ShowGamepadTab() => SelectTab(false);

        private void SelectTab(bool showPc)
        {
            if (pcSection != null)
                pcSection.SetActive(showPc);

            if (gamepadSection != null)
                gamepadSection.SetActive(!showPc);

            SetTabColor(pcTabButton, showPc);
            SetTabColor(gamepadTabButton, !showPc);

            if (!showPc)
                RefreshGamepadStatus();
        }

        private static void SetTabColor(Button tabButton, bool isActive)
        {
            if (tabButton != null && tabButton.targetGraphic != null)
                tabButton.targetGraphic.color = isActive ? ActiveTabColor : InactiveTabColor;
        }

        private void OnInputDeviceChanged(InputDevice device, InputDeviceChange change)
        {
            if (isOpen && gamepadSection != null && gamepadSection.activeSelf)
                RefreshGamepadStatus();
        }

        private void RefreshGamepadStatus()
        {
            if (gamepadStatusText == null)
                return;

            Gamepad current = Gamepad.current;
            if (current != null)
            {
                gamepadStatusText.text = $"Mando conectado: {current.displayName}";
                gamepadStatusText.color = ConnectedColor;
                return;
            }

            gamepadStatusText.text = "Mando: No detectado";
            gamepadStatusText.color = DisconnectedColor;
        }

        private void RequestBack() => OnBackRequested?.Invoke();
    }
}
