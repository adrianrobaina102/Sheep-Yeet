using SheepYeet.Architecture.Model;
using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Corral
{
    public sealed class ScoreUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private string scoreFormat = "Score: {0} ({1})";

        public void UpdateScore(ScoreState state)
        {
            if (scoreText == null)
                return;

            scoreText.text = string.Format(scoreFormat, state.TotalScore, state.DeliveredCount);
        }

        public void SetStyle(string format, Color color)
        {
            scoreFormat = format;
            if (scoreText != null)
                scoreText.color = color;
        }

        public void SetVisible(bool visible) => gameObject.SetActive(visible);
    }
}
