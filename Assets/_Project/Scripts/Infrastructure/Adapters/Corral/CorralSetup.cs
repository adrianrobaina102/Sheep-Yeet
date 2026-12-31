using SheepYeet.Architecture.Operations.Corral;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Corral
{
    public sealed class CorralSetup : MonoBehaviour
    {
        [SerializeField] private CorralZone corralZone;
        [SerializeField] private CorralAudio corralAudio;

        public Transform DeliveryTarget => corralZone != null ? corralZone.transform : transform;

        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
            if (corralZone != null)
                corralZone.gameObject.SetActive(active);
        }

        public void SetTriggerActive(bool active)
        {
            if (corralZone != null)
                corralZone.gameObject.SetActive(active);
        }

        public void Initialize(DeliverSheepOperation operation, int ownerPlayerIndex = -1, bool allowStealing = false) =>
            corralZone?.Initialize(operation, ownerPlayerIndex, allowStealing);

        public void SetVersusLabel(bool visible, string text, Color color) =>
            corralZone?.SetVersusLabel(visible, text, color);

        public void PlayDelivered() => corralAudio?.PlayDelivered();
    }
}
