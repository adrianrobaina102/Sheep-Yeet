using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_BalloonSheep", menuName = "Sheep Yeet/Config/Balloon Sheep")]
    public sealed class SO_BalloonSheep : ScriptableObject
    {
        [Header("Balloon")]
        [SerializeField, Min(0f)] private float floatAcceleration = 11.5f;
        [SerializeField, Min(0.5f)] private float maxRiseSpeed = 4f;
        [SerializeField, Min(0f)] private float spinTorque = 2f;
        [SerializeField, Min(0.1f)] private float minFloatDuration = 2f;
        [SerializeField, Min(0.1f)] private float maxFloatDuration = 5f;
        [SerializeField] private Vector3 inflatedScale = new Vector3(3f, 1f, 1f);
        [SerializeField, Min(0.5f)] private float inflateSpeed = 6f;

        public float FloatAcceleration => floatAcceleration;
        public float MaxRiseSpeed => maxRiseSpeed;
        public float SpinTorque => spinTorque;
        public float MinFloatDuration => minFloatDuration;
        public float MaxFloatDuration => Mathf.Max(minFloatDuration, maxFloatDuration);
        public Vector3 InflatedScale => inflatedScale;
        public float InflateSpeed => inflateSpeed;
    }
}
