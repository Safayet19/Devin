using CyberStrike.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace CyberStrike.UI
{
    public class HealthBarUI : MonoBehaviour
    {
        [SerializeField] private Image fillImage;
        [SerializeField] private Gradient colorByFraction;

        private void OnEnable()  => GameEvents.OnPlayerHealthChanged += Handle;
        private void OnDisable() => GameEvents.OnPlayerHealthChanged -= Handle;

        private void Handle(float cur, float max)
        {
            if (fillImage == null || max <= 0f) return;
            float frac = Mathf.Clamp01(cur / max);
            fillImage.fillAmount = frac;
            if (colorByFraction != null) fillImage.color = colorByFraction.Evaluate(frac);
        }
    }
}
