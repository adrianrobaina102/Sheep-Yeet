using SheepYeet.Architecture.Model;
using SheepYeet.Infrastructure.Config;
using UnityEngine;
using SheepModel = SheepYeet.Architecture.Model.Sheep;

namespace SheepYeet.Infrastructure.Adapters.Sheep
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SheepObject : MonoBehaviour
    {
        [SerializeField] private SO_SheepConfig config;

        private Rigidbody rb;
        private ISheepAbility ability;

        public SheepModel Model { get; private set; }

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            ability = GetComponent<ISheepAbility>();

            if (config != null)
            {
                rb.mass = config.Mass;
                Model = new SheepModel(GetInstanceID(), config.Type, config.BasePoints);
            }
            else
            {
                Model = new SheepModel(GetInstanceID(), SheepType.Normal, 100);
            }
        }

        public void MarkDelivered()
        {
            Model = Model.MarkDelivered();
        }

        public void NotifyReleased()
        {
            ability?.OnReleased();
        }
    }
}
