using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SheepObject : MonoBehaviour
    {
        [SerializeField] private SO_SheepConfig config;

        private Rigidbody rb;

        public Sheep Model { get; private set; }

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            if (config != null)
            {
                rb.mass = config.Mass;
                Model = new Sheep(GetInstanceID(), config.Type, config.BasePoints);
            }
            else
            {
                Model = new Sheep(GetInstanceID(), SheepType.Normal, 100);
            }
        }

        public void MarkDelivered()
        {
            Model = Model.MarkDelivered();
        }
    }
}
