using SheepYeet.Architecture.Model;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep.States
{
    public sealed class SheepAirborneState : ISheepMovementState
    {
        private const float SettledVelocityThresholdSq = 0.05f;
        private const float UprightSettledTimeoutSeconds = 1.5f;
        private const float FlipRecoverDelaySeconds = 10f;
        private const float RecoverRotationSpeed = 180f;

        private float settledTimer;
        private bool isRecoveringFlip;

        public void Enter(SheepMovement context)
        {
            settledTimer = 0f;
            isRecoveringFlip = false;
            context.Body.constraints = RigidbodyConstraints.None;
            context.PlayAnimation(SheepMovement.IdleAnimation);
        }

        public void FixedUpdate(SheepMovement context)
        {
            if (!context.Body.useGravity)
            {
                context.ChangeState(SheepState.Held);
                return;
            }

            if (isRecoveringFlip)
                context.RotateTowardsUprightStep(RecoverRotationSpeed);

            if (context.IsUpright() && context.IsGrounded())
            {
                isRecoveringFlip = false;
                context.Stun(context.Config != null ? context.Config.StunDuration : 1.5f);
                return;
            }

            UpdateFlippedRecovery(context);
        }

        public void Exit(SheepMovement context) { }

        private void UpdateFlippedRecovery(SheepMovement context)
        {
            if (context.Body.linearVelocity.sqrMagnitude >= SettledVelocityThresholdSq)
            {
                settledTimer = 0f;
                return;
            }

            settledTimer += Time.fixedDeltaTime;
            if (context.IsUpright() && settledTimer >= UprightSettledTimeoutSeconds)
            {
                context.RestoreUprightConstraints();
                context.ChangeState(SheepState.Idle);
                return;
            }

            if (settledTimer >= FlipRecoverDelaySeconds)
            {
                settledTimer = 0f;
                isRecoveringFlip = true;
                context.RecoverFromFlip();
            }
        }
    }
}
