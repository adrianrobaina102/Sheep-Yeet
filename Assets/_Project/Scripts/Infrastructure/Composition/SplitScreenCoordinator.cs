using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Architecture.Operations.Round;
using SheepYeet.Infrastructure.Adapters.Corral;
using UnityEngine;

namespace SheepYeet.Infrastructure.Composition
{
    public sealed class SplitScreenCoordinator : MonoBehaviour
    {
        [Header("HUD")]
        [SerializeField] private RectTransform p1HudRoot;
        [SerializeField] private GameObject p2HudRoot;
        [SerializeField] private GameObject splitScreenDivider;
        [SerializeField] private GameObject p1IndicatorBar;

        [Header("Versus Corral (P1 & P2)")]
        [SerializeField] private CorralZone corralP1;
        [SerializeField] private GameObject corralP2Root;
        [SerializeField] private CorralZone corralP2;
        [SerializeField] private ScoreUI scoreUI_P2;

        public void Configure(
            MatchMode matchMode,
            bool isSandbox,
            PlayerSetup[] playerSetups,
            RoundTimerOperation timerOp,
            DeliverSheepOperation deliverOp2,
            bool infiniteWeapons)
        {
            bool isSplitScreen = matchMode != MatchMode.SinglePlayer;
            int activePlayers = isSplitScreen ? 2 : 1;

            ConfigureHud(isSplitScreen);
            ConfigurePlayers(playerSetups, activePlayers, timerOp, infiniteWeapons);
            ConfigureVersusCorral(matchMode == MatchMode.VersusSplitScreen && !isSandbox, deliverOp2);
        }

        private void ConfigureHud(bool isSplitScreen)
        {
            if (p1HudRoot != null)
                p1HudRoot.anchorMax = new Vector2(isSplitScreen ? 0.5f : 1f, 1f);

            if (p2HudRoot != null)
                p2HudRoot.SetActive(isSplitScreen);

            if (splitScreenDivider != null)
                splitScreenDivider.SetActive(isSplitScreen);

            if (p1IndicatorBar != null)
                p1IndicatorBar.SetActive(isSplitScreen);
        }

        private static void ConfigurePlayers(
            PlayerSetup[] playerSetups,
            int activePlayers,
            RoundTimerOperation timerOp,
            bool infiniteWeapons)
        {
            if (playerSetups == null)
                return;

            for (int i = 0; i < playerSetups.Length; i++)
            {
                if (playerSetups[i] == null)
                    continue;

                playerSetups[i].ConfigureSplitScreen(i, activePlayers);
                playerSetups[i].BindRoundTimer(timerOp);
                playerSetups[i].SetInfiniteWeaponDurability(infiniteWeapons);
            }
        }

        private void ConfigureVersusCorral(bool isVersusActive, DeliverSheepOperation deliverOp2)
        {
            if (corralP1 != null)
                corralP1.SetVersusLabel(isVersusActive, "CORRAL J1", new Color(0.35f, 0.8f, 1f, 1f));

            if (corralP2Root != null)
                corralP2Root.SetActive(isVersusActive);

            if (corralP2 != null)
            {
                corralP2.gameObject.SetActive(isVersusActive);
                if (isVersusActive && deliverOp2 != null)
                    corralP2.Initialize(deliverOp2);

                corralP2.SetVersusLabel(isVersusActive, "CORRAL J2", new Color(1f, 0.45f, 0.45f, 1f));
            }

            if (scoreUI_P2 != null)
            {
                scoreUI_P2.SetVisible(isVersusActive);
                if (isVersusActive && deliverOp2 != null)
                    scoreUI_P2.UpdateScore(deliverOp2.CurrentScore);
            }
        }
    }
}
