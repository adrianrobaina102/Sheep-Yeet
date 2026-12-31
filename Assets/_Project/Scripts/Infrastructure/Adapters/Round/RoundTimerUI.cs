using System;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Round;
using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Round
{
    public sealed class RoundTimerUI : MonoBehaviour
    {
        private const float UrgentThresholdSeconds = 25f;
        private const float UrgentPulseSpeed = 6f;

        [SerializeField] private TMP_Text timerText;
        [SerializeField] private GameObject devOverlay;

        private RoundTimerOperation timerOperation;
        private Color baseColor = Color.white;
        private Vector3 baseScale = Vector3.one;
        private bool isUrgent;

        public event Action OnRoundEnded;

        private void Awake()
        {
            if (timerText != null)
            {
                baseColor = timerText.color;
                baseScale = timerText.transform.localScale;
            }
        }

        public void Initialize(RoundTimerOperation operation)
        {
            if (timerOperation != null)
                timerOperation.OnRoundEnded -= HandleRoundEnded;

            timerOperation = operation;
            if (timerOperation == null)
                return;

            timerOperation.OnRoundEnded += HandleRoundEnded;
            UpdateTimer(timerOperation.State);
        }

        private void OnDestroy()
        {
            if (timerOperation != null)
                timerOperation.OnRoundEnded -= HandleRoundEnded;
        }

        private void HandleRoundEnded() => OnRoundEnded?.Invoke();

        private void Update()
        {
            timerOperation?.Tick(Time.deltaTime);
            UpdateUrgentPulse();
        }

        public void UpdateTimer(RoundState state)
        {
            if (timerText == null)
                return;

            isUrgent = !state.IsFinished && !state.IsPaused && state.RemainingSeconds <= UrgentThresholdSeconds;
            int totalSeconds = Mathf.CeilToInt(state.RemainingSeconds);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            string suffix = state.IsFinished
                ? " [FIN]"
                : state.IsPaused
                    ? " [PAUSA]"
                    : isUrgent
                        ? " [¡RECTA FINAL!]"
                        : string.Empty;
            timerText.text = $"{minutes:00}:{seconds:00}{suffix}";

            if (!isUrgent)
                ResetTimerVisuals();
        }

        private void UpdateUrgentPulse()
        {
            if (!isUrgent || timerText == null)
                return;

            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * UrgentPulseSpeed);
            timerText.color = Color.Lerp(baseColor, new Color(1f, 0.25f, 0.2f, 1f), pulse);
            timerText.transform.localScale = baseScale * (1f + pulse * 0.14f);
        }

        private void ResetTimerVisuals()
        {
            if (timerText == null)
                return;

            timerText.color = baseColor;
            timerText.transform.localScale = baseScale;
        }

        public void SetDevOverlayVisible(bool visible)
        {
            if (devOverlay != null)
                devOverlay.SetActive(visible);
        }

        public void SetDevOverlayText(string text)
        {
            if (devOverlay == null)
                return;

            TMP_Text overlayText = devOverlay.GetComponentInChildren<TMP_Text>(true);
            if (overlayText != null)
                overlayText.text = text;
        }

        public void SetVisible(bool visible) => gameObject.SetActive(visible);
    }
}
