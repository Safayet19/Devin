using CyberStrike.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CyberStrike.UI
{
    /// <summary>
    /// Populates the level-select grid from <see cref="CampaignManager"/>.
    /// Hook a <see cref="Button"/> prefab that has a child TMP_Text.
    /// </summary>
    public class LevelSelectUI : MonoBehaviour
    {
        [SerializeField] private CampaignManager campaign;
        [SerializeField] private RectTransform listRoot;
        [SerializeField] private Button buttonPrefab;

        private void Start()
        {
            if (campaign == null) campaign = FindObjectOfType<CampaignManager>();
            if (campaign == null || listRoot == null || buttonPrefab == null) return;

            foreach (Transform c in listRoot) Destroy(c.gameObject);

            foreach (var level in campaign.Levels)
            {
                var btn = Instantiate(buttonPrefab, listRoot);
                btn.interactable = campaign.IsLevelUnlocked(level.levelNumber);
                var text = btn.GetComponentInChildren<TMPro.TMP_Text>();
                if (text != null) text.text = $"{level.levelNumber}. {level.displayName}";
                int captured = level.levelNumber;
                btn.onClick.AddListener(() => GameManager.Instance?.StartCampaign(captured));
            }
        }

        public void OnBackButton() => SceneLoader.Instance?.LoadMainMenu();
    }
}
