using UnityEngine;

namespace CyberStrike.Effects
{
    /// <summary>
    /// Visual-only explosion. Damage is applied by the spawning weapon or
    /// projectile — keep this script purely cosmetic.
    /// </summary>
    public class Explosion : MonoBehaviour
    {
        [SerializeField] private float lifeTime = 2f;
        private void OnEnable() => Invoke(nameof(Disable), lifeTime);
        private void OnDisable() => CancelInvoke();
        private void Disable() => gameObject.SetActive(false);
    }
}
