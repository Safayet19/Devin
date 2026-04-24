using System.Collections.Generic;
using UnityEngine;

namespace CyberStrike.Pooling
{
    /// <summary>
    /// Simple component-based object pool for one prefab.
    /// Use <see cref="PoolManager"/> for global access.
    /// Objects returned by <see cref="Get"/> are enabled; return them by
    /// calling <see cref="Release"/> (or having them call it on themselves).
    /// </summary>
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int initialSize = 16;
        [SerializeField] private int maxSize = 256;
        [SerializeField] private bool expandable = true;

        private readonly Stack<GameObject> _inactive = new Stack<GameObject>();
        private readonly HashSet<GameObject> _tracked = new HashSet<GameObject>();

        public GameObject Prefab => prefab;

        public void Initialize(GameObject poolPrefab, int size, bool canExpand = true)
        {
            prefab = poolPrefab;
            initialSize = size;
            expandable = canExpand;
            Prewarm();
        }

        private void Awake()
        {
            if (prefab != null && _inactive.Count == 0)
            {
                Prewarm();
            }
        }

        private void Prewarm()
        {
            for (int i = 0; i < initialSize; i++)
            {
                _inactive.Push(CreateInstance());
            }
        }

        private GameObject CreateInstance()
        {
            var go = Instantiate(prefab, transform);
            go.SetActive(false);
            _tracked.Add(go);
            var poolable = go.GetComponent<IPoolable>();
            poolable?.OnPooledCreated(this);
            return go;
        }

        public GameObject Get(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            GameObject go;
            if (_inactive.Count > 0)
            {
                go = _inactive.Pop();
            }
            else if (expandable && _tracked.Count < maxSize)
            {
                go = CreateInstance();
            }
            else
            {
                // Pool exhausted and can't expand; return null so caller can
                // decide how to fail safely.
                return null;
            }

            go.transform.SetParent(parent, worldPositionStays: false);
            go.transform.SetPositionAndRotation(position, rotation);
            go.SetActive(true);
            go.GetComponent<IPoolable>()?.OnPooledGet();
            return go;
        }

        public void Release(GameObject instance)
        {
            if (instance == null || !_tracked.Contains(instance))
            {
                if (instance != null) Destroy(instance);
                return;
            }
            instance.GetComponent<IPoolable>()?.OnPooledRelease();
            instance.SetActive(false);
            instance.transform.SetParent(transform, worldPositionStays: false);
            _inactive.Push(instance);
        }
    }

    /// <summary>
    /// Optional interface for objects that want pool lifecycle hooks
    /// (e.g. reset particles, clear trails, unsubscribe events).
    /// </summary>
    public interface IPoolable
    {
        void OnPooledCreated(ObjectPool pool);
        void OnPooledGet();
        void OnPooledRelease();
    }
}
