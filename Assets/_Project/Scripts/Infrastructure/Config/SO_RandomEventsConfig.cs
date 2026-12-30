using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_RandomEventsConfig", menuName = "Sheep Yeet/Config/Random Events Config")]
    public sealed class SO_RandomEventsConfig : ScriptableObject
    {
        [Header("Activation By Mode")]
        [SerializeField, Tooltip("Dispara eventos aleatorios automáticamente en partidas Normal.")]
        private bool enableInNormal = true;

        [SerializeField, Tooltip("Dispara eventos automáticamente en modo Developer (si es false, se prueban con F1..F8 y R).")]
        private bool enableAutoInDeveloper;

        [SerializeField, Tooltip("Dispara eventos automáticamente en modo Sandbox.")]
        private bool enableInSandbox;

        [Header("Timing")]
        [SerializeField, Min(3f), Tooltip("Segundos mínimos de espera entre eventos.")]
        private float minIntervalSeconds = 20f;

        [SerializeField, Min(3f), Tooltip("Segundos máximos de espera entre eventos.")]
        private float maxIntervalSeconds = 35f;

        public float MinIntervalSeconds => minIntervalSeconds;
        public float MaxIntervalSeconds => Mathf.Max(minIntervalSeconds, maxIntervalSeconds);

        public bool IsAutoScheduleEnabled(GameMode mode)
        {
            return mode switch
            {
                GameMode.Normal => enableInNormal,
                GameMode.Developer => enableAutoInDeveloper,
                GameMode.Sandbox => enableInSandbox,
                _ => false
            };
        }
    }
}
