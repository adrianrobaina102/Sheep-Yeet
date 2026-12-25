using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class MeleeWeaponObject : MonoBehaviour
    {
        [SerializeField] private SO_MeleeWeapon config;
        [SerializeField] private Rigidbody rb;
        [SerializeField] private Collider worldCollider;
        [SerializeField] private AudioSource audioSource;

        public SO_MeleeWeapon Config => config;
        public int? SavedRemainingHits { get; set; }

        private Collider[] allColliders;

        private void Awake()
        {
            allColliders = GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < allColliders.Length; i++)
            {
                if (allColliders[i] != null)
                    allColliders[i].gameObject.layer = gameObject.layer;
            }
        }

        private void Reset()
        {
            rb = GetComponent<Rigidbody>();
            worldCollider = GetComponent<Collider>();
            audioSource = GetComponent<AudioSource>();
        }

        public void SetEquipped(bool equipped, Transform holdPoint)
        {
            if (allColliders == null || allColliders.Length == 0)
                allColliders = GetComponentsInChildren<Collider>(true);

            for (int i = 0; i < allColliders.Length; i++)
            {
                if (allColliders[i] != null)
                    allColliders[i].enabled = !equipped;
            }

            if (worldCollider != null)
                worldCollider.enabled = !equipped;

            if (rb != null)
            {
                rb.isKinematic = equipped;
                rb.useGravity = !equipped;
            }

            if (equipped && holdPoint != null)
            {
                transform.SetParent(holdPoint, false);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
                return;
            }

            transform.SetParent(null, true);
        }

        public void Drop(Vector3 worldPosition, Vector3 velocity)
        {
            SetEquipped(false, null);
            transform.position = worldPosition;
            if (rb != null)
                rb.linearVelocity = velocity;
        }

        public void PlaySwingSound()
        {
            if (audioSource != null && config != null && config.SwingClip != null)
                audioSource.PlayOneShot(config.SwingClip);
        }

        public void PlayHitFeedback(Vector3 hitPosition)
        {
            if (config == null)
                return;

            if (audioSource != null && config.HitClip != null)
                audioSource.PlayOneShot(config.HitClip);

            if (config.HitVfxPrefab != null)
            {
                GameObject vfx = Instantiate(config.HitVfxPrefab, hitPosition, Quaternion.identity);
                vfx.transform.localScale = Vector3.one * config.HitVfxScale;
                Destroy(vfx, 2f);
            }
        }
    }
}
