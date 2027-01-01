using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Architecture.Operations.Round;
using SheepYeet.Infrastructure.Adapters.Bot;
using SheepYeet.Infrastructure.Adapters.Corral;
using SheepYeet.Infrastructure.Adapters.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SheepYeet.Infrastructure.Adapters.Round
{
    public sealed class GameManager : MonoBehaviour
    {
        [Header("Match Systems & UI")]
        [SerializeField] private CorralGroup corralGroup;
        [SerializeField] private ScoreUI scoreUI;
        [SerializeField] private ScoreUI scoreUI_P2;
        [SerializeField] private RoundTimerUI roundTimerUI;
        [SerializeField] private RoundEndUI roundEndUI;
        [SerializeField] private BotCoordinator botCoordinator;
        [SerializeField] private GameObject pauseHintRoot;
        [SerializeField] private TextMeshProUGUI pauseHintText;

        private readonly ResolveVersusWinnerOperation versusWinnerOperation = new ResolveVersusWinnerOperation();
        private RecordRoundResultOperation recordOperation;
        private DeliverSheepOperation deliverOperation;
        private DeliverSheepOperation deliverOperationP2;
        private RoundTimerOperation roundTimerOperation;
        private SettingsMenuUI sharedSettingsMenu;
        private MatchMode matchMode;
        private GameMode activeGameMode;
        private bool hasBots;
        private int lastDeliveredCount;
        private int lastDeliveredCountP2;
        private TextMeshProUGUI modeBadgeText;
        private bool lastUsingGamepad;

        public void InitializeSandbox(
            MatchMode currentMatchMode,
            GameMode gameMode,
            SettingsMenuUI settingsMenu)
        {
            UnsubscribeAll();

            matchMode = currentMatchMode;
            activeGameMode = gameMode;
            sharedSettingsMenu = settingsMenu;
            hasBots = false;

            scoreUI?.SetVisible(false);
            scoreUI_P2?.SetVisible(false);
            roundTimerUI?.SetDevOverlayVisible(false);
            roundTimerUI?.SetVisible(false);
            roundEndUI?.Hide();

            if (sharedSettingsMenu != null)
                sharedSettingsMenu.OnSettingsChanged += HandleSharedSettingsChanged;

            ApplyInitialHudPreferences(currentMatchMode, gameMode, false);
        }

        public void InitializeRound(
            MatchMode currentMatchMode,
            GameMode gameMode,
            bool rivalBotsActive,
            DeliverSheepOperation humanOp,
            DeliverSheepOperation rivalOp,
            RoundTimerOperation timerOp,
            RecordRoundResultOperation recordOp,
            SettingsMenuUI settingsMenu)
        {
            UnsubscribeAll();

            matchMode = currentMatchMode;
            activeGameMode = gameMode;
            hasBots = rivalBotsActive;
            deliverOperation = humanOp;
            deliverOperationP2 = rivalOp;
            roundTimerOperation = timerOp;
            recordOperation = recordOp;
            sharedSettingsMenu = settingsMenu;

            ConfigureScoreUIs(currentMatchMode == MatchMode.VersusSplitScreen, rivalBotsActive);
            roundTimerUI?.SetVisible(true);
            roundTimerUI?.Initialize(roundTimerOperation);
            roundEndUI?.Hide();

            SubscribeAll();
            ApplyInitialHudPreferences(currentMatchMode, gameMode, rivalBotsActive);
        }

        private void Start()
        {
            ApplyInitialHudPreferences(matchMode, activeGameMode, hasBots);
        }

        private void Update()
        {
            if (pauseHintRoot == null || !pauseHintRoot.activeSelf || pauseHintText == null)
                return;

            bool usingGamepad = IsUsingGamepad();
            if (usingGamepad == lastUsingGamepad)
                return;

            lastUsingGamepad = usingGamepad;
            RefreshPauseHintText();
        }

        private void OnDestroy() => UnsubscribeAll();

        private void SubscribeAll()
        {
            if (deliverOperation != null)
            {
                deliverOperation.OnScoreChanged += HandleScoreChanged;
                deliverOperation.OnPointsAwarded += HandlePointsAwarded;
            }
            if (deliverOperationP2 != null)
            {
                deliverOperationP2.OnScoreChanged += HandleScoreChangedP2;
                deliverOperationP2.OnPointsAwarded += HandlePointsAwardedP2;
            }
            if (roundTimerOperation != null)
            {
                roundTimerOperation.OnTimeChanged += HandleTimeChanged;
                roundTimerOperation.OnRoundEnded += HandleRoundEnded;
            }
            if (sharedSettingsMenu != null)
                sharedSettingsMenu.OnSettingsChanged += HandleSharedSettingsChanged;
        }

        private void UnsubscribeAll()
        {
            if (deliverOperation != null)
            {
                deliverOperation.OnScoreChanged -= HandleScoreChanged;
                deliverOperation.OnPointsAwarded -= HandlePointsAwarded;
            }
            if (deliverOperationP2 != null)
            {
                deliverOperationP2.OnScoreChanged -= HandleScoreChangedP2;
                deliverOperationP2.OnPointsAwarded -= HandlePointsAwardedP2;
            }
            if (roundTimerOperation != null)
            {
                roundTimerOperation.OnTimeChanged -= HandleTimeChanged;
                roundTimerOperation.OnRoundEnded -= HandleRoundEnded;
            }
            if (sharedSettingsMenu != null)
                sharedSettingsMenu.OnSettingsChanged -= HandleSharedSettingsChanged;
        }

        private void ConfigureScoreUIs(bool isVersus, bool hasRivalBots)
        {
            scoreUI?.SetVisible(true);
            if (isVersus)
                scoreUI?.SetStyle("J1: {0} ({1} ovejas)", new Color(0.35f, 0.8f, 1f, 1f));
            else if (hasRivalBots)
                scoreUI?.SetStyle(matchMode == MatchMode.CoopSplitScreen ? "Equipo: {0} ({1} ovejas)" : "Tú: {0} ({1} ovejas)", new Color(0.35f, 0.8f, 1f, 1f));
            else
                scoreUI?.SetStyle("Puntos: {0} ({1} ovejas)", Color.white);
            scoreUI?.UpdateScore(deliverOperation.CurrentScore);

            bool showOpponentScore = (isVersus || hasRivalBots) && deliverOperationP2 != null;
            scoreUI_P2?.SetVisible(showOpponentScore);
            if (showOpponentScore)
            {
                string opponentFormat = isVersus
                    ? "J2: {0} ({1} ovejas)"
                    : (matchMode == MatchMode.CoopSplitScreen ? "Bots: {0} ({1} ovejas)" : "Bot Paco: {0} ({1} ovejas)");
                scoreUI_P2?.SetStyle(opponentFormat, new Color(1f, 0.45f, 0.35f, 1f));
                scoreUI_P2?.UpdateScore(deliverOperationP2.CurrentScore);
            }
        }

        private void ApplyInitialHudPreferences(MatchMode currentMatchMode, GameMode gameMode, bool rivalBotsActive)
        {
            bool minimal = sharedSettingsMenu != null && sharedSettingsMenu.CurrentSettings.MinimalHud;
            scoreUI?.SetMinimalHud(minimal);
            scoreUI_P2?.SetMinimalHud(minimal);
            UpdateModeBadge(currentMatchMode, gameMode, rivalBotsActive, minimal);
        }

        private void HandleSharedSettingsChanged(UserSettings settings)
        {
            scoreUI?.SetMinimalHud(settings.MinimalHud);
            scoreUI_P2?.SetMinimalHud(settings.MinimalHud);
            if (modeBadgeText != null)
                modeBadgeText.gameObject.SetActive(!settings.MinimalHud);
            if (pauseHintRoot != null)
                pauseHintRoot.SetActive(!settings.MinimalHud);
        }

        private void HandlePointsAwarded(int points, bool isPenalty)
            => scoreUI?.ShowPointsPopup(points, isPenalty);

        private void HandlePointsAwardedP2(int points, bool isPenalty)
            => scoreUI_P2?.ShowPointsPopup(points, isPenalty);

        private void HandleScoreChanged(ScoreState state)
        {
            scoreUI?.UpdateScore(state);
            if (state.DeliveredCount > lastDeliveredCount)
                corralGroup?.PlayDeliveredP1();
            lastDeliveredCount = state.DeliveredCount;
        }

        private void HandleScoreChangedP2(ScoreState state)
        {
            scoreUI_P2?.UpdateScore(state);
            if (!hasBots && state.DeliveredCount > lastDeliveredCountP2)
                corralGroup?.PlayDeliveredP2();
            lastDeliveredCountP2 = state.DeliveredCount;
        }

        private void HandleTimeChanged(RoundState state) => roundTimerUI?.UpdateTimer(state);

        private void HandleRoundEnded()
        {
            deliverOperation?.Lock();
            deliverOperationP2?.Lock();
            botCoordinator?.LockAll();

            if (deliverOperation == null || recordOperation == null)
                return;

            string boardKey = $"{SceneManager.GetActiveScene().name}_{matchMode}";

            if ((matchMode == MatchMode.VersusSplitScreen || hasBots) && deliverOperationP2 != null)
            {
                VersusResult winner = versusWinnerOperation.Resolve(deliverOperation.CurrentScore, deliverOperationP2.CurrentScore);
                RoundRecordSummary versusSummary = recordOperation.RecordVersus(
                    boardKey,
                    deliverOperation.CurrentScore.TotalScore,
                    deliverOperationP2.CurrentScore.TotalScore,
                    winner);

                bool isVersus = matchMode == MatchMode.VersusSplitScreen;
                bool isCoopBots = matchMode == MatchMode.CoopSplitScreen && hasBots;
                string p1Label = "Equipo Azul";
                string p2Label = "Equipo Rojo";
                string p1Short = isCoopBots ? "J1 y J2" : "Jugador 1";
                string p2Short = isVersus ? "Jugador 2" : (isCoopBots ? "Paco y Pepe" : "Bot Paco");
                string p1Emblem = isCoopBots ? "EQUIPO" : "J1";
                string p2Emblem = isVersus ? "J2" : (isCoopBots ? "BOTS" : "BOT");

                roundEndUI?.ShowVersus(
                    deliverOperation.CurrentScore,
                    deliverOperationP2.CurrentScore,
                    winner,
                    deliverOperation.Breakdown,
                    deliverOperationP2.Breakdown,
                    versusSummary,
                    p1Label,
                    p2Label,
                    p1Short,
                    p2Short,
                    matchMode == MatchMode.CoopSplitScreen ? 2 : 1,
                    hasBots,
                    isCoopBots ? 2 : 1,
                    p1Emblem,
                    p2Emblem);
                return;
            }

            RoundRecordSummary soloSummary = recordOperation.RecordSoloOrCoop(boardKey, deliverOperation.CurrentScore.TotalScore);
            roundEndUI?.Show(deliverOperation.CurrentScore, deliverOperation.Breakdown, soloSummary);
        }

        private void UpdateModeBadge(MatchMode currentMatchMode, GameMode gameMode, bool rivalBotsActive, bool minimalHud)
        {
            EnsureModeBadge();
            if (modeBadgeText == null)
                return;

            string matchLabel = gameMode == GameMode.Sandbox
                ? "SANDBOX (Libre)"
                : currentMatchMode == MatchMode.VersusSplitScreen
                    ? "VERSUS 1v1"
                    : currentMatchMode == MatchMode.CoopSplitScreen
                        ? (rivalBotsActive ? "COOP 2v2 BOTS" : "COOP 2J")
                        : (rivalBotsActive ? "1 JUGADOR vs BOT PACO" : "SOLO");

            string rulesTag = gameMode == GameMode.Developer
                ? " - Developer"
                : gameMode == GameMode.Normal
                    ? " - Normal"
                    : string.Empty;

            modeBadgeText.text = $"MODO: {matchLabel}{rulesTag}";
            modeBadgeText.gameObject.SetActive(!minimalHud);

            EnsurePauseHint();
            if (pauseHintRoot != null)
            {
                lastUsingGamepad = IsUsingGamepad();
                RefreshPauseHintText();
                pauseHintRoot.SetActive(!minimalHud);
            }
        }

        private void RefreshPauseHintText()
        {
            if (pauseHintText == null)
                return;

            string pauseKey = lastUsingGamepad ? "Start" : "Esc";
            pauseHintText.text = $"[{pauseKey}] Pausa / Ajustes";
        }

        private static bool IsUsingGamepad()
            => Gamepad.current != null
               && (Keyboard.current == null || Gamepad.current.lastUpdateTime > Keyboard.current.lastUpdateTime);

        private void EnsurePauseHint()
        {
            if (pauseHintRoot != null)
                return;

            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
                return;

            pauseHintRoot = new GameObject("PauseHintBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
            pauseHintRoot.transform.SetParent(canvas.transform, false);
            RectTransform bgRect = pauseHintRoot.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(1f, 1f);
            bgRect.anchorMax = new Vector2(1f, 1f);
            bgRect.pivot = new Vector2(1f, 1f);
            bgRect.anchoredPosition = new Vector2(-24f, -108f);
            bgRect.sizeDelta = new Vector2(240f, 34f);

            UnityEngine.UI.Image bg = pauseHintRoot.GetComponent<UnityEngine.UI.Image>();
            bg.color = new Color(0.05f, 0.06f, 0.1f, 0.55f);
            bg.raycastTarget = false;

            GameObject textGo = new GameObject("PauseHintText", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(pauseHintRoot.transform, false);
            RectTransform textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(10f, 0f);
            textRect.offsetMax = new Vector2(-10f, 0f);

            pauseHintText = textGo.GetComponent<TextMeshProUGUI>();
            pauseHintText.alignment = TextAlignmentOptions.Center;
            pauseHintText.textWrappingMode = TextWrappingModes.NoWrap;
            pauseHintText.fontSize = 18f;
            pauseHintText.fontStyle = FontStyles.Bold;
            pauseHintText.color = new Color(1f, 1f, 1f, 0.94f);
            pauseHintText.raycastTarget = false;
        }

        private void EnsureModeBadge()
        {
            if (modeBadgeText != null)
                return;

            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
                return;

            GameObject go = new GameObject("CurrentModeBadge", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(canvas.transform, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-24f, -76f);
            rect.sizeDelta = new Vector2(460f, 26f);

            modeBadgeText = go.GetComponent<TextMeshProUGUI>();
            modeBadgeText.alignment = TextAlignmentOptions.Right;
            modeBadgeText.textWrappingMode = TextWrappingModes.NoWrap;
            modeBadgeText.fontSize = 17f;
            modeBadgeText.fontStyle = FontStyles.Bold;
            modeBadgeText.color = new Color(1f, 0.92f, 0.65f, 0.92f);
            modeBadgeText.raycastTarget = false;
        }
    }
}
