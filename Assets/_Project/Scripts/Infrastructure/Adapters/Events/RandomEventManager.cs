using System;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Events;
using SheepYeet.Infrastructure.Adapters.Round;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Events
{
    public sealed class RandomEventManager : MonoBehaviour
    {
        private const float DefaultMinInterval = 20f;
        private const float DefaultMaxInterval = 35f;

        [Header("Config & Wiring")]
        [SerializeField] private SO_RandomEventsConfig eventsConfig;
        [SerializeField] private SO_RoundConfig roundConfig;
        [SerializeField] private RoundTimerUI roundTimerUI;
        [SerializeField] private EventBannerUI bannerUI;

        [Header("Registered Events")]
        [SerializeField] private GameEventBehaviour[] eventEffects;

        private RandomEventOperation operation;
        private string activeEventId;

        public event Action<string, bool> OnEventActiveChanged;

        public int EventCount => eventEffects != null ? eventEffects.Length : 0;

        private void Awake()
        {
            if (eventEffects == null || eventEffects.Length == 0)
                eventEffects = GetComponentsInChildren<GameEventBehaviour>(true);

            GameMode mode = roundConfig != null ? roundConfig.EffectiveMode : GameMode.Normal;
            bool autoSchedule = eventsConfig != null
                ? eventsConfig.IsAutoScheduleEnabled(mode)
                : mode == GameMode.Normal;

            float minInterval = eventsConfig != null ? eventsConfig.MinIntervalSeconds : DefaultMinInterval;
            float maxInterval = eventsConfig != null ? eventsConfig.MaxIntervalSeconds : DefaultMaxInterval;

            operation = new RandomEventOperation(eventEffects, minInterval, maxInterval, autoSchedule);
            bannerUI?.Hide();
        }

        private void OnEnable()
        {
            if (roundTimerUI != null)
                roundTimerUI.OnRoundEnded += HandleRoundEnded;
            if (operation != null)
                operation.OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            if (roundTimerUI != null)
                roundTimerUI.OnRoundEnded -= HandleRoundEnded;
            if (operation != null)
                operation.OnStateChanged -= HandleStateChanged;
        }

        private void OnDestroy()
        {
            operation?.Lock();
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
                return;

            operation?.Tick(Time.deltaTime);
        }

        public bool TriggerRandom() => operation != null && operation.TriggerRandomNow();

        public bool TriggerByIndex(int index) => operation != null && operation.TriggerByIndex(index);

        public void StopActive() => operation?.StopActiveEvent();

        private void HandleRoundEnded() => operation?.Lock();

        private void HandleStateChanged(RandomEventState state)
        {
            if (!state.HasActiveEvent || state.ActiveIndex < 0 || state.ActiveIndex >= EventCount)
            {
                if (!string.IsNullOrEmpty(activeEventId))
                {
                    string endedId = activeEventId;
                    activeEventId = null;
                    OnEventActiveChanged?.Invoke(endedId, false);
                }

                bannerUI?.Hide();
                return;
            }

            RandomEventDefinition def = eventEffects[state.ActiveIndex].Definition;
            if (activeEventId != def.Id)
            {
                if (!string.IsNullOrEmpty(activeEventId))
                    OnEventActiveChanged?.Invoke(activeEventId, false);

                activeEventId = def.Id;
                OnEventActiveChanged?.Invoke(activeEventId, true);
            }

            bannerUI?.Show(def.DisplayName, state.ActiveRemainingSeconds, def.IsPositive, def.Subtitle);
        }
    }
}
