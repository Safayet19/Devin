using CyberStrike.Utility;
using TMPro;
using UnityEngine;

namespace CyberStrike.UI
{
    public class AmmoUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text magText;
        [SerializeField] private TMP_Text reserveText;
        [SerializeField] private TMP_Text weaponText;

        private void OnEnable()
        {
            GameEvents.OnAmmoChanged    += HandleAmmo;
            GameEvents.OnWeaponEquipped += HandleWeapon;
        }

        private void OnDisable()
        {
            GameEvents.OnAmmoChanged    -= HandleAmmo;
            GameEvents.OnWeaponEquipped -= HandleWeapon;
        }

        private void HandleAmmo(string id, int mag, int reserve)
        {
            if (magText != null)     magText.text = mag.ToString();
            if (reserveText != null) reserveText.text = "/ " + reserve.ToString();
        }

        private void HandleWeapon(string id)
        {
            if (weaponText != null) weaponText.text = id;
        }
    }
}
