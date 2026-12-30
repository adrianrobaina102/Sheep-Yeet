using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Config;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SheepYeet.Infrastructure.Adapters.Events
{
    public sealed class DevEventControls : MonoBehaviour
    {
        private static readonly Key[] TriggerKeys =
        {
            Key.F1, Key.F2, Key.F3, Key.F4, Key.F5, Key.F6, Key.F7, Key.F8
        };

        [SerializeField] private RandomEventManager eventManager;
        [SerializeField] private SO_RoundConfig roundConfig;

        private void Awake()
        {
            bool isDev = roundConfig != null && roundConfig.EffectiveMode == GameMode.Developer;
            enabled = isDev;
        }

        private void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (Time.timeScale == 0f || eventManager == null || Keyboard.current == null)
                return;

            Keyboard kb = Keyboard.current;
            if (kb[Key.R].wasPressedThisFrame)
            {
                eventManager.TriggerRandom();
                return;
            }

            if (kb[Key.Digit0].wasPressedThisFrame || kb[Key.Numpad0].wasPressedThisFrame)
            {
                eventManager.StopActive();
                return;
            }

            for (int i = 0; i < TriggerKeys.Length; i++)
            {
                if (!kb[TriggerKeys[i]].wasPressedThisFrame)
                    continue;

                eventManager.TriggerByIndex(i);
                return;
            }
#endif
        }
    }
}
