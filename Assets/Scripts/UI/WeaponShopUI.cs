using System.Collections.Generic;
using CyberStrike.Economy;
using CyberStrike.Save;
using CyberStrike.Weapons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CyberStrike.UI
{
    /// <summary>
    /// Minimal shop panel that lists weapons, their unlock cost, and
    /// per-stat upgrades. Designed for a main-menu screen.
    /// </summary>
    public class WeaponShopUI : MonoBehaviour
    {
        [SerializeField] private List<WeaponData> catalogue = new List<WeaponData>();
        [SerializeField] private RectTransform listRoot;
        [SerializeField] private GameObject rowPrefab;
        [SerializeField] private CoinUI coinDisplay;

        private void OnEnable() => Rebuild();

        public void Rebuild()
        {
            if (listRoot == null || rowPrefab == null) return;
            foreach (Transform c in listRoot) Destroy(c.gameObject);

            foreach (var weapon in catalogue)
            {
                if (weapon == null) continue;
                var row = Instantiate(rowPrefab, listRoot);
                var label = row.GetComponentInChildren<TMP_Text>();
                var button = row.GetComponentInChildren<Button>();
                bool unlocked = PlayerProgress.IsWeaponUnlocked(weapon.weaponId);

                if (label != null)
                {
                    label.text = unlocked
                        ? $"{weapon.displayName} — UNLOCKED"
                        : $"{weapon.displayName} — {weapon.unlockCost} coins";
                }

                if (button != null)
                {
                    button.interactable = !unlocked && PlayerProgress.Coins >= weapon.unlockCost;
                    var captured = weapon;
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(() => BuyWeapon(captured));
                }
            }
        }

        private void BuyWeapon(WeaponData weapon)
        {
            if (weapon == null) return;
            if (!PlayerProgress.SpendCoins(weapon.unlockCost)) return;
            PlayerProgress.UnlockWeapon(weapon.weaponId);
            Rebuild();
        }

        public void UpgradeDamage(string weaponId) => UpgradeManager.TryPurchase(weaponId, "damage");
        public void UpgradeMagazine(string weaponId) => UpgradeManager.TryPurchase(weaponId, "mag");
    }
}
