using CyberStrike.Effects;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Weapons
{
    /// <summary>
    /// Pistol, Rifle, Shotgun, Sniper — anything that hits on the same frame.
    /// </summary>
    public class HitscanWeapon : WeaponBase
    {
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private GameObject bulletTrailPrefab;
        [SerializeField] private GameObject impactEffectPrefab;

        protected override void FireOnce(Vector3 origin, Vector3 direction)
        {
            int pellets = Mathf.Max(1, data.pelletsPerShot);
            for (int i = 0; i < pellets; i++)
            {
                Vector3 dir = ApplySpread(direction, data.spreadDegrees);
                if (Physics.Raycast(origin, dir, out var hit, data.range, hitMask, QueryTriggerInteraction.Ignore))
                {
                    float damage = data.damage;
                    var hitBox = hit.collider.GetComponent<HeadshotMarker>();
                    if (hitBox != null) damage *= data.headshotMultiplier;

                    var damageable = hit.collider.GetComponentInParent<IDamageable>();
                    damageable?.TakeDamage(damage, hit.point, hit.normal, gameObject);

                    EffectManager.SpawnHitEffect(impactEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                    EffectManager.SpawnBulletTrail(bulletTrailPrefab, muzzle.position, hit.point);
                }
                else
                {
                    Vector3 endPoint = origin + dir * data.range;
                    EffectManager.SpawnBulletTrail(bulletTrailPrefab, muzzle.position, endPoint);
                }
            }

            EffectManager.SpawnMuzzleFlash(data.muzzleFlashPrefab, muzzle);
        }
    }

    /// <summary>
    /// Attach to collider children representing critical hitboxes (e.g. the
    /// head bone's collider) to apply <see cref="WeaponData.headshotMultiplier"/>.
    /// </summary>
    public class HeadshotMarker : MonoBehaviour { }
}
