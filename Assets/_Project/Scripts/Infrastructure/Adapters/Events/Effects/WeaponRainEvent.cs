using System.Collections.Generic;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Events.Effects
{
    public sealed class WeaponRainEvent : GameEventBehaviour
    {
        [SerializeField] private SO_SpawnTable weaponWeights;
        [SerializeField] private GameObject priorityWeaponPrefab;
        [SerializeField] private Transform[] dropTargets;
        [SerializeField] private Vector3 areaCenter;
        [SerializeField, Min(1f)] private float spawnRadius = 7f;
        [SerializeField, Min(3f)] private float baseHeight = 11f;
        [SerializeField, Min(0f)] private float heightStagger = 1.4f;
        [SerializeField, Min(1)] private int weaponCount = 2;
        [SerializeField, Min(1)] private int maxSpawnedHistory = 8;

        private readonly List<GameObject> spawnedWeapons = new List<GameObject>();

        public override void OnStart()
        {
            if (priorityWeaponPrefab == null && weaponWeights == null)
                return;

            PruneDestroyed();
            for (int i = 0; i < weaponCount; i++)
                SpawnDrop(i);
        }

        public override void OnEnd() => PruneDestroyed();

        private void SpawnDrop(int index)
        {
            GameObject prefab = priorityWeaponPrefab != null ? priorityWeaponPrefab : weaponWeights.PickRandomPrefab();
            if (prefab == null)
                return;

            TrimExcessWeapons();
            Vector3 anchor = ResolveAnchor(index);
            Vector2 circle = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPos = anchor + new Vector3(circle.x, baseHeight + index * heightStagger, circle.y);
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            spawnedWeapons.Add(Instantiate(prefab, spawnPos, rotation));
        }

        private Vector3 ResolveAnchor(int index)
        {
            if (dropTargets == null || dropTargets.Length == 0)
                return areaCenter;

            int activeFound = 0;
            Transform fallback = null;
            for (int i = 0; i < dropTargets.Length; i++)
            {
                Transform target = dropTargets[i];
                if (target == null || !target.gameObject.activeInHierarchy)
                    continue;

                if (fallback == null)
                    fallback = target;
                if (activeFound == index % dropTargets.Length)
                    return new Vector3(target.position.x, areaCenter.y, target.position.z);
                activeFound++;
            }

            return fallback != null
                ? new Vector3(fallback.position.x, areaCenter.y, fallback.position.z)
                : areaCenter;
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
