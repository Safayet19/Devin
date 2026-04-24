using System;
using System.Collections.Generic;

namespace CyberStrike.Save
{
    /// <summary>
    /// Plain serializable container for everything we persist.
    /// Keep primitive types / simple lists only so <see cref="UnityEngine.JsonUtility"/>
    /// can round-trip it.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public int version = 1;

        // Economy
        public int coins;

        // Progression
        public int highestCampaignLevelCompleted;
        public int bestSurvivalWave;

        // Weapons
        public List<string> unlockedWeapons = new List<string>();
        public string equippedWeaponId;

        // Upgrades (flat key/value for simplicity; key = "pistol.damage")
        public List<UpgradeEntry> upgrades = new List<UpgradeEntry>();

        // Settings
        public float masterVolume = 1f;
        public float sfxVolume = 1f;
        public float musicVolume = 1f;
        public float aimSensitivity = 1f;
        public bool hapticsEnabled = true;

        [Serializable]
        public class UpgradeEntry
        {
            public string key;
            public int level;
        }
    }
}
