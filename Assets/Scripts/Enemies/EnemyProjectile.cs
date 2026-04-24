using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Enemies
{
    /// <summary>Simple kinematic/rigidbody enemy projectile (ranged attack).</summary>
    public class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] private float lifeTime = 4f;
        private float _damage;
        private GameObject _source;

        public void Configure(float damage, GameObject source)
        {
            _damage = damage;
            _source = source;
        }

        private void OnEnable() => Invoke(nameof(Despawn), lifeTime);
        private void OnDisable() => CancelInvoke();

        private void OnCollisionEnter(Collision c) => Hit(c.collider);
        private void OnTriggerEnter(Collider c) => Hit(c);

        private void Hit(Collider c)
        {
            var dmg = c.GetComponentInParent<IDamageable>();
            dmg?.TakeDamage(_damage, transform.position, -transform.forward, _source);
            Despawn();
        }

        private void Despawn() => Destroy(gameObject);
    }
}
