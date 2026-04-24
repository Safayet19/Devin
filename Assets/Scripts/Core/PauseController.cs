using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Core
{
    /// <summary>Hardware back-button + UI pause-button glue.</summary>
    public class PauseController : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (GameManager.Instance != null && GameManager.Instance.State == GameState.Playing)
                    GameManager.Instance.Pause();
                else if (GameManager.Instance != null && GameManager.Instance.State == GameState.Paused)
                    GameManager.Instance.Resume();
            }
        }

        public void OnPauseButton()  => GameManager.Instance?.Pause();
        public void OnResumeButton() => GameManager.Instance?.Resume();
    }
}
