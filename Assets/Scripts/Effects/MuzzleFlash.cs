using UnityEngine;

namespace CyberStrike.Effects
{
    /// <summary>
    /// Auto-disables itself after its particle system finishes. Used by
    /// <see cref="EffectManager.SpawnMuzzleFlash"/>.
    /// </summary>
    public class MuzzleFlash : MonoBehaviour
    {
        [SerializeField] private float lifeTime = 0.15f;

        private void OnEnable() => Invoke(nameof(Disable), lifeTime);
        private void OnDisable() => CancelInvoke();
        private void Disable() => gameObject.SetActive(false);
    }
}
