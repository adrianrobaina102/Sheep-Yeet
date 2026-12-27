using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep.States
{
    public sealed class SheepDeliveredState : ISheepMovementState
    {
        private const float DeliveredWalkMultiplier = 0.6f;
        private const float IdleChance = 0.5f;

        private Vector3 wanderDirection;
        private float wanderTimer;

        public void Enter(SheepMovement context) => PickNextDirection(context);

        public void FixedUpdate(SheepMovement context)
        {
            if (!context.IsDelivered)
            {
                context.ChangeState(Architecture.Model.SheepState.Idle);
                return;
            }

            if (!context.Body.useGravity)
            {
                context.ChangeState(Architecture.Model.SheepState.Held);
                return;
            }

            if (!context.IsGrounded())
            {
                context.ChangeState(Architecture.Model.SheepState.Airborne);
                return;
            }

            wanderTimer -= Time.fixedDeltaTime;
            if (wanderTimer <= 0f)
                PickNextDirection(context);

            if (wanderDirection.sqrMagnitude > 0.001f)
            {
                context.MoveTowards(wanderDirection, context.Config.WalkSpeed * DeliveredWalkMultiplier, SheepMovement.WalkAnimation);
                return;
            }

            context.RecoverUpright();
            context.PlayAnimation(SheepMovement.IdleAnimation);
        }

        public void Exit(SheepMovement context) { }

        private void PickNextDirection(SheepMovement context)
        {
            wanderTimer = context.Config != null ? context.Config.WanderInterval : 3f;
            if (Random.value < IdleChance)
            {
                wanderDirection = Vector3.zero;
                return;
            }

            Vector2 circle = Random.insideUnitCircle.normalized;
            wanderDirection = new Vector3(circle.x, 0f, circle.y);
        }
    }
}
