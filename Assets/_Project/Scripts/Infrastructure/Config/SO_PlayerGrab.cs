using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_PlayerGrab", menuName = "Sheep Yeet/Config/Player Grab")]
    public sealed class SO_PlayerGrab : ScriptableObject
    {
        [Header("Grab")]
        [SerializeField, Min(0.5f)] private float grabDistance = 3f;
        [SerializeField, Min(0f)] private float grabRadius = 0.25f;
        [SerializeField, Min(1f)] private float holdSmoothSpeed = 15f;
        [SerializeField] private LayerMask grabbableLayer;

        [Header("Throw")]
        [SerializeField, Min(0f)] private float minThrowForce = 6f;
        [SerializeField, Min(0f)] private float maxThrowForce = 22f;
        [SerializeField, Min(0.1f)] private float chargeSpeed = 1.6f;
        [SerializeField, Min(0f)] private float upwardThrowForce = 3f;

        public float GrabDistance => grabDistance;
        public float GrabRadius => grabRadius;
        public float HoldSmoothSpeed => holdSmoothSpeed;
        public LayerMask GrabbableLayer => grabbableLayer;
        public float MinThrowForce => minThrowForce;
        public float MaxThrowForce => maxThrowForce;
        public float ChargeSpeed => chargeSpeed;
        public float UpwardThrowForce => upwardThrowForce;
    }
}
