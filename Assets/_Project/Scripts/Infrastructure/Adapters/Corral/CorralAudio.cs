using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Corral
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class CorralAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip deliverSfx;

        private AudioSource audioSource;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.spatialBlend = 0f;
            audioSource.playOnAwake = false;
        }

        public void PlayDelivered()
        {
            if (deliverSfx != null && audioSource != null)
                audioSource.PlayOneShot(deliverSfx);
        }
    }
}
