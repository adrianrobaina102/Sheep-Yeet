using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class BalloonSheep : MonoBehaviour, ISheepAbility
    {
        [SerializeField] private SO_BalloonSheep config;
        [SerializeField] private Transform visualTarget;

        private Rigidbody rb;
        private Vector3 originalScale;
        private bool isFloating;
        private float floatTimer;

        public float FloatAcceleration => config != null ? config.FloatAcceleration : 0f;
        public float MaxRiseSpeed => config != null ? config.MaxRiseSpeed : float.MaxValue;
        public float PreviewFloatDuration => config != null ? (config.MinFloatDuration + config.MaxFloatDuration) * 0.5f : 0f;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            if (visualTarget == null)
                visualTarget = FindChildRecursive(transform, "Root_joint") ?? transform;
            originalScale = visualTarget.localScale;
        }

        public void OnReleased()
        {
            if (config == null)
                return;

            isFloating = true;
            floatTimer = Random.Range(config.MinFloatDuration, config.MaxFloatDuration);
        }

        public void OnDelivered()
        {
            isFloating = false;
        }

        private void FixedUpdate()
        {
            if (config == null || !isFloating)
                return;

            if (!rb.useGravity)
            {
                isFloating = false;
                return;
            }

            floatTimer -= Time.fixedDeltaTime;
            if (floatTimer <= 0f)
            {
                isFloating = false;
                return;
            }

            ApplyFloatForce();
            ApplySpin();
        }

        private void LateUpdate()
        {
            if (config != null)
                UpdateScale();
        }

        private void UpdateScale()
        {
            if (visualTarget == null)
                return;

            Vector3 targetScale = isFloating ? Vector3.Scale(originalScale, config.InflatedScale) : originalScale;
            if (visualTarget.localScale != targetScale)
                visualTarget.localScale = Vector3.MoveTowards(
                    visualTarget.localScale, targetScale, config.InflateSpeed * Time.deltaTime);
        }

        private static Transform FindChildRecursive(Transform parent, string targetName)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child.name == targetName)
                    return child;

                Transform nested = FindChildRecursive(child, targetName);
                if (nested != null)
                    return nested;
            }
            return null;
        }

        private void ApplyFloatForce()
        {
            if (rb.linearVelocity.y < config.MaxRiseSpeed)
                rb.AddForce(Vector3.up * config.FloatAcceleration, ForceMode.Acceleration);
        }

        private void ApplySpin()
        {
            rb.AddTorque(Vector3.up * config.SpinTorque, ForceMode.Acceleration);
        }
    }
}
