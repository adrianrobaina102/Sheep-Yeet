using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Round;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Environment
{
    public sealed class BackgroundMusicPlayer : MonoBehaviour
    {
        private const float UrgentThresholdSeconds = 30f;
        private const float CriticalThresholdSeconds = 10f;
        private const float UrgentPitch = 1.08f;
        private const float CriticalPitch = 1.14f;
        private const float UrgentVolumeMultiplier = 1.25f;
        private const float CriticalVolumeMultiplier = 1.40f;
        private const float FinishedVolumeMultiplier = 0f;
        private const float PitchTransitionRate = 0.12f;
        private const float VolumeTransitionRate = 0.20f;

        [SerializeField] private string contextLabel = "Menú Principal";
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioClip musicClip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.25f;

        private AudioSource activeSource;
        private RoundTimerOperation boundTimer;
        private float baseVolume;

        private void Awake()
        {
            baseVolume = Mathf.Clamp01(volume);
            activeSource = ConfigureAndPlay(
                gameObject,
                musicSource,
                musicClip,
                volume,
                contextLabel,
                $"GameObject '{gameObject.name}' -> BackgroundMusicPlayer -> Music Clip / Music Source");
        }

        private void Update()
        {
            if (boundTimer == null || activeSource == null)
                return;

            (float targetPitch, float targetVol) = ResolveDynamicTargets(boundTimer.State);
            float dt = Time.unscaledDeltaTime;
            activeSource.pitch = Mathf.MoveTowards(activeSource.pitch, targetPitch, dt * PitchTransitionRate);
            activeSource.volume = Mathf.MoveTowards(activeSource.volume, targetVol, dt * VolumeTransitionRate);
        }

        public void BindRoundTimer(RoundTimerOperation timerOperation)
        {
            boundTimer = timerOperation;
        }

        private (float pitch, float vol) ResolveDynamicTargets(RoundState state)
        {
            if (state.IsFinished)
                return (1f, Mathf.Clamp01(baseVolume * FinishedVolumeMultiplier));

            if (state.RemainingSeconds <= CriticalThresholdSeconds)
                return (CriticalPitch, Mathf.Clamp01(baseVolume * CriticalVolumeMultiplier));

            if (state.RemainingSeconds <= UrgentThresholdSeconds)
                return (UrgentPitch, Mathf.Clamp01(baseVolume * UrgentVolumeMultiplier));

            return (1f, baseVolume);
        }

        public static AudioSource ConfigureAndPlay(
            GameObject host,
            AudioSource existingSource,
            AudioClip clip,
            float targetVolume,
            string label,
            string inspectorPathHint = null)
        {
            if (host == null)
                return null;

            // ¡Feliz Año Nuevo compi! Cuando metas las pistas en Assets/_Project/Audio/Music/
            // (una para Menú Principal y otra para Partida), asígnalas aquí o en tu AudioSource y quita este aviso.
            if (clip == null && (existingSource == null || existingSource.clip == null))
            {
                Debug.LogWarning($"[Music - {label}] Falta asignar la música.", host);
                return null;
            }

            AudioSource source = existingSource != null ? existingSource : host.AddComponent<AudioSource>();
            if (source.clip == null)
                source.clip = clip;

            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = Mathf.Clamp01(targetVolume);
            if (!source.isPlaying)
                source.Play();

            return source;
        }
    }
}
