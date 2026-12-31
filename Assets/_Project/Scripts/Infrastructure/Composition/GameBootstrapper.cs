using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Architecture.Operations.Round;
using SheepYeet.Infrastructure.Adapters.Corral;
using SheepYeet.Infrastructure.Adapters.Round;
using SheepYeet.Infrastructure.Adapters.Settings;
using SheepYeet.Infrastructure.Config;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SheepYeet.Infrastructure.Composition
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        private const float DefaultRoundSeconds = 120f;

        [Header("Players")]
        [SerializeField] private PlayerSetup[] playerSetups;

        [Header("Corral")]
        [SerializeField] private CorralGroup corralGroup;
        [SerializeField] private ScoreUI scoreUI;

        [Header("Round Timer")]
        [SerializeField] private SO_RoundConfig roundConfig;
        [SerializeField] private RoundTimerUI roundTimerUI;
        [SerializeField] private DevTimeControls devTimeControls;
        [SerializeField] private RoundEndUI roundEndUI;

        [Header("Split Screen")]
        [SerializeField] private SplitScreenCoordinator splitScreenCoordinator;
        [SerializeField] private ScoreUI scoreUI_P2;

        private readonly ResolveVersusWinnerOperation versusWinnerOperation = new ResolveVersusWinnerOperation();
        private RecordRoundResultOperation recordOperation;
        private DeliverSheepOperation deliverOperation;
        private DeliverSheepOperation deliverOperationP2;
        private RoundTimerOperation roundTimerOperation;
        private MatchMode matchMode;
        private int lastDeliveredCount;
        private int lastTotalScore;
        private int lastDeliveredCountP2;
        private int lastTotalScoreP2;

        private void Awake()
        {
            recordOperation = new RecordRoundResultOperation(new JsonRoundRecordRepository());
            MatchMode defaultMode = roundConfig != null ? roundConfig.MatchMode : MatchMode.SinglePlayer;
            matchMode = PlayerPrefs.HasKey("SelectedMatchMode") ? (MatchMode)PlayerPrefs.GetInt("SelectedMatchMode") : defaultMode;
            GameMode gameMode = roundConfig != null ? roundConfig.EffectiveMode : GameMode.Normal;
            bool isSandbox = gameMode == GameMode.Sandbox;
            bool infiniteWeapons = gameMode != GameMode.Normal;

            if (isSandbox)
            {
                SetupSandboxMode(infiniteWeapons);
                return;
            }

            SetupRoundMode(infiniteWeapons);
        }

        private void SetupSandboxMode(bool infiniteWeapons)
        {
            corralGroup?.ConfigureSandbox();
            scoreUI?.SetVisible(false);
            scoreUI_P2?.SetVisible(false);
            roundTimerUI?.SetDevOverlayVisible(false);
            roundTimerUI?.SetVisible(false);
            roundEndUI?.Hide();
            devTimeControls?.Initialize(null, roundConfig, roundTimerUI);
            splitScreenCoordinator?.Configure(matchMode, playerSetups, null, infiniteWeapons);
        }

        private void SetupRoundMode(bool infiniteWeapons)
        {
            bool isVersus = matchMode == MatchMode.VersusSplitScreen;
            deliverOperation = new DeliverSheepOperation();
            deliverOperationP2 = isVersus ? new DeliverSheepOperation() : null;

            float initialSeconds = roundConfig != null ? roundConfig.RoundDurationSeconds : DefaultRoundSeconds;
            roundTimerOperation = new RoundTimerOperation(initialSeconds);

            bool allowStealing = roundConfig == null || roundConfig.AllowCorralStealing;
            corralGroup?.ConfigureRound(isVersus, allowStealing, deliverOperation, deliverOperationP2);
            ConfigureScoreUIs(isVersus);
            roundTimerUI?.SetVisible(true);
            roundTimerUI?.Initialize(roundTimerOperation);
            roundEndUI?.Hide();
            devTimeControls?.Initialize(roundTimerOperation, roundConfig, roundTimerUI);

            splitScreenCoordinator?.Configure(matchMode, playerSetups, roundTimerOperation, infiniteWeapons);
            ApplyInitialHudPreferences();
        }

        private void ConfigureScoreUIs(bool isVersus)
        {
            scoreUI?.SetVisible(true);
            if (isVersus)
                scoreUI?.SetStyle("J1: {0} ({1} ovejas)", new Color(0.35f, 0.8f, 1f, 1f));
            else
                scoreUI?.SetStyle("Puntos: {0} ({1} ovejas)", Color.white);
            scoreUI?.UpdateScore(deliverOperation.CurrentScore);

            scoreUI_P2?.SetVisible(isVersus);
            if (isVersus && deliverOperationP2 != null)
            {
                scoreUI_P2?.SetStyle("J2: {0} ({1} ovejas)", new Color(1f, 0.45f, 0.45f, 1f));
                scoreUI_P2?.UpdateScore(deliverOperationP2.CurrentScore);
            }
        }

        private void OnEnable()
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

            if (TryGetSharedSettingsMenu(out SettingsMenuUI sharedSettings))
                sharedSettings.OnSettingsChanged += HandleSharedSettingsChanged;
        }

        private void OnDisable()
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

            if (TryGetSharedSettingsMenu(out SettingsMenuUI sharedSettings))
                sharedSettings.OnSettingsChanged -= HandleSharedSettingsChanged;
        }

        private bool TryGetSharedSettingsMenu(out SettingsMenuUI menu)
        {
            menu = playerSetups != null && playerSetups.Length > 0 && playerSetups[0] != null
                ? playerSetups[0].SettingsMenu
                : null;
            return menu != null;
        }

        private void HandleSharedSettingsChanged(UserSettings settings)
        {
            scoreUI?.SetMinimalHud(settings.MinimalHud);
            scoreUI_P2?.SetMinimalHud(settings.MinimalHud);
            for (int i = 1; i < playerSetups.Length; i++)
                playerSetups[i]?.ApplyUserSettings(settings);
        }

        private void ApplyInitialHudPreferences()
        {
            if (TryGetSharedSettingsMenu(out SettingsMenuUI sharedSettings))
            {
                bool minimal = sharedSettings.CurrentSettings.MinimalHud;
                scoreUI?.SetMinimalHud(minimal);
                scoreUI_P2?.SetMinimalHud(minimal);
            }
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
            lastTotalScore = state.TotalScore;
        }

        private void HandleScoreChangedP2(ScoreState state)
        {
            scoreUI_P2?.UpdateScore(state);
            if (state.DeliveredCount > lastDeliveredCountP2)
                corralGroup?.PlayDeliveredP2();
            lastDeliveredCountP2 = state.DeliveredCount;
            lastTotalScoreP2 = state.TotalScore;
        }

        private void HandleTimeChanged(RoundState state) => roundTimerUI?.UpdateTimer(state);

        private void HandleRoundEnded()
        {
            deliverOperation?.Lock();
            deliverOperationP2?.Lock();

            if (deliverOperation == null)
                return;

            string boardKey = $"{SceneManager.GetActiveScene().name}_{matchMode}";

            if (matchMode == MatchMode.VersusSplitScreen && deliverOperationP2 != null)
            {
                VersusResult winner = versusWinnerOperation.Resolve(deliverOperation.CurrentScore, deliverOperationP2.CurrentScore);
                RoundRecordSummary versusSummary = recordOperation.RecordVersus(
                    boardKey,
                    deliverOperation.CurrentScore.TotalScore,
                    deliverOperationP2.CurrentScore.TotalScore,
                    winner);
                roundEndUI?.ShowVersus(
                    deliverOperation.CurrentScore,
                    deliverOperationP2.CurrentScore,
                    winner,
                    deliverOperation.Breakdown,
                    deliverOperationP2.Breakdown,
                    versusSummary);
                return;
            }

            RoundRecordSummary soloSummary = recordOperation.RecordSoloOrCoop(boardKey, deliverOperation.CurrentScore.TotalScore);
            roundEndUI?.Show(deliverOperation.CurrentScore, deliverOperation.Breakdown, soloSummary);
        }
    }
}
