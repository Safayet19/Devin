using System;
using UnityEngine;

namespace CyberStrike.Utility
{
    /// <summary>
    /// Central static event bus. UI, audio, analytics, and save systems
    /// subscribe here instead of holding hard refs to gameplay objects.
    /// This keeps gameplay code free of UI/audio dependencies.
    /// </summary>
    public static class GameEvents
    {
        // -------- Player ---------------------------------------------------
        public static event Action<float, float> OnPlayerHealthChanged; // current, max
        public static event Action OnPlayerDied;
        public static event Action OnPlayerRespawned;

        // -------- Weapons --------------------------------------------------
        public static event Action<string, int, int> OnAmmoChanged; // weaponId, inMag, reserve
        public static event Action<string> OnWeaponEquipped;
        public static event Action<string> OnWeaponUnlocked;
        public static event Action<string> OnWeaponReloadStarted;
        public static event Action<string> OnWeaponReloadFinished;

        // -------- Enemies --------------------------------------------------
        public static event Action<GameObject> OnEnemyKilled;
        public static event Action<int> OnWaveStarted;
        public static event Action<int> OnWaveCompleted;

        // -------- Economy --------------------------------------------------
        public static event Action<int> OnCoinsChanged;
        public static event Action<int> OnCoinsEarned;

        // -------- Flow -----------------------------------------------------
        public static event Action OnLevelStarted;
        public static event Action OnLevelCompleted;
        public static event Action OnLevelFailed;
        public static event Action OnGamePaused;
        public static event Action OnGameResumed;

        // -------- Raisers --------------------------------------------------
        public static void RaisePlayerHealthChanged(float cur, float max) => OnPlayerHealthChanged?.Invoke(cur, max);
        public static void RaisePlayerDied()                              => OnPlayerDied?.Invoke();
        public static void RaisePlayerRespawned()                         => OnPlayerRespawned?.Invoke();

        public static void RaiseAmmoChanged(string id, int mag, int res)  => OnAmmoChanged?.Invoke(id, mag, res);
        public static void RaiseWeaponEquipped(string id)                 => OnWeaponEquipped?.Invoke(id);
        public static void RaiseWeaponUnlocked(string id)                 => OnWeaponUnlocked?.Invoke(id);
        public static void RaiseWeaponReloadStarted(string id)            => OnWeaponReloadStarted?.Invoke(id);
        public static void RaiseWeaponReloadFinished(string id)           => OnWeaponReloadFinished?.Invoke(id);

        public static void RaiseEnemyKilled(GameObject go)                => OnEnemyKilled?.Invoke(go);
        public static void RaiseWaveStarted(int wave)                     => OnWaveStarted?.Invoke(wave);
        public static void RaiseWaveCompleted(int wave)                   => OnWaveCompleted?.Invoke(wave);

        public static void RaiseCoinsChanged(int total)                   => OnCoinsChanged?.Invoke(total);
        public static void RaiseCoinsEarned(int delta)                    => OnCoinsEarned?.Invoke(delta);

        public static void RaiseLevelStarted()                            => OnLevelStarted?.Invoke();
        public static void RaiseLevelCompleted()                          => OnLevelCompleted?.Invoke();
        public static void RaiseLevelFailed()                             => OnLevelFailed?.Invoke();
        public static void RaiseGamePaused()                              => OnGamePaused?.Invoke();
        public static void RaiseGameResumed()                             => OnGameResumed?.Invoke();
    }
}
