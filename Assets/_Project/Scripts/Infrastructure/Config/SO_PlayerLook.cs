using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_PlayerLook", menuName = "Sheep Yeet/Config/Player Look")]
    public sealed class SO_PlayerLook : ScriptableObject
    {
        [SerializeField, Min(0.01f), Tooltip("Sensibilidad base del ratón al girar la cámara.")] private float sensitivity = 0.15f;
        [SerializeField, Min(1f), Tooltip("Velocidad de giro de cámara con el stick derecho del mando.")] private float gamepadLookSpeed = 1200f;
        [SerializeField, Range(-89f, 0f), Tooltip("Ángulo mínimo al mirar hacia abajo (grados).")] private float minPitch = -80f;
        [SerializeField, Range(0f, 89f), Tooltip("Ángulo máximo al mirar hacia arriba (grados).")] private float maxPitch = 80f;

        public float Sensitivity => sensitivity;
        public float GamepadLookSpeed => gamepadLookSpeed;
        public float MinPitch => minPitch;
        public float MaxPitch => maxPitch;
    }
}
