using System;
using System.Collections.Generic;
using CyberStrike.Economy;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.IAP
{
    /// <summary>
    /// Stub IAP manager. In a production build, wire this up to
    /// <c>UnityEngine.Purchasing</c>. The stub completes purchases
    /// immediately so the Store UI can be built and tested without a Play
    /// Console billing config.
    /// </summary>
    public class IAPManager : Singleton<IAPManager>
    {
        [SerializeField] private List<IAPProduct> catalogue = new List<IAPProduct>();

        public IReadOnlyList<IAPProduct> Catalogue => catalogue;

        public bool HasRemovedAds { get; private set; }

        /// <summary>Callback receives true if the purchase succeeded.</summary>
        public void BuyProduct(IAPProduct product, Action<bool> onFinished = null)
        {
            if (product == null) { onFinished?.Invoke(false); return; }

            // TODO: In the real integration, forward to UnityEngine.Purchasing.
            Debug.Log($"[IAPManager] Fulfilling (stub) purchase: {product.productId}");

            switch (product.kind)
            {
                case IAPKind.Coins:
                    CurrencyManager.AwardCoins(product.coinAmount);
                    break;
                case IAPKind.RemoveAds:
                    HasRemovedAds = true;
                    break;
                case IAPKind.WeaponSkin:
                    // Skin unlock would go into PlayerProgress; left as TODO
                    // so the user can wire it to their cosmetics system.
                    break;
            }

            onFinished?.Invoke(true);
        }
    }
}
