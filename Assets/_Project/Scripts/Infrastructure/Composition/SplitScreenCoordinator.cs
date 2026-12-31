using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Round;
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

        public void Configure(
            MatchMode matchMode,
            PlayerSetup[] playerSetups,
            RoundTimerOperation timerOp,
            bool infiniteWeapons)
        {
            bool isSplitScreen = matchMode != MatchMode.SinglePlayer;
            int activePlayers = isSplitScreen ? 2 : 1;

            ConfigureHud(isSplitScreen);
            ConfigurePlayers(matchMode, playerSetups, activePlayers, timerOp, infiniteWeapons);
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
            MatchMode matchMode,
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

                int teamIndex = matchMode == MatchMode.VersusSplitScreen ? i : 0;
                playerSetups[i].ConfigureSplitScreen(i, activePlayers, teamIndex);
                playerSetups[i].BindRoundTimer(timerOp);
                playerSetups[i].SetInfiniteWeaponDurability(infiniteWeapons);
            }
        }
    }
}
