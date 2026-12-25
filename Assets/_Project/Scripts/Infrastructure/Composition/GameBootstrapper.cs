using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Architecture.Operations.Round;
using SheepYeet.Infrastructure.Adapters.Corral;
using SheepYeet.Infrastructure.Adapters.Round;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Composition
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        private const float DefaultRoundSeconds = 120f;

        [Header("Players")]
        [SerializeField] private PlayerSetup[] playerSetups;

        [Header("Corral")]
        [SerializeField] private CorralZone corralZone;
        [SerializeField] private ScoreUI scoreUI;
        [SerializeField] private CorralAudio corralAudio;

        [Header("Round Timer")]
        [SerializeField] private SO_RoundConfig roundConfig;
        [SerializeField] private RoundTimerUI roundTimerUI;
        [SerializeField] private DevTimeControls devTimeControls;
        [SerializeField] private RoundEndUI roundEndUI;

        [Header("Split Screen")]
        [SerializeField] private SplitScreenCoordinator splitScreenCoordinator;
        [SerializeField] private ScoreUI scoreUI_P2;

        private readonly ResolveVersusWinnerOperation versusWinnerOperation = new ResolveVersusWinnerOperation();
        private DeliverSheepOperation deliverOperation;
        private DeliverSheepOperation deliverOperationP2;
        private RoundTimerOperation roundTimerOperation;
        private MatchMode matchMode;
        private int lastDeliveredCount;
        private int lastDeliveredCountP2;

        private void Awake()
        {
            matchMode = roundConfig != null ? roundConfig.MatchMode : MatchMode.SinglePlayer;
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
            if (corralZone != null)
                corralZone.gameObject.SetActive(false);

            scoreUI?.SetVisible(false);
            roundTimerUI?.SetDevOverlayVisible(false);
            roundTimerUI?.SetVisible(false);
            roundEndUI?.Hide();
            devTimeControls?.Initialize(null, roundConfig, roundTimerUI);
            splitScreenCoordinator?.Configure(matchMode, true, playerSetups, null, null, infiniteWeapons);
        }

        private void SetupRoundMode(bool infiniteWeapons)
        {
            deliverOperation = new DeliverSheepOperation();
            deliverOperationP2 = matchMode == MatchMode.VersusSplitScreen ? new DeliverSheepOperation() : null;

            float initialSeconds = roundConfig != null ? roundConfig.RoundDurationSeconds : DefaultRoundSeconds;
            roundTimerOperation = new RoundTimerOperation(initialSeconds);

            corralZone?.Initialize(deliverOperation);
            scoreUI?.SetVisible(true);
            if (matchMode == MatchMode.VersusSplitScreen)
                scoreUI?.SetStyle("J1: {0} ({1} ovejas)", new Color(0.35f, 0.8f, 1f, 1f));
            else
                scoreUI?.SetStyle("Puntos: {0} ({1} ovejas)", Color.white);
            scoreUI?.UpdateScore(deliverOperation.CurrentScore);
            roundTimerUI?.SetVisible(true);
            roundTimerUI?.Initialize(roundTimerOperation);
            roundEndUI?.Hide();
            devTimeControls?.Initialize(roundTimerOperation, roundConfig, roundTimerUI);

            splitScreenCoordinator?.Configure(matchMode, false, playerSetups, roundTimerOperation, deliverOperationP2, infiniteWeapons);
        }

        private void OnEnable()
        {
            if (deliverOperation != null)
                deliverOperation.OnScoreChanged += HandleScoreChanged;
            if (deliverOperationP2 != null)
                deliverOperationP2.OnScoreChanged += HandleScoreChangedP2;
            if (roundTimerOperation != null)
            {
                roundTimerOperation.OnTimeChanged += HandleTimeChanged;
                roundTimerOperation.OnRoundEnded += HandleRoundEnded;
            }
        }

        private void OnDisable()
        {
            if (deliverOperation != null)
                deliverOperation.OnScoreChanged -= HandleScoreChanged;
            if (deliverOperationP2 != null)
                deliverOperationP2.OnScoreChanged -= HandleScoreChangedP2;
            if (roundTimerOperation != null)
            {
                roundTimerOperation.OnTimeChanged -= HandleTimeChanged;
                roundTimerOperation.OnRoundEnded -= HandleRoundEnded;
            }
        }

        private void HandleScoreChanged(ScoreState state)
        {
            scoreUI?.UpdateScore(state);
            if (state.DeliveredCount > lastDeliveredCount)
                corralAudio?.PlayDelivered();
            lastDeliveredCount = state.DeliveredCount;
        }

        private void HandleScoreChangedP2(ScoreState state)
        {
            scoreUI_P2?.UpdateScore(state);
            if (state.DeliveredCount > lastDeliveredCountP2)
                corralAudio?.PlayDelivered();
            lastDeliveredCountP2 = state.DeliveredCount;
        }

        private void HandleTimeChanged(RoundState state) => roundTimerUI?.UpdateTimer(state);

        private void HandleRoundEnded()
        {
            deliverOperation?.Lock();
            deliverOperationP2?.Lock();

            if (deliverOperation == null)
                return;

            if (matchMode == MatchMode.VersusSplitScreen && deliverOperationP2 != null)
            {
                VersusResult winner = versusWinnerOperation.Resolve(deliverOperation.CurrentScore, deliverOperationP2.CurrentScore);
                roundEndUI?.ShowVersus(deliverOperation.CurrentScore, deliverOperationP2.CurrentScore, winner);
                return;
            }

            roundEndUI?.Show(deliverOperation.CurrentScore);
        }
    }
}
