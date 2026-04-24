using CyberStrike.Save;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Core
{
    /// <summary>
    /// Top-level flow controller. Tracks game mode, state, and current
    /// level. Persists between scenes. Other systems subscribe to its
    /// GameEvents broadcasts.
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        public GameMode Mode { get; private set; } = GameMode.None;
        public GameState State { get; private set; } = GameState.MainMenu;
        public int CurrentCampaignLevel { get; private set; } = 1;

        protected override void Awake()
        {
            base.Awake();
            Application.targetFrameRate = 60;
            // Pre-load save data.
            SaveSystem.Load();
        }

        public void StartCampaign(int levelNumber)
        {
            Mode = GameMode.Campaign;
            CurrentCampaignLevel = levelNumber;
            SetState(GameState.Loading);
            SceneLoader.Instance?.LoadGameplayScene();
        }

        public void StartSurvival()
        {
            Mode = GameMode.Survival;
            SetState(GameState.Loading);
            SceneLoader.Instance?.LoadSurvivalScene();
        }

        public void ReportLevelStarted()
        {
            SetState(GameState.Playing);
            GameEvents.RaiseLevelStarted();
        }

        public void ReportLevelCompleted()
        {
            if (Mode == GameMode.Campaign)
            {
                PlayerProgress.MarkCampaignLevelCompleted(CurrentCampaignLevel);
            }
            SetState(GameState.Victory);
            GameEvents.RaiseLevelCompleted();
        }

        public void ReportPlayerDeath()
        {
            SetState(GameState.GameOver);
            GameEvents.RaiseLevelFailed();
        }

        public void Pause()
        {
            if (State != GameState.Playing) return;
            Time.timeScale = 0f;
            SetState(GameState.Paused);
            GameEvents.RaiseGamePaused();
        }

        public void Resume()
        {
            if (State != GameState.Paused) return;
            Time.timeScale = 1f;
            SetState(GameState.Playing);
            GameEvents.RaiseGameResumed();
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            Mode = GameMode.None;
            SetState(GameState.MainMenu);
            SceneLoader.Instance?.LoadMainMenu();
        }

        public void RetryLevel()
        {
            Time.timeScale = 1f;
            if (Mode == GameMode.Survival) StartSurvival();
            else StartCampaign(CurrentCampaignLevel);
        }

        public void NextLevel()
        {
            if (Mode != GameMode.Campaign) { ReturnToMainMenu(); return; }
            StartCampaign(CurrentCampaignLevel + 1);
        }

        private void SetState(GameState s) => State = s;
    }
}
