using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Enemies
{
    /// <summary>
    /// Generic attack component. For <see cref="EnemyArchetype.Melee"/> it
    /// applies damage instantly when in range; for ranged it spawns a
    /// projectile toward the target.
    /// </summary>
    public class EnemyAttack : MonoBehaviour
    {
        [SerializeField] private EnemyData data;
        [SerializeField] private Transform muzzle;
        [SerializeField] private AudioSource attackAudio;

        private float _nextAttackTime;
        private float _damageMultiplier = 1f;

        public void SetDamageMultiplier(float m) => _damageMultiplier = Mathf.Max(0.01f, m);

        public void TryAttack(Transform target)
        {
            if (data == null || target == null) return;
            if (Time.time < _nextAttackTime) return;
            _nextAttackTime = Time.time + data.attackCooldown;

            if (attackAudio != null) attackAudio.Play();

            float damage = data.damage * _damageMultiplier;

            if (data.archetype == EnemyArchetype.Ranged && data.projectilePrefab != null)
            {
                Vector3 origin = muzzle != null ? muzzle.position : transform.position + Vector3.up * 1.2f;
                Vector3 dir = (target.position + Vector3.up * 1f - origin).normalized;
                var go = Instantiate(data.projectilePrefab, origin, Quaternion.LookRotation(dir));
                var rb = go.GetComponent<Rigidbody>();
                if (rb != null) rb.velocity = dir * data.projectileSpeed;
                var eProj = go.GetComponent<EnemyProjectile>();
                if (eProj != null) eProj.Configure(damage, gameObject);
            }
            else
            {
                var d = target.GetComponentInParent<IDamageable>();
                d?.TakeDamage(damage, target.position, -transform.forward, gameObject);
            }
        }
    }
}
