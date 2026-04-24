using UnityEngine;
using UnityEngine.EventSystems;

namespace CyberStrike.UI
{
    /// <summary>
    /// Right-side invisible UI area. Finger drag returns a delta in pixels
    /// that the camera uses to yaw/pitch. The delta is consumed each frame
    /// via <see cref="ConsumeDelta"/> so no motion is applied twice.
    /// </summary>
    public class TouchLookArea : MonoBehaviour,
        IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private float sensitivity = 1f;

        private Vector2 _accumulatedDelta;
        private int _trackingFingerId = -99;
        private Vector2 _lastPosition;

        public Vector2 ConsumeDelta()
        {
            var d = _accumulatedDelta;
            _accumulatedDelta = Vector2.zero;
            return d * sensitivity;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (_trackingFingerId == -99)
            {
                _trackingFingerId = e.pointerId;
                _lastPosition = e.position;
            }
        }

        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId != _trackingFingerId) return;
            Vector2 now = e.position;
            _accumulatedDelta += (now - _lastPosition);
            _lastPosition = now;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == _trackingFingerId) _trackingFingerId = -99;
        }
    }
}
