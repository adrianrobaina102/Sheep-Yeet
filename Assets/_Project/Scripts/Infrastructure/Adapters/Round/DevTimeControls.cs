using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Round;
using SheepYeet.Infrastructure.Config;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SheepYeet.Infrastructure.Adapters.Round
{
    public sealed class DevTimeControls : MonoBehaviour
    {
        private const string DevHelpText = "[DEV] 1: Ocultar | +/-: Tiempo | P: Pausa | 9: Fin | F1-F7/R: Eventos | 0: Parar";

        private RoundTimerOperation timerOperation;
        private SO_RoundConfig config;
        private RoundTimerUI timerUI;
        private bool isSectionActive;

        public void Initialize(RoundTimerOperation timerOp, SO_RoundConfig roundConfig, RoundTimerUI ui)
        {
            timerOperation = timerOp;
            config = roundConfig;
            timerUI = ui;

            bool isDev = config != null && config.EffectiveMode == GameMode.Developer;
            enabled = isDev;
            isSectionActive = isDev;
            timerUI?.SetDevOverlayText(DevHelpText);
            timerUI?.SetDevOverlayVisible(isSectionActive);
        }

        private void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (Time.timeScale == 0f || timerOperation == null || config == null || Keyboard.current == null)
                return;

            if (WasAnyPressed(Key.Digit1, Key.Numpad1))
            {
                isSectionActive = !isSectionActive;
                timerUI?.SetDevOverlayVisible(isSectionActive);
                return;
            }

            if (!isSectionActive)
                return;

            if (WasAnyPressed(Key.Equals, Key.NumpadPlus))
                timerOperation.AddTime(config.DevTimeStepSeconds);
            else if (WasAnyPressed(Key.Minus, Key.NumpadMinus))
                timerOperation.AddTime(-config.DevTimeStepSeconds);
            else if (Keyboard.current[Key.P].wasPressedThisFrame)
                timerOperation.TogglePause();
            else if (WasAnyPressed(Key.Digit9, Key.Numpad9))
                timerOperation.ForceEnd();
#endif
        }

        private static bool WasAnyPressed(Key primary, Key secondary)
        {
            Keyboard kb = Keyboard.current;
            return kb[primary].wasPressedThisFrame || kb[secondary].wasPressedThisFrame;
        }
    }
}
