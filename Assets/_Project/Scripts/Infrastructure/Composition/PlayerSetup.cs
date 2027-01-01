using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Round;
using SheepYeet.Architecture.Operations.Settings;
using SheepYeet.Infrastructure.Adapters.Player;
using SheepYeet.Infrastructure.Adapters.Settings;
using SheepYeet.Infrastructure.Config;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SheepYeet.Infrastructure.Composition
{
    [DefaultExecutionOrder(150)]
    public sealed class PlayerSetup : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private SO_PlayerMovement playerConfig;
        [SerializeField] private SO_PlayerLook lookConfig;
        [SerializeField] private SO_PlayerGrab grabConfig;
        [SerializeField] private PlayerInputReader playerInput;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerJump playerJump;
        [SerializeField] private PlayerLook playerLook;
        [SerializeField] private PlayerGrab playerGrab;
        [SerializeField] private PlayerMelee playerMelee;
        [SerializeField] private PlayerAnimator playerAnimator;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private AudioListener audioListener;
        [SerializeField] private PlayerInput playerInputComponent;

        [Header("Settings")]
        [SerializeField] private PauseMenuUI pauseMenu;
        [SerializeField] private SettingsMenuUI settingsMenu;

        [Header("HUD")]
        [SerializeField] private ThrowChargeUI throwChargeUI;
        [SerializeField] private WeaponDurabilityUI weaponDurabilityUI;

        private RoundTimerOperation boundRoundTimer;
        private SettingsMenuUI boundSharedSettings;
        private PlayerCrosshairUI crosshairUI;
        private int assignedPlayerIndex;
        private int assignedTeamIndex = -1;
        private bool isSplitScreenMode;
        private bool hasStarted;

        private void OnEnable() => InputSystem.onDeviceChange += HandleDeviceChanged;

        private void OnDisable() => InputSystem.onDeviceChange -= HandleDeviceChanged;

        private void Start()
        {
            hasStarted = true;
            if (isSplitScreenMode)
                ConfigureInputDevice();
        }

        private void Awake()
        {
            playerMovement.Initialize(playerConfig, playerInput);
            playerJump.Initialize(playerConfig, playerInput);
            playerLook.Initialize(lookConfig, playerInput);
            int playerIndex = settingsMenu != null ? 0 : 1;
            int resolvedTeam = assignedTeamIndex >= 0 ? assignedTeamIndex : playerIndex;
            if (playerGrab != null)
            {
                playerGrab.Initialize(grabConfig, playerInput, playerMelee, playerIndex);
                playerGrab.SetTeamIndex(resolvedTeam);
                if (throwChargeUI != null)
                {
                    playerGrab.OnChargeChanged += throwChargeUI.ShowCharge;
                    playerGrab.OnChargeEnded += throwChargeUI.Hide;
                }
            }

            if (playerMelee != null)
            {
                playerMelee.Initialize(playerInput, cameraTransform, playerIndex);
                playerMelee.SetTeamIndex(resolvedTeam);
                if (throwChargeUI != null)
                {
                    playerMelee.OnChargeChanged += throwChargeUI.ShowCharge;
                    playerMelee.OnChargeEnded += throwChargeUI.Hide;
                }
                if (weaponDurabilityUI != null)
                {
                    playerMelee.OnWeaponStatusChanged += weaponDurabilityUI.Show;
                    playerMelee.OnWeaponCleared += weaponDurabilityUI.Hide;
                }
            }

            if (playerAnimator != null)
            {
                int headLayer = LayerMask.NameToLayer(settingsMenu != null ? "P1Head" : "P2Head");
                playerAnimator.Initialize(playerCamera, headLayer, playerIndex);
            }

            JsonSettingsRepository repository = new JsonSettingsRepository();
            LoadSettingsOperation loadSettings = new LoadSettingsOperation(repository);
            SaveSettingsOperation saveSettings = new SaveSettingsOperation(repository);

            UserSettings defaults = new UserSettings(lookConfig.Sensitivity, false);
            UserSettings currentSettings = loadSettings.Execute(defaults);
            playerLook.ApplySettings(currentSettings);
            playerInput.ApplyKeyBindings(currentSettings);
            weaponDurabilityUI?.SetMinimalHud(currentSettings.MinimalHud);
            InitializeCrosshair(playerIndex, currentSettings);

            if (settingsMenu != null)
            {
                settingsMenu.Initialize(currentSettings, defaults, saveSettings);
                settingsMenu.OnSettingsChanged += OnSettingsChanged;
                if (pauseMenu == null)
                    settingsMenu.OnMenuToggled += OnSettingsMenuToggled;
            }

            if (pauseMenu != null)
                pauseMenu.OnPauseToggled += OnSettingsMenuToggled;
        }

        private void OnDestroy()
        {
            if (settingsMenu != null)
            {
                settingsMenu.OnSettingsChanged -= OnSettingsChanged;
                settingsMenu.OnMenuToggled -= OnSettingsMenuToggled;
            }

            if (boundSharedSettings != null)
                boundSharedSettings.OnSettingsChanged -= OnSettingsChanged;

            if (pauseMenu != null)
                pauseMenu.OnPauseToggled -= OnSettingsMenuToggled;

            if (playerGrab != null && throwChargeUI != null)
            {
                playerGrab.OnChargeChanged -= throwChargeUI.ShowCharge;
                playerGrab.OnChargeEnded -= throwChargeUI.Hide;
            }

            if (playerMelee != null && throwChargeUI != null)
            {
                playerMelee.OnChargeChanged -= throwChargeUI.ShowCharge;
                playerMelee.OnChargeEnded -= throwChargeUI.Hide;
            }

            if (playerMelee != null && weaponDurabilityUI != null)
            {
                playerMelee.OnWeaponStatusChanged -= weaponDurabilityUI.Show;
                playerMelee.OnWeaponCleared -= weaponDurabilityUI.Hide;
            }

            if (boundRoundTimer != null)
                boundRoundTimer.OnRoundEnded -= HandleRoundEnded;
        }

        public SettingsMenuUI SettingsMenu => settingsMenu;

        public void SetInfiniteWeaponDurability(bool infinite) => playerMelee?.SetInfiniteDurability(infinite);

        public void ApplyUserSettings(UserSettings settings) => OnSettingsChanged(settings);

        public void BindSharedSettings(SettingsMenuUI sharedSettings)
        {
            if (sharedSettings == null || sharedSettings == settingsMenu)
                return;

            if (boundSharedSettings != null)
                boundSharedSettings.OnSettingsChanged -= OnSettingsChanged;

            boundSharedSettings = sharedSettings;
            boundSharedSettings.OnSettingsChanged += OnSettingsChanged;
        }

        public void ConfigureSplitScreen(int playerIndex, int totalPlayers, int teamIndex = -1)
        {
            assignedPlayerIndex = playerIndex;
            assignedTeamIndex = teamIndex >= 0 ? teamIndex : playerIndex;
            isSplitScreenMode = totalPlayers > 1;
            playerGrab?.SetTeamIndex(assignedTeamIndex);
            playerMelee?.SetTeamIndex(assignedTeamIndex);

            bool isActive = playerIndex < totalPlayers;
            gameObject.SetActive(isActive);
            if (!isActive)
                return;

            if (playerCamera != null)
            {
                playerCamera.rect = !isSplitScreenMode
                    ? new Rect(0f, 0f, 1f, 1f)
                    : (playerIndex == 0 ? new Rect(0f, 0f, 0.5f, 1f) : new Rect(0.5f, 0f, 0.5f, 1f));
            }

            if (audioListener != null)
                audioListener.enabled = !isSplitScreenMode || playerIndex == 0;

            if (hasStarted)
                ConfigureInputDevice();
        }

        private void HandleDeviceChanged(InputDevice device, InputDeviceChange change)
        {
            if (!hasStarted || !isSplitScreenMode || !(device is Gamepad))
                return;

            if (change == InputDeviceChange.Added
                || change == InputDeviceChange.Removed
                || change == InputDeviceChange.Reconnected
                || change == InputDeviceChange.Disconnected)
            {
                ConfigureInputDevice();
            }
        }

        private void ConfigureInputDevice()
        {
            if (playerInputComponent == null || !gameObject.activeInHierarchy)
                return;

            playerInputComponent.neverAutoSwitchControlSchemes = isSplitScreenMode;
            if (!isSplitScreenMode)
            {
                playerInputComponent.ActivateInput();
                return;
            }

            if (!HasAssignedSplitScreenDevice())
            {
                UnpairAndDeactivateInput();
                return;
            }

            if (!playerInputComponent.user.valid)
            {
                playerInputComponent.enabled = false;
                playerInputComponent.enabled = true;
            }

            if (!playerInputComponent.user.valid)
            {
                UnpairAndDeactivateInput();
                return;
            }

            if (TryAssignSplitScreenDevice())
            {
                playerInputComponent.ActivateInput();
                return;
            }

            UnpairAndDeactivateInput();
        }

        private bool HasAssignedSplitScreenDevice()
        {
            if (Gamepad.all.Count >= 2 && assignedPlayerIndex < Gamepad.all.Count)
                return true;

            if (assignedPlayerIndex == 0 && Keyboard.current != null && Mouse.current != null)
                return true;

            return assignedPlayerIndex == 1 && Gamepad.all.Count >= 1;
        }

        private bool TryAssignSplitScreenDevice()
        {
            if (Gamepad.all.Count >= 2 && assignedPlayerIndex < Gamepad.all.Count)
            {
                playerInputComponent.SwitchCurrentControlScheme("Gamepad", Gamepad.all[assignedPlayerIndex]);
                return true;
            }

            if (assignedPlayerIndex == 0 && Keyboard.current != null && Mouse.current != null)
            {
                playerInputComponent.SwitchCurrentControlScheme("Keyboard&Mouse", Keyboard.current, Mouse.current);
                return true;
            }

            if (assignedPlayerIndex == 1 && Gamepad.all.Count >= 1)
            {
                playerInputComponent.SwitchCurrentControlScheme("Gamepad", Gamepad.all[0]);
                return true;
            }

            return false;
        }

        private void UnpairAndDeactivateInput()
        {
            if (playerInputComponent.user.valid)
                playerInputComponent.user.UnpairDevices();

            playerInputComponent.DeactivateInput();
        }

        public void BindRoundTimer(RoundTimerOperation roundTimer)
        {
            if (boundRoundTimer != null)
                boundRoundTimer.OnRoundEnded -= HandleRoundEnded;

            boundRoundTimer = roundTimer;
            if (boundRoundTimer != null)
                boundRoundTimer.OnRoundEnded += HandleRoundEnded;
        }

        private void InitializeCrosshair(int playerIndex, UserSettings settings)
        {
            Canvas canvas = ResolveHudCanvas();
            if (canvas == null)
                return;

            crosshairUI = GetComponent<PlayerCrosshairUI>();
            if (crosshairUI == null)
                crosshairUI = gameObject.AddComponent<PlayerCrosshairUI>();

            crosshairUI.Initialize(canvas.transform, playerCamera, cameraTransform, playerGrab, grabConfig, settings, playerIndex);
        }

        private Canvas ResolveHudCanvas()
        {
            Component[] anchors = { weaponDurabilityUI, throwChargeUI, settingsMenu, pauseMenu };
            for (int i = 0; i < anchors.Length; i++)
            {
                if (anchors[i] != null)
                {
                    Canvas canvas = anchors[i].GetComponentInParent<Canvas>(true);
                    if (canvas != null)
                        return canvas;
                }
            }
            return null;
        }

        private void HandleRoundEnded()
        {
            pauseMenu?.SetCanPause(false);
            throwChargeUI?.Hide();
            weaponDurabilityUI?.Hide();
            crosshairUI?.SetVisible(false);
            SetGameplayActive(false);
        }

        private void OnSettingsChanged(UserSettings settings)
        {
            playerLook.ApplySettings(settings);
            playerInput.ApplyKeyBindings(settings);
            weaponDurabilityUI?.SetMinimalHud(settings.MinimalHud);
            crosshairUI?.ApplySettings(settings);
        }

        private void OnSettingsMenuToggled(bool isOpen)
        {
            crosshairUI?.SetVisible(!isOpen);
            if (pauseMenu == null)
            {
                SetGameplayActive(!isOpen);
                return;
            }

            playerLook.enabled = !isOpen;
            playerGrab?.SetPaused(isOpen);
            if (playerMelee != null)
                playerMelee.enabled = !isOpen;
        }

        public void SetGameplayActive(bool active)
        {
            if (playerMovement != null) playerMovement.enabled = active;
            if (playerJump != null) playerJump.enabled = active;
            if (playerLook != null) playerLook.enabled = active;
            if (playerGrab != null) playerGrab.enabled = active;
            if (playerMelee != null) playerMelee.enabled = active;
            crosshairUI?.SetVisible(active);

            Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !active;
        }
    }
}
