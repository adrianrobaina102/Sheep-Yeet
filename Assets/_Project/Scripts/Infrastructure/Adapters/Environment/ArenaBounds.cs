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
        private const string KnockbackEscapeTitle = "¡Por los pelos!";
        private const string KnockbackEscapeSubtitle = "Te sacaron a golpes. Respawn limpio, sin castigo.";
        private const string BotRingOutTitle = "¡BOT EXPULSADO!";
        private const string BotRingOutSubtitle = "Lo mandaste al rancho vecino: +509 pts. ¡Dice que no vuelve a pasar!";
        private const float TemporaryBannerDuration = 3.5f;
        private const float KnockbackGraceWindowSeconds = 2.5f;
        private const float PlayerRespawnCooldownSeconds = 1.5f;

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
        private readonly Dictionary<PlayerMovement, float> lastRespawnTimes = new Dictionary<PlayerMovement, float>();
        private readonly List<SheepObject> pendingOutsideSheep = new List<SheepObject>();
        private readonly List<MeleeWeaponObject> pendingOutsideWeapons = new List<MeleeWeaponObject>();
        private BoxCollider boundsCollider;
        private float temporaryBannerTimer;
        private string activeTemporaryBannerTitle;

        private void Awake()
        {
            boundsCollider = GetComponent<BoxCollider>();
            boundsCollider.isTrigger = true;
        }

        private void Update()
        {
            ProcessPendingOutsideObjects();

            if (temporaryBannerTimer > 0f)
            {
                temporaryBannerTimer -= Time.deltaTime;
                if (temporaryBannerTimer <= 0f && bannerUI != null && !string.IsNullOrEmpty(activeTemporaryBannerTitle)
                    && bannerUI.IsShowingEvent(activeTemporaryBannerTitle))
                {
                    bannerUI.Hide();
                    activeTemporaryBannerTitle = null;
                }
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

        private void OnTriggerEnter(Collider other)
        {
            if (other.isTrigger)
                return;

            SheepObject animal = other.GetComponentInParent<SheepObject>();
            if (animal != null)
            {
                pendingOutsideSheep.Remove(animal);
                return;
            }

            MeleeWeaponObject weapon = other.GetComponentInParent<MeleeWeaponObject>();
            if (weapon != null)
                pendingOutsideWeapons.Remove(weapon);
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
                if (bot.HandleRingOut())
                    ShowTemporaryBanner(BotRingOutTitle, BotRingOutSubtitle, true);
                return;
            }

            SheepObject animal = other.GetComponentInParent<SheepObject>();
            if (animal != null)
            {
                if (!animal.IsHeld)
                    Destroy(animal.gameObject);
                else if (!pendingOutsideSheep.Contains(animal))
                    pendingOutsideSheep.Add(animal);
                return;
            }

            MeleeWeaponObject weapon = other.GetComponentInParent<MeleeWeaponObject>();
            if (weapon != null)
            {
                Rigidbody body = weapon.GetComponent<Rigidbody>();
                if (body != null && !body.isKinematic)
                    Destroy(weapon.gameObject);
                else if (!pendingOutsideWeapons.Contains(weapon))
                    pendingOutsideWeapons.Add(weapon);
            }
        }

        private void ProcessPendingOutsideObjects()
        {
            for (int i = pendingOutsideSheep.Count - 1; i >= 0; i--)
            {
                SheepObject sheep = pendingOutsideSheep[i];
                if (sheep == null)
                {
                    pendingOutsideSheep.RemoveAt(i);
                    continue;
                }

                if (!sheep.IsHeld)
                {
                    pendingOutsideSheep.RemoveAt(i);
                    Destroy(sheep.gameObject);
                }
            }

            for (int i = pendingOutsideWeapons.Count - 1; i >= 0; i--)
            {
                MeleeWeaponObject weapon = pendingOutsideWeapons[i];
                if (weapon == null)
                {
                    pendingOutsideWeapons.RemoveAt(i);
                    continue;
                }

                if (weapon.TryGetComponent(out Rigidbody body) && !body.isKinematic)
                {
                    pendingOutsideWeapons.RemoveAt(i);
                    Destroy(weapon.gameObject);
                }
            }
        }

        private void PunishEscapedPlayer(PlayerMovement player)
        {
            if (lastRespawnTimes.TryGetValue(player, out float lastTime) && Time.time - lastTime < PlayerRespawnCooldownSeconds)
                return;

            lastRespawnTimes[player] = Time.time;
            player.GetComponent<PlayerGrab>()?.ForceDrop();
            TeleportToArena(player);

            if (player.WasKnockedBackRecently(KnockbackGraceWindowSeconds))
            {
                ShowTemporaryBanner(KnockbackEscapeTitle, KnockbackEscapeSubtitle, true);
                return;
            }

            if (IsPunished(player))
                return;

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

        private void ShowTemporaryBanner(string title, string subtitle, bool isPositive)
        {
            if (bannerUI == null)
                return;

            if (!bannerUI.HasActiveBanner || bannerUI.IsShowingEvent(title))
            {
                activeTemporaryBannerTitle = title;
                temporaryBannerTimer = TemporaryBannerDuration;
                bannerUI.Show(title, TemporaryBannerDuration, isPositive, subtitle);
            }
        }

        private void HideSecretBannerIfOwned()
        {
            if (bannerUI == null)
                return;

            if (bannerUI.IsShowingEvent(SecretEventTitle)
                || bannerUI.IsShowingEvent(BotRingOutTitle)
                || bannerUI.IsShowingEvent(KnockbackEscapeTitle))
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
