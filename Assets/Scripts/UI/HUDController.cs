using CyberStrike.Core;
using CyberStrike.Save;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.UI
{
    /// <summary>
    /// Show/hide the gameplay HUD based on game state and current wave.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private GameObject hudRoot;
        [SerializeField] private GameObject pauseRoot;
        [SerializeField] private GameObject gameOverRoot;
        [SerializeField] private GameObject victoryRoot;

        private void OnEnable()
        {
            GameEvents.OnGamePaused     += ShowPause;
            GameEvents.OnGameResumed    += HidePause;
            GameEvents.OnLevelFailed    += ShowGameOver;
            GameEvents.OnLevelCompleted += ShowVictory;
            GameEvents.OnLevelStarted   += ShowHud;
        }

        private void OnDisable()
        {
            GameEvents.OnGamePaused     -= ShowPause;
            GameEvents.OnGameResumed    -= HidePause;
            GameEvents.OnLevelFailed    -= ShowGameOver;
            GameEvents.OnLevelCompleted -= ShowVictory;
            GameEvents.OnLevelStarted   -= ShowHud;
        }

        private void ShowHud()
        {
            if (hudRoot != null) hudRoot.SetActive(true);
            if (pauseRoot != null) pauseRoot.SetActive(false);
            if (gameOverRoot != null) gameOverRoot.SetActive(false);
            if (victoryRoot != null) victoryRoot.SetActive(false);
        }

        private void ShowPause() => SetPanel(pauseRoot);
        private void HidePause() { if (pauseRoot != null) pauseRoot.SetActive(false); }
        private void ShowGameOver() => SetPanel(gameOverRoot);
        private void ShowVictory()  => SetPanel(victoryRoot);

        private void SetPanel(GameObject panel)
        {
            if (hudRoot != null) hudRoot.SetActive(false);
            if (pauseRoot != null) pauseRoot.SetActive(panel == pauseRoot);
            if (gameOverRoot != null) gameOverRoot.SetActive(panel == gameOverRoot);
            if (victoryRoot != null) victoryRoot.SetActive(panel == victoryRoot);
        }
    }
}
