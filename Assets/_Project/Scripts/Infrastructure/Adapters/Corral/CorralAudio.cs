using System.Collections;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Corral
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class CorralAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip deliverSfx;
        [SerializeField, Range(0f, 1f)] private float volume = 0.12f;
        [SerializeField, Min(0.05f)] private float maxDurationSeconds = 0.28f;
        [SerializeField, Min(0.01f)] private float fadeOutSeconds = 0.06f;

        private AudioSource audioSource;
        private Coroutine playRoutine;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.spatialBlend = 0f;
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }

        public void PlayDelivered()
        {
            if (deliverSfx == null || audioSource == null || !gameObject.activeInHierarchy)
                return;

            if (playRoutine != null)
                StopCoroutine(playRoutine);

            playRoutine = StartCoroutine(PlayTrimmedRoutine());
        }

        private IEnumerator PlayTrimmedRoutine()
        {
            audioSource.Stop();
            audioSource.clip = deliverSfx;
            audioSource.time = 0f;
            audioSource.volume = volume;
            audioSource.Play();

            float fadeDuration = Mathf.Min(fadeOutSeconds, maxDurationSeconds * 0.5f);
            float holdDuration = Mathf.Max(0f, maxDurationSeconds - fadeDuration);
            if (holdDuration > 0f)
                yield return new WaitForSecondsRealtime(holdDuration);

            float elapsed = 0f;
            while (elapsed < fadeDuration && audioSource.isPlaying)
            {
                elapsed += Time.unscaledDeltaTime;
                audioSource.volume = Mathf.Lerp(volume, 0f, Mathf.Clamp01(elapsed / fadeDuration));
                yield return null;
            }

            audioSource.Stop();
            audioSource.volume = volume;
            playRoutine = null;
        }
    }
}
