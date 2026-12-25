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

        private DeliverSheepOperation deliverOperation;
        private RoundTimerOperation roundTimerOperation;
        private int lastDeliveredCount;

        private void Awake()
        {
            if (roundConfig != null && roundConfig.EffectiveMode == GameMode.Sandbox)
            {
                SetupSandboxMode();
                return;
            }

            SetupRoundMode();
        }

        private void SetupSandboxMode()
        {
            if (corralZone != null)
                corralZone.gameObject.SetActive(false);

            scoreUI?.SetVisible(false);
            roundTimerUI?.SetDevOverlayVisible(false);
            roundTimerUI?.SetVisible(false);
            roundEndUI?.Hide();
            devTimeControls?.Initialize(null, roundConfig, roundTimerUI);
            BindPlayers(true);
        }

        private void SetupRoundMode()
        {
            deliverOperation = new DeliverSheepOperation();
            float initialSeconds = roundConfig != null ? roundConfig.RoundDurationSeconds : DefaultRoundSeconds;
            roundTimerOperation = new RoundTimerOperation(initialSeconds);

            corralZone?.Initialize(deliverOperation);
            scoreUI?.SetVisible(true);
            scoreUI?.UpdateScore(deliverOperation.CurrentScore);
            roundTimerUI?.SetVisible(true);
            roundTimerUI?.Initialize(roundTimerOperation);
            roundEndUI?.Hide();
            devTimeControls?.Initialize(roundTimerOperation, roundConfig, roundTimerUI);

            bool infiniteWeapons = roundConfig != null && roundConfig.EffectiveMode != GameMode.Normal;
            BindPlayers(infiniteWeapons);
        }

        private void BindPlayers(bool infiniteWeapons)
        {
            if (playerSetups == null)
                return;

            for (int i = 0; i < playerSetups.Length; i++)
            {
                if (playerSetups[i] == null)
                    continue;

                playerSetups[i].BindRoundTimer(roundTimerOperation);
                playerSetups[i].SetInfiniteWeaponDurability(infiniteWeapons);
            }
        }

        private void OnEnable()
        {
            if (deliverOperation != null)
                deliverOperation.OnScoreChanged += HandleScoreChanged;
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

        private void HandleTimeChanged(RoundState state) => roundTimerUI?.UpdateTimer(state);

        private void HandleRoundEnded()
        {
            deliverOperation?.Lock();
            if (deliverOperation != null)
                roundEndUI?.Show(deliverOperation.CurrentScore);
        }
    }
}
