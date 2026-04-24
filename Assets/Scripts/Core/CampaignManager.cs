using System.Collections.Generic;
using CyberStrike.Save;
using UnityEngine;

namespace CyberStrike.Core
{
    /// <summary>
    /// Static definitions for campaign levels. Drop this on a persistent GO
    /// in the MainMenu scene so the level-select UI can read it.
    /// </summary>
    public class CampaignManager : MonoBehaviour
    {
        [System.Serializable]
        public class LevelDefinition
        {
            public int levelNumber;
            public string displayName = "Level";
            public string sceneOverride; // optional; empty = use default gameplay scene
            public int recommendedPower = 50;
            public int coinReward = 100;
        }

        [SerializeField] private List<LevelDefinition> levels = new List<LevelDefinition>();

        public IReadOnlyList<LevelDefinition> Levels => levels;

        public bool IsLevelUnlocked(int levelNumber)
        {
            if (levelNumber <= 1) return true;
            return PlayerProgress.HighestCampaignLevel >= levelNumber - 1;
        }

        public LevelDefinition GetLevel(int levelNumber)
        {
            foreach (var l in levels) if (l.levelNumber == levelNumber) return l;
            return null;
        }
    }
}
