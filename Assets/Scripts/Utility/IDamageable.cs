using UnityEngine;

namespace CyberStrike.Utility
{
    /// <summary>
    /// Anything that can receive damage (player, enemies, destructible props).
    /// Weapons and explosions use this interface instead of concrete types so
    /// every damage source stays decoupled from specific actors.
    /// </summary>
    public interface IDamageable
    {
        /// <summary>Current HP. Zero or less means dead.</summary>
        float CurrentHealth { get; }

        /// <summary>Max HP. Used for UI (health bars).</summary>
        float MaxHealth { get; }

        /// <summary>True once HP has reached zero and death was processed.</summary>
        bool IsDead { get; }

        /// <summary>
        /// Apply damage with optional hit info (used for knockback,
        /// hit effects, and damage-type resistances).
        /// </summary>
        void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal, GameObject source);
    }
}
