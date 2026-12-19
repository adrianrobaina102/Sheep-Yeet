using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [CreateAssetMenu(fileName = "SO_PlayerGrab", menuName = "Sheep Yeet/Config/Player Grab")]
    public sealed class SO_PlayerGrab : ScriptableObject
    {
        [SerializeField, Min(0.5f)] private float grabDistance = 3f;
        [SerializeField, Min(1f)] private float holdSmoothSpeed = 15f;
        [SerializeField] private LayerMask grabbableLayer;

        public float GrabDistance => grabDistance;
        public float HoldSmoothSpeed => holdSmoothSpeed;
        public LayerMask GrabbableLayer => grabbableLayer;
    }
}
