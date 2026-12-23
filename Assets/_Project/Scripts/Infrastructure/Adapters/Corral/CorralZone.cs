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
        private int sheepLayerIndex;

        public void Initialize(DeliverSheepOperation operation)
        {
            deliverOperation = operation;
        }

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            sheepLayerIndex = ExtractFirstLayerIndex(sheepLayer.value);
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

        private void OnTriggerExit(Collider other)
        {
            if (deliverOperation == null || other.gameObject.layer != deliveredLayer)
                return;

            SheepObject sheep = other.GetComponentInParent<SheepObject>();
            if (sheep == null || !sheep.Model.IsDelivered)
                return;

            if (!deliverOperation.Undo(sheep.Model))
                return;

            sheep.UnmarkDelivered();
            sheep.gameObject.layer = sheepLayerIndex;
        }

        private bool IsInLayer(int layer) => (sheepLayer.value & (1 << layer)) != 0;

        private static int ExtractFirstLayerIndex(int mask)
        {
            for (int i = 0; i < 32; i++)
            {
                if ((mask & (1 << i)) != 0)
                    return i;
            }
            return 0;
        }
    }
}
