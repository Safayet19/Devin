using System.Collections;
using CyberStrike.Audio;
using CyberStrike.Utility;
using UnityEngine;

namespace CyberStrike.Weapons
{
    /// <summary>
    /// Shared behaviour for all weapons: ammo, reloading, fire-rate gating,
    /// event raising. Subclasses implement <see cref="FireOnce"/> to do the
    /// actual raycast / spawn projectile.
    /// </summary>
    public abstract class WeaponBase : MonoBehaviour
    {
        [SerializeField] protected WeaponData data;
        [SerializeField] protected Transform muzzle;

        protected int _currentMag;
        protected int _reserveAmmo;
        protected float _nextFireTime;
        protected bool _isReloading;
        protected bool _triggerHeld;

        public WeaponData Data => data;
        public int CurrentMag => _currentMag;
        public int ReserveAmmo => _reserveAmmo;
        public bool IsReloading => _isReloading;

        protected virtual void OnEnable()
        {
            if (data != null)
            {
                // Keep whatever was loaded; initialise only if first use.
                if (_currentMag <= 0 && _reserveAmmo <= 0)
                {
                    _currentMag = data.magazineSize;
                    _reserveAmmo = data.reserveAmmo;
                }
                GameEvents.RaiseAmmoChanged(data.weaponId, _currentMag, _reserveAmmo);
                GameEvents.RaiseWeaponEquipped(data.weaponId);
            }
        }

        public virtual void SetTriggerHeld(bool held) => _triggerHeld = held;

        public virtual void TryFire(Vector3 aimOrigin, Vector3 aimDirection)
        {
            if (data == null || _isReloading) return;
            if (Time.time < _nextFireTime) return;

            if (_currentMag <= 0)
            {
                AudioManager.Instance?.PlayOneShot(data.emptyClip);
                TryReload();
                return;
            }

            _nextFireTime = Time.time + data.SecondsBetweenShots;

            switch (data.fireMode)
            {
                case FireMode.Burst:
                    StartCoroutine(FireBurst(aimOrigin, aimDirection));
                    break;
                default:
                    FireSingle(aimOrigin, aimDirection);
                    break;
            }
        }

        private IEnumerator FireBurst(Vector3 origin, Vector3 direction)
        {
            for (int i = 0; i < data.burstCount && _currentMag > 0; i++)
            {
                FireSingle(origin, direction);
                yield return new WaitForSeconds(data.burstInterval);
            }
        }

        private void FireSingle(Vector3 origin, Vector3 direction)
        {
            _currentMag--;
            FireOnce(origin, direction);
            AudioManager.Instance?.PlayOneShot(data.fireClip);
            GameEvents.RaiseAmmoChanged(data.weaponId, _currentMag, _reserveAmmo);

            if (_currentMag <= 0 && _reserveAmmo > 0)
            {
                TryReload();
            }
        }

        /// <summary>Subclasses do hitscan / spawn projectile here.</summary>
        protected abstract void FireOnce(Vector3 origin, Vector3 direction);

        public virtual void TryReload()
        {
            if (data == null || _isReloading) return;
            if (_currentMag == data.magazineSize || _reserveAmmo <= 0) return;
            StartCoroutine(ReloadRoutine());
        }

        private IEnumerator ReloadRoutine()
        {
            _isReloading = true;
            GameEvents.RaiseWeaponReloadStarted(data.weaponId);
            AudioManager.Instance?.PlayOneShot(data.reloadClip);

            yield return new WaitForSeconds(data.reloadTime);

            int needed = data.magazineSize - _currentMag;
            int take = Mathf.Min(needed, _reserveAmmo);
            _currentMag += take;
            _reserveAmmo -= take;

            _isReloading = false;
            GameEvents.RaiseWeaponReloadFinished(data.weaponId);
            GameEvents.RaiseAmmoChanged(data.weaponId, _currentMag, _reserveAmmo);
        }

        public void RefillReserveAmmo(int amount)
        {
            _reserveAmmo = Mathf.Max(0, _reserveAmmo + amount);
            if (data != null) GameEvents.RaiseAmmoChanged(data.weaponId, _currentMag, _reserveAmmo);
        }

        /// <summary>Apply a random spread around <paramref name="baseDirection"/>.</summary>
        protected Vector3 ApplySpread(Vector3 baseDirection, float spreadDegrees)
        {
            if (spreadDegrees <= 0f) return baseDirection;
            float halfCone = spreadDegrees * 0.5f;
            Quaternion randomRot = Quaternion.Euler(
                Random.Range(-halfCone, halfCone),
                Random.Range(-halfCone, halfCone),
                0f);
            return randomRot * baseDirection;
        }
    }
}
