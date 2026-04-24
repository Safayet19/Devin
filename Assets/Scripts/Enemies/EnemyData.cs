using UnityEngine;

namespace CyberStrike.Enemies
{
    public enum EnemyArchetype
    {
        Melee,
        Ranged,
        Heavy,
    }

    /// <summary>
    /// Tuning data for a single enemy kind. Create via
    ///     Assets > Create > CyberStrike > Enemy Data
    /// </summary>
    [CreateAssetMenu(menuName = "CyberStrike/Enemy Data", fileName = "NewEnemyData")]
    public class EnemyData : ScriptableObject
    {
        [Header("Identity")]
        public string enemyId = "melee_robot";
        public string displayName = "Melee Robot";
        public EnemyArchetype archetype = EnemyArchetype.Melee;

        [Header("Stats")]
        public float maxHealth = 60f;
        public float moveSpeed = 3.5f;
        public float damage = 10f;
        public float attackRange = 1.6f;
        public float attackCooldown = 1.0f;
        public float detectionRadius = 25f;
        public float loseTargetRadius = 40f;

        [Header("Ranged")]
        public float projectileSpeed = 20f;
        public GameObject projectilePrefab;

        [Header("Rewards")]
        public int coinReward = 5;
        public int scoreReward = 10;

        [Header("Difficulty scaling (applied by WaveManager)")]
        public float healthScalePerWave = 0.08f;
        public float damageScalePerWave = 0.05f;
    }
}
