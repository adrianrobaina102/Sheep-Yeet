using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep.States
{
    public sealed class SheepHeldState : ISheepMovementState
    {
        private float holdTimer;

        public void Enter(SheepMovement context)
        {
            holdTimer = context.Config != null ? context.Config.MaxHoldDuration : 0f;
            context.SetAnimatorPaused(false);
            context.PlayAnimation(SheepMovement.RunAnimation);
        }

        public void FixedUpdate(SheepMovement context)
        {
            if (context.Body.useGravity)
            {
                context.ChangeState(SheepState.Airborne);
                return;
            }

            if (context.Config == null || context.Config.MaxHoldDuration <= 0f)
                return;

            holdTimer -= Time.fixedDeltaTime;
            if (holdTimer <= 0f)
                context.SheepObject?.RequestEscape();
        }

        public void Exit(SheepMovement context) { }
    }
}
