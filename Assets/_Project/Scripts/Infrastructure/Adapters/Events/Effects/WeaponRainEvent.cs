using System.Collections.Generic;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Events.Effects
{
    public sealed class WeaponRainEvent : GameEventBehaviour
    {
        [SerializeField] private SO_SpawnTable weaponWeights;
        [SerializeField] private Vector3 areaCenter;
        [SerializeField, Min(1f)] private float spawnRadius = 15f;
        [SerializeField, Min(3f)] private float baseHeight = 12f;
        [SerializeField, Min(0f)] private float heightStagger = 1.6f;
        [SerializeField, Min(1)] private int weaponCount = 6;
        [SerializeField, Min(1)] private int maxSpawnedHistory = 12;

        private readonly List<GameObject> spawnedWeapons = new List<GameObject>();

        public override void OnStart()
        {
            if (weaponWeights == null)
                return;

            PruneDestroyed();
            for (int i = 0; i < weaponCount; i++)
                SpawnDrop(i);
        }

        public override void OnEnd() => PruneDestroyed();

        private void SpawnDrop(int index)
        {
            GameObject prefab = weaponWeights.PickRandomPrefab();
            if (prefab == null)
                return;

            TrimExcessWeapons();
            Vector2 circle = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPos = areaCenter + new Vector3(circle.x, baseHeight + index * heightStagger, circle.y);
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            spawnedWeapons.Add(Instantiate(prefab, spawnPos, rotation));
        }

        private void TrimExcessWeapons()
        {
            while (spawnedWeapons.Count >= maxSpawnedHistory)
            {
                GameObject oldest = spawnedWeapons[0];
                spawnedWeapons.RemoveAt(0);
                if (oldest != null && oldest.transform.parent == null)
                    Destroy(oldest);
            }
        }

        private void PruneDestroyed()
        {
            for (int i = spawnedWeapons.Count - 1; i >= 0; i--)
            {
                if (spawnedWeapons[i] == null)
                    spawnedWeapons.RemoveAt(i);
            }
        }
    }
}
