using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_BalloonSheep", menuName = "Sheep Yeet/Config/Balloon Sheep")]
    public sealed class SO_BalloonSheep : ScriptableObject
    {
        [Header("Balloon")]
        [SerializeField, Min(0f), Tooltip("Aceleración hacia arriba al hincharse tras lanzarla.")] private float floatAcceleration = 11.5f;
        [SerializeField, Min(0.5f), Tooltip("Velocidad máxima de ascenso mientras flota como un globo.")] private float maxRiseSpeed = 4f;
        [SerializeField, Min(0f), Tooltip("Fuerza de giro aleatorio en el aire mientras flota.")] private float spinTorque = 2f;
        [SerializeField, Min(0.1f), Tooltip("Segundos mínimos que pasa flotando antes de deshincharse.")] private float minFloatDuration = 2f;
        [SerializeField, Min(0.1f), Tooltip("Segundos máximos que pasa flotando antes de caer.")] private float maxFloatDuration = 5f;
        [SerializeField, Tooltip("Escala del hueso visual al hincharse (en X/Y/Z según orientación del hueso).")] private Vector3 inflatedScale = new Vector3(3f, 1f, 1f);
        [SerializeField, Min(0.5f), Tooltip("Rapidez con la que se hincha y deshincha el cuerpo.")] private float inflateSpeed = 6f;

        public float FloatAcceleration => floatAcceleration;
        public float MaxRiseSpeed => maxRiseSpeed;
        public float SpinTorque => spinTorque;
        public float MinFloatDuration => minFloatDuration;
        public float MaxFloatDuration => Mathf.Max(minFloatDuration, maxFloatDuration);
        public Vector3 InflatedScale => inflatedScale;
        public float InflateSpeed => inflateSpeed;
    }
}
