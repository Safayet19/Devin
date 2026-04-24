using System;
using CyberStrike.Economy;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Ads
{
    /// <summary>
    /// Wraps a rewarded-ad provider. Use <see cref="SetProvider"/> to plug in
    /// UnityAds / AdMob / IronSource / AppLovin. Default is a stub that
    /// auto-grants the reward so development builds keep working.
    /// </summary>
    public class AdsManager : Singleton<AdsManager>
    {
        [SerializeField] private int rewardCoinAmount = 50;
        private IRewardedAd _provider;

        protected override void Awake()
        {
            base.Awake();
            _provider ??= new DummyRewardedAd();
            _provider.Load();
        }

        public void SetProvider(IRewardedAd provider)
        {
            _provider = provider ?? new DummyRewardedAd();
            _provider.Load();
        }

        public bool IsRewardedAdReady => _provider != null && _provider.IsLoaded;

        public void ShowRewardedForCoins(Action<bool> onFinished = null)
        {
            if (_provider == null) { onFinished?.Invoke(false); return; }
            _provider.Show(success =>
            {
                if (success)
                {
                    CurrencyManager.AwardCoins(rewardCoinAmount);
                }
                _provider.Load();
                onFinished?.Invoke(success);
            });
        }

        private sealed class DummyRewardedAd : IRewardedAd
        {
            public bool IsLoaded { get; private set; }
            public void Load() => IsLoaded = true;
            public void Show(Action<bool> onClosed)
            {
                Debug.Log("[AdsManager] DummyRewardedAd.Show — auto-granting reward.");
                IsLoaded = false;
                onClosed?.Invoke(true);
            }
        }
    }
}
