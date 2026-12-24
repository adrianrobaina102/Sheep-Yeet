using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Adapters.Settings
{
    /// <summary>
    /// Controls the Escape pause menu, time freezing, cursor lock, and navigation to Settings or Quit.
    /// </summary>
    public sealed class PauseMenuUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("Submenus")]
        [SerializeField] private SettingsMenuUI settingsMenu;

        private bool isPaused;
        private bool canPause = true;

        public event Action<bool> OnPauseToggled;

        private void Awake()
        {
            BindButtons();
            if (settingsMenu != null)
                settingsMenu.OnBackRequested += CloseSettingsToPause;

            SetPaused(false);
        }

        private void OnDestroy()
        {
            UnbindButtons();
            if (settingsMenu != null)
                settingsMenu.OnBackRequested -= CloseSettingsToPause;

            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (!canPause || Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
                return;

            if (settingsMenu != null && settingsMenu.IsOpen)
            {
                if (!settingsMenu.IsRebinding)
                    CloseSettingsToPause();
                return;
            }

            SetPaused(!isPaused);
        }

        public void SetCanPause(bool allowed)
        {
            canPause = allowed;
            if (!canPause && isPaused)
                SetPaused(false);
        }

        public void Resume() => SetPaused(false);

        private void BindButtons()
        {
            if (resumeButton != null)
                resumeButton.onClick.AddListener(Resume);

            if (settingsButton != null)
                settingsButton.onClick.AddListener(OpenSettings);

            if (quitButton != null)
                quitButton.onClick.AddListener(QuitGame);
        }

        private void UnbindButtons()
        {
            if (resumeButton != null)
                resumeButton.onClick.RemoveListener(Resume);

            if (settingsButton != null)
                settingsButton.onClick.RemoveListener(OpenSettings);

            if (quitButton != null)
                quitButton.onClick.RemoveListener(QuitGame);
        }

        private void OpenSettings()
        {
            if (pausePanel != null)
                pausePanel.SetActive(false);

            settingsMenu?.SetMenuOpen(true);
        }

        private void CloseSettingsToPause()
        {
            settingsMenu?.SetMenuOpen(false);
            if (pausePanel != null && isPaused)
                pausePanel.SetActive(true);
        }

        private void SetPaused(bool paused)
        {
            isPaused = paused;
            Time.timeScale = isPaused ? 0f : 1f;

            if (pausePanel != null)
                pausePanel.SetActive(isPaused);

            if (!isPaused && settingsMenu != null)
                settingsMenu.SetMenuOpen(false);

            Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isPaused;

            OnPauseToggled?.Invoke(isPaused);
        }

        private static void QuitGame()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
