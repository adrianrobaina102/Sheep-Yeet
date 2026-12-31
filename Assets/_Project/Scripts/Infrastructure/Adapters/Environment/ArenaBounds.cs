using System.Collections.Generic;
using SheepYeet.Infrastructure.Adapters.Bot;
using SheepYeet.Infrastructure.Adapters.Events;
using SheepYeet.Infrastructure.Adapters.Player;
using SheepYeet.Infrastructure.Adapters.Sheep;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Environment
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class ArenaBounds : MonoBehaviour
    {
        private const string SecretEventTitle = "¿A dónde vas, listillo?";
        private const string SecretEventSubtitle = "Las vallas están por algo. Piernas de gelatina activadas.";
        private const string BotRingOutTitle = "¡BOT EXPULSADO!";
        private const string BotRingOutSubtitle = "Lo mandaste al rancho vecino: +1.000.000 pts para ti.";
        private const float BotRingOutBannerDuration = 3.5f;

        private sealed class ActivePunishment
        {
            public PlayerMovement Player;
            public float RemainingSeconds;
        }

        [Header("Player Out-Of-Bounds")]
        [SerializeField] private EventBannerUI bannerUI;
        [SerializeField] private Vector3 respawnPosition = new Vector3(0f, 2.5f, 0f);
        [SerializeField, Min(0.5f)] private float punishmentDuration = 4f;
        [SerializeField, Range(0.2f, 1f)] private float punishmentSpeedMultiplier = 0.35f;

        private readonly List<ActivePunishment> activePunishments = new List<ActivePunishment>();
        private BoxCollider boundsCollider;
        private float botRingOutBannerTimer;

        private void Awake()
        {
            boundsCollider = GetComponent<BoxCollider>();
            boundsCollider.isTrigger = true;
        }

        private void Update()
        {
            if (botRingOutBannerTimer > 0f)
            {
                botRingOutBannerTimer -= Time.deltaTime;
                if (botRingOutBannerTimer <= 0f && bannerUI != null && bannerUI.IsShowingEvent(BotRingOutTitle))
                    bannerUI.Hide();
            }

            if (activePunishments.Count == 0)
                return;

            float maxRemaining = 0f;
            for (int i = activePunishments.Count - 1; i >= 0; i--)
            {
                ActivePunishment entry = activePunishments[i];
                entry.RemainingSeconds -= Time.deltaTime;
                if (entry.RemainingSeconds <= 0f || entry.Player == null)
                {
                    RestorePlayer(entry.Player);
                    activePunishments.RemoveAt(i);
                    continue;
                }

                if (entry.RemainingSeconds > maxRemaining)
                    maxRemaining = entry.RemainingSeconds;
            }

            UpdateSecretBanner(maxRemaining);
        }

        private void OnDisable()
        {
            for (int i = 0; i < activePunishments.Count; i++)
                RestorePlayer(activePunishments[i].Player);

            activePunishments.Clear();
            HideSecretBannerIfOwned();
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.isTrigger)
                return;

            PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
            if (player != null)
            {
                PunishEscapedPlayer(player);
                return;
            }

            BotFarmerAI bot = other.GetComponentInParent<BotFarmerAI>();
            if (bot != null)
            {
                bot.HandleRingOut();
                ShowBotRingOutBanner();
                return;
            }

            SheepObject animal = other.GetComponentInParent<SheepObject>();
            if (animal != null)
            {
                if (!animal.IsHeld)
                    Destroy(animal.gameObject);
                return;
            }

            MeleeWeaponObject weapon = other.GetComponentInParent<MeleeWeaponObject>();
            if (weapon != null)
            {
                Rigidbody body = weapon.GetComponent<Rigidbody>();
                if (body != null && !body.isKinematic)
                    Destroy(weapon.gameObject);
            }
        }

        private void PunishEscapedPlayer(PlayerMovement player)
        {
            if (IsPunished(player))
                return;

            player.GetComponent<PlayerGrab>()?.ForceDrop();
            TeleportToArena(player);

            player.SetSpeedMultiplier(punishmentSpeedMultiplier);
            player.SetControlsInverted(true);
            player.ApplyKnockback(0.25f);

            activePunishments.Add(new ActivePunishment
            {
                Player = player,
                RemainingSeconds = punishmentDuration
            });

            ShowSecretBanner(punishmentDuration);
        }

        private void TeleportToArena(PlayerMovement player)
        {
            if (player.Body != null)
            {
                player.Body.linearVelocity = Vector3.zero;
                player.Body.angularVelocity = Vector3.zero;
                player.Body.position = respawnPosition;
            }

            player.transform.position = respawnPosition;
        }

        private bool IsPunished(PlayerMovement player)
        {
            for (int i = 0; i < activePunishments.Count; i++)
            {
                if (activePunishments[i].Player == player)
                    return true;
            }
            return false;
        }

        private static void RestorePlayer(PlayerMovement player)
        {
            if (player == null)
                return;

            player.SetSpeedMultiplier(1f);
            player.SetControlsInverted(false);
        }

        private void ShowSecretBanner(float remainingSeconds)
        {
            if (bannerUI == null)
                return;

            if (!bannerUI.HasActiveBanner || bannerUI.IsShowingEvent(SecretEventTitle))
                bannerUI.Show(SecretEventTitle, remainingSeconds, false, SecretEventSubtitle);
        }

        private void UpdateSecretBanner(float maxRemaining)
        {
            if (bannerUI == null || !bannerUI.IsShowingEvent(SecretEventTitle))
                return;

            if (maxRemaining > 0f)
                bannerUI.Show(SecretEventTitle, maxRemaining, false, SecretEventSubtitle);
            else
                bannerUI.Hide();
        }

        private void ShowBotRingOutBanner()
        {
            if (bannerUI == null)
                return;

            if (!bannerUI.HasActiveBanner || bannerUI.IsShowingEvent(BotRingOutTitle))
            {
                bannerUI.Show(BotRingOutTitle, BotRingOutBannerDuration, true, BotRingOutSubtitle);
                botRingOutBannerTimer = BotRingOutBannerDuration;
            }
        }

        private void HideSecretBannerIfOwned()
        {
            if (bannerUI != null && (bannerUI.IsShowingEvent(SecretEventTitle) || bannerUI.IsShowingEvent(BotRingOutTitle)))
                bannerUI.Hide();
        }

        private void OnDrawGizmosSelected()
        {
            BoxCollider box = boundsCollider != null ? boundsCollider : GetComponent<BoxCollider>();
            if (box == null)
                return;

            Gizmos.color = new Color(1f, 0.8f, 0.1f, 0.7f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}
