using UnityEngine;

namespace CyberStrike.IAP
{
    public enum IAPKind
    {
        Coins,
        WeaponSkin,
        RemoveAds,
    }

    /// <summary>Designer-authored definition of an in-app-purchase product.</summary>
    [CreateAssetMenu(menuName = "CyberStrike/IAP Product", fileName = "NewIAPProduct")]
    public class IAPProduct : ScriptableObject
    {
        public string productId = "com.cyberstrike.coins.small";
        public string displayName = "Small Coin Pack";
        public IAPKind kind = IAPKind.Coins;
        public int coinAmount = 500;
        public string skinId;
    }
}
