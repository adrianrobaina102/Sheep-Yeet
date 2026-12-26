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

        private void Update()
        {
            if (panelRoot == null || !panelRoot.activeSelf || restartButton == null || EventSystem.current == null)
                return;

            if (EventSystem.current.currentSelectedGameObject == null)
                EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
        }

        public void Show(ScoreState finalScore)
        {
            if (panelRoot != null)
                panelRoot.SetActive(true);

            if (summaryText != null)
                summaryText.text = string.Format(summaryFormat, finalScore.TotalScore, finalScore.DeliveredCount);

            EnableCursorAndFocus();
        }

        public void ShowVersus(ScoreState p1Score, ScoreState p2Score, VersusResult result)
        {
            if (panelRoot != null)
                panelRoot.SetActive(true);

            if (summaryText != null)
            {
                string title = result == VersusResult.Player1Wins
                    ? "¡Gana Jugador 1!"
                    : (result == VersusResult.Player2Wins ? "¡Gana Jugador 2!" : "¡Empate!");
                summaryText.text = $"{title}\nJ1: {p1Score.TotalScore} pts ({p1Score.DeliveredCount})  |  J2: {p2Score.TotalScore} pts ({p2Score.DeliveredCount})";
            }

            EnableCursorAndFocus();
        }

        private void EnableCursorAndFocus()
        {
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
