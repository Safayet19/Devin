using System.Collections;
using UnityEngine;

namespace CyberStrike.Effects
{
    /// <summary>
    /// Animates a LineRenderer from muzzle to hit point over
    /// <see cref="duration"/> seconds, then self-disables.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class BulletTrail : MonoBehaviour
    {
        [SerializeField] private float duration = 0.04f;
        private LineRenderer _line;

        private void Awake() => _line = GetComponent<LineRenderer>();

        public void Play(Vector3 start, Vector3 end)
        {
            if (_line == null) _line = GetComponent<LineRenderer>();
            StartCoroutine(Animate(start, end));
        }

        private IEnumerator Animate(Vector3 start, Vector3 end)
        {
            _line.positionCount = 2;
            _line.SetPosition(0, start);
            _line.SetPosition(1, start);

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                _line.SetPosition(1, Vector3.Lerp(start, end, t / duration));
                yield return null;
            }
            _line.SetPosition(1, end);
            yield return new WaitForSeconds(0.02f);
            gameObject.SetActive(false);
        }
    }
}
