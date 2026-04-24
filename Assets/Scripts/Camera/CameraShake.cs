using UnityEngine;

namespace CyberStrike.CameraSystem
{
    /// <summary>
    /// Simple Perlin-noise camera shake. Call <see cref="Shake"/> from
    /// impact / explosion events. Attach to the camera.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        private float _trauma;
        [SerializeField] private float decay = 1.6f;
        [SerializeField] private float maxOffset = 0.15f;
        [SerializeField] private float maxRotation = 2.5f;

        private Vector3 _baseLocalPos;
        private Quaternion _baseLocalRot;

        private void Awake()
        {
            _baseLocalPos = transform.localPosition;
            _baseLocalRot = transform.localRotation;
        }

        public void Shake(float amount)
        {
            _trauma = Mathf.Clamp01(_trauma + amount);
        }

        private void LateUpdate()
        {
            if (_trauma <= 0f)
            {
                transform.localPosition = _baseLocalPos;
                transform.localRotation = _baseLocalRot;
                return;
            }

            float sq = _trauma * _trauma;
            float t = Time.time * 25f;

            float ox = (Mathf.PerlinNoise(t, 0f)  - 0.5f) * 2f * maxOffset * sq;
            float oy = (Mathf.PerlinNoise(0f, t)  - 0.5f) * 2f * maxOffset * sq;
            float rz = (Mathf.PerlinNoise(t, 3f)  - 0.5f) * 2f * maxRotation * sq;

            transform.localPosition = _baseLocalPos + new Vector3(ox, oy, 0f);
            transform.localRotation = _baseLocalRot * Quaternion.Euler(0f, 0f, rz);

            _trauma = Mathf.Max(0f, _trauma - decay * Time.deltaTime);
        }
    }
}
