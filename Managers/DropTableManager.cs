using UnityEngine;
using System.Collections.Generic;
using NetcodeFramework.Shared;
using NetcodeFramework.PoolSystem;

namespace GenreFramework.ActionTD
{
    public class DropTableManager : MonoSingleton<DropTableManager>, IManagerInitializable
    {
        private bool _isInitialized;

        public void Initialize()
        {
            if (_isInitialized) return;
            _isInitialized = true;
            Debug.Log($"[{GetType().Name}] Initialized");
        }

        public List<DropResult> Roll(DropTableData table, Vector3 dropPosition)
        {
            if (table == null) return new List<DropResult>();

            var results = new List<DropResult>();
            var hasDropped = false;

            // 보장 드롭 먼저
            foreach (var entry in table.Entries)
            {
                if (!entry.IsGuaranteed) continue;

                var result = SpawnDrop(entry, dropPosition, table.DropRadius);
                results.Add(result);
                hasDropped = true;
            }

            // 확률 드롭 (가중치 랜덤)
            foreach (var entry in table.Entries)
            {
                if (entry.IsGuaranteed) continue;

                if (Random.value <= entry.DropChance)
                {
                    var result = SpawnDrop(entry, dropPosition, table.DropRadius);
                    results.Add(result);
                    hasDropped = true;
                }
            }

            // 최소 1개 보장
            if (!hasDropped && table.GuaranteeMinimumOne && table.Entries.Count > 0)
            {
                var fallback = GetWeightedRandom(table.Entries);
                if (fallback != null)
                {
                    var result = SpawnDrop(fallback, dropPosition, table.DropRadius);
                    results.Add(result);
                }
            }

            return results;
        }

        public DropResult DropSingle(string poolKey, GameObject prefab, Vector3 position, int count = 1)
        {
            var spawnedObjects = new List<GameObject>();

            for (var i = 0; i < count; i++)
            {
                var offset = Random.insideUnitSphere * 1.5f;
                offset.y = 0f;
                var spawnPos = position + offset;

                if (PoolManager.HasInstance)
                {
                    var obj = PoolManager.instance.Spawn(poolKey, prefab, spawnPos);
                    if (obj != null) spawnedObjects.Add(obj);
                }
            }

            return new DropResult
            {
                PoolKey = poolKey,
                Count = count,
                SpawnedObjects = spawnedObjects
            };
        }

        private DropResult SpawnDrop(DropEntry entry, Vector3 center, float radius)
        {
            var count = Random.Range(entry.MinCount, entry.MaxCount + 1);
            var spawnedObjects = new List<GameObject>();

            for (var i = 0; i < count; i++)
            {
                var offset = Random.insideUnitSphere * radius;
                offset.y = 0f;
                var spawnPos = center + offset;

                if (PoolManager.HasInstance && entry.Prefab != null)
                {
                    var obj = PoolManager.instance.Spawn(entry.PoolKey, entry.Prefab, spawnPos);
                    if (obj != null) spawnedObjects.Add(obj);
                }
            }

            return new DropResult
            {
                PoolKey = entry.PoolKey,
                Count = count,
                SpawnedObjects = spawnedObjects
            };
        }

        private DropEntry GetWeightedRandom(List<DropEntry> entries)
        {
            var totalWeight = 0f;
            foreach (var entry in entries)
                totalWeight += entry.Weight;

            if (totalWeight <= 0f) return entries.Count > 0 ? entries[0] : null;

            var random = Random.value * totalWeight;
            var cumulative = 0f;

            foreach (var entry in entries)
            {
                cumulative += entry.Weight;
                if (random <= cumulative)
                    return entry;
            }

            return entries[entries.Count - 1];
        }
    }
}
