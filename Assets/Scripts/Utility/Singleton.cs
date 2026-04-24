using UnityEngine;

namespace CyberStrike.Utility
{
    /// <summary>
    /// Generic MonoBehaviour singleton. Survives scene loads when
    /// <see cref="PersistBetweenScenes"/> is true.
    /// Subclass it like:
    ///     public class GameManager : Singleton<GameManager> { ... }
    /// </summary>
    public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;
        private static readonly object _lock = new object();
        private static bool _applicationIsQuitting;

        [SerializeField] protected bool PersistBetweenScenes = true;

        public static T Instance
        {
            get
            {
                if (_applicationIsQuitting)
                {
                    return null;
                }

                lock (_lock)
                {
                    if (_instance != null)
                    {
                        return _instance;
                    }

                    _instance = FindObjectOfType<T>();
                    if (_instance != null)
                    {
                        return _instance;
                    }

                    var go = new GameObject($"[{typeof(T).Name}]");
                    _instance = go.AddComponent<T>();
                    return _instance;
                }
            }
        }

        protected virtual void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this as T;
            if (PersistBetweenScenes && transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        protected virtual void OnApplicationQuit()
        {
            _applicationIsQuitting = true;
        }
    }
}
