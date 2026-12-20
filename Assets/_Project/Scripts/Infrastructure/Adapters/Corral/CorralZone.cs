using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Infrastructure.Adapters.Sheep;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Corral
{
    [RequireComponent(typeof(Collider))]
    public sealed class CorralZone : MonoBehaviour
    {
        [SerializeField] private LayerMask sheepLayer;
        [SerializeField] private int deliveredLayer;

        private DeliverSheepOperation deliverOperation;

        public void Initialize(DeliverSheepOperation operation)
        {
            deliverOperation = operation;
        }

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (deliverOperation == null || !IsInLayer(other.gameObject.layer))
                return;

            SheepObject sheep = other.GetComponentInParent<SheepObject>();
            if (sheep == null || sheep.Model.IsDelivered)
                return;

            if (!deliverOperation.Execute(sheep.Model))
                return;

            sheep.MarkDelivered();
            sheep.gameObject.layer = deliveredLayer;
        }

        private bool IsInLayer(int layer) => (sheepLayer.value & (1 << layer)) != 0;
    }
}
