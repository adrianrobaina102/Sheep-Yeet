using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class BalloonSheep : MonoBehaviour, ISheepAbility
    {
        [SerializeField] private SO_BalloonSheep config;

        private Rigidbody rb;
        private bool isFloating;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        public void OnReleased()
        {
            isFloating = true;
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

            ApplyFloatForce();
            ApplySpin();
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
