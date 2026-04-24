using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Player
{
    /// <summary>
    /// Player health + respawn. Raises GameEvents so the HUD and game flow
    /// layers don't need direct refs to this component.
    /// </summary>
    public class PlayerHealth : MonoBehaviour, IDamageable, ITargetable
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float invulnerabilitySeconds = 0.4f;
        [SerializeField] private float regenPerSecond = 0f;
        [SerializeField] private float regenDelay = 5f;

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }
        public Transform Transform => transform;
        public bool IsAlive => !IsDead;
        public Vector3 AimPoint => transform.position + Vector3.up * 1.6f;

        private float _lastDamageTime;
        private float _nextVulnerableTime;

        public System.Action OnDied;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        private void Start()
        {
            GameEvents.RaisePlayerHealthChanged(CurrentHealth, maxHealth);
        }

        private void Update()
        {
            if (IsDead || regenPerSecond <= 0f) return;
            if (Time.time - _lastDamageTime < regenDelay) return;
            if (CurrentHealth >= maxHealth) return;

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + regenPerSecond * Time.deltaTime);
            GameEvents.RaisePlayerHealthChanged(CurrentHealth, maxHealth);
        }

        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal, GameObject source)
        {
            if (IsDead || amount <= 0f) return;
            if (Time.time < _nextVulnerableTime) return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            _lastDamageTime = Time.time;
            _nextVulnerableTime = Time.time + invulnerabilitySeconds;
            GameEvents.RaisePlayerHealthChanged(CurrentHealth, maxHealth);

            if (CurrentHealth <= 0f) Die();
        }

        public void Heal(float amount)
        {
            if (IsDead) return;
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            GameEvents.RaisePlayerHealthChanged(CurrentHealth, maxHealth);
        }

        private void Die()
        {
            IsDead = true;
            OnDied?.Invoke();
            GameEvents.RaisePlayerDied();
        }

        public void Respawn(Vector3 position)
        {
            transform.position = position;
            IsDead = false;
            CurrentHealth = maxHealth;
            GameEvents.RaisePlayerHealthChanged(CurrentHealth, maxHealth);
            GameEvents.RaisePlayerRespawned();
        }

        public void SetMaxHealth(float newMax, bool fillToNew = false)
        {
            maxHealth = Mathf.Max(1f, newMax);
            if (fillToNew || CurrentHealth > maxHealth) CurrentHealth = maxHealth;
            GameEvents.RaisePlayerHealthChanged(CurrentHealth, maxHealth);
        }
    }
}
