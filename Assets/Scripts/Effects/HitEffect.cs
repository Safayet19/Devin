using UnityEngine;

namespace CyberStrike.Effects
{
    public class HitEffect : MonoBehaviour
    {
        [SerializeField] private float lifeTime = 0.6f;
        private void OnEnable() => Invoke(nameof(Disable), lifeTime);
        private void OnDisable() => CancelInvoke();
        private void Disable() => gameObject.SetActive(false);
    }
}
