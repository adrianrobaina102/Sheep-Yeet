using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Events.Effects
{
    public sealed class LunarGravityEvent : GameEventBehaviour
    {
        [SerializeField, Range(0.15f, 0.9f)] private float gravityMultiplier = 0.38f;

        private Vector3 savedGravity;
        private bool isActive;

        public override void OnStart()
        {
            if (!isActive)
                savedGravity = Physics.gravity;

            isActive = true;
            Physics.gravity = savedGravity * gravityMultiplier;
        }

        public override void OnEnd()
        {
            if (!isActive)
                return;

            isActive = false;
            Physics.gravity = savedGravity;
        }

        private void OnDisable() => OnEnd();
    }
}
