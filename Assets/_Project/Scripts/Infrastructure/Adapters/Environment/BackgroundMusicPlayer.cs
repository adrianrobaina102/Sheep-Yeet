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
            ConfigureAndPlay(
                gameObject,
                musicSource,
                musicClip,
                volume,
                contextLabel,
                $"GameObject '{gameObject.name}' -> BackgroundMusicPlayer -> Music Clip / Music Source");
        }

        public static void ConfigureAndPlay(
            GameObject host,
            AudioSource existingSource,
            AudioClip clip,
            float targetVolume,
            string label,
            string inspectorPathHint = null)
        {
            if (host == null)
                return;

            // ¡Feliz Año Nuevo compi! Cuando metas las pistas en Assets/_Project/Audio/Music/
            // (una para Menú Principal y otra para Partida), asígnalas aquí o en tu AudioSource y quita este aviso.
            if (clip == null && (existingSource == null || existingSource.clip == null))
            {
                string targetHint = string.IsNullOrEmpty(inspectorPathHint)
                    ? $"GameObject '{host.name}'"
                    : inspectorPathHint;

                Debug.LogWarning(
                    $"[Music - {label}] ¡Feliz Año Nuevo compi! Falta asignar la música.\n" +
                    $"• Carpeta: Assets/_Project/Audio/Music/ (ej. BGM_MainMenu / BGM_RanchArena)\n" +
                    $"• Formatos recomendados: .ogg o .mp3 (también vale .wav)\n" +
                    $"• Dónde asignarla: {targetHint}\n" +
                    $"• Haz clic en este aviso para seleccionar el GameObject y quita este Debug.LogWarning cuando la añadas.",
                    host);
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
