using SheepYeet.Infrastructure.Adapters.Player;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Events.Effects
{
    public sealed class InvertedControlsEvent : GameEventBehaviour
    {
        [SerializeField] private PlayerMovement[] players;

        private bool isActive;

        public override void OnStart()
        {
            isActive = true;
            SetInverted(true);
        }

        public override void OnEnd()
        {
            if (!isActive)
                return;

            isActive = false;
            SetInverted(false);
        }

        private void OnDisable() => OnEnd();

        private void SetInverted(bool inverted)
        {
            if (players == null)
                return;

            for (int i = 0; i < players.Length; i++)
                players[i]?.SetControlsInverted(inverted);
        }
    }
}
