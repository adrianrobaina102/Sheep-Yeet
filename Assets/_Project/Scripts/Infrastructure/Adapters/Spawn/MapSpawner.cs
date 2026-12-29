using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Operations.Spawn;
using SheepYeet.Infrastructure.Config;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Spawn
{
    [Serializable]
    public struct CustomSpawnWeight
    {
        public SpawnVariant variant;
        [Min(0f)] public float weight;
    }

    [Serializable]
    public sealed class SpawnPointEntry
    {
        public string name = "Spawn Point";
        public SpawnCategory type = SpawnCategory.Sheep;
        public Vector3 position;
        public bool useDefaultArea = true;
        [Min(0.5f)] public float radius = 5f;
        [Min(0)] public int initialCount = 2;
        [Min(1)] public int maxActive = 3;
        [Min(0.5f)] public float respawnInterval = 6f;
        public bool useDefaultProbabilities = true;
        public List<CustomSpawnWeight> customProbabilities = new List<CustomSpawnWeight>();

        [NonSerialized] public readonly List<GameObject> Active = new List<GameObject>();
        [NonSerialized] public float Timer;
    }

    public sealed class MapSpawner : MonoBehaviour
    {
        [Header("Default Tables")]
        [SerializeField] private SO_SpawnTable defaultSheepWeights;
        [SerializeField] private SO_SpawnTable defaultGoatWeights;
        [SerializeField] private SO_SpawnTable defaultWeaponWeights;
        [SerializeField] private SO_SpawnPointDefaults pointDefaults;

        [Header("Spawn Points")]
        [SerializeField] private List<SpawnPointEntry> spawnPoints = new List<SpawnPointEntry>();

        private void Start()
        {
            foreach (SpawnPointEntry point in spawnPoints)
            {
                point.Timer = GetRespawnInterval(point);
                for (int i = 0; i < GetInitialCount(point); i++)
                    SpawnOne(point);
            }
        }

        private void Update()
        {
            foreach (SpawnPointEntry point in spawnPoints)
            {
                point.Active.RemoveAll(obj => obj == null);
                if (point.Active.Count >= GetMaxActive(point))
                    continue;

                point.Timer -= Time.deltaTime;
                if (point.Timer > 0f)
                    continue;

                SpawnOne(point);
                point.Timer = GetRespawnInterval(point);
            }
        }

        private void SpawnOne(SpawnPointEntry point)
        {
            GameObject prefab = PickPrefab(point);
            if (prefab == null)
                return;

            Vector2 offset = UnityEngine.Random.insideUnitCircle * GetRadius(point);
            Vector3 pos = transform.position + point.position + new Vector3(offset.x, 0f, offset.y);
            Quaternion rot = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
            point.Active.Add(Instantiate(prefab, pos, rot));
        }

        private GameObject PickPrefab(SpawnPointEntry point)
        {
            if (point.useDefaultProbabilities)
                return GetDefaultTable(point.type)?.PickRandomPrefab();

            List<float> weights = new List<float>(point.customProbabilities.Count);
            foreach (CustomSpawnWeight entry in point.customProbabilities)
                weights.Add(ResolvePrefab(entry.variant) != null ? entry.weight : 0f);

            int index = WeightedSpawnSelector.SelectIndex(weights, UnityEngine.Random.value);
            return index >= 0 ? ResolvePrefab(point.customProbabilities[index].variant) : null;
        }

        private GameObject ResolvePrefab(SpawnVariant variant)
            => defaultSheepWeights?.FindPrefab(variant)
               ?? defaultGoatWeights?.FindPrefab(variant)
               ?? defaultWeaponWeights?.FindPrefab(variant);

        private SO_SpawnTable GetDefaultTable(SpawnCategory type) => type switch
        {
            SpawnCategory.Sheep => defaultSheepWeights,
            SpawnCategory.Goat => defaultGoatWeights,
            SpawnCategory.Weapon => defaultWeaponWeights,
            _ => defaultSheepWeights
        };

        private float GetRadius(SpawnPointEntry p) => p.useDefaultArea && pointDefaults != null ? pointDefaults.DefaultRadius : p.radius;
        private int GetInitialCount(SpawnPointEntry p) => p.useDefaultArea && pointDefaults != null ? pointDefaults.DefaultInitialCount : p.initialCount;
        private int GetMaxActive(SpawnPointEntry p) => p.useDefaultArea && pointDefaults != null ? pointDefaults.DefaultMaxActive : p.maxActive;
        private float GetRespawnInterval(SpawnPointEntry p) => p.useDefaultArea && pointDefaults != null ? pointDefaults.DefaultRespawnInterval : p.respawnInterval;

        private void OnDrawGizmosSelected()
        {
            foreach (SpawnPointEntry point in spawnPoints)
            {
                Vector3 center = transform.position + point.position;
                Gizmos.color = point.type switch
                {
                    SpawnCategory.Sheep => new Color(0.25f, 0.9f, 0.35f, 0.85f),
                    SpawnCategory.Goat => new Color(1f, 0.35f, 0.25f, 0.85f),
                    _ => new Color(1f, 0.85f, 0.2f, 0.85f)
                };
                Gizmos.DrawWireSphere(center, GetRadius(point));
#if UNITY_EDITOR
                UnityEditor.Handles.Label(center + Vector3.up * 0.5f, $"{point.name} ({point.type})");
#endif
            }
        }
    }
}
