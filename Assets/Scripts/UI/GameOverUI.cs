using CyberStrike.Ads;
using CyberStrike.Core;
using UnityEngine;

namespace CyberStrike.UI
{
    public class GameOverUI : MonoBehaviour
    {
        public void OnRetryButton()    => GameManager.Instance?.RetryLevel();
        public void OnMainMenuButton() => GameManager.Instance?.ReturnToMainMenu();
        public void OnWatchAdForCoinsButton() =>
            AdsManager.Instance?.ShowRewardedForCoins(null);
    }
}
