using UnityEngine;

namespace CyberStrike.Weapons
{
    public enum WeaponCategory
    {
        Pistol,
        Rifle,
        Shotgun,
        Sniper,
        GrenadeLauncher,
    }

    public enum FireMode
    {
        Semi,
        Auto,
        Burst,
        BoltAction,
    }

    /// <summary>
    /// ScriptableObject holding all tunable numbers for a weapon.
    /// Create instances from the Unity menu:
    ///     Assets > Create > CyberStrike > Weapon Data
    /// Place them in <c>Assets/Resources/WeaponData/</c> so they can be
    /// loaded by id at runtime.
    /// </summary>
    [CreateAssetMenu(menuName = "CyberStrike/Weapon Data", fileName = "NewWeaponData")]
    public class WeaponData : ScriptableObject
    {
        [Header("Identity")]
        public string weaponId = "pistol";
        public string displayName = "Pistol";
        public WeaponCategory category = WeaponCategory.Pistol;
        public Sprite icon;
        public GameObject viewmodelPrefab;
        public GameObject muzzleFlashPrefab;

        [Header("Economy")]
        public int unlockCost = 0;
        public bool unlockedByDefault = true;

        [Header("Ballistics")]
        public float damage = 20f;
        public float headshotMultiplier = 2f;
        public float range = 60f;
        public float fireRate = 6f;              // shots per second
        public float spreadDegrees = 1.5f;
        public int pelletsPerShot = 1;           // shotgun > 1
        public FireMode fireMode = FireMode.Semi;
        public int burstCount = 3;
        public float burstInterval = 0.07f;

        [Header("Ammo")]
        public int magazineSize = 12;
        public int reserveAmmo = 60;
        public float reloadTime = 1.5f;

        [Header("Feel")]
        public float recoil = 1.2f;
        public float adsSpreadMultiplier = 0.25f;
        public AnimationCurve recoilCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        [Header("Projectile (grenade launcher etc.)")]
        public bool isProjectile = false;
        public GameObject projectilePrefab;
        public float projectileSpeed = 30f;
        public float projectileExplosionRadius = 4f;
        public float projectileExplosionDamage = 80f;

        [Header("Audio")]
        public AudioClip fireClip;
        public AudioClip reloadClip;
        public AudioClip emptyClip;

        /// <summary>Derived: seconds between shots.</summary>
        public float SecondsBetweenShots => fireRate > 0f ? 1f / fireRate : 0f;
    }
}
