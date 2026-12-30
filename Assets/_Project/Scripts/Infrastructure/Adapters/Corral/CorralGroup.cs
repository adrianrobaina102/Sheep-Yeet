using SheepYeet.Architecture.Operations.Corral;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Corral
{
    public sealed class CorralGroup : MonoBehaviour
    {
        private const string Player1Label = "CORRAL J1";
        private const string Player2Label = "CORRAL J2";
        private static readonly Color Player1Color = new Color(0.35f, 0.8f, 1f, 1f);
        private static readonly Color Player2Color = new Color(1f, 0.45f, 0.45f, 1f);

        [SerializeField] private CorralSetup corralP1;
        [SerializeField] private CorralSetup corralP2;

        private DeliverSheepOperation activeOpP1;
        private DeliverSheepOperation activeOpP2;

        public void ConfigureSandbox()
        {
            if (corralP1 != null)
            {
                corralP1.SetTriggerActive(false);
                corralP1.SetVersusLabel(false, string.Empty, Color.white);
            }

            corralP2?.SetActive(false);
        }

        public void ConfigureRound(
            bool isVersus,
            bool allowCorralStealing,
            DeliverSheepOperation deliverOpP1,
            DeliverSheepOperation deliverOpP2)
        {
            activeOpP1 = deliverOpP1;
            activeOpP2 = deliverOpP2;
            ConfigureCorral(corralP1, true, isVersus, deliverOpP1, 0, allowCorralStealing, Player1Label, Player1Color);
            ConfigureCorral(corralP2, isVersus, isVersus, deliverOpP2, 1, allowCorralStealing, Player2Label, Player2Color);
        }

        public void SetScoreMultiplier(int multiplier)
        {
            activeOpP1?.SetScoreMultiplier(multiplier);
            activeOpP2?.SetScoreMultiplier(multiplier);
        }

        public void PlayDeliveredP1() => corralP1?.PlayDelivered();

        public void PlayDeliveredP2() => corralP2?.PlayDelivered();

        private static void ConfigureCorral(
            CorralSetup corral,
            bool isActive,
            bool showLabel,
            DeliverSheepOperation operation,
            int ownerPlayerIndex,
            bool allowStealing,
            string label,
            Color color)
        {
            if (corral == null)
                return;

            corral.SetActive(isActive);
            if (!isActive)
                return;

            if (operation != null)
                corral.Initialize(operation, ownerPlayerIndex, allowStealing);

            corral.SetVersusLabel(showLabel, label, color);
        }
    }
}
