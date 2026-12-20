using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep.States
{
    public sealed class SheepFleeState : ISheepMovementState
    {
        public void Enter(SheepMovement context) { }

        public void FixedUpdate(SheepMovement context)
        {
            if (context.TryTransitionCommonGroundBreaks())
                return;

            if (!context.TryGetFleeDirection(true, out Vector3 fleeDirection))
            {
                context.ChangeState(SheepState.Idle);
                return;
            }

            context.MoveTowards(fleeDirection, context.Config.FleeSpeed, SheepMovement.RunAnimation);
        }

        public void Exit(SheepMovement context) { }
    }
}
