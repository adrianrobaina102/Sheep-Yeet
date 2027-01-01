using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Environment
{
    public sealed class BackgroundMusicPlayer : MonoBehaviour
    {
        [SerializeField] private string contextLabel = "Menú Principal";
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioClip musicClip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.25f;

        private void Awake()
        {
            ConfigureAndPlay(gameObject, musicSource, musicClip, volume, contextLabel);
        }

        public static void ConfigureAndPlay(
            GameObject host,
            AudioSource existingSource,
            AudioClip clip,
            float targetVolume,
            string label)
        {
            if (host == null)
                return;

            // ¡Feliz Año Nuevo compi! Cuando metas las pistas en Assets/_Project/Audio/Music/
            // (una para Menú Principal y otra para Partida), asígnalas aquí o en tu AudioSource y quita este aviso.
            if (clip == null && (existingSource == null || existingSource.clip == null))
            {
                Debug.Log($"[Music - {label}] ¡Feliz Año Nuevo compi! Cambia este AudioSource / asigna tu clip de música y quita este Debug.Log.");
                return;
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
        }
    }
}
