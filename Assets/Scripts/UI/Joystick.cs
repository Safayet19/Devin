using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CyberStrike.UI
{
    /// <summary>
    /// On-screen analog stick for Android. Drag the handle around the
    /// background; <see cref="Value"/> returns a clamped (-1..1) Vector2.
    /// Attach to a UI Image that represents the background; assign the
    /// knob (<see cref="handle"/>) to a child Image.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class Joystick : MonoBehaviour,
        IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private float radius = 120f;
        [SerializeField] private bool snapToTouch = true;
        [SerializeField] private float deadzone = 0.12f;

        private Vector2 _input;
        private Canvas _canvas;
        private RectTransform _selfRect;
        private Vector2 _backgroundAnchor;

        public Vector2 Value
        {
            get
            {
                if (_input.sqrMagnitude < deadzone * deadzone) return Vector2.zero;
                return _input;
            }
        }

        private void Awake()
        {
            _selfRect = GetComponent<RectTransform>();
            _canvas = GetComponentInParent<Canvas>();
            if (background == null) background = _selfRect;
            _backgroundAnchor = background.anchoredPosition;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (snapToTouch && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _selfRect, e.position, e.pressEventCamera, out var local))
            {
                background.anchoredPosition = local;
            }
            OnDrag(e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    background, e.position, e.pressEventCamera, out var localPoint)) return;

            Vector2 v = localPoint;
            float r = radius > 0 ? radius : (background.sizeDelta.x * 0.5f);
            if (v.magnitude > r) v = v.normalized * r;

            handle.anchoredPosition = v;
            _input = v / r;
        }

        public void OnPointerUp(PointerEventData e)
        {
            _input = Vector2.zero;
            handle.anchoredPosition = Vector2.zero;
            if (snapToTouch) background.anchoredPosition = _backgroundAnchor;
        }
    }
}
