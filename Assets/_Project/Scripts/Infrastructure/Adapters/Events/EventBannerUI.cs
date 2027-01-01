using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SheepYeet.Infrastructure.Adapters.Events
{
    public sealed class EventBannerUI : MonoBehaviour
    {
        private const float PopStartScale = 1.24f;
        private const float PopDuration = 0.28f;
        private const int SampleRate = 22050;

        [SerializeField] private GameObject bannerRoot;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField] private Color positiveColor = new Color(0.42f, 0.95f, 0.48f, 1f);
        [SerializeField] private Color chaosColor = new Color(1f, 0.38f, 0.25f, 1f);
        [SerializeField] private AudioClip positiveSfx;
        [SerializeField] private AudioClip chaosSfx;

        private GameObject backdropRoot;
        private AudioSource audioSource;
        private AudioClip generatedPositiveClip;
        private AudioClip generatedChaosClip;
        private string activeEventName;
        private float popTimer;

        public bool HasActiveBanner => !string.IsNullOrEmpty(activeEventName);
        public bool IsShowingEvent(string eventName) => string.Equals(activeEventName, eventName);

        private void Awake()
        {
            if (string.IsNullOrEmpty(activeEventName))
                Hide();
        }

        private void OnDestroy()
        {
            if (generatedPositiveClip != null)
                Destroy(generatedPositiveClip);
            if (generatedChaosClip != null)
                Destroy(generatedChaosClip);
        }

        private void Update()
        {
            if (popTimer <= 0f || bannerText == null)
                return;

            popTimer = Mathf.Max(0f, popTimer - Time.unscaledDeltaTime);
            float t = 1f - (popTimer / PopDuration);
            float scale = Mathf.Lerp(PopStartScale, 1f, t);
            bannerText.transform.localScale = Vector3.one * scale;
        }

        public void Show(string eventName, float remainingSeconds, bool isPositive, string ironicMessage = "")
        {
            bool isNewEvent = !string.Equals(activeEventName, eventName);
            activeEventName = eventName;

            EnsureVisuals();
            SetRootActive(true);

            if (isNewEvent)
                TriggerAlert(isPositive);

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
            activeEventName = null;
            popTimer = 0f;
            if (bannerText != null)
                bannerText.transform.localScale = Vector3.one;
            SetRootActive(false);
        }

        private void TriggerAlert(bool isPositive)
        {
            popTimer = PopDuration;
            if (bannerText != null)
                bannerText.transform.localScale = Vector3.one * PopStartScale;

            AudioClip clip = ResolveClip(isPositive);
            if (audioSource != null && clip != null)
                audioSource.PlayOneShot(clip, 0.85f);
        }

        private AudioClip ResolveClip(bool isPositive)
        {
            if (isPositive)
                return positiveSfx != null ? positiveSfx : generatedPositiveClip;

            return chaosSfx != null ? chaosSfx : generatedChaosClip;
        }

        private void EnsureVisuals()
        {
            if (audioSource == null)
            {
                Transform host = transform.parent != null ? transform.parent : transform;
                GameObject audioGo = new GameObject("EventBannerAudio", typeof(AudioSource));
                audioGo.transform.SetParent(host, false);
                audioSource = audioGo.GetComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 0f;
            }

            if (generatedPositiveClip == null)
                generatedPositiveClip = CreateTonePairClip("EventPositiveSfx", 523.25f, 783.99f);
            if (generatedChaosClip == null)
                generatedChaosClip = CreateTonePairClip("EventChaosSfx", 349.23f, 220f);

            if (backdropRoot == null)
                CreateBackdrop();
        }

        private void CreateBackdrop()
        {
            GameObject targetRoot = bannerRoot != null ? bannerRoot : gameObject;
            if (targetRoot.transform.parent == null || !(targetRoot.transform is RectTransform srcRect))
                return;

            backdropRoot = new GameObject("EventBannerBackdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform bgRect = backdropRoot.GetComponent<RectTransform>();
            bgRect.SetParent(srcRect.parent, false);
            bgRect.SetSiblingIndex(srcRect.GetSiblingIndex());
            bgRect.anchorMin = srcRect.anchorMin;
            bgRect.anchorMax = srcRect.anchorMax;
            bgRect.pivot = srcRect.pivot;
            bgRect.anchoredPosition = srcRect.pivot.y > 0.9f
                ? srcRect.anchoredPosition + new Vector2(0f, 6f)
                : srcRect.anchoredPosition;
            float clampedWidth = Mathf.Min(srcRect.sizeDelta.x, 640f);
            srcRect.sizeDelta = new Vector2(clampedWidth, srcRect.sizeDelta.y);
            bgRect.sizeDelta = new Vector2(clampedWidth + 24f, srcRect.sizeDelta.y + 12f);

            Image img = backdropRoot.GetComponent<Image>();
            img.color = new Color(0.05f, 0.06f, 0.1f, 0.72f);
            img.raycastTarget = false;
        }

        private void SetRootActive(bool active)
        {
            if (backdropRoot != null)
                backdropRoot.SetActive(active);

            if (bannerRoot != null)
                bannerRoot.SetActive(active);
            else if (bannerText != null)
                bannerText.gameObject.SetActive(active);
        }

        private static AudioClip CreateTonePairClip(string clipName, float firstHz, float secondHz)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * 0.28f);
            int half = totalSamples / 2;
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float freq = i < half ? firstHz : secondHz;
                int local = i < half ? i : i - half;
                float env = 1f - (local / (float)half);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * (i / (float)SampleRate)) * env * 0.35f;
            }

            AudioClip clip = AudioClip.Create(clipName, totalSamples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
