using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class BalloonSheep : MonoBehaviour, ISheepAbility
    {
        [SerializeField] private SO_BalloonSheep config;

        private Rigidbody rb;
        private Vector3 originalScale;
        private bool isFloating;
        private float floatTimer;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            originalScale = transform.localScale;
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
            if (config == null)
                return;

            UpdateScale();

            if (!isFloating)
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

        private void UpdateScale()
        {
            Vector3 targetScale = isFloating ? originalScale * config.InflatedScale : originalScale;
            if (transform.localScale != targetScale)
                transform.localScale = Vector3.MoveTowards(
                    transform.localScale, targetScale, config.InflateSpeed * Time.fixedDeltaTime);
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
