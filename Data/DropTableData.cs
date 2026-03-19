using UnityEngine;
using System.Collections.Generic;

namespace GenreFramework.ActionTD
{
    [CreateAssetMenu(fileName = "DropTable", menuName = "NetcodeFramework/ActionTD/DropTable")]
    public class DropTableData : ScriptableObject
    {
        [Header("=== Drop Items ===")]
        public List<DropEntry> Entries = new();

        [Header("=== Settings ===")]
        [Tooltip("드롭 아이템 분산 반경")]
        public float DropRadius = 2f;

        [Tooltip("최소 1개 보장")]
        public bool GuaranteeMinimumOne = true;
    }

    [System.Serializable]
    public class DropEntry
    {
        public string PoolKey;
        public GameObject Prefab;
        public int MinCount = 1;
        public int MaxCount = 3;
        [Range(0f, 10f)]
        public float Weight = 1f;
        [Range(0f, 1f)]
        public float DropChance = 1f;
        public bool IsGuaranteed;
    }

    public struct DropResult
    {
        public string PoolKey;
        public int Count;
        public List<GameObject> SpawnedObjects;
    }
}
