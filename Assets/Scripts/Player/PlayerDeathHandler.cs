using System.Collections;
using CyberStrike.Core;
using UnityEngine;

namespace CyberStrike.Player
{
    /// <summary>
    /// Listens for the player's death and notifies <see cref="GameManager"/>
    /// after a short delay (so death animations can play).
    /// </summary>
    [RequireComponent(typeof(PlayerHealth))]
    public class PlayerDeathHandler : MonoBehaviour
    {
        [SerializeField] private float delayBeforeGameOver = 1.5f;
        [SerializeField] private Transform respawnPoint;

        private PlayerHealth _health;

        private void Awake()
        {
            _health = GetComponent<PlayerHealth>();
            _health.OnDied += HandleDeath;
        }

        private void OnDestroy()
        {
            if (_health != null) _health.OnDied -= HandleDeath;
        }

        private void HandleDeath()
        {
            StartCoroutine(GameOverAfterDelay());
        }

        private IEnumerator GameOverAfterDelay()
        {
            yield return new WaitForSeconds(delayBeforeGameOver);
            GameManager.Instance?.ReportPlayerDeath();
        }

        public void Respawn()
        {
            if (respawnPoint != null) _health.Respawn(respawnPoint.position);
            else _health.Respawn(transform.position);
        }
    }
}
