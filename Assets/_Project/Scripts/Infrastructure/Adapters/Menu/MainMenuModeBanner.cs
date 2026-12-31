using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Config;
using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Menu
{
    public sealed class MainMenuModeBanner : MonoBehaviour
    {
        [SerializeField] private SO_RoundConfig roundConfig;

        private TextMeshProUGUI bannerText;

        private void Awake()
        {
            EnsureBannerText();
            RefreshBanner();
        }

        private void EnsureBannerText()
        {
            if (bannerText != null)
                return;

            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
                return;

            GameObject go = new GameObject("MainMenuModeBanner", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(canvas.transform, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(24f, -20f);
            rect.sizeDelta = new Vector2(620f, 44f);

            bannerText = go.GetComponent<TextMeshProUGUI>();
            bannerText.alignment = TextAlignmentOptions.TopLeft;
            bannerText.textWrappingMode = TextWrappingModes.NoWrap;
            bannerText.fontSize = 18f;
            bannerText.fontStyle = FontStyles.Bold;
            bannerText.color = new Color(1f, 0.92f, 0.65f, 0.95f);
            bannerText.raycastTarget = false;
        }

        private void RefreshBanner()
        {
            if (bannerText == null)
                return;

            GameMode rules = roundConfig != null ? roundConfig.EffectiveMode : GameMode.Normal;
            MatchMode defaultMode = roundConfig != null ? roundConfig.MatchMode : MatchMode.SinglePlayer;
            MatchMode selected = PlayerPrefs.HasKey("SelectedMatchMode")
                ? (MatchMode)PlayerPrefs.GetInt("SelectedMatchMode")
                : defaultMode;

            string selectedLabel = selected == MatchMode.VersusSplitScreen
                ? "2 Jugadores VS"
                : selected == MatchMode.CoopSplitScreen
                    ? "2 Jugadores Coop (vs 2 Bots)"
                    : "1 Jugador (vs Bot Paco)";

            bannerText.text = $"REGLAS ACTIVAS: {rules}  |  ARENA: RanchArena\nULTIMO MODO: {selectedLabel}";
        }
    }
}
