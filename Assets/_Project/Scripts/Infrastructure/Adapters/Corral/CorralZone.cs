using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Infrastructure.Adapters.Sheep;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Corral
{
    [RequireComponent(typeof(Collider))]
    public sealed class CorralZone : MonoBehaviour
    {
        [SerializeField] private LayerMask sheepLayer;
        [SerializeField] private LayerMask goatLayer;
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
            int layer = other.gameObject.layer;
            bool isSheep = IsInMask(sheepLayer, layer);
            bool isGoat = IsInMask(goatLayer, layer);
            if (deliverOperation == null || (!isSheep && !isGoat))
                return;

            SheepObject animal = other.GetComponentInParent<SheepObject>();
            if (animal == null || animal.Model.IsDelivered)
                return;

            if (!deliverOperation.Execute(animal.Model, isGoat))
                return;

            animal.MarkDelivered();
            if (isSheep)
                animal.gameObject.layer = deliveredLayer;
        }

        private void OnTriggerExit(Collider other)
        {
            int layer = other.gameObject.layer;
            bool isGoat = IsInMask(goatLayer, layer);
            if (deliverOperation == null || (layer != deliveredLayer && !isGoat))
                return;

            SheepObject animal = other.GetComponentInParent<SheepObject>();
            if (animal == null || !animal.Model.IsDelivered)
                return;

            if (!deliverOperation.Undo(animal.Model, isGoat))
                return;

            animal.UnmarkDelivered();
            if (!isGoat)
                animal.gameObject.layer = sheepLayerIndex;
        }

        private static bool IsInMask(LayerMask mask, int layer) => (mask.value & (1 << layer)) != 0;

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
