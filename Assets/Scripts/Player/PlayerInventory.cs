using System.Collections.Generic;
using CyberStrike.Save;
using CyberStrike.Utility;
using CyberStrike.Weapons;
using UnityEngine;

namespace CyberStrike.Player
{
    /// <summary>
    /// Maps the set of weapons on the player rig to the saved unlock/upgrade
    /// state. Responsible for applying upgrades (damage, magazine, etc.) on
    /// scene load.
    /// </summary>
    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private WeaponSwitcher switcher;
        [SerializeField] private List<WeaponData> ownedDataReferences = new List<WeaponData>();

        private void Awake()
        {
            if (switcher == null) switcher = GetComponentInChildren<WeaponSwitcher>();
        }

        private void Start()
        {
            ApplyUnlocks();
            ApplyUpgrades();
        }

        public void ApplyUnlocks()
        {
            foreach (var data in ownedDataReferences)
            {
                if (data == null) continue;
                if (data.unlockedByDefault && !PlayerProgress.IsWeaponUnlocked(data.weaponId))
                {
                    PlayerProgress.UnlockWeapon(data.weaponId);
                }
            }
        }

        public void ApplyUpgrades()
        {
            foreach (var data in ownedDataReferences)
            {
                if (data == null) continue;
                int damageLevel = PlayerProgress.GetUpgradeLevel($"{data.weaponId}.damage");
                int magLevel    = PlayerProgress.GetUpgradeLevel($"{data.weaponId}.mag");
                // Illustrative per-level multipliers; tweak in balance pass.
                data.damage        = data.damage         * (1f + 0.1f * damageLevel);
                data.magazineSize  = data.magazineSize   + 2 * magLevel;
            }
        }

        public bool TryPurchaseWeapon(WeaponData data)
        {
            if (data == null || PlayerProgress.IsWeaponUnlocked(data.weaponId)) return false;
            if (!PlayerProgress.SpendCoins(data.unlockCost)) return false;
            PlayerProgress.UnlockWeapon(data.weaponId);
            return true;
        }

        public bool TryUpgrade(string weaponId, string stat, int cost)
        {
            if (!PlayerProgress.SpendCoins(cost)) return false;
            int level = PlayerProgress.GetUpgradeLevel($"{weaponId}.{stat}");
            PlayerProgress.SetUpgradeLevel($"{weaponId}.{stat}", level + 1);
            return true;
        }
    }
}
