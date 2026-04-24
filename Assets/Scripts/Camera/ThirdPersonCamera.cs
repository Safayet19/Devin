using CyberStrike.Player;
using CyberStrike.Save;
using UnityEngine;

namespace CyberStrike.CameraSystem
{
    /// <summary>
    /// Orbit-style third-person follow camera. Yaw/pitch are driven by
    /// <see cref="PlayerInput.LookDelta"/>, which on Android is fed from the
    /// right-side <see cref="UI.TouchLookArea"/>.
    ///
    /// Place the camera in the scene, parent it to the rig that owns this
    /// component, and set <see cref="target"/> to the player's shoulder /
    /// head pivot.
    /// </summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private PlayerInput input;
        [SerializeField] private Vector3 offset = new Vector3(0.8f, 1.7f, -2.6f);
        [SerializeField] private float distance = 3.5f;
        [SerializeField] private float minDistance = 1.2f;
        [SerializeField] private float collisionBuffer = 0.25f;
        [SerializeField] private LayerMask collisionMask = ~0;

        [Header("Look")]
        [SerializeField] private float yawSpeed = 0.18f;
        [SerializeField] private float pitchSpeed = 0.12f;
        [SerializeField] private float minPitch = -35f;
        [SerializeField] private float maxPitch = 70f;

        [Header("Smoothing")]
        [SerializeField] private float followLerp = 18f;
        [SerializeField] private float rotateLerp = 22f;

        private float _yaw;
        private float _pitch;

        public float Yaw => _yaw;
        public float Pitch => _pitch;

        private void Start()
        {
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
                _pitch = 10f;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;
            if (input != null)
            {
                var delta = input.LookDelta * SaveSystem.Current.aimSensitivity;
                _yaw   += delta.x * yawSpeed;
                _pitch -= delta.y * pitchSpeed;
                _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);
            }

            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 pivot = target.position + Vector3.up * offset.y;

            // Cast from pivot outward to avoid clipping through walls.
            Vector3 desired = pivot + rot * new Vector3(offset.x, 0f, -distance);
            Vector3 castDir = (desired - pivot).normalized;
            float castDist = Vector3.Distance(pivot, desired);
            if (Physics.SphereCast(pivot, collisionBuffer, castDir, out var hit, castDist, collisionMask, QueryTriggerInteraction.Ignore))
            {
                castDist = Mathf.Max(minDistance, hit.distance - collisionBuffer);
                desired = pivot + castDir * castDist;
            }

            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followLerp * Time.deltaTime));
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, 1f - Mathf.Exp(-rotateLerp * Time.deltaTime));
        }
    }
}
