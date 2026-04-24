using System.Collections.Generic;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Save
{
    /// <summary>
    /// Facade over <see cref="SaveSystem"/> that game code calls into.
    /// Raises GameEvents so UI updates automatically.
    /// </summary>
    public static class PlayerProgress
    {
        // -------- Coins ----------------------------------------------------
        public static int Coins => SaveSystem.Current.coins;

        public static void AddCoins(int amount)
        {
            if (amount <= 0) return;
            SaveSystem.Current.coins += amount;
            SaveSystem.Save();
            GameEvents.RaiseCoinsEarned(amount);
            GameEvents.RaiseCoinsChanged(SaveSystem.Current.coins);
        }

        public static bool SpendCoins(int amount)
        {
            if (amount <= 0 || SaveSystem.Current.coins < amount) return false;
            SaveSystem.Current.coins -= amount;
            SaveSystem.Save();
            GameEvents.RaiseCoinsChanged(SaveSystem.Current.coins);
            return true;
        }

        // -------- Weapons --------------------------------------------------
        public static bool IsWeaponUnlocked(string weaponId) =>
            SaveSystem.Current.unlockedWeapons.Contains(weaponId);

        public static void UnlockWeapon(string weaponId)
        {
            if (string.IsNullOrEmpty(weaponId) || IsWeaponUnlocked(weaponId)) return;
            SaveSystem.Current.unlockedWeapons.Add(weaponId);
            SaveSystem.Save();
            GameEvents.RaiseWeaponUnlocked(weaponId);
        }

        public static string EquippedWeaponId
        {
            get => SaveSystem.Current.equippedWeaponId;
            set
            {
                SaveSystem.Current.equippedWeaponId = value;
                SaveSystem.Save();
            }
        }

        // -------- Upgrades -------------------------------------------------
        public static int GetUpgradeLevel(string key)
        {
            var list = SaveSystem.Current.upgrades;
            for (int i = 0; i < list.Count; i++)
                if (list[i].key == key) return list[i].level;
            return 0;
        }

        public static void SetUpgradeLevel(string key, int level)
        {
            var list = SaveSystem.Current.upgrades;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].key == key)
                {
                    list[i].level = level;
                    SaveSystem.Save();
                    return;
                }
            }
            list.Add(new SaveData.UpgradeEntry { key = key, level = level });
            SaveSystem.Save();
        }

        // -------- Campaign / Survival -------------------------------------
        public static int HighestCampaignLevel => SaveSystem.Current.highestCampaignLevelCompleted;

        public static void MarkCampaignLevelCompleted(int level)
        {
            if (level > SaveSystem.Current.highestCampaignLevelCompleted)
            {
                SaveSystem.Current.highestCampaignLevelCompleted = level;
                SaveSystem.Save();
            }
        }

        public static int BestSurvivalWave => SaveSystem.Current.bestSurvivalWave;

        public static void RecordSurvivalWave(int wave)
        {
            if (wave > SaveSystem.Current.bestSurvivalWave)
            {
                SaveSystem.Current.bestSurvivalWave = wave;
                SaveSystem.Save();
            }
        }
    }
}
