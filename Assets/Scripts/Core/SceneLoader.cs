using System.Collections;
using CyberStrike.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CyberStrike.Core
{
    /// <summary>Async scene swapper with fade-friendly events.</summary>
    public class SceneLoader : Singleton<SceneLoader>
    {
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string levelSelectScene = "LevelSelect";
        [SerializeField] private string gameplayScene = "Gameplay";
        [SerializeField] private string survivalScene = "Survival";

        public void LoadMainMenu()    => StartCoroutine(Load(mainMenuScene));
        public void LoadLevelSelect() => StartCoroutine(Load(levelSelectScene));
        public void LoadGameplayScene() => StartCoroutine(Load(gameplayScene));
        public void LoadSurvivalScene() => StartCoroutine(Load(survivalScene));

        private IEnumerator Load(string scene)
        {
            if (string.IsNullOrEmpty(scene)) yield break;
            var op = SceneManager.LoadSceneAsync(scene);
            while (!op.isDone) yield return null;
        }
    }
}
