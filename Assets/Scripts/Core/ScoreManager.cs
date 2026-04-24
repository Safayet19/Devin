using CyberStrike.Enemies;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Core
{
    /// <summary>Tracks in-run score (distinct from persistent coins).</summary>
    public class ScoreManager : Singleton<ScoreManager>
    {
        public int Score { get; private set; }
        public int Kills { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            GameEvents.OnEnemyKilled += HandleKill;
            GameEvents.OnLevelStarted += Reset;
        }

        private void OnDestroy()
        {
            GameEvents.OnEnemyKilled -= HandleKill;
            GameEvents.OnLevelStarted -= Reset;
        }

        private void HandleKill(GameObject go)
        {
            Kills++;
            var h = go.GetComponent<EnemyHealth>();
            Score += h != null && h.Data != null ? h.Data.scoreReward : 1;
        }

        private void Reset()
        {
            Score = 0;
            Kills = 0;
        }
    }
}
