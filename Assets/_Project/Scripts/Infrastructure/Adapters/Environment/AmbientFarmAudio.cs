using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Environment
{
    public sealed class AmbientFarmAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip customAmbientClip;
        [SerializeField, Range(0f, 0.25f)] private float volume = 0.04f;

        [Header("Background Music")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioClip backgroundMusicClip;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.25f;

        private AudioClip proceduralBreeze;

        private void Awake()
        {
            SetupAmbientAudio();
            SetupBackgroundMusic();
        }

        private void SetupAmbientAudio()
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = volume;

            if (customAmbientClip != null)
            {
                source.clip = customAmbientClip;
                source.Play();
                return;
            }

            proceduralBreeze = CreateGentleBreezeClip();
            source.clip = proceduralBreeze;
            source.Play();
        }

        private void SetupBackgroundMusic()
        {
            // ¡Feliz Año Nuevo compi! Cuando metas la música de fondo en Assets/_Project/Audio/Music/,
            // cambia/asigna este musicSource o backgroundMusicClip en el Inspector y quita este comentario y el Debug.Log.
            if (backgroundMusicClip == null && (musicSource == null || musicSource.clip == null))
            {
                Debug.Log("[Music] ¡Feliz Año Nuevo compi! Cambia este AudioSource / asigna tu clip de música de fondo y quita este Debug.Log.");
                return;
            }

            AudioSource targetSource = musicSource != null ? musicSource : gameObject.AddComponent<AudioSource>();
            if (targetSource.clip == null)
                targetSource.clip = backgroundMusicClip;

            targetSource.loop = true;
            targetSource.playOnAwake = false;
            targetSource.spatialBlend = 0f;
            targetSource.volume = musicVolume;
            if (!targetSource.isPlaying)
                targetSource.Play();
        }

        private static AudioClip CreateGentleBreezeClip()
        {
            const int sampleRate = 22050;
            const int durationSeconds = 8;
            int sampleCount = sampleRate * durationSeconds;
            float[] samples = new float[sampleCount];

            System.Random rng = new System.Random(42);
            float lp1 = 0f;
            float lp2 = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp1 = lp1 * 0.985f + white * 0.015f;
                lp2 = lp2 * 0.97f + lp1 * 0.03f;

                float t = i / (float)sampleRate;
                float gust = 0.55f + 0.45f * Mathf.Sin(t * (2f * Mathf.PI / durationSeconds) * 2f);
                samples[i] = lp2 * gust * 2.5f;
            }

            // Crossfade seam so the 8s loop has zero click
            int fadeSamples = sampleRate / 4;
            for (int i = 0; i < fadeSamples; i++)
            {
                float w = i / (float)fadeSamples;
                int tailIdx = sampleCount - fadeSamples + i;
                float blended = samples[i] * w + samples[tailIdx] * (1f - w);
                samples[i] = blended;
            }

            AudioClip clip = AudioClip.Create("ProceduralFarmBreeze", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void OnDestroy()
        {
            if (proceduralBreeze != null)
                Destroy(proceduralBreeze);
        }
    }
}
