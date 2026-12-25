using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class WeaponDurabilityUI : MonoBehaviour
    {
        private static readonly Color InfiniteColor = new Color(0.45f, 0.90f, 1f, 1f);
        private static readonly Color HighColor = new Color(0.35f, 0.92f, 0.45f, 1f);
        private static readonly Color MediumColor = new Color(1f, 0.80f, 0.25f, 1f);
        private static readonly Color LowColor = new Color(0.95f, 0.32f, 0.32f, 1f);

        [SerializeField] private TMP_Text statusText;

        private void Awake() => Hide();

        public void Show(string weaponName, int remainingHits, int maxHits, bool isInfinite)
        {
            if (statusText == null)
                return;

            statusText.gameObject.SetActive(true);
            if (isInfinite || maxHits <= 0)
            {
                statusText.text = $"{weaponName}: \u221E";
                statusText.color = InfiniteColor;
                return;
            }

            statusText.text = $"{weaponName}: {remainingHits}/{maxHits}";
            float ratio = (float)remainingHits / maxHits;
            statusText.color = ratio > 0.5f ? HighColor : (ratio > 0.25f ? MediumColor : LowColor);
        }

        public void Hide()
        {
            if (statusText != null)
                statusText.gameObject.SetActive(false);
        }
    }
}
