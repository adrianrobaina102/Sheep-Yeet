using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_PlayerMovement", menuName = "Sheep Yeet/Config/Player Movement")]
    public sealed class SO_PlayerMovement : ScriptableObject
    {
        [Header("Horizontal Movement")]
        [SerializeField, Min(0f), Tooltip("Velocidad máxima al caminar en metros/segundo.")] private float moveSpeed = 7f;
        [SerializeField, Min(0f), Tooltip("Qué tan rápido alcanza la velocidad máxima al pulsar movimiento.")] private float acceleration = 45f;
        [SerializeField, Min(0f), Tooltip("Qué tan rápido frena al soltar las teclas o el stick.")] private float deceleration = 55f;
        [SerializeField, Min(0f), Tooltip("Suavidad de giro del jugador al cambiar de dirección.")] private float turnSpeed = 12f;

        [Header("Jump")]
        [SerializeField, Min(0f), Tooltip("Fuerza vertical hacia arriba al saltar.")] private float jumpForce = 6.5f;

        public float MoveSpeed => moveSpeed;
        public float Acceleration => acceleration;
        public float Deceleration => deceleration;
        public float TurnSpeed => turnSpeed;
        public float JumpForce => jumpForce;
    }
}
