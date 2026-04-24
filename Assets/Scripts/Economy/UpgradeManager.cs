using CyberStrike.Save;
using UnityEngine;

namespace CyberStrike.Economy
{
    /// <summary>
    /// Helper for computing upgrade costs / levels per weapon stat.
    /// Keep cost formulas in one place.
    /// </summary>
    public static class UpgradeManager
    {
        public const int MaxUpgradeLevel = 10;

        public static int GetCost(string weaponId, string stat)
        {
            int level = PlayerProgress.GetUpgradeLevel($"{weaponId}.{stat}");
            if (level >= MaxUpgradeLevel) return int.MaxValue;
            return Mathf.RoundToInt(100f * Mathf.Pow(1.45f, level));
        }

        public static bool TryPurchase(string weaponId, string stat)
        {
            int level = PlayerProgress.GetUpgradeLevel($"{weaponId}.{stat}");
            if (level >= MaxUpgradeLevel) return false;

            int cost = GetCost(weaponId, stat);
            if (!PlayerProgress.SpendCoins(cost)) return false;

            PlayerProgress.SetUpgradeLevel($"{weaponId}.{stat}", level + 1);
            return true;
        }
    }
}
