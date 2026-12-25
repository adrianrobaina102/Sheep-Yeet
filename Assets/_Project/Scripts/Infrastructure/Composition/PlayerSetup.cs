using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Round;
using SheepYeet.Architecture.Operations.Settings;
using SheepYeet.Infrastructure.Adapters.Player;
using SheepYeet.Infrastructure.Adapters.Settings;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Composition
{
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
        [SerializeField] private Transform cameraTransform;

        [Header("Settings")]
        [SerializeField] private PauseMenuUI pauseMenu;
        [SerializeField] private SettingsMenuUI settingsMenu;

        [Header("HUD")]
        [SerializeField] private ThrowChargeUI throwChargeUI;
        [SerializeField] private WeaponDurabilityUI weaponDurabilityUI;

        private RoundTimerOperation boundRoundTimer;

        private void Awake()
        {
            playerMovement.Initialize(playerConfig, playerInput);
            playerJump.Initialize(playerConfig, playerInput);
            playerLook.Initialize(lookConfig, playerInput);
            if (playerGrab != null)
            {
                playerGrab.Initialize(grabConfig, playerInput, playerMelee);
                if (throwChargeUI != null)
                {
                    playerGrab.OnChargeChanged += throwChargeUI.ShowCharge;
                    playerGrab.OnChargeEnded += throwChargeUI.Hide;
                }
            }

            if (playerMelee != null)
            {
                playerMelee.Initialize(playerInput, cameraTransform);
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

            JsonSettingsRepository repository = new JsonSettingsRepository();
            LoadSettingsOperation loadSettings = new LoadSettingsOperation(repository);
            SaveSettingsOperation saveSettings = new SaveSettingsOperation(repository);

            UserSettings defaults = new UserSettings(lookConfig.Sensitivity, false);
            UserSettings currentSettings = loadSettings.Execute(defaults);
            playerLook.ApplySettings(currentSettings);
            playerInput.ApplyKeyBindings(currentSettings);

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

        public void SetInfiniteWeaponDurability(bool infinite) => playerMelee?.SetInfiniteDurability(infinite);

        public void BindRoundTimer(RoundTimerOperation roundTimer)
        {
            if (boundRoundTimer != null)
                boundRoundTimer.OnRoundEnded -= HandleRoundEnded;

            boundRoundTimer = roundTimer;
            if (boundRoundTimer != null)
                boundRoundTimer.OnRoundEnded += HandleRoundEnded;
        }

        private void HandleRoundEnded()
        {
            pauseMenu?.SetCanPause(false);
            SetGameplayActive(false);
        }

        private void OnSettingsChanged(UserSettings settings)
        {
            playerLook.ApplySettings(settings);
            playerInput.ApplyKeyBindings(settings);
        }

        private void OnSettingsMenuToggled(bool isOpen)
        {
            playerLook.enabled = !isOpen;
            if (playerGrab != null)
                playerGrab.enabled = !isOpen;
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

            Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !active;
        }
    }
}
