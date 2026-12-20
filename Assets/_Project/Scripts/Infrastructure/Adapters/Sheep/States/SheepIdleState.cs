using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep.States
{
    public sealed class SheepIdleState : ISheepMovementState
    {
        private const float IdleChance = 0.25f;

        private Vector3 wanderDirection;
        private float wanderTimer;

        public void Enter(SheepMovement context) => PickNextDirection(context);

        public void FixedUpdate(SheepMovement context)
        {
            if (context.TryTransitionCommonGroundBreaks())
                return;

            if (context.TryGetFleeDirection(false, out _))
            {
                context.ChangeState(SheepState.Flee);
                return;
            }

            wanderTimer -= Time.fixedDeltaTime;
            if (wanderTimer <= 0f)
                PickNextDirection(context);

            if (wanderDirection.sqrMagnitude > 0.001f)
            {
                context.MoveTowards(wanderDirection, context.Config.WalkSpeed, SheepMovement.WalkAnimation);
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
