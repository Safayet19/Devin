using UnityEngine;

namespace CyberStrike.Utility
{
    /// <summary>
    /// Anything the AI or auto-aim can target. Kept separate from
    /// <see cref="IDamageable"/> so we can have targetable-but-invulnerable
    /// decoys, or damageable-but-untargetable props.
    /// </summary>
    public interface ITargetable
    {
        Transform Transform { get; }
        bool IsAlive { get; }
        /// <summary>Where AI should aim (usually head or chest).</summary>
        Vector3 AimPoint { get; }
    }
}
