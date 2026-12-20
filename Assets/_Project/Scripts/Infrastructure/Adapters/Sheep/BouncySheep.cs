using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Collider))]
    public sealed class BouncySheep : MonoBehaviour, ISheepAbility
    {
        [SerializeField] private SO_BouncySheep config;

        private Collider sheepCollider;

        private void Awake()
        {
            sheepCollider = GetComponent<Collider>();
        }

        public void OnReleased()
        {
            if (config != null && config.BouncyMaterial != null)
                sheepCollider.sharedMaterial = config.BouncyMaterial;
        }
    }
}
