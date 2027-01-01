using System;
using SheepYeet.Infrastructure.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Adapters.Settings
{
    /// <summary>
    /// Controls the Escape pause menu, time freezing, cursor lock, and navigation to Settings, MainMenu, or Quit.
    /// </summary>
    public sealed class PauseMenuUI : MonoBehaviour
    {
        private static readonly Color RestartButtonColor = new Color(0.20f, 0.58f, 0.36f, 1f);
        private static readonly Color MainMenuButtonColor = new Color(0.25f, 0.36f, 0.58f, 1f);
        private static readonly Color QuitButtonColor = new Color(0.86f, 0.28f, 0.28f, 1f);

        [Header("UI")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        [Header("Submenus")]
        [SerializeField] private SettingsMenuUI settingsMenu;

        private Button restartButton;
        private Button mainMenuButton;
        private bool isPaused;
        private bool canPause = true;

        public event Action<bool> OnPauseToggled;

        private void Awake()
        {
            EnsureNavigationButtons();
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
            if (!canPause)
                return;

            if (settingsMenu != null && settingsMenu.IsOpen)
            {
                HandleSettingsNavigation();
                return;
            }

            if (WasPausePressed())
            {
                SetPaused(!isPaused);
                return;
            }

            if (!isPaused)
                return;

            if (WasBackPressed())
            {
                SetPaused(false);
                return;
            }

            EnsureSelection(resumeButton != null ? resumeButton.gameObject : null);
        }

        public void SetCanPause(bool allowed)
        {
            canPause = allowed;
            if (!canPause && isPaused)
            {
                isPaused = false;
                Time.timeScale = 1f;
                if (pausePanel != null)
                    pausePanel.SetActive(false);
                settingsMenu?.SetMenuOpen(false);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        public void Resume() => SetPaused(false);

        private void EnsureNavigationButtons()
        {
            if (pausePanel == null)
                return;

            Button template = settingsButton != null ? settingsButton : quitButton;
            if (template != null && restartButton == null)
                restartButton = SceneNavigationUtility.CloneButton(template, "PauseRestartButton", "Reintentar", RestartButtonColor, RestartMatch);

            if (template != null && mainMenuButton == null)
                mainMenuButton = SceneNavigationUtility.CloneButton(template, "PauseMainMenuButton", "Menú Principal", MainMenuButtonColor, GoToMainMenu);

            if (quitButton != null)
            {
                SceneNavigationUtility.SetButtonLabel(quitButton, "Salir del juego");
                if (quitButton.targetGraphic != null)
                    quitButton.targetGraphic.color = QuitButtonColor;
            }

            LayoutPausePanel();
        }

        private void LayoutPausePanel()
        {
            RectTransform panelRect = pausePanel.GetComponent<RectTransform>();
            if (panelRect != null)
                panelRect.sizeDelta = new Vector2(360f, 430f);

            Transform title = pausePanel.transform.Find("PauseTitle");
            if (title is RectTransform titleRect)
                titleRect.anchoredPosition = new Vector2(0f, 165f);

            PositionButton(resumeButton, 100f);
            PositionButton(restartButton, 42f);
            PositionButton(settingsButton, -16f);
            PositionButton(mainMenuButton, -74f);
            PositionButton(quitButton, -132f);
        }

        private static void PositionButton(Button button, float yPos)
        {
            if (button == null)
                return;

            RectTransform rect = button.GetComponent<RectTransform>();
            if (rect == null)
                return;

            rect.anchoredPosition = new Vector2(0f, yPos);
            rect.sizeDelta = new Vector2(250f, 44f);
        }

        private void BindButtons()
        {
            if (resumeButton != null)
                resumeButton.onClick.AddListener(Resume);

            if (settingsButton != null)
                settingsButton.onClick.AddListener(OpenSettings);

            if (quitButton != null)
                quitButton.onClick.AddListener(SceneNavigationUtility.QuitApplication);
        }

        private void UnbindButtons()
        {
            if (resumeButton != null)
                resumeButton.onClick.RemoveListener(Resume);

            if (restartButton != null)
                restartButton.onClick.RemoveListener(RestartMatch);

            if (settingsButton != null)
                settingsButton.onClick.RemoveListener(OpenSettings);

            if (mainMenuButton != null)
                mainMenuButton.onClick.RemoveListener(GoToMainMenu);

            if (quitButton != null)
                quitButton.onClick.RemoveListener(SceneNavigationUtility.QuitApplication);
        }

        private static void RestartMatch() => SceneNavigationUtility.ReloadActiveScene();

        private void GoToMainMenu() => SceneNavigationUtility.LoadScene(mainMenuSceneName);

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

            if (isPaused)
                SelectObject(settingsButton != null ? settingsButton.gameObject : null);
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
            SelectObject(isPaused && resumeButton != null ? resumeButton.gameObject : null);

            OnPauseToggled?.Invoke(isPaused);
        }

        private void HandleSettingsNavigation()
        {
            if (settingsMenu.WasRebindingThisFrame)
                return;

            if (WasPausePressed() || WasBackPressed())
            {
                CloseSettingsToPause();
                return;
            }

            EnsureSelection(settingsMenu.DefaultSelectable);
        }

        private static bool WasPausePressed()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                return true;

            for (int i = 0; i < Gamepad.all.Count; i++)
            {
                if (Gamepad.all[i].startButton.wasPressedThisFrame)
                    return true;
            }

            return false;
        }

        private static bool WasBackPressed()
        {
            for (int i = 0; i < Gamepad.all.Count; i++)
            {
                if (Gamepad.all[i].buttonEast.wasPressedThisFrame)
                    return true;
            }

            return false;
        }

        private static void EnsureSelection(GameObject fallback)
        {
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null && fallback != null)
                SelectObject(fallback);
        }

        private static void SelectObject(GameObject target)
        {
            if (EventSystem.current == null)
                return;

            EventSystem.current.SetSelectedGameObject(null);
            if (target != null)
                EventSystem.current.SetSelectedGameObject(target);
        }
    }
}
