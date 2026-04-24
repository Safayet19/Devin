using System.Collections;
using CyberStrike.Effects;
using CyberStrike.Pooling;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Weapons
{
    /// <summary>
    /// Physics grenade / rocket. Explodes on impact or after
    /// <see cref="fuseTime"/> seconds.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Projectile : MonoBehaviour, IPoolable
    {
        [SerializeField] private GameObject explosionPrefab;
        [SerializeField] private LayerMask damageMask = ~0;
        [SerializeField] private float fuseTime = 3f;
        [SerializeField] private bool explodeOnContact = true;

        private Rigidbody _rb;
        private float _explosionDamage;
        private float _explosionRadius;
        private GameObject _source;
        private ObjectPool _pool;
        private Coroutine _fuse;

        private void Awake() => _rb = GetComponent<Rigidbody>();

        public void Launch(Vector3 velocity, float damage, float radius, GameObject source)
        {
            _explosionDamage = damage;
            _explosionRadius = radius;
            _source = source;
            _rb.velocity = velocity;
            _rb.angularVelocity = Random.insideUnitSphere * 8f;
            _fuse = StartCoroutine(FuseCountdown());
        }

        private IEnumerator FuseCountdown()
        {
            yield return new WaitForSeconds(fuseTime);
            Explode();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (explodeOnContact) Explode();
        }

        private void Explode()
        {
            EffectManager.SpawnHitEffect(explosionPrefab, transform.position, Quaternion.identity);

            // Apply radial damage
            var hits = Physics.OverlapSphere(transform.position, _explosionRadius, damageMask, QueryTriggerInteraction.Ignore);
            foreach (var h in hits)
            {
                var dmg = h.GetComponentInParent<IDamageable>();
                if (dmg == null) continue;
                float distance = Vector3.Distance(h.ClosestPoint(transform.position), transform.position);
                float falloff = 1f - Mathf.Clamp01(distance / _explosionRadius);
                dmg.TakeDamage(_explosionDamage * falloff,
                    transform.position,
                    (h.transform.position - transform.position).normalized,
                    _source);
            }

            if (_fuse != null) { StopCoroutine(_fuse); _fuse = null; }
            if (PoolManager.Instance != null) PoolManager.Instance.Despawn(gameObject);
            else Destroy(gameObject);
        }

        public void OnPooledCreated(ObjectPool pool) => _pool = pool;
        public void OnPooledGet()
        {
            if (_rb != null)
            {
                _rb.velocity = Vector3.zero;
                _rb.angularVelocity = Vector3.zero;
            }
        }
        public void OnPooledRelease()
        {
            if (_fuse != null) { StopCoroutine(_fuse); _fuse = null; }
        }
    }
}
