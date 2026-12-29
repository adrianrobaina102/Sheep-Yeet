using SheepYeet.Infrastructure.Adapters.Corral;
using SheepYeet.Infrastructure.Adapters.Player;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Events.Effects
{
    public sealed class DoubleFeverEvent : GameEventBehaviour
    {
        [SerializeField] private CorralGroup corralGroup;
        [SerializeField] private PlayerMovement[] players;
        [SerializeField, Min(1f)] private float speedMultiplier = 1.45f;
        [SerializeField, Min(1)] private int scoreMultiplier = 2;

        private bool isActive;

        public override void OnStart()
        {
            isActive = true;
            corralGroup?.SetScoreMultiplier(scoreMultiplier);
            ApplyPlayerSpeed(speedMultiplier);
        }

        public override void OnEnd()
        {
            if (!isActive)
                return;

            isActive = false;
            corralGroup?.SetScoreMultiplier(1);
            ApplyPlayerSpeed(1f);
        }

        private void OnDisable() => OnEnd();

        private void ApplyPlayerSpeed(float multiplier)
        {
            if (players == null)
                return;

            for (int i = 0; i < players.Length; i++)
                players[i]?.SetSpeedMultiplier(multiplier);
        }
    }
}
