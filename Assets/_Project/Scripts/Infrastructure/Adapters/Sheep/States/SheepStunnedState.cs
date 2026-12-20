using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep.States
{
    public sealed class SheepStunnedState : ISheepMovementState
    {
        private float stunTimer;

        public void SetDuration(float duration) => stunTimer = Mathf.Max(0f, duration);

        public void Enter(SheepMovement context)
        {
            context.PlayAnimation(SheepMovement.IdleAnimation);
        }

        public void FixedUpdate(SheepMovement context)
        {
            if (!context.Body.useGravity)
            {
                context.ChangeState(SheepState.Held);
                return;
            }

            stunTimer -= Time.fixedDeltaTime;
            if (stunTimer > 0f)
                return;

            if (!context.IsUpright() || !context.IsGrounded())
            {
                context.ChangeState(SheepState.Airborne);
                return;
            }

            context.RestoreUprightConstraints();
            context.ChangeState(context.IsDelivered ? SheepState.Delivered : SheepState.Idle);
        }

        public void Exit(SheepMovement context) { }
    }
}
