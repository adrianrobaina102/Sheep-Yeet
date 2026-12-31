using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Common;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Adapters.Round
{
    public sealed class RoundEndUI : MonoBehaviour
    {
        private static readonly Color PanelBackdropColor = new Color(0.05f, 0.07f, 0.11f, 0.92f);
        private static readonly Color BlueCardBg = new Color(0.07f, 0.14f, 0.27f, 0.96f);
        private static readonly Color RedCardBg = new Color(0.27f, 0.08f, 0.10f, 0.96f);
        private static readonly Color BlueAccentColor = new Color(0.31f, 0.76f, 0.97f, 1f);
        private static readonly Color RedAccentColor = new Color(1f, 0.43f, 0.38f, 1f);
        private static readonly Color WinnerBorderColor = new Color(1f, 0.84f, 0.22f, 1f);
        private static readonly Color LoserBlueBorder = new Color(0.25f, 0.55f, 0.85f, 0.55f);
        private static readonly Color LoserRedBorder = new Color(0.85f, 0.28f, 0.28f, 0.55f);

        private sealed class TeamCardRefs
        {
            public RectTransform Root;
            public Outline Border;
            public Image TopStripe;
            public Image EmblemBg;
            public TMP_Text EmblemText;
            public TMP_Text WinnerTagText;
            public TMP_Text TeamNameText;
            public TMP_Text ScoreText;
            public TMP_Text SheepCountText;
        }

        [Header("UI Wiring")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_Text summaryText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        private static readonly Color QuitButtonColor = new Color(0.86f, 0.28f, 0.28f, 1f);

        private GameObject versusBoardRoot;
        private TeamCardRefs leftCard;
        private TeamCardRefs rightCard;
        private Button quitGameButton;

        private void Awake()
        {
            Hide();
            if (restartButton != null)
                restartButton.onClick.AddListener(SceneNavigationUtility.ReloadActiveScene);
            if (mainMenuButton != null)
            {
                SceneNavigationUtility.SetButtonLabel(mainMenuButton, "Menú Principal");
                mainMenuButton.onClick.AddListener(LoadMainMenu);
                quitGameButton = SceneNavigationUtility.CloneButton(
                    mainMenuButton, "QuitGameButton", "Salir del juego", QuitButtonColor, SceneNavigationUtility.QuitApplication);
            }
        }

        private void OnDestroy()
        {
            if (restartButton != null)
                restartButton.onClick.RemoveListener(SceneNavigationUtility.ReloadActiveScene);
            if (mainMenuButton != null)
                mainMenuButton.onClick.RemoveListener(LoadMainMenu);
            if (quitGameButton != null)
                quitGameButton.onClick.RemoveListener(SceneNavigationUtility.QuitApplication);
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
            ActivatePanelFullScreen();
            if (versusBoardRoot != null)
                versusBoardRoot.SetActive(false);

            PositionButtonsForBoard(false);
            if (summaryText != null)
            {
                ResetSummaryRectDefault();
                summaryText.text = $"<size=140%><b>¡TIEMPO!</b></size>\n\n<color=#4FC3F7><size=125%><b>{finalScore.TotalScore} pts</b></size> ({finalScore.DeliveredCount} ovejas)</color>";
            }

            EnableCursorAndFocus();
        }

        public void ShowVersus(
            ScoreState p1Score,
            ScoreState p2Score,
            VersusResult result,
            DeliveryBreakdown p1Breakdown,
            DeliveryBreakdown p2Breakdown,
            RoundRecordSummary record,
            string p1Label = "Equipo Azul",
            string p2Label = "Equipo Rojo",
            string p1Short = "J1",
            string p2Short = "J2",
            int leftPlayerCount = 1,
            bool rightUsesBot = false,
            int rightMemberCount = 1,
            string p1EmblemOverride = null,
            string p2EmblemOverride = null)
        {
            ActivatePanelFullScreen();
            EnsureVersusBoard();
            versusBoardRoot.SetActive(true);
            PositionButtonsForBoard(true);

            UpdateHeadline(result, p1Label, p2Label);

            string leftEmblem = !string.IsNullOrEmpty(p1EmblemOverride)
                ? p1EmblemOverride
                : (leftPlayerCount >= 2 ? "EQUIPO" : "J1");
            string rightEmblem = !string.IsNullOrEmpty(p2EmblemOverride)
                ? p2EmblemOverride
                : (rightUsesBot ? (rightMemberCount >= 2 ? "BOTS" : "BOT") : "J2");

            PopulateCard(leftCard, leftEmblem, p1Short.ToUpperInvariant(), p1Score, BlueAccentColor,
                result == VersusResult.Player1Wins, LoserBlueBorder);
            PopulateCard(rightCard, rightEmblem, p2Short.ToUpperInvariant(), p2Score, RedAccentColor,
                result == VersusResult.Player2Wins, LoserRedBorder);

            EnableCursorAndFocus();
        }

        public void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        private void ActivatePanelFullScreen()
        {
            if (panelRoot == null)
                return;

            panelRoot.SetActive(true);
            panelRoot.transform.SetAsLastSibling();

            RectTransform rect = panelRoot.transform as RectTransform;
            if (rect != null)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }

            if (panelRoot.TryGetComponent(out Image bg))
                bg.color = PanelBackdropColor;
        }

        private void UpdateHeadline(VersusResult result, string p1Label, string p2Label)
        {
            if (summaryText == null)
                return;

            RectTransform rect = summaryText.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, 185f);
            rect.sizeDelta = new Vector2(900f, 70f);
            summaryText.alignment = TextAlignmentOptions.Center;

            string headline = result == VersusResult.Player1Wins
                ? $"<color=#4FC3F7>¡GANADOR: {p1Label.ToUpperInvariant()}!</color>"
                : result == VersusResult.Player2Wins
                    ? $"<color=#FF6E61>¡GANADOR: {p2Label.ToUpperInvariant()}!</color>"
                    : "<color=#FFD54F>¡EMPATE!</color>";

            summaryText.text = $"<size=145%><b>{headline}</b></size>";
        }

        private void ResetSummaryRectDefault()
        {
            if (summaryText == null)
                return;

            RectTransform rect = summaryText.rectTransform;
            rect.anchoredPosition = new Vector2(0f, 40f);
            rect.sizeDelta = new Vector2(760f, 220f);
        }

        private void PositionButtonsForBoard(bool versusLayout)
        {
            if (versusLayout)
            {
                PositionRowButton(restartButton, new Vector2(-245f, -168f), 225f, 56f, 22f);
                PositionRowButton(mainMenuButton, new Vector2(0f, -168f), 225f, 56f, 22f);
                PositionRowButton(quitGameButton, new Vector2(245f, -168f), 225f, 56f, 22f);
                return;
            }

            PositionRowButton(restartButton, new Vector2(0f, -110f), 250f, 54f, 24f);
            PositionRowButton(mainMenuButton, new Vector2(0f, -176f), 250f, 54f, 24f);
            PositionRowButton(quitGameButton, new Vector2(0f, -242f), 250f, 54f, 24f);
        }

        private static void PositionRowButton(Button button, Vector2 pos, float width, float height, float fontSize)
        {
            if (button == null)
                return;

            RectTransform rect = button.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchoredPosition = pos;
                rect.sizeDelta = new Vector2(width, height);
            }

            TMP_Text tmp = button.GetComponentInChildren<TMP_Text>(true);
            if (tmp != null)
                tmp.fontSize = fontSize;

            button.transform.SetAsLastSibling();
        }

        private void EnsureVersusBoard()
        {
            if (versusBoardRoot != null || panelRoot == null)
                return;

            versusBoardRoot = new GameObject("VersusBoard", typeof(RectTransform));
            versusBoardRoot.transform.SetParent(panelRoot.transform, false);
            RectTransform boardRect = versusBoardRoot.GetComponent<RectTransform>();
            boardRect.anchorMin = Vector2.zero;
            boardRect.anchorMax = Vector2.one;
            boardRect.offsetMin = Vector2.zero;
            boardRect.offsetMax = Vector2.zero;

            leftCard = CreateTeamCard("LeftTeamCard", new Vector2(-245f, 15f), BlueCardBg, BlueAccentColor);
            rightCard = CreateTeamCard("RightTeamCard", new Vector2(245f, 15f), RedCardBg, RedAccentColor);
            CreateCenterVsLabel();
        }

        private TeamCardRefs CreateTeamCard(string cardName, Vector2 anchoredPos, Color bgColor, Color accentColor)
        {
            GameObject cardGo = new GameObject(cardName, typeof(RectTransform), typeof(Image), typeof(Outline));
            cardGo.transform.SetParent(versusBoardRoot.transform, false);

            RectTransform rect = cardGo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(360f, 236f);

            cardGo.GetComponent<Image>().color = bgColor;
            Outline border = cardGo.GetComponent<Outline>();
            border.effectDistance = new Vector2(4f, -4f);

            Image topStripe = CreateTopStripe(cardGo.transform, accentColor);
            (Image emblemBg, TMP_Text emblemText) = CreateTeamEmblem(cardGo.transform, accentColor);

            return new TeamCardRefs
            {
                Root = rect,
                Border = border,
                TopStripe = topStripe,
                EmblemBg = emblemBg,
                EmblemText = emblemText,
                WinnerTagText = CreateCardText(cardGo.transform, "WinnerTag", new Vector2(0f, 92f), 16f, FontStyles.Bold, 220f),
                TeamNameText = CreateCardText(cardGo.transform, "TeamName", new Vector2(0f, -8f), 25f, FontStyles.Bold, 330f),
                ScoreText = CreateCardText(cardGo.transform, "Score", new Vector2(0f, -50f), 40f, FontStyles.Bold, 330f),
                SheepCountText = CreateCardText(cardGo.transform, "SheepCount", new Vector2(0f, -86f), 19f, FontStyles.Normal, 330f)
            };
        }

        private static Image CreateTopStripe(Transform parent, Color color)
        {
            GameObject go = new GameObject("TopStripe", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, 10f);

            Image img = go.GetComponent<Image>();
            img.color = color;
            return img;
        }

        private (Image bg, TMP_Text label) CreateTeamEmblem(Transform parent, Color accentColor)
        {
            GameObject go = new GameObject("TeamEmblem", typeof(RectTransform), typeof(Image), typeof(Outline));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, 48f);
            rect.sizeDelta = new Vector2(124f, 42f);

            Image bg = go.GetComponent<Image>();
            bg.color = new Color(accentColor.r * 0.35f, accentColor.g * 0.35f, accentColor.b * 0.35f, 1f);
            Outline outline = go.GetComponent<Outline>();
            outline.effectColor = accentColor;
            outline.effectDistance = new Vector2(2f, -2f);

            TMP_Text label = CreateCardText(go.transform, "EmblemText", Vector2.zero, 20f, FontStyles.Bold, 118f);
            label.color = Color.white;
            return (bg, label);
        }

        private TMP_Text CreateCardText(Transform parent, string labelName, Vector2 pos, float fontSize, FontStyles style, float width)
        {
            GameObject go = new GameObject(labelName, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(width, 46f);

            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (summaryText != null && summaryText.font != null)
                tmp.font = summaryText.font;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.color = Color.white;
            return tmp;
        }

        private void CreateCenterVsLabel()
        {
            TMP_Text vs = CreateCardText(versusBoardRoot.transform, "CenterVS", new Vector2(0f, 15f), 46f, FontStyles.Bold, 110f);
            vs.text = "VS";
            vs.color = WinnerBorderColor;
        }

        private static void PopulateCard(
            TeamCardRefs card,
            string emblem,
            string teamTitle,
            ScoreState score,
            Color teamAccent,
            bool isWinner,
            Color loseBorder)
        {
            if (card == null)
                return;

            card.Root.localScale = isWinner ? Vector3.one * 1.07f : Vector3.one * 0.94f;
            card.Border.effectColor = isWinner ? WinnerBorderColor : loseBorder;
            card.TopStripe.color = isWinner ? WinnerBorderColor : teamAccent;
            card.EmblemText.text = emblem;
            card.WinnerTagText.gameObject.SetActive(isWinner);
            card.WinnerTagText.text = isWinner ? "GANADOR" : string.Empty;
            card.WinnerTagText.color = WinnerBorderColor;
            card.WinnerTagText.rectTransform.anchoredPosition = new Vector2(0f, 92f);

            card.TeamNameText.text = teamTitle;
            card.TeamNameText.color = teamAccent;
            card.ScoreText.text = $"{score.TotalScore} pts";
            card.SheepCountText.text = $"({score.DeliveredCount} ovejas)";
            card.SheepCountText.color = new Color(0.86f, 0.90f, 0.95f, 1f);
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

        private void LoadMainMenu() => SceneNavigationUtility.LoadScene(mainMenuSceneName);
    }
}
