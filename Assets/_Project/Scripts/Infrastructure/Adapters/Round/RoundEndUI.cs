using SheepYeet.Architecture.Model;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Adapters.Round
{
    public sealed class RoundEndUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_Text summaryText;
        [SerializeField] private Button restartButton;
        [SerializeField] private string summaryFormat = "¡Tiempo! Puntos: {0} ({1} ovejas)";

        private void Awake()
        {
            Hide();
            if (restartButton != null)
                restartButton.onClick.AddListener(RestartScene);
        }

        private void OnDestroy()
        {
            if (restartButton != null)
                restartButton.onClick.RemoveListener(RestartScene);
        }

        public void Show(ScoreState finalScore)
        {
            if (panelRoot != null)
                panelRoot.SetActive(true);

            if (summaryText != null)
                summaryText.text = string.Format(summaryFormat, finalScore.TotalScore, finalScore.DeliveredCount);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (restartButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
            }
        }

        public void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        private static void RestartScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
