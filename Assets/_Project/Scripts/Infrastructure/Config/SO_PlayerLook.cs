using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_PlayerLook", menuName = "Sheep Yeet/Config/Player Look")]
    public sealed class SO_PlayerLook : ScriptableObject
    {
        [SerializeField, Min(0.01f)] private float sensitivity = 0.15f;
        [SerializeField, Min(1f)] private float gamepadLookSpeed = 1200f;
        [SerializeField, Range(-89f, 0f)] private float minPitch = -80f;
        [SerializeField, Range(0f, 89f)] private float maxPitch = 80f;

        public float Sensitivity => sensitivity;
        public float GamepadLookSpeed => gamepadLookSpeed;
        public float MinPitch => minPitch;
        public float MaxPitch => maxPitch;
    }
}
