using CyberStrike.Pooling;
using UnityEngine;

namespace CyberStrike.Effects
{
    /// <summary>
    /// Helper to spawn pooled VFX without each caller needing to know
    /// whether a <see cref="PoolManager"/> exists.
    /// </summary>
    public static class EffectManager
    {
        public static void SpawnMuzzleFlash(GameObject prefab, Transform muzzle)
        {
            if (prefab == null || muzzle == null) return;
            var go = PoolManager.Instance != null
                ? PoolManager.Instance.Spawn(prefab, muzzle.position, muzzle.rotation)
                : Object.Instantiate(prefab, muzzle.position, muzzle.rotation);
            if (go != null) go.transform.SetParent(muzzle, worldPositionStays: true);
        }

        public static void SpawnHitEffect(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null) return;
            if (PoolManager.Instance != null) PoolManager.Instance.Spawn(prefab, position, rotation);
            else Object.Instantiate(prefab, position, rotation);
        }

        public static void SpawnBulletTrail(GameObject prefab, Vector3 start, Vector3 end)
        {
            if (prefab == null) return;
            var go = PoolManager.Instance != null
                ? PoolManager.Instance.Spawn(prefab, start, Quaternion.identity)
                : Object.Instantiate(prefab, start, Quaternion.identity);
            if (go == null) return;
            var trail = go.GetComponent<BulletTrail>();
            if (trail != null) trail.Play(start, end);
        }
    }
}
