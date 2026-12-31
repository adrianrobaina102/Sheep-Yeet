using System.Collections.Generic;
using SheepYeet.Architecture.Model;
using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Corral
{
    public sealed class ScoreUI : MonoBehaviour
    {
        private const float PopupDuration = 1.15f;
        private const float PopupRiseDistance = 42f;
        private const float PopupStartOffsetY = -44f;

        private sealed class FloatingPopup
        {
            public TMP_Text Text;
            public RectTransform Rect;
            public float Elapsed;
            public Color BaseColor;
        }

        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private string scoreFormat = "Score: {0} ({1})";

        private readonly List<FloatingPopup> popups = new List<FloatingPopup>();
        private ScoreState lastScore;
        private bool isMinimalHud;

        private void Update()
        {
            UpdatePopups();
        }

        public void SetMinimalHud(bool minimal)
        {
            isMinimalHud = minimal;
            if (isMinimalHud)
                ClearPopups();
        }

        public void UpdateScore(ScoreState state)
        {
            lastScore = state;
            RefreshDisplay();
        }

        public void ShowPointsPopup(int signedPoints, bool isPenalty)
        {
            if (isMinimalHud || scoreText == null)
                return;

            TMP_Text popupText = CreatePopupText();
            if (popupText == null)
                return;

            string prefix = signedPoints >= 0 ? "+" : string.Empty;
            Color color = isPenalty
                ? new Color(1f, 0.35f, 0.3f, 1f)
                : (signedPoints >= 300 ? new Color(1f, 0.86f, 0.25f, 1f) : new Color(0.42f, 0.96f, 0.5f, 1f));

            popupText.text = $"{prefix}{signedPoints}";
            popupText.color = color;

            popups.Add(new FloatingPopup
            {
                Text = popupText,
                Rect = popupText.rectTransform,
                Elapsed = 0f,
                BaseColor = color
            });
        }

        public void SetStyle(string format, Color color)
        {
            scoreFormat = format;
            if (scoreText != null)
            {
                scoreText.color = color;
                Vector2 size = scoreText.rectTransform.sizeDelta;
                if (size.x < 420f)
                    scoreText.rectTransform.sizeDelta = new Vector2(420f, size.y);
            }
            RefreshDisplay();
        }

        public void SetVisible(bool visible) => gameObject.SetActive(visible);

        private void RefreshDisplay()
        {
            if (scoreText == null)
                return;

            scoreText.text = string.Format(scoreFormat, lastScore.TotalScore, lastScore.DeliveredCount);
        }

        private TMP_Text CreatePopupText()
        {
            if (!(scoreText.transform is RectTransform sourceRect) || sourceRect.parent == null)
                return null;

            GameObject go = new GameObject("ScorePopup", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(sourceRect.parent, false);
            rect.anchorMin = sourceRect.anchorMin;
            rect.anchorMax = sourceRect.anchorMax;
            rect.pivot = sourceRect.pivot;
            rect.anchoredPosition = sourceRect.anchoredPosition + new Vector2(0f, PopupStartOffsetY);
            rect.sizeDelta = new Vector2(sourceRect.sizeDelta.x, 42f);

            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.font = scoreText.font;
            tmp.fontSize = Mathf.Max(22f, scoreText.fontSize * 0.85f);
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = scoreText.alignment;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void UpdatePopups()
        {
            if (popups.Count == 0 || scoreText == null)
                return;

            Vector2 origin = scoreText.rectTransform.anchoredPosition + new Vector2(0f, PopupStartOffsetY);
            for (int i = popups.Count - 1; i >= 0; i--)
            {
                FloatingPopup popup = popups[i];
                popup.Elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(popup.Elapsed / PopupDuration);

                if (t >= 1f || popup.Text == null)
                {
                    if (popup.Text != null)
                        Destroy(popup.Text.gameObject);
                    popups.RemoveAt(i);
                    continue;
                }

                popup.Rect.anchoredPosition = origin + new Vector2(0f, PopupRiseDistance * t);
                Color c = popup.BaseColor;
                c.a = 1f - t;
                popup.Text.color = c;
            }
        }

        private void ClearPopups()
        {
            for (int i = 0; i < popups.Count; i++)
            {
                if (popups[i].Text != null)
                    Destroy(popups[i].Text.gameObject);
            }
            popups.Clear();
        }
    }
}
