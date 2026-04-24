using CyberStrike.Enemies;
using CyberStrike.Save;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Core
{
    /// <summary>
    /// Thin wrapper around <see cref="WaveManager"/> for the survival scene.
    /// Tracks the best wave and surfaces it for the UI.
    /// </summary>
    public class SurvivalManager : MonoBehaviour
    {
        [SerializeField] private WaveManager waveManager;

        public int CurrentWave => waveManager != null ? waveManager.CurrentWave : 0;
        public int BestWave => PlayerProgress.BestSurvivalWave;

        private void Start()
        {
            if (waveManager == null) waveManager = FindObjectOfType<WaveManager>();
            GameEvents.OnPlayerDied += HandleDefeat;
        }

        private void OnDestroy() => GameEvents.OnPlayerDied -= HandleDefeat;

        private void HandleDefeat()
        {
            waveManager?.Stop();
            GameEvents.RaiseLevelFailed();
        }
    }
}
