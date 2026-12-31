using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Events.Effects
{
    public sealed class SheepRainEvent : GameEventBehaviour
    {
        [SerializeField] private SO_SpawnTable sheepWeights;
        [SerializeField] private Vector3 areaCenter;
        [SerializeField, Min(1f)] private float spawnRadius = 14f;
        [SerializeField, Min(3f)] private float baseHeight = 10f;
        [SerializeField, Min(0f)] private float heightStagger = 1.1f;
        [SerializeField, Min(1)] private int sheepCount = 5;

        public override void OnStart()
        {
            if (sheepWeights == null)
                return;

            for (int i = 0; i < sheepCount; i++)
                SpawnSheep(i);
        }

        public override void OnEnd() { }

        private void SpawnSheep(int index)
        {
            GameObject prefab = sheepWeights.PickRandomPrefab();
            if (prefab == null)
                return;

            Vector2 circle = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPos = areaCenter + new Vector3(circle.x, baseHeight + index * heightStagger, circle.y);
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            Instantiate(prefab, spawnPos, rotation);
        }
    }
}
