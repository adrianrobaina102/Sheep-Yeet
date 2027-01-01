using System;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Settings;
using SheepYeet.Infrastructure.Config;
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
        private enum RebindTarget { None, Grab, DropThrow, Attack }

        private static readonly Color ActiveTabColor = new Color(0.25f, 0.55f, 0.85f, 1f);
        private static readonly Color InactiveTabColor = new Color(0.28f, 0.30f, 0.35f, 1f);
        private static readonly Color ConnectedColor = new Color(0.35f, 0.90f, 0.45f, 1f);
        private static readonly Color DisconnectedColor = new Color(0.95f, 0.45f, 0.35f, 1f);

        [Header("UI")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Text sensitivityValueText;
        [SerializeField] private Toggle invertYToggle;
        [SerializeField] private Toggle minimalHudToggle;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Text volumeValueText;
        [SerializeField] private Button resetButton;

        [Header("Key Bindings UI")]
        [SerializeField] private Button grabKeyButton;
        [SerializeField] private Text grabKeyText;
        [SerializeField] private Button dropThrowKeyButton;
        [SerializeField] private Text dropThrowKeyText;
        [SerializeField] private Button attackKeyButton;
        [SerializeField] private Text attackKeyText;

        [Header("Tabs & Navigation")]
        [SerializeField] private Button pcTabButton;
        [SerializeField] private Button gamepadTabButton;
        [SerializeField] private GameObject pcSection;
        [SerializeField] private GameObject gamepadSection;
        [SerializeField] private TMP_Text gamepadStatusText;
        [SerializeField] private SO_RoundConfig roundConfig;
        [SerializeField] private Button backButton;

        private SaveSettingsOperation saveOperation;
        private UserSettings currentSettings;
        private UserSettings defaultSettings;
        private RebindTarget rebindTarget;
        private int rebindStartFrame;
        private int rebindEndFrame = -10;
        private bool isInitialized;
        private bool isOpen;

        public bool IsOpen => isOpen;
        public UserSettings CurrentSettings => currentSettings;
        public bool IsRebinding => rebindTarget != RebindTarget.None;
        public bool WasRebindingThisFrame => IsRebinding || Time.frameCount == rebindEndFrame;
        public GameObject DefaultSelectable => pcTabButton != null ? pcTabButton.gameObject : null;

        public event Action<UserSettings> OnSettingsChanged;
        public event Action<bool> OnMenuToggled;
        public event Action OnBackRequested;

        public void Initialize(UserSettings initialSettings, UserSettings defaultSettings, SaveSettingsOperation saveOperation)
        {
            currentSettings = initialSettings;
            this.defaultSettings = defaultSettings;
            this.saveOperation = saveOperation;

            if (!isInitialized)
            {
                EnsureMinimalHudToggle();
                EnsureVolumeSlider();
                BindUIEvents();
                isInitialized = true;
            }

            AudioListener.volume = initialSettings.MasterVolume;
            RefreshUI(initialSettings);
            SetMenuOpen(false);
        }

        private void Update()
        {
            if (rebindTarget == RebindTarget.None)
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

            if (volumeSlider != null)
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

            if (invertYToggle != null)
                invertYToggle.onValueChanged.AddListener(OnInvertYChanged);

            if (minimalHudToggle != null)
                minimalHudToggle.onValueChanged.AddListener(OnMinimalHudChanged);

            if (resetButton != null)
                resetButton.onClick.AddListener(OnResetClicked);

            if (grabKeyButton != null)
                grabKeyButton.onClick.AddListener(OnGrabKeyClicked);

            if (dropThrowKeyButton != null)
                dropThrowKeyButton.onClick.AddListener(OnDropThrowKeyClicked);

            if (attackKeyButton != null)
                attackKeyButton.onClick.AddListener(OnAttackKeyClicked);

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

            if (volumeSlider != null)
                volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);

            if (invertYToggle != null)
                invertYToggle.onValueChanged.RemoveListener(OnInvertYChanged);

            if (minimalHudToggle != null)
                minimalHudToggle.onValueChanged.RemoveListener(OnMinimalHudChanged);

            if (resetButton != null)
                resetButton.onClick.RemoveListener(OnResetClicked);

            if (grabKeyButton != null)
                grabKeyButton.onClick.RemoveListener(OnGrabKeyClicked);

            if (dropThrowKeyButton != null)
                dropThrowKeyButton.onClick.RemoveListener(OnDropThrowKeyClicked);

            if (attackKeyButton != null)
                attackKeyButton.onClick.RemoveListener(OnAttackKeyClicked);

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
            UpdateAndSave(new UserSettings(
                value, currentSettings.InvertY, currentSettings.GrabKey, currentSettings.DropThrowKey, currentSettings.AttackKey, currentSettings.MinimalHud, currentSettings.MasterVolume));
        }

        private void OnVolumeChanged(float value)
        {
            AudioListener.volume = Mathf.Clamp01(value);
            UpdateVolumeLabel(value);
            UpdateAndSave(new UserSettings(
                currentSettings.Sensitivity, currentSettings.InvertY, currentSettings.GrabKey, currentSettings.DropThrowKey, currentSettings.AttackKey, currentSettings.MinimalHud, value));
        }

        private void OnInvertYChanged(bool invert)
        {
            UpdateAndSave(new UserSettings(
                currentSettings.Sensitivity, invert, currentSettings.GrabKey, currentSettings.DropThrowKey, currentSettings.AttackKey, currentSettings.MinimalHud, currentSettings.MasterVolume));
        }

        private void OnMinimalHudChanged(bool minimalHud)
        {
            UpdateAndSave(new UserSettings(
                currentSettings.Sensitivity, currentSettings.InvertY, currentSettings.GrabKey, currentSettings.DropThrowKey, currentSettings.AttackKey, minimalHud, currentSettings.MasterVolume));
        }

        private void OnResetClicked()
        {
            rebindTarget = RebindTarget.None;
            UpdateAndSave(defaultSettings);
            RefreshUI(currentSettings);
        }

        private void OnGrabKeyClicked() => BeginRebind(RebindTarget.Grab, grabKeyText);

        private void OnDropThrowKeyClicked() => BeginRebind(RebindTarget.DropThrow, dropThrowKeyText);

        private void OnAttackKeyClicked() => BeginRebind(RebindTarget.Attack, attackKeyText);

        private void BeginRebind(RebindTarget target, Text label)
        {
            if (Time.frameCount <= rebindEndFrame + 1)
                return;

            rebindTarget = target;
            rebindStartFrame = Time.frameCount;
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);

            if (label != null)
                label.text = "...";
        }

        private void HandleKeyRebind()
        {
            if (WasCancelRebindPressed())
            {
                rebindTarget = RebindTarget.None;
                rebindEndFrame = Time.frameCount;
                RefreshKeyLabels(currentSettings);
                return;
            }

            if (Time.frameCount == rebindStartFrame)
                return;

            string boundMouse = TryReadPressedMouseButton();
            if (boundMouse != null)
            {
                ApplyRebind(boundMouse);
                return;
            }

            if (Keyboard.current == null)
                return;

            foreach (KeyControl keyControl in Keyboard.current.allKeys)
            {
                if (keyControl == null || !keyControl.wasPressedThisFrame || keyControl.keyCode == Key.Escape)
                    continue;

                ApplyRebind(keyControl.keyCode.ToString());
                return;
            }
        }

        private static bool WasCancelRebindPressed()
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

        private static string TryReadPressedMouseButton()
        {
            if (Mouse.current == null)
                return null;
            if (Mouse.current.leftButton.wasPressedThisFrame)
                return "Mouse0";
            if (Mouse.current.rightButton.wasPressedThisFrame)
                return "Mouse1";
            if (Mouse.current.middleButton.wasPressedThisFrame)
                return "Mouse2";
            return null;
        }

        private void ApplyRebind(string keyName)
        {
            string grab = rebindTarget == RebindTarget.Grab ? keyName : currentSettings.GrabKey;
            string dropThrow = rebindTarget == RebindTarget.DropThrow ? keyName : currentSettings.DropThrowKey;
            string attack = rebindTarget == RebindTarget.Attack ? keyName : currentSettings.AttackKey;

            rebindTarget = RebindTarget.None;
            rebindEndFrame = Time.frameCount;
            UpdateAndSave(new UserSettings(currentSettings.Sensitivity, currentSettings.InvertY, grab, dropThrow, attack, currentSettings.MinimalHud, currentSettings.MasterVolume));
            RefreshKeyLabels(currentSettings);
        }

        private void UpdateAndSave(UserSettings updated)
        {
            if (saveOperation == null)
                return;

            currentSettings = saveOperation.Execute(updated);
            AudioListener.volume = currentSettings.MasterVolume;
            OnSettingsChanged?.Invoke(currentSettings);
        }

        private void RefreshUI(UserSettings settings)
        {
            if (sensitivitySlider != null)
                sensitivitySlider.SetValueWithoutNotify(settings.Sensitivity);

            UpdateSensitivityLabel(settings.Sensitivity);

            if (invertYToggle != null)
                invertYToggle.SetIsOnWithoutNotify(settings.InvertY);

            if (minimalHudToggle != null)
                minimalHudToggle.SetIsOnWithoutNotify(settings.MinimalHud);

            if (volumeSlider != null)
                volumeSlider.SetValueWithoutNotify(settings.MasterVolume);

            UpdateVolumeLabel(settings.MasterVolume);
            RefreshKeyLabels(settings);
        }

        private void EnsureVolumeSlider()
        {
            if (volumeSlider != null || sensitivitySlider == null)
                return;

            Transform parent = sensitivitySlider.transform.parent;
            if (invertYToggle != null && invertYToggle.transform is RectTransform anchorRect)
                ShiftLowerRowsForVolumeSlider(parent, anchorRect.anchoredPosition.y - 45f, -36f);

            GameObject clone = Instantiate(sensitivitySlider.gameObject, parent);
            clone.name = "MasterVolumeSlider";
            if (clone.transform is RectTransform rect && invertYToggle != null && invertYToggle.transform is RectTransform targetAnchor)
                rect.anchoredPosition = new Vector2(15f, targetAnchor.anchoredPosition.y - 60f);

            volumeSlider = clone.GetComponent<Slider>();
            if (volumeSlider != null)
            {
                volumeSlider.minValue = 0f;
                volumeSlider.maxValue = 1f;
                volumeSlider.wholeNumbers = false;
                volumeSlider.onValueChanged = new Slider.SliderEvent();
            }

            CreateVolumeLabels(clone.transform);
            AdjustFooterForVolumeSlider(parent);
        }

        private void AdjustFooterForVolumeSlider(Transform pcParent)
        {
            if (backButton != null && backButton.transform.parent != pcParent && backButton.transform is RectTransform backRect)
                backRect.anchoredPosition += new Vector2(0f, -26f);

            if (menuPanel != null && menuPanel.transform is RectTransform panelRect)
                panelRect.sizeDelta += new Vector2(0f, 32f);
        }

        private void ShiftLowerRowsForVolumeSlider(Transform parent, float thresholdY, float deltaY)
        {
            if (parent == null)
                return;

            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child == sensitivitySlider.transform
                    || (invertYToggle != null && child == invertYToggle.transform)
                    || (minimalHudToggle != null && child == minimalHudToggle.transform))
                {
                    continue;
                }

                if (child is RectTransform childRect && childRect.anchoredPosition.y <= thresholdY)
                    childRect.anchoredPosition += new Vector2(0f, deltaY);
            }
        }

        private void CreateVolumeLabels(Transform sliderTransform)
        {
            Text existingTitle = sliderTransform.GetComponentInChildren<Text>(true);
            if (existingTitle != null)
            {
                existingTitle.text = "Volumen";
            }
            else
            {
                GameObject titleGo = new GameObject("VolumeTitleText", typeof(RectTransform), typeof(Text));
                titleGo.transform.SetParent(sliderTransform, false);
                RectTransform titleRect = titleGo.GetComponent<RectTransform>();
                titleRect.anchorMin = new Vector2(0f, 0.5f);
                titleRect.anchorMax = new Vector2(0f, 0.5f);
                titleRect.pivot = new Vector2(1f, 0.5f);
                titleRect.anchoredPosition = new Vector2(-8f, 0f);
                titleRect.sizeDelta = new Vector2(90f, 24f);

                Text titleText = titleGo.GetComponent<Text>();
                if (sensitivityValueText != null)
                {
                    titleText.font = sensitivityValueText.font;
                    titleText.fontSize = sensitivityValueText.fontSize;
                    titleText.color = sensitivityValueText.color;
                }
                titleText.alignment = TextAnchor.MiddleRight;
                titleText.text = "Volumen";
            }

            GameObject valueGo = new GameObject("VolumeValueText", typeof(RectTransform), typeof(Text));
            valueGo.transform.SetParent(sliderTransform, false);
            RectTransform valueRect = valueGo.GetComponent<RectTransform>();
            valueRect.anchorMin = new Vector2(1f, 0.5f);
            valueRect.anchorMax = new Vector2(1f, 0.5f);
            valueRect.pivot = new Vector2(0f, 0.5f);
            valueRect.anchoredPosition = new Vector2(10f, 0f);
            valueRect.sizeDelta = new Vector2(56f, 24f);

            volumeValueText = valueGo.GetComponent<Text>();
            if (sensitivityValueText != null)
            {
                volumeValueText.font = sensitivityValueText.font;
                volumeValueText.fontSize = sensitivityValueText.fontSize;
                volumeValueText.color = sensitivityValueText.color;
            }
            volumeValueText.alignment = TextAnchor.MiddleLeft;
        }

        private void UpdateVolumeLabel(float value)
        {
            if (volumeValueText != null)
                volumeValueText.text = $"{Mathf.RoundToInt(Mathf.Clamp01(value) * 100f)}%";
        }

        private void EnsureMinimalHudToggle()
        {
            if (minimalHudToggle != null || invertYToggle == null)
                return;

            GameObject clone = Instantiate(invertYToggle.gameObject, invertYToggle.transform.parent);
            clone.name = "MinimalHudToggle";
            if (clone.transform is RectTransform rect && invertYToggle.transform is RectTransform sourceRect)
                rect.anchoredPosition = sourceRect.anchoredPosition + new Vector2(0f, -28f);

            Text legacyLabel = clone.GetComponentInChildren<Text>(true);
            if (legacyLabel != null)
                legacyLabel.text = "HUD Mínimo";

            TMP_Text tmpLabel = clone.GetComponentInChildren<TMP_Text>(true);
            if (tmpLabel != null)
                tmpLabel.text = "HUD Mínimo";

            minimalHudToggle = clone.GetComponent<Toggle>();
            if (minimalHudToggle != null)
                minimalHudToggle.onValueChanged = new Toggle.ToggleEvent();
        }

        private void UpdateSensitivityLabel(float value)
        {
            if (sensitivityValueText != null)
                sensitivityValueText.text = value.ToString("0.00");
        }

        private void RefreshKeyLabels(UserSettings settings)
        {
            if (grabKeyText != null)
                grabKeyText.text = FormatKeyLabel(settings.GrabKey);

            if (dropThrowKeyText != null)
                dropThrowKeyText.text = FormatKeyLabel(settings.DropThrowKey);

            if (attackKeyText != null)
                attackKeyText.text = FormatKeyLabel(settings.AttackKey);
        }

        private static string FormatKeyLabel(string keyName)
        {
            if (string.Equals(keyName, "Mouse0", StringComparison.OrdinalIgnoreCase))
                return "Clic Izq";
            if (string.Equals(keyName, "Mouse1", StringComparison.OrdinalIgnoreCase))
                return "Clic Der";
            if (string.Equals(keyName, "Mouse2", StringComparison.OrdinalIgnoreCase))
                return "Clic Cen";
            return keyName;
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

            MatchMode activeMatchMode = PlayerPrefs.HasKey("SelectedMatchMode")
                ? (MatchMode)PlayerPrefs.GetInt("SelectedMatchMode")
                : (roundConfig != null ? roundConfig.MatchMode : MatchMode.SinglePlayer);

            if (activeMatchMode != MatchMode.SinglePlayer)
            {
                Vector2 size = gamepadStatusText.rectTransform.sizeDelta;
                if (size.y < 52f)
                    gamepadStatusText.rectTransform.sizeDelta = new Vector2(size.x, 52f);
                RefreshSplitScreenDeviceStatus();
                return;
            }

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

        private void RefreshSplitScreenDeviceStatus()
        {
            int padCount = Gamepad.all.Count;
            if (padCount >= 2)
            {
                gamepadStatusText.text = $"J1: Mando 1 ({Gamepad.all[0].displayName})\nJ2: Mando 2 ({Gamepad.all[1].displayName})";
                gamepadStatusText.color = ConnectedColor;
                return;
            }

            if (padCount == 1)
            {
                gamepadStatusText.text = $"J1: Teclado + Ratón\nJ2: Mando ({Gamepad.all[0].displayName})";
                gamepadStatusText.color = ConnectedColor;
                return;
            }

            gamepadStatusText.text = "J1: Teclado + Ratón\nJ2: Sin mando conectado";
            gamepadStatusText.color = DisconnectedColor;
        }

        private void RequestBack() => OnBackRequested?.Invoke();
    }
}
