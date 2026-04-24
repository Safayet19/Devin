using CyberStrike.Save;
using CyberStrike.Utility;
using TMPro;
using UnityEngine;

namespace CyberStrike.UI
{
    public class CoinUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text coinText;

        private void OnEnable()
        {
            GameEvents.OnCoinsChanged += Handle;
            Handle(PlayerProgress.Coins);
        }

        private void OnDisable()
        {
            GameEvents.OnCoinsChanged -= Handle;
        }

        private void Handle(int coins)
        {
            if (coinText != null) coinText.text = coins.ToString();
        }
    }
}
