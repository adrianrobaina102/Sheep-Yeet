using UnityEngine;

namespace SheepYeet.Infrastructure.Common
{
    public static class GroundChecker
    {
        public static bool IsGrounded(Transform groundCheck, Transform fallback, float radius, LayerMask groundLayer)
        {
            Vector3 origin = groundCheck != null ? groundCheck.position : fallback.position;
            return Physics.CheckSphere(origin, radius, groundLayer, QueryTriggerInteraction.Ignore);
        }
    }
}
