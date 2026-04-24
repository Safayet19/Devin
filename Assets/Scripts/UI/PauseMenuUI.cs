using CyberStrike.Core;
using UnityEngine;

namespace CyberStrike.UI
{
    public class PauseMenuUI : MonoBehaviour
    {
        public void OnResumeButton()   => GameManager.Instance?.Resume();
        public void OnRetryButton()    => GameManager.Instance?.RetryLevel();
        public void OnMainMenuButton() => GameManager.Instance?.ReturnToMainMenu();
    }
}
