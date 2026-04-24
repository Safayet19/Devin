using System.Collections.Generic;
using CyberStrike.Save;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Weapons
{
    /// <summary>
    /// Holds the player's weapon slots. Only one is active at a time.
    /// Wire weapon instances as children of this component in the Editor and
    /// assign them to <see cref="slots"/>.
    /// </summary>
    public class WeaponSwitcher : MonoBehaviour
    {
        [SerializeField] private List<WeaponBase> slots = new List<WeaponBase>();
        [SerializeField] private int startIndex = 0;

        public WeaponBase Current { get; private set; }
        public IReadOnlyList<WeaponBase> Slots => slots;

        private void Start()
        {
            // If progress has a saved weapon, switch to it, else use startIndex.
            var equippedId = PlayerProgress.EquippedWeaponId;
            int idx = startIndex;
            if (!string.IsNullOrEmpty(equippedId))
            {
                for (int i = 0; i < slots.Count; i++)
                {
                    if (slots[i] != null && slots[i].Data != null &&
                        slots[i].Data.weaponId == equippedId &&
                        PlayerProgress.IsWeaponUnlocked(equippedId))
                    {
                        idx = i;
                        break;
                    }
                }
            }
            Equip(idx);
        }

        public void Next()
        {
            if (slots.Count == 0) return;
            int idx = slots.IndexOf(Current);
            for (int step = 1; step <= slots.Count; step++)
            {
                int candidate = (idx + step) % slots.Count;
                if (IsSlotUsable(candidate)) { Equip(candidate); return; }
            }
        }

        public void Equip(int index)
        {
            if (index < 0 || index >= slots.Count) return;
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i] != null) slots[i].gameObject.SetActive(i == index);
            }
            Current = slots[index];
            if (Current != null && Current.Data != null)
            {
                PlayerProgress.EquippedWeaponId = Current.Data.weaponId;
                GameEvents.RaiseWeaponEquipped(Current.Data.weaponId);
                GameEvents.RaiseAmmoChanged(Current.Data.weaponId, Current.CurrentMag, Current.ReserveAmmo);
            }
        }

        private bool IsSlotUsable(int i)
        {
            if (i < 0 || i >= slots.Count || slots[i] == null || slots[i].Data == null) return false;
            return PlayerProgress.IsWeaponUnlocked(slots[i].Data.weaponId) ||
                   slots[i].Data.unlockedByDefault;
        }
    }
}
