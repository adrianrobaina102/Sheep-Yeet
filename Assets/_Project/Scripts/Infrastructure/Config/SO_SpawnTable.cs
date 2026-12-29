using System;
using System.Collections.Generic;
using SheepYeet.Architecture.Operations.Spawn;
using UnityEngine;

namespace SheepYeet.Infrastructure.Config
{
    public enum SpawnVariant
    {
        Sheep_Normal = 0,
        Sheep_Bouncy = 1,
        Sheep_Explosive = 2,
        Sheep_Balloon = 3,
        Sheep_Golden = 4,
        Goat_ChargePlayer = 10,
        Goat_ChargeSheep = 11,
        Goat_Screamer = 12,
        Weapon_BaseballBat = 20,
        Weapon_FryingPan = 21,
        Weapon_ToyHammer = 22,
        Weapon_ToyHammerUltimate = 23
    }

    [Serializable]
    public struct SpawnEntry
    {
        public SpawnVariant variant;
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

        public GameObject FindPrefab(SpawnVariant variant)
        {
            if (entries == null)
                return null;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].variant == variant && entries[i].prefab != null)
                    return entries[i].prefab;
            }

            return null;
        }
    }
}
