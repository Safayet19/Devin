using System.Collections.Generic;
using CyberStrike.Pooling;
using UnityEngine;

namespace CyberStrike.Enemies
{
    /// <summary>
    /// Point or area-based enemy spawner. Used both by the campaign level
    /// directly and by <see cref="WaveManager"/> in survival mode.
    /// Uses <see cref="PoolManager"/> when available to avoid GC spikes.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [System.Serializable]
        public class SpawnPoint
        {
            public Transform location;
            public float weight = 1f;
        }

        [SerializeField] private List<SpawnPoint> spawnPoints = new List<SpawnPoint>();
        [SerializeField] private float groundCheckDistance = 5f;
        [SerializeField] private LayerMask groundMask = ~0;

        public GameObject Spawn(GameObject prefab, EnemyData data, float healthMul, float damageMul)
        {
            if (prefab == null || spawnPoints.Count == 0) return null;

            var point = PickWeightedPoint();
            Vector3 pos = point != null && point.location != null ? point.location.position : transform.position;

            // Snap to ground so pooled enemies don't float if the spawn
            // point isn't exactly at terrain height.
            if (Physics.Raycast(pos + Vector3.up * groundCheckDistance, Vector3.down,
                    out var hit, groundCheckDistance * 2f, groundMask, QueryTriggerInteraction.Ignore))
            {
                pos = hit.point;
            }

            var go = PoolManager.Instance != null
                ? PoolManager.Instance.Spawn(prefab, pos, Quaternion.identity)
                : Instantiate(prefab, pos, Quaternion.identity);
            if (go == null) return null;

            var health = go.GetComponent<EnemyHealth>();
            if (health != null && data != null) health.Configure(data, healthMul, damageMul);

            return go;
        }

        private SpawnPoint PickWeightedPoint()
        {
            float total = 0f;
            foreach (var p in spawnPoints) if (p != null) total += Mathf.Max(0f, p.weight);
            if (total <= 0f) return spawnPoints.Count > 0 ? spawnPoints[0] : null;

            float r = Random.Range(0f, total);
            float acc = 0f;
            foreach (var p in spawnPoints)
            {
                if (p == null) continue;
                acc += Mathf.Max(0f, p.weight);
                if (r <= acc) return p;
            }
            return spawnPoints[spawnPoints.Count - 1];
        }
    }
}
