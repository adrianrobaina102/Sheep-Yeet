using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class SheepAudio : MonoBehaviour
    {
        private const float MeleeHitBleatVolumeScale = 1.5f;

        [SerializeField] private SO_SheepConfig config;

        private AudioSource audioSource;
        private float bleatTimer;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.minDistance = 4f;
            ResetTimer();
        }

        private void Update()
        {
            if (config == null || config.BleatClips == null || config.BleatClips.Length == 0)
                return;

            bleatTimer -= Time.deltaTime;
            if (bleatTimer > 0f)
                return;

            PlayBleat();
            ResetTimer();
        }

        public void PlayHitBleat() => PlayBleat(MeleeHitBleatVolumeScale);

        public void PlayBleat(float volumeScale = 1f)
        {
            if (this == null || audioSource == null || config == null || config.BleatClips == null || config.BleatClips.Length == 0)
                return;

            AudioClip clip = config.BleatClips[Random.Range(0, config.BleatClips.Length)];
            if (clip == null)
                return;

            audioSource.pitch = 1f + Random.Range(-config.PitchVariation, config.PitchVariation);
            audioSource.PlayOneShot(clip, volumeScale);
        }

        private void ResetTimer()
        {
            if (config == null)
                return;

            bleatTimer = Random.Range(config.MinBleatInterval, config.MaxBleatInterval);
        }
    }
}
