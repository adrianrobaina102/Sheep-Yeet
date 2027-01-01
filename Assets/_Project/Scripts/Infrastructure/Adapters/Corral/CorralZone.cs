using System;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Corral;
using SheepYeet.Infrastructure.Adapters.Sheep;
using TMPro;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Corral
{
    [RequireComponent(typeof(Collider))]
    public sealed class CorralZone : MonoBehaviour
    {
        [SerializeField] private LayerMask sheepLayer;
        [SerializeField] private LayerMask goatLayer;
        [SerializeField] private int deliveredLayer;
        [SerializeField, Range(0f, 1f)] private float deliveryVelocityDamping = 0.25f;

        private DeliverSheepOperation deliverOperation;
        private int sheepLayerIndex;
        private int ownerPlayerIndex = -1;
        private bool allowStealing;

        public event Action<SheepObject> OnSheepRemoved;
        private TextMeshPro labelText;

        public void Initialize(DeliverSheepOperation operation, int ownerPlayerIndex = -1, bool allowStealing = false)
        {
            deliverOperation = operation;
            this.ownerPlayerIndex = ownerPlayerIndex;
            this.allowStealing = allowStealing;
        }

        public void SetVersusLabel(bool visible, string text, Color color)
        {
            if (!visible)
            {
                if (labelText != null)
                    labelText.gameObject.SetActive(false);
                return;
            }

            if (labelText == null)
            {
                GameObject labelGo = new GameObject("CorralVersusLabel");
                labelGo.transform.SetParent(transform, false);
                labelGo.transform.localPosition = new Vector3(0f, 3.2f, -0.95f);
                labelText = labelGo.AddComponent<TextMeshPro>();
                labelText.alignment = TextAlignmentOptions.Center;
                labelText.fontSize = 10f;
                labelText.fontStyle = FontStyles.Bold;
            }

            labelText.gameObject.SetActive(true);
            labelText.text = text;
            labelText.color = color;
        }

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            sheepLayerIndex = ExtractFirstLayerIndex(sheepLayer.value);
        }

        private void LateUpdate()
        {
            if (labelText == null || !labelText.gameObject.activeSelf || Camera.main == null)
                return;

            Vector3 toCamera = Camera.main.transform.position - labelText.transform.position;
            toCamera.y = 0f;
            if (toCamera.sqrMagnitude > 0.001f)
                labelText.transform.rotation = Quaternion.LookRotation(-toCamera.normalized, Vector3.up);
        }

        private void OnTriggerEnter(Collider other) => TryDeliver(other);

        private void OnTriggerStay(Collider other) => TryDeliver(other);

        private void TryDeliver(Collider other)
        {
            int layer = other.gameObject.layer;
            bool isSheep = IsInMask(sheepLayer, layer);
            bool isGoat = IsInMask(goatLayer, layer);
            if (deliverOperation == null || (!isSheep && !isGoat))
                return;

            SheepObject animal = other.GetComponentInParent<SheepObject>();
            if (animal == null || animal.IsHeld || animal.Model.IsDelivered)
                return;

            if (TryHandleEnemyExplosiveSabotage(animal))
                return;

            if (!deliverOperation.Execute(animal.Model, isGoat))
                return;

            animal.MarkDelivered(ownerPlayerIndex, allowStealing);
            DampenDeliveredVelocity(animal);
            if (isSheep && !allowStealing)
                animal.gameObject.layer = deliveredLayer;
        }

        private bool TryHandleEnemyExplosiveSabotage(SheepObject animal)
        {
            if (animal.Model.Type != SheepType.Explosive || ownerPlayerIndex < 0)
                return false;

            if (!animal.TryGetComponent(out ExplosiveSheep explosive))
                return false;

            if (explosive.IsInPostExplosionCooldown || explosive.WasSabotaged)
                return true;

            bool fromOpponent = animal.LastActorTeamIndex >= 0 && animal.LastActorTeamIndex != ownerPlayerIndex;
            if (!fromOpponent)
                return false;

            explosive.TriggerSabotageFuse(0.25f);
            return true;
        }

        private void DampenDeliveredVelocity(SheepObject animal)
        {
            Rigidbody body = animal.GetComponent<Rigidbody>();
            if (body == null)
                return;

            body.linearVelocity *= deliveryVelocityDamping;
            body.angularVelocity *= deliveryVelocityDamping;
        }

        private void OnTriggerExit(Collider other)
        {
            int layer = other.gameObject.layer;
            bool isGoat = IsInMask(goatLayer, layer);
            bool isSheep = IsInMask(sheepLayer, layer);
            if (deliverOperation == null || (layer != deliveredLayer && !isGoat && !isSheep))
                return;

            SheepObject animal = other.GetComponentInParent<SheepObject>();
            if (animal == null || !animal.Model.IsDelivered)
                return;

            if (!deliverOperation.Undo(animal.Model, isGoat))
                return;

            animal.UnmarkDelivered();
            if (!isGoat && animal.gameObject.layer == deliveredLayer)
                animal.gameObject.layer = sheepLayerIndex;

            if (!isGoat)
                OnSheepRemoved?.Invoke(animal);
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
