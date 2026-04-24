using CyberStrike.Effects;
using CyberStrike.Pooling;
using UnityEngine;

namespace CyberStrike.Weapons
{
    /// <summary>
    /// Grenade launcher / rocket launcher: spawns a physics projectile
    /// from <see cref="WeaponBase.muzzle"/>.
    /// </summary>
    public class ProjectileWeapon : WeaponBase
    {
        protected override void FireOnce(Vector3 origin, Vector3 direction)
        {
            if (data.projectilePrefab == null) return;

            var go = PoolManager.Instance != null
                ? PoolManager.Instance.Spawn(data.projectilePrefab, muzzle.position, Quaternion.LookRotation(direction))
                : Instantiate(data.projectilePrefab, muzzle.position, Quaternion.LookRotation(direction));

            if (go == null) return;

            var projectile = go.GetComponent<Projectile>();
            if (projectile != null)
            {
                projectile.Launch(
                    direction * data.projectileSpeed,
                    data.projectileExplosionDamage,
                    data.projectileExplosionRadius,
                    gameObject);
            }

            EffectManager.SpawnMuzzleFlash(data.muzzleFlashPrefab, muzzle);
        }
    }
}
