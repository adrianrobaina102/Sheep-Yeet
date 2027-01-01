using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Architecture.Operations.Round;
using SheepYeet.Infrastructure.Adapters.Bot;
using SheepYeet.Infrastructure.Adapters.Corral;
using SheepYeet.Infrastructure.Adapters.Environment;
using SheepYeet.Infrastructure.Adapters.Round;
using SheepYeet.Infrastructure.Adapters.Settings;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Composition
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        private const float DefaultRoundSeconds = 120f;

        [Header("Players & Systems")]
        [SerializeField] private PlayerSetup[] playerSetups;
        [SerializeField] private CorralGroup corralGroup;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private BotCoordinator botCoordinator;

        [Header("Round Config & UI")]
        [SerializeField] private SO_RoundConfig roundConfig;
        [SerializeField] private RoundTimerUI roundTimerUI;
        [SerializeField] private DevTimeControls devTimeControls;
        [SerializeField] private SplitScreenCoordinator splitScreenCoordinator;
        [SerializeField] private BackgroundMusicPlayer backgroundMusicPlayer;

        private void Awake()
        {
            MatchMode defaultMode = roundConfig != null ? roundConfig.MatchMode : MatchMode.SinglePlayer;
            MatchMode matchMode = PlayerPrefs.HasKey("SelectedMatchMode")
                ? (MatchMode)PlayerPrefs.GetInt("SelectedMatchMode")
                : defaultMode;
            GameMode gameMode = roundConfig != null ? roundConfig.EffectiveMode : GameMode.Normal;
            bool isSandbox = gameMode == GameMode.Sandbox;
            bool infiniteWeapons = gameMode != GameMode.Normal;

            SettingsMenuUI sharedSettings = FindSharedSettingsMenu();

            if (isSandbox)
            {
                SetupSandbox(matchMode, gameMode, infiniteWeapons, sharedSettings);
                return;
            }

            SetupRound(matchMode, gameMode, infiniteWeapons, sharedSettings);
        }

        private void SetupSandbox(MatchMode matchMode, GameMode gameMode, bool infiniteWeapons, SettingsMenuUI sharedSettings)
        {
            corralGroup?.ConfigureSandbox();
            devTimeControls?.Initialize(null, roundConfig, roundTimerUI);
            splitScreenCoordinator?.Configure(matchMode, playerSetups, null, infiniteWeapons, sharedSettings);
            gameManager?.InitializeSandbox(matchMode, gameMode, sharedSettings);
        }

        private void SetupRound(MatchMode matchMode, GameMode gameMode, bool infiniteWeapons, SettingsMenuUI sharedSettings)
        {
            bool isVersus = matchMode == MatchMode.VersusSplitScreen;
            bool willUseBots = !isVersus && botCoordinator != null && botCoordinator.CanSpawnBots;
            bool hasOpponentTeam = isVersus || willUseBots;

            var recordOperation = new RecordRoundResultOperation(new JsonRoundRecordRepository());
            var deliverOperation = new DeliverSheepOperation();
            DeliverSheepOperation deliverOperationP2 = hasOpponentTeam ? new DeliverSheepOperation() : null;

            float initialSeconds = roundConfig != null ? roundConfig.RoundDurationSeconds : DefaultRoundSeconds;
            var roundTimerOperation = new RoundTimerOperation(initialSeconds);

            bool allowStealing = roundConfig == null || roundConfig.AllowCorralStealing;
            string p1CorralLabel = isVersus ? "CORRAL J1" : (matchMode == MatchMode.CoopSplitScreen ? "CORRAL EQUIPO" : "TU CORRAL");
            string p2CorralLabel = isVersus ? "CORRAL J2" : (matchMode == MatchMode.CoopSplitScreen ? "CORRAL BOTS" : "CORRAL BOT");
            corralGroup?.ConfigureRound(hasOpponentTeam, allowStealing, deliverOperation, deliverOperationP2, p1CorralLabel, p2CorralLabel);

            devTimeControls?.Initialize(roundTimerOperation, roundConfig, roundTimerUI);
            splitScreenCoordinator?.Configure(matchMode, playerSetups, roundTimerOperation, infiniteWeapons, sharedSettings);
            backgroundMusicPlayer?.BindRoundTimer(roundTimerOperation);

            bool botsActive = botCoordinator != null &&
                              botCoordinator.InitializeAndSpawn(matchMode, corralGroup, playerSetups, deliverOperation, deliverOperationP2, roundTimerOperation);

            gameManager?.InitializeRound(
                matchMode,
                gameMode,
                botsActive,
                deliverOperation,
                deliverOperationP2,
                roundTimerOperation,
                recordOperation,
                sharedSettings);
        }

        private SettingsMenuUI FindSharedSettingsMenu()
        {
            return playerSetups != null && playerSetups.Length > 0 && playerSetups[0] != null
                ? playerSetups[0].SettingsMenu
                : null;
        }
    }
}
