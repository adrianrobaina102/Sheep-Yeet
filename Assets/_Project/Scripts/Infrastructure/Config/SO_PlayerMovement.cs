using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_PlayerMovement", menuName = "Sheep Yeet/Config/Player Movement")]
    public sealed class SO_PlayerMovement : ScriptableObject
    {
        [Header("Horizontal Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 7f;
        [SerializeField, Min(0f)] private float acceleration = 45f;
        [SerializeField, Min(0f)] private float deceleration = 55f;
        [SerializeField, Min(0f)] private float turnSpeed = 12f;

        [Header("Jump")]
        [SerializeField, Min(0f)] private float jumpForce = 6.5f;

        public float MoveSpeed => moveSpeed;
        public float Acceleration => acceleration;
        public float Deceleration => deceleration;
        public float TurnSpeed => turnSpeed;
        public float JumpForce => jumpForce;
    }
}
