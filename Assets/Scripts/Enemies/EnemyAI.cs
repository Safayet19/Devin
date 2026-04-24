using UnityEngine;
using UnityEngine.AI;

namespace CyberStrike.Enemies
{
    /// <summary>
    /// NavMeshAgent-based chase AI. Finds the nearest player via tag
    /// "Player", paths toward them, and hands off attacks to
    /// <see cref="EnemyAttack"/>.
    /// Bake a NavMesh on your level geometry (Window > AI > Navigation).
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAI : MonoBehaviour
    {
        [SerializeField] private EnemyData data;
        [SerializeField] private EnemyHealth health;
        [SerializeField] private EnemyAttack attack;

        private NavMeshAgent _agent;
        private Transform _target;
        private float _repathTimer;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            if (health == null) health = GetComponent<EnemyHealth>();
            if (attack == null) attack = GetComponent<EnemyAttack>();
        }

        private void OnEnable()
        {
            _target = null;
            if (data != null) _agent.speed = data.moveSpeed;
        }

        private void Update()
        {
            if (health != null && health.IsDead) return;

            _repathTimer -= Time.deltaTime;
            if (_repathTimer <= 0f)
            {
                _repathTimer = 0.3f;
                AcquireTarget();
                if (_target != null && _agent.isOnNavMesh)
                {
                    _agent.SetDestination(_target.position);
                }
            }

            if (_target != null && attack != null)
            {
                float dist = Vector3.Distance(transform.position, _target.position);
                if (dist <= (data != null ? data.attackRange : 2f))
                {
                    _agent.ResetPath();
                    transform.rotation = Quaternion.Slerp(transform.rotation,
                        Quaternion.LookRotation((_target.position - transform.position).normalized),
                        8f * Time.deltaTime);
                    attack.TryAttack(_target);
                }
            }
        }

        private void AcquireTarget()
        {
            if (_target != null)
            {
                float d = Vector3.Distance(transform.position, _target.position);
                if (d <= (data != null ? data.loseTargetRadius : 50f)) return;
                _target = null;
            }

            var players = GameObject.FindGameObjectsWithTag("Player");
            float best = float.MaxValue;
            foreach (var p in players)
            {
                float d = Vector3.Distance(transform.position, p.transform.position);
                if (d < best && d <= (data != null ? data.detectionRadius : 30f))
                {
                    best = d;
                    _target = p.transform;
                }
            }
        }
    }
}
