using CyberStrike.Enemies;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Core
{
    /// <summary>
    /// Drops into each gameplay scene. Tells the GameManager the level has
    /// started, kicks off the WaveManager, and handles end-of-level flow.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [SerializeField] private WaveManager waveManager;
        [SerializeField] private GameMode modeForThisScene = GameMode.Campaign;

        private void Start()
        {
            GameManager.Instance?.ReportLevelStarted();

            if (waveManager == null) waveManager = FindObjectOfType<WaveManager>();

            if (waveManager != null)
            {
                if (modeForThisScene == GameMode.Survival) waveManager.BeginSurvival();
                else waveManager.BeginCampaign();
            }

            GameEvents.OnLevelCompleted += HandleLevelCompleted;
            GameEvents.OnLevelFailed    += HandleLevelFailed;
        }

        private void OnDestroy()
        {
            GameEvents.OnLevelCompleted -= HandleLevelCompleted;
            GameEvents.OnLevelFailed    -= HandleLevelFailed;
        }

        private void HandleLevelCompleted() => GameManager.Instance?.ReportLevelCompleted();
        private void HandleLevelFailed()    => GameManager.Instance?.ReportPlayerDeath();
    }
}
