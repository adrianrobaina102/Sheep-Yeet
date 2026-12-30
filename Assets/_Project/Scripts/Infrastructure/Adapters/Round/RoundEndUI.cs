using System.Collections.Generic;
using System.Text;
using SheepYeet.Architecture.Domain;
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
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private string summaryFormat = "¡Tiempo! Puntos: {0} ({1} ovejas)";

        private void Awake()
        {
            Hide();
            if (restartButton != null)
                restartButton.onClick.AddListener(RestartScene);
            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(LoadMainMenu);
        }

        private void OnDestroy()
        {
            if (restartButton != null)
                restartButton.onClick.RemoveListener(RestartScene);
            if (mainMenuButton != null)
                mainMenuButton.onClick.RemoveListener(LoadMainMenu);
        }

        private void Update()
        {
            if (panelRoot == null || !panelRoot.activeSelf || restartButton == null || EventSystem.current == null)
                return;

            if (EventSystem.current.currentSelectedGameObject == null)
                EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
        }

        public void Show(ScoreState finalScore, DeliveryBreakdown breakdown, RoundRecordSummary record)
        {
            if (panelRoot != null)
                panelRoot.SetActive(true);

            if (summaryText != null)
                summaryText.text = FormatSoloSummary(finalScore, breakdown, record);

            EnableCursorAndFocus();
        }

        public void ShowVersus(
            ScoreState p1Score,
            ScoreState p2Score,
            VersusResult result,
            DeliveryBreakdown p1Breakdown,
            DeliveryBreakdown p2Breakdown,
            RoundRecordSummary record)
        {
            if (panelRoot != null)
                panelRoot.SetActive(true);

            if (summaryText != null)
                summaryText.text = FormatVersusSummary(p1Score, p2Score, result, p1Breakdown, p2Breakdown, record);

            EnableCursorAndFocus();
        }

        public void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        private static string FormatSoloSummary(ScoreState score, DeliveryBreakdown breakdown, RoundRecordSummary record)
        {
            RoundRankResult rank = RoundRankEvaluator.Evaluate(score.TotalScore);
            string badge = record.IsNewRecord ? "  <color=#FFD54F>★ ¡NUEVO RÉCORD! ★</color>" : string.Empty;
            string recordLine = record.IsNewRecord
                ? $"Récord anterior superado  |  Mejor: <b>{record.BestScore}</b>"
                : $"Mejor marca: <b>{record.BestScore}</b> (te faltaron {Mathf.Max(1, record.BestScore - score.TotalScore)})";

            return $"<size=135%><b>¡TIEMPO!</b></size>{badge}\n" +
                   $"<b>{score.TotalScore} pts</b> ({score.DeliveredCount} ovejas)   ·   {recordLine}\n" +
                   $"<color=#81D4FA><b>Rango [{rank.Rank}] {rank.Title}</b></color> — <i>\"{rank.IronicComment}\"</i>\n" +
                   $"{BuildBreakdownLine(breakdown)}\n" +
                   $"{BuildTopLine(record.TopScores)}";
        }

        private static string FormatVersusSummary(
            ScoreState p1Score,
            ScoreState p2Score,
            VersusResult result,
            DeliveryBreakdown p1Breakdown,
            DeliveryBreakdown p2Breakdown,
            RoundRecordSummary record)
        {
            string title = result == VersusResult.Player1Wins
                ? "¡Gana Jugador 1!"
                : (result == VersusResult.Player2Wins ? "¡Gana Jugador 2!" : "¡Empate!");
            int topMatchScore = Mathf.Max(p1Score.TotalScore, p2Score.TotalScore);
            RoundRankResult rank = RoundRankEvaluator.Evaluate(topMatchScore);
            string badge = record.IsNewRecord ? "  <color=#FFD54F>★ ¡RÉCORD! ★</color>" : string.Empty;

            return $"<size=135%><b>{title}</b></size>{badge}\n" +
                   $"<color=#4FC3F7>J1: {p1Score.TotalScore} pts ({p1Score.DeliveredCount})</color>   |   " +
                   $"<color=#FF8A80>J2: {p2Score.TotalScore} pts ({p2Score.DeliveredCount})</color>   ·   " +
                   $"Serie: <b>{record.VersusP1Wins} - {record.VersusP2Wins}</b>\n" +
                   $"<color=#81D4FA><b>Rango [{rank.Rank}] {rank.Title}</b></color> — <i>\"{rank.IronicComment}\"</i>\n" +
                   $"J1 (Doradas: {p1Breakdown.GoldenCount}, Cabras: {p1Breakdown.GoatPenaltyCount})  |  " +
                   $"J2 (Doradas: {p2Breakdown.GoldenCount}, Cabras: {p2Breakdown.GoatPenaltyCount})\n" +
                   $"{BuildTopLine(record.TopScores)}";
        }

        private static string BuildBreakdownLine(DeliveryBreakdown b)
            => $"<size=85%>Normales: <b>{b.NormalCount}</b>  ·  Especiales: <b>{b.SpecialCount}</b>  ·  " +
               $"Doradas x4: <b>{b.GoldenCount}</b>  ·  Cabras: <b>{b.GoatPenaltyCount}</b></size>";

        private static string BuildTopLine(IReadOnlyList<int> topScores)
        {
            if (topScores == null || topScores.Count == 0)
                return string.Empty;

            var sb = new StringBuilder("<size=82%><color=#CFD8DC>Top 5: ");
            for (int i = 0; i < topScores.Count; i++)
            {
                if (i > 0)
                    sb.Append("  |  ");
                sb.Append($"#{i + 1} {topScores[i]}");
            }
            sb.Append("</color></size>");
            return sb.ToString();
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

        private static void RestartScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void LoadMainMenu()
        {
            Time.timeScale = 1f;
            if (!string.IsNullOrWhiteSpace(mainMenuSceneName))
                SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
