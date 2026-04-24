using CyberStrike.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CyberStrike.UI
{
    /// <summary>Small HUD panel showing the currently equipped weapon's name + icon.</summary>
    public class WeaponUI : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text nameText;

        private void OnEnable()  => GameEvents.OnWeaponEquipped += Handle;
        private void OnDisable() => GameEvents.OnWeaponEquipped -= Handle;

        private void Handle(string weaponId)
        {
            if (nameText != null) nameText.text = weaponId;
            // Icon should be looked up from a weapon catalogue ScriptableObject
            // in a real project; left as TODO to avoid coupling this script
            // to the full WeaponData set.
        }
    }
}
