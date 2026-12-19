using SheepYeet.Architecture.Model;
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

        [Header("Settings")]
        [SerializeField] private SettingsMenuUI settingsMenu;

        [Header("HUD")]
        [SerializeField] private ThrowChargeUI throwChargeUI;

        private void Awake()
        {
            playerMovement.Initialize(playerConfig, playerInput);
            playerJump.Initialize(playerConfig, playerInput);
            playerLook.Initialize(lookConfig, playerInput);
            if (playerGrab != null)
            {
                playerGrab.Initialize(grabConfig, playerInput);
                if (throwChargeUI != null)
                {
                    playerGrab.OnChargeChanged += throwChargeUI.ShowCharge;
                    playerGrab.OnChargeEnded += throwChargeUI.Hide;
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
                settingsMenu.OnMenuToggled += OnSettingsMenuToggled;
            }
        }

        private void OnDestroy()
        {
            if (settingsMenu != null)
            {
                settingsMenu.OnSettingsChanged -= OnSettingsChanged;
                settingsMenu.OnMenuToggled -= OnSettingsMenuToggled;
            }

            if (playerGrab != null && throwChargeUI != null)
            {
                playerGrab.OnChargeChanged -= throwChargeUI.ShowCharge;
                playerGrab.OnChargeEnded -= throwChargeUI.Hide;
            }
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
        }
    }
}
