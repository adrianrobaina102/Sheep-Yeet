using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Operations.Spawn;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    [Serializable]
    public struct SpawnEntry
    {
        public GameObject prefab;
        [Min(0f)] public float weight;
    }

    [CreateAssetMenu(fileName = "SO_SpawnTable", menuName = "Sheep Yeet/Config/Spawn Table")]
    public sealed class SO_SpawnTable : ScriptableObject
    {
        [SerializeField, Tooltip("Lista de prefabs y su peso/probabilidad relativa de aparición.")]
        private List<SpawnEntry> entries = new List<SpawnEntry>();

        private readonly List<float> weightsBuffer = new List<float>();

        public IReadOnlyList<SpawnEntry> Entries => entries;

        public GameObject PickRandomPrefab()
        {
            if (entries == null || entries.Count == 0)
                return null;

            weightsBuffer.Clear();
            for (int i = 0; i < entries.Count; i++)
                weightsBuffer.Add(entries[i].prefab != null ? entries[i].weight : 0f);

            int selected = WeightedSpawnSelector.SelectIndex(weightsBuffer, UnityEngine.Random.value);
            return selected >= 0 ? entries[selected].prefab : null;
        }
    }
}
