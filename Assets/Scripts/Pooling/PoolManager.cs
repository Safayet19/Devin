using System.Collections.Generic;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Pooling
{
    /// <summary>
    /// Global registry of object pools keyed by prefab.
    /// Call <see cref="Spawn"/> / <see cref="Despawn"/> instead of Instantiate
    /// / Destroy for any high-frequency object (bullets, hit VFX, enemies).
    /// </summary>
    public class PoolManager : Singleton<PoolManager>
    {
        [System.Serializable]
        public class PoolConfig
        {
            public GameObject prefab;
            public int initialSize = 16;
            public bool expandable = true;
        }

        [SerializeField] private List<PoolConfig> prewarmedPools = new List<PoolConfig>();

        private readonly Dictionary<GameObject, ObjectPool> _pools = new Dictionary<GameObject, ObjectPool>();

        protected override void Awake()
        {
            base.Awake();
            foreach (var cfg in prewarmedPools)
            {
                if (cfg.prefab != null) GetOrCreatePool(cfg.prefab, cfg.initialSize, cfg.expandable);
            }
        }

        public ObjectPool GetOrCreatePool(GameObject prefab, int initialSize = 16, bool expandable = true)
        {
            if (prefab == null) return null;
            if (_pools.TryGetValue(prefab, out var pool)) return pool;

            var go = new GameObject($"Pool_{prefab.name}");
            go.transform.SetParent(transform, false);
            pool = go.AddComponent<ObjectPool>();
            pool.Initialize(prefab, initialSize, expandable);
            _pools[prefab] = pool;
            return pool;
        }

        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            var pool = GetOrCreatePool(prefab);
            return pool != null ? pool.Get(position, rotation, parent) : null;
        }

        public void Despawn(GameObject instance)
        {
            if (instance == null) return;
            // The instance is parented to its pool after release; find pool
            // by walking up until we hit an ObjectPool or fall back to Destroy.
            var t = instance.transform.parent;
            while (t != null)
            {
                var pool = t.GetComponent<ObjectPool>();
                if (pool != null)
                {
                    pool.Release(instance);
                    return;
                }
                t = t.parent;
            }
            // Unknown origin — just destroy so we don't leak.
            Destroy(instance);
        }
    }
}
