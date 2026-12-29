using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Common;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    public sealed class ScreamerGoat : MonoBehaviour, ISheepAbility
    {
        private const int MaxAffectedSheep = 16;

        [SerializeField] private SO_ScreamerGoat config;

        private readonly Collider[] playerBuffer = new Collider[1];
        private readonly Collider[] sheepBuffer = new Collider[MaxAffectedSheep];
        private AudioSource audioSource;
        private SheepMovement movement;
        private float cooldownTimer;
        private bool isDisabled;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            movement = GetComponent<SheepMovement>();
        }

        private void Update()
        {
            if (isDisabled || config == null || SheepMovement.IsGlobalNapActive || !CanScreamInCurrentState())
                return;

            if (cooldownTimer > 0f)
            {
                cooldownTimer -= Time.deltaTime;
                return;
            }

            if (IsPlayerInRange())
                Scream();
        }

        private bool CanScreamInCurrentState() =>
            movement == null || movement.CurrentState == SheepState.Idle || movement.CurrentState == SheepState.Flee;

        public void OnReleased()
        {
            if (!isDisabled && config != null && cooldownTimer <= 0f)
                Scream();
        }

        public void OnDelivered()
        {
            isDisabled = true;
        }

        public void OnUndelivered()
        {
            isDisabled = false;
        }

        private bool IsPlayerInRange()
        {
            if (movement == null || movement.Config == null)
                return false;

            int hits = Physics.OverlapSphereNonAlloc(
                transform.position,
                config.ScreamRadius,
                playerBuffer,
                movement.Config.PlayerLayer,
                QueryTriggerInteraction.Ignore);
            return hits > 0;
        }

        private void Scream()
        {
            cooldownTimer = config.ScreamCooldown;
            PlayScreamAudio();
            VfxSpawner.Spawn(config.ScreamVfxPrefab, transform.position, config.VfxLifetime);

            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                config.ScreamRadius,
                sheepBuffer,
                config.AffectedSheepLayer,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
                ScareSheep(sheepBuffer[i]);
        }

        private void PlayScreamAudio()
        {
            if (config.ScreamSfx == null)
                return;

            if (audioSource != null)
            {
                audioSource.pitch = Random.Range(config.MinScreamPitch, config.MaxScreamPitch);
                audioSource.PlayOneShot(config.ScreamSfx);
                return;
            }

            AudioSource.PlayClipAtPoint(config.ScreamSfx, transform.position);
        }

        private void ScareSheep(Collider hit)
        {
            SheepObject sheep = hit.GetComponentInParent<SheepObject>();
            if (sheep == null || sheep.gameObject == gameObject || sheep.Model.IsDelivered)
                return;

            sheep.GetComponent<SheepMovement>()?.PanicAwayFrom(transform.position, config.PanicDuration);
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null)
                return;

            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, config.ScreamRadius);
        }
    }
}
