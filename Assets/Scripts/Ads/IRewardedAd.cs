using System;

namespace CyberStrike.Ads
{
    /// <summary>
    /// Abstraction so game code doesn't depend on a specific ad SDK.
    /// Implement this against UnityAds, AdMob, AppLovin MAX, IronSource, etc.
    /// </summary>
    public interface IRewardedAd
    {
        bool IsLoaded { get; }
        void Load();
        /// <summary>Callback receives `true` if the user watched to completion.</summary>
        void Show(Action<bool> onClosed);
    }
}
