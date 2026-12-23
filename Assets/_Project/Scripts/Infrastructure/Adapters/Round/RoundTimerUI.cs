using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Round;
using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Round
{
    public sealed class RoundTimerUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private GameObject devOverlay;

        private RoundTimerOperation timerOperation;

        public void Initialize(RoundTimerOperation operation)
        {
            timerOperation = operation;
            if (timerOperation != null)
                UpdateTimer(timerOperation.State);
        }

        private void Update()
        {
            timerOperation?.Tick(Time.deltaTime);
        }

        public void UpdateTimer(RoundState state)
        {
            if (timerText == null)
                return;

            int totalSeconds = Mathf.CeilToInt(state.RemainingSeconds);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            string suffix = state.IsFinished ? " [FIN]" : state.IsPaused ? " [PAUSA]" : string.Empty;
            timerText.text = $"{minutes:00}:{seconds:00}{suffix}";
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
