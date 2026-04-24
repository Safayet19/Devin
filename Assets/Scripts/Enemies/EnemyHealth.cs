using CyberStrike.Economy;
using CyberStrike.Pooling;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Enemies
{
    /// <summary>HP, coin drop, pooled despawn.</summary>
    public class EnemyHealth : MonoBehaviour, IDamageable, ITargetable
    {
        [SerializeField] private EnemyData data;
        [SerializeField] private GameObject deathEffectPrefab;

        public float MaxHealth { get; private set; }
        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }

        public Transform Transform => transform;
        public bool IsAlive => !IsDead;
        public Vector3 AimPoint => transform.position + Vector3.up * 1.4f;

        public EnemyData Data => data;
        public System.Action<EnemyHealth> OnDied;

        public void Configure(EnemyData newData, float healthMultiplier, float damageMultiplier)
        {
            data = newData;
            MaxHealth = data.maxHealth * healthMultiplier;
            CurrentHealth = MaxHealth;
            IsDead = false;
            // damageMultiplier is forwarded to EnemyAttack via GetComponent:
            var atk = GetComponent<EnemyAttack>();
            if (atk != null) atk.SetDamageMultiplier(damageMultiplier);
        }

        private void OnEnable()
        {
            if (data != null && CurrentHealth <= 0f)
            {
                MaxHealth = data.maxHealth;
                CurrentHealth = MaxHealth;
                IsDead = false;
            }
        }

        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal, GameObject source)
        {
            if (IsDead) return;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            if (CurrentHealth <= 0f) Die();
        }

        private void Die()
        {
            IsDead = true;
            if (deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            }
            if (data != null && data.coinReward > 0)
            {
                CurrencyManager.AwardCoins(data.coinReward);
            }
            GameEvents.RaiseEnemyKilled(gameObject);
            OnDied?.Invoke(this);

            if (PoolManager.Instance != null) PoolManager.Instance.Despawn(gameObject);
            else Destroy(gameObject, 0.5f);
        }
    }
}
