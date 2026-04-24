using CyberStrike.Core;
using UnityEngine;

namespace CyberStrike.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        public void OnCampaignButton()   => SceneLoader.Instance?.LoadLevelSelect();
        public void OnSurvivalButton()   => GameManager.Instance?.StartSurvival();
        public void OnSettingsButton()   { /* open settings panel (wired in UI) */ }
        public void OnQuitButton()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
