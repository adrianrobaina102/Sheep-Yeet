using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Events
{
    public sealed class EventBannerUI : MonoBehaviour
    {
        [SerializeField] private GameObject bannerRoot;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField] private Color positiveColor = new Color(0.42f, 0.95f, 0.48f, 1f);
        [SerializeField] private Color chaosColor = new Color(1f, 0.38f, 0.25f, 1f);

        private void Awake() => Hide();

        public void Show(string eventName, float remainingSeconds, bool isPositive, string ironicMessage = "")
        {
            SetRootActive(true);
            if (bannerText == null)
                return;

            string tag = isPositive ? "EVENTO" : "CAOS";
            int seconds = Mathf.CeilToInt(remainingSeconds);
            string header = seconds > 0
                ? $"[{tag}] {eventName} ({seconds}s)"
                : $"[{tag}] {eventName}";

            bannerText.color = isPositive ? positiveColor : chaosColor;
            bannerText.text = string.IsNullOrWhiteSpace(ironicMessage)
                ? header
                : $"{header}\n<size=68%><color=#FFF4D2><i>{ironicMessage}</i></color></size>";
        }

        public void Hide()
        {
            SetRootActive(false);
        }

        private void SetRootActive(bool active)
        {
            if (bannerRoot != null)
                bannerRoot.SetActive(active);
            else if (bannerText != null)
                bannerText.gameObject.SetActive(active);
        }
    }
}
